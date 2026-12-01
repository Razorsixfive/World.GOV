using System.Net.Http.Json;
using System.Globalization;
using System.Text.Json;
using World.GOV.Core;

namespace World.GOV.Web.Services;

public sealed partial class PortalDataService(HttpClient http)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private Task? _loadTask;

    public PublishManifest? Manifest { get; private set; }
    public IReadOnlyList<CountryDefinition> Countries { get; private set; } = [];
    public IReadOnlyList<GovernmentIncident> Incidents { get; private set; } = [];
    public IReadOnlyList<PublishedSource> Sources { get; private set; } = [];
    public IReadOnlyList<VirtualCommit> Timelines { get; private set; } = [];
    public IReadOnlyList<GovernmentDiagnostic> Diagnostics { get; private set; } = [];
    public IReadOnlyList<StandardIndexEntry> Standards { get; private set; } = [];
    public BuildReport? BuildReport { get; private set; }
    public string? LoadError { get; private set; }
    public IReadOnlyList<WebsiteLocale> WebsiteLocales { get; private set; } = [];

    public IReadOnlyList<string> AvailableLocales => Incidents
        .SelectMany(incident => incident.Translations.Keys)
        .Concat(WebsiteLocales.Where(locale => TranslatedStringCount(locale) > 0).Select(locale => locale.Locale))
        .Append("en-US")
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .OrderBy(locale => string.Equals(locale, "en-US", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
        .ThenBy(locale => locale, StringComparer.OrdinalIgnoreCase)
        .ToArray();

    public Task EnsureLoadedAsync() => _loadTask ??= LoadAsync();

    private async Task LoadAsync()
    {
        try
        {
            Manifest = await http.GetFromJsonAsync<PublishManifest>($"data/manifest.json?fresh={DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}", JsonOptions);
            Task<T?> Read<T>(string dataset) => http.GetFromJsonAsync<T>(Versioned("data/" + dataset), JsonOptions);
            var countries = Read<CountryDefinition[]>("countries.json");
            var sources = Read<PublishedSource[]>("sources/index.json");
            var locales = Manifest?.Datasets.Contains("locales/index.json") == true
                ? Read<WebsiteLocale[]>("locales/index.json") : Task.FromResult<WebsiteLocale[]?>([]);
            var standards = Read<StandardIndexEntry[]>("standards/index.json");
            var build = Read<BuildReport>("build-report.json");
            await Task.WhenAll(countries, sources, locales, standards, build);

            Countries = await countries ?? [];
            Sources = await sources ?? [];
            WebsiteLocales = await locales ?? [];
            Standards = await standards ?? [];
            BuildReport = await build;

            var incidentReads = Task.WhenAll(Countries.Select(c => Read<GovernmentIncident[]>($"incidents/{c.Id}.json")));
            var timelineReads = Task.WhenAll(Countries.Select(c => Read<VirtualCommit[]>($"timelines/{c.Id}.json")));
            var diagnosticReads = Task.WhenAll(Countries.Select(c => Read<GovernmentDiagnostic[]>($"diagnostics/{c.Id}.json")));
            await Task.WhenAll(incidentReads, timelineReads, diagnosticReads);
            var incidents = (await incidentReads).SelectMany(items => items ?? []);
            var timelines = (await timelineReads).SelectMany(items => items ?? []);
            var diagnostics = (await diagnosticReads).SelectMany(items => items ?? []);
            Incidents = incidents
                .DistinctBy(incident => incident.Id, StringComparer.OrdinalIgnoreCase)
                .OrderBy(incident => incident.Date)
                .ThenBy(incident => incident.Id, StringComparer.Ordinal)
                .ToArray();
            Timelines = timelines
                .DistinctBy(commit => (commit.Country, commit.IncidentId))
                .OrderBy(commit => commit.HistoricalDate)
                .ThenBy(commit => commit.IncidentId, StringComparer.Ordinal)
                .ThenBy(commit => commit.Country, StringComparer.Ordinal)
                .ToArray();
            Diagnostics = diagnostics.OrderBy(diagnostic => diagnostic.Id, StringComparer.Ordinal).ToArray();
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or NotSupportedException)
        {
            LoadError = "Published project data is not available yet. Run the worldgov export command and reload this page.";
        }
    }

    public GovernmentIncident? FindIncident(string incidentId) => Incidents.FirstOrDefault(incident =>
        string.Equals(incident.Id, incidentId, StringComparison.OrdinalIgnoreCase));

    public PublishedSource? FindSource(string sourceId) => Sources.FirstOrDefault(source =>
        string.Equals(source.Id, sourceId, StringComparison.OrdinalIgnoreCase));

    public CountryDefinition? FindCountry(string countryId) => Countries.FirstOrDefault(country =>
        string.Equals(country.Id, countryId, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<GovernmentIncident> GetIncidentsByCountry(string countryId) => Incidents.Where(incident =>
        incident.CountryIds.Contains(countryId, StringComparer.OrdinalIgnoreCase));

    public string Translate(string english, string? locale, params object?[] arguments)
    {
        var catalog = WebsiteLocales.FirstOrDefault(item => string.Equals(item.Locale, locale, StringComparison.OrdinalIgnoreCase));
        var knownEnglish = WebsiteLocales.FirstOrDefault(item => item.Locale == "en-US")?.Strings.ContainsKey(english) == true;
        var text = knownEnglish && !string.Equals(locale, "en-US", StringComparison.OrdinalIgnoreCase) &&
            catalog?.Strings.TryGetValue(english, out var translated) == true && !string.IsNullOrWhiteSpace(translated)
            ? translated : english;
        if (arguments.Length == 0) return text;
        try { return string.Format(CultureInfo.InvariantCulture, text, arguments); }
        catch (FormatException) { return string.Format(CultureInfo.InvariantCulture, english, arguments); }
    }

    public int TranslatedStringCount(WebsiteLocale locale)
    {
        var english = WebsiteLocales.FirstOrDefault(item => item.Locale == "en-US");
        return locale.Strings.Count(item => english?.Strings.ContainsKey(item.Key) == true && !string.IsNullOrWhiteSpace(item.Value));
    }

    public string LanguageName(string locale, bool native = false)
    {
        var catalog = WebsiteLocales.FirstOrDefault(item => string.Equals(item.Locale, locale, StringComparison.OrdinalIgnoreCase));
        if (catalog is not null) return native ? catalog.NativeName : catalog.EnglishName;
        try
        {
            var culture = CultureInfo.GetCultureInfo(locale);
            return native ? culture.NativeName : culture.EnglishName;
        }
        catch (CultureNotFoundException) { return locale; }
    }

    public string TextDirection(string locale) => WebsiteLocales.FirstOrDefault(item =>
        string.Equals(item.Locale, locale, StringComparison.OrdinalIgnoreCase))?.Direction ?? "ltr";

    public async Task<string?> GetStandardContentAsync(string contentPath)
    {
        try
        {
            return await http.GetStringAsync(Versioned($"data/{contentPath}"));
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public string? GetSourceCodeUrl(string? sourcePath)
    {
        if (string.IsNullOrWhiteSpace(Manifest?.RepositoryUrl) || string.IsNullOrWhiteSpace(sourcePath)) return null;
        var branch = string.IsNullOrWhiteSpace(Manifest.SourceBranch) ? "main" : Manifest.SourceBranch;
        var encodedPath = string.Join('/', sourcePath.Split('/').Select(Uri.EscapeDataString));
        return $"{Manifest.RepositoryUrl.TrimEnd('/')}/blob/{Uri.EscapeDataString(branch)}/{encodedPath}";
    }

    private string Versioned(string path)
    {
        var version = Manifest?.GeneratedAt.ToUnixTimeSeconds();
        return version is null ? path : $"{path}?v={version.Value}";
    }
}
