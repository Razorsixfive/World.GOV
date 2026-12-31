using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests
{
    [Fact]
    public void MonthlyCounterDefaultsReferAllFourOfficesWithoutResearch()
    {
        Change("government/government.json", json => { json["enabled"] = true; json["scheduledOperations"] = true; });
        var catalog = Catalog();
        Assert.True(catalog.Configuration.MonthlyCounterReviews);
        Assert.Null(catalog.Configuration.CounterPolicy);
        var state = new GovernmentState();
        foreach (var month in new[] { Epoch, Epoch.AddMonths(1) })
        {
            var prefix = $"COUNTER-{month:yyyyMM}-";
            for (int day = 0; day < 12; day++)
            {
                var at = month.AddDays(day).ToOffset(TimeSpan.FromHours(-5));
                state = GovernmentScheduler.Run(catalog, state, at).State;
                state = GovernmentScheduler.Run(catalog, state, at).State;
            }
            var cases = state.Cases.Where(c => c.Id.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
            Assert.Equal(4, cases.Length);
            foreach (var office in new[] { "MSC", "MAS", "MPTS", "MDT" })
            {
                var item = Assert.Single(cases, c => c.Id.StartsWith(prefix + office + "-", StringComparison.Ordinal));
                var referral = Assert.Single(state.Audit, d => d.Event.CaseId == item.Id && d.Event.Depth == 1);
                Assert.Equal("BPA", referral.Event.Sender);
                Assert.Equal(office, referral.Event.Recipient);
                Assert.NotNull(referral.Finding);
            }
            Assert.DoesNotContain(state.Pending, e => e.CaseId.StartsWith(prefix, StringComparison.Ordinal));
        }
        Change("government/government.json", json => json["monthlyCounterReviews"] = false);
        var paused = GovernmentScheduler.Run(Catalog(), state, Epoch.AddMonths(2)).State;
        Assert.Equal(8, paused.Cases.Count(c => c.Id.StartsWith("COUNTER-")));
    }

    [Fact]
    public void CounterPriorityNeedsOwnerApprovalActivationAndTwoLiveChoices()
    {
        const string scenario = "counter-mas-mdt";
        var catalog = Catalog();
        var proposal = new CounterCandidate("dispatch-1", 1, "counter-dispatch-v1", "dispatch", "run-1",
            new string('a', 64), new string('b', 64), "first", "unknown", new string('c', 64),
            scenario, "COUNTER-MAS-MDT-ONLINE", "MDT", "channel.launch", "en-US", "MDT");
        var text = proposal with { Id = "aside", Category = "caption", Output = "The stamps await a digital future." };
        CounterApproval Approve(CounterCandidate c) => new(c, CounterPolicyReview.Evaluate(catalog, c),
            catalog.Configuration.Executive.Holder, Epoch);
        var decision = Approve(proposal);
        var caption = Approve(text);
        GovernmentCatalog Configure(CounterApproval[] approved, string[] active, string[] revoked)
        {
            Change("government/government.json", json => json["counterPolicy"] =
                JsonSerializer.SerializeToNode(new CounterPolicy([scenario], [.. approved], [.. active], [.. revoked]), GovernmentCatalog.JsonOptions));
            return Catalog();
        }
        Assert.Throws<InvalidDataException>(() => Approve(text with { Output = "<script>" }));
        Assert.Throws<InvalidDataException>(() => Approve(proposal with { Operation = "scope.allocate" }));
        Assert.Throws<InvalidDataException>(() => Approve(proposal with { Contract = "future" }));
        Assert.NotEmpty(Configure([], [decision.Digest], []).Errors);
        Assert.NotEmpty(Configure([decision with { Owner = "other" }], [], []).Errors);
        Assert.NotEmpty(Configure([decision with { Candidate = proposal with { Version = 2 } }], [], []).Errors);
        Assert.NotEmpty(Configure([decision], [decision.Digest], [decision.Digest]).Errors);
        var approved = Configure([decision, caption], [], []);
        var state = new GovernmentEngine(approved).Run(new(), scenario, Epoch, true).State;
        GovernmentState Advance(GovernmentCatalog c) => new GovernmentEngine(c).Run(state, null, Epoch.AddDays(1), true).State;
        var baseline = Advance(approved);
        Assert.Equal("MAS", baseline.Audit[2].Event.Recipient);
        var active = Configure([decision, caption], [decision.Digest, caption.Digest], []);
        var actual = Advance(active);
        Assert.Equal("MDT", actual.Audit[2].Event.Recipient);
        Assert.Contains(decision.Digest, actual.Audit[2].Explanation);
        Assert.Contains(text.Output, actual.Reports[2].Body);
        Assert.Equal(JsonSerializer.Serialize(actual), JsonSerializer.Serialize(Advance(active)));
        var revoked = Configure([decision, caption], [], [decision.Digest, caption.Digest]);
        Assert.Equal(JsonSerializer.Serialize(baseline), JsonSerializer.Serialize(Advance(revoked)));
        GovernmentStateStore.Validate(actual, revoked);
        var unrelated = new GovernmentEngine(active).Run(new(), "counter-online", Epoch, true).State;
        var single = new GovernmentEngine(active).Run(unrelated, null, Epoch.AddDays(1), true).State;
        Assert.DoesNotContain(text.Output, single.Reports.Last().Body);
        var reusable = Approve(proposal with { Category = "preference", Model = "local/model:small" });
        var alternate = Configure([reusable], [reusable.Digest], []);
        var engine = new GovernmentEngine(alternate);
        var other = engine.Run(new(), "counter-msc-mdt", Epoch, true).State;
        var chosen = engine.Run(other, null, Epoch.AddDays(1), true).State;
        Assert.Contains(reusable.Digest, chosen.Audit[2].Explanation);
        Assert.Equal("MDT", chosen.Audit[2].Event.Recipient);
        var tampered = engine.Run(new(), "counter-recurring", Epoch, true).State;
        tampered.Audit[0] = tampered.Audit[0] with { Finding = null };
        Assert.Throws<InvalidOperationException>(() => GovernmentStateStore.Validate(tampered, alternate));
        var scheduled = GovernmentScheduler.Run(active, new(), Epoch.AddDays(3), true).State;
        for (int i = 0; i < 6; i++)
            scheduled = GovernmentScheduler.Run(active, scheduled, Epoch.AddDays(3), true).State;
        Assert.Equal(6, scheduled.Cases.Count(c => c.Id.StartsWith("COUNTER-")));
    }

    [Fact]
    public void CounterRostersAndRenewalsStayWithinReviewedRoutes()
    {
        var catalog = Catalog();
        Assert.Equal(11, catalog.Agencies.Select(a => a.Id).Distinct().Count());
        foreach (var plan in catalog.Scenarios.Where(s => s.Id.StartsWith("counter-")))
        {
            var engine = new GovernmentEngine(catalog);
            var state = engine.Run(new(), plan.Id, Epoch, true).State;
            for (var i = 1; i <= 8 && state.Pending.Count != 0; i++)
                state = engine.Run(state, null, Epoch.AddDays(i), true).State;
            Assert.Empty(state.Pending);
            Assert.All(state.Audit, a => Assert.NotNull(a.Finding));
            if (plan.Id == "counter-repair") Assert.Equal("access.retire", state.Audit.Last().Operation);
            if (plan.Id == "counter-recurring")
            {
                Assert.Equal(2, state.Cases.Single().Funding.Single().Allocated);
                Assert.Single(state.Cases.Single().DeadlineRevisions);
                Assert.Equal(2, state.Audit.Last().Finding!.Measures["Pilot spend"]);
            }
            if (plan.Id == "counter-unfunded")
            {
                Assert.Equal(0, state.Cases.Single().Funding.Single().Allocated);
                Assert.Contains(state.Audit, a => a.Operation == "scope.reject");
                Assert.DoesNotContain(state.Audit, a => a.Operation == "scope.accept");
                Assert.True(state.Cases.Single().ProblemSolved);
            }
        }
        Change("government/agencies/mas/agency.json", json => json["enabled"] = false);
        var disabled = Catalog();
        Assert.Empty(new GovernmentEngine(disabled).Run(new(), "counter-simplify", Epoch, true).State.Cases);
        Assert.Single(new GovernmentEngine(disabled).Run(new(), "counter-online", Epoch, true).State.Cases);
    }
}
