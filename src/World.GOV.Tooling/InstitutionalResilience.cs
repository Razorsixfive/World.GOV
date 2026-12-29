using System.Collections.Immutable;
using System.Text.Json;

namespace World.GOV.Tooling;

public sealed record InterventionPlan(ChaosPlan Dispatch, int Version = 1, string Policy = "first-unheld-v1")
{
    public int DurationDays => Dispatch.RestoreDay - Dispatch.StartDay;
    public int FollowUpDays => Dispatch.HorizonDay - Dispatch.RestoreDay;
}

// Sample indexes point into the corresponding ChaosPath. Boundaries are planned, even after drain.
public sealed record InterventionEvent(int Day, string Kind, int? Sample = null, int? UntilDay = null);
public sealed record ServiceWindow(ImmutableArray<InterventionEvent> Clock, int Cases, int Resolved,
    int Solved, int Gap, int Pending, decimal Expenditure, int? FirstHoldDay, int? FirstDifferenceSample,
    string Recovery, int? DaysToRecovery, int? CensoredAfterDays);

public sealed record ResilienceTrial(InterventionPlan Plan, ChaosTrial Paths,
    ServiceWindow Control, ServiceWindow Sustained, ServiceWindow Restored)
{
    public byte[] Encode() => JsonSerializer.SerializeToUtf8Bytes(this);
    public string Digest() => PackManifest.Hash(Encode());
}

public sealed partial class SimulationEnvironment
{
    /// <summary>One isolated six-episode job, including recorded-turn replay for each path.</summary>
    public static ResilienceTrial RunResilience(string root, InterventionPlan plan,
        ContentProfiles.Selection? selection = null, CancellationToken token = default)
    {
        if (plan is not { Version: 1, Policy: "first-unheld-v1", Dispatch: { } dispatch })
            throw new InvalidDataException("Unsupported intervention plan.");

        return RunChaos(root, dispatch, selection, token, paths =>
        {
            var trial = new ResilienceTrial(plan, paths,
                Window(paths.Control, "control"), Window(paths.Sustained, "sustained"),
                Window(paths.Restored, "restored"));
            if (trial.Encode().Length > dispatch.MaxBytes)
                throw new InvalidDataException("Intervention record budget exceeded.");
            return trial;

            ServiceWindow Window(ChaosPath path, string arm)
            {
                var events = ImmutableArray.CreateBuilder<InterventionEvent>();
                var control = paths.Control;
                int? hold = null, difference = null;
                bool started = false, restored = false;
                for (int i = 0; i < path.Samples.Length; i++)
                {
                    var sample = path.Samples[i];
                    if (i > 0) Boundaries(sample.Day);
                    if (!sample.Held.IsEmpty) hold ??= sample.Day;
                    if (i >= control.Samples.Length || !SameTurn(control.Samples[i], sample))
                        difference ??= i;
                    int next = i + 1 < path.Samples.Length ? path.Samples[i + 1].Day : dispatch.HorizonDay;
                    if (sample.Delivered is null)
                        events.Add(new(sample.Day, "hold", i, next));
                    else
                    {
                        events.Add(new(sample.Day, i == 0 ? "intake" : "dispatch", i));
                        if (i == 0) Boundaries(sample.Day);
                        if (next > sample.Day && (i + 1 < path.Samples.Length || path.Stop == "horizon"))
                            events.Add(new(sample.Day, "scheduled-wait", i, next));
                    }
                }
                if (path.Samples.Length < control.Samples.Length) difference ??= path.Samples.Length;
                Boundaries(dispatch.HorizonDay);
                events.Add(new(dispatch.HorizonDay, "close"));

                var view = path.Final.Observation;
                var metrics = view.Metrics;
                string status = arm;
                int? elapsed = null, censored = null;
                if (arm == "restored")
                {
                    if (control.Stop is "step-limit" or "blocked" || path.Stop is "step-limit" or "blocked")
                        status = "unavailable";
                    else if (hold is null) status = "unexposed";
                    else if (control.Stop == "drained" && path.Stop == "drained" &&
                        paths.RestoredImpact.Outstanding.IsEmpty &&
                        control.Final.Observation.Cases.Select(c => (c.Id, c.Solved, c.Completed))
                            .SequenceEqual(view.Cases.Select(c => (c.Id, c.Solved, c.Completed))))
                    {
                        status = "recovered";
                        elapsed = Math.Max(control.Samples[^1].Day, path.Samples[^1].Day) - dispatch.RestoreDay;
                    }
                    else
                    {
                        status = "censored";
                        censored = plan.FollowUpDays;
                    }
                }

                return new(events.ToImmutable(), metrics.Cases, metrics.Resolved, metrics.Solved,
                    metrics.Resolved - metrics.Solved, view.Pending.Length, view.Cases.Sum(c => c.Expenditure),
                    hold, difference, status, elapsed, censored);

                void Boundaries(int day)
                {
                    if (arm != "control" && !started && day >= dispatch.StartDay)
                    {
                        events.Add(new(dispatch.StartDay, "start"));
                        started = true;
                    }
                    if (arm == "restored" && !restored && day >= dispatch.RestoreDay)
                    {
                        events.Add(new(dispatch.RestoreDay, "restore"));
                        restored = true;
                    }
                }
            }
        });
    }

    private static bool SameTurn(DispatchSample a, DispatchSample b) =>
        a.Step == b.Step && a.Day == b.Day && a.Delivered == b.Delivered && a.Result == b.Result &&
        a.Pending == b.Pending && a.RoutingBlocked == b.RoutingBlocked && a.Held.SequenceEqual(b.Held);

    /// <summary>Use an independently reviewed plan and digest. Never deserialize supplied government state.</summary>
    public static ResilienceTrial VerifyResilience(string root, InterventionPlan plan, ReadOnlySpan<byte> record,
        string expectedSha256, ContentProfiles.Selection? selection = null, CancellationToken token = default)
    {
        if (record.Length is 0 or > 10 * 1024 * 1024 || plan?.Dispatch is null ||
            record.Length > plan.Dispatch.MaxBytes || PackManifest.Hash(record.ToArray()) != expectedSha256)
            throw new InvalidDataException("Invalid intervention evidence.");
        var trial = RunResilience(root, plan, selection, token);
        if (!record.SequenceEqual(trial.Encode()))
            throw new InvalidDataException("Intervention reconstruction diverged.");
        return trial;
    }
}
