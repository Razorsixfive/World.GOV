using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Cli;
using World.GOV.Core;
using World.GOV.Tooling;
using World.GOV.Web.Services;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class ContentPipelineTests
{
    [Fact]
    public async Task CompilerAndPortalUseTheSameDatedEvidenceAndHandleOlderAndBrokenPublications()
    {
        WriteGraphSidecar();
        var catalog = Load();
        var compiler = HistoricalCompilerCatalog.Open(catalog);
        var germany = compiler.Read("DE");
        var denmark = compiler.Read("DK");
        var earlier = HistoricalCompilerTests.Query("1989-11-08");
        var later = HistoricalCompilerTests.Query("1990-10-03");
        var local = HistoricalCompiler.Compare(germany, earlier, germany, later);
        Assert.Contains(local.Changes, item => item.Id == "DE-1989-001" && item.From is null && item.To == CompilationTiming.Throughout);
        var evidence = Assert.Single(local.To.Relationships, item => item.Record.Id == "DE-REL-SYNTHETIC-DISPUTE");
        Assert.Equal(CompilationTiming.Indeterminate, evidence.Timing);
        Assert.Equal("Disputed", evidence.Record.Relationship!.Evidence.EvidenceStatus);
        Assert.Equal(new[] { "SRC-DE-003", "SRC-DE-007" }, evidence.Record.Relationship.Evidence.Sources);
        Assert.Null(evidence.Record.From.EntityEvidence);
        Assert.DoesNotContain(local.From.Incidents, row => row.Record.Id == "DE-1989-001");
        var crossCountry = HistoricalCompiler.Compare(denmark, earlier, germany, later);
        Assert.Equal("DK", crossCountry.From.CountryId);
        Assert.Equal("DE", crossCountry.To.CountryId);
        var withRegistry = HistoricalCompilerCatalog.Open(ContentCatalog.Load(ContentCatalog.FindRepositoryRoot())).Read("DE");
        Assert.Equal("SRC-DE-004", Assert.Single(HistoricalCompiler.Compile(withRegistry,
            HistoricalCompilerTests.Query("1949-05-24")).IncidentLocations).Record.SourceId);
        Assert.Empty(HistoricalCompiler.Compile(withRegistry, HistoricalCompilerTests.Query("1949-05-22")).IncidentLocations);
        var payload = JsonSerializer.Serialize(local, GraphJson);
        Assert.DoesNotContain("diagnostic", payload, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("IntroducedInGitCommit", payload, StringComparison.OrdinalIgnoreCase);

        var output = StaticSiteExporter.Export(catalog, "compiler-export");
        var path = Path.Combine(output, HistoricalCompilerInput.Path("DE"));
        var bytes = File.ReadAllBytes(path);
        StaticSiteExporter.Export(catalog, "compiler-export");
        Assert.Equal(bytes, File.ReadAllBytes(path));
        using var http = new HttpClient(new ExportedDataHandler(output)) { BaseAddress = new Uri("https://worldgov.test/") };
        var fresh = new PortalDataService(http);
        await fresh.PrepareNavigationAsync(default);
        File.Delete(path);
        await Assert.ThrowsAsync<HttpRequestException>(() => fresh.GetCompilerInputAsync("DE", default));
        File.WriteAllBytes(path, new byte[HistoricalCompilerInput.MaxBytes + 1]);
        await Assert.ThrowsAsync<InvalidDataException>(() => fresh.GetCompilerInputAsync("DE", default));
        File.WriteAllText(path, JsonSerializer.Serialize(germany with { CountryId = "DK" }, GraphJson));
        await Assert.ThrowsAsync<JsonException>(() => fresh.GetCompilerInputAsync("DE", default));
        foreach (var (member, value) in new (string, JsonNode)[]
        {
            ("incidentIds", new JsonArray((JsonNode?)null)),
            ("incidentIds", new JsonArray("DK-1849-001")),
            ("toPeriodId", JsonValue.Create("DE-HIST-MISSING")!)
        })
        {
            var broken = JsonNode.Parse(bytes)!;
            broken["history"]!["transitions"]![0]![member] = value;
            File.WriteAllText(path, broken.ToJsonString());
            await Assert.ThrowsAsync<JsonException>(() => fresh.GetCompilerInputAsync("DE", default));
        }
        File.WriteAllBytes(path, bytes);
        var published = (await fresh.GetCompilerInputAsync("DE", default))!;
        Assert.Equal(payload, JsonSerializer.Serialize(HistoricalCompiler.Compare(published, earlier, published, later), GraphJson));
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => fresh.GetCompilerInputAsync("DE", cancelled.Token));

        var manifestPath = Path.Combine(output, "manifest.json");
        File.WriteAllText(manifestPath, JsonSerializer.Serialize(fresh.Manifest! with
        {
            PublicationId = null, Datasets = fresh.Manifest.Datasets.Where(item => item != HistoricalCompilerInput.Directory).ToArray()
        }, GraphJson));
        await fresh.PrepareNavigationAsync(default);
        Assert.Null(await fresh.GetCompilerInputAsync("DE", default));
    }

    [Fact]
    public void SharedFixtureObservationsKeepIdentityAcrossCountryComparisons()
    {
        var fixture = ContentCatalog.Load(ContentFixture.Generate(_root, "minimal", 4202));
        var compiler = HistoricalCompilerCatalog.Open(fixture);
        var first = compiler.Read("QAA");
        var second = compiler.Read("QAB");
        var shared = first.Incidents.First(item => item.Countries.Count == 2);
        Assert.Equal(shared.VirtualId, Assert.Single(second.Incidents, item => item.Id == shared.Id).VirtualId);
        var date = HistoricalCompilerTests.Query("2000");
        Assert.DoesNotContain(HistoricalCompiler.Compare(first, date, second, date).Changes, item => item.Id == shared.Id);
    }

    [Fact]
    public async Task OversizeCompilerInputReturnsAnExplicitCutoffThroughCliAndBrowserContracts()
    {
        Change(IncidentFile, row => row["historical"]!["summary"] = new string('x', HistoricalCompilerInput.MaxBytes));
        var catalog = Load();
        var local = HistoricalCompilerCatalog.Open(catalog).Read("DK");
        Assert.True(local.ResourceLimit);
        Assert.Empty(local.Incidents);
        var output = StaticSiteExporter.Export(catalog, "compiler-budget");
        using var http = new HttpClient(new ExportedDataHandler(output)) { BaseAddress = new Uri("https://worldgov.test/") };
        var portal = new PortalDataService(http);
        await portal.PrepareNavigationAsync(default);
        var published = (await portal.GetCompilerInputAsync("DK", default))!;
        Assert.True(published.ResourceLimit);
        Assert.True(HistoricalCompiler.Compile(published, HistoricalCompilerTests.Query("1849")).Coverage.ResourceLimit);
        Assert.False((await portal.GetCompilerInputAsync("DE", default))!.ResourceLimit);
    }

    [Fact]
    public async Task ReviewedOperationRequiresExplicitCompatibleRelationshipAndKeepsExistingVirtualIdentity()
    {
        WriteGraphSidecar();
        Change(GraphSidecar, row => row["relationships"]![0]!["virtualOperation"] = "Fork");
        Assert.Contains(ContentValidator.Validate(Load()), item => item.Code == "GOVDATA044" && item.Message.Contains("virtual operation"));
        Assert.Equal(1, await WorldGovCommand.RunAsync(["compile", "DE", "--at", "1990", "--root", _root]));
        Change(GraphSidecar, row =>
        {
            var edges = row["relationships"]!.AsArray();
            edges[0]!["type"] = "Inherited";
            foreach (var (operation, type) in new[] { ("Merge", "Succeeded"), ("Revert", "Replaced"), ("CherryPick", "Inherited") })
            {
                var edge = edges[0]!.DeepClone();
                edge["id"] = $"DE-REL-TEST-{operation.ToUpperInvariant()}";
                edge["type"] = type;
                edge["virtualOperation"] = operation;
                edges.Add(edge);
            }
        });
        var catalog = Load();
        var input = HistoricalCompilerCatalog.Open(catalog).Read("de");
        foreach (var operation in new[] { "Fork", "Merge", "Revert", "CherryPick" })
        {
            var result = VirtualHistoricalGit.Operations(input, operation);
            var record = Assert.Single(result.Records);
            Assert.StartsWith($"VIRTUAL-{operation}-DE-REL-", record.Id);
            Assert.Equal(operation, record.Edge.Relationship!.VirtualOperation);
            Assert.Equal("SRC-DE-003", Assert.Single(result.Sources).Id);
            Assert.Equal("VirtualHistorical", result.Domain);
        }
        var simulated = catalog.GetHistory("DE").First(commit => commit.IncidentId == GraphIncident.Id);
        Assert.Equal(GraphIncident.Id, Assert.Single(VirtualHistoricalGit.Log(input, simulated.Hash).Records).Id);
        Assert.Empty(VirtualHistoricalGit.Log(input, "ba5eba11").Records);
        Assert.NotEmpty(VirtualHistoricalGit.Tags(input).Records);
        Assert.Equal(1, await WorldGovCommand.RunAsync(["diff", "DE@0000", "DK@1850", "--root", _root]));
        Assert.Equal(1, await WorldGovCommand.RunAsync(["dependencies", "DE", "--at", "1990", "--at", "1990", "--root", _root]));
    }
}

public sealed class HistoricalCompilerTests
{
    [Fact]
    public void RelationshipPrecisionUsesWindowOverlapAndPreservesDisappearingEvidence()
    {
        var day = Day(1400, 5, 1);
        var year = day with { Precision = "year", Month = null, Day = null };
        var range = year with { Precision = "range", EndYear = 1401 };
        var input = Input() with
        {
            Relationships = [Edge("RANGE", range), Edge("YEAR", year), Edge("DAY", day),
                Edge("UNORDERED", day with { Calendar = "julian" }), Edge("BCE", Day(-12, 1, 1))]
        };
        var exact = HistoricalCompiler.Dependencies(input, Query("1400-05-01"));
        Assert.Equal(new[] { ("DAY", CompilationTiming.Throughout), ("RANGE", CompilationTiming.Throughout),
                ("UNORDERED", CompilationTiming.Indeterminate), ("YEAR", CompilationTiming.Possible) },
            exact.Relationships.Select(row => (row.Record.Id, row.Timing)));
        Assert.Equal(CompilationTiming.Possible, HistoricalCompiler.Dependencies(input, Query("1400"))
            .Relationships.Single(row => row.Record.Id == "DAY").Timing);
        Assert.Contains(HistoricalCompiler.Dependencies(input, Query("-0012")).Relationships, item => item.Record.Id == "BCE");
        var compare = HistoricalCompiler.Compare(input, Query("1400-05-01"), input, Query("1400-05-02"));
        var disappeared = Assert.Single(compare.Changes);
        Assert.Equal("DAY", disappeared.Id);
        Assert.Null(disappeared.To);
        Assert.Equal("Synthetic review", compare.From.Relationships[0].Record.Relationship!.Attribution);
        Assert.Equal("SRC-QAA-001", Assert.Single(compare.From.Sources).Id);
        var limited = HistoricalCompiler.Compare(input, Query("1400"), HistoricalCompilerInput.Limited("QAA"), Query("1401"));
        Assert.True(limited.To.Coverage.ResourceLimit);
        Assert.Empty(limited.Changes);
    }

    [Fact]
    public void BisectReturnsOverlappingCandidatesAndKeepsUnrankedEvidence()
    {
        var day = Day(1400, 5, 1);
        var dates = new[] { Day(1500, 1, 1), day, day with { Precision = "year", Month = null, Day = null },
            Day(1300, 1, 1) with { Calendar = "julian" }, Day(1200, 1, 1) };
        var input = Input() with
        {
            Incidents = dates.Select((date, index) => new HistoricalObservation($"INC-{index}", $"SIM-{index}", "Synthetic",
                date, ["QAA"], index == 4 ? Evidence with { EvidenceStatus = "Disputed" } : Evidence, "Synthetic")).ToArray()
        };
        var result = VirtualHistoricalGit.Bisect(input, new("Country", "QAA"));
        Assert.Equal(new[] { "INC-2", "INC-1" }, result.EarliestSupported.Select(item => item.Id));
        Assert.Equal(new[] { "INC-4", "INC-3" }, result.Unranked.Select(item => item.Id));
        Assert.Equal("year", result.EarliestSupported[0].Date.Precision);
        Assert.Empty(VirtualHistoricalGit.Bisect(input, new("Institution", "QAA-UNKNOWN")).EarliestSupported);
    }

    internal static HistoricalQuery Query(string value) =>
        HistoricalQuery.TryParse(value, out var query) ? query : throw new ArgumentException(value);

    private static HistoricalDate Day(int year, int month, int day) =>
        new() { Precision = "day", Calendar = "gregorian", DisplayText = "Synthetic", StartYear = year, Month = month, Day = day };

    private static HistoricalCompilerInput Input() =>
        HistoricalCompilerInput.Limited("QAA") with
        {
            ResourceLimit = false, Sources = [new("SRC-QAA-001", "Synthetic", "https://example.test/", null, null)]
        };

    private static readonly HistoricalContext Evidence =
        new() { EvidenceStatus = "Documented", Summary = "Synthetic evidence", Sources = ["SRC-QAA-001"] };

    private static HistoricalGraphEdge Edge(string id, HistoricalDate date)
    {
        var from = new HistoricalGraphNode(new("Country", "QAA"), "Synthetic country", ["QAA"]);
        var to = new HistoricalGraphNode(new("Institution", "QAA-ENTITY-OFFICE"), "Synthetic institution", ["QAA"]);
        return new(id, from, to, "Inspired", "countries/synthetic/relationships.json", null,
            new(id, from.Reference, to.Reference, "Inspired", "DocumentedRelationship", date, Evidence, "Synthetic review", "docs/development.md#profiles"));
    }
}
