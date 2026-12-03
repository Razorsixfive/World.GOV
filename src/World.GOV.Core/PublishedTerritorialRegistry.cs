using System.Text.Json;
using System.Text.RegularExpressions;

namespace World.GOV.Core;

public sealed record PublishedTerritorialRegistry(int SchemaVersion, string Source,
    IReadOnlyList<RegistryArea> Areas, IReadOnlyList<RegistryPlace> Places)
{
    public const string DatasetPath = "catalog/territorial-registry.json";
    public const string GeometryPath = "catalog/territorial-reference.geojson";

    public static bool IsFeatureId(string value) => Regex.IsMatch(value, @"\A[A-Z]{3}\z");
}

public sealed record RegistryArea(string Id, string Name, string? Region, string? CountryId,
    string? ProposalUrl, bool Disputed, bool HasGeometry);

public sealed record RegistryPlace(string IncidentId, string FeatureId, string Name, double Longitude, double Latitude,
    string SourceId, string GeographyId, HistoricalDate Date);

public sealed record RegistryGeometryFile(string Type, IReadOnlyList<RegistryFeature> Features)
{
    public bool IsValid() => Type == "FeatureCollection" && Features.Count is > 0 and <= 256 &&
        Features.All(feature => feature is not null && feature.Type == "Feature" &&
            PublishedTerritorialRegistry.IsFeatureId(feature.Id) && feature.Geometry.IsValid()) &&
        Features.Select(feature => feature.Id).Distinct(StringComparer.Ordinal).Count() == Features.Count;
}

public sealed record RegistryFeature(string Type, string Id, RegistryGeometry Geometry)
{
    public RegistryFeatureLabel? Properties { get; init; }
}

public sealed record RegistryFeatureLabel(string Name, string Region, bool Disputed);

public sealed record RegistryGeometry(string Type, JsonElement Coordinates)
{
    public bool IsValid() => Type switch
    {
        "Polygon" => IsPolygon(Coordinates),
        "MultiPolygon" => Coordinates.ValueKind == JsonValueKind.Array && Coordinates.GetArrayLength() > 0 &&
            Coordinates.EnumerateArray().All(IsPolygon),
        _ => false
    };

    private static bool IsPolygon(JsonElement polygon) => polygon.ValueKind == JsonValueKind.Array &&
        polygon.GetArrayLength() > 0 && polygon.EnumerateArray().All(IsRing);

    private static bool IsRing(JsonElement ring)
    {
        if (ring.ValueKind != JsonValueKind.Array || ring.GetArrayLength() < 4) return false;
        var points = new HashSet<(double X, double Y)>();
        foreach (var point in ring.EnumerateArray())
        {
            if (point.ValueKind != JsonValueKind.Array || point.GetArrayLength() != 2 ||
                point[0].ValueKind != JsonValueKind.Number || !point[0].TryGetDouble(out var x) ||
                point[1].ValueKind != JsonValueKind.Number || !point[1].TryGetDouble(out var y) ||
                !Contains(x, y)) return false;
            points.Add((x, y));
        }
        var last = ring[ring.GetArrayLength() - 1];
        return points.Count >= 3 && ring[0][0].GetDouble() == last[0].GetDouble() &&
            ring[0][1].GetDouble() == last[1].GetDouble();
    }

    public static bool Contains(double longitude, double latitude) =>
        longitude is >= -180 and <= 180 && latitude is >= -90 and <= 90;
}
