using System.Text.RegularExpressions;
using World.GOV.Core;

namespace World.GOV.Web.Services;

public sealed partial class PortalDataService
{
    public bool HasTerritorialRegistry => Advertises(PublishedTerritorialRegistry.DatasetPath);

    public bool HasRegistryGeometry => Advertises(PublishedTerritorialRegistry.GeometryPath);

    public async Task<PublishedTerritorialRegistry?> GetRegistryAsync(CancellationToken token)
    {
        var path = PublishedTerritorialRegistry.DatasetPath;
        if (!Advertises(path)) return null;
        var countries = Manifest!.Countries.ToHashSet(StringComparer.Ordinal);
        return await ReadAsync<PublishedTerritorialRegistry>(path, token, registry =>
        {
            if (registry.SchemaVersion != 1 || registry.Source is not ("natural-earth" or "synthetic") ||
                registry.Areas.Count == 0 || registry.Places.Count > 256 ||
                registry.Areas.Any(area => area is null || string.IsNullOrWhiteSpace(area.Name) ||
                    area.CountryId is { } id && (!countries.Contains(id) || area.ProposalUrl is not null) ||
                    area.ProposalUrl is { } proposal && !ValidProposalLink(proposal) ||
                    (area.HasGeometry
                        ? !PublishedTerritorialRegistry.IsFeatureId(area.Id) || string.IsNullOrWhiteSpace(area.Region)
                        : area.CountryId is null || area.Id != $"country-{area.CountryId}" || area.Region is not null || area.Disputed)) ||
                registry.Areas.Select(area => area.Id).Distinct(StringComparer.Ordinal).Count() != registry.Areas.Count ||
                !countries.SetEquals(registry.Areas.Select(area => area.CountryId).OfType<string>()) ||
                registry.Areas.Count(area => area.CountryId is not null) != countries.Count)
                return false;
            var registeredFeatures = registry.Areas.Where(area => area.HasGeometry && area.CountryId is not null)
                .Select(area => area.Id).ToHashSet(StringComparer.Ordinal);
            return registry.Places.All(place => place is not null && registeredFeatures.Contains(place.FeatureId) &&
                Regex.IsMatch(place.IncidentId, @"\A[A-Z]{2,3}-[0-9]{4}-[0-9]{3}\z") &&
                IncidentCountry(place.IncidentId) is not null && !string.IsNullOrWhiteSpace(place.Name) &&
                !string.IsNullOrWhiteSpace(place.SourceId) && !string.IsNullOrWhiteSpace(place.GeographyId) &&
                RegistryGeometry.Contains(place.Longitude, place.Latitude) && HistoricalTime.Bounds(place.Date) is not null);
        });
    }

    public Task<RegistryGeometryFile> GetRegistryGeometryAsync(PublishedTerritorialRegistry registry, CancellationToken token)
    {
        var features = registry.Areas.Where(area => area.HasGeometry).Select(area => area.Id).ToHashSet(StringComparer.Ordinal);
        return ReadAsync<RegistryGeometryFile>(PublishedTerritorialRegistry.GeometryPath, token,
            geometry => geometry.IsValid() && features.SetEquals(geometry.Features.Select(feature => feature.Id)));
    }

    private static bool ValidProposalLink(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == "https" && uri.Host == "github.com" &&
        uri.IsDefaultPort && uri.UserInfo.Length == 0 && uri.AbsolutePath.EndsWith("/issues", StringComparison.Ordinal) &&
        uri.Query.StartsWith("?q=", StringComparison.Ordinal);
}
