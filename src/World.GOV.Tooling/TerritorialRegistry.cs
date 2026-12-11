using System.IO.Compression;
using System.Text.Json;
using System.Text.RegularExpressions;
using World.GOV.Core;

namespace World.GOV.Tooling;

internal sealed record TerritorialRegistry(byte[] Index, byte[] Geometry, IReadOnlyList<RegistryPlace> Places)
{
    private const string RegistryPath = "geography/registry.json";
    private const string GeometryPath = "geography/modern-reference.geojson";
    private const string ProposalsPath = "docs/community/issues.json";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    { RespectRequiredConstructorParameters = true, RespectNullableAnnotations = true };

    public static TerritorialRegistry? Load(ContentCatalog catalog)
    {
        string Local(string path) => Path.Combine(catalog.RepositoryRoot, path);
        if (!Directory.Exists(Local("geography"))) return null;

        var schema = new ContentSchema(Local("schemas/territorial-registry-v1.schema.json"));
        var registry = schema.Read<RegistryInput>(Local(RegistryPath), Json);
        var source = catalog.IsFixture ? "synthetic" : "natural-earth";
        Require(registry.Source == source, $"Expected geographic source '{source}'.");
        var input = new FileInfo(Local(GeometryPath));
        Require(input.Exists && input.Length <= 256 * 1024, $"{GeometryPath} is missing or exceeds 256 KiB.");
        using var stream = input.OpenRead();
        var geometry = JsonSerializer.Deserialize<RegistryGeometryFile>(stream, Json);
        Require(geometry is not null && geometry.IsValid() && geometry.Features.All(feature =>
            feature.Properties is { } label && !string.IsNullOrWhiteSpace(label.Name) &&
            label.Name.Length <= 100 && !string.IsNullOrWhiteSpace(label.Region) && label.Region.Length <= 40),
            $"Invalid features in {GeometryPath}.");
        var features = geometry!.Features.OrderBy(feature => feature.Id, StringComparer.Ordinal).ToArray();
        var featureIds = features.Select(feature => feature.Id).ToHashSet(StringComparer.Ordinal);

        var mappings = registry.Mappings;
        Require(mappings.Select(item => item.FeatureId).Distinct(StringComparer.Ordinal).Count() == mappings.Count &&
            mappings.Select(item => item.CountryId).Distinct(StringComparer.Ordinal).Count() == mappings.Count &&
            mappings.Where(item => item.ProposalId is not null).Select(item => item.ProposalId).Distinct(StringComparer.Ordinal).Count() ==
                mappings.Count(item => item.ProposalId is not null), "Geographic mappings must be unique.");
        var proposalsPath = catalog.IsFixture ? "geography/fixture-proposals.json" : ProposalsPath;
        var proposals = mappings.Any(item => item.ProposalId is not null) ? ReadProposals(Local(proposalsPath)) : null;
        foreach (var mapping in mappings)
        {
            Require(featureIds.Contains(mapping.FeatureId), $"Unknown feature {mapping.FeatureId}.");
            Require(mapping.ProposalId is not null || catalog.FindCountry(mapping.CountryId)?.Id == mapping.CountryId,
                $"Unknown country {mapping.CountryId} for feature {mapping.FeatureId}.");
            Require(mapping.ProposalId is null || proposals!.ContainsKey(mapping.ProposalId),
                $"Unknown proposal {mapping.ProposalId} for feature {mapping.FeatureId}.");
        }

        var byFeature = mappings.ToDictionary(item => item.FeatureId, StringComparer.Ordinal);
        var areas = features.Select(feature =>
        {
            var mapping = byFeature.GetValueOrDefault(feature.Id);
            var country = mapping is null ? null : catalog.FindCountry(mapping.CountryId);
            var proposal = country is null && mapping?.ProposalId is { } id ? proposals![id] : null;
            var label = feature.Properties!;
            return new RegistryArea(feature.Id, country?.DisplayName ?? label.Name, label.Region,
                country?.Id, proposal, label.Disputed, HasGeometry: true);
        }).Concat(catalog.Countries.Where(country => !mappings.Any(item => item.CountryId == country.Id))
            .OrderBy(country => country.Id, StringComparer.Ordinal).Select(country =>
                new RegistryArea($"country-{country.Id}", country.DisplayName, null, country.Id, null, false, false)))
            .ToArray();

        var areaById = areas.ToDictionary(area => area.Id, StringComparer.Ordinal);
        Require(registry.Places.Select(place => (place.IncidentId, place.GeographyId)).Distinct().Count() == registry.Places.Count,
            "Incident locations must be unique.");
        var places = registry.Places.OrderBy(place => place.IncidentId, StringComparer.Ordinal)
            .ThenBy(place => place.GeographyId, StringComparer.Ordinal).Select(place =>
        {
            var incident = catalog.FindById(place.IncidentId);
            var countryId = areaById.GetValueOrDefault(place.FeatureId)?.CountryId;
            Require(incident?.Id == place.IncidentId && countryId is not null && incident.CountryIds.Contains(countryId) &&
                incident.Historical.Sources.Contains(place.SourceId) && catalog.FindSource(place.SourceId)?.Id == place.SourceId &&
                incident.Historical.EvidenceStatus.Equals("Documented", StringComparison.OrdinalIgnoreCase) &&
                HistoricalTime.Bounds(incident.Date) is not null, $"Unsupported location evidence for {place.IncidentId}.");
            Require(place.GeographyId.StartsWith(catalog.IsFixture ? "SYN-" : "NE-", StringComparison.Ordinal) &&
                !string.IsNullOrWhiteSpace(place.Name) && RegistryGeometry.Contains(place.Longitude, place.Latitude),
                $"Invalid geography reference for {place.IncidentId}.");
            return new RegistryPlace(place.IncidentId, place.FeatureId, place.Name, place.Longitude, place.Latitude,
                place.SourceId, place.GeographyId, incident!.Date);
        }).ToArray();

        var index = JsonSerializer.SerializeToUtf8Bytes(new PublishedTerritorialRegistry(1, source, areas, places), Json);
        var shapes = JsonSerializer.SerializeToUtf8Bytes(geometry with
        { Features = features.Select(feature => feature with { Properties = null }).ToArray() }, Json);
        CheckBudget(index, 48, 16, PublishedTerritorialRegistry.DatasetPath);
        CheckBudget(shapes, 256, 64, PublishedTerritorialRegistry.GeometryPath);
        return new(index, shapes, places);
    }

    private static Dictionary<string, string> ReadProposals(string path)
    {
        using var stream = File.OpenRead(path);
        var manifest = JsonSerializer.Deserialize<ProposalManifest>(stream, Json)
            ?? throw new InvalidDataException("Missing community proposal manifest.");
        Require(manifest.SchemaVersion == 1 && Regex.IsMatch(manifest.Repository, @"\A[A-Za-z0-9-]+/[A-Za-z0-9_.-]+\z"),
            "Invalid community proposal manifest.");
        var issues = manifest.Issues.Where(item => item.Id.StartsWith("country-", StringComparison.Ordinal) &&
            item.Labels.Contains("country-module", StringComparer.Ordinal)).ToArray();
        Require(issues.All(item => !string.IsNullOrWhiteSpace(item.Title) && item.Title.Length <= 200 &&
            !item.Title.Contains('"')) &&
            issues.Select(item => item.Id).Distinct(StringComparer.Ordinal).Count() == issues.Length,
            "Invalid or duplicate community country proposals.");
        return issues.ToDictionary(item => item.Id, item =>
            $"https://github.com/{manifest.Repository}/issues?q={Uri.EscapeDataString($"is:issue \"{item.Title}\" in:title")}",
            StringComparer.Ordinal);
    }

    private static void CheckBudget(byte[] bytes, int rawKiB, int gzipKiB, string path)
    {
        using var compressed = new MemoryStream();
        using (var gzip = new GZipStream(compressed, CompressionLevel.SmallestSize, leaveOpen: true)) gzip.Write(bytes);
        Require(bytes.Length <= rawKiB * 1024 && compressed.Length <= gzipKiB * 1024,
            $"{path} exceeds its {rawKiB} KiB raw or {gzipKiB} KiB gzip budget.");
    }

    private static void Require(bool valid, string message)
    {
        if (!valid) throw new InvalidDataException(message);
    }

    private sealed record RegistryInput(string Source, IReadOnlyList<Mapping> Mappings, IReadOnlyList<Place> Places);
    private sealed record Mapping(string FeatureId, string CountryId, string? ProposalId = null);
    private sealed record Place(string IncidentId, string FeatureId, string Name, double Longitude, double Latitude,
        string SourceId, string GeographyId);
    private sealed record ProposalManifest(int SchemaVersion, string Repository, IReadOnlyList<ProposalIssue> Issues);
    private sealed record ProposalIssue(string Id, string Title, IReadOnlyList<string> Labels);
}
