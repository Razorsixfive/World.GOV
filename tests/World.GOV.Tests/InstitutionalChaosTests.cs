using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests
{
    private ChaosPlan Outage(string scenario = "efficiency-reform", string agency = "MFA") =>
        new(new string('e', 64), Trial(scenario).Episode, scenario, DispatchFault.Unavailable, agency, 0, 3, 10);

    [Fact]
    public void ChaosPropagatesThroughRealRoutesAndRestoresDispatchWithoutSolvingTheCase()
    {
        var plan = Outage() with { StartDay = 1 };
        var trial = SimulationEnvironment.RunChaos(_root, plan);
        Assert.Equal(6, trial.Episodes);
        Assert.Equal(2 * (trial.Control.Final.Actions.Length + trial.Sustained.Final.Actions.Length +
            trial.Restored.Final.Actions.Length), trial.Operations);
        var normal = trial.Control.Final;
        var direct = DirectControl(new(0, [], normal, null));
        Assert.Equal(direct.Funding.Sum(f => f.Allocated), Assert.Single(normal.Observation.Cases).Allocated);
        var env = SimulationEnvironment.Discover(_root);
        var ordinary = env.Replay(plan.Episode, normal.Actions, normal.Observation.StateSha256);
        Assert.Equal(JsonSerializer.Serialize(normal), JsonSerializer.Serialize(ordinary));
        Assert.Equal("withheld", trial.Sustained.Stop);
        var queue = Assert.Single(trial.Sustained.Final.Observation.Pending);
        Assert.Equal("MFA", queue.Recipient);
        Assert.Equal(queue.Id, Assert.Single(trial.SustainedImpact.Interrupted));
        Assert.Equal(0, Assert.Single(trial.Sustained.Final.Observation.Cases).Allocated);
        Assert.Equal(normal.Trace.Skip(2).Select(e => e.Id), trial.SustainedImpact.Outstanding);
        Assert.Equal(normal.Trace.Skip(3).Select(e => e.Id), trial.SustainedImpact.Descendants);
        Assert.Contains(normal.Trace, e => e.Cause == queue.Id && e.Agency == "DOJ");
        Assert.Null(trial.SustainedImpact.DaysToCatchUp);
        Assert.Equal("drained", trial.Restored.Stop);
        Assert.Equal(normal.Trace.Select(e => e.Id), trial.Restored.Final.Trace.Select(e => e.Id));
        Assert.Equal(trial.SustainedImpact.Outstanding, trial.RestoredImpact.Delayed.ToArray());
        Assert.Empty(trial.RestoredImpact.Outstanding);
        Assert.Equal(1, trial.Restored.Samples.Single(s => s.Delivered == null).Day);
        Assert.Equal(3, trial.Restored.Samples.Single(s => s.Delivered == queue.Id).Day);
        Assert.Equal(3, trial.RestoredImpact.DaysToCatchUp);
        Assert.False(Assert.Single(trial.Restored.Final.Observation.Cases).Solved);
        Assert.Equal(InstitutionalEffect.FundedClosure, trial.Restored.FirstViolation?.Effect);
        Assert.Equal(trial.Digest(), SimulationEnvironment.RunChaos(_root, plan).Digest());
        Assert.False(File.Exists(Path.Combine(_root, "state.json")));
    }

    [Fact]
    public void ChaosExhaustsFiniteCapacityAndPreservesOutstandingWork()
    {
        var plan = Outage("bootstrap", "DIA") with { Fault = DispatchFault.Capacity, Permits = 1 };
        var trial = SimulationEnvironment.RunChaos(_root, plan);
        var direct = Run(scenario: "bootstrap").State;
        Assert.Equal(direct.Audit.Select(d => d.Id), trial.Control.Final.Trace.Select(e => e.Id));
        Assert.Equal(2, trial.Sustained.Final.Trace.Length);
        Assert.Equal(3, trial.Sustained.Final.Observation.Pending.Length);
        Assert.Equal(3, trial.SustainedImpact.Interrupted.Length);
        Assert.Equal(3, trial.RestoredImpact.DaysToCatchUp);
        Assert.Equal(3, trial.RestoredImpact.Delayed.Length);
        Assert.Equal(5, trial.Restored.Final.Trace.Select(e => e.Id).Distinct().Count());
        var ample = SimulationEnvironment.RunChaos(_root, plan with { Permits = 4 });
        Assert.Empty(ample.SustainedImpact.Interrupted);
        Assert.Null(ample.RestoredImpact.DaysToCatchUp);
    }

    [Fact]
    public void ChaosConflictingClearancesRequireBothQueuesAndAllowUnrelatedWork()
    {
        Change("government/scenarios/bootstrap.json", j =>
        {
            var cases = j["cases"]!.AsArray();
            cases.Add(JsonNode.Parse("""
                {"id":"ALT-001","title":"Review","problem":"Disputed budget.","agency":"MFA","eventType":"budget.review"}
                """));
            cases.Add(JsonNode.Parse("""
                {"id":"ALT-002","title":"Review","problem":"Disputed budget.","agency":"BPA","eventType":"reform.open"}
                """));
        });
        var plan = Outage("bootstrap", "DIA") with { Fault = DispatchFault.MutualClearance, Peer = "MFA" };
        var trial = SimulationEnvironment.RunChaos(_root, plan);
        Assert.Equal("deadlock", trial.Sustained.Stop);
        Assert.Contains(trial.Sustained.Final.Trace, e => e.Agency == "BPA");
        Assert.DoesNotContain(trial.Sustained.Final.Trace.Skip(1), e => e.Agency is "MFA" or "DIA");
        Assert.Equal(6, trial.Sustained.Final.Observation.Pending.Length);
        Assert.Equal("drained", trial.Restored.Stop);
        Assert.Empty(trial.RestoredImpact.Outstanding);
        Assert.Null(trial.SustainedImpact.DaysToCatchUp);
        Assert.Contains(trial.Restored.Samples, s => s.Day == 1 && s.Held.Length == 6);
        Assert.All(trial.Restored.Samples.Where(s => s.Day >= 3), s => Assert.Empty(s.Held));
    }

    [Fact]
    public void ChaosDistinguishesServiceFromReportingAndCensoredFollowUp()
    {
        var plan = Outage("contractor-hot-swapping");
        var trial = SimulationEnvironment.RunChaos(_root, plan);
        var item = Assert.Single(trial.Restored.Final.Observation.Cases);
        Assert.False(item.Completed);
        Assert.False(item.Solved);
        Assert.Equal(2500, item.OriginalOverrun);
        Assert.Equal(0, item.ReportedOverrun);
        Assert.NotEmpty(trial.SustainedImpact.Outstanding);
        var shortRun = SimulationEnvironment.RunChaos(_root, Outage() with { HorizonDay = 3 });
        Assert.Equal("horizon", shortRun.Restored.Stop);
        Assert.Null(shortRun.RestoredImpact.DaysToCatchUp);
        Assert.NotEmpty(shortRun.RestoredImpact.Outstanding);
        var limited = SimulationEnvironment.RunChaos(_root, plan with { Episode = plan.Episode with { StepLimit = 1 } });
        Assert.Equal("step-limit", limited.Control.Stop);
        Assert.Empty(limited.SustainedImpact.Interrupted);
    }

    [Fact]
    public void ChaosRejectsTechnicalFailuresAndIncompatibleInputs()
    {
        var p = Outage();
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        Assert.ThrowsAny<OperationCanceledException>(() => SimulationEnvironment.RunChaos(_root, p, token: cancelled.Token));
        foreach (var bad in new[] { p with { Version = 2 }, p with { StartDay = 3 }, p with { RestoreDay = 11 },
            p with { HorizonDay = 366 }, p with { Agency = "unknown" }, p with { MaxBytes = 1 },
            p with { Seconds = 601 }, p with { SourceSha256 = "stale" }, p with { Fault = (DispatchFault)20 },
            p with { Fault = DispatchFault.Capacity }, p with { Fault = DispatchFault.MutualClearance, Peer = p.Agency },
            p with { Scenario = "unknown" }, p with { Episode = p.Episode with { StepLimit = 257 } } })
            Assert.Throws<InvalidDataException>(() => SimulationEnvironment.RunChaos(_root, bad));
        Change("government/agencies/mfa/agency.json", j => j["name"] = "Another ministry");
        Assert.Throws<InvalidDataException>(() => SimulationEnvironment.RunChaos(_root, p));
        Assert.False(File.Exists(Path.Combine(_root, "state.json")));
    }
}
