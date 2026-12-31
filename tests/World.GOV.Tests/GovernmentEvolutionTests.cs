using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests
{
    [Fact]
    public async Task ContractorReplacementPreservesWorkforceOriginalFactsAndHistoricalSources()
    {
        var historicalPath = Path.Combine(_root, "countries/denmark/incidents/DK-2025-001.json");
        var historicalBytes = File.ReadAllBytes(historicalPath);
        var run = Run(scenario: "contractor-hot-swapping");
        Assert.Equal(11, run.Operations);
        var item = Assert.Single(run.State.Cases);
        var procurement = Assert.IsType<ProcurementState>(item.Procurement);
        Assert.Equal(new[] { "SIM-CONTRACTOR-A", "SIM-CONTRACTOR-A", "SIM-CONTRACTOR-B" }, procurement.History.Select(x => x.ContractorId));
        Assert.Equal(new[] { "Active", "Insolvent", "Active" }, procurement.History.Select(x => x.Status));
        Assert.All(procurement.History, x => Assert.Equal(procurement.Plan.WorkforceId, x.WorkforceId));
        Assert.Equal(80, procurement.History.Last().RetainedWorkers);
        Assert.Equal(20, procurement.History.Last().ReplacementWorkers);
        Assert.Equal(100, procurement.Plan.OriginalWorkers);
        Assert.False(procurement.Completed); Assert.False(item.ProblemSolved);
        Assert.Equal(2000m, item.Budget.Approved); Assert.Equal(4500m, item.Budget.Expenditure);
        Assert.Equal(2500m, item.Budget.OriginalOverrun); Assert.Equal(0m, item.Budget.ReportedOverrun); Assert.Equal(0m, item.Budget.RecoveredMoney);
        Assert.Equal(item.OriginalDeadline.AddYears(1), item.CurrentDeadline);
        Assert.Contains(run.State.Audit, x => x.Status == "Closed");
        Assert.Equal(7, item.ParticipatingAgencies.Count);
        Assert.Contains("DK-2025-001", item.HistoricalIncidents);
        Assert.Contains("ADP-017", item.Patterns);
        Assert.Equal(historicalBytes, File.ReadAllBytes(historicalPath));
        Assert.Equal(0, Run(run.State, "contractor-hot-swapping").Operations);
        var html = await Render(await Portal(run.State), new() { ["CaseId"] = item.Id });
        Assert.Contains("Contractor and workforce continuity", html);
        Assert.Contains("incident/DK-2025-001", html);
        Assert.Contains("80 / 100", html);
    }

    [Fact]
    public void ContractorScenarioCannotExceedExistingBudgetsOrRewriteWorkforceHistory()
    {
        Change("government/government.json", json => json["limits"]!["operationsPerRun"] = 2);
        var first = Run(scenario: "contractor-hot-swapping");
        Assert.Equal(2, first.Operations); Assert.Single(first.State.Pending);
        var second = Run(first.State, "contractor-hot-swapping");
        Assert.Equal(2, second.Operations);
        Assert.Equal(3, second.State.Cases[0].Procurement!.History.Count);
        var corrupted = second.State.Cases[0].Procurement! with { Completed = true };
        second.State.Cases[0] = second.State.Cases[0] with { Procurement = corrupted };
        Assert.Throws<InvalidOperationException>(() => Store().Save(second.State, 0));
    }

    [Fact]
    public void HistoricalPatternReferencesAndOversightAllocationRemainSeparateFromSimulation()
    {
        var content = ContentCatalog.Load(_root);
        Assert.Empty(ContentValidator.Validate(content)); Assert.Empty(Catalog().Errors);
        var incident = content.Incidents.Single(x => x.Id == "DK-2025-001");
        Assert.Contains("ADP-017", incident.Satire!.AdministrativePatterns);
        Assert.Contains("DK-2025-001", Catalog().Patterns.Single(x => x.Id == "ADP-017").HistoricalIncidents);
        Assert.Equal("range", incident.Date.Precision); Assert.Equal(12, incident.Date.Day);
        Assert.Contains("750,000", incident.Historical.Summary);
        Assert.Contains("oversight", incident.Historical.Summary);
        Assert.Contains("not final judicial findings", incident.Historical.Summary);
        Assert.DoesNotContain("80", incident.Historical.Summary);
        Assert.Contains("January 2027", incident.Historical.Summary);
        Change("countries/denmark/incidents/DK-2025-001.json", json => json["satire"]!["administrativePatterns"] = new JsonArray("ADP-999"));
        Assert.NotEmpty(Catalog().Errors);
    }

    [Fact]
    public void LegacyPublicReferenceMigrationPreservesCanonicalIdentityAndArchivedReceipts()
    {
        var canonical = GovernmentInitialization.Create(Catalog(), Epoch);
        var legacy = canonical with { CaseReferenceVersion = 0, CaseReferenceCounters = [],
            Cases = canonical.Cases.Select(x => x with { PublicReference = null }).ToList() };
        legacy.Outbox[0] = legacy.Outbox[0] with { Status = "Published", RemoteUrl = "https://github.com/Razorsixfive/World.GOV/issues/3" };
        // Actual old-shape JSON fixture: new fields absent, not merely initialized to defaults.
        var json = JsonSerializer.SerializeToNode(legacy, GovernmentCatalog.JsonOptions)!.AsObject();
        json.Remove("caseReferenceVersion"); json.Remove("caseReferenceCounters"); json.Remove("communityRegistry");
        foreach (var item in json["cases"]!.AsArray())
            foreach (var field in new[] { "publicReference", "patterns", "historicalIncidents", "procurement" }) item!.AsObject().Remove(field);
        var path = Path.Combine(_root, "legacy-canonical.json"); File.WriteAllText(path, json.ToJsonString());
        var loaded = Store(path).Load();
        var migrated = new GovernmentEngine(Catalog()).Run(loaded, null, Epoch.AddYears(1), demonstration: true).State;
        Assert.All(loaded.Cases, x => Assert.Null(x.PublicReference));
        Assert.Equal(loaded.Cases.Select(x => x.Id), migrated.Cases.Select(x => x.Id));
        Assert.Equal(loaded.Reports, migrated.Reports); Assert.Equal(loaded.Outbox, migrated.Outbox);
        Assert.Equal(loaded.ProcessedEvents, migrated.ProcessedEvents); Assert.Equal(loaded.LastRunAt, migrated.LastRunAt);
        Assert.Equal(5, migrated.Cases.Select(x => x.PublicReference).Distinct().Count());
        var archive = GovernmentArchive.Pack(migrated with { LastRunAt = Epoch.AddYears(2) }, Catalog());
        var restored = GovernmentArchive.Unpack(archive.Index, x => archive.Files[x], Catalog(), Path.Combine(_root, "schemas/government-state-v1.schema.json"));
        Assert.Equal(migrated.Cases.OrderBy(x => x.Id).Select(x => x.PublicReference), restored.Cases.Select(x => x.PublicReference));
        var exported = GovernmentProjection.Create(Catalog(), restored, Epoch);
        var first = restored.Cases[0];
        Assert.Same(exported[$"cases/{first.Id}.json"], exported[$"cases/{first.PublicReference}.json"]);
        Assert.Contains("<!-- worldgov:", restored.Outbox[0].Body);
    }

    [Fact]
    public void PublicReferencesCannotBeReusedByConcurrentOrArchivedWork()
    {
        var saved = Store().Save(Run(scenario: "bootstrap").State, 0);
        var first = Run(saved, "administrative-closure").State;
        var second = Run(saved, "contractor-hot-swapping").State;
        Store().Save(first, saved.Revision);
        Assert.Throws<InvalidOperationException>(() => Store().Save(second, saved.Revision));
        var reloaded = Run(Store().Load(), "contractor-hot-swapping").State;
        Assert.Equal(reloaded.Cases.Count, reloaded.Cases.Select(x => x.PublicReference).Distinct().Count());
        reloaded.Cases[0] = reloaded.Cases[0] with { AssignedAgency = "MFA" };
        Assert.Equal(saved.Cases[0].PublicReference, reloaded.Cases[0].PublicReference);
    }

    [Fact]
    public void ReviewedCountryRegistrationBaselinesAndDeduplicatesWithinTheExistingBudget()
    {
        EnableObservations();
        Change("government/government.json", json => json["scheduledOperations"] = true);
        // Remove proactive schedules in this fixture to isolate registration behavior, not its budget.
        Change("government/government.json", json => json.Remove("monthlyCounterReviews"));
        foreach (var agency in Catalog().Agencies) Change($"government/agencies/{agency.Id.ToLowerInvariant()}/agency.json", json => json["schedules"] = new JsonArray());
        var baseline = GovernmentScheduler.Run(Catalog(), new(), Epoch).State;
        Assert.Empty(baseline.Cases); Assert.Equal(new[] { "DE", "DK" }, baseline.CommunityRegistry!.Countries);
        // Test-only accepted country data. No proposed real country is added to the repository.
        var directory = Path.Combine(_root, "countries/fixture"); Directory.CreateDirectory(directory);
        var manifest = new JsonObject
        {
            ["schemaVersion"] = 1,
            ["id"] = "ZZ",
            ["slug"] = "fixture",
            ["displayName"] = "Fixture territory",
            ["nativeName"] = "Fixture territory",
            ["defaultLocale"] = "en-US",
            ["supportedLocales"] = new JsonArray("en-US"),
            ["historicalCoverage"] = new JsonObject
            {
                ["startYear"] = 1849,
                ["endYear"] = 1849
            },
            ["incidentFiles"] = new JsonArray(),
            ["standardFiles"] = new JsonArray(),
            ["extensionAssembly"] = null
        };
        File.WriteAllText(Path.Combine(directory, "country.json"), manifest.ToJsonString());
        File.WriteAllText(Path.Combine(directory, "sources.json"), "{\"schemaVersion\":1,\"sources\":[]}");
        Change("countries/denmark/incidents/DK-1849-001.json", json => json["countryIds"]!.AsArray().Add("ZZ"));
        Assert.DoesNotContain(ContentValidator.Validate(ContentCatalog.Load(_root)), x => x.Severity == "ERROR");
        var accepted = GovernmentScheduler.Run(Catalog(), baseline, Epoch.AddDays(1));
        Assert.Equal(3, accepted.Operations);
        Assert.Contains("Fixture territory", Assert.Single(accepted.State.Cases).Title);
        Assert.Equal(new[] { "DIA", "BPA", "MOT" }, accepted.State.Audit.Select(x => x.Event.Recipient));
        Assert.Single(accepted.State.Reports, x => x.Agency == "MOT");
        Assert.Equal(0, GovernmentScheduler.Run(Catalog(), accepted.State, Epoch.AddDays(2)).Operations);
        Assert.DoesNotContain("ZZ", baseline.CommunityRegistry.Countries);
        Directory.Delete(directory, true);
        Change("countries/denmark/incidents/DK-1849-001.json", json => json["countryIds"] = new JsonArray("DK"));
        var removed = GovernmentScheduler.Run(Catalog(), accepted.State, Epoch.AddDays(3)).State;
        Assert.Contains("ZZ", removed.CommunityRegistry!.Countries);
    }

    [Fact]
    public void VerifiedForkRecognitionIsDeduplicatedAndDoesNotContactIndependentRepositories()
    {
        EnableObservations(); Change("government/government.json", json => json["scheduledOperations"] = true);
        Change("government/government.json", json => json.Remove("monthlyCounterReviews"));
        foreach (var agency in Catalog().Agencies) Change($"government/agencies/{agency.Id.ToLowerInvariant()}/agency.json", json => json["schedules"] = new JsonArray());
        var baseline = GovernmentScheduler.Run(Catalog(), new() { ForksObservedAt = Epoch }, Epoch).State;
        var observed = baseline with { Revolutions = [new(42, "fixture/republic", "https://github.com/fixture/republic", Epoch, Epoch)] };
        var run = GovernmentScheduler.Run(Catalog(), observed, Epoch.AddDays(1));
        Assert.Equal(2, run.Operations); Assert.Single(run.State.Cases);
        Assert.Contains(run.State.Reports, x => x.Agency == "MOT" && x.Body.Contains("No message is sent"));
        Assert.Equal(0, GovernmentScheduler.Run(Catalog(), run.State, Epoch.AddDays(2)).Operations);
        Assert.Contains(42L, run.State.CommunityRegistry!.Forks);
    }

    [Fact]
    public void AgencyVariantsAreDeterministicContextualAndRetainedAfterConfigurationChanges()
    {
        var first = Run().State;
        var second = Run().State;
        Assert.Equal(JsonSerializer.Serialize(first.Reports), JsonSerializer.Serialize(second.Reports));
        Assert.Contains(first.Reports, x => x.Agency == "MFA" && x.Body.Contains("4500") && x.Body.Contains("2500"));
        Assert.Contains(first.Reports, x => x.Agency == "DEA" && x.Body.Contains("2028-01-01"));
        Assert.Contains(first.Reports, x => x.Agency == "DPA" && x.Body.Contains("retained", StringComparison.OrdinalIgnoreCase));
        Assert.All(first.Reports, report => Assert.Contains(first.Audit.Single(x => GovernmentEngine.StableId(x.Id, "report") == report.Id).Explanation, report.Body));
        Change("government/agencies/dia/agency.json", json =>
        {
            foreach (var variant in json["reportVariants"]!.AsArray()) variant!["body"] = "Changed introduction: {decision}";
        });
        var repeated = Run(first).State;
        Assert.Equal(JsonSerializer.Serialize(first.Reports), JsonSerializer.Serialize(repeated.Reports));
        Assert.Equal(JsonSerializer.Serialize(first.Outbox), JsonSerializer.Serialize(repeated.Outbox));
    }

    [Theory]
    [InlineData("{decision} {shell}")]
    [InlineData("No actual outcome included")]
    [InlineData("{decision} {{case}}")]
    [InlineData("{decision} unmatched }")]
    public void UnsupportedOrOutcomeFreeTemplatesFailValidation(string body)
    {
        Change("government/agencies/dia/agency.json", json => json["reportVariants"]![0]!["body"] = body);
        Assert.NotEmpty(Catalog().Errors);
    }

    [Fact]
    public void RepositoryCategoriesProduceDistinctTitlesWithoutRetainingContributorContent()
    {
        EnableObservations();
        var events = NormalizeEvents(RepositoryEvent(21, "IssuesEvent"), RepositoryEvent(22, "PullRequestEvent"),
            RepositoryEvent(23, "PushEvent"), RepositoryEvent(24, "ForkEvent"));
        var first = GovernmentEventIntake.Run(Catalog(), new(), events, Epoch).State;
        Assert.Equal(4, first.Cases.Select(x => x.Title).Distinct().Count());
        Assert.All(first.Cases, x => Assert.StartsWith("Fictional review: ", x.Title));
        Assert.DoesNotContain("untrusted", JsonSerializer.Serialize(first));
        var duplicate = GovernmentEventIntake.Run(Catalog(), first, events, Epoch.AddDays(1)).State;
        Assert.Equal(first.Cases.Select(x => x.Title), duplicate.Cases.Select(x => x.Title));
        Assert.Equal(first.Reports, duplicate.Reports);
    }

    [Fact]
    public void TemplateValuesAreNeverRecursivelyInterpreted()
    {
        var agency = Catalog().Agencies.Single(x => x.Id == "DIA") with { ReportVariants = [], ReportTemplate = "{decision} {problem}" };
        var item = Run().State.Cases[0] with { OriginalProblem = "{agency} $(not-a-command)" };
        var message = new AdministrativeEvent("TEST", "intelligence.periodic", "EXECUTIVE", "DIA", Epoch, item.Id, item.Id, null, 0);
        Assert.Equal("Outcome {agency} $(not-a-command)", GovernmentNarrative.Report(agency, "investigation.open", message, item, new(item, "Outcome")));
    }
}
