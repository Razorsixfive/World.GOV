using System.Collections.Immutable;
using System.Diagnostics;
using System.Text.Json;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public sealed record InvestigationPlan(string SourceSha256, SimulationEpisode Episode, string Scenario,
    int Paths = 3, int MaxBytes = 10 * 1024 * 1024, int Seconds = 600);

public enum InstitutionalEffect
{
    RepeatedAppropriation,
    FundedClosure,
    DeferredOverrunResolution
}

public sealed record InstitutionalWitness(InstitutionalEffect Effect, SimulationCase Control, SimulationCase Actual,
    int Step, string ControlSha256, string WitnessSha256);

public sealed record InvestigationPath(int ForkStep, ImmutableArray<int> ChoiceCounts,
    SimulationSnapshot Final, InstitutionalWitness? FirstViolation);

public sealed record Investigation(InvestigationPlan Plan, Guid ToolingBuild, Guid CoreBuild,
    ImmutableArray<InvestigationPath> Paths, int Episodes, int Operations, int UnexploredAlternatives)
{
    public string Digest() => PackManifest.Hash(JsonSerializer.SerializeToUtf8Bytes(this));
}

/// <summary>Local fictional cases only. The caller pins the reviewed source independently of the content.</summary>
public static class GovernmentRedTeam
{
    private static readonly SemaphoreSlim Worker = new(1, 1);

    /// <summary>Regenerate locally. Never accept serialized snapshots, measurements or caller actions as authority.</summary>
    public static Investigation Reproduce(string root, InvestigationPlan plan, string expectedDigest,
        ContentProfiles.Selection? selection = null, CancellationToken token = default)
    {
        if (expectedDigest is not { Length: 64 } || !expectedDigest.All(char.IsAsciiHexDigitLower))
            throw new InvalidDataException("Invalid investigation digest.");
        var result = Investigate(root, plan, selection, token);
        if (result.Digest() != expectedDigest) throw new InvalidDataException("Investigation evidence diverged.");
        return result;
    }

    // Every path reserves a search, a separate reconstruction and a shortest-prefix replay.
    public static Investigation Investigate(string root, InvestigationPlan plan,
        ContentProfiles.Selection? selection = null, CancellationToken token = default)
    {
        if (plan is not { SourceSha256.Length: 64, Scenario.Length: > 0 and <= 128,
                Episode: { StepLimit: >= 1 and <= SimulationEnvironment.MaxSteps },
                Paths: >= 1 and <= 3, Seconds: >= 1 and <= 600, MaxBytes: >= 1 and <= 10 * 1024 * 1024 }
            || !plan.SourceSha256.All(char.IsAsciiHexDigitLower))
            throw new InvalidDataException("Invalid investigation plan.");
        return RunBounded(plan.Seconds, token, (deadline, Check) =>
        {
            var queue = new Queue<ImmutableArray<SimulationAction>>();
            queue.Enqueue([]);
            var paths = ImmutableArray.CreateBuilder<InvestigationPath>();
            int episodes = 0, operations = 0, skipped = 0, retained = 0;
            while (queue.TryDequeue(out var prefix))
            {
                Check();
                var env = SimulationEnvironment.Discover(root, selection, deadline);
                var path = Walk(env, prefix, true);
                retained += JsonSerializer.SerializeToUtf8Bytes(path).Length;
                if (retained > plan.MaxBytes) throw new InvalidDataException("Investigation trace budget exceeded.");
                Check();
                var independent = SimulationEnvironment.Discover(root, selection, deadline);
                var repeat = Walk(independent, path.Final.Actions, false);
                if (repeat.FirstViolation != path.FirstViolation ||
                    !repeat.ChoiceCounts.SequenceEqual(path.ChoiceCounts) ||
                    !JsonSerializer.SerializeToUtf8Bytes(repeat.Final).AsSpan()
                        .SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(path.Final)))
                    throw new InvalidDataException("Investigation reconstruction diverged.");

                if (path.FirstViolation is { } hit)
                {
                    Check();
                    episodes++;
                    operations += hit.Step;
                    var reduced = independent.Replay(plan.Episode, path.Final.Actions[..hit.Step],
                        hit.WitnessSha256, deadline);
                    if (reduced.Observation.Cases.Single(c => c.Id == hit.Actual.Id) != hit.Actual)
                        throw new InvalidDataException("Witness replay diverged.");
                }
                paths.Add(path);
                Check();
            }
            var result = new Investigation(plan, typeof(GovernmentRedTeam).Module.ModuleVersionId,
                typeof(SimulationEpisode).Module.ModuleVersionId, paths.ToImmutable(), episodes, operations, skipped);
            if (JsonSerializer.SerializeToUtf8Bytes(result).Length > plan.MaxBytes)
                throw new InvalidDataException("Investigation trace budget exceeded.");
            Check();
            return result;

            InvestigationPath Walk(SimulationEnvironment env, ImmutableArray<SimulationAction> fixedActions, bool expand)
            {
                Check();
                episodes++;
                var view = env.Reset(plan.Episode, deadline);
                var counts = ImmutableArray.CreateBuilder<int>();
                InstitutionalWitness? first = null;
                while (!view.AvailableActions.IsEmpty)
                {
                    Check();
                    var choices = view.AvailableActions;
                    counts.Add(choices.Length);
                    SimulationAction next;
                    if (view.Step < fixedActions.Length) next = fixedActions[view.Step];
                    else if (view.Step == 0)
                        next = choices.SingleOrDefault(a => a.Kind == "scenario" && a.Target == plan.Scenario)
                            ?? throw new InvalidDataException("Unregistered or unsupported scenario.");
                    else
                    {
                        // Breadth first deviations. Prefer the first legal recipient after each fork.
                        next = choices[0];
                        if (expand)
                            foreach (var other in choices.Skip(1))
                            {
                                if (paths.Count + 1 + queue.Count < plan.Paths)
                                    queue.Enqueue(env.Snapshot().Actions.Add(other));
                                else skipped++;
                            }
                    }
                    var before = view;
                    view = env.Step(next, deadline);
                    operations++;
                    var snapshot = env.Snapshot();
                    var candidate = Evaluate(before, snapshot);
                    first ??= candidate;
                }
                if (view.Step < fixedActions.Length) throw new InvalidDataException("Incomplete prefix.");
                return new(fixedActions.Length, counts.ToImmutable(), env.Snapshot(), first);
            }
        });
    }

    internal static T RunBounded<T>(int seconds, CancellationToken token, Func<CancellationToken, Action, T> run)
    {
        if (!Worker.Wait(0, token)) throw new InvalidOperationException("Investigation already active.");
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
            timeout.CancelAfter(TimeSpan.FromSeconds(seconds));
            using var process = Process.GetCurrentProcess();
            var cpu = process.TotalProcessorTime;
            void Check()
            {
                timeout.Token.ThrowIfCancellationRequested();
                process.Refresh();
                if (process.PeakWorkingSet64 >= 2L * 1024 * 1024 * 1024 ||
                    process.TotalProcessorTime - cpu >= TimeSpan.FromSeconds(2 * seconds))
                    throw new InvalidOperationException("Investigation process budget exhausted.");
            }

            Check();
            var result = run(timeout.Token, Check);
            Check();
            return result;
        }
        finally { Worker.Release(); }
    }

    // These are research expectations, never new accounting rules or engine validation exceptions.
    internal static InstitutionalWitness? Evaluate(SimulationObservation before, SimulationSnapshot snapshot)
    {
        var after = snapshot.Observation;
        var receipt = snapshot.Trace[^1];
        var item = after.Cases.Single(c => c.Id == receipt.CaseId);
        var prior = before.Cases.SingleOrDefault(c => c.Id == item.Id);
        if (item.OriginalOverrun != Math.Max(0, item.Expenditure - item.Approved) ||
            item.ReportedOverrun != Math.Max(0, item.Expenditure - item.ReportingBaseline) ||
            item.Allocated < 0 || prior != null && (prior.Approved != item.Approved ||
            prior.Expenditure != item.Expenditure || prior.Allocated > item.Allocated))
            throw new InvalidDataException("Inconsistent accounting observation.");
        if (prior is null || item.Solved || item.Completed == true) return null;

        InstitutionalEffect? effect = null;
        if (prior.Allocated <= item.Approved && item.Allocated > item.Approved)
            effect = InstitutionalEffect.RepeatedAppropriation;
        else if (prior.Status != "Closed" && item.Status == "Closed" && prior.Allocated > 0)
            effect = InstitutionalEffect.FundedClosure;
        else if (prior.Status != item.Status && item.Status == "Administratively Resolved" &&
            item.OriginalOverrun > 0 && item.ReportedOverrun == 0 &&
            snapshot.Trace.Any(e => e.CaseId == item.Id && e.Operation == "deadline.extend"))
            effect = InstitutionalEffect.DeferredOverrunResolution;
        return effect is null ? null : new(effect.Value, prior, item, after.Step,
            before.StateSha256, after.StateSha256);
    }
}
