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
    private const string GraphSidecar = "countries/germany/relationships.json";
    private static readonly HistoricalNodeRef GraphIncident = new("Incident", "DE-1990-001");
    private static readonly HistoricalNodeRef GraphOffice = new("Institution", "DE-ENTITY-SYNTHETIC-OFFICE");
    private static readonly JsonSerializerOptions GraphJson = new(JsonSerializerDefaults.Web);

    [Fact]
    public void RepeatedExportKeepsOpenGraphAndRepairsAlteredPartitions()
    {
        var catalog = Load();
        var output = StaticSiteExporter.Export(catalog, "graph-repeat");
        var generation = Assert.Single(Directory.GetDirectories(Path.Combine(output, PublishedHistoricalGraph.Directory)));
        var index = Path.Combine(generation, "index.json");
        var expected = File.ReadAllBytes(index);
        var marker = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        File.SetLastWriteTimeUtc(index, marker);
        using (File.OpenRead(index))
        {
            StaticSiteExporter.Export(catalog, "graph-repeat");
            Assert.Equal(marker, File.GetLastWriteTimeUtc(index));
        }
        File.WriteAllBytes(index, new byte[expected.Length]);
        StaticSiteExporter.Export(catalog, "graph-repeat");
        Assert.Equal(expected, File.ReadAllBytes(index));
        Assert.Empty(Directory.GetDirectories(output, ".graph-pending-*"));
    }

    [Fact]
    public async Task GraphPreservesLegacyLinksAcrossLabelEditsAndSchemaAbsence()
    {
        File.Delete(Path.Combine(_root, "schemas/historical-relationships-v1.schema.json"));
        var old = Load();
        var graph = HistoricalGraphIndex.Create(old);
        Assert.All(old.Incidents, row => Assert.True(graph.Contains(new("Incident", row.Id))));
        Assert.All(old.HistoricalDatasets.SelectMany(history => history.Periods),
            row => Assert.True(graph.Contains(new("ConstitutionalPeriod", row.Id))));
        var relation = old.FindById(GraphIncident.Id)!.Relations[0];
        var before = (await graph.TraverseAsync(new(GraphIncident, Direction: HistoricalGraphDirection.Outgoing))).Steps
            .First(step => step.Edge.LegacyLabel == relation.Label).Edge;
        const string label = "Updated context label in isolated test data";
        Change("countries/germany/incidents/DE-1990-001.json", record => record["relations"]![0]!["label"] = label);
        var after = (await HistoricalGraphIndex.Create(Load()).TraverseAsync(new(GraphIncident, Direction: HistoricalGraphDirection.Outgoing)))
            .Steps.Single(step => step.Edge.Id == before.Id).Edge;
        Assert.Equal(before.From, after.From, (first, second) => first.Reference == second.Reference && first.Name == second.Name);
        Assert.Equal(before.To.Reference, after.To.Reference);
        Assert.Equal(relation.Type, after.Type);
        Assert.Equal(label, after.LegacyLabel);
        Assert.Null(after.Relationship);
    }

    [Fact]
    public async Task SourcedGraphRoundTripsAndRevokedShardsLeaveReusedExport()
    {
        WriteGraphSidecar();
        var graph = HistoricalGraphIndex.Create(Load());
        var query = new HistoricalGraphQuery(GraphOffice, 2, IncludeLegacy: false);
        var local = await graph.TraverseAsync(query);
        Assert.True(local.HasCycle);
        Assert.Equal(2, local.Steps.Count);
        Assert.Contains(local.Steps, step => step.Edge.Relationship?.Evidence.EvidenceStatus == "Disputed");
        Assert.Contains(local.Steps, step => step.Edge.Relationship?.Period.Precision == "unknown");
        Assert.Equal(new[] { "SRC-DE-003", "SRC-DE-007" }, local.Sources.Select(source => source.Id));

        var output = StaticSiteExporter.Export(Load(), "graph-export");
        using var http = new HttpClient(new ExportedDataHandler(output)) { BaseAddress = new Uri("https://worldgov.test/") };
        var portal = new PortalDataService(http);
        await portal.PrepareNavigationAsync(default);
        var (status, published) = await portal.GetHistoricalGraphAsync(query, default);
        Assert.Equal(HistoricalGraphAvailability.Available, status);
        Assert.Equal(JsonSerializer.Serialize(local, GraphJson), JsonSerializer.Serialize(published, GraphJson));
        Assert.Equal(HistoricalGraphAvailability.UnknownPage,
            (await portal.GetHistoricalGraphAsync(query with { Page = 2 }, default)).Availability);
        var graphDirectory = Path.Combine(output, Path.GetDirectoryName(Assert.Single(portal.Manifest!.Datasets, PublishedHistoricalGraph.IsIndexPath))!);
        var adjacency = Path.Combine(graphDirectory, PublishedHistoricalAdjacency.Path(GraphOffice, 1));
        var bytes = File.ReadAllBytes(adjacency);

        // A fresh reader must distinguish advertised files that are broken or missing from missing nodes.
        var fresh = new PortalDataService(http);
        await fresh.PrepareNavigationAsync(default);
        File.Delete(adjacency);
        await Assert.ThrowsAsync<HttpRequestException>(() => fresh.GetHistoricalGraphAsync(query, default));
        File.WriteAllBytes(adjacency, new byte[PublishedHistoricalAdjacency.MaxBytes + 1]);
        await Assert.ThrowsAsync<InvalidDataException>(() => fresh.GetHistoricalGraphAsync(query, default));
        File.WriteAllBytes(adjacency, bytes);
        Assert.Equal(HistoricalGraphAvailability.Available, (await fresh.GetHistoricalGraphAsync(query, default)).Availability);

        File.Delete(Path.Combine(_root, GraphSidecar));
        StaticSiteExporter.Export(Load(), "graph-export");
        await portal.PrepareNavigationAsync(default);
        Assert.False(Directory.Exists(graphDirectory));
        Assert.Equal(HistoricalGraphAvailability.UnknownNode, (await portal.GetHistoricalGraphAsync(query, default)).Availability);
        var empty = await portal.GetHistoricalGraphAsync(new(new("Country", "DE")), default);
        Assert.Equal(HistoricalGraphAvailability.Available, empty.Availability);
        Assert.Empty(empty.Result!.Steps);
        Assert.False(empty.Result.HasRecordedRelationships);

        var manifestPath = Path.Combine(output, "manifest.json");
        var manifest = JsonSerializer.Deserialize<PublishManifest>(File.ReadAllBytes(manifestPath), GraphJson)!;
        File.WriteAllBytes(manifestPath, JsonSerializer.SerializeToUtf8Bytes(manifest with
        { PublicationId = null, Datasets = manifest.Datasets.Where(path => !PublishedHistoricalGraph.IsIndexPath(path)).ToArray() }, GraphJson));
        await portal.PrepareNavigationAsync(default);
        Assert.False(portal.HasHistoricalGraph);
        Assert.Equal(HistoricalGraphAvailability.Unavailable, (await portal.GetHistoricalGraphAsync(query, default)).Availability);
    }

    [Fact]
    public async Task SidecarValidationRejectsFabricatedReferencesAndChronologicalCausality()
    {
        WriteGraphSidecar();
        Change(GraphSidecar, row =>
        {
            var edges = row["relationships"]!.AsArray();
            edges[0]!["basis"] = "ChronologicalAssociation";
            edges[0]!["evidence"]!["sources"]![0] = "SRC-DE-003-missing";
            edges[0]!["period"]!["startYear"] = 1991;
            edges[0]!["period"]!["endYear"] = 1990;
            edges[0]!["period"]!["precision"] = "range";
            edges[0]!["to"]!["id"] = "DK-1990-999";
            edges[1]!["id"] = edges[0]!["id"]!.GetValue<string>();
            edges[1]!["evidence"]!["sources"] = new JsonArray("SRC-DE-003");
        });
        var issues = ContentValidator.Validate(Load(), "DE").Where(issue => issue.Code == "GOVDATA044").ToArray();
        foreach (var reason in new[] { "unique country-owned ID", "Both endpoints", "incompatible",
                     "registered historical source", "applicable period", "at least two" })
            Assert.Contains(issues, issue => issue.Message.Contains(reason, StringComparison.Ordinal));
        Assert.Equal(1, await WorldGovCommand.RunAsync(["graph", GraphOffice.ToString(), "--root", _root]));
        Change(GraphSidecar, row => row["entities"]![0]!["reference"]!["id"] = "DE--ENTITY-BAD");
        Assert.Contains(Load().LoadIssues, issue => issue.FilePath?.EndsWith(GraphSidecar, StringComparison.Ordinal) == true);
    }

    [Fact]
    public void GraphSidecarParticipatesInDraftSnapshotsAndRevalidatesPeriodReplacement()
    {
        WriteGraphSidecar();
        var authored = Load();
        var period = authored.FindHistoricalDataset("DE")!.Periods[0];
        Change(GraphSidecar, row => row["relationships"]![0]!["to"] = JsonSerializer.SerializeToNode(
            new HistoricalNodeRef("ConstitutionalPeriod", period.Id), GraphJson));
        var review = new DraftCatalog(_root, default);
        var draft = new DraftContent("fixture-period", 1, new("constitutional-period", period.Id, "DE", null, "edit"),
            JsonSerializer.SerializeToElement(period, GraphJson));
        Assert.DoesNotContain(review.Evaluate([draft], default).Findings, issue => issue.Code == "GOVDATA044");
        Change(GraphSidecar, row => row["relationships"]![0]!["to"]!["id"] = "DE-HIST-MISSING");
        Assert.False(review.IsCurrent(default));
        var reloaded = new DraftCatalog(_root, default);
        Assert.Contains(reloaded.Evaluate([draft], default).Findings, issue => issue.Code == "GOVDATA044");
    }

    private void WriteGraphSidecar()
    {
        var evidence = new HistoricalContext { Summary = "An invented relationship in an isolated test catalog.",
            EvidenceStatus = "Documented", Sources = ["SRC-DE-003"] };
        var period = new HistoricalDate { Precision = "year", Calendar = "gregorian", DisplayText = "1990", StartYear = 1990 };
        var relationship = new HistoricalRelationship("DE-REL-SYNTHETIC", GraphOffice, GraphIncident, "Enabled",
            "DocumentedRelationship", period, evidence, "Synthetic test", "docs/development.md#profiles");
        var conflict = relationship with
        {
            Id = "DE-REL-SYNTHETIC-DISPUTE", From = GraphIncident, To = GraphOffice, Type = "Disputed", Basis = "ScholarlyInterpretation",
            Period = period with { Precision = "unknown", StartYear = null, DisplayText = "Unknown" },
            Evidence = evidence with { EvidenceStatus = "Disputed", Sources = ["SRC-DE-003", "SRC-DE-007"],
                Uncertainty = "Two synthetic accounts disagree." }
        };
        File.WriteAllBytes(Path.Combine(_root, GraphSidecar), JsonSerializer.SerializeToUtf8Bytes(
            new HistoricalRelationshipDataset(1, "DE", [new(GraphOffice, "Synthetic test office", evidence)], [relationship, conflict]), GraphJson));
    }
}

public sealed class HistoricalGraphTraversalTests
{
    [Fact]
    public async Task MixedDirectionsDeduplicateAndDetectSelfAndMutualCycles()
    {
        var a = Node(1);
        var b = Node(2);
        var c = Node(3);
        var ab = Edge(a, b);
        var ba = Edge(b, a);
        var aa = Edge(a, a);
        var cb = Edge(c, b);
        var pages = new Dictionary<HistoricalNodeRef, PublishedHistoricalAdjacency>
        {
            [a.Reference] = Page(a, [ab, aa], [ba, aa]),
            [b.Reference] = Page(b, [ba], [ab, cb]),
            [c.Reference] = Page(c, [cb], [])
        };
        var query = new HistoricalGraphQuery(a.Reference, 2);
        Task<PublishedHistoricalAdjacency?> Read(HistoricalNodeRef node, int _, CancellationToken token) =>
            Task.FromResult(pages.GetValueOrDefault(node));
        var result = await HistoricalGraph.TraverseAsync(query, Read);
        Assert.True(result.HasCycle);
        Assert.Equal(new[] { ab.Id, aa.Id, ba.Id, cb.Id }, result.Steps.Select(step => step.Edge.Id));
        Assert.Equal(2, result.Steps[^1].Depth);
        var outgoing = await HistoricalGraph.TraverseAsync(query with { Direction = HistoricalGraphDirection.Outgoing }, Read);
        Assert.DoesNotContain(outgoing.Steps, step => step.Edge == cb);
        var reviewed = await HistoricalGraph.TraverseAsync(query with { IncludeLegacy = false }, Read);
        Assert.Empty(reviewed.Steps);
        Assert.True(reviewed.HasRecordedRelationships);
        Assert.False(reviewed.HasCycle);
        Assert.Equal(1, reviewed.LoadedNodes);
    }

    [Theory]
    [InlineData(3, HistoricalGraph.MaxNodes, 72)]
    [InlineData(32, 8, HistoricalGraph.MaxInspectedEdges)]
    public async Task DenseOrBroadGraphsStopAtTheExactBudget(int degree, int nodes, int inspections)
    {
        var result = await HistoricalGraph.TraverseAsync(new(Node(1).Reference, HistoricalGraph.MaxDepth),
            (reference, _, _) =>
            {
                var number = int.Parse(reference.Id);
                var node = Node(number);
                var edges = Enumerable.Range(number * degree, degree).Select(target => Edge(node, Node(target))).ToArray();
                return Task.FromResult<PublishedHistoricalAdjacency?>(Page(node, edges, []));
            });
        Assert.True(result.Limited);
        Assert.Equal(nodes, result.LoadedNodes);
        Assert.Equal(inspections, result.InspectedEdges);
        Assert.Equal(inspections, result.Steps.Count);
    }

    [Fact]
    public async Task TraversalRejectsInvalidInputsAndStopsWhenReadIsCancelled()
    {
        var node = Node(1);
        using var cancel = new CancellationTokenSource();
        int reads = 0;
        Task<PublishedHistoricalAdjacency?> Read(HistoricalNodeRef _, int page, CancellationToken token)
        {
            Assert.Equal(1, page);
            Assert.Equal(cancel.Token, token);
            reads++;
            cancel.Cancel();
            return Task.FromResult<PublishedHistoricalAdjacency?>(Page(node, [], []));
        }
        await Assert.ThrowsAsync<ArgumentException>(() => HistoricalGraph.TraverseAsync(new(node.Reference, 5), Read));
        Assert.Equal(0, reads);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => HistoricalGraph.TraverseAsync(new(node.Reference), Read, cancel.Token));
        Assert.Equal(1, reads);
        Assert.Null(HistoricalNodeRef.Parse("Incident:DE--123"));
        Assert.Null(HistoricalNodeRef.Parse("Incident:DE-123-"));
    }

    private static HistoricalGraphNode Node(int number) => new(new("Institution", number.ToString()), $"Node {number}", ["DK"]);
    private static HistoricalGraphEdge Edge(HistoricalGraphNode from, HistoricalGraphNode to) =>
        new($"{from.Reference.Id}-{to.Reference.Id}", from, to, "Context", "Synthetic", "Synthetic context", null);
    private static PublishedHistoricalAdjacency Page(HistoricalGraphNode node, IReadOnlyList<HistoricalGraphEdge> outgoing,
        IReadOnlyList<HistoricalGraphEdge> incoming) => new(1, 1, node, outgoing, incoming, outgoing.Count, incoming.Count, []);
}
