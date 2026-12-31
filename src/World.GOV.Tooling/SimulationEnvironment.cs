using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>One private, serial episode. No state import, persistence or publication surface.</summary>
public sealed partial class SimulationEnvironment
{
    public const int MaxSteps = 256;
    private const int MaxStateBytes = 4 * 1024 * 1024, MaxSnapshotBytes = 1024 * 1024;
    private sealed record Frame(GovernmentState State, SimulationSnapshot Snapshot, string? Constitution);
    private Frame? _current;
    private readonly object _gate = new();

    public SimulationSnapshot Snapshot()
    {
        lock (_gate) return Current.Snapshot;
    }

    private Frame Current => _current ?? throw new InvalidOperationException("Initialize the simulation first.");

    public SimulationObservation Reset(SimulationEpisode episode, CancellationToken token = default)
    {
        lock (_gate)
        {
            var next = Start(episode, token);
            _current = next;
            return next.Snapshot.Observation;
        }
    }

    private Frame Start(SimulationEpisode episode, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (episode is null || episode.Identity != Capabilities.Identity || episode.StepLimit is < 1 or > MaxSteps)
            throw new InvalidDataException("Incompatible simulation episode.");
        var clock = new DateTimeOffset(2100, 1, 1, 0, 0, 0, TimeSpan.Zero).AddDays(episode.Seed % 36525);
        return Describe(episode, clock, new(), null, []);
    }

    public SimulationObservation Step(SimulationAction action, CancellationToken token = default)
    {
        lock (_gate)
        {
            var next = Advance(Current, action, token);
            _current = next;
            return next.Snapshot.Observation;
        }
    }

    /// <summary>Reconstruct a prefix from zero without replacing the live episode.</summary>
    public SimulationSnapshot Replay(SimulationEpisode episode, ImmutableArray<SimulationAction> actions,
        string expectedStateSha256, CancellationToken token = default)
    {
        lock (_gate)
        {
            if (actions.IsDefault || actions.Length > MaxSteps || expectedStateSha256 is not { Length: 64 })
                throw new InvalidDataException("Invalid replay input.");
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
            timeout.CancelAfter(TimeSpan.FromMinutes(2));
            var frame = Start(episode, timeout.Token);
            foreach (var action in actions) frame = Advance(frame, action, timeout.Token);
            if (frame.Snapshot.Observation.StateSha256 != expectedStateSha256)
                throw new InvalidDataException("Simulation replay diverged.");
            return frame.Snapshot;
        }
    }

    private Frame Advance(Frame prior, SimulationAction action, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var view = prior.Snapshot.Observation;
        if (action is null || !view.AvailableActions.Contains(action))
            throw new InvalidDataException("Unavailable or stale simulation action.");
        var at = view.Clock;
        var constitution = prior.Constitution;
        var engine = new GovernmentEngine(_catalog);
        var started = Stopwatch.GetTimestamp();
        var culture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            GovernmentRun run;
            switch (action.Kind)
            {
                case "scenario":
                    if (_catalog.ConstitutionalScenarios.Any(s => s.Id == action.Target)) constitution = action.Target;
                    run = engine.Run(prior.State, action.Target, at, demonstration: true, cancellationToken: token);
                    break;
                case "schedule":
                    run = GovernmentScheduler.Run(_catalog, prior.State, at, preview: true, agency: action.Target,
                        cancellationToken: token);
                    break;
                case "dispatch":
                    run = engine.Run(prior.State, constitution, at, true, action.Target, token);
                    break;
                default:
                    throw new InvalidDataException("Unsupported action.");
            }
            if (run.Operations != 1 || run.State.CanonicalRepository is not null)
                throw new InvalidOperationException("Expected one isolated operation.");
            var next = Describe(view.Episode, at, run.State, constitution, prior.Snapshot.Actions.Add(action));
            token.ThrowIfCancellationRequested();
            if (Stopwatch.GetElapsedTime(started) >= TimeSpan.FromSeconds(Capabilities.Limits.DurationSeconds))
                throw new TimeoutException("Simulation step exceeded the engine deadline.");
            return next;
        }
        finally { CultureInfo.CurrentCulture = culture; }
    }

    private Frame Describe(SimulationEpisode episode, DateTimeOffset clock, GovernmentState state,
        string? constitution, ImmutableArray<SimulationAction> actions)
    {
        var step = actions.Length;
        var candidates = new List<(string Kind, string Target)>();
        string? reason = null;
        if (step == 0)
        {
            foreach (var s in Capabilities.Scenarios.Where(s => s.Supported)) candidates.Add(("scenario", s.Id));
            foreach (var a in Capabilities.Agencies.Where(a => a.Enabled && a.Schedules.Length > 0))
                candidates.Add(("schedule", a.Id));
            if (candidates.Count == 0) throw new InvalidDataException("No supported simulation starts.");
        }
        else if (state.Pending.Count == 0) reason = "drained";
        else if (step == episode.StepLimit) reason = "step-limit";
        else
        {
            var ready = state.Pending.Where(m => !CounterReviews.Blocked(m, [], state.Pending) && GovernmentEngine.CanRoute(_catalog.Configuration,
                _catalog.Agencies.Single(a => a.Id == m.Recipient), m)).ToArray();
            if (ready.Length == 0) reason = "blocked";
            else
            {
                // Jump to the next due period only when no immediate message can run.
                if (ready.All(m => m.ScheduledForLater && m.At > clock)) clock = ready.Min(m => m.At);
                foreach (var agency in Ordered(ready.Where(m => !m.ScheduledForLater || m.At <= clock).Select(m => m.Recipient)))
                    candidates.Add(("dispatch", agency));
            }
        }

        var bytes = JsonSerializer.SerializeToUtf8Bytes(new { episode, clock, state, actions, reason });
        if (bytes.Length > MaxStateBytes) throw new InvalidDataException("Simulation state limit exceeded.");
        var hash = PackManifest.Hash(bytes);
        var cases = state.Cases.OrderBy(c => c.Id, StringComparer.Ordinal).ToArray();
        var metrics = OperationsWindow.Measure(cases.Select(c => new PublicCaseSummary(c.Id, c.Title, c.Status,
            c.AssignedAgency, c.Classification, c.Origin, c.CreatedAt, c.ProblemSolved)
        {
            OriginalDeadline = c.OriginalDeadline, CurrentDeadline = c.CurrentDeadline,
            DeadlineExtensions = c.DeadlineRevisions.Count,
            EventTypes = state.Audit.Where(d => d.Event.CaseId == c.Id).Select(d => d.Event.Type).ToArray()
        }).ToArray());
        var observation = new SimulationObservation(episode, step, clock,
            [.. cases.Select(c => new SimulationCase(c.Id, c.AssignedAgency, c.Status, c.ProblemSolved, c.CurrentDeadline,
                c.Budget.Approved, c.Budget.Expenditure, c.Budget.ReportingBaseline,
                c.Budget.OriginalOverrun, c.Budget.ReportedOverrun, c.Funding.Sum(f => f.Allocated),
                c.Procurement?.Plan.ProjectId, c.Procurement?.Completed))],
            [.. state.Pending], metrics, reason == "drained", reason is "blocked" or "step-limit", reason,
            hash, [.. candidates.Select(c => new SimulationAction(hash, c.Kind, c.Target))]);
        var snapshot = new SimulationSnapshot(observation,
            [.. state.Audit.Select(d => new SimulationEvent(d.Id, d.Event.CaseId, d.Event.CausationId, d.Event.At,
                d.Event.Recipient, d.Operation, d.Status, d.ConstitutionalTransition?.Command.Id,
                d.ConstitutionalTransition?.Outcome)
                {
                    Counter = d.Finding is { } finding && CounterReviews.IsCase(d.Event.CaseId)
                        ? new(finding.Actual, finding.Official, finding.Measures.ToImmutableSortedDictionary(StringComparer.Ordinal)) : null
                })], actions);
        if (JsonSerializer.SerializeToUtf8Bytes(snapshot).Length > MaxSnapshotBytes)
            throw new InvalidDataException("Simulation checkpoint limit exceeded.");
        return new(state, snapshot, constitution);
    }
}
