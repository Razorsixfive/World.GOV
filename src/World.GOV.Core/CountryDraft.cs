using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Web.Services;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace World.GOV.Core;

// Transport for private review. Files are relative to one country, never extracted.
public sealed class CountryDraft
{
    [JsonRequired] public bool Extension { get; set; }
    [JsonRequired] public int Format { get; set; } = 1;
    public string Package { get; set; } = "";
    [JsonRequired] public string Version { get; set; } = "1.0.0";
    public string Owner { get; set; } = "";
    public string License { get; set; } = "";
    public string Provenance { get; set; } = "";
    public string Description { get; set; } = "";
    public string Geography { get; set; } = "";
    public string Id { get; set; } = "";
    public string Slug { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string NativeName { get; set; } = "";
    public int? StartYear { get; set; }
    public int? EndYear { get; set; }
    public string Locales { get; set; } = "en-US";
    public string[] Dependencies { get; set; } = [];
    [JsonRequired] public SortedDictionary<string,string> Files { get; set; } = new(StringComparer.Ordinal)
    {
        ["sources.json"] = "{\"schemaVersion\":1,\"sources\":[]}"
    };

    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, AllowDuplicateProperties = false,
        PropertyNameCaseInsensitive = false, MaxDepth = 32, WriteIndented = true,
        NumberHandling = JsonNumberHandling.Strict
    };

    // WebAssembly trimming cannot infer the constructor invoked by the JSON collection converter.
    [System.Diagnostics.CodeAnalysis.DynamicDependency(
        System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicParameterlessConstructor,
        typeof(SortedDictionary<string, string>))]
    public static CountryDraft Parse(string text)
    {
        var draft = JsonSerializer.Deserialize<CountryDraft>(text, Options) ?? throw new JsonException();
        if (draft.Files == null || draft.Dependencies == null || draft.Files.Values.Any(v => v == null))
            throw new JsonException();
        draft.Files = new(draft.Files, StringComparer.Ordinal);
        return draft;
    }

    public string Export() => JsonSerializer.Serialize(this, Options);
    [JsonIgnore] public string[] Languages => Locales.Split(',', StringSplitOptions.TrimEntries);

    public void Check()
    {
        static bool Match(string? value, string pattern) => value is { Length: > 0 and <= 128 } &&
            Regex.IsMatch(value, @"\A(?:" + pattern + @")\z", RegexOptions.NonBacktracking);
        if (Format != 1 || !Match(Id, "[A-Z]{2,3}") || !Match(Slug, "[a-z0-9]+(-[a-z0-9]+)*") ||
            !Match(Package, "[a-z][a-z0-9.-]*") || !Match(Version, @"(0|[1-9][0-9]*)(\.(0|[1-9][0-9]*)){2}") ||
            new[] { Owner, License, Provenance, Locales }.Any(string.IsNullOrWhiteSpace) ||
            !Extension && (string.IsNullOrWhiteSpace(DisplayName) || string.IsNullOrWhiteSpace(NativeName)) ||
            Extension && Files.Keys.Any(k => !k.Contains('/') && k != "sources.json") ||
            Languages.Any(l => !WebsiteLocale.ValidTag(l)) || !Files.ContainsKey("sources.json") ||
            Dependencies.Any(string.IsNullOrWhiteSpace) || Dependencies.Length > 32 ||
            Files.Count > 128 || Files.Keys.Any(k => !Match(k, @"(sources|history|relationships|postmortems)\.json|incidents/[A-Z]{2,3}-[0-9]{4}-[0-9]{3}\.json|standards/GOV-[A-Z]{2,3}-[0-9]{3}\.md")))
            throw new InvalidDataException("Check package metadata, version, country code, locales and file names.");
        foreach (var (path, content) in Files)
        {
            if (path.Contains('/') && !path.StartsWith("incidents/" + Id + "-", StringComparison.Ordinal) &&
                !path.StartsWith("standards/GOV-" + Id + "-", StringComparison.Ordinal))
                throw new InvalidDataException("File belongs to a different country.");
            if (path.EndsWith(".json", StringComparison.Ordinal))
            {
                using var document = JsonDocument.Parse(content, new JsonDocumentOptions { AllowDuplicateProperties = false, MaxDepth = 32 });
                var root = document.RootElement;
                if (root.ValueKind != JsonValueKind.Object || path.StartsWith("incidents/", StringComparison.Ordinal) &&
                    (!root.TryGetProperty("id", out var id) || id.ToString() != Path.GetFileNameWithoutExtension(path)))
                    throw new InvalidDataException("Expected a JSON record matching its file name.");
                if (path == "sources.json" && (!root.TryGetProperty("sources", out var sources) ||
                    sources.ValueKind != JsonValueKind.Array || sources.EnumerateArray().Any(s => s.ValueKind != JsonValueKind.Object ||
                    !s.TryGetProperty("id", out var key) || !key.ToString().StartsWith("SRC-" + Id + "-", StringComparison.Ordinal))))
                    throw new InvalidDataException("Expected sources owned by the package country.");
            }
        }
    }

    private JsonArray Sources() => JsonNode.Parse(Files.GetValueOrDefault("sources.json") ?? "{}")?["sources"]?.AsArray()
        ?? throw new JsonException();

    public StudioDraft Start(StudioIndex index, string kind)
    {
        var sources = Sources().Select(row => new StudioChoice(row?["id"]?.GetValue<string>() ?? throw new JsonException(),
            row["title"]?.GetValue<string>() ?? throw new JsonException(), Id)).ToArray();
        return new StudioDraft(index with { Sources = sources }, Id, kind);
    }

    public void Append(StudioDraft record)
    {
        if (record.Country != Id || record.Errors().Count != 0) throw new InvalidDataException();
        if (record.Kind == "source")
        {
            var rows = Sources();
            rows.Add(new JsonObject
            {
                ["id"] = record.Id, ["title"] = record["title"], ["publisher"] = record["publisher"],
                ["url"] = record["url"], ["notes"] = record["notes"], ["publishedDate"] = null,
                ["accessedDate"] = null, ["language"] = null
            });
            Files["sources.json"] = rows.Root.ToJsonString(Options);
            return;
        }
        if (record.Kind != "incident") throw new InvalidDataException();
        var year = int.Parse(record["year"], System.Globalization.CultureInfo.InvariantCulture);
        var json = JsonSerializer.Serialize(new
        {
            schemaVersion = 2, record.Id, countryIds = new[] { Id },
            date = new { startYear = year, month = (int?)null, day = (int?)null, endYear = (int?)null,
                precision = "year", calendar = "Gregorian", circa = false, displayText = record["year"] },
            category = record["category"], title = record["title"], provenance = record["origin"],
            historical = new { summary = record["summary"], evidenceStatus = record["status"],
                sources = new[] { record["source"] }, uncertainty = record["uncertainty"] }
        }, Options);
        if (!Files.TryAdd($"incidents/{record.Id}.json", json)) throw new InvalidDataException();
    }

    public string Manifest() => JsonSerializer.Serialize(new
    {
        schemaVersion = 1, Id, Slug, DisplayName, NativeName, defaultLocale = Languages[0],
        supportedLocales = Languages, historicalCoverage = new { StartYear, EndYear },
        incidentFiles = Files.Keys.Where(k => k.StartsWith("incidents/", StringComparison.Ordinal)),
        standardFiles = Files.Keys.Where(k => k.StartsWith("standards/", StringComparison.Ordinal)),
        extensionAssembly = (string?)null
    }, Options);
}
