using World.GOV.Core;

namespace World.GOV.Web.Services;

public sealed partial class PortalDataService
{
    public async Task<PublishedCountry[]> GetCountriesAsync(CancellationToken token, bool includeLegacyCounts = false)
    {
        if (Advertises("catalog/countries.json"))
            return await ReadAsync<PublishedCountry[]>("catalog/countries.json", token, items =>
                items.All(item => item is not null && SafeCountryId(item.Id) && item.IncidentCount >= 0) &&
                items.Select(item => item.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() == items.Length);
        var countries = await ReadAsync<CountryDefinition[]>("countries.json", token,
            items => items.All(item => item is not null && SafeCountryId(item.Id) && item.DisplayName is not null &&
                item.HistoricalCoverage is not null && item.SupportedLocales is not null) &&
                items.Select(item => item.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() == items.Length);
        if (!includeLegacyCounts) return countries.Select(country => PublishedCountry.From(country)).ToArray();
        var counts = (await ReadLegacyIncidentsAsync(token)).SelectMany(incident => incident.CountryIds)
            .GroupBy(id => id).ToDictionary(group => group.Key, group => group.Count());
        return countries.Select(country => PublishedCountry.From(country, counts.GetValueOrDefault(country.Id))).ToArray();
    }

    public async Task<PublishedLanding> GetLandingAsync(CancellationToken token)
    {
        if (Advertises("catalog/landing.json"))
            return await ReadAsync<PublishedLanding>("catalog/landing.json", token, landing =>
                landing.RecentIncidents.Count <= 5 && landing.RecentIncidents.All(ValidRow) &&
                landing.IncidentCount >= landing.RecentIncidents.Count && landing.CountryCount >= 0 &&
                landing.DiagnosticCount >= 0 && landing.SourceReferenceCount >= 0);

        var build = GetBuildReportAsync(token);
        var incidents = ReadLegacyIncidentsAsync(token);
        await Task.WhenAll(build, incidents);
        return PublishedLanding.Create((await build).BuildStatus, await incidents, Manifest!.Countries.Count,
            (await build).RegisteredDiagnostics);
    }

    public async Task<GovernmentIncident[]> GetCountryIncidentsAsync(string countryId, CancellationToken token)
    {
        var country = Manifest?.Countries.FirstOrDefault(id => id.Equals(countryId, StringComparison.OrdinalIgnoreCase));
        if (country is null) return [];
        return await ReadAsync<GovernmentIncident[]>($"incidents/{country}.json", token, items =>
            items.All(item => item is not null && item.Date is not null && item.Historical?.Sources is not null &&
                (item.SchemaVersion == 1 && item.Satire is not null && item.Interpretations is null ||
                 item.SchemaVersion == 2 && item.Satire is null && item.Provenance is not null &&
                 (item.Interpretations is null || item.Interpretations.Count <= 16 &&
                  item.Interpretations.All(i => i is { Kind: "satire" or "developer", Text: not null } && i.IncidentId == item.Id))) &&
                item.Translations is not null && item.Relations?.All(relation => relation is not null) == true &&
                item.Tags is not null && item.CountryIds?.Contains(country, StringComparer.OrdinalIgnoreCase) == true) &&
            items.Select(item => item.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() == items.Length);
    }

    public async Task<IncidentPageData?> GetIncidentAsync(string incidentId, CancellationToken token)
    {
        var country = IncidentCountry(incidentId);
        if (country is null) return null;
        var records = await GetCountryIncidentsAsync(country, token);
        var incident = records.FirstOrDefault(item => item.Id.Equals(incidentId, StringComparison.OrdinalIgnoreCase));
        if (incident is null) return null;

        var relatedIds = incident.Relations.Select(relation => relation.IncidentId).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var relatedCountries = relatedIds.Select(IncidentCountry)
            .OfType<string>().Where(id => id != country).Distinct(StringComparer.Ordinal).ToArray();
        var related = ReadCountriesAsync(relatedCountries, GetCountryIncidentsAsync, token);
        var sources = GetCountrySourcesAsync(country, token);
        await Task.WhenAll(related, sources);
        return new(incident, await sources, records.Concat(await related)
            .Where(item => relatedIds.Contains(item.Id)).DistinctBy(item => item.Id, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(item => item.Id, StringComparer.OrdinalIgnoreCase));
    }

    public async Task<IReadOnlyDictionary<string, PublishedSourceExcerpt>> GetCountrySourcesAsync(string country, CancellationToken token)
    {
        var sources = Advertises("catalog/evidence") && SafeCountryId(country)
            ? await ReadAsync<PublishedSourceExcerpt[]>($"catalog/evidence/{country}.json", token, items =>
                items.All(item => item is not null && IsSourceUrl(item.Url)) && UniqueSources(items.Select(item => item.Id), items.Length))
            : (await ReadAsync<PublishedSource[]>("sources/index.json", token, items =>
                items.All(item => item is not null && IsSourceUrl(item.Url)) && UniqueSources(items.Select(item => item.Id), items.Length)))
                .Select(PublishedSourceExcerpt.From).ToArray();
        return sources.ToDictionary(item => item.Id, StringComparer.OrdinalIgnoreCase);
    }

    private static bool IsSourceUrl(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var url) && url.Scheme == Uri.UriSchemeHttps;

    private static bool UniqueSources(IEnumerable<string> ids, int count) =>
        ids.Distinct(StringComparer.OrdinalIgnoreCase).Count() == count;

    public async Task<PublishedIncidentRow[]> GetSearchAsync(CancellationToken token) =>
        Advertises("catalog/incidents.json")
            ? await ReadAsync<PublishedIncidentRow[]>("catalog/incidents.json", token, items =>
                items.All(item => ValidRow(item) && item.Summary is not null))
            : (await ReadLegacyIncidentsAsync(token)).Select(item => PublishedIncidentRow.From(item, searchable: true)).ToArray();

    public async Task<PublishedTimelineEntry[]> GetTimelineAsync(CancellationToken token)
    {
        if (Advertises("catalog/timeline.json"))
            return await ReadAsync<PublishedTimelineEntry[]>("catalog/timeline.json", token, entries =>
                entries.All(entry => entry is not null && entry.Countries.Count > 0));

        var incidents = ReadLegacyIncidentsAsync(token);
        var timelines = ReadLegacyCountriesAsync((id, cancellation) =>
            ReadAsync<VirtualCommit[]>($"timelines/{id}.json", cancellation, options: JsonOptions), token);
        await Task.WhenAll(incidents, timelines);
        var byId = (await incidents).ToDictionary(item => item.Id, StringComparer.OrdinalIgnoreCase);
        return (await timelines).OrderBy(commit => commit.HistoricalDate).ThenBy(commit => commit.IncidentId, StringComparer.Ordinal)
            .ThenBy(commit => commit.Country, StringComparer.Ordinal).DistinctBy(commit => commit.IncidentId, StringComparer.OrdinalIgnoreCase)
            .Where(commit => byId.ContainsKey(commit.IncidentId)).Select(commit => PublishedTimelineEntry.From(byId[commit.IncidentId], commit)).ToArray();
    }

    public Task<BuildReport> GetBuildReportAsync(CancellationToken token) => ReadAsync<BuildReport>("build-report.json", token);

    public async Task<PublishedDiagnostics> GetDiagnosticsAsync(CancellationToken token)
    {
        if (Advertises("catalog/diagnostics.json"))
            return await ReadAsync<PublishedDiagnostics>("catalog/diagnostics.json", token);
        var diagnostics = await ReadLegacyCountriesAsync((id, cancellation) =>
            ReadAsync<GovernmentDiagnostic[]>($"diagnostics/{id}.json", cancellation, options: JsonOptions), token);
        var preview = diagnostics.OrderBy(item => item.Id, StringComparer.Ordinal).Take(6).ToArray();
        var records = await ReadCountriesAsync(preview.Select(item => IncidentCountry(item.IncidentId))
            .OfType<string>().Distinct().ToArray(), GetCountryIncidentsAsync, token);
        return PublishedDiagnostics.Create(diagnostics, id => records.FirstOrDefault(item => item.Id == id));
    }

    private static bool ValidRow(PublishedIncidentRow? item) =>
        item is not null && item.CountryIds.Count > 0 && item.Translations.Values.All(text => text is not null);

    private string? IncidentCountry(string incidentId)
    {
        var separator = incidentId.IndexOf('-');
        return separator is 2 or 3
            ? Manifest?.Countries.FirstOrDefault(country => incidentId.AsSpan(0, separator).Equals(country, StringComparison.OrdinalIgnoreCase))
            : null;
    }

    private async Task<GovernmentIncident[]> ReadLegacyIncidentsAsync(CancellationToken token) =>
        (await ReadLegacyCountriesAsync(GetCountryIncidentsAsync, token)).DistinctBy(item => item.Id, StringComparer.OrdinalIgnoreCase)
            .OrderBy(item => item.Date).ThenBy(item => item.Id, StringComparer.Ordinal).ToArray();

    private Task<T[]> ReadLegacyCountriesAsync<T>(Func<string, CancellationToken, Task<T[]>> read, CancellationToken token) =>
        ReadCountriesAsync(Manifest?.Countries ?? [], read, token);

    private static async Task<T[]> ReadCountriesAsync<T>(IReadOnlyList<string> countries,
        Func<string, CancellationToken, Task<T[]>> read, CancellationToken token)
    {
        var values = new List<T>();
        foreach (var batch in countries.Chunk(8))
        {
            token.ThrowIfCancellationRequested();
            var results = await Task.WhenAll(batch.Select(country => read(country, token)));
            foreach (var result in results) values.AddRange(result);
        }
        return values.ToArray();
    }
}

public sealed record IncidentPageData(GovernmentIncident Incident, IReadOnlyDictionary<string, PublishedSourceExcerpt> Sources,
    IReadOnlyDictionary<string, GovernmentIncident> Related);
