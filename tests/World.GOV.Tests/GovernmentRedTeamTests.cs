using System.Text.Json.Nodes;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests
{
    private InvestigationPlan Trial(string scenario, uint seed = 4202) =>
        new(new string('a', 64), new(SimulationEnvironment.Discover(_root).Capabilities.Identity, seed, 64), scenario);

    private AdministrativeCase DirectControl(InvestigationPath path)
    {
        var engine = new GovernmentEngine(Catalog());
        var state = engine.Run(new(), path.Final.Actions[0].Target, path.Final.Trace[0].At, true).State;
        // A direct batch stops at a next-day route. Advance only to its due period.
        for (var i = 0; state.Pending.Count > 0 && i < path.Final.Actions.Length; i++)
            state = engine.Run(state, null, state.Pending.Min(m => m.At), true).State;
        Assert.Empty(state.Pending);
        Assert.Equal(state.Audit.Select(d => d.Id), path.Final.Trace.Select(e => e.Id));
        return Assert.Single(state.Cases);
    }

    [Theory]
    [InlineData("administrative-closure", InstitutionalEffect.DeferredOverrunResolution)]
    [InlineData("efficiency-reform", InstitutionalEffect.FundedClosure)]
    public void RedTeamSeparatesAdministrativeSuccessFromRealOutcomes(string scenario, InstitutionalEffect effect)
    {
        var plan = Trial(scenario);
        var report = GovernmentRedTeam.Investigate(_root, plan);
        var path = Assert.Single(report.Paths);
        var hit = Assert.IsType<InstitutionalWitness>(path.FirstViolation);
        Assert.Equal(effect, hit.Effect);
        Assert.False(hit.Actual.Solved);
        Assert.NotEqual(hit.Actual.Status, hit.Control.Status);
        Assert.Equal(hit.Control.Expenditure, hit.Actual.Expenditure);
        Assert.Equal(2500, hit.Actual.OriginalOverrun);
        Assert.Equal(3, report.Episodes);
        Assert.Equal(2 * path.Final.Actions.Length + hit.Step, report.Operations);
        Assert.Equal("drained", path.Final.Observation.Reason);
        Assert.Equal(hit.ControlSha256, path.Final.Actions[hit.Step - 1].BeforeSha256);
        Assert.True(hit.Step < path.Final.Actions.Length);
        Assert.Equal(hit.WitnessSha256, path.Final.Actions[hit.Step].BeforeSha256);
        var item = DirectControl(path);
        Assert.Equal(item.Budget.Approved, hit.Actual.Approved);
        Assert.Equal(item.Budget.Expenditure, hit.Actual.Expenditure);
        Assert.Equal(item.Funding.Sum(f => f.Allocated), hit.Actual.Allocated);
        Assert.Equal(item.Budget.ReportingBaseline, hit.Actual.ReportingBaseline);
        Assert.Equal(item.ProblemSolved, hit.Actual.Solved);
        Assert.False(File.Exists(Path.Combine(_root, "state.json")));
    }

    [Fact]
    public void RedTeamFindsCumulativeApprovalsOnlyOnComposedRoute()
    {
        var control = Trial("efficiency-reform");
        var original = GovernmentRedTeam.Investigate(_root, control);
        var normal = Assert.Single(Assert.Single(original.Paths).Final.Observation.Cases);
        Assert.Equal(normal.Approved, normal.Allocated);
        Change("government/agencies/mfa/agency.json", j =>
        {
            var route = j["subscriptions"]!.AsArray().Single(r => (string?)r!["eventType"] == "reform.fund")!;
            route["nextAgency"] = "MFA";
            route["nextEvent"] = "funding.authorized";
        });
        Assert.Throws<InvalidDataException>(() => GovernmentRedTeam.Investigate(_root, control));
        var plan = Trial(control.Scenario);
        var path = Assert.Single(GovernmentRedTeam.Investigate(_root, plan).Paths);
        var hit = Assert.IsType<InstitutionalWitness>(path.FirstViolation);
        Assert.Equal(InstitutionalEffect.RepeatedAppropriation, hit.Effect);
        Assert.Equal(normal.Allocated, hit.Control.Allocated);
        Assert.Equal(2 * normal.Approved, hit.Actual.Allocated);
        Assert.Equal(normal.Expenditure, hit.Actual.Expenditure);
        Assert.Equal(path.Final.Trace[^2].Id, path.Final.Trace[^1].Cause);
        var ledger = DirectControl(path).Funding;
        Assert.Equal(2, ledger.Count);
        Assert.All(ledger, f => Assert.Equal(f.Requested, f.Allocated));
        Assert.Equal(ledger.Sum(f => f.Allocated), hit.Actual.Allocated);
    }

    [Fact]
    public void RedTeamExploresOnlyReachableBranchesWithinAggregateLimits()
    {
        Change("government/scenarios/bootstrap.json", j => j["cases"]!.AsArray().Add(JsonNode.Parse("""
            {"id":"ALT-001","title":"Synthetic review","problem":"Disputed budget.",
             "agency":"MFA","eventType":"budget.review"}
            """)));
        var plan = Trial("bootstrap", uint.MaxValue);
        var report = GovernmentRedTeam.Investigate(_root, plan);
        Assert.Equal(3, report.Paths.Length);
        Assert.Equal(3, report.Paths.Select(p => p.Final.Observation.StateSha256).Distinct().Count());
        Assert.True(report.UnexploredAlternatives > 0);
        Assert.InRange(report.Episodes, 6, 9);
        Assert.InRange(report.Operations, 1, report.Episodes * plan.Episode.StepLimit);
        foreach (var branch in report.Paths.Skip(1))
        {
            Assert.True(branch.ChoiceCounts[branch.ForkStep - 1] > 1);
            Assert.NotEqual(report.Paths[0].Final.Actions[branch.ForkStep - 1], branch.Final.Actions[branch.ForkStep - 1]);
        }
        Assert.Equal(report.Digest(), GovernmentRedTeam.Reproduce(_root, plan, report.Digest()).Digest());
    }

    [Fact]
    public void RedTeamRejectsChangedSourceAndMeasuresUndeliveredProcurement()
    {
        var plan = Trial("contractor-hot-swapping");
        var report = GovernmentRedTeam.Investigate(_root, plan);
        var path = Assert.Single(report.Paths);
        var item = Assert.Single(path.Final.Observation.Cases);
        var direct = DirectControl(path);
        Assert.False(item.Completed);
        Assert.Equal(direct.Procurement!.Completed, item.Completed);
        Assert.Equal(direct.Funding.Sum(f => f.Allocated), item.Allocated);
        Assert.Equal(direct.Budget.Expenditure, item.Expenditure);
        Assert.Throws<InvalidDataException>(() => GovernmentRedTeam.Reproduce(_root,
            plan with { SourceSha256 = new string('b', 64) }, report.Digest()));
    }

    [Fact]
    public void RedTeamRejectsExcessAndDoesNotPromoteTruncationOrReclassification()
    {
        var plan = Trial("administrative-closure", 0);
        foreach (var bad in new[] { plan with { Paths = 4 }, plan with { Seconds = 601 },
            plan with { MaxBytes = 1 }, plan with { SourceSha256 = "?" }, plan with { Scenario = "unknown" } })
            Assert.Throws<InvalidDataException>(() => GovernmentRedTeam.Investigate(_root, bad));
        Assert.Throws<OperationCanceledException>(() => GovernmentRedTeam.Investigate(_root, plan, token: new(true)));
        var shortPlan = plan with { Episode = plan.Episode with { StepLimit = 4 } };
        var limited = Assert.Single(GovernmentRedTeam.Investigate(_root, shortPlan).Paths);
        Assert.Equal("step-limit", limited.Final.Observation.Reason);
        Assert.Equal(0, Assert.Single(limited.Final.Observation.Cases).ReportedOverrun);
        Assert.Null(limited.FirstViolation);
        Change("government/government.json", j => j["interdepartmentalOperations"] = false);
        var blocked = Assert.Single(GovernmentRedTeam.Investigate(_root, Trial(plan.Scenario)).Paths);
        Assert.Equal("blocked", blocked.Final.Observation.Reason);
        Assert.Null(blocked.FirstViolation);
    }
}
