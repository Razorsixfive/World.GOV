using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using World.GOV.Core;

// Keep the original public namespace for existing Studio clients.
namespace World.GOV.Web.Services;

public sealed record StudioField(string Key, string Label, bool Optional = false, int Limit = 256);
public sealed record StudioOption(string Id, string Title);

public sealed class StudioDraft(StudioIndex index, string country, string kind)
{
    public const int Limit = 32768;
    public const string Invalid = "This file is damaged, unsafe, too large or belongs to a different publication.";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { MaxDepth = 10, WriteIndented = true };
    public static readonly Dictionary<string, string> Categories = new()
    {
        ["source"] = "Register a source", ["incident"] = "Propose a historical incident",
        ["correction"] = "Correct a historical claim", ["relationship"] = "Connect two incidents",
        ["institution"] = "Add an institution to a period", ["achievement"] = "Recognize a historical achievement",
        ["postmortem"] = "Analyse an outcome", ["satire"] = "Write a fictional government memo",
        ["developer"] = "Write a developer interpretation", ["translation"] = "Translate a historical title into Danish",
        ["pattern"] = "Describe a constructive pattern"
    };
    public string Kind => kind;
    public string Country => country;
    public string? Recognized => kind == "achievement" ? index.Achievements.FirstOrDefault(a => a.ReportId == this["report"])?.Id : null;
    public string? SimilarSource => kind == "source" ? index.Sources.FirstOrDefault(s =>
        string.Equals(s.Title, this["title"].Trim(), StringComparison.OrdinalIgnoreCase))?.Id : null;
    public Dictionary<string, string> Values { get; } = new();
    public string this[string key] => Values.GetValueOrDefault(key, "");
    public StudioIncident? Target => index.Incidents.FirstOrDefault(i => i.Country == country && i.Id == this["target"]);
    public string Owner => kind is not ("achievement" or "pattern") &&
        (country == "DE" && index.ExternalVersion != null || country == "DK" && ReviewedPack.IsCombinedEditorialVersion(index.ExternalVersion))
        ? "World.GOV.Content" : "World.GOV";
    public int Schema => kind is "incident" or "satire" or "developer" ? 2 :
        kind is "translation" or "correction" ? Target?.SchemaVersion ?? 1 : 1;
    public string Id => kind switch
    {
        "translation" or "correction" => this["target"],
        "institution" => this["period"],
        "achievement" when Recognized != null => Recognized,
        _ => Prefix + this["code"]
    };
    public string Prefix => kind switch
    {
        "incident" => country + "-" + this["year"] + "-",
        "source" => $"SRC-{country}-", "relationship" => $"{country}-REL-",
        "postmortem" => $"{country}-PM-", "achievement" => "ACH-", "pattern" => "CDP-",
        "satire" => $"SAT-{country}-", "developer" => $"DEV-{country}-", _ => ""
    };
    private IEnumerable<string> ExistingIds() => index.Reserved.Concat(index.Incidents.Select(i => i.Id))
        .Concat(index.Sources.Select(s => s.Id)).Concat(index.Achievements.Select(a => a.Id));

    // Suggest only for a new draft. The publication cannot reserve a number across browsers.
    public string SuggestCode()
    {
        if (Prefix.Length == 0 || Recognized != null) return "";
        var prefix = Prefix;
        if (kind == "incident" && (!Regex.IsMatch(this["year"], @"\A[0-9]{4}\z") || this["year"] == "0000")) return "";
        var keys = kind switch
        {
            "relationship" => new[] { "target", "to", "type", "year" },
            "satire" or "developer" => ["target", "text"],
            "achievement" => ["report"],
            "source" => ["title", "url"],
            "postmortem" => ["target", "title"],
            _ => ["title"]
        };
        var parts = keys.Select(k => this[k].Trim()).ToArray();
        if (parts.All(string.IsNullOrEmpty)) return "";
        var used = ExistingIds().ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (kind == "incident")
        {
            for (var n = 1; n <= 999; n++)
            {
                var number = n.ToString("D3", CultureInfo.InvariantCulture);
                if (!used.Contains(prefix + number)) return number;
            }
            return "";
        }
        var bytes = JsonSerializer.SerializeToUtf8Bytes(parts);
        var stem = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes))[..12];
        for (var n = 0; n <= used.Count; n++)
        {
            var code = n == 0 ? stem : stem + "-" + n.ToString(CultureInfo.InvariantCulture);
            if (!used.Contains(prefix + code)) return code;
        }
        return "";
    }

    public IEnumerable<StudioField> Fields()
    {
        if (kind is "correction" or "relationship" or "translation" or "satire" or "developer" or "postmortem")
            yield return new("target", "Published incident");
        if (kind == "relationship") yield return new("to", "Second incident");
        if (kind == "institution") yield return new("period", "Constitutional period");
        if (kind == "achievement") yield return new("report", "Successful change report");
        if (kind == "pattern") yield return new("achievement", "Historical achievement");
        if (kind is "incident" or "relationship") yield return new("year", "Year (four digits)", Limit: 4);
        if (kind is not ("correction" or "translation" or "institution") && Recognized == null)
            yield return new("code", kind == "incident" ? "Record number (three digits)" : "Short name for the ID (A–Z, 0–9 or hyphens)", Limit: 40);
        if (kind is "incident" or "source" or "postmortem" or "pattern")
            yield return new("title", kind == "source" ? "Original source title" : "Proposed title");
        switch (kind)
        {
            case "source":
                yield return new("url", "Public source link (https://)", Limit: 1024);
                yield return new("publisher", "Publisher", true);
                yield return new("notes", "Relevant page or passage", true);
                yield break;
            case "satire": yield return new("text", "Fictional memo in English", Limit: 2048); break;
            case "developer": yield return new("text", "Technical analogy in English, prose only", Limit: 2048); break;
            case "translation": yield return new("text", "Danish title"); break;
            case "correction": yield return new("claim", "Quote the claim to review"); break;
            case "relationship": yield return new("type", "How does the first relate to the second?"); break;
            case "institution": yield return new("name", "Name of the institution"); break;
            case "incident": yield return new("category", "Historical subject"); break;
            case "postmortem": yield return new("section", "Section for this claim"); break;
            case "pattern":
                yield return new("problem", "Problem addressed");
                yield return new("mechanism", "How did the institution respond?");
                yield return new("benefit", "What improved?");
                yield return new("failure", "When could it fail?");
                break;
        }
        if (kind is not ("translation" or "satire" or "developer"))
        {
            yield return new("source", "Registered source supporting this claim");
            yield return new("summary", kind == "correction" ? "Proposed correction and supporting passage" : "What does the source establish?", Limit: 2048);
            yield return new("status", "Strength of evidence");
            yield return new("uncertainty", "Limits, disputes or gaps in the evidence", this["status"] == "Documented" && kind != "pattern", kind == "pattern" ? 600 : 1024);
        }
        yield return new("origin", "Basis or attribution for this contribution (omit personal details)");
    }

    public IEnumerable<StudioOption>? Options(string key)
    {
        static IEnumerable<StudioOption> List(params string[] values) => values.Select(v => new StudioOption(v, v));
        IEnumerable<StudioOption> Local(StudioChoice[] rows) => rows.Where(r => r.Country == country)
            .Select(r => new StudioOption(r.Id, r.Id + " · " + r.Title));
        return key switch
        {
            "target" or "to" => index.Incidents.Where(i => key == "to" ? i.Id != this["target"] : i.Country == country)
                .Select(i => new StudioOption(i.Id, i.Id + " · " + i.Title)),
            "source" => index.Sources.Select(s => new StudioOption(s.Id, s.Id + " · " + s.Title)),
            "period" => Local(index.Periods), "report" => Local(index.Reports),
            "achievement" => List(index.Achievements.Select(a => a.Id).ToArray()),
            "section" => List(HistoricalPostmortem.SectionKeys.ToArray()),
            "type" => List("Preceded", "SharedContext", "Influenced", "Enabled", "Disputed"),
            "category" => List("Political", "Economic", "PublicAdministration", "Technology", "Social", "Other"),
            "status" => List("Documented", "Interpretive", "Disputed", "Uncertain"),
            _ => null
        };
    }

    public Dictionary<string, string> Errors()
    {
        var errors = new Dictionary<string, string>();
        foreach (var field in Fields())
        {
            var key = field.Key;
            var value = this[key];
            if (string.IsNullOrWhiteSpace(value))
            {
                if (!field.Optional) errors[key] = "Complete this field.";
                continue;
            }
            if (!Safe(value, field.Limit)) errors[key] = "Use plain text within the length limit. Remove markup, controls and unsafe links.";
            else if (Options(key) is { } choices && !choices.Any(o => o.Id == value)) errors[key] = "Choose a listed value.";
            else if (key == "code" && !Regex.IsMatch(value, kind == "incident" ? @"\A[0-9]{3}\z" : @"\A[A-Z0-9]+(-[A-Z0-9]+)*\z"))
                errors[key] = "Check the format of the ID.";
            else if (key == "year" && (!Regex.IsMatch(value, @"\A[0-9]{4}\z") || value == "0000"))
                errors[key] = "Use a year from 0001 to 9999.";
            else if (key == "url" && !PublicUrl(value)) errors[key] = "Use an absolute HTTPS link without credentials.";
        }
        if (Prefix != "" && Recognized == null && ExistingIds().Contains(Id, StringComparer.OrdinalIgnoreCase))
            errors["code"] = "This ID already exists. Choose another.";
        return errors;
    }

    private static bool PublicUrl(string s) => s.StartsWith("https://", StringComparison.Ordinal) &&
        !s.Any(char.IsWhiteSpace) && !s.Contains('\\') && Uri.TryCreate(s, UriKind.Absolute, out var u) &&
        u.UserInfo.Length == 0 && !u.IsLoopback && u.HostNameType == UriHostNameType.Dns && u.Host.Contains('.');

    private static bool Safe(string value, int limit) => value.Length <= limit &&
        !value.Any(c => c is '<' or '>' or '\uFFFD' || char.IsControl(c) && c != '\n' || char.GetUnicodeCategory(c) == UnicodeCategory.Format) &&
        !Regex.IsMatch(value, @"(?i)\b(javascript|vbscript|file|data|http)\s*:|\b[a-z]:[/\\]|\\\\|(?:^|\s)/(?:home|Users|mnt|tmp|etc|root|var)/|\.\.[/\\]");

    private object Record()
    {
        var id = Id;
        var incidentId = this["target"];
        var provenance = this["origin"];
        var evidence = new { summary = this["summary"], evidenceStatus = this["status"],
            uncertainty = Values.GetValueOrDefault("uncertainty"), sources = new[] { this["source"] } };
        object Date() => new { precision = "year", calendar = "gregorian", displayText = this["year"],
            startYear = int.Parse(this["year"], CultureInfo.InvariantCulture),
            month = (int?)null, day = (int?)null, endYear = (int?)null, circa = false };
        return kind switch
        {
            "source" => new { id, title = this["title"], url = this["url"], publisher = Values.GetValueOrDefault("publisher"),
                publishedDate = (string?)null, accessedDate = (string?)null, language = (string?)null, notes = Values.GetValueOrDefault("notes") },
            "satire" or "developer" => new { id, incidentId, kind, form = kind == "satire" ? "memo" : "metaphor", text = this["text"], provenance },
            "incident" => new { schemaVersion = 2, id, countryIds = new[] { country }, date = Date(),
                title = this["title"], category = this["category"], historical = evidence, provenance },
            "translation" => new { incidentId, locale = "da-DK", title = this["text"] },
            "correction" => new { incidentId, claim = this["claim"], historical = evidence },
            "relationship" => new { id, from = new { kind = "Incident", id = incidentId },
                to = new { kind = "Incident", id = this["to"] }, type = this["type"], period = Date(), evidence, attribution = provenance },
            "institution" => new { name = this["name"], evidence },
            "achievement" when Recognized != null => new { achievementId = Recognized, reportId = this["report"], evidence },
            "achievement" => new { id, reportId = this["report"] },
            "postmortem" => new { id, incidentId, title = this["title"], section = this["section"], claim = new { attribution = provenance, evidence } },
            "pattern" => new { id, title = this["title"], problem = this["problem"], mechanism = this["mechanism"],
                benefit = this["benefit"], failureMode = this["failure"], limitation = this["uncertainty"], achievementIds = new[] { this["achievement"] } },
            _ => throw new InvalidDataException()
        };
    }

    public string Encode(bool proposal)
    {
        if (!Categories.ContainsKey(kind) || !index.Countries.Contains(country) ||
            Values.Keys.Except(Fields().Select(f => f.Key)).Any() ||
            Fields().Any(f => !Safe(this[f.Key], f.Limit) ||
                this[f.Key].Length > 0 && Options(f.Key) is { } choices && !choices.Any(o => o.Id == this[f.Key])) ||
            this["url"].Length > 0 && !PublicUrl(this["url"]) || proposal && Errors().Count != 0)
            throw new InvalidDataException(Invalid);
        var json = JsonSerializer.Serialize(new
        {
            format = 1, status = proposal ? "proposal" : "draft", kind, country, owner = Owner,
            index.PublicationId, index.Profile, index.SelectionDigest, index.ExternalVersion,
            schemaVersion = Schema, id = Id, fields = Values, record = proposal ? Record() : null
        }, Json);
        if (Encoding.UTF8.GetByteCount(json) > Limit) throw new InvalidDataException(Invalid);
        return json;
    }

    public static StudioDraft Decode(StudioIndex index, byte[] bytes)
    {
        if (bytes.Length > Limit) throw new InvalidDataException(Invalid);
        try
        {
            using var doc = JsonDocument.Parse(bytes, new() { MaxDepth = 10 });
            var root = doc.RootElement;
            Check(root);
            string Read(string key) => root.GetProperty(key).GetString() ?? throw new JsonException();
            var draft = new StudioDraft(index, Read("country"), Read("kind"));
            foreach (var field in root.GetProperty("fields").EnumerateObject())
                draft.Values.Add(field.Name, field.Value.GetString() ?? throw new JsonException());
            using var expected = JsonDocument.Parse(draft.Encode(Read("status") == "proposal"));
            if (!JsonElement.DeepEquals(root, expected.RootElement)) throw new InvalidDataException(Invalid);
            return draft;
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or ArgumentException or KeyNotFoundException)
        { throw new InvalidDataException(Invalid, e); }

        static void Check(JsonElement node)
        {
            if (node.ValueKind == JsonValueKind.Object)
            {
                var names = new HashSet<string>();
                foreach (var p in node.EnumerateObject())
                {
                    if (!names.Add(p.Name)) throw new JsonException();
                    Check(p.Value);
                }
            }
            else if (node.ValueKind == JsonValueKind.Array) foreach (var item in node.EnumerateArray()) Check(item);
        }
    }

    public string? Issue(string? repository)
    {
        if (kind != "correction" || Owner != "World.GOV" || repository != "https://github.com/Razorsixfive/World.GOV" || Errors().Count > 0) return null;
        var url = repository + "/issues/new?template=correction.yml&incident=" + Uri.EscapeDataString(Id) +
            "&claim=" + Uri.EscapeDataString(this["claim"]) + "&evidence=" +
            Uri.EscapeDataString(string.Join("\n", this["source"], this["summary"], this["status"], this["uncertainty"], this["origin"]));
        return url.Length <= 1800 ? url : null;
    }
}
