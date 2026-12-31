using System.Text.Json;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests
{
    [Theory]
    [InlineData("simplify", "forms.inspect forms.remove forms.check")]
    [InlineData("safeguard", "forms.inspect forms.refuse forms.protect")]
    [InlineData("confirm", "forms.inspect forms.remove channel.inspect identity.propose identity.decline")]
    [InlineData("backlog", "forms.inspect forms.remove channel.inspect channel.reuse channel.verify")]
    [InlineData("repair", "access.inspect access.open access.test access.retire")]
    [InlineData("renew", "access.inspect access.open access.test access.renew access.expire")]
    [InlineData("unsafe", "access.inspect access.refuse")]
    [InlineData("online", "channel.audit channel.launch channel.verify")]
    [InlineData("duplicate", "channel.audit channel.decline")]
    [InlineData("retention", "channel.audit channel.launch channel.minimize channel.fallback")]
    public void ServiceConsequences(string input, string path)
    {
        var catalog = GovernmentCatalog.LoadServiceV1(_root, input);
        var state = ServiceReview.Demonstrate(catalog);
        Assert.Equal(path.Split(' '), state.Audit.Select(d => d.Operation));
        Assert.Empty(state.Pending);
        Assert.Empty(state.Outbox);
        Assert.All(state.Reports, r => Assert.False(r.ApprovedForPublicRelease));
        var item = Assert.Single(state.Cases);
        Assert.Equal(input is "online" or "backlog", item.ProblemSolved);
        Assert.Equal(item.OriginalDeadline, item.CurrentDeadline);
        Assert.Empty(item.Funding);
        var schema = Path.Combine(_root, "schemas/government-state-v1.schema.json");
        var archive = GovernmentArchive.Pack(state, catalog);
        var restored = GovernmentArchive.Unpack(archive.Index, x => archive.Files[x], catalog, schema);
        Assert.Equal(archive.Index, GovernmentArchive.Pack(restored, catalog).Index);
        Assert.Equal(JsonSerializer.Serialize(state), JsonSerializer.Serialize(ServiceReview.Demonstrate(catalog)));
        var end = state.Audit.Last().Finding!.Measures;
        if (input is "simplify" or "confirm" or "backlog")
        {
            Assert.Equal(2, end["Retired forms"]);
            Assert.Equal(input == "confirm" ? 5 : 2, end["Required steps"]);
            if (input == "confirm")
            {
                Assert.Equal(3, end["Manual confirmations"]);
                Assert.Single(item.Evidence);
                Assert.Equal(2, item.Documents.Count);
                Assert.Equal(1, end["Approved scope revision"]);
            }
        }
        if (input == "safeguard") Assert.Equal(0, end["Retired forms"]);
        if (input is "online" or "retention")
        {
            Assert.Equal(1, state.Audit[1].Finding!.Measures["Online"]);
            Assert.Equal(0, state.Audit[1].Finding!.Measures["Verified completion"]);
            if (input == "retention")
            {
                Assert.Single(item.RetentionReviews);
                Assert.Equal(1, end["Visits required"]);
                Assert.Equal(0, end["Online"]);
            }
        }
        if (input is "repair" or "renew" or "unsafe")
        {
            Assert.Equal(0, end["Temporary access"]);
            Assert.Equal(input == "repair" ? 1 : 0, end["Root repaired"]);
            Assert.Equal(input == "renew" ? 1 : 0, end["Renewals"]);
            Assert.Equal(input == "renew" ? 2 : input == "repair" ? 1 : 0, end["Maintenance days"]);
        }
    }

    [Theory]
    [InlineData("MAS", "confirm", "forms.remove", "registry", "online")]
    [InlineData("MDT", "online", "channel.launch", "broadcast", "repair")]
    [InlineData("MPTS", "repair", "access.open", "clock", "simplify")]
    [InlineData("MPTS", "renew", "access.open", "clock", "online")]
    public void ServicePausePreservesWork(string office, string input, string pending, string emblem, string unaffected)
    {
        var active = GovernmentCatalog.LoadServiceV1(_root, input);
        var paused = GovernmentCatalog.LoadServiceV1(_root, input, office);
        Assert.Empty(ServiceReview.Demonstrate(paused).Cases);
        Assert.Single(ServiceReview.Demonstrate(GovernmentCatalog.LoadServiceV1(_root, unaffected, office)).Cases);
        var state = ServiceReview.Advance(active, new(), Epoch).State;
        Assert.Equal(pending, state.Pending.Single().Type);
        var schema = Path.Combine(_root, "schemas/government-state-v1.schema.json");
        var store = new GovernmentStateStore(Path.Combine(_root, "service.json"), schema, paused);
        var index = paused.Agencies.FindIndex(a => a.Id == office);
        var owner = paused.Agencies[index];
        paused.Agencies[index] = owner with { Enabled = false };
        Assert.Equal(0, ServiceReview.Advance(paused, state, Epoch.AddDays(1)).Operations);
        paused.Agencies[index] = owner;
        AdministrativeEvent? renewal = null;
        while (state.Pending.Count > 0)
        {
            var archive = GovernmentArchive.Pack(state, active);
            var copy = GovernmentArchive.Unpack(archive.Index, path => archive.Files[path], paused, schema);
            state = store.Save(copy, state.Revision);
            var next = state.Pending.First();
            Assert.Equal(0, ServiceReview.Advance(paused, store.Load(), next.At.AddTicks(-1)).Operations);
            var run = ServiceReview.Advance(paused, store.Load(), next.At.AddDays(7));
            Assert.Equal(1, run.Operations);
            Assert.Equal(next, run.State.Audit.Last().Event);
            Assert.Single(run.State.ProcessedEvents, id => id == next.Id);
            Assert.Throws<InvalidOperationException>(() => store.Save(new(), state.Revision));
            Assert.Throws<InvalidOperationException>(() => store.Save(run.State, state.Revision - 1));
            state = run.State;
            if (next.Type == "access.open")
            {
                renewal = Assert.Single(state.Pending, p => p.Type == "access.renew");
                Assert.Equal(Epoch.AddDays(3), renewal.At);
                Assert.Contains("2026-01-04", state.Reports.Last().Body);
            }
            if (next.Type == "access.test")
            {
                if (input == "repair") Assert.DoesNotContain(renewal!, state.Pending);
                else Assert.Equal(renewal, state.Pending.Single());
            }
        }
        state = store.Save(state, state.Revision);
        Assert.Equal(0, ServiceReview.Advance(active, store.Load(), Epoch.AddYears(1)).Operations);
        Assert.Equal(JsonSerializer.Serialize(ServiceReview.Demonstrate(active)), JsonSerializer.Serialize(state with
            { Revision = 0, ProcessedEvents = state.Audit.Select(a => a.Id).ToList() }));
        var output = StaticSiteExporter.Export(ContentCatalog.Load(_root), "export", "succeeded");
        foreach (var catalog in new[] { active, paused })
        {
            var projection = GovernmentProjection.Create(catalog, state, Epoch);
            var roster = Assert.IsType<PublicAgency[]>(projection["agencies.json"]);
            Assert.Equal(11, roster.Length);
            Assert.Equal(emblem, roster.Single(a => a.Id == office).Emblem);
            Assert.Equal(catalog == active, roster.Single(a => a.Id == office).Enabled);
            Assert.All(roster, a => Assert.Equal(0, a.Decisions));
            Assert.DoesNotContain(state.Cases.Single().Id, JsonSerializer.Serialize(projection));
            foreach (var (file, value) in projection)
            {
                var path = Path.Combine(output, "government", file);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, JsonSerializer.Serialize(value, GovernmentCatalog.JsonOptions));
            }
            GovernmentPublicationVerifier.Verify(output, catalog, state, false);
        }
    }

    [Fact]
    public void ServiceRenewalCannotOvertakeDisabledRepairTest()
    {
        var catalog = GovernmentCatalog.LoadServiceV1(_root, "repair");
        var first = ServiceReview.Advance(catalog, new(), Epoch);
        var state = ServiceReview.Advance(catalog, first.State, Epoch.AddDays(1)).State;
        Assert.Equal(new[] { "access.test", "access.renew" }, state.Pending.Select(p => p.Type));
        var index = catalog.Agencies.FindIndex(a => a.Id == "BPA");
        var owner = catalog.Agencies[index];
        catalog.Agencies[index] = owner with { Enabled = false };
        var wait = new GovernmentEngine(catalog).Run(state, null, Epoch.AddDays(7), demonstration: true);
        Assert.Equal(0, wait.Operations);
        Assert.Equal(JsonSerializer.Serialize(state), JsonSerializer.Serialize(wait.State));
        catalog.Agencies[index] = owner;
        Assert.Throws<InvalidOperationException>(() => GovernmentStateStore.Validate(state with
            { Pending = [state.Pending[0], state.Pending[1] with { At = Epoch }] }, catalog));
        var resumed = ServiceReview.Advance(catalog, wait.State, Epoch.AddDays(7));
        Assert.Equal("access.retire", resumed.State.Pending.Single().Type);
        Assert.Equal(Epoch.AddDays(2), resumed.State.LastRunAt);
    }

    [Fact]
    public void ServiceRejectsDriftAndForeignAuthority()
    {
        Assert.Equal(11, Catalog().Agencies.Count);
        Assert.Throws<ArgumentException>(() => GovernmentCatalog.LoadServiceV1(_root, "other"));
        Assert.Throws<ArgumentException>(() => GovernmentCatalog.LoadServiceV1(_root, "confirm", "BPA"));
        Assert.Throws<ArgumentException>(() => GovernmentCatalog.LoadServiceV1(_root, "confirm", "MAS", "MAS"));
        var catalog = GovernmentCatalog.LoadServiceV1(_root, "confirm");
        var state = ServiceReview.Advance(catalog, new(), Epoch).State;
        Assert.Throws<InvalidOperationException>(() => GovernmentStateStore.Validate(state, Catalog()));
        Assert.Throws<InvalidOperationException>(() => GovernmentStateStore.Validate(state, GovernmentCatalog.LoadServiceV1(_root, "backlog")));
        Assert.Throws<InvalidOperationException>(() => new GovernmentEngine(catalog).Run(state, "administrative-closure", Epoch, true));
        Assert.Throws<InvalidOperationException>(() => GovernmentStateStore.Validate(state with { Pending = [] }, catalog));
        Assert.Throws<InvalidOperationException>(() => GovernmentStateStore.Validate(state with { Reports = [state.Reports[0] with { ApprovedForPublicRelease = true }] }, catalog));
        var index = catalog.Agencies.FindIndex(a => a.Id == "MAS");
        var agency = catalog.Agencies[index];
        catalog.Agencies[index] = agency with { Subscriptions = [.. agency.Subscriptions, agency.Subscriptions[0]] };
        Assert.Throws<InvalidOperationException>(() => ServiceReview.Advance(catalog, state, Epoch.AddDays(1)));
        Change("government/agencies/mot/agency.json", json => json["id"] = "MAS");
        Assert.Throws<InvalidOperationException>(() => GovernmentCatalog.LoadServiceV1(_root, "confirm"));
    }
}
