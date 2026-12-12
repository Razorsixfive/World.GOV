using System.Text.RegularExpressions;
using World.GOV.Core;

namespace World.GOV.Web.Services;

public sealed partial class PortalDataService
{
    public bool HasHistoricalCompiler => Advertises(HistoricalCompilerInput.Directory);

    public async Task<HistoricalCompilerInput?> GetCompilerInputAsync(string country, CancellationToken token)
    {
        if (!SafeCountryId(country)) throw new ArgumentException("Expected a country ID.", nameof(country));
        using var request = CancellationTokenSource.CreateLinkedTokenSource(token, PublicationLifetime);
        request.Token.ThrowIfCancellationRequested();
        var path = HistoricalCompilerInput.Path(country);
        if (!HasHistoricalCompiler || !Manifest!.Countries.Contains(country, StringComparer.Ordinal))
            return null;
        return await ReadBoundedAsync<HistoricalCompilerInput>(path, HistoricalCompilerInput.MaxBytes,
            item => ValidCompilerInput(item, country), request.Token);
    }

    private static bool ValidCompilerInput(HistoricalCompilerInput input, string country)
    {
        if (input.SchemaVersion != HistoricalCompilerInput.Version || input.CountryId != country ||
            input.History.SchemaVersion != 1 || input.History.CountryId != country ||
            input.History.Periods.Count > HistoricalCompilerInput.MaxPeriods ||
            input.History.Transitions.Count > HistoricalCompilerInput.MaxTransitions ||
            input.Incidents.Count > HistoricalCompilerInput.MaxIncidents ||
            input.Relationships.Count > HistoricalCompilerInput.MaxRelationships ||
            input.Locations.Count > HistoricalCompilerInput.MaxLocations ||
            !input.Sources.All(item => item is not null && !string.IsNullOrWhiteSpace(item.Id) && IsSourceUrl(item.Url)) ||
            !UniqueSources(input.Sources.Select(item => item.Id), input.Sources.Count))
            return false;
        if (input.ResourceLimit)
            return input.HistoryOrigin is null && input.History.Periods.Count == 0 && input.History.Transitions.Count == 0 &&
                input.Incidents.Count == 0 && input.Relationships.Count == 0 && input.Locations.Count == 0 && input.Sources.Count == 0;

        var sourceIds = input.Sources.Select(item => item.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        bool Evidence(HistoricalContext? item) => item is not null &&
            HistoricalGraphQuery.EvidenceStatuses.Contains(item.EvidenceStatus, StringComparer.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(item.Summary) && item.Sources.Count > 0 &&
            item.Sources.All(id => !string.IsNullOrWhiteSpace(id) && sourceIds.Contains(id));
        bool Date(HistoricalDate? date) => date is not null && HistoricalTime.IsValid(date);
        bool Text(string? value) => !string.IsNullOrWhiteSpace(value);
        bool Claims(IReadOnlyList<HistoricalClaim> claims) => claims.All(item => item is not null && Text(item.Name) && Evidence(item.Evidence));
        if (!input.Incidents.All(item => item is not null && Text(item.Id) && Text(item.Title) && Text(item.Origin) &&
                Regex.IsMatch(item.VirtualId, @"\ASIM-[0-9a-f]{10}\z") && Date(item.Date) && Evidence(item.Evidence) &&
                item.Countries.All(SafeCountryId) && item.Countries.Contains(country, StringComparer.OrdinalIgnoreCase)) ||
            input.Incidents.Select(item => item.Id).Distinct(StringComparer.Ordinal).Count() != input.Incidents.Count ||
            (input.History.Periods.Count != 0 || input.History.Transitions.Count != 0) && !Text(input.HistoryOrigin) ||
            !input.History.Periods.All(item => item is not null && Text(item.Id) && Text(item.Name) && Text(item.Arrangement) &&
                Date(item.Start) && (item.EndExclusive is null || Date(item.EndExclusive)) && Evidence(item.Evidence) &&
                Claims(item.Institutions) && Claims(item.Leadership)) ||
            !input.History.Transitions.All(item => item is not null && Text(item.Id) && Text(item.Name) && Date(item.Date) && Evidence(item.Evidence)) ||
            input.History.Periods.Select(item => item.Id).Concat(input.History.Transitions.Select(item => item.Id))
                .Distinct(StringComparer.Ordinal).Count() != input.History.Periods.Count + input.History.Transitions.Count)
            return false;

        var incidents = input.Incidents.ToDictionary(item => item.Id, StringComparer.Ordinal);
        var periods = input.History.Periods.Select(item => item.Id).ToHashSet(StringComparer.Ordinal);
        bool IncidentLinks(IReadOnlyList<string> ids) => ids.All(id => Text(id) && incidents.ContainsKey(id));
        bool PeriodLink(string? id) => id is null || periods.Contains(id);
        if (!input.History.Periods.All(item => IncidentLinks(item.IncidentIds)) ||
            !input.History.Transitions.All(item => IncidentLinks(item.IncidentIds) && PeriodLink(item.FromPeriodId) &&
                PeriodLink(item.ToPeriodId) && (item.FromPeriodId is null || item.FromPeriodId != item.ToPeriodId)))
            return false;

        return input.Relationships.All(edge => edge is not null && Text(edge.Id) && Text(edge.Origin) && edge.LegacyLabel is null &&
                ValidGraphNode(edge.From) && ValidGraphNode(edge.To) && edge.From.EntityEvidence is null && edge.To.EntityEvidence is null &&
                edge.From.Countries.Concat(edge.To.Countries).Contains(country, StringComparer.Ordinal) &&
                edge.Relationship is { } item && item.Id == edge.Id && item.From == edge.From.Reference && item.To == edge.To.Reference &&
                item.From != item.To && item.Type == edge.Type && Date(item.Period) && Evidence(item.Evidence) &&
                ValidGraphEvidence(item.Evidence) && Text(item.Attribution) && Text(item.ReviewReference) &&
                HistoricalRelationship.ValidSemantics(item.Type, item.Basis, item.Evidence.EvidenceStatus) &&
                item.HasValidVirtualOperation()) &&
            input.Relationships.Select(item => item.Id).Distinct(StringComparer.Ordinal).Count() == input.Relationships.Count &&
            input.Locations.All(item => item is not null && Text(item.Name) && Text(item.GeographyId) &&
                PublishedTerritorialRegistry.IsFeatureId(item.FeatureId) &&
                incidents.TryGetValue(item.IncidentId, out var incident) && item.Date == incident.Date &&
                incident.Evidence.EvidenceStatus.Equals("Documented", StringComparison.OrdinalIgnoreCase) &&
                incident.Evidence.Sources.Contains(item.SourceId, StringComparer.Ordinal) &&
                RegistryGeometry.Contains(item.Longitude, item.Latitude)) &&
            input.Locations.Select(item => (item.IncidentId, item.GeographyId)).Distinct().Count() == input.Locations.Count;
    }
}
