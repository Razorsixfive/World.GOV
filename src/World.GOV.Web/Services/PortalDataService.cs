using System.Net.Http.Json;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using World.GOV.Core;

namespace World.GOV.Web.Services;

public sealed partial class PortalDataService(HttpClient http)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };
    private static readonly JsonSerializerOptions CatalogJsonOptions = new(JsonOptions)
    { RespectRequiredConstructorParameters = true, RespectNullableAnnotations = true };
    private PublicationRequests _requests = new();
    private CancellationTokenSource _publicationLifetime = new();
    private string? _version;

    public PublishManifest? Manifest { get; private set; }
    public string? PublicationVersion => _version;
    public CancellationToken PublicationLifetime => _publicationLifetime.Token;
    public string? LoadError { get; private set; }
    public IReadOnlyList<WebsiteLocale> WebsiteLocales { get; private set; } = [];

    public IReadOnlyList<string> AvailableLocales => (Manifest?.IncidentLocales ?? [])
        .Concat(WebsiteLocales.Where(locale => TranslatedStringCount(locale) > 0).Select(locale => locale.Locale))
        .Append("en-US")
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .OrderBy(locale => string.Equals(locale, "en-US", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
        .ThenBy(locale => locale, StringComparer.OrdinalIgnoreCase)
        .ToArray();

    public async Task PrepareNavigationAsync(CancellationToken cancellationToken)
    {
        try
        {
            var manifest = await ReadJsonAsync<PublishManifest>(
                $"data/manifest.json?fresh={Guid.NewGuid():N}", CatalogJsonOptions, cancellationToken);
            if (manifest.SchemaVersion != 1 || manifest.Countries.Any(id => !SafeCountryId(id)) ||
                manifest.Countries.Distinct(StringComparer.OrdinalIgnoreCase).Count() != manifest.Countries.Count ||
                manifest.IncidentLocales?.Any(locale => string.IsNullOrWhiteSpace(locale)) == true ||
                manifest.PublicationId is { } id && !Regex.IsMatch(id, @"\A[0-9a-f]{64}\z"))
                throw new JsonException("Invalid publication manifest.");

            // Repository metadata is optional. Only link to the form emitted by the Pages exporter.
            if (manifest.RepositoryUrl is { } repository &&
                (!Regex.IsMatch(repository, @"\Ahttps://github\.com/[A-Za-z0-9_-]+/[A-Za-z0-9_.-]+/?\z") ||
                 repository.TrimEnd('/').Split('/')[^1] is "." or ".."))
                manifest = manifest with { RepositoryUrl = null, SourceBranch = null };

            var version = manifest.PublicationId ?? manifest.GeneratedAt.UtcTicks.ToString(CultureInfo.InvariantCulture);
            if (_version != version)
            {
                var locales = manifest.Datasets.Contains("locales/index.json", StringComparer.Ordinal)
                    ? await ReadJsonAsync<WebsiteLocale[]>(Versioned("data/locales/index.json", version), JsonOptions, cancellationToken)
                    : [];
                if (locales.Any(locale => locale is null || locale.Strings is null || string.IsNullOrWhiteSpace(locale.Locale)))
                    throw new JsonException("Invalid website locales.");
                cancellationToken.ThrowIfCancellationRequested();
                _publicationLifetime.Cancel();
                _publicationLifetime.Dispose();
                _publicationLifetime = new();
                _requests = new();
                _version = version;
                Manifest = manifest;
                WebsiteLocales = locales;
                ResetGovernment();
            }
            cancellationToken.ThrowIfCancellationRequested();
            LoadError = null;
        }
        catch (Exception exception) when (IsReadFailure(exception))
        {
            if (!cancellationToken.IsCancellationRequested)
                LoadError = "Published project data is not available yet. Run the worldgov export command and reload this page.";
        }
    }

    internal static bool IsReadFailure(Exception exception) =>
        exception is HttpRequestException or JsonException or NotSupportedException or InvalidDataException or OperationCanceledException;

    private bool Advertises(string dataset) => Manifest?.Datasets.Contains(dataset, StringComparer.Ordinal) == true;
    private static bool SafeCountryId(string? value) => value is not null && Regex.IsMatch(value, @"\A[A-Z]{2,3}\z");

    private Task<T> ReadAsync<T>(string dataset, CancellationToken token, Func<T, bool>? valid = null,
        JsonSerializerOptions? options = null) where T : class
    {
        var path = Versioned("data/" + dataset);
        return _requests.ReadAsync(path, async cancellation =>
        {
            var value = await ReadJsonAsync<T>(path, options ?? CatalogJsonOptions, cancellation);
            if (valid is not null && !valid(value)) throw new JsonException($"Invalid published dataset: {dataset}.");
            return value;
        }, token);
    }

    private async Task<T> ReadJsonAsync<T>(string path, JsonSerializerOptions options, CancellationToken token) where T : class =>
        await http.GetFromJsonAsync<T>(path, options, token) ?? throw new JsonException($"Missing published data: {path}.");

    // Shell strings evolve independently from the historical pack and its locale lock.
    private static readonly Dictionary<string, string> PortalEnglish = PortalStrings("portal.en");
    private static readonly Dictionary<string, string> PortalDanish = PortalStrings("portal.da");

    private static Dictionary<string, string> PortalStrings(string name) =>
        System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(
            typeof(PortalDataService).Assembly.GetManifestResourceStream(name)!)!;

    public string Translate(string english, string? locale, params object?[] arguments)
    {
        if (locale == "da-DK" && english is "Laboratory" or "Recorded trial" && ResearchText.Danish.TryGetValue(english, out var research)) return research;
        if (locale == "da-DK" && english is "Content Studio" or "Community Hub") return StudioText.Danish[english];
        if (PortalEnglish.ContainsKey(english))
            return locale == "da-DK" ? PortalDanish.GetValueOrDefault(english, english) : english;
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

    public Task<StandardIndexEntry[]> GetStandardsAsync(CancellationToken token) =>
        ReadAsync<StandardIndexEntry[]>("standards/index.json", token, items => items.All(item => item is not null &&
            Regex.IsMatch(item.ContentPath, @"\Astandards/docs/[A-Za-z0-9-]+\.md\z")));

    public Task<string> GetStandardContentAsync(string contentPath, CancellationToken token)
    {
        if (!Regex.IsMatch(contentPath, @"\Astandards/docs/[A-Za-z0-9-]+\.md\z"))
            throw new ArgumentException("Unknown standard path.", nameof(contentPath));
        var path = Versioned($"data/{contentPath}");
        return _requests.ReadAsync(path, cancellation => http.GetStringAsync(path, cancellation), token);
    }

    public string? GetSourceCodeUrl(string? sourcePath)
    {
        if (string.IsNullOrWhiteSpace(Manifest?.RepositoryUrl) || string.IsNullOrWhiteSpace(sourcePath)) return null;
        var branch = string.IsNullOrWhiteSpace(Manifest.SourceBranch) ? "main" : Manifest.SourceBranch;
        if (branch is "." or ".." || sourcePath.Split('/').Any(part => part is "." or ".." or "")) return null;
        var encodedPath = string.Join('/', sourcePath.Split('/').Select(Uri.EscapeDataString));
        return $"{Manifest.RepositoryUrl.TrimEnd('/')}/blob/{Uri.EscapeDataString(branch)}/{encodedPath}";
    }

    private string Versioned(string path) => _version is null ? path : Versioned(path, _version);
    private static string Versioned(string path, string version) => $"{path}?v={version}";
}
