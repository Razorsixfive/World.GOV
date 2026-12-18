using System.Text.Json;
using System.Text.RegularExpressions;
using World.GOV.Core;

namespace World.GOV.Tooling;

public sealed class ContentCatalog : IIncidentCatalog, IHistoricalTimeline
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly Dictionary<string, IReadOnlyList<GovernmentIncident>> _byCountry;
    private readonly Dictionary<string, CountryDefinition> _countriesById;
    private readonly Dictionary<string, GovernmentIncident> _incidentsById;
    private readonly Dictionary<string, SourceReference> _sourcesById;
    private readonly ILookup<string, GovernmentIncident> _incidentsBySource;
    private readonly ILookup<string, GovernmentIncident> _incomingRelations;
    private readonly ILookup<string, GovernmentIncident> _incidentsByPath;
    private readonly HashSet<string> _standardsByCountry;
    private readonly Dictionary<string, HistoricalDataset> _historyByCountry;
    private readonly IReadOnlyDictionary<string, string>? _incidentManifestOwners;

    private ContentCatalog(
        string repositoryRoot,
        IReadOnlyList<CountryDefinition> countries,
        IReadOnlyList<GovernmentIncident> incidents,
        IReadOnlyList<StandardDocument> standards,
        IReadOnlyList<SourceReference> sources,
        IReadOnlyList<WebsiteLocale> websiteLocales,
        IReadOnlyList<HistoricalDataset> historicalDatasets,
        IReadOnlyList<HistoricalRelationshipDataset> relationshipDatasets,
        IReadOnlyList<HistoricalPostmortemDataset> postmortemDatasets,
        FictionalRegister? register,
        CivilizationalLibrary? library,
        IReadOnlyList<ValidationIssue> loadIssues,
        bool? fixture,
        IReadOnlyDictionary<string, string>? incidentManifestOwners = null)
    {
        RepositoryRoot = repositoryRoot;
        Countries = countries;
        Incidents = incidents;
        Standards = standards;
        Sources = sources;
        WebsiteLocales = websiteLocales;
        HistoricalDatasets = historicalDatasets;
        RelationshipDatasets = relationshipDatasets;
        PostmortemDatasets = postmortemDatasets;
        Register = register;
        Library = library;
        LoadIssues = loadIssues;
        LoadErrors = loadIssues.Select(issue => issue.Message).ToArray();
        _fixture = fixture;
        _incidentManifestOwners = incidentManifestOwners;
        // Keep the first authored row for lookup. Validation still reports duplicate records.
        _countriesById = FirstByKey(countries, item => item.Id);
        _incidentsById = FirstByKey(incidents, item => item.Id);
        _sourcesById = FirstByKey(sources, item => item.Id);
        _historyByCountry = FirstByKey(historicalDatasets, item => item.CountryId);
        _standardsByCountry = standards.Select(item => $"{item.Country}:{item.Id}").ToHashSet(StringComparer.OrdinalIgnoreCase);
        _incidentsBySource = incidents.SelectMany(item => item.Historical.Sources.Select(id => (id, item)))
            .ToLookup(pair => pair.id, pair => pair.item, StringComparer.OrdinalIgnoreCase);
        _incomingRelations = incidents.SelectMany(item => item.Relations.Select(relation => (relation.IncidentId, item)))
            .ToLookup(pair => pair.IncidentId, pair => pair.item, StringComparer.OrdinalIgnoreCase);
        _incidentsByPath = incidents.ToLookup(item => item.SourcePath ?? "", StringComparer.OrdinalIgnoreCase);
        _byCountry = incidents
            .SelectMany(incident => incident.CountryIds.Select(countryId => new { CountryId = countryId, Incident = incident }))
            .GroupBy(item => item.CountryId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<GovernmentIncident>)group.Select(item => item.Incident).DistinctBy(item => item.Id).ToArray(), StringComparer.OrdinalIgnoreCase);
    }

    internal string Profile { get; set; } = "reference";
    internal string? SelectionDigest { get; set; }
    internal int ExternalSources { get; private set; }
    internal int ExternalIncidents { get; private set; }
    internal string? ExternalVersion { get; set; }
    internal string[] SelectedPacks { get; set; } = [];

    public string RepositoryRoot { get; }
    public IReadOnlyList<CountryDefinition> Countries { get; }
    public IReadOnlyList<GovernmentIncident> Incidents { get; }
    public IReadOnlyList<StandardDocument> Standards { get; }
    public IReadOnlyList<SourceReference> Sources { get; }
    public IReadOnlyList<WebsiteLocale> WebsiteLocales { get; }
    public IReadOnlyList<HistoricalDataset> HistoricalDatasets { get; }
    public IReadOnlyList<HistoricalRelationshipDataset> RelationshipDatasets { get; }
    public CivilizationalLibrary? Library { get; }
    public FictionalRegister? Register { get; }
    public IReadOnlyList<HistoricalPostmortemDataset> PostmortemDatasets { get; }
    public IReadOnlyList<string> LoadErrors { get; }
    public IReadOnlyList<ValidationIssue> LoadIssues { get; }
    private readonly bool? _fixture;
    public bool IsFixture => _fixture ?? File.Exists(Path.Combine(RepositoryRoot, ContentFixture.MarkerFile));

    private static Dictionary<string, T> FirstByKey<T>(IEnumerable<T> rows, Func<T, string> key) =>
        rows.DistinctBy(key, StringComparer.OrdinalIgnoreCase).ToDictionary(key, StringComparer.OrdinalIgnoreCase);

    public static string FindRepositoryRoot(string? startDirectory = null)
    {
        foreach (var start in new[] { startDirectory, Environment.CurrentDirectory, AppContext.BaseDirectory })
        {
            if (string.IsNullOrWhiteSpace(start)) continue;

            DirectoryInfo? current = new(Path.GetFullPath(start));
            while (current is not null)
            {
                if (Directory.Exists(Path.Combine(current.FullName, "countries")) &&
                    File.Exists(Path.Combine(current.FullName, "World.GOV.sln")))
                {
                    return current.FullName;
                }
                current = current.Parent;
            }
        }

        throw new DirectoryNotFoundException("Could not find the World.GOV repository root. Pass --root <path>.");
    }

    public static ContentCatalog Load(string repositoryRoot) => Load(repositoryRoot, false, out _);

    public static ContentCatalog Load(CatalogReadScope scope) => Load(scope.Root, false, out _, scope);

    public static ContentCatalog LoadSelection(string repositoryRoot, string contentRoot, string sha256,
        CancellationToken token = default)
    {
        string? version = null;
        var catalog = ValidateSelection(EditorialSelection.Open(repositoryRoot, contentRoot, sha256, token,
            selectedVersion: value => version = value));
        catalog.Profile = "external";
        catalog.SelectionDigest = sha256.ToLowerInvariant();
        catalog.ExternalVersion = version;
        return catalog;
    }

    internal static ContentCatalog ValidateSelection(CatalogReadScope scope)
    {
        var token = scope.CancellationToken;
        var catalog = Load(scope);
        if (scope.SelectedFiles is { } files)
        {
            catalog.ExternalSources = catalog.Sources.Count(s => s.CountryId == "DE") + scope.AddedDanishSources;
            catalog.ExternalIncidents = catalog.Incidents.Count(i => i.SourcePath is { } path &&
                files.ContainsKey(Path.GetFullPath(path, scope.Root)));
        }
        if (catalog.IsFixture || catalog.Countries.Count(c => c.Id == "DE" && c.Slug == "germany") != 1)
            throw new InvalidDataException("Expected one external DE in the reviewed engine catalog.");
        var error = ContentValidator.Validate(catalog, cancellationToken: token)
            .Concat(ContentValidator.ValidateGeography(catalog)).FirstOrDefault(issue => issue.Severity == "ERROR");
        if (error is not null)
            throw new InvalidDataException($"External DE with engine references: {error.Code} {error.Message}");
        GovernmentCatalog.LoadForContent(catalog).ThrowIfInvalid();
        return catalog;
    }

    internal static ContentCatalog LoadMeasured(string repositoryRoot, out ContentLoadTimings timings) =>
        Load(repositoryRoot, true, out timings);

    private static ContentCatalog Load(string repositoryRoot, bool measure, out ContentLoadTimings timings, CatalogReadScope? scope = null)
    {
        var root = Path.GetFullPath(repositoryRoot);
        var countriesRoot = Path.Combine(root, "countries");
        if (!(scope?.DirectoryExists(countriesRoot) ?? Directory.Exists(countriesRoot)))
            throw new DirectoryNotFoundException($"Country data directory was not found: {countriesRoot}");

        var countries = new List<CountryDefinition>();
        var incidents = new List<GovernmentIncident>();
        var standards = new List<StandardDocument>();
        var sources = new List<SourceReference>();
        var historicalDatasets = new List<HistoricalDataset>();
        var relationshipDatasets = new List<HistoricalRelationshipDataset>();
        var postmortemDatasets = new List<HistoricalPostmortemDataset>();
        var incidentManifestOwners = new Dictionary<string, string>(StringComparer.Ordinal);
        var errors = new List<ValidationIssue>();
        bool FileExists(string path) => scope?.FileExists(path) ?? File.Exists(path);
        void Report(string check, string path, string message, string? id = null, string? field = null) =>
            errors.Add(new("ERROR", "GOVDATA001", message, ToRepoPath(root, path))
                { Check = check, RecordId = id, Field = field });
        void ReadFailed(string path, Exception error, string? id = null)
        {
            var detail = scope is null || error is JsonException ? error.Message : "The file could not be read.";
            Report(error is JsonException ? "structure" : "workspace", path,
                $"Could not read {ToRepoPath(root, path)}: {detail}", id, (error as JsonException)?.Path);
        }
        // Old snapshots need neither the new file nor a different lock.
        var incidentSchema = new ContentSchema(Path.Combine(root, "schemas", "incident-v1.schema.json"), measure, scope);
        ContentSchema? independent = null;
        ContentSchema SelectIncident(JsonElement row) => IsIndependent(row)
            ? independent ??= new ContentSchema(Path.Combine(root, "schemas", "incident-v2.schema.json"), measure, scope)
            : incidentSchema;
        var countrySchema = new ContentSchema(Path.Combine(root, "schemas", "country-v1.schema.json"), measure, scope);
        var sourceSchema = new ContentSchema(Path.Combine(root, "schemas", "source-registry-v1.schema.json"), measure, scope);
        ContentSchema? historySchema = null;
        ContentSchema? relationshipSchema = null;
        ContentSchema? postmortemSchema = null;

        var directories = scope?.Enumerate(countriesRoot, "*", directories: true) ?? Directory.EnumerateDirectories(countriesRoot);
        foreach (var directory in directories.OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
        {
            var manifestPath = Path.Combine(directory, "country.json");
            if (!FileExists(manifestPath))
            {
                Report("workspace", manifestPath, $"Missing country manifest: {ToRepoPath(root, manifestPath)}");
                continue;
            }

            CountryDefinition? country;
            try
            {
                country = countrySchema.Read<CountryDefinition>(manifestPath, JsonOptions);
                if (country is null) throw new JsonException("Manifest contained no object.");
                countries.Add(country);
            }
            catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
            {
                ReadFailed(manifestPath, exception);
                continue;
            }

            var sourceRegistryPath = Path.Combine(directory, "sources.json");
            if (!FileExists(sourceRegistryPath))
            {
                Report("workspace", sourceRegistryPath, $"Missing source registry: {ToRepoPath(root, sourceRegistryPath)}", country.Id);
            }
            else
            {
                try
                {
                    var registry = sourceSchema.Read<SourceRegistryFile>(sourceRegistryPath, JsonOptions);
                    if (registry.SchemaVersion != 1)
                        throw new JsonException($"Unsupported source registry schemaVersion {registry.SchemaVersion}.");
                    sources.AddRange(registry.Sources.Select(source => source with { CountryId = country.Id }));
                }
                catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
                {
                    ReadFailed(sourceRegistryPath, exception, country.Id);
                }
            }

            var historyPath = Path.Combine(directory, "history.json");
            if (FileExists(historyPath))
            {
                try
                {
                    historySchema ??= new ContentSchema(Path.Combine(root, "schemas", "historical-periods-v1.schema.json"), measure, scope);
                    var history = historySchema.Read<HistoricalDataset>(historyPath, JsonOptions);
                    if (history.CountryId != country.Id)
                        throw new JsonException($"History countryId {history.CountryId} must match its manifest country {country.Id}.");
                    historicalDatasets.Add(history);
                }
                catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
                {
                    ReadFailed(historyPath, exception, country.Id);
                }
            }

            var relationshipPath = Path.Combine(directory, "relationships.json");
            if (FileExists(relationshipPath))
            {
                try
                {
                    if (scope is null && new FileInfo(relationshipPath).Length > PublishedHistoricalAdjacency.MaxBytes)
                        throw new JsonException("Historical relationships exceed the 1 MiB authored file limit.");
                    relationshipSchema ??= new ContentSchema(Path.Combine(root, "schemas", "historical-relationships-v1.schema.json"), measure, scope);
                    var relationships = relationshipSchema.Read<HistoricalRelationshipDataset>(relationshipPath, JsonOptions);
                    if (relationships.CountryId != country.Id)
                        throw new JsonException($"Relationship countryId {relationships.CountryId} must match its manifest country {country.Id}.");
                    relationshipDatasets.Add(relationships);
                }
                catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
                {
                    ReadFailed(relationshipPath, exception, country.Id);
                }
            }

            var postmortemPath = Path.Combine(directory, "postmortems.json");
            if (FileExists(postmortemPath))
            {
                try
                {
                    if (scope is null && new FileInfo(postmortemPath).Length > PublishedPostmortem.MaxBytes * 4)
                        throw new JsonException("Historical postmortems exceed the 1 MiB authored file limit.");
                    postmortemSchema ??= new ContentSchema(Path.Combine(root, "schemas", "historical-postmortems-v1.schema.json"), measure, scope);
                    var postmortems = postmortemSchema.Read<HistoricalPostmortemDataset>(postmortemPath, JsonOptions);
                    if (postmortems.CountryId != country.Id)
                        throw new JsonException($"Postmortem countryId {postmortems.CountryId} must match its manifest country {country.Id}.");
                    postmortemDatasets.Add(postmortems);
                }
                catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
                {
                    ReadFailed(postmortemPath, exception, country.Id);
                }
            }

            foreach (var relativePath in country.IncidentFiles)
            {
                scope?.CancellationToken.ThrowIfCancellationRequested();
                if (!TryResolveInside(root, directory, relativePath, scope is not null, out var incidentPath, out var pathError))
                {
                    Report("reference", manifestPath, $"{ToRepoPath(root, manifestPath)}: {pathError}", country.Id, "incidentFiles");
                    continue;
                }
                if (scope is not null && !string.Equals(Path.GetExtension(incidentPath), ".json", StringComparison.OrdinalIgnoreCase))
                {
                    Report("reference", manifestPath, "Incident files must use the .json extension.", country.Id, "incidentFiles");
                    continue;
                }
                try
                {
                    var incident = incidentSchema.ReadOptional<GovernmentIncident>(incidentPath, JsonOptions, SelectIncident);
                    if (incident is null)
                    {
                        Report("reference", manifestPath, $"Incident file listed in {ToRepoPath(root, manifestPath)} does not exist: {relativePath}", country.Id, "incidentFiles");
                        continue;
                    }
                    if (!incident.CountryIds.Contains(country.Id, StringComparer.OrdinalIgnoreCase))
                        throw new JsonException($"Incident countryIds do not include its manifest country {country.Id}.");
                    var sourcePath = ToRepoPath(root, incidentPath);
                    incidentManifestOwners?.TryAdd(sourcePath, country.Id);
                    if (incident.SchemaVersion == 2 && !incident.Id.StartsWith(country.Id + "-", StringComparison.Ordinal))
                        throw new JsonException("Independent history must belong to its ID country.");
                    incidents.Add(incident with
                    {
                        SourcePath = sourcePath,
                        Interpretations = incident.Interpretations?.OrderBy(i => i.Id, StringComparer.Ordinal).ToArray()
                    });
                }
                catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
                {
                    ReadFailed(incidentPath, exception);
                }
            }

            foreach (var relativePath in country.StandardFiles)
            {
                scope?.CancellationToken.ThrowIfCancellationRequested();
                if (!TryResolveInside(root, directory, relativePath, scope is not null, out var standardPath, out var pathError))
                {
                    Report("reference", manifestPath, $"{ToRepoPath(root, manifestPath)}: {pathError}", country.Id, "standardFiles");
                    continue;
                }
                if (scope is not null && !string.Equals(Path.GetExtension(standardPath), ".md", StringComparison.OrdinalIgnoreCase))
                {
                    Report("reference", manifestPath, "Standard files must use the .md extension.", country.Id, "standardFiles");
                    continue;
                }
                if (!FileExists(standardPath))
                {
                    Report("reference", manifestPath, $"Standard file listed in {ToRepoPath(root, manifestPath)} does not exist: {relativePath}", country.Id, "standardFiles");
                    continue;
                }

                var content = scope?.ReadText(standardPath) ?? File.ReadAllText(standardPath);
                var standard = ParseStandard(country.Id, ToRepoPath(root, standardPath), content);
                if (standard is null)
                {
                    Report("structure", standardPath, $"Standard has no '# GOV-XXX: Title' heading: {ToRepoPath(root, standardPath)}");
                    continue;
                }
                standards.Add(standard);
            }
        }

        CivilizationalLibrary? library = null;
        ContentSchema? librarySchema = null;
        var libraryPath = Path.Combine(root, CivilizationalLibrary.Path);
        if (FileExists(libraryPath))
        {
            try
            {
                if (new FileInfo(libraryPath).Length > CivilizationalLibrary.MaxBytes)
                    throw new JsonException("Civilizational library exceeds 128 KiB.");
                librarySchema = new ContentSchema(Path.Combine(root, "schemas", "civilizational-library-v1.schema.json"), measure, scope);
                library = librarySchema.Read<CivilizationalLibrary>(libraryPath, JsonOptions);
                var contrasts = library.Patterns.SelectMany(p => p.AntiPatternIds).Distinct(StringComparer.Ordinal).ToArray();
                if (contrasts.Length > 0)
                {
                    var patterns = GovernmentCatalog.LoadPatterns(scope ?? new CatalogReadScope(root), errors);
                    foreach (var id in contrasts)
                        if (!patterns.Any(p => p.Id == id))
                            Report("reference", libraryPath, $"Unknown administrative pattern {id}.");
                }
            }
            catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
            {
                ReadFailed(libraryPath, exception);
            }
        }

        FictionalRegister? register = null;
        ContentSchema? registerSchema = null;
        var registerPath = Path.Combine(root, "government", FictionalRegister.Path);
        if (FileExists(registerPath))
        {
            try
            {
                if (scope is null && new FileInfo(registerPath).Length > FictionalRegister.MaxBytes)
                    throw new JsonException("Fictional register exceeds 128 KiB.");
                registerSchema = new ContentSchema(Path.Combine(root, "schemas", "fictional-register-v1.schema.json"), measure, scope);
                register = registerSchema.Read<FictionalRegister>(registerPath, JsonOptions);
                var patterns = GovernmentCatalog.LoadPatterns(scope ?? new CatalogReadScope(root), errors);
                foreach (var id in register.Vulnerabilities.SelectMany(v => v.PatternIds).Distinct(StringComparer.Ordinal))
                    if (!patterns.Any(p => p.Id == id))
                        Report("reference", registerPath, $"Unknown administrative pattern {id}.");
            }
            catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
            {
                ReadFailed(registerPath, exception);
            }
        }

        var websiteLocales = WebsiteTranslations.Load(root, errors, scope);
        var indexStart = measure ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
        var catalog = new ContentCatalog(root, countries, incidents, standards, sources, websiteLocales, historicalDatasets, relationshipDatasets, postmortemDatasets, register, library, errors,
            scope?.FileExists(Path.Combine(root, ContentFixture.MarkerFile)), incidentManifestOwners);
        timings = default;
        if (measure)
        {
            var schemas = new[] { countrySchema, incidentSchema, independent, sourceSchema, historySchema, relationshipSchema, postmortemSchema, registerSchema, librarySchema }.OfType<ContentSchema>();
            timings = new(schemas.Sum(schema => schema.FileReadTime.TotalMilliseconds),
                schemas.Sum(schema => schema.ParseTime.TotalMilliseconds), schemas.Sum(schema => schema.ValidationTime.TotalMilliseconds),
                schemas.Sum(schema => schema.DeserializeTime.TotalMilliseconds),
                System.Diagnostics.Stopwatch.GetElapsedTime(indexStart).TotalMilliseconds);
        }
        return catalog;
    }

    internal static bool IsIndependent(JsonElement row) =>
        row.ValueKind == JsonValueKind.Object && row.TryGetProperty("schemaVersion", out var version) &&
        version.ValueKind == JsonValueKind.Number && version.TryGetInt32(out var number) && number == 2;

    internal static StandardDocument? ParseStandard(string country, string path, string content)
    {
        var heading = Regex.Match(content, "(?m)^#\\s+(?<id>GOV-[A-Za-z0-9-]+):\\s*(?<title>.+)$");
        return heading.Success ? new(country, heading.Groups["id"].Value, heading.Groups["title"].Value.Trim(), path, content) : null;
    }

    internal ContentCatalog WithDrafts(IReadOnlyList<GovernmentIncident> incidents, IReadOnlyList<StandardDocument> standards,
        IReadOnlyList<SourceReference> sources, IReadOnlyList<WebsiteLocale> locales, IReadOnlyList<HistoricalDataset> history,
        IReadOnlyList<HistoricalRelationshipDataset>? relationships = null,
        IReadOnlyList<HistoricalPostmortemDataset>? reports = null, CivilizationalLibrary? library = null) =>
        new(RepositoryRoot, Countries, incidents, standards, sources, locales, history, relationships ?? RelationshipDatasets,
            reports ?? PostmortemDatasets, Register, library ?? Library, LoadIssues, IsFixture);

    internal string? IncidentManifestOwner(GovernmentIncident incident) =>
        incident.SourcePath is { } path ? _incidentManifestOwners?.GetValueOrDefault(path) : null;

    public IReadOnlyCollection<GovernmentIncident> GetByCountry(string countryId) =>
        _byCountry.TryGetValue(countryId, out var incidents) ? incidents : [];

    public GovernmentIncident? FindById(string incidentId) => _incidentsById.GetValueOrDefault(incidentId);

    public CountryDefinition? FindCountry(string countryId) => _countriesById.GetValueOrDefault(countryId);

    public HistoricalDataset? FindHistoricalDataset(string countryId) => _historyByCountry.GetValueOrDefault(countryId);

    internal bool HasStandard(string countryId, string standardId) => _standardsByCountry.Contains($"{countryId}:{standardId}");

    public IEnumerable<GovernmentIncident> GetIncomingRelations(string incidentId) =>
        _incomingRelations[incidentId].DistinctBy(incident => incident.Id, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<VirtualCommit> GetHistory(string countryId) =>
        VirtualHistoryBuilder.Create(GetByCountry(countryId));

    public IReadOnlyList<VirtualCommit> GetBlame(string entityId)
    {
        if (string.IsNullOrWhiteSpace(entityId)) return [];
        var incident = FindById(entityId);
        if (incident is null)
        {
            var byCountry = GetByCountry(entityId);
            if (byCountry.Count > 0) return VirtualHistoryBuilder.Create(byCountry);
            return _incidentsByPath[entityId]
                .SelectMany(item => new[] { item }.Concat(_incomingRelations[item.Id]))
                .DistinctBy(item => item.Id)
                .OrderBy(item => item.Date)
                .Where(item => item.Satire is not null)
                .Select(VirtualHistoryBuilder.Create)
                .ToArray();
        }

        var related = new[] { incident }.Concat(_incomingRelations[incident.Id])
            .Concat(incident.Relations.Select(relation => FindById(relation.IncidentId)).OfType<GovernmentIncident>())
            .DistinctBy(item => item.Id, StringComparer.OrdinalIgnoreCase);
        return VirtualHistoryBuilder.Create(related);
    }

    public SourceReference? FindSource(string sourceId) => _sourcesById.GetValueOrDefault(sourceId);

    public IEnumerable<GovernmentIncident> GetIncidentsBySource(string sourceId) => _incidentsBySource[sourceId]
        .DistinctBy(incident => incident.Id, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<PublishedSource> GetSourceRegistry() => Sources
        .Select(source => new PublishedSource
        {
            Id = source.Id,
            Country = source.CountryId,
            Title = source.Title,
            Url = source.Url,
            Publisher = source.Publisher,
            Language = source.Language,
            PublishedDate = source.PublishedDate,
            AccessedDate = source.AccessedDate,
            Notes = source.Notes,
            IncidentIds = GetIncidentsBySource(source.Id)
                .Select(incident => incident.Id).OrderBy(id => id, StringComparer.Ordinal).ToArray()
        })
        .OrderBy(source => source.Id, StringComparer.OrdinalIgnoreCase)
        .ToArray();

    private static bool TryResolveInside(string root, string countryDirectory, string relativePath, bool scoped,
        out string fullPath, out string error)
    {
        fullPath = string.Empty;
        error = string.Empty;
        var segments = relativePath.Split('/');
        if (Path.IsPathRooted(relativePath) || relativePath.Contains('\\') || segments.Contains("..") ||
            scoped && (relativePath.Contains(':') || relativePath.Any(char.IsControl) ||
                segments.Any(segment => segment.EndsWith(' ') || segment.EndsWith('.'))))
        {
            error = $"Path must be relative to its country folder: {relativePath}";
            return false;
        }

        var countryRoot = Path.GetFullPath(countryDirectory).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        try { fullPath = Path.GetFullPath(Path.Combine(countryDirectory, relativePath.Replace('/', Path.DirectorySeparatorChar))); }
        catch (ArgumentException) when (scoped)
        {
            error = "An authored path uses an invalid file name.";
            return false;
        }
        var comparison = scoped && !OperatingSystem.IsWindows() ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        if (!fullPath.StartsWith(countryRoot, comparison))
        {
            error = $"Path escapes its country folder: {relativePath}";
            return false;
        }
        if (!fullPath.StartsWith(Path.GetFullPath(root), comparison))
        {
            error = $"Path escapes the repository: {relativePath}";
            return false;
        }
        return true;
    }

    private static string ToRepoPath(string root, string path) =>
        Path.GetRelativePath(root, path).Replace(Path.DirectorySeparatorChar, '/');
}

internal readonly record struct ContentLoadTimings(double FileReadMs, double ParseMs, double SchemaMs, double DeserializeMs, double IndexMs);

public static class VirtualHistoryBuilder
{
    public static IReadOnlyList<VirtualCommit> Create(IEnumerable<GovernmentIncident> incidents) => incidents
        .Where(item => item.Satire is not null)
        .OrderBy(incident => incident.Date)
        .ThenBy(incident => incident.Id, StringComparer.Ordinal)
        .Select(Create)
        .ToArray();

    public static VirtualCommit Create(GovernmentIncident incident)
    {
        return new VirtualCommit
        {
            Hash = Id(incident),
            Country = incident.Country,
            IncidentId = incident.Id,
            Date = incident.Date.DisplayText,
            HistoricalDate = incident.Date,
            Message = incident.Satire?.CommitMessage ?? throw new InvalidOperationException("No combined virtual commit."),
            Label = VirtualCommit.SimulationLabel,
            SourcePath = incident.SourcePath,
            IntroducedInGitCommit = incident.IntroducedInGitCommit
        };
    }

    internal static string Id(GovernmentIncident incident)
    {
        var stableInput = $"{incident.Country}\n{incident.Id}\n{incident.Date.DisplayText}";
        var hashBytes = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(stableInput));
        return "SIM-" + Convert.ToHexStringLower(hashBytes.AsSpan(0, 5));
    }
}
