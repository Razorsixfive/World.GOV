using World.GOV.Core;

namespace World.GOV.Web.Services;

public sealed partial class PortalDataService
{
    public bool HasHistoricalPostmortems => Advertises(PublishedPostmortemIndex.Path);

    public async Task<PublishedPostmortemIndex?> GetPostmortemIndexAsync(CancellationToken token)
    {
        using var request = CancellationTokenSource.CreateLinkedTokenSource(token, PublicationLifetime);
        if (!HasHistoricalPostmortems) return null;
        var countries = Manifest!.Countries;
        return await ReadBoundedAsync<PublishedPostmortemIndex>(PublishedPostmortemIndex.Path, PublishedPostmortemIndex.MaxBytes,
            index => index.SchemaVersion == PublishedPostmortemIndex.Version &&
                index.Reports is { Count: >= 1 and <= PublishedPostmortemIndex.MaxReports } &&
                index.Reports.All(row => row is not null && SafeCountryId(row.CountryId) && countries.Contains(row.CountryId) &&
                    PublishedPostmortem.IsReportId(row.Id, row.CountryId) && PublishedPostmortem.IsId(row.IncidentId) &&
                    !string.IsNullOrWhiteSpace(row.Title) && row.Kind is "Failure" or "Successful change") &&
                index.Reports.Select(row => row.Id).Distinct(StringComparer.Ordinal).Count() == index.Reports.Count,
            request.Token);
    }

    public async Task<PublishedPostmortem?> GetPostmortemAsync(string id, CancellationToken token)
    {
        using var request = CancellationTokenSource.CreateLinkedTokenSource(token, PublicationLifetime);
        if (!PublishedPostmortem.IsId(id)) return null;
        var index = await GetPostmortemIndexAsync(request.Token);
        var entry = index?.Reports.FirstOrDefault(row => row.Id == id);
        if (entry is null) return null;
        return await ReadBoundedAsync<PublishedPostmortem>(PublishedPostmortem.Path(id), PublishedPostmortem.MaxBytes,
            report => ValidPostmortem(report, entry), request.Token);
    }

    private static bool ValidPostmortem(PublishedPostmortem value, PostmortemIndexEntry entry)
    {
        if (value.SchemaVersion != PublishedPostmortemIndex.Version || value.Entry != entry || value.Report is not { } report ||
            report.Id != entry.Id || report.Kind != entry.Kind || report.Title != entry.Title || report.IncidentId != entry.IncidentId ||
            report.ShapeError() is not null || value.Relationships?.Count != report.RelationshipIds.Count ||
            !value.Relationships.All(edge => edge is { From.IsValid: true, To.IsValid: true } && edge.From != edge.To &&
                edge.Period is not null && HistoricalTime.IsValid(edge.Period) && HistoricalPostmortem.ValidEvidence(edge.Evidence) &&
                HistoricalRelationship.ValidSemantics(edge.Type, edge.Basis, edge.Evidence.EvidenceStatus) &&
                edge.HasValidVirtualOperation() && !string.IsNullOrWhiteSpace(edge.Attribution) && !string.IsNullOrWhiteSpace(edge.ReviewReference)) ||
            !value.Relationships.Select(edge => edge.Id).SequenceEqual(report.RelationshipIds) ||
            value.Sources is null || !value.Sources.All(source => source is not null && HistoricalPostmortem.IsSourceId(source.Id) &&
                !string.IsNullOrWhiteSpace(source.Title) && IsSourceUrl(source.Url)))
            return false;
        var sourceIds = value.Sources.Select(source => source.Id).ToHashSet(StringComparer.Ordinal);
        return sourceIds.Count == value.Sources.Count && sourceIds.SetEquals(
            report.Claims().SelectMany(claim => claim.Evidence.Sources).Concat(value.Relationships.SelectMany(edge => edge.Evidence.Sources)));
    }
}
