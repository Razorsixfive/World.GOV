using System.Text.Json;
using World.GOV.Core;

namespace World.GOV.Tooling;

internal static class HistoricalPostmortemPublication
{
    public static IReadOnlyDictionary<string, byte[]> Prepare(ContentCatalog catalog, JsonSerializerOptions json)
    {
        var files = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        if (catalog.PostmortemDatasets.Count == 0) return files;
        var relationships = catalog.RelationshipDatasets.SelectMany(dataset => dataset.Relationships)
            .ToDictionary(edge => edge.Id, StringComparer.Ordinal);
        var entries = new List<PostmortemIndexEntry>();
        foreach (var (report, country) in catalog.PostmortemDatasets
                     .SelectMany(dataset => dataset.Reports.Select(report => (report, dataset.CountryId)))
                     .OrderBy(item => item.report.Id, StringComparer.Ordinal))
        {
            var entry = new PostmortemIndexEntry(report.Id, country, report.IncidentId, report.Title, report.Kind);
            entries.Add(entry);
            var edges = report.RelationshipIds.Select(id => relationships[id]).ToArray();
            var sources = report.Claims().SelectMany(claim => claim.Evidence.Sources)
                .Concat(edges.SelectMany(edge => edge.Evidence.Sources))
                .Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)
                .Select(id => PublishedSourceExcerpt.From(catalog.FindSource(id)!)).ToArray();
            // Claims retain editorial order. Timeline steps use the existing date ordering and preserve authored order on ties.
            var ordered = report with { Timeline = report.Timeline.OrderBy(step => step.Date).ToArray() };
            Add(PublishedPostmortem.Path(report.Id),
                new PublishedPostmortem(PublishedPostmortemIndex.Version, entry, ordered, edges, sources), PublishedPostmortem.MaxBytes);
        }
        Add(PublishedPostmortemIndex.Path, new PublishedPostmortemIndex(PublishedPostmortemIndex.Version, entries),
            PublishedPostmortemIndex.MaxBytes);
        return files;

        void Add(string path, object value, int limit)
        {
            var bytes = JsonSerializer.SerializeToUtf8Bytes(value, json);
            if (bytes.Length > limit)
                throw new InvalidDataException($"Historical postmortem dataset {path} exceeds its byte budget.");
            files.Add(path, bytes);
        }
    }

    public static void CheckOutput(string directory)
    {
        ContentFixture.RequirePlainDirectories(directory);
        if (Directory.Exists(directory) && Directory.EnumerateFiles(directory, "*.json").Any(path =>
                (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0))
            throw new IOException("Postmortem publication files cannot use links.");
    }

    public static void RemoveObsolete(string directory, IReadOnlyDictionary<string, byte[]> files)
    {
        if (!Directory.Exists(directory)) return;
        foreach (var path in Directory.EnumerateFiles(directory, "*.json"))
        {
            var id = Path.GetFileNameWithoutExtension(path);
            var name = Path.GetFileName(path);
            if ((name == "index.json" || PublishedPostmortem.IsId(id) && id.Contains("-PM-", StringComparison.Ordinal)) &&
                !files.ContainsKey("postmortems/" + name))
                File.Delete(path);
        }
    }
}
