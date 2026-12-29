using System.Collections.Immutable;
using System.Text.Json;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public enum DispatchFault { Unavailable, Capacity, MutualClearance }

public sealed record ChaosPlan(string SourceSha256, SimulationEpisode Episode, string Scenario,
    DispatchFault Fault, string Agency, int StartDay, int RestoreDay, int HorizonDay,
    int Permits = 0, string? Peer = null, int Version = 1, int MaxBytes = 10 * 1024 * 1024, int Seconds = 600);

public sealed record DispatchSample(int Step, int Day, int Pending, int RoutingBlocked, ImmutableArray<string> Held,
    string? Delivered, SimulationCase? Result);

public sealed record ChaosPath(ImmutableArray<DispatchSample> Samples, SimulationSnapshot Final,
    string Stop, InstitutionalWitness? FirstViolation);

public sealed record ChaosImpact(ImmutableArray<string> Interrupted, ImmutableArray<string> Descendants,
    ImmutableArray<string> Outstanding, ImmutableArray<string> Delayed, int? DaysToCatchUp);

public sealed record ChaosTrial(ChaosPlan Plan, Guid ToolingBuild, Guid CoreBuild,
    ChaosPath Control, ChaosPath Sustained, ChaosPath Restored, ChaosImpact SustainedImpact,
    ChaosImpact RestoredImpact, int Episodes, int Operations)
{
    public string Digest() => PackManifest.Hash(JsonSerializer.SerializeToUtf8Bytes(this));
}

public sealed partial class SimulationEnvironment
{
    /// <summary>Private administrative dispatch only. The first scenario operation always precedes injection.</summary>
    public static ChaosTrial RunChaos(string root, ChaosPlan plan, ContentProfiles.Selection? selection = null,
        CancellationToken token = default) => RunChaos(root, plan, selection, token, static trial => trial);

    private static T RunChaos<T>(string root, ChaosPlan plan, ContentProfiles.Selection? selection,
        CancellationToken token, Func<ChaosTrial, T> finish)
    {
        if (plan is not { Version: 1, SourceSha256.Length: 64, Scenario.Length: > 0 and <= 128,
                Agency.Length: > 0 and <= 128, Episode.StepLimit: >= 1 and <= MaxSteps,
                StartDay: >= 0, HorizonDay: <= 365, Seconds: >= 1 and <= 600, MaxBytes: >= 1 and <= 10 * 1024 * 1024 }
            || !plan.SourceSha256.All(char.IsAsciiHexDigitLower) || plan.StartDay >= plan.RestoreDay
            || plan.RestoreDay > plan.HorizonDay || plan switch
            {
                { Fault: DispatchFault.Unavailable, Permits: 0, Peer: null } => false,
                { Fault: DispatchFault.Capacity, Permits: > 0 and <= MaxSteps, Peer: null } => false,
                { Fault: DispatchFault.MutualClearance, Permits: 0, Peer.Length: > 0 and <= 128 } => plan.Peer == plan.Agency,
                _ => true
            })
            throw new InvalidDataException("Invalid chaos plan.");

        // Exactly three pairs. No retries, search forks or additional prefix replays.
        return GovernmentRedTeam.RunBounded(plan.Seconds, token, (deadline, check) =>
        {
            int retained = 0, operations = 0;
            var control = Pair(plan.StartDay);
            var sustained = Pair(plan.HorizonDay + 1);
            var restored = Pair(plan.RestoreDay);
            var trial = new ChaosTrial(plan, typeof(SimulationEnvironment).Module.ModuleVersionId,
                typeof(SimulationEpisode).Module.ModuleVersionId, control, sustained, restored,
                Compare(control, sustained), Compare(control, restored), 6, operations);
            if (JsonSerializer.SerializeToUtf8Bytes(trial).Length > plan.MaxBytes)
                throw new InvalidDataException("Chaos report budget exceeded.");
            return finish(trial);

            ChaosPath Pair(int until)
            {
                var path = Run(null);
                var bytes = JsonSerializer.SerializeToUtf8Bytes(path);
                retained += bytes.Length;
                if (retained > plan.MaxBytes) throw new InvalidDataException("Chaos path budget exceeded.");
                if (!bytes.AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(Run(path))))
                    throw new InvalidDataException("Chaos reconstruction diverged.");
                return path;

                ChaosPath Run(ChaosPath? expected)
                {
                    check();
                    var env = Discover(root, selection, deadline);
                    var result = env.Dispatch(plan, until, expected, deadline, check);
                    operations += result.Final.Actions.Length;
                    return result;
                }
            }
        });
    }

    private ChaosPath Dispatch(ChaosPlan plan, int until, ChaosPath? expected, CancellationToken token, Action check)
    {
        var frame = Start(plan.Episode, token);
        var opening = frame.Snapshot.Observation.Clock;
        bool Enabled(string id) => Capabilities.Agencies.Any(a => a.Enabled && a.Id == id && !a.Routes.IsEmpty);
        if (!Enabled(plan.Agency) || plan.Peer is { } peer && !Enabled(peer) ||
            !Capabilities.Scenarios.Any(s => s.Id == plan.Scenario && s.Supported && s.Kind == "administrative"))
            throw new InvalidDataException("Unsupported chaos registration.");

        var samples = ImmutableArray.CreateBuilder<DispatchSample>();
        InstitutionalWitness? first = null;
        int used = 0;
        while (true)
        {
            check();
            var view = frame.Snapshot.Observation;
            int day = (view.Clock - opening).Days;
            if (view.Reason != null) return Finish(view.Reason);
            if (day > plan.HorizonDay) return Finish("horizon");

            var routable = view.Pending.Where(m => GovernmentEngine.CanRoute(_catalog.Configuration,
                _catalog.Agencies.Single(a => a.Id == m.Recipient), m)).ToArray();
            int blocked = view.Pending.Length - routable.Length;
            var due = routable.Where(m => !m.ScheduledForLater || m.At <= view.Clock).ToArray();
            bool active = day >= plan.StartDay && day < until;
            bool conflict = plan.Fault == DispatchFault.MutualClearance &&
                due.Any(m => m.Recipient == plan.Agency) && due.Any(m => m.Recipient == plan.Peer);
            bool Held(string id) => active && (conflict && (id == plan.Agency || id == plan.Peer) ||
                id == plan.Agency && (plan.Fault == DispatchFault.Unavailable ||
                    plan.Fault == DispatchFault.Capacity && used >= plan.Permits));
            ImmutableArray<string> held = [.. due.Where(m => Held(m.Recipient)).Select(m => m.Id)];
            if (expected != null)
            {
                // Recheck the window and quota against prior receipts, independently of the live counter.
                var previous = samples.Count(s => s.Step > 0 && s.Day >= plan.StartDay && s.Result?.Agency == plan.Agency);
                var recipients = view.AvailableActions.Select(a => a.Target).ToHashSet(StringComparer.Ordinal);
                var denied = new HashSet<string>(StringComparer.Ordinal);
                if (view.Step > 0 && view.Clock >= opening.AddDays(plan.StartDay) && view.Clock < opening.AddDays(until))
                {
                    if (plan.Peer != null && recipients.Contains(plan.Agency) && recipients.Contains(plan.Peer))
                        denied.UnionWith([plan.Agency, plan.Peer]);
                    if (plan.Peer == null && previous >= plan.Permits) denied.Add(plan.Agency);
                }
                if (!held.SequenceEqual(due.Where(m => denied.Contains(m.Recipient)).Select(m => m.Id)))
                    throw new InvalidDataException("Chaos phase diverged.");
            }
            SimulationAction? action;
            if (expected is null)
                action = view.Step == 0
                    ? view.AvailableActions.Single(a => a.Kind == "scenario" && a.Target == plan.Scenario)
                    : view.AvailableActions.FirstOrDefault(a => !Held(a.Target));
            else
            {
                // Consume the recorded turn, including clock-only turns, without invoking the chooser.
                if (samples.Count >= expected.Samples.Length ||
                    expected.Samples[samples.Count] is not { } turn || turn.Step != view.Step ||
                    turn.Day != day || !turn.Held.SequenceEqual(held))
                    throw new InvalidDataException("Chaos clock diverged.");
                action = turn.Delivered is null ? null : expected.Final.Actions[turn.Step];
                if (view.Step == 0 && (action?.Kind != "scenario" || action.Target != plan.Scenario) ||
                    view.Step > 0 && (action != null && Held(action.Target) ||
                        view.AvailableActions.TakeWhile(a => a != action).Any(a => !Held(a.Target))))
                    throw new InvalidDataException("Invalid recorded dispatch.");
            }
            if (action is null)
            {
                samples.Add(new(view.Step, day, view.Pending.Length, blocked, held, null, null));
                // Keep the entire queue. Wake for other scheduled work even during an outage.
                var wake = routable.Where(m => m.ScheduledForLater && m.At > view.Clock)
                    .Select(m => m.At).Append(opening.AddDays(until)).Min();
                if (wake <= view.Clock) throw new InvalidDataException("Chaos clock stalled.");
                if (wake > opening.AddDays(plan.HorizonDay)) return Finish(conflict ? "deadlock" : "withheld");
                frame = Describe(plan.Episode, wake, frame.State, null, frame.Snapshot.Actions);
                continue;
            }

            frame = Advance(frame, action, token);
            var receipt = frame.Snapshot.Trace[^1];
            if (view.Step > 0 && (held.Contains(receipt.Id) ||
                due.First(m => m.Recipient == action.Target).Id != receipt.Id))
                throw new InvalidDataException("Unexpected dispatch receipt.");
            if (active && view.Step > 0 && receipt.Agency == plan.Agency) used++;
            var witness = GovernmentRedTeam.Evaluate(view, frame.Snapshot);
            first ??= witness;
            samples.Add(new(view.Step, day, view.Pending.Length, blocked, held, receipt.Id,
                frame.Snapshot.Observation.Cases.Single(c => c.Id == receipt.CaseId)));
        }

        ChaosPath Finish(string stop)
        {
            var snapshot = frame.Snapshot;
            var ids = snapshot.Trace.Select(e => e.Id).ToArray();
            if (!ids.SequenceEqual(frame.State.ProcessedEvents) || ids.Distinct().Count() != ids.Length ||
                ids.Intersect(snapshot.Observation.Pending.Select(m => m.Id)).Any() ||
                !samples.Where(s => s.Delivered != null).Select(s => s.Delivered).SequenceEqual(ids))
                throw new InvalidDataException("Inconsistent chaos receipts.");
            return new(samples.ToImmutable(), snapshot, stop, first);
        }
    }

    private static ChaosImpact Compare(ChaosPath control, ChaosPath path)
    {
        var held = path.Samples.SelectMany(s => s.Held).ToHashSet(StringComparer.Ordinal);
        var affected = new HashSet<string>(held, StringComparer.Ordinal);
        var descendants = ImmutableArray.CreateBuilder<string>();
        var missing = ImmutableArray.CreateBuilder<string>();
        var delayed = ImmutableArray.CreateBuilder<string>();
        var times = path.Samples.Where(s => s.Delivered != null).ToDictionary(s => s.Delivered!, s => s.Day);
        var baseline = control.Samples.ToDictionary(s => s.Delivered!, s => s.Day);
        foreach (var e in control.Final.Trace)
        {
            if (e.Cause != null && affected.Contains(e.Cause) && affected.Add(e.Id)) descendants.Add(e.Id);
            if (!times.TryGetValue(e.Id, out int day)) missing.Add(e.Id);
            else if (day > baseline[e.Id]) delayed.Add(e.Id);
        }
        // Catch-up means all expected decisions were delivered. Cases may still be unsolved.
        int? duration = held.Count > 0 && control.Stop == "drained" && path.Stop == "drained" && missing.Count == 0
            ? times.Values.Max() - path.Samples.First(s => !s.Held.IsEmpty).Day : null;
        return new(Ordered(held), descendants.ToImmutable(), missing.ToImmutable(), delayed.ToImmutable(), duration);
    }
}
