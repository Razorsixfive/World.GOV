using System.Text.Json;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests
{
    [Fact]
    public async Task LegacyPeriodTrace()
    {
        EnablePublication();
        Change("government/government.json", json => json.Remove("monthlyCounterReviews"));
        var catalog = Catalog();
        var state = new GovernmentState();
        foreach (var at in new[] { Epoch, Epoch.AddMonths(1) })
        {
            state = GovernmentScheduler.Run(catalog, state, at, true).State;
            var count = state.Cases.Count;
            state = GovernmentScheduler.Run(catalog, state, at, true).State;
            Assert.Equal(5, state.Cases.Count - count);
            Assert.Equal(0, GovernmentScheduler.Run(catalog, state, at, true).Operations);
            for (var day = 1; day <= 7; day++)
                state = new GovernmentEngine(catalog).Run(state, null, at.AddDays(day), true).State;
        }
        var ids = state.Audit.Where(d => d.Event.Type is "intelligence.periodic" or "application.file")
            .Select(d => d.Event.CaseId).ToArray();
        Assert.Equal(6, ids.Length);
        var stub = new GitHubStub();
        // Each daily publication gets a fresh request budget.
        for (var day = 0; day < 16; day++)
            state = await Client(stub).PublishAsync(state, Epoch.AddMonths(2).AddDays(day), true);
        var portal = await Portal(state);
        var manifest = await portal.ReadOperationsManifestAsync(default);
        var (rows, pages) = await portal.ReadPressAsync(1, manifest.Reports, default);
        var press = rows.ToList();
        for (var page = 2; page <= pages; page++)
            press.AddRange((await portal.ReadPressAsync(page, manifest.Reports, default)).Item1);
        var trace = state.Audit.Where(d => ids.Contains(d.Event.CaseId)).Select(d =>
        {
            var report = state.Reports.Single(r => r.Id == GovernmentEngine.StableId(d.Id, "report"));
            Assert.Contains(d.Id, state.ProcessedEvents);
            Assert.Contains(press, p => p.Id == report.Id && p.Operation == d.Operation);
            var variants = catalog.Agencies.Single(a => a.Id == report.Agency).ReportVariants
                .Where(v => v.Operation == d.Operation).OrderBy(v => v.Id, StringComparer.Ordinal).ToArray();
            var variant = variants.Length == 0 ? "default" : variants[Convert.ToUInt32(GovernmentEngine.StableId(d.Id)[4..12], 16) % variants.Length].Id;
            return new { d, report, variant, receipt = state.Outbox.Single(o => o.Id == report.Id).RemoteUrl };
        }).ToArray();
        Assert.Equal(20, trace.Length);
        Assert.Equal(6, trace.Select(x => x.receipt).Distinct().Count());
        Assert.All(trace, x => Assert.NotNull(x.receipt));
        Assert.All(state.Cases.Where(c => ids.Contains(c.Id)), c => Assert.False(c.ProblemSolved));
        Assert.Equal(2, trace.Count(x => x.d.Finding?.Measures.GetValueOrDefault("Reported service healthy") == 1 &&
            x.d.Finding.Measures["Underlying service available"] == 0));
        var json = JsonSerializer.Serialize(trace, GovernmentCatalog.JsonOptions).ReplaceLineEndings("\n");
        Assert.Equal("b124f562d065e1b24a9b75a66d5432f479ef76806cff1cd053914bedacddf0c8",
            Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(json))));
    }

    [Fact]
    public void MonthlyOverflowExpiresAcrossBoundary()
    {
        var catalog = Catalog();
        var last = Epoch.AddMonths(1).AddDays(-1);
        var first = GovernmentScheduler.Run(catalog, new(), last, true).State;
        var id = GovernmentEngine.StableId("BPA", "monthly", "202601", "application.file");
        Assert.DoesNotContain(first.Cases, x => x.Id == id);
        Assert.Contains(GovernmentScheduler.Run(catalog, first, last, true).State.Cases, x => x.Id == id);
        var february = GovernmentScheduler.Run(catalog, first, last.AddDays(1), true).State;
        Assert.DoesNotContain(GovernmentScheduler.Run(catalog, february, last.AddDays(1), true).State.Cases, x => x.Id == id);
    }

    [Theory]
    [InlineData("brief", "permit.inspect scope.defend permit.correct permit.verify")]
    [InlineData("register", "permit.inspect scope.propose scope.reject permit.correct permit.verify")]
    [InlineData("recurring", "permit.inspect scope.propose scope.narrow scope.allocate scope.accept scope.review permit.correct permit.verify")]
    public void PermitEvidenceAndDeliverySurviveRestart(string request, string path)
    {
        var catalog = GovernmentCatalog.LoadPermitV1(_root, request);
        Assert.Equal(8, catalog.Agencies.Count);
        Assert.False(catalog.Configuration.GitHubWrites);
        var schema = Path.Combine(_root, "schemas/government-state-v1.schema.json");
        var store = new GovernmentStateStore(Path.Combine(_root, "private.json"), schema, catalog);
        var state = store.Load();
        var steps = path.Split(' ');
        for (var i = 0; i < steps.Length; i++)
        {
            var at = Epoch.AddDays(i);
            var run = PermitReview.Advance(catalog, state, at);
            Assert.Equal(1, run.Operations);
            Assert.Equal(JsonSerializer.Serialize(run), JsonSerializer.Serialize(PermitReview.Advance(catalog, store.Load(), at)));
            var saved = store.Save(run.State, state.Revision);
            Assert.Throws<InvalidOperationException>(() => store.Save(run.State, state.Revision));
            state = store.Load();
            Assert.Equal(JsonSerializer.Serialize(saved), JsonSerializer.Serialize(state));
            Assert.Equal(0, PermitReview.Advance(catalog, state, at).Operations);
            Assert.Equal(steps[i], state.Audit.Last().Operation);
            Assert.Equal(i == steps.Length - 1, state.Cases.Single().ProblemSolved);
            Assert.Empty(state.Outbox);
            Assert.False(state.Reports.Last().ApprovedForPublicRelease);
            if (steps[i] == "scope.reject") Assert.Equal("permit.correct", state.Pending.Single().Type);
            if (steps[i] == "scope.narrow") Assert.Empty(state.Cases.Single().Funding);
            if (steps[i] == "scope.accept")
            {
                Assert.Equal("scope.review", state.Pending.Single().Type);
                Assert.Equal(at.AddDays(1), state.Pending.Single().At);
                Assert.Contains("The typo remains in service.", state.Reports.Last().Body);
            }
        }
        Assert.Throws<InvalidOperationException>(() => store.Save(new(), state.Revision));
        Assert.Equal(JsonSerializer.Serialize(state with { Revision = 0 }),
            JsonSerializer.Serialize(PermitReview.Demonstrate(catalog)));
        var item = state.Cases.Single();
        Assert.Equal(2, item.Documents.Count);
        Assert.NotEqual(item.Documents[0].Body, item.Documents[1].Body);
        Assert.Equal(item.Evidence.Single().Provenance, item.Documents[1].Body);
        Assert.Equal(item.OriginalDeadline, item.CurrentDeadline);
        Assert.Equal(request == "recurring" ? 2 : 0, item.Funding.Sum(x => x.Allocated));
        Assert.Equal(item.Funding.Sum(x => x.Allocated), state.Audit.Last().Finding!.Measures["Pilot spend"]);
        var archive = GovernmentArchive.Pack(state, catalog);
        var copy = GovernmentArchive.Unpack(archive.Index, x => archive.Files[x], catalog, schema);
        Assert.Equal(archive.Index, GovernmentArchive.Pack(copy, catalog).Index);
        Assert.Equal(JsonSerializer.Serialize(state with { ProcessedEvents = state.ProcessedEvents.Order(StringComparer.Ordinal).ToList() }),
            JsonSerializer.Serialize(copy));
        Assert.Throws<InvalidOperationException>(() => GovernmentStateStore.Validate(state, Catalog()));
    }

    [Fact]
    public void PermitRejectsInventionReassignmentAndStaleProposals()
    {
        var catalog = GovernmentCatalog.LoadPermitV1(_root, "recurring");
        var state = new GovernmentState();
        for (var i = 0; i < 4; i++) state = PermitReview.Advance(catalog, state, Epoch.AddDays(i)).State;
        var item = state.Cases.Single();
        void Reject(AdministrativeCase changed)
        {
            state.Cases[0] = changed;
            Assert.Throws<InvalidOperationException>(() => PermitReview.Advance(catalog, state, Epoch.AddDays(4)));
            state.Cases[0] = item;
        }
        Reject(item with { OriginalProblem = "Create a national register." });
        Reject(item with { ProblemSolved = true });
        Reject(item with { Funding = [item.Funding.Single() with { Agency = "MSC" }] });
        Reject(item with { Funding = [item.Funding.Single() with { Allocated = 0 }] });
        Reject(item with { Evidence = [item.Evidence.Single() with { Provenance = "Invented" }] });
        Reject(item with { CurrentDeadline = item.CurrentDeadline.AddDays(1) });
        Assert.Throws<InvalidOperationException>(() => new GovernmentEngine(catalog).Run(state, "bootstrap", Epoch, true));
        var next = state.Pending.Single();
        state.Pending[0] = next with { At = next.At.AddDays(1) };
        Assert.Throws<InvalidOperationException>(() => PermitReview.Advance(catalog, state, next.At));
        state.Pending[0] = next with { Recipient = "MSC", Type = "scope.propose" };
        Assert.Throws<InvalidOperationException>(() => PermitReview.Advance(catalog, state, next.At));
        state.Pending[0] = next;
        Assert.Throws<InvalidOperationException>(() => PermitReview.Advance(GovernmentCatalog.LoadPermitV1(_root, "register"), state, next.At));
        state.Reports[0] = state.Reports[0] with { Body = "Delivered." };
        Assert.Throws<InvalidOperationException>(() => PermitReview.Advance(catalog, state, next.At));
    }
}
