using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed class TerritorialRegistryTests : IDisposable
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("worldgov-geography-");
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    [Theory]
    [InlineData("minimal", null)]
    [InlineData("small", "QAC")]
    public void Seed4202PublishesCatalogIdentityAndEvidence(string profile, string? promotedId)
    {
        var fixture = Generate(profile);
        var result = ContentBenchmark.Run(fixture);
        var paths = result.Passes.Select(pass => Path.Combine(pass.Output, PublishedTerritorialRegistry.DatasetPath)).ToArray();
        Assert.Equal(File.ReadAllBytes(paths[0]), File.ReadAllBytes(paths[1]));
        var registry = JsonSerializer.Deserialize<PublishedTerritorialRegistry>(File.ReadAllText(paths[0]), Json)!;
        var geometry = JsonSerializer.Deserialize<RegistryGeometryFile>(File.ReadAllText(Path.Combine(
            result.Passes[0].Output, PublishedTerritorialRegistry.GeometryPath)), Json)!;
        Assert.True(geometry.IsValid());
        Assert.Equal("synthetic", registry.Source);
        Assert.Equal("QAA", registry.Areas.Single(area => area.Id == "XAA").CountryId);
        Assert.False(registry.Areas.Single(area => area.Id == "country-QAB").HasGeometry);
        var proposal = registry.Areas.Single(area => area.Id == "XAC");
        Assert.Equal(promotedId, proposal.CountryId);
        Assert.Equal(promotedId is null, proposal.ProposalUrl is not null);
        var disputed = registry.Areas.Single(area => area.Id == "XAD");
        Assert.True(disputed.Disputed);
        Assert.Null(disputed.CountryId);
        Assert.Null(disputed.ProposalUrl);
        var place = Assert.Single(registry.Places);
        Assert.Equal("QAA-0600-001", place.IncidentId);
        Assert.Equal("SRC-QAA-FIXTURE-001", place.SourceId);
        Assert.Equal("SYN-1", place.GeographyId);
        Assert.True(HistoricalQuery.TryParse("-0600", out var at));
        Assert.True(HistoricalTime.Overlaps(place.Date, at!));
        Assert.True(HistoricalQuery.TryParse("-0601", out var before));
        Assert.False(HistoricalTime.Overlaps(place.Date, before!));
        var manifest = JsonSerializer.Deserialize<PublishManifest>(File.ReadAllText(Path.Combine(
            result.Passes[0].Output, "manifest.json")), Json)!;
        Assert.Contains(PublishedTerritorialRegistry.DatasetPath, manifest.Datasets);
        Assert.Contains(PublishedTerritorialRegistry.GeometryPath, manifest.Datasets);
    }

    [Theory]
    [InlineData("feature", "Unknown feature")]
    [InlineData("duplicate", "mappings must be unique")]
    [InlineData("proposal", "Unknown proposal")]
    [InlineData("evidence", "Unsupported location evidence")]
    [InlineData("geometry", "Invalid features")]
    public void InvalidGeographyFailsValidationAndExport(string condition, string message)
    {
        var fixture = Generate("minimal");
        var path = Path.Combine(fixture, "geography/registry.json");
        var input = JsonNode.Parse(File.ReadAllText(path))!;
        switch (condition)
        {
            case "feature": input["mappings"]![0]!["featureId"] = "ZZZ"; break;
            case "duplicate": input["mappings"]!.AsArray().Add(input["mappings"]![0]!.DeepClone()); break;
            case "proposal": input["mappings"]![1]!["proposalId"] = "country-unknown"; break;
            case "evidence": input["places"]![0]!["sourceId"] = "SRC-QAA-FIXTURE-002"; break;
            case "geometry":
                File.WriteAllText(Path.Combine(fixture, "geography/modern-reference.geojson"), """
                    {"type":"FeatureCollection","features":[{
                        "type":"Feature","id":"XAA","geometry":{"type":"Polygon","coordinates":[[[0,0],[1,1],[190,2],[0,0]]]},
                        "properties":{"name":"Synthetic","region":"Europe","disputed":false}}]}
                    """);
                break;
        }
        File.WriteAllText(path, input.ToJsonString());

        var issue = Assert.Single(ContentValidator.ValidateGeography(ContentCatalog.Load(fixture)));
        Assert.Equal("GOVDATA060", issue.Code);
        Assert.Contains(message, issue.Message);
        Assert.Throws<InvalidDataException>(() => ContentBenchmark.Run(fixture));
        Assert.Empty(Directory.GetDirectories(fixture, "published-*"));
    }

    [Fact]
    public void PriorCatalogCanStillExportWithoutRegistryDatasets()
    {
        var fixture = Generate("minimal");
        Directory.Move(Path.Combine(fixture, "geography"), Path.Combine(fixture, "unused-geography"));
        Assert.Empty(ContentValidator.ValidateGeography(ContentCatalog.Load(fixture)));
        var output = ContentBenchmark.Run(fixture).Passes[0].Output;
        var manifest = JsonSerializer.Deserialize<PublishManifest>(File.ReadAllText(Path.Combine(output, "manifest.json")), Json)!;
        Assert.DoesNotContain(PublishedTerritorialRegistry.DatasetPath, manifest.Datasets);
        Assert.DoesNotContain(PublishedTerritorialRegistry.GeometryPath, manifest.Datasets);
        Assert.True(File.Exists(Path.Combine(output, "history/QAA.json")));
    }

    private string Generate(string profile)
    {
        var schemas = Directory.CreateDirectory(Path.Combine(_root.FullName, "schemas"));
        foreach (var source in Directory.EnumerateFiles(Path.Combine(ContentCatalog.FindRepositoryRoot(), "schemas"), "*.json"))
            File.Copy(source, Path.Combine(schemas.FullName, Path.GetFileName(source)));
        return ContentFixture.Generate(_root.FullName, profile, 4202);
    }

    public void Dispose() => _root.Delete(recursive: true);
}
