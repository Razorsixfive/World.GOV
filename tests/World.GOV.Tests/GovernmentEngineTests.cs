using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using World.GOV.Web.Services;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "worldgov-government-" + Guid.NewGuid().ToString("N"));
    private static readonly DateTimeOffset Epoch = DateTimeOffset.Parse("2026-01-01T00:00:00Z");
    public GovernmentEngineTests()
    {
        var source = ContentCatalog.FindRepositoryRoot();
        foreach (var directory in new[] { "countries", "schemas", "locales", "government" })
            foreach (var file in Directory.EnumerateFiles(Path.Combine(source, directory), "*", SearchOption.AllDirectories))
            {
                var target = Path.Combine(_root, Path.GetRelativePath(source, file));
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.Copy(file, target);
            }
        File.WriteAllText(Path.Combine(_root, "World.GOV.sln"), "");
        // Exercise disabled gates independently of the repository's deployment configuration.
        Change("government/government.json", json =>
        {
            foreach (var flag in new[] { "enabled", "scheduledOperations", "repositoryObservations", "gitHubWrites", "websitePublication" })
                json[flag] = false;
        });
    }
    private GovernmentCatalog Catalog() => GovernmentCatalog.Load(_root);
    private GovernmentStateStore Store(string? path = null) => new(path ?? Path.Combine(_root, "state.json"), Path.Combine(_root, "schemas", "government-state-v1.schema.json"), Catalog());
    private GovernmentRun Run(GovernmentState? state = null, string scenario = "administrative-closure") => new GovernmentEngine(Catalog()).Run(state ?? new(), scenario, Epoch, demonstration: true);
    private void Change(string relative, Action<JsonObject> action)
    {
        var path = Path.Combine(_root, relative);
        var json = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
        action(json);
        File.WriteAllText(path, json.ToJsonString());
    }
    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void ElevenAgenciesAndRegisteredPatternsValidateWithoutCountryExecutableDependency()
    {
        var catalog = Catalog();
        Assert.Empty(catalog.Errors);
        Assert.Equal(11, catalog.Agencies.Count);
        Assert.Equal(Enumerable.Range(1, 48).Select(n => $"ADP-{n:D3}"), catalog.Patterns.Select(p => p.Id).Order(StringComparer.Ordinal));
        Assert.DoesNotContain(typeof(GovernmentEngine).Assembly.GetReferencedAssemblies(), x => x.Name == "Denmark.NET");
    }

    [Fact]
    public void CompleteScenarioPreservesOriginalProblemBudgetDeadlineAndClosure()
    {
        var input = new GovernmentState();
        var run = Run(input);
        var item = Assert.Single(run.State.Cases);
        Assert.Empty(input.Cases);
        Assert.Equal(12, run.Operations);
        Assert.Equal("Under Investigation", item.Status);
        Assert.False(item.ProblemSolved);
        Assert.Equal(7, item.ParticipatingAgencies.Count);
        Assert.Equal(2000m, item.Budget.Approved);
        Assert.Equal(4500m, item.Budget.Expenditure);
        Assert.Equal(2500m, item.Budget.OriginalOverrun);
        Assert.Equal(0m, item.Budget.ReportedOverrun);
        Assert.Equal(0m, item.Budget.RecoveredMoney);
        Assert.Single(item.Budget.Revisions);
        Assert.Single(item.DeadlineRevisions);
        Assert.Equal(item.OriginalDeadline.AddYears(1), item.CurrentDeadline);
        Assert.Contains(run.State.Audit, x => x.Status == "Closed");
        Assert.Contains(run.State.Audit, x => x.Status == "Reopened");
        Assert.Equal("outcome.challenged", run.State.Audit.Last().Event.Type);
        Assert.Equal(run.State.Reports.Count, run.State.Outbox.Count);
    }

    [Fact]
    public void BootstrapAndScenarioAreIdempotentAndDeterministic()
    {
        var first = Run(scenario: "bootstrap");
        Assert.Equal(5, first.State.Cases.Count);
        Assert.Contains(first.State.Cases, x => x.Id == "DIA-003" && x.Status == "Administratively Resolved");
        var second = Run(first.State, "bootstrap");
        Assert.Equal(0, second.Operations);
        Assert.Equal(JsonSerializer.Serialize(first.State), JsonSerializer.Serialize(second.State));
        Assert.Equal(JsonSerializer.Serialize(first.State), JsonSerializer.Serialize(Run(scenario: "bootstrap").State));
        var scenario = Run(first.State);
        Assert.Equal(0, Run(scenario.State).Operations);
        Assert.Equal(6, scenario.State.Cases.Count);
    }

    [Fact]
    public void GlobalKillSwitchRejectsAutonomousExecutionAndHistoricalDataStillLoads()
    {
        var run = new GovernmentEngine(Catalog()).Run(new(), "bootstrap", Epoch);
        Assert.Equal("Disabled", run.Status);
        Assert.Empty(run.State.Cases);
        var catalog = ContentCatalog.Load(_root);
        Assert.DoesNotContain(ContentValidator.Validate(catalog), x => x.Severity == "ERROR");
        Assert.Contains(catalog.GetByCountry("DE"), incident => incident.Id == "DE-1949-001");
    }

    [Fact]
    public void DisabledAgencyCannotExecuteOrGeneratePublicationPayloads()
    {
        Change("government/agencies/dia/agency.json", json => json["enabled"] = false);
        Assert.Empty(Run(scenario: "bootstrap").State.Cases);
        var run = Run();
        Assert.Single(run.State.Pending);
        Assert.DoesNotContain(run.State.Reports, x => x.Agency == "DIA");
        Assert.Single(run.State.Outbox);
    }

    [Fact]
    public void OperationLimitPersistsPendingWorkAndResumeDoesNotDuplicateOperations()
    {
        Change("government/government.json", json => json["limits"]!["operationsPerRun"] = 2);
        var run = Run();
        Assert.Equal(2, run.Operations);
        var store = Store();
        var saved = store.Save(run.State, 0);
        for (var i = 0; i < 8 && saved.Pending.Count > 0; i++)
        {
            var resumed = Run(store.Load());
            Assert.InRange(resumed.Operations, 0, 2);
            saved = store.Save(resumed.State, saved.Revision);
        }
        Assert.Empty(saved.Pending);
        Assert.Equal(12, saved.Audit.Count);
        Assert.Equal(12, saved.Outbox.Count);
        Assert.Equal(0m, Assert.Single(saved.Cases).Budget.ReportedOverrun);
    }

    [Fact]
    public void CyclicAgencyRoutingIsBoundedByDepthAndCannotReclassifyExecutionBudget()
    {
        Change("government/agencies/dia/agency.json", json =>
        {
            json["operationsPerRun"] = 32;
            var route = json["subscriptions"]![0]!;
            route["nextAgency"] = "DIA"; route["nextEvent"] = "intelligence.periodic";
        });
        Change("government/government.json", json => json["limits"]!["messageDepth"] = 2);
        var run = Run(scenario: "bootstrap");
        Assert.InRange(run.Operations, 1, 13);
        Assert.NotEmpty(run.State.Pending);
        Assert.All(run.State.Audit, x => Assert.InRange(x.Event.Depth, 0, 2));
        Assert.All(run.State.Pending, x => Assert.Equal(3, x.Depth));
        Assert.Equal(0, Run(run.State, "bootstrap").Operations);
    }

    [Fact]
    public void DisablingInterdepartmentalOperationsKeepsTheNextMessagePending()
    {
        Change("government/government.json", json => json["interdepartmentalOperations"] = false);
        var run = Run();
        Assert.Equal(1, run.Operations);
        Assert.Single(run.State.Pending);
    }

    [Fact]
    public void UnknownOperationsAndExecutableConfigurationAreRejected()
    {
        Change("government/agencies/dia/agency.json", json => json["subscriptions"]![0]!["operation"] = "shell.execute");
        Assert.Contains(Catalog().Errors, x => x.Contains("unregistered operation"));
        Change("government/agencies/dia/agency.json", json => json["command"] = "echo not-executed");
        Assert.Contains(Catalog().Errors, x => x.Contains("Schema validation failed"));
    }

    [Fact]
    public void UnknownPolicyAndHierarchyCyclesAreRejected()
    {
        Change("government/agencies/dia/agency.json", json => { json["parent"] = "DIA"; json["policies"] = new JsonArray("DK:GOV-999"); });
        Assert.Contains(Catalog().Errors, x => x.Contains("hierarchy cycle"));
        Assert.Contains(Catalog().Errors, x => x.Contains("Unknown scoped policy"));
    }

    [Fact]
    public void StateCompareAndSwapRejectsStaleWritersAndLeavesValidSnapshot()
    {
        var store = Store();
        var first = store.Save(Run().State, 0);
        Assert.Equal(1, first.Revision);
        Assert.Throws<InvalidOperationException>(() => store.Save(Run(scenario: "bootstrap").State, 0));
        Assert.Equal(JsonSerializer.Serialize(first), JsonSerializer.Serialize(store.Load()));
        Assert.Equal(first.Revision, store.Save(store.Load(), first.Revision).Revision);
    }

    [Fact]
    public void InterruptedTemporaryWriteDoesNotReplaceCanonicalState()
    {
        var store = Store();
        store.Save(Run().State, 0);
        File.WriteAllText(Path.Combine(_root, "state.json.pending-interrupted"), "{broken");
        Assert.Single(store.Load().Cases);
    }

    [Fact]
    public void ConcurrentFileLeasePreventsReplacement()
    {
        var store = Store();
        store.Save(Run().State, 0);
        using var lease = new FileStream(Path.Combine(_root, "state.json.lock"), FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        Assert.Throws<IOException>(() => store.Save(Run(scenario: "bootstrap").State, 1));
        Assert.Single(store.Load().Cases);
    }

    [Theory]
    [InlineData("version")]
    [InlineData("references")]
    [InlineData("budget")]
    [InlineData("secret")]
    public void CorruptStateAndUnknownVersionsFailClosed(string corruption)
    {
        var store = Store(); store.Save(Run().State, 0);
        Change("state.json", json =>
        {
            if (corruption == "version") json["schemaVersion"] = 999;
            if (corruption == "references") json["cases"]![0]!["assignedAgency"] = "MISSING";
            if (corruption == "budget") json["cases"]![0]!["budget"]!["reportingBaseline"] = 9999;
            if (corruption == "secret") json["credential"] = "never-export";
        });
        Assert.ThrowsAny<Exception>(() => store.Load());
    }

    [Fact]
    public async Task DryRunDoesNotCreateOrModifyDurableState()
    {
        var path = Path.Combine(_root, "dry", "state.json");
        Assert.Equal(0, await World.GOV.Cli.WorldGovCommand.RunAsync(["government", "bootstrap", "--root", _root, "--state", path, "--dry-run"]));
        Assert.False(Directory.Exists(Path.GetDirectoryName(path)));
        var store = Store(); store.Save(Run().State, 0);
        var before = File.ReadAllBytes(Path.Combine(_root, "state.json"));
        Assert.Equal(0, await World.GOV.Cli.WorldGovCommand.RunAsync(["government", "bootstrap", "--root", _root, "--state", Path.Combine(_root, "state.json"), "--dry-run"]));
        Assert.Equal(before, File.ReadAllBytes(Path.Combine(_root, "state.json")));
    }

    [Fact]
    public void CancellationLeavesInputUnchanged()
    {
        var input = new GovernmentState();
        using var cancellation = new CancellationTokenSource(); cancellation.Cancel();
        Assert.Throws<OperationCanceledException>(() => new GovernmentEngine(Catalog()).Run(input, "bootstrap", Epoch, true, cancellationToken: cancellation.Token));
        Assert.Empty(input.Cases);
    }

    [Fact]
    public void ScheduledStateUsesTheSameClockAcrossLocalMidnight()
    {
        var utc = Epoch.AddMinutes(-23);
        var local = utc.ToOffset(TimeSpan.FromHours(1));
        var first = GovernmentScheduler.Run(Catalog(), new(), utc, preview: true);
        var alternate = GovernmentScheduler.Run(Catalog(), new(), local, preview: true);
        Assert.NotEmpty(first.State.Reports);
        Assert.Equal(JsonSerializer.Serialize(first.State, GovernmentCatalog.JsonOptions),
            JsonSerializer.Serialize(alternate.State, GovernmentCatalog.JsonOptions));
    }

    [Fact]
    public void ScheduledReviewsAreIdempotentByPeriodAndRequireActualEnablement()
    {
        Assert.Empty(GovernmentScheduler.Run(Catalog(), new(), Epoch).State.Cases);
        Change("government/government.json", json => { json["enabled"] = true; json["scheduledOperations"] = true; });
        var first = GovernmentScheduler.Run(Catalog(), new(), Epoch, agency: "DIA");
        Assert.Equal(3, first.State.Cases.Count);
        Assert.All(first.State.Reports, x => Assert.Equal("Fictional simulation", x.Origin));
        Assert.Equal(0, GovernmentScheduler.Run(Catalog(), first.State, Epoch.AddHours(1), agency: "DIA").Operations);
        var next = GovernmentScheduler.Run(Catalog(), first.State, Epoch.AddDays(1), agency: "DIA");
        Assert.Equal(1, next.Operations);
        Assert.Equal(4, next.State.Cases.Count);
    }

    [Fact]
    public void RevokedPublicReleaseRemovesOldGeneratedDetailsOnReexport()
    {
        var state = Store().Save(Run().State, 0);
        var path = Path.Combine(_root, "state.json");
        var output = StaticSiteExporter.Export(ContentCatalog.Load(_root), "published", governmentStatePath: path);
        Assert.True(File.Exists(Path.Combine(output, "government", "cases", "CASE-00001.json")));
        var page = Path.Combine(output, "api-v1", "incidents-0000.json");
        var history = File.ReadAllBytes(page);
        var stale = Path.Combine(output, "api-v1", "incidents-0001.json");
        File.Copy(page, stale);
        state.Cases[0] = state.Cases[0] with { ApprovedForPublicRelease = false, OriginalProblem = "private-case-marker" };
        Store().Save(state, state.Revision);
        StaticSiteExporter.Export(ContentCatalog.Load(_root), "published", governmentStatePath: path);
        Assert.False(File.Exists(stale));
        Assert.Equal(history, File.ReadAllBytes(page));
        Assert.False(HistoryApi.Read(output)!.Index.Synthetic);
        foreach (var file in Directory.GetFiles(Path.Combine(output, "api-v1")))
        {
            var text = File.ReadAllText(file);
            Assert.DoesNotContain("private-case-marker", text);
            Assert.DoesNotContain("CASE-00001", text);
        }
        Assert.False(File.Exists(Path.Combine(output, "government", "cases", "CASE-00001.json")));
        Assert.False(Directory.Exists(Path.Combine(output, "government", "reports")) && Directory.EnumerateFiles(Path.Combine(output, "government", "reports"), "ADM-*.json").Any());
    }

    [Fact]
    public void PrivateCasesNeverReachPublicProjectionsEvenWithPublicFictionalClassification()
    {
        var state = Run().State;
        state.Cases[0] = state.Cases[0] with { ApprovedForPublicRelease = false, OriginalProblem = "private-case-marker" };
        var files = GovernmentProjection.Create(Catalog(), state, Epoch);
        var serialized = JsonSerializer.Serialize(files);
        Assert.DoesNotContain("private-case-marker", serialized);
        Assert.DoesNotContain("CASE-00001", serialized);
        Assert.DoesNotContain("outbox", serialized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("processedEvents", serialized, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void FailedExportDoesNotOverwritePreviouslyValidOutput()
    {
        var output = StaticSiteExporter.Export(ContentCatalog.Load(_root), "published");
        var before = File.ReadAllText(Path.Combine(output, "manifest.json"));
        Change("government/government.json", json => json["limits"]!["operationsPerRun"] = 999999);
        Assert.Throws<InvalidOperationException>(() => StaticSiteExporter.Export(ContentCatalog.Load(_root), "published"));
        Assert.Equal(before, File.ReadAllText(Path.Combine(output, "manifest.json")));
    }

    [Fact]
    public void CompileTimeExecutableExtensionUsesTheSameValidatedAgencyContract()
    {
        var registry = new OperationRegistry([new TestOperation()]);
        Change("government/agencies/dia/agency.json", json => json["subscriptions"]![0]!["operation"] = "test.audit");
        var catalog = GovernmentCatalog.Load(_root, registry);
        Assert.Empty(catalog.Errors);
        var run = new GovernmentEngine(catalog, registry).Run(new(), "bootstrap", Epoch, true);
        Assert.Contains(run.State.Audit, x => x.Explanation == "Reviewed executable extension.");
    }
    private sealed class TestOperation : IAdministrativeOperation
    {
        public string Id => "test.audit";
        public OperationOutcome Execute(OperationContext context) => new(context.Case, "Reviewed executable extension.");
    }

    private async Task<PortalDataService> Portal(GovernmentState? state = null)
    {
        string? path = null;
        if (state is not null) { Store().Save(state, 0); path = Path.Combine(_root, "state.json"); }
        var output = StaticSiteExporter.Export(ContentCatalog.Load(_root), "published", "failed", path);
        var portal = new PortalDataService(new HttpClient(new DataHandler(output)) { BaseAddress = new Uri("https://example.test/World.GOV/") });
        await portal.PrepareNavigationAsync(default);
        await portal.EnsureGovernmentLoadedAsync();
        Assert.Null(portal.LoadError); Assert.Null(portal.GovernmentError);
        Assert.Equal("Failed", (await portal.GetBuildReportAsync(default)).BuildStatus);
        return portal;
    }
    private static async Task<string> Render(PortalDataService portal, Dictionary<string, object?>? parameters = null, string locale = "en-US")
    {
        using var services = new ServiceCollection().AddLogging().AddSingleton(portal).AddSingleton<NavigationManager>(new TestNavigation()).BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());
        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            RenderFragment content = builder =>
            {
                builder.OpenComponent<World.GOV.Web.Pages.Government>(0);
                if (parameters is not null) foreach (var (key, value) in parameters) builder.AddAttribute(1, key, value);
                builder.CloseComponent();
            };
            var rendered = await renderer.RenderComponentAsync<CascadingValue<string>>(ParameterView.FromDictionary(new Dictionary<string, object?> { ["Value"] = locale, ["ChildContent"] = content }));
            return rendered.ToHtmlString();
        });
    }
    private sealed class TestNavigation : NavigationManager
    {
        public TestNavigation() => Initialize("https://example.test/World.GOV/", "https://example.test/World.GOV/government");
        protected override void NavigateToCore(string uri, bool forceLoad) { }
    }
    private sealed class DataHandler(string output) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var relative = request.RequestUri!.AbsolutePath["/World.GOV/data/".Length..];
            var path = Path.Combine(output, relative);
            return Task.FromResult(File.Exists(path) ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(File.ReadAllText(path)) } : new HttpResponseMessage(HttpStatusCode.NotFound));
        }
    }

    [Fact]
    public async Task DataOnlyAgencyAppearsInExportAndSharedDynamicPage()
    {
        var example = Path.Combine(ContentCatalog.FindRepositoryRoot(), "templates", "NO_AGENCY", "agency.json");
        var directory = Path.Combine(_root, "government", "agencies", "arc"); Directory.CreateDirectory(directory);
        File.Copy(example, Path.Combine(directory, "agency.json"));
        Assert.Empty(Catalog().Errors);
        var portal = await Portal();
        Assert.Contains(portal.Agencies, x => x.Id == "ARC");
        Assert.Contains("Office of Archived Requests", await Render(portal, new() { ["AgencyId"] = "ARC" }));
    }

    [Fact]
    public async Task CaseTimelineShowsClosureAndUnresolvedProblemWithoutUnsafeHtml()
    {
        var state = Run().State;
        state.Cases[0] = state.Cases[0] with { Title = "<script>alert('x')</script>" };
        var portal = await Portal(state);
        var html = await Render(portal, new() { ["CaseId"] = "CASE-00001" });
        Assert.Contains("Underlying problem solved", html);
        Assert.Contains("Closed", html);
        Assert.Contains("Reopened", html);
        Assert.Contains("&lt;script&gt;", html);
        Assert.DoesNotContain("<script>", html);
        Assert.Equal(ContentCatalog.Load(_root).Incidents.Count, (await portal.GetLandingAsync(default)).IncidentCount);
    }

    [Fact]
    public async Task EmptyGovernmentDoesNotInventActivityAndTranslationsFallBack()
    {
        var portal = await Portal();
        Assert.Equal(0, portal.Government!.Cases);
        Assert.Null(portal.Government.LastRunAt);
        Assert.Equal("Untranslated agency text", portal.Translate("Untranslated agency text", "da-DK"));
        Assert.Contains("No administrative operations have been published.", await Render(portal, new() { ["Section"] = "activity" }));
    }

    [Fact]
    public async Task MalformedGovernmentDetailsShowAnErrorWhileHistoryStillWorks()
    {
        var portal = await Portal(Run().State);
        File.WriteAllText(Path.Combine(_root, "published", "government", "cases", "CASE-00001.json"), "{\"record\":null}");
        var html = await Render(portal, new() { ["CaseId"] = "CASE-00001" });
        Assert.Contains("The selected government dataset could not be loaded.", html);
        Assert.Equal(ContentCatalog.Load(_root).Incidents.Count, (await portal.GetLandingAsync(default)).IncidentCount);
        Assert.Null(portal.LoadError);
    }

    [Fact]
    public async Task MissingGovernmentIndexIsAnErrorRatherThanAnEmptyRegistry()
    {
        var portal = await Portal();
        File.Delete(Path.Combine(_root, "published", "government", "cases", "index.json"));
        Assert.Contains("The selected government dataset could not be loaded.", await Render(portal, new() { ["Section"] = "cases" }));
    }

    [Fact]
    public async Task DanishCaseUsesLocalizedPublicTextAndEnglishDeveloperLabels()
    {
        var html = WebUtility.HtmlDecode(await Render(await Portal(Run().State), new() { ["CaseId"] = "CASE-00001" }, "da-DK"));
        Assert.Contains("Administrativ tidslinje", html);
        Assert.Contains("Det underliggende problem er løst", html);
        Assert.Contains("Developer view", html);
    }
}
