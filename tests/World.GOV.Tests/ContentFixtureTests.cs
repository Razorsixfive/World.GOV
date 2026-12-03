using System.Text.Json.Nodes;
using World.GOV.Cli;
using World.GOV.Core;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed class ContentFixtureTests : IDisposable
{
    private readonly DirectoryInfo _temp = Directory.CreateTempSubdirectory("worldgov-fixtures-");

    private string Workspace(string name)
    {
        var root = Path.Combine(_temp.FullName, name);
        var schemas = Directory.CreateDirectory(Path.Combine(root, "schemas"));
        foreach (var source in Directory.EnumerateFiles(Path.Combine(ContentCatalog.FindRepositoryRoot(), "schemas"), "*.json"))
            File.Copy(source, Path.Combine(schemas.FullName, Path.GetFileName(source)));
        return root;
    }

    [Fact]
    public async Task MinimalFixtureIsExplicitAndCanDriveAnExecutableModuleAndIntelligenceCase()
    {
        var root = Workspace("checkout");
        var fixture = ContentFixture.Generate(root, "minimal", 42);
        Assert.Equal(fixture, ContentFixture.Open(root, fixture));
        Assert.Throws<ArgumentException>(() => ContentFixture.Open(root, root));
        Assert.Throws<IOException>(() => ContentFixture.Generate(root, "minimal", 42));
        Assert.Equal(0, await WorldGovCommand.RunAsync(["content", "validate-fixture", "--root", root, "--fixture", fixture]));
        var content = ContentCatalog.Load(fixture);
        var government = GovernmentCatalog.LoadForContent(content);
        Assert.Empty(ContentValidator.Validate(content));
        Assert.Empty(government.Errors);
        Assert.Equal(2, content.Countries.Count);
        Assert.Equal(10, content.Incidents.Count);
        Assert.Contains(content.Incidents, row => row.Date.StartYear < 0);
        Assert.Contains(content.Incidents, row => row.Date.Precision == "day" && row.Date.StartYear >= 1800);
        Assert.Contains(content.Incidents, row => row.Date.Circa && row.Historical.EvidenceStatus == "Uncertain");
        Assert.Contains(content.Incidents, row => row.Date.Precision == "range");
        Assert.Contains(content.Incidents, row => row.CountryIds.Count == 2);
        Assert.Contains(content.Incidents, row => row.Translations.ContainsKey("da-DK"));
        Assert.Contains(content.Incidents, row => row.Translations.Count == 0);
        Assert.Null(content.FindCountry("QAB")!.ExtensionAssembly);

        ICountryModule module = new ExampleModule(content);
        Assert.Equal(typeof(ExampleModule).Assembly.GetName().Name, module.Definition.ExtensionAssembly);
        Assert.Contains(module.GetIncidents(), row => row.CountryIds.Count == 2);
        var run = new GovernmentEngine(government).Run(new(), "fixture-intelligence", DateTimeOffset.UnixEpoch, demonstration: true);
        Assert.Equal(3, run.Operations);
        Assert.Contains(run.State.Audit.SelectMany(d => d.Finding?.Links ?? []),
            link => link.From.Contains("QAA/FIX-ASSESS") && link.To.Contains("QAB/FIX-REVIEW"));
        var simulation = Assert.Single(government.ConstitutionalScenarios);
        Assert.All(simulation.HistoricalIncidents, id => Assert.NotNull(content.FindById(id)));
        var constitutionalRun = new GovernmentEngine(government).Run(run.State, simulation.Id, DateTimeOffset.UnixEpoch, demonstration: true);
        var transition = Assert.Single(constitutionalRun.State.Audit.Select(x => x.ConstitutionalTransition).OfType<ConstitutionalTransition>());
        Assert.Equal(ConstitutionalOutcome.InstitutionalFork, transition.Outcome);
        Assert.Equal(new DateOnly(900, 1, 1), transition.Before.Effective);
        Assert.Equal(new DateOnly(1400, 1, 1), transition.After.Effective);
        Assert.Contains("records-act", transition.After.LawRegister);
    }

    [Fact]
    public async Task ProductionEntrypointsRejectFixtureAndCopiedSyntheticRecords()
    {
        var fixture = ContentFixture.Generate(Workspace("checkout"), "minimal", 42);
        Assert.Equal(1, await WorldGovCommand.RunAsync(["validate", "--root", fixture]));
        Assert.Equal(1, await WorldGovCommand.RunAsync(["government", "status", "--root", fixture]));
        Assert.Throws<InvalidOperationException>(() => StaticSiteExporter.Export(ContentCatalog.Load(fixture)));
        Assert.False(Directory.Exists(Path.Combine(fixture, "publish-data")));
        File.Delete(Path.Combine(fixture, ".worldgov-fixture.json"));
        var unmarked = ContentCatalog.Load(fixture);
        Assert.Contains(ContentValidator.Validate(unmarked), issue => issue.Code == "GOVDATA042");
        Assert.Throws<InvalidOperationException>(() => StaticSiteExporter.Export(unmarked));
    }

    [Fact]
    public void SameSeedProducesIdenticalInputsAndExports()
    {
        var first = ContentFixture.Generate(Workspace("first"), "minimal", 42);
        var second = ContentFixture.Generate(Workspace("second"), "minimal", 42);
        var different = ContentFixture.Generate(Workspace("third"), "minimal", 1);
        CompareFiles(first, second);
        Assert.All(Directory.EnumerateFiles(first, "*.json", SearchOption.AllDirectories),
            file => Assert.DoesNotContain('\r', File.ReadAllText(file)));
        Assert.False(File.ReadAllBytes(Path.Combine(first, ".worldgov-fixture.json"))
            .SequenceEqual(File.ReadAllBytes(Path.Combine(different, ".worldgov-fixture.json"))));
        Assert.NotEqual(ContentCatalog.Load(first).Incidents.Select(i => i.Id), ContentCatalog.Load(different).Incidents.Select(i => i.Id));

        var result = ContentBenchmark.Run(first);
        Assert.Equal(2, result.Passes.Count);
        Assert.All(result.Passes, pass => Assert.Equal(1, pass.CasePartitionRows));
        Assert.Equal(result.Passes[0].HistoricalProjectionHash, result.Passes[1].HistoricalProjectionHash);
        CompareFiles(result.Passes[0].Output, result.Passes[1].Output);
        Assert.DoesNotContain('\r', File.ReadAllText(Path.Combine(result.Passes[1].Output, "manifest.json")));
        var differentExport = ContentBenchmark.Run(different).Passes[0].Output;
        var firstManifest = JsonNode.Parse(File.ReadAllText(Path.Combine(result.Passes[0].Output, "manifest.json")))!;
        var differentManifest = JsonNode.Parse(File.ReadAllText(Path.Combine(differentExport, "manifest.json")))!;
        Assert.Equal(firstManifest["generatedAt"]!.ToString(), differentManifest["generatedAt"]!.ToString());
        Assert.NotEqual(firstManifest["publicationId"]!.ToString(), differentManifest["publicationId"]!.ToString());
    }

    [Fact]
    public void GeneratedCatalogResolvesSharedCountriesSourcesAndRelationshipsAtScale()
    {
        var fixture = ContentFixture.Generate(Workspace("checkout"), "medium", 42);
        var content = ContentCatalog.Load(fixture);
        var government = GovernmentCatalog.LoadForContent(content);
        ContentBenchmark.ValidateFixture(fixture, content, government);
        Assert.Equal(1_000, content.Incidents.Count);
        Assert.Equal(38, content.HistoricalDatasets.Count);
        Assert.Null(content.FindHistoricalDataset("QAD"));
        var history = content.FindHistoricalDataset("QAA")!;
        Assert.True(HistoricalQuery.TryParse("1400", out var year));
        var ambiguous = HistoricalProjection.AsOf(history, content.GetByCountry("QAA"), year!);
        Assert.Equal(2, ambiguous.Periods.Count);
        Assert.All(ambiguous.Periods, period => Assert.Equal(HistoricalTiming.Possible, period.Timing));
        Assert.Contains("SRC-QAA-FIXTURE-003", Assert.Single(ambiguous.Transitions).Transition.Evidence.Sources);
        var registry = content.GetSourceRegistry().ToDictionary(row => row.Id);
        foreach (var record in content.Incidents)
        {
            Assert.Same(record, content.FindById(record.Id.ToLowerInvariant()));
            Assert.All(record.CountryIds, id => Assert.Contains(record, content.GetByCountry(id)));
            Assert.All(record.Historical.Sources, id => Assert.Contains(record.Id, registry[id].IncidentIds));
            Assert.All(record.Relations, relation => Assert.Contains(record, content.GetIncomingRelations(relation.IncidentId)));
        }
    }

    [Fact]
    public void DraftBaseRecheckDetectsAnAuthoredFileRemovalAndAnOptionalFileAddition()
    {
        var root = ContentFixture.Generate(Workspace("checkout"), "small", 4202);
        var missingHistory = Path.Combine(root, "countries", "synthetic-fixture-qad", "history.json");
        var incident = Path.Combine(root, "countries", "synthetic-fixture-qaa", "incidents", "QAA-1400-003.json");
        var draft = new DraftCatalog(root, default);
        var bytes = File.ReadAllBytes(incident);
        File.Delete(incident);
        Assert.False(draft.IsCurrent(default));
        var catalog = ContentCatalog.Load(new CatalogReadScope(root));
        Assert.Contains(catalog.LoadIssues, issue => issue.Check == "reference" && issue.Field == "incidentFiles");
        File.WriteAllBytes(incident, bytes);
        Assert.True(draft.IsCurrent(default));
        File.WriteAllText(missingHistory, "{}");
        Assert.False(draft.IsCurrent(default));
    }

    private static void CompareFiles(string first, string second)
    {
        var files = Directory.EnumerateFiles(first, "*", SearchOption.AllDirectories).Select(f => Path.GetRelativePath(first, f)).Order().ToArray();
        Assert.Equal(files, Directory.EnumerateFiles(second, "*", SearchOption.AllDirectories).Select(f => Path.GetRelativePath(second, f)).Order());
        foreach (var relative in files)
            Assert.True(File.ReadAllBytes(Path.Combine(first, relative)).SequenceEqual(File.ReadAllBytes(Path.Combine(second, relative))), relative);
    }

    private sealed class ExampleModule(ContentCatalog content) : ICountryModule
    {
        public CountryDefinition Definition { get; } = content.FindCountry("QAA")!;
        public IEnumerable<GovernmentIncident> GetIncidents() => content.GetByCountry(Definition.Id);
    }

    public void Dispose() => _temp.Delete(recursive: true);
}
