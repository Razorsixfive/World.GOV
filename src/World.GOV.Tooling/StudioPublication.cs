using System.Text.Json;
using World.GOV.Core;

namespace World.GOV.Tooling;

internal static class StudioPublication
{
    internal static void Write(ContentCatalog catalog, string publicationId, string root, JsonSerializerOptions options)
    {
        var path = Path.Combine(root, "studio-v1.json");
        if (new FileInfo(path).LinkTarget is not null) throw new IOException("Studio index cannot be a link.");
        // Large selections still publish normally. Never suggest an ID from a truncated inventory.
        if (catalog.Incidents.Count + catalog.Sources.Count > 8192) { File.Delete(path); return; }
        var index = CreateIndex(catalog, publicationId);
        WriteIndex(index, options, path);
    }

    internal static StudioIndex CreateIndex(ContentCatalog catalog, string publicationId) =>
        new(1, publicationId, catalog.Profile, catalog.SelectionDigest, catalog.ExternalVersion,
            catalog.Countries.Select(c => c.Id).ToArray(),
            catalog.Incidents.Select(i => new StudioIncident(i.Id, i.Title,
                catalog.IncidentManifestOwner(i) ?? throw new InvalidDataException("Missing incident owner."),
                i.SchemaVersion, i.Historical.Sources.ToArray())).ToArray(),
            catalog.Sources.Select(s => new StudioChoice(s.Id, s.Title, s.CountryId!)).ToArray(),
            catalog.HistoricalDatasets.SelectMany(d => d.Periods.Select(p => new StudioChoice(p.Id, p.Name, d.CountryId))).ToArray(),
            catalog.PostmortemDatasets.SelectMany(d => d.Reports.Where(CivilizationalLibrary.SupportsAchievement)
                .Select(r => new StudioChoice(r.Id, r.Title, d.CountryId))).ToArray(),
            catalog.Library?.Achievements.ToArray() ?? [],
            catalog.Incidents.SelectMany(i => i.Interpretations ?? []).Select(i => i.Id)
                .Concat(catalog.RelationshipDatasets.SelectMany(d => d.Relationships).Select(r => r.Id))
                .Concat(catalog.Library?.Patterns.Select(p => p.Id) ?? [])
                .Concat(catalog.PostmortemDatasets.SelectMany(d => d.Reports).Select(r => r.Id)).ToArray());

    private static void WriteIndex(StudioIndex index, JsonSerializerOptions options, string path)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(index, options);
        if (bytes.Length > StudioIndex.Limit) { File.Delete(path); return; }
        var temporary = path + "." + Guid.NewGuid().ToString("N");
        using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write)) stream.Write(bytes);
        File.Move(temporary, path, true);
    }
}
