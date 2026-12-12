using System.Text.Json;
using System.Text.Json.Nodes;
using System.IO.Compression;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public static class GovernmentPublicationVerifier
{
    public static void Verify(string directory, GovernmentCatalog catalog, GovernmentState state, bool requireCanonical = true)
    {
        GovernmentStateStore.Validate(state, catalog);
        if (requireCanonical && state.CanonicalRepository != catalog.Configuration.Repository)
            throw new InvalidDataException("Canonical publication cannot use demonstration state.");
        var path = Path.Combine(directory, "government");
        var manifest = JsonSerializer.Deserialize<GovernmentManifest>(File.ReadAllText(Path.Combine(path, "manifest.json")), GovernmentCatalog.JsonOptions)
            ?? throw new InvalidDataException("Government manifest missing.");
        var expected = GovernmentProjection.Create(catalog, state, manifest.GeneratedAt);
        var actualPaths = Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories)
            .Select(x => Path.GetRelativePath(path, x).Replace('\\', '/')).ToArray();
        if (!actualPaths.Where(x => x.EndsWith(".json", StringComparison.Ordinal)).Order(StringComparer.Ordinal).SequenceEqual(expected.Keys.Order(StringComparer.Ordinal)))
            throw new InvalidDataException("Public dataset file set differs from the approved projection.");
        foreach (var compressed in actualPaths.Where(x => !x.EndsWith(".json", StringComparison.Ordinal)))
        {
            var extension = Path.GetExtension(compressed);
            var original = compressed[..^extension.Length];
            if (extension is not ".gz" and not ".br" || !expected.ContainsKey(original)) throw new InvalidDataException("Unexpected public artifact file.");
            var bytes = File.ReadAllBytes(Path.Combine(path, original));
            using var input = File.OpenRead(Path.Combine(path, compressed));
            using Stream decoded = extension == ".gz" ? new GZipStream(input, CompressionMode.Decompress) : new BrotliStream(input, CompressionMode.Decompress);
            using var result = new MemoryStream();
            var buffer = new byte[8192]; int count;
            while ((count = decoded.Read(buffer)) > 0)
            {
                if (result.Length + count > bytes.Length) throw new InvalidDataException("Compressed public dataset differs from the approved copy.");
                result.Write(buffer, 0, count);
            }
            if (!result.ToArray().AsSpan().SequenceEqual(bytes)) throw new InvalidDataException("Compressed public dataset differs from the approved copy.");
        }
        bool? legacyReports = null;
        foreach (var item in expected)
        {
            var actual = JsonNode.Parse(File.ReadAllText(Path.Combine(path, item.Key)));
            var approved = JsonSerializer.SerializeToNode(item.Value, GovernmentCatalog.JsonOptions);
            if (item.Key.StartsWith("reports/pages/", StringComparison.Ordinal) && approved is JsonArray rows)
            {
                // Older v1 registries omit all three decision columns across the entire publication.
                legacyReports ??= !JsonNode.DeepEquals(actual, approved);
                if (legacyReports.Value)
                    foreach (var row in rows)
                    {
                        row!.AsObject().Remove("operation");
                        row.AsObject().Remove("previousStatus");
                        row.AsObject().Remove("status");
                    }
            }
            if (!JsonNode.DeepEquals(actual, approved))
                throw new InvalidDataException($"Public dataset differs from canonical projection: {item.Key}");
        }
        using var historical = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "manifest.json")));
        if (!historical.RootElement.GetProperty("datasets").EnumerateArray().Any(x => x.GetString() == "government/manifest.json"))
            throw new InvalidDataException("The existing portal manifest does not advertise government data.");
        using var build = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "build-report.json")));
        if (build.RootElement.GetProperty("buildStatus").GetString() != "Succeeded") throw new InvalidDataException("Publication requires a successful actual build.");
    }
}
