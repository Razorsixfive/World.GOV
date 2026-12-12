using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Json.Schema;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed class HistoryApiTests : IDisposable
{
    private readonly DirectoryInfo _temp = Directory.CreateTempSubdirectory("worldgov-api-");
    private readonly string _output;
    private readonly string _manifest;
    private readonly string _index;
    private readonly string _page;

    public HistoryApiTests()
    {
        var schemas = Directory.CreateDirectory(Path.Combine(_temp.FullName, "schemas"));
        foreach (var source in Directory.EnumerateFiles(Path.Combine(ContentCatalog.FindRepositoryRoot(), "schemas"), "*.json"))
            File.Copy(source, Path.Combine(schemas.FullName, Path.GetFileName(source)));
        var fixture = ContentFixture.Generate(_temp.FullName, "minimal", 516);
        _output = ContentBenchmark.Run(fixture).Passes[0].Output;
        _manifest = Path.Combine(_output, "manifest.json");
        _index = Path.Combine(_output, "api-v1", "index.json");
        _page = Path.Combine(_output, "api-v1", "incidents-0000.json");
    }

    private static JsonNode Read(string path) => JsonNode.Parse(File.ReadAllBytes(path))!;
    private static string Hash(string path) => Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));

    private void Rebind()
    {
        var index = Read(_index);
        index["pageSha256"]![0] = Hash(_page);
        File.WriteAllText(_index, index.ToJsonString());
        var manifest = Read(_manifest);
        manifest["apiV1Sha256"] = Hash(_index);
        File.WriteAllText(_manifest, manifest.ToJsonString());
    }

    [Fact]
    public void ClosedSchemasAndStableLinksKeepSyntheticHistorySeparate()
    {
        void Check(string name, string file)
        {
            using var schema = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(_temp.FullName, "schemas",
                $"history-api-{name}-v1.schema.json")));
            using var payload = JsonDocument.Parse(File.ReadAllBytes(file));
            Assert.True(JsonSchema.Build(schema.RootElement).Evaluate(payload.RootElement).IsValid);
        }
        Check("index", _index);
        Check("page", _page);
        var snapshot = HistoryApi.Read(_output)!;
        Assert.True(snapshot.Index.Synthetic);
        Assert.Equal(10, snapshot.Incidents.Count);
        Assert.Contains(snapshot.Incidents, row => row.CountryIds.Length == 2);
        Assert.Contains(snapshot.Incidents, row => row.EvidenceStatus == "Uncertain" && row.Uncertainty != null);
        Assert.All(snapshot.Incidents, row => Assert.Single(row.SourceIds));
        var manifest = Read(_manifest).AsObject();
        manifest.Remove("apiV1Sha256");
        File.WriteAllText(_manifest, manifest.ToJsonString());
        Assert.Null(HistoryApi.Read(_output)); // Stale files are never discovered by scanning a legacy export.
        manifest["apiV1Sha256"] = null;
        File.WriteAllText(_manifest, manifest.ToJsonString());
        Assert.Throws<InvalidDataException>(() => HistoryApi.Read(_output));
    }

    [Fact]
    public void RejectsMixedGenerationsStaleMissingAndCorruptPages()
    {
        var manifest = Read(_manifest);
        manifest["publicationId"] = new string('a', 64);
        File.WriteAllText(_manifest, manifest.ToJsonString());
        Assert.Throws<InvalidDataException>(() => HistoryApi.Read(_output));
        manifest["publicationId"] = Read(_index)["publicationId"]!.ToString();
        File.WriteAllText(_manifest, manifest.ToJsonString());
        var stale = Path.Combine(_output, "api-v1", "incidents-0001.json");
        File.Copy(_page, stale);
        Assert.Throws<InvalidDataException>(() => HistoryApi.Read(_output));
        File.Delete(stale);
        File.AppendAllText(_page, " ");
        Assert.Throws<InvalidDataException>(() => HistoryApi.Read(_output));
        File.WriteAllBytes(_page, new byte[1024 * 1024 + 1]);
        Assert.Throws<InvalidDataException>(() => HistoryApi.Read(_output));
        File.Delete(_page);
        Assert.Throws<InvalidDataException>(() => HistoryApi.Read(_output));
    }

    [Fact]
    public void RecomputedChecksumsCannotRemoveIncidentOwnershipOrEvidenceQualifications()
    {
        var rows = Read(_page);
        var row = rows[0]!;
        var owner = row["id"]!.ToString().Split('-')[0];
        row["countryIds"] = new JsonArray(owner == "QAA" ? "QAB" : "QAA");
        File.WriteAllText(_page, rows.ToJsonString());
        Rebind();
        Assert.Throws<InvalidDataException>(() => HistoryApi.Read(_output));

        row["countryIds"] = new JsonArray(owner);
        foreach (var status in new[] { "Disputed", "Uncertain", "Interpretive" })
        {
            row["evidenceStatus"] = status;
            row["uncertainty"] = " ";
            File.WriteAllText(_page, rows.ToJsonString());
            Rebind();
            Assert.Throws<InvalidDataException>(() => HistoryApi.Read(_output));
        }
        row["uncertainty"] = "Synthetic interpretation for review.";
        File.WriteAllText(_page, rows.ToJsonString());
        Rebind();
        Assert.NotNull(HistoryApi.Read(_output));
    }

    [Fact]
    public void RecomputedChecksumsCannotAuthorizeNewFieldsPathsOrDuplicateIdentities()
    {
        var rows = Read(_page);
        var original = rows[1]!["id"]!.ToString();
        rows[1]!["id"] = rows[0]!["id"]!.ToString();
        File.WriteAllText(_page, rows.ToJsonString());
        Rebind();
        Assert.Throws<InvalidDataException>(() => HistoryApi.Read(_output));
        rows[1]!["id"] = original;
        rows[1]!["privateBody"] = "denied";
        File.WriteAllText(_page, rows.ToJsonString());
        Rebind();
        Assert.Throws<JsonException>(() => HistoryApi.Read(_output));
        var index = Read(_index);
        index["path"] = "../government/manifest.json";
        File.WriteAllText(_index, index.ToJsonString());
        Rebind();
        Assert.Throws<JsonException>(() => HistoryApi.Read(_output));
        File.WriteAllText(_manifest, "{\"schemaVersion\":1," + File.ReadAllText(_manifest)[1..]);
        Assert.Throws<JsonException>(() => HistoryApi.Read(_output));
    }

    public void Dispose() => _temp.Delete(true);
}
