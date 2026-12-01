using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests
{
    private GovernmentState CompleteReview(string scenario, GovernmentCatalog? catalog = null)
    {
        catalog ??= Catalog();
        Assert.True(catalog.Errors.Count == 0, string.Join(Environment.NewLine, catalog.Errors));
        var engine = new GovernmentEngine(catalog);
        var run = engine.Run(new(), scenario, Epoch, demonstration: true);
        Assert.NotEmpty(run.State.Pending);
        Assert.Equal(0, engine.Run(run.State, scenario, Epoch, demonstration: true).Operations);
        for (var day = 1; day <= 3 && run.State.Pending.Count > 0; day++)
        {
            var package = GovernmentArchive.Pack(run.State, catalog);
            var recovered = GovernmentArchive.Unpack(package.Index, path => package.Files[path], catalog,
                Path.Combine(_root, "schemas", "government-state-v1.schema.json"));
            run = engine.Run(recovered, scenario, Epoch.AddDays(day), demonstration: true);
            Assert.InRange(run.Operations, 1, catalog.Configuration.Limits.OperationsPerRun);
        }
        Assert.Empty(run.State.Pending);
        Assert.False(Assert.Single(run.State.Cases).ProblemSolved);
        Assert.Equal(run.State.ProcessedEvents.Count, run.State.Reports.Count);
        Assert.Equal(0, engine.Run(run.State, scenario, Epoch.AddDays(4), demonstration: true).Operations);
        return run.State;
    }

    private static InstitutionalFinding Finding(GovernmentState state, string operation) =>
        Assert.Single(state.Audit, d => d.Operation == operation).Finding!;

    [Fact]
    public void ApplicationCountsRejectedComplaintsAndEveryRoundedFee()
    {
        var state = CompleteReview("citizen-application");
        Assert.Equal(1, Finding(state, "application.file").Measures["Prerequisite cycles detected"]);
        Assert.Equal(new decimal[] { 1, 2 }, state.Audit.Where(d => d.Operation == "application.retry")
            .OrderBy(d => d.Event.At).Select(d => d.Finding!.Measures["Repeat requests"]));
        Assert.Single(state.Cases[0].DeadlineRevisions);
        var fees = Finding(state, "application.charge").Measures;
        Assert.Equal(100.25m, fees["Opening balance"]);
        Assert.Equal(new[] { 10.02m, 4.51m, 1.71m }, new[] { fees["Intake fee"], fees["Review fee"], fees["Receipt fee"] });
        Assert.Equal(fees["Total fees"], fees["Intake fee"] + fees["Review fee"] + fees["Receipt fee"]);
        Assert.Equal(fees["Opening balance"], fees["Closing balance"] + fees["Total fees"]);
        var intake = Finding(state, "application.close").Measures;
        Assert.Equal(3, intake["Attempted complaints"]);
        Assert.Equal(intake["Attempted complaints"], intake["Accepted complaints"] + intake["Rejected complaints"]);
        var service = Finding(state, "application.return").Measures;
        Assert.Equal(0, service["Underlying service available"]); Assert.Equal(1, service["Reported service healthy"]);
    }

    [Fact]
    public void ReductionRetainsItsMandateHistoryAndFundsAfterClosure()
    {
        var state = CompleteReview("efficiency-reform");
        var item = state.Cases[0];
        Assert.Equal(3, item.Committees.Count);
        var reviews = state.Audit.Where(d => d.Operation == "reform.oversight").OrderBy(d => d.Event.At).ToArray();
        Assert.Equal(new decimal[] { 2, 4 }, reviews.Select(d => d.Finding!.Measures["Theoretical committees"]));
        Assert.Equal(item.Committees[0].Id, reviews[0].Finding!.Links.Single().To);
        Assert.Equal(item.Committees[1].Id, reviews[1].Finding!.Links.Single().To);
        Assert.Equal(item.OriginalDeadline.AddYears(2), item.CurrentDeadline);
        Assert.Equal(2, item.DeadlineRevisions.Count);
        Assert.Equal(1, reviews[1].Finding!.Measures["Mandate extensions"]);
        Assert.Equal(item.Funding.Sum(f => f.Allocated), Finding(state, "reform.retain").Measures["Retained allocation"]);
        Assert.Equal(1, Finding(state, "reform.return").Measures["Post-termination returns"]);
        var results = Finding(state, "reform.correct").Measures;
        Assert.Equal(0, results["Original objective met"]); Assert.Equal(1, results["Revised objective met"]);
    }

    [Fact]
    public void ModernizationKeepsBothApprovalDependenciesAndOriginalAssessments()
    {
        var state = CompleteReview("legislative-modernization");
        Assert.Equal(1, Finding(state, "law.permit").Measures["Permit office version"]);
        Assert.Equal(2, Finding(state, "law.freeze").Measures["Planning office version"]);
        Assert.Equal(2, Finding(state, "law.freeze").Measures["Conflicting decisions"]);
        var waits = Finding(state, "law.wait");
        Assert.Equal(1, waits.Measures["Circular wait"]);
        Assert.Equal(waits.Links[0].From, waits.Links[1].To);
        Assert.Equal(waits.Links[0].To, waits.Links[1].From);
        Assert.Equal(1, Finding(state, "law.election").Measures["Archived promises"]);
        Assert.Contains(Finding(state, "law.attribute").Links, l => l.Kind == "official owner" && l.To == "UNRESOLVED");
        Assert.Contains(Finding(state, "law.attribute").Links, l => l.Kind == "public referral" && l.To == "DPA");
        var correction = Assert.Single(Finding(state, "law.revise").Links);
        Assert.Contains(state.Reports, r => r.Id == correction.To && r.Body.Contains("moratorium"));
        Assert.Contains(state.Reports, r => r.Id == correction.From && r.Body.Contains("Both initiatives"));
    }

    [Fact]
    public async Task IntelligenceRetainsIndependentEvidenceClassificationsAndBilingualFindings()
    {
        var state = CompleteReview("intelligence-review");
        var detect = Finding(state, "signal.detect");
        Assert.Equal(80, detect.Measures["Original threshold"]); Assert.Equal(40, detect.Measures["Revised threshold"]);
        Assert.Equal(4, detect.Measures["Reported detections"]); Assert.Equal(3, detect.Measures["False positives"]);
        Assert.Equal(7, detect.Measures["Analytical backlog"]);
        Assert.Equal(1, detect.Measures["Units above storage capacity"]);
        var review = Finding(state, "signal.review");
        Assert.Equal(2, review.Measures["Contradictory assessments"]); Assert.Equal(2, review.Measures["Synthetic liaison sponsors"]);
        var verify = Finding(state, "signal.verify");
        Assert.Equal(1, verify.Measures["Circular verification"]); Assert.Equal(1, verify.Measures["Reciprocal investigation"]);
        Assert.Equal(1, verify.Measures["Independent sources"]); Assert.Equal(100, verify.Measures["Official confidence (%)"]);
        Assert.True(verify.Measures["Institutional trust (%)"] < review.Measures["Institutional trust (%)"]);
        var classification = Finding(state, "signal.classify");
        Assert.Equal(0, classification.Measures["Author may read revision"]);
        Assert.Equal(1, classification.Measures["Missing verification reports"]);
        Assert.Contains(state.Reports, r => r.Classification == "Restricted");
        Assert.Contains(state.Reports, r => r.Classification == "Top Secret");
        Assert.Contains("never occurred", Finding(state, "signal.deny").Official);
        var again = CompleteReview("intelligence-review");
        Assert.Equal(JsonSerializer.Serialize(state.Reports), JsonSerializer.Serialize(again.Reports));

        var portal = await Portal(state);
        var summary = (await portal.GetGovernmentBatchAsync<PublicCaseSummary>("cases", 0)).Items.Single().Intelligence!;
        Assert.Equal(20m, summary.Trust); Assert.Equal(7m, summary.Backlog);
        Assert.Equal(1m, summary.IndependentSources); Assert.Equal(2, summary.Desks.Count);
        var html = System.Net.WebUtility.HtmlDecode(await Render(portal, new() { ["CaseId"] = "INT-001" }, "da-DK"));
        Assert.Contains("Uafhængige kilder", html); Assert.Contains("Falske positiver", html);
        Assert.Contains("WORLD/DIA/SIM-REVIEW", html);
        var registry = System.Net.WebUtility.HtmlDecode(await Render(portal, new() { ["Section"] = "patterns" }, "da-DK"));
        Assert.Contains("Søg i mønstre", registry); Assert.Contains("Cirkulær kildebekræftelse", registry);
    }

    [Fact]
    public void RegisteredCountryDesksExchangeReportsThroughExistingAgencyRoutes()
    {
        // The extra agency exists only in this isolated catalog. The two country modules are already accepted.
        var directory = Path.Combine(_root, "government", "agencies", "fixture");
        Directory.CreateDirectory(directory);
        var peer = JsonNode.Parse(File.ReadAllText(Path.Combine(_root, "government", "agencies", "dia", "agency.json")))!.AsObject();
        peer["id"] = "FX"; peer["name"] = "Fictional verification office";
        peer["schedules"] = new JsonArray(); peer["reportVariants"] = new JsonArray();
        peer["intelligenceDesks"] = new JsonArray(new JsonObject
        { ["id"] = "SIM-PEER", ["country"] = "DE", ["role"] = "verification", ["clearance"] = 2 });
        var routes = peer["subscriptions"]!.AsArray().Where(r => r!["operation"]!.ToString() == "signal.review")
            .Select(r => r!.DeepClone()).ToArray();
        peer["subscriptions"] = new JsonArray(routes);
        File.WriteAllText(Path.Combine(directory, "agency.json"), peer.ToJsonString());
        Change("government/agencies/dia/agency.json", json =>
        {
            json["intelligenceDesks"]![0]!["country"] = "DK";
            json["subscriptions"]!.AsArray().Single(r => r!["eventType"]!.ToString() == "signal.detect")!["nextAgency"] = "FX";
        });
        var catalog = Catalog();
        var state = CompleteReview("intelligence-review", catalog);
        Assert.Contains(Finding(state, "signal.review").Links, l => l.From == "DE/FX/SIM-PEER" && l.To == "DK/DIA/SIM-ANALYSIS");
        Assert.Contains(state.Reports, r => r.Agency == "FX");
        Change("government/agencies/fixture/agency.json", json => json["intelligenceDesks"]![0]!["country"] = "ZZ");
        Assert.Contains(Catalog().Errors, e => e.Contains("unregistered intelligence country ZZ"));
    }

    [Fact]
    public void LaterIntelligenceReviewInheritsOnlyItsOwnInstitutionalRelationship()
    {
        var catalog = Catalog();
        var state = CompleteReview("intelligence-review", catalog);
        var original = catalog.Scenarios.Single(s => s.Id == "intelligence-review");
        // A second period uses a different case ID, just as the scheduler does.
        var next = original.Cases.Single() with { Id = "INT-002" };
        catalog.Scenarios.Add(new(1, "second-period", "Independent period fixture", [next]));
        var run = new GovernmentEngine(catalog).Run(state, "second-period", Epoch.AddMonths(1), true);
        var review = Assert.Single(run.State.Audit, a => a.Event.CaseId == next.Id && a.Operation == "signal.review");
        Assert.Equal(20, review.Finding!.Measures["Initial institutional trust (%)"]);
        Assert.Equal(5, review.Finding.Measures["Institutional trust (%)"]);
    }

    [Fact]
    public void ContinuedOversightCapsRepresentativeRecordsAndTheBranchingForecast()
    {
        Change("government/agencies/bpa/agency.json", json =>
        {
            var route = json["subscriptions"]!.AsArray().Single(r => r!["eventType"]!.ToString() == "reform.oversight")!;
            route["nextAgency"] = "BPA"; route["nextEvent"] = "reform.oversight";
        });
        var catalog = Catalog();
        Assert.True(catalog.Errors.Count == 0, string.Join(Environment.NewLine, catalog.Errors));
        var engine = new GovernmentEngine(catalog);
        var run = engine.Run(new(), "efficiency-reform", Epoch, true);
        for (var day = 1; day <= 12; day++)
        {
            run = engine.Run(run.State, null, Epoch.AddDays(day), true);
            Assert.Equal(1, run.Operations); Assert.Single(run.State.Pending);
        }
        Assert.Equal(4, Assert.Single(run.State.Cases).Committees.Count);
        Assert.Equal(1024, run.State.Audit.Last().Finding!.Measures["Theoretical committees"]);
    }

    [Fact]
    public void ProjectionHonorsReleaseGatesForFindingsAndCitedReports()
    {
        var catalog = Catalog();
        var state = CompleteReview("intelligence-review", catalog);
        var assessment = state.Audit.Single(d => d.Operation == "signal.review");
        var reportId = GovernmentEngine.StableId(assessment.Id, "report");
        var index = state.Reports.FindIndex(r => r.Id == reportId);
        state.Reports[index] = state.Reports[index] with { ApprovedForPublicRelease = false };
        state.Outbox.RemoveAll(e => e.ReportId == reportId);
        var files = GovernmentProjection.Create(catalog, state, Epoch.AddDays(4));
        var projected = Assert.IsType<PublicCase>(files["cases/INT-001.json"]);
        Assert.DoesNotContain(projected.Timeline, d => d.Id == assessment.Id);
        Assert.DoesNotContain(projected.Timeline.SelectMany(d => d.Finding?.Links ?? []), l => l.To == reportId);
        Assert.DoesNotContain($"reports/{reportId}.json", files.Keys);
        Assert.Contains(state.Audit, d => d.Id == assessment.Id);
    }

    [Fact]
    public void MonthlyReviewSharesCapacityAndKeepsItsPeriodKeyAcrossUtcOffsets()
    {
        Change("government/government.json", json =>
        {
            json["enabled"] = true; json["scheduledOperations"] = true;
            json["limits"]!["operationsPerRun"] = 2; json["limits"]!["reportsPerRun"] = 1;
            json["limits"]!["casesPerRun"] = 1; json["limits"]!["pendingMessages"] = 2;
        });
        var catalog = Catalog();
        Assert.True(catalog.Errors.Count == 0, string.Join(Environment.NewLine, catalog.Errors));
        var state = new GovernmentState();
        for (var i = 0; i < 32; i++)
        {
            var at = Epoch.AddDays(i / 8).ToOffset(TimeSpan.FromHours(-5));
            var run = GovernmentScheduler.Run(catalog, state, at);
            Assert.InRange(run.Operations, 0, 1);
            Assert.InRange(run.State.Cases.Count - state.Cases.Count, 0, 1);
            Assert.InRange(run.State.Pending.Count, 0, 2);
            state = run.State;
        }
        var expected = GovernmentEngine.StableId("BPA", "monthly", "202601", "reform.open");
        Assert.Single(state.Cases, c => c.Id == expected && c.Patterns.Contains("ADP-003"));
        Assert.Equal(state.Reports.Count, state.Reports.Select(r => r.Id).Distinct().Count());
    }
}
