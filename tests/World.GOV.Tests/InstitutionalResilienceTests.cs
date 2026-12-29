using System.Text;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests
{
    [Fact]
    public void ResilienceOrdersClockAndReplaysCapacityIncludingIntakeAndRestorationTies()
    {
        var loss = Outage("bootstrap", "DIA") with { Fault = DispatchFault.Capacity, Permits = 1 };
        var plan = new InterventionPlan(loss);
        var trial = SimulationEnvironment.RunResilience(_root, plan);
        Assert.Equal(3, plan.DurationDays);
        Assert.Equal(7, plan.FollowUpDays);
        Assert.Equal(5, trial.Control.Cases);
        Assert.Null(trial.Control.FirstDifferenceSample);
        Assert.Equal(2, trial.Restored.FirstDifferenceSample);
        Assert.Equal(0, trial.Restored.FirstHoldDay);
        Assert.Equal(3, trial.Sustained.Pending);
        Assert.Equal("recovered", trial.Restored.Recovery);
        Assert.Equal(0, trial.Restored.DaysToRecovery);
        Assert.Null(trial.Restored.CensoredAfterDays);
        Assert.Equal(3, trial.Paths.RestoredImpact.DaysToCatchUp);
        Assert.Equal(new[] { "intake", "start", "dispatch", "hold", "restore", "dispatch",
            "dispatch", "dispatch", "close" }, trial.Restored.Clock.Select(e => e.Kind));
        Assert.Equal(new InterventionEvent(0, "hold", 2, 3), trial.Restored.Clock[3]);
        Assert.Equal(10, trial.Sustained.Clock.Single(e => e.Kind == "hold").UntilDay);
        Assert.Equal(trial.Digest(), SimulationEnvironment.VerifyResilience(_root, plan,
            trial.Encode(), trial.Digest()).Digest());
        var ample = SimulationEnvironment.RunResilience(_root, new(loss with { Permits = 4 }));
        Assert.Equal("unexposed", ample.Restored.Recovery);
        Assert.Null(ample.Restored.DaysToRecovery);
        Assert.Null(ample.Restored.FirstDifferenceSample);
        Assert.Throws<InvalidDataException>(() =>
            SimulationEnvironment.RunResilience(_root, new(loss with { Permits = 257 })));
        Assert.Throws<InvalidDataException>(() =>
            SimulationEnvironment.VerifyResilience(_root, ample.Plan, trial.Encode(), trial.Digest()));
    }

    [Fact]
    public void ResilienceCensorsAtCloseAndSeparatesRecoveryFromSolving()
    {
        var p = Outage() with { StartDay = 1 };
        var shortRun = SimulationEnvironment.RunResilience(_root, new(p with { HorizonDay = 3 }));
        Assert.Equal("censored", shortRun.Restored.Recovery);
        Assert.Null(shortRun.Restored.DaysToRecovery);
        Assert.Equal(0, shortRun.Restored.CensoredAfterDays);
        Assert.NotEmpty(shortRun.Paths.RestoredImpact.Outstanding);
        Assert.Equal("close", shortRun.Restored.Clock[^1].Kind);
        Assert.All(shortRun.Restored.Clock, e => Assert.InRange(e.UntilDay ?? e.Day, e.Day, 3));
        var trial = SimulationEnvironment.RunResilience(_root, new(p));
        Assert.Equal("recovered", trial.Restored.Recovery);
        Assert.Equal(1, trial.Restored.DaysToRecovery);
        Assert.Equal(1, trial.Restored.Resolved);
        Assert.Equal(1, trial.Restored.Gap);
        Assert.Equal(0, trial.Restored.Solved);
        Assert.Equal(trial.Control.Expenditure, trial.Restored.Expenditure);
        Assert.Contains(trial.Restored.Clock, e => e.Kind == "scheduled-wait");
        var limited = SimulationEnvironment.RunResilience(_root, new(p with
            { Episode = p.Episode with { StepLimit = 1 } }));
        Assert.Equal("unavailable", limited.Restored.Recovery);
        Assert.Null(limited.Restored.CensoredAfterDays);
    }

    [Fact]
    public void ResilienceRejectsDriftAndDoesNotMutateTheLiveEpisode()
    {
        var p = new InterventionPlan(Outage("contractor-hot-swapping"));
        var live = SimulationEnvironment.Discover(_root);
        var before = live.Reset(p.Dispatch.Episode);
        var trial = SimulationEnvironment.RunResilience(_root, p);
        Assert.Contains(trial.Paths.Control.Samples, s =>
            s.Result is { Status: "Administratively Resolved", Solved: false, Completed: false });
        Assert.Equal("Under Investigation", Assert.Single(trial.Paths.Control.Final.Observation.Cases).Status);
        Assert.Equal(0, trial.Control.Gap);
        Assert.Equal(0, trial.Control.Solved);
        Assert.True(trial.Control.Expenditure > 0);
        var record = trial.Encode();
        var digest = trial.Digest();
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        Assert.ThrowsAny<OperationCanceledException>(() =>
            SimulationEnvironment.RunResilience(_root, p, token: cancelled.Token));
        foreach (var bad in new[] { p with { Version = 2 }, p with { Policy = "other" },
            p with { Dispatch = p.Dispatch with { RestoreDay = 0 } } })
            Assert.Throws<InvalidDataException>(() => SimulationEnvironment.RunResilience(_root, bad));
        // The byte ceiling itself occurs twice in the compact evidence.
        var size = record.Length;
        int prior;
        do
        {
            prior = size;
            var dispatch = p.Dispatch with { MaxBytes = prior };
            size = (trial with { Plan = new(dispatch), Paths = trial.Paths with { Plan = dispatch } }).Encode().Length;
        } while (size != prior);
        Assert.Equal(size, SimulationEnvironment.RunResilience(_root,
            new(p.Dispatch with { MaxBytes = size })).Encode().Length);
        Assert.Throws<InvalidDataException>(() =>
            SimulationEnvironment.RunResilience(_root, new(p.Dispatch with { MaxBytes = size - 1 })));
        Assert.Throws<InvalidDataException>(() => SimulationEnvironment.VerifyResilience(_root, p, record[..^1], digest));
        var json = Encoding.UTF8.GetString(record);
        foreach (var altered in new[] { json.Insert(1, "\"unknown\":1,"), json.Insert(1, "\"Plan\":{},"),
            json.Replace("\"restore\"", "\"start\""), json.Replace("\"BeforeSha256\":\"", "\"BeforeSha256\":\"0") })
        {
            var bytes = Encoding.UTF8.GetBytes(altered);
            Assert.Throws<InvalidDataException>(() =>
                SimulationEnvironment.VerifyResilience(_root, p, bytes, PackManifest.Hash(bytes)));
        }
        Assert.Equal(before, live.Snapshot().Observation);
        Assert.Equal(digest, trial.Digest());
        Assert.False(File.Exists(Path.Combine(_root, "state.json")));
    }
}
