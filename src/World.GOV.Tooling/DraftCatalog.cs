using System.Text.Json;
using World.GOV.Core;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public sealed record DraftBinding(string PackId, string Owner, string PackFingerprint, string BaseRevision);
public sealed record DraftTarget(string Kind, string RecordId, string? Country, string? Locale, string Intent)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public DraftBinding? Binding { get; init; }
}
public sealed record DraftContent(string DraftId, int Version, DraftTarget Target, JsonElement Record);
public sealed record DraftChange(string DraftId, int Version, DraftTarget Target, string Status, string? Title,
    string? AuthoredPath, string? ManifestChange, string[] ChangedFields, int AddedReferenceCount, string[] AddedReferences,
    int RemovedReferenceCount, string[] RemovedReferences);
public sealed record DraftEvaluation(string BaseRevision, IReadOnlyList<ValidationIssue> Findings, IReadOnlyList<DraftChange> Changes);

public sealed partial class DraftCatalog
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly CatalogReadSnapshot _snapshot;
    private readonly ContentCatalog _authored;
    private readonly IReadOnlyList<AdministrativePattern> _patterns;
    private readonly HashSet<string> _agencyIds;
    private readonly IReadOnlyList<GovernmentScenario> _scenarios;
    private readonly IReadOnlyList<ConstitutionalScenario> _constitutionalScenarios;
    private readonly IReadOnlyList<ValidationIssue> _baseIssues;
    private readonly Dictionary<string, ContentSchema> _schemas;
    public string BaseRevision { get; }

    private readonly string _root;
    private readonly ContentProfiles.Selection? _selection;
    public ContentProfiles.Resolution? Profile { get; }

    public DraftCatalog(string root, CancellationToken token) : this(root, token, null) { }

    public DraftCatalog(string root, CancellationToken token, ContentProfiles.Selection? selection)
    {
        _root = root;
        _selection = selection;
        Profile = selection is null ? null : ContentProfiles.ResolveSelection(root, selection, token);
        _snapshot = new(root);
        var scope = new CatalogReadScope(root, token) { Snapshot = _snapshot };
        // The override is pinned separately. Retain the trusted manifest bytes used to constrain it too.
        if (Profile?.Manifest is not null) scope.ReadText(Path.Combine(root, "countries/germany/country.json"));
        _authored = Profile?.Catalog ?? ContentCatalog.Load(scope);
        if (Profile is not null)
        {
            // Profile identities deliberately omit current UI translations.
            var errors = new List<ValidationIssue>();
            var current = WebsiteTranslations.Load(root, errors, scope);
            if (errors.Count != 0 || !JsonSerializer.SerializeToUtf8Bytes(current).AsSpan()
                .SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(_authored.WebsiteLocales)))
                throw new InvalidDataException("Website translations changed during draft discovery.");
        }
        var issues = new List<ValidationIssue>();
        _patterns = GovernmentCatalog.LoadPatterns(scope, issues);
        _agencyIds = GovernmentCatalog.ReadScopedRecords<AgencyManifest>(scope, issues, "agencies", "agency.json", "agency-v1.schema.json")
            .Select(agency => agency.Id).ToHashSet(StringComparer.Ordinal);
        _scenarios = GovernmentCatalog.ReadScopedRecords<GovernmentScenario>(scope, issues, "scenarios", "*.json", "government-scenario-v1.schema.json");
        _constitutionalScenarios = GovernmentCatalog.ReadScopedRecords<ConstitutionalScenario>(scope, issues, "constitution/simulations",
            "*.json", "constitutional-runtime-v1.schema.json");
        _baseIssues = issues;
        var schemaFiles = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["incident"] = "incident", ["source"] = "source-registry", ["translation"] = "website-locale",
            ["administrative-pattern"] = "administrative-pattern", ["constitutional-period"] = "historical-periods"
        };
        _schemas = schemaFiles.ToDictionary(pair => pair.Key,
            pair => new ContentSchema(Path.Combine(root, "schemas", $"{pair.Value}-v1.schema.json"), scope: scope), StringComparer.Ordinal);
        var independent = Path.Combine(root, "schemas", "incident-v2.schema.json");
        if (scope.FileExists(independent))
        {
            _schemas["history"] = new ContentSchema(independent, scope: scope);
            _schemas["interpretation"] = new ContentSchema(independent, scope: scope, arrayProperty: "interpretations");
        }
        AddItemSchema("relationship", "historical-relationships", "relationships");
        AddItemSchema("postmortem", "historical-postmortems", "reports");
        AddItemSchema("achievement", "civilizational-library", "achievements");
        AddItemSchema("constructive-pattern", "civilizational-library", "patterns");
        BaseRevision = Profile is null ? _snapshot.Revision :
            CatalogReadSnapshot.EntryDigest(["profile " + Profile.Revision, "review " + _snapshot.Revision]);

        void AddItemSchema(string kind, string file, string property)
        {
            var path = Path.Combine(root, "schemas", $"{file}-v1.schema.json");
            if (scope.FileExists(path))
                _schemas[kind] = new ContentSchema(path, scope: scope, arrayProperty: property);
        }
    }

    public bool IsCurrent(CancellationToken token)
    {
        if (!_snapshot.IsCurrent(token)) return false;
        if (_selection is null) return true;
        try { return ContentProfiles.ResolveSelection(_root, _selection, token).Revision == Profile!.Revision; }
        catch (Exception error) when (error is JsonException or InvalidDataException or IOException or
            UnauthorizedAccessException or CatalogReadException or ArgumentException)
        {
            return false;
        }
    }

    public DraftEvaluation Evaluate(IReadOnlyList<DraftContent> drafts, CancellationToken token)
    {
        var findings = new List<ValidationIssue>(_baseIssues);
        var changes = new List<DraftChange>();
        var selected = new List<Selection>();
        var repeated = drafts.GroupBy(draft => Key(draft.Target)).Where(group => group.Count() > 1)
            .Select(group => group.Key).ToHashSet();
        foreach (var draft in drafts)
        {
            token.ThrowIfCancellationRequested();
            if (repeated.Contains(Key(draft.Target)))
            {
                findings.Add(Issue(draft, "GOVDRAFT003", "Select one draft for each logical record.", "duplicate"));
                changes.Add(Excluded(draft));
                continue;
            }
            try
            {
                var selection = Parse(draft);
                selected.Add(selection);
                changes.Add(Describe(selection));
            }
            catch (DraftRecordException error)
            {
                findings.Add(Issue(draft, error.Code, error.Message, error.Check, error.Field));
                changes.Add(Excluded(draft));
            }
            catch (JsonException error)
            {
                findings.Add(Issue(draft, "GOVDRAFT001", error.Message, "structure", error.Path));
                changes.Add(Excluded(draft));
            }
        }

        var catalog = _authored.WithDrafts(
            ApplyIncidents(selected, findings),
            Overlay(_authored.Standards, row => (row.Country, row.Id), selected),
            Overlay(_authored.Sources, row => row.Id, selected),
            ApplyTranslationEdits(selected),
            ApplyPeriodEdits(selected),
            ApplyRelationships(selected, findings),
            ApplyReports(selected, findings),
            ApplyLibrary(selected, findings));
        var patterns = Overlay(_patterns, row => row.Id, selected);
        if (catalog.Library is { } library)
            foreach (var contrast in library.Patterns.SelectMany(p => p.AntiPatternIds).Distinct(StringComparer.Ordinal))
                if (!patterns.Any(p => p.Id == contrast))
                    findings.Add(new("ERROR", "GOVDRAFT004", $"Unknown administrative pattern {contrast}.", CivilizationalLibrary.Path));
        findings.AddRange(ContentValidator.Validate(catalog, cancellationToken: token, includeLoadLocations: true));
        findings.AddRange(GovernmentCatalog.ValidatePatternLinks(catalog, patterns, _agencyIds, _scenarios, _constitutionalScenarios, token));
        var english = catalog.WebsiteLocales.FirstOrDefault(locale => locale.Locale == WebsiteTranslations.EnglishLocale);
        foreach (var selection in selected.Where(row => row.Value is TranslationEntry))
            if (english?.Strings.ContainsKey(selection.Draft.Target.RecordId) != true)
                findings.Add(Issue(selection.Draft, "GOVDRAFT004", "The translation needs an English source key in the authored catalog or this batch.", "reference", "recordId"));
        var policies = catalog.Standards.Select(row => $"{row.Country}:{row.Id}").ToHashSet(StringComparer.Ordinal);
        foreach (var pattern in patterns)
            foreach (var policy in pattern.Policies)
                if (!policies.Contains(policy))
                    findings.Add(new("ERROR", "GOVADMIN002", $"Unknown scoped policy {policy}.")
                        { RecordId = pattern.Id, Check = "reference", Field = "policies" });

        AddReviewFindings(selected, catalog, patterns, findings, token);
        return new(BaseRevision, findings.OrderBy(row => row.Severity, StringComparer.Ordinal).ThenBy(row => row.Code, StringComparer.Ordinal)
            .ThenBy(row => row.FilePath, StringComparer.Ordinal).ThenBy(row => row.RecordId, StringComparer.Ordinal)
            .ThenBy(row => row.Message, StringComparer.Ordinal).ToArray(), changes);
    }

    private Selection Parse(DraftContent draft)
    {
        var target = draft.Target;
        var id = target.RecordId;
        var country = target.Country;
        if (country is not null && _authored.FindCountry(country)?.Id != country)
            throw RecordError("GOVDRAFT004", "Use an exact registered country ID.", "reference", "country");
        var raw = draft.Record.GetRawText();
        var path = DraftPath(draft);
        switch (target.Kind)
        {
            case "relationship":
            {
                var record = Item<HistoricalRelationship>();
                var previous = _authored.RelationshipDatasets.Where(d => d.CountryId == country)
                    .SelectMany(d => d.Relationships).FirstOrDefault(r => IdsEqual(r.Id, id));
                return Select(record, record.Id, previous, previous?.Id, Sidecar("relationships"));
            }
            case "postmortem":
            {
                var record = Item<HistoricalPostmortem>();
                var previous = _authored.PostmortemDatasets.Where(d => d.CountryId == country)
                    .SelectMany(d => d.Reports).FirstOrDefault(r => IdsEqual(r.Id, id));
                return Select(record, record.Id, previous, previous?.Id, Sidecar("postmortems"));
            }
            case "achievement":
            {
                var record = Item<Achievement>();
                var previous = _authored.Library?.Achievements.FirstOrDefault(r => IdsEqual(r.Id, id));
                return Select(record, record.Id, previous, previous?.Id, CivilizationalLibrary.Path);
            }
            case "constructive-pattern":
            {
                var record = Item<ConstructivePattern>();
                var previous = _authored.Library?.Patterns.FirstOrDefault(r => IdsEqual(r.Id, id));
                return Select(record, record.Id, previous, previous?.Id, CivilizationalLibrary.Path);
            }
            case "incident":
            {
                if (id.StartsWith("SAT-", StringComparison.Ordinal) || id.StartsWith("DEV-", StringComparison.Ordinal))
                {
                    if (!_schemas.TryGetValue("interpretation", out var itemSchema))
                        throw RecordError("GOVDRAFT001", "Independent schema unavailable.", "structure");
                    var item = itemSchema.ReadElement<IncidentInterpretation>(draft.Record, Json);
                    if (!item.IncidentId.StartsWith(country + "-", StringComparison.Ordinal))
                        throw RecordError("GOVDRAFT004", "Use the historical record owner.", "reference", "incidentId");
                    var prior = _authored.Incidents.SelectMany(i => i.Interpretations ?? []).FirstOrDefault(i => i.Id == id);
                    if (prior is not null && prior.IncidentId != item.IncidentId)
                        throw RecordError("GOVDRAFT004", "An interpretation cannot change its target.", "reference", "incidentId");
                    return Select(item, item.Id, prior, prior?.Id, _authored.FindById(item.IncidentId)?.SourcePath);
                }
                var key = ContentCatalog.IsIndependent(draft.Record) ? "history" : "incident";
                if (!_schemas.TryGetValue(key, out var schema))
                    throw RecordError("GOVDRAFT001", "Independent schema unavailable.", "structure");
                var record = schema.ReadJson<GovernmentIncident>(raw, Json);
                if (record.Interpretations is not null)
                    throw RecordError("GOVDRAFT001", "Stage interpretations separately.", "structure", "interpretations");
                if (record.SourcePath is not null || record.IntroducedInGitCommit is not null)
                    throw RecordError("GOVDRAFT001", "Remove repository provenance fields from the incident draft.", "structure");
                var previous = _authored.FindById(id);
                if (previous is not null && record.SchemaVersion != previous.SchemaVersion)
                    throw RecordError("GOVDRAFT004", "Changing incident formats requires separate migration review.", "semantic");
                var matchingOwner = previous is null ? id.StartsWith(country + "-", StringComparison.Ordinal) :
                    _authored.IncidentManifestOwner(previous) == country;
                if (!matchingOwner || !record.CountryIds.Contains(country!, StringComparer.Ordinal))
                    throw RecordError("GOVDRAFT004", "Use the incident's owning manifest country and include it in countryIds.", "reference", "countryIds");
                return Select(record with { SourcePath = path, Interpretations = previous?.Interpretations }, record.Id, previous, previous?.Id, previous?.SourcePath);
            }
            case "source":
            {
                var wrapper = JsonSerializer.Serialize(new { schemaVersion = 1, sources = new[] { draft.Record } }, Json);
                var record = _schemas[target.Kind].ReadJson<SourceRegistryFile>(wrapper, Json).Sources[0] with { CountryId = country! };
                if (!id.StartsWith($"SRC-{country}-", StringComparison.Ordinal))
                    throw RecordError("GOVDRAFT004", "The source ID must use its registry's country prefix.", "reference", "id");
                var previous = _authored.FindSource(id);
                if (previous is not null && previous.CountryId != country)
                    throw RecordError("GOVDRAFT004", "Use the source's existing registry country.", "reference", "country");
                return Select(record, record.Id, previous, previous?.Id);
            }
            case "standard":
            {
                var markdown = OnlyString(draft.Record, "markdown");
                var record = ContentCatalog.ParseStandard(country!, path, markdown);
                if (record is null || string.IsNullOrWhiteSpace(record.Title))
                    throw RecordError("GOVDRAFT001", "Use a Markdown heading in the form '# GOV-ID: Title'.", "structure", "markdown");
                var previous = _authored.Standards.FirstOrDefault(row => row.Country == country && IdsEqual(row.Id, id));
                return Select(record, record.Id, previous, previous?.Id, previous?.FilePath);
            }
            case "translation":
            {
                var text = OnlyString(draft.Record, "value");
                var locale = _authored.WebsiteLocales.FirstOrDefault(row => row.Locale == target.Locale);
                if (locale is null)
                    throw RecordError("GOVDRAFT004", "Use an existing website locale.", "reference", "locale");
                var wrapped = locale with { Strings = new Dictionary<string, string> { [id] = text } };
                _schemas[target.Kind].ReadJson<WebsiteLocale>(JsonSerializer.Serialize(wrapped, Json), Json);
                var exists = locale.Strings.TryGetValue(id, out var previous);
                return Select(new TranslationEntry(text), id, exists ? new TranslationEntry(previous!) : null,
                    exists ? id : null, $"locales/{locale.Locale}.json");
            }
            case "administrative-pattern":
            {
                var record = _schemas[target.Kind].ReadJson<AdministrativePattern>(raw, GovernmentCatalog.JsonOptions);
                var previous = _patterns.FirstOrDefault(row => IdsEqual(row.Id, id));
                return Select(record, record.Id, previous, previous?.Id);
            }
            case "constitutional-period":
            {
                var wrapper = JsonSerializer.Serialize(new { schemaVersion = 1, countryId = country, periods = new[] { draft.Record }, transitions = Array.Empty<object>() }, Json);
                var record = _schemas[target.Kind].ReadJson<HistoricalDataset>(wrapper, Json).Periods[0];
                var previous = _authored.FindHistoricalDataset(country!)?.Periods.FirstOrDefault(row => IdsEqual(row.Id, id));
                return Select(record, record.Id, previous, previous?.Id);
            }
            default:
                throw RecordError("GOVDRAFT001", "Unknown draft record kind.", "structure");
        }

        string Sidecar(string file) => $"countries/{_authored.FindCountry(country!)!.Slug}/{file}.json";

        T Item<T>() => _schemas.TryGetValue(target.Kind, out var schema)
            ? schema.ReadElement<T>(draft.Record, Json)
            : throw RecordError("GOVDRAFT001", "Required authored item schema is unavailable.", "structure");

        Selection Select(object record, string recordId, object? previous, string? previousId, string? authoredPath = null)
        {
            if (id != recordId)
                throw RecordError("GOVDRAFT002", "The record ID must exactly match the staged identity.", "semantic", "id");
            if (target.Intent == "add" && previous is not null)
                throw RecordError("GOVDRAFT003", "This ID already exists. Choose an available ID or explicitly stage a replacement.", "duplicate", "id");
            if (target.Intent == "replace" && previousId != id)
                throw RecordError("GOVDRAFT004", "Replacing a record requires its exact authored ID.", "reference", "id");
            return new(draft, record, previous, authoredPath);
        }
    }

    private GovernmentIncident[] ApplyIncidents(List<Selection> selected, List<ValidationIssue> findings)
    {
        var incidents = Overlay(_authored.Incidents, row => row.Id, selected);
        foreach (var group in selected.Where(s => s.Value is IncidentInterpretation)
                     .GroupBy(s => ((IncidentInterpretation)s.Value).IncidentId))
        {
            var index = Array.FindIndex(incidents, i => i.Id == group.Key && i.SchemaVersion == 2);
            if (index < 0)
            {
                foreach (var edit in group)
                    findings.Add(Issue(edit.Draft, "GOVDRAFT004", "Expected an exact independent incident.", "reference", "incidentId"));
                continue;
            }
            var row = incidents[index];
            var items = Overlay(row.Interpretations ?? [], i => i.Id, group);
            if (items.Length > 16)
                findings.Add(Issue(group.First().Draft, "GOVDRAFT004", "At most 16 interpretations per incident.", "structure"));
            incidents[index] = row with { Interpretations = items.OrderBy(i => i.Id, StringComparer.Ordinal).ToArray() };
        }
        return incidents;
    }

    private HistoricalRelationshipDataset[] ApplyRelationships(List<Selection> selected, List<ValidationIssue> findings)
    {
        var datasets = _authored.RelationshipDatasets.ToList();
        foreach (var group in selected.Where(s => s.Value is HistoricalRelationship).GroupBy(s => s.Draft.Target.Country!))
        {
            var current = datasets.Find(d => d.CountryId == group.Key) ?? new HistoricalRelationshipDataset(1, group.Key, [], []);
            var next = current with { Relationships = Overlay(current.Relationships, r => r.Id, group) };
            CheckSize(next, next.Relationships.Count, 1024, PublishedHistoricalAdjacency.MaxBytes, group.First(), findings);
            datasets.Remove(current);
            datasets.Add(next);
        }
        return [.. datasets];
    }

    private HistoricalPostmortemDataset[] ApplyReports(List<Selection> selected, List<ValidationIssue> findings)
    {
        var datasets = _authored.PostmortemDatasets.ToList();
        foreach (var group in selected.Where(s => s.Value is HistoricalPostmortem).GroupBy(s => s.Draft.Target.Country!))
        {
            var current = datasets.Find(d => d.CountryId == group.Key) ?? new HistoricalPostmortemDataset(1, group.Key, []);
            var next = current with { Reports = Overlay(current.Reports, r => r.Id, group) };
            CheckSize(next, next.Reports.Count, 32, PublishedPostmortem.MaxBytes * 4, group.First(), findings);
            datasets.Remove(current);
            datasets.Add(next);
        }
        return [.. datasets];
    }

    private CivilizationalLibrary? ApplyLibrary(List<Selection> selected, List<ValidationIssue> findings)
    {
        var edit = selected.Find(s => s.Value is Achievement or ConstructivePattern);
        if (edit is null) return _authored.Library;
        var current = _authored.Library ?? new CivilizationalLibrary(1, [], [], []);
        var next = current with
        {
            Achievements = Overlay(current.Achievements, r => r.Id, selected),
            Patterns = Overlay(current.Patterns, r => r.Id, selected)
        };
        CheckSize(next, Math.Max(next.Achievements.Count, next.Patterns.Count), 64, CivilizationalLibrary.MaxBytes, edit, findings);
        return next;
    }

    private static void CheckSize(object dataset, int count, int maxCount, int maxBytes, Selection edit, List<ValidationIssue> findings)
    {
        if (count > maxCount || JsonSerializer.SerializeToUtf8Bytes(dataset, Json).Length > maxBytes)
            findings.Add(Issue(edit.Draft, "GOVDRAFT005", "Merged file exceeds its record or byte limit.", "structure"));
    }

    private WebsiteLocale[] ApplyTranslationEdits(IReadOnlyList<Selection> selected)
    {
        var edits = selected.Where(row => row.Value is TranslationEntry).ToLookup(row => row.Draft.Target.Locale, StringComparer.Ordinal);
        return _authored.WebsiteLocales.Select(locale =>
        {
            if (!edits.Contains(locale.Locale)) return locale;
            var strings = new Dictionary<string, string>(locale.Strings, StringComparer.Ordinal);
            foreach (var edit in edits[locale.Locale]) strings[edit.Draft.Target.RecordId] = ((TranslationEntry)edit.Value).Value;
            return locale with { Strings = strings };
        }).ToArray();
    }

    private HistoricalDataset[] ApplyPeriodEdits(IReadOnlyList<Selection> selected)
    {
        var edits = selected.Where(row => row.Value is HistoricalPeriod).ToLookup(row => row.Draft.Target.Country!, StringComparer.Ordinal);
        return _authored.HistoricalDatasets.Select(row => row.CountryId).Concat(edits.Select(group => group.Key))
            .Distinct(StringComparer.Ordinal).Select(country =>
            {
                var history = _authored.FindHistoricalDataset(country) ?? new HistoricalDataset { CountryId = country };
                return edits.Contains(country) ? history with { Periods = Overlay(history.Periods, row => row.Id, edits[country]) } : history;
            }).ToArray();
    }

    private static T[] Overlay<T, TKey>(IReadOnlyList<T> authored, Func<T, TKey> key, IEnumerable<Selection> selected) where TKey : notnull
    {
        var edits = selected.Select(row => row.Value).OfType<T>().ToArray();
        if (edits.Length == 0) return [.. authored];
        var keys = authored.Select(key).ToHashSet();
        var replacements = edits.ToDictionary(key);
        return [.. authored.Select(row => replacements.GetValueOrDefault(key(row), row)),
            .. edits.Where(row => !keys.Contains(key(row)))];
    }

    private static string OnlyString(JsonElement record, string name)
    {
        if (record.EnumerateObject().Count() == 1 && record.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String)
            return value.GetString()!;
        throw RecordError("GOVDRAFT001", $"Supply a record containing only the string property '{name}'.", "structure", name);
    }

    private static (string Kind, string Scope, string Id) Key(DraftTarget target) => target.Kind switch
    {
        "standard" or "constitutional-period" => (target.Kind, target.Country!, target.RecordId.ToUpperInvariant()),
        "translation" => (target.Kind, target.Locale!, target.RecordId),
        _ => (target.Kind, "", target.RecordId.ToUpperInvariant())
    };

    private static bool IdsEqual(string left, string right) => left.Equals(right, StringComparison.OrdinalIgnoreCase);
    private static string DraftPath(DraftContent draft) => $"draft/{draft.DraftId}";
    private static ValidationIssue Issue(DraftContent draft, string code, string message, string check, string? field = null,
        string severity = "ERROR") => new(severity, code, message, DraftPath(draft))
        { Check = check, Field = field, RecordId = draft.Target.RecordId };

    private static DraftRecordException RecordError(string code, string message, string check, string? field = null) =>
        new(code, message, check, field);

    private sealed class DraftRecordException(string code, string message, string check, string? field) : Exception(message)
    {
        public string Code { get; } = code;
        public string Check { get; } = check;
        public string? Field { get; } = field;
    }

    private sealed record Selection(DraftContent Draft, object Value, object? Previous, string? AuthoredPath);
    private sealed record TranslationEntry(string Value);
}
