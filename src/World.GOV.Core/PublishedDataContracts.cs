using System.Text.Json.Serialization;

namespace World.GOV.Core;

public sealed record ReviewedPack(string Repository, string Revision, string Version, string Sha256, [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? DecisionSha256 = null)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Discovery { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Observed { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LockSha256 { get; init; }

    // The DK + DE inventory contract covers only the canonical 2.0.x line.
    public static bool IsCombinedEditorialVersion(string? value) =>
        System.Version.TryParse(value, out var version) &&
        version is { Major: 2, Minor: 0, Build: >= 0, Revision: -1 } && version.ToString() == value;
}

public sealed record PublishManifest(
    int SchemaVersion,
    DateTimeOffset GeneratedAt,
    IReadOnlyList<string> Countries,
    IReadOnlyList<string> Datasets,
    string? RepositoryUrl = null,
    string? SourceBranch = null)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PublicationId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ApiV1Sha256 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ReviewedPack? Editorial { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ReviewedPack? Research { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? IncidentLocales { get; init; }
}

public sealed record StandardIndexEntry(
    string Id,
    string Country,
    string Title,
    string ContentPath);

public sealed record PublishedCountry(string Id, string Slug, string DisplayName, string NativeName,
    IReadOnlyList<string> SupportedLocales, HistoricalCoverage HistoricalCoverage, string? ExtensionAssembly, int IncidentCount)
{
    public static PublishedCountry From(CountryDefinition country, int incidentCount = 0) =>
        new(country.Id, country.Slug, country.DisplayName, country.NativeName, country.SupportedLocales,
            country.HistoricalCoverage, country.ExtensionAssembly, incidentCount);
}

public sealed record PublishedSourceExcerpt(string Id, string Title, string Url, string? Publisher, string? Language)
{
    public static PublishedSourceExcerpt From(PublishedSource source) =>
        new(source.Id, source.Title, source.Url, source.Publisher, source.Language);
    public static PublishedSourceExcerpt From(SourceReference source) =>
        new(source.Id, source.Title, source.Url, source.Publisher, source.Language);
}

public sealed record PublishedLanding(string BuildStatus, int IncidentCount, int CountryCount,
    int DiagnosticCount, int SourceReferenceCount, IReadOnlyList<PublishedIncidentRow> RecentIncidents)
{
    public static PublishedLanding Create(string status, IEnumerable<GovernmentIncident> orderedIncidents, int countries, int diagnostics)
    {
        var incidents = orderedIncidents.ToArray();
        return new(status, incidents.Length, countries, diagnostics, incidents.Sum(item => item.Historical.Sources.Count),
            incidents.OrderByDescending(item => item.Date).Take(5).Select(item => PublishedIncidentRow.From(item)).ToArray());
    }
}

public sealed record PublishedIncidentRow(string Id, IReadOnlyList<string> CountryIds, string Date,
    string Title, string Category, string EvidenceStatus, IReadOnlyDictionary<string, PublishedIncidentText> Translations)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Summary { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? StartYear { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? EndYear { get; init; }

    public PublishedIncidentText? ForLocale(string? locale) =>
        string.Equals(locale, "en-US", StringComparison.OrdinalIgnoreCase) ? null :
            Translations.FirstOrDefault(item => string.Equals(item.Key, locale, StringComparison.OrdinalIgnoreCase)).Value;

    public static PublishedIncidentRow From(GovernmentIncident incident, bool searchable = false) =>
        new(incident.Id, incident.CountryIds, incident.Date.DisplayText, incident.Title, incident.Category, incident.Historical.EvidenceStatus,
            incident.Translations.ToDictionary(item => item.Key, item => new PublishedIncidentText(item.Value.Title,
                item.Value.Category, item.Value.EvidenceStatus, searchable ? item.Value.HistoricalSummary : null)))
        {
            Summary = searchable ? incident.Historical.Summary : null,
            StartYear = searchable ? incident.Date.StartYear : null,
            EndYear = searchable ? incident.Date.EndYear : null
        };
}

public sealed record PublishedIncidentText(string? Title, string? Category, string? EvidenceStatus,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Summary = null);

public sealed record PublishedTimelineEntry(string IncidentId, IReadOnlyList<string> Countries, string Date,
    string Title, IReadOnlyDictionary<string, string> Titles, IReadOnlyList<string> Regions, string? EventId,
    string? Hash, string? Message)
{
    public string TitleFor(string? locale) =>
        string.Equals(locale, "en-US", StringComparison.OrdinalIgnoreCase) ? Title :
            Titles.FirstOrDefault(item => string.Equals(item.Key, locale, StringComparison.OrdinalIgnoreCase)).Value ?? Title;

    public static PublishedTimelineEntry From(GovernmentIncident incident, VirtualCommit? commit) =>
        new(incident.Id, incident.CountryIds.Order(StringComparer.Ordinal).ToArray(), commit?.Date ?? incident.Date.DisplayText, incident.Title,
            incident.Translations.Where(item => item.Value.Title is not null).ToDictionary(item => item.Key, item => item.Value.Title!),
            incident.Regions, incident.GlobalEventId, commit?.Hash, commit?.Message);
}

public sealed record PublishedDiagnosticGroup(int Count, int Ignored, IReadOnlyList<GovernmentDiagnostic> Preview);

public sealed record PublishedDiagnostics(PublishedDiagnosticGroup Overall,
    IReadOnlyDictionary<string, PublishedDiagnosticGroup> Countries, IReadOnlyDictionary<string, IReadOnlyList<string>> Standards)
{
    public static PublishedDiagnostics Create(IEnumerable<GovernmentDiagnostic> diagnostics,
        Func<string, GovernmentIncident?> findIncident)
    {
        var ordered = diagnostics.OrderBy(item => item.Id, StringComparer.Ordinal).ToArray();
        return new(Group(ordered, 6), ordered.GroupBy(item => item.Country)
            .ToDictionary(group => group.Key, group => Group(group.ToArray(), 4)),
            ordered.Take(6).Select(item => item.IncidentId).Distinct(StringComparer.OrdinalIgnoreCase)
                .ToDictionary(id => id, id => findIncident(id)?.Satire?.Standards ?? []));
    }

    private static PublishedDiagnosticGroup Group(GovernmentDiagnostic[] records, int limit) =>
        new(records.Length, records.Count(item => item.IgnoredByPolicy), records.Take(limit).ToArray());
}
