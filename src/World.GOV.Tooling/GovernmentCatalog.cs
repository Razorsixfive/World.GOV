using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public sealed class GovernmentCatalog
{
    private const string PatternSchema = "administrative-pattern-v1.schema.json";
    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    internal static GovernmentCatalog ScheduleCatalog(string root, ScheduleSession session)
    {
        var catalog = Load(root);
        catalog.ThrowIfInvalid();
        CounterReviews.RestoreLegacyRegistration(catalog);
        catalog.Configuration = catalog.Configuration with
        {
            CounterPolicy = null, MonthlyCounterReviews = null, Enabled = false, ScheduledOperations = false, GitHubWrites = false,
            WebsitePublication = false, RepositoryObservations = false
        };
        session.Register(catalog);
        catalog.Validate(ContentCatalog.Load(root), session.Operations);
        catalog.ThrowIfInvalid();
        return catalog;
    }

    internal PermitReview? Permit { get; private set; }

    internal ServiceReview? Service { get; private set; }

    public static GovernmentCatalog LoadServiceV1(string root, string input, params string[] paused)
    {
        var catalog = PrivateCatalog(root);
        catalog.Service = new ServiceReview(input, paused);
        catalog.Service.Register(catalog);
        catalog.Validate(ContentCatalog.Load(root), catalog.CreateOperations());
        catalog.ThrowIfInvalid();
        catalog.Service.CheckPrefixes(catalog);
        return catalog;
    }

    private static GovernmentCatalog PrivateCatalog(string root)
    {
        var catalog = Load(root);
        catalog.ThrowIfInvalid();
        CounterReviews.RestoreLegacyRegistration(catalog);
        var config = catalog.Configuration;
        catalog.Configuration = config with
        {
            CounterPolicy = null, MonthlyCounterReviews = null, Enabled = false, ScheduledOperations = false, RepositoryObservations = false,
            GitHubWrites = false, WebsitePublication = false,
            Limits = config.Limits with { OperationsPerRun = 1 }
        };
        return catalog;
    }

    public static GovernmentCatalog LoadPermitV1(string root, string request)
    {
        var catalog = PrivateCatalog(root);
        catalog.Permit = new PermitReview(request);
        catalog.Permit.Register(catalog);
        catalog.Validate(ContentCatalog.Load(root), catalog.CreateOperations());
        catalog.ThrowIfInvalid();
        return catalog;
    }

    internal bool CounterEnabled { get; set; }
    internal OperationRegistry CreateOperations() => new(Permit?.Operations ?? Service?.Operations ??
        (CounterEnabled ? CounterReviews.Operations : null));

    public bool Available { get; private set; }
    public string RepositoryRoot { get; private set; } = "";
    public GovernmentConfiguration Configuration { get; private set; } = new();
    public List<AgencyManifest> Agencies { get; } = [];
    public List<AdministrativePattern> Patterns { get; } = [];
    public List<GovernmentScenario> Scenarios { get; } = [];
    public List<ConstitutionalScenario> ConstitutionalScenarios { get; } = [];
    internal Dictionary<string, IReadOnlyList<ConstitutionalTransition>> ConstitutionalTimelines { get; } = new(StringComparer.Ordinal);
    public List<string> Errors { get; } = [];
    public HashSet<string> HistoricalIncidentIds { get; } = new(StringComparer.Ordinal);

    public static GovernmentCatalog Load(string root, OperationRegistry? operations = null) =>
        Load(root, operations, null);

    public static GovernmentCatalog LoadForContent(ContentCatalog content) =>
        Load(content.RepositoryRoot, null, content);

    public static IReadOnlyList<AdministrativePattern> LoadPatterns(CatalogReadScope scope, List<ValidationIssue> issues)
    {
        var patterns = ReadScopedRecords<AdministrativePattern>(scope, issues, "patterns", "*.json", PatternSchema);
        foreach (var duplicate in patterns.GroupBy(pattern => pattern.Id, StringComparer.OrdinalIgnoreCase).Where(group => group.Count() > 1))
            issues.Add(new("ERROR", "GOVADMIN001", $"Duplicate pattern: {duplicate.Key}", "government/patterns")
                { Check = "duplicate", RecordId = duplicate.Key });
        return patterns;
    }

    internal static IReadOnlyList<T> ReadScopedRecords<T>(CatalogReadScope scope, List<ValidationIssue> issues,
        string folder, string pattern, string schemaName)
    {
        var records = new List<T>();
        var directory = Path.Combine(scope.Root, "government", folder);
        if (!scope.DirectoryExists(directory)) return records;
        var schema = new ContentSchema(Path.Combine(scope.Root, "schemas", schemaName), scope: scope);
        var directories = new Stack<string>();
        directories.Push(directory);
        var paths = new List<string>();
        while (directories.TryPop(out var current))
        {
            paths.AddRange(scope.Enumerate(current, pattern));
            foreach (var child in scope.Enumerate(current, "*", directories: true)) directories.Push(child);
        }
        foreach (var path in paths.Order(StringComparer.Ordinal))
        {
            try { records.Add(ReadRecord<T>(schema, path)); }
            catch (Exception error) when (error is JsonException or IOException or UnauthorizedAccessException)
            {
                issues.Add(new("ERROR", "GOVADMIN001", error is JsonException ? error.Message : "The government content file could not be read.",
                    Path.GetRelativePath(scope.Root, path).Replace(Path.DirectorySeparatorChar, '/'))
                {
                    Check = error is JsonException ? "structure" : "workspace",
                    Field = (error as JsonException)?.Path
                });
            }
        }
        return records;
    }

    private static T ReadRecord<T>(ContentSchema schema, string path) => schema.Read<T>(path, JsonOptions);

    internal static IEnumerable<ValidationIssue> ValidatePatternLinks(ContentCatalog content,
        IReadOnlyList<AdministrativePattern> patterns, IReadOnlySet<string> agencyIds,
        IReadOnlyList<GovernmentScenario> scenarios, IReadOnlyList<ConstitutionalScenario> constitutionalScenarios,
        CancellationToken token = default)
    {
        var byId = patterns.ToLookup(pattern => pattern.Id, StringComparer.Ordinal);
        foreach (var pattern in patterns)
        {
            token.ThrowIfCancellationRequested();
            foreach (var incident in pattern.HistoricalIncidents)
                if (content.FindById(incident) is not { } entry || entry.Id != incident || entry.Satire?.AdministrativePatterns.Contains(pattern.Id) != true)
                    yield return Issue(pattern.Id, $"historical inspiration must resolve and link back: {incident}.", "historicalIncidents");
            foreach (var scenario in pattern.Scenarios)
                if (!scenarios.Any(x => x.Id == scenario && x.Cases.Any(c => c.Patterns.Contains(pattern.Id))) &&
                    !constitutionalScenarios.Any(x => x.Id == scenario && x.Patterns.Contains(pattern.Id)))
                    yield return Issue(pattern.Id, $"unknown or unrelated scenario {scenario}.", "scenarios");
            foreach (var agency in pattern.Agencies)
                if (!agencyIds.Contains(agency))
                    yield return Issue(pattern.Id, $"unknown agency {agency}.", "agencies");
            foreach (var related in pattern.RelatedPatterns)
                if (!byId.Contains(related))
                    yield return Issue(pattern.Id, $"unknown pattern {related}.", "relatedPatterns");
        }
        foreach (var incident in content.Incidents)
        {
            token.ThrowIfCancellationRequested();
            foreach (var pattern in incident.Satire?.AdministrativePatterns ?? [])
                if (!byId[pattern].Any(x => x.HistoricalIncidents.Contains(incident.Id)))
                    yield return Issue(incident.Id, $"pattern inspiration must resolve and link back: {pattern}.", "satire.administrativePatterns", incident.SourcePath);
        }

        static ValidationIssue Issue(string id, string message, string field, string? path = null) =>
            new("ERROR", "GOVADMIN002", $"{id}: {message}", path) { Check = "reference", Field = field, RecordId = id };
    }

    internal static GovernmentCatalog LoadSimulation(ContentCatalog content, CatalogReadScope scope)
    {
        var catalog = Load(scope.Root, null, content, scope);
        catalog.ThrowIfInvalid();
        if (!catalog.Available) throw new InvalidDataException("Missing simulation catalog.");
        var config = catalog.Configuration;
        catalog.Configuration = config with
        {
            CounterPolicy = null, MonthlyCounterReviews = null, Enabled = false, ScheduledOperations = false, RepositoryObservations = false,
            GitHubWrites = false, WebsitePublication = false,
            Limits = config.Limits with { OperationsPerRun = 1 }
        };
        return catalog;
    }

    private static GovernmentCatalog Load(string root, OperationRegistry? operations, ContentCatalog? content,
        CatalogReadScope? scope = null)
    {
        var catalog = new GovernmentCatalog { RepositoryRoot = Path.GetFullPath(root) };
        var directory = Path.Combine(root, "government");
        if (!(scope?.DirectoryExists(directory) ?? Directory.Exists(directory))) return catalog; // Historical-only repositories remain supported.
        catalog.Available = true;
        T? Read<T>(string path, string schema)
        {
            try { return ReadRecord<T>(new ContentSchema(Path.Combine(root, "schemas", schema), scope: scope), path); }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
            { catalog.Errors.Add($"{Path.GetRelativePath(root, path)}: {ex.Message}"); return default; }
        }
        catalog.Configuration = Read<GovernmentConfiguration>(Path.Combine(directory, "government.json"), "government-v1.schema.json") ?? new();
        void ReadMany<T>(string folder, string pattern, string schema, List<T> target)
        {
            var path = Path.Combine(directory, folder);
            if (!(scope?.DirectoryExists(path) ?? Directory.Exists(path))) { catalog.Errors.Add($"Missing government/{folder} directory."); return; }
            if (scope is not null)
            {
                var issues = new List<ValidationIssue>();
                target.AddRange(ReadScopedRecords<T>(scope, issues, folder, pattern, schema));
                catalog.Errors.AddRange(issues.Select(i => i.Message));
                return;
            }
            foreach (var file in Directory.EnumerateFiles(path, pattern, SearchOption.AllDirectories).Order(StringComparer.Ordinal))
                if (Read<T>(file, schema) is T item) target.Add(item);
        }
        ReadMany("agencies", "agency.json", "agency-v1.schema.json", catalog.Agencies);
        ReadMany("patterns", "*.json", PatternSchema, catalog.Patterns);
        ReadMany("scenarios", "*.json", "government-scenario-v1.schema.json", catalog.Scenarios);
        var constitution = Path.Combine(directory, "constitution", "simulations");
        if (scope?.DirectoryExists(constitution) ?? Directory.Exists(constitution))
            ReadMany("constitution/simulations", "*.json", "constitutional-runtime-v1.schema.json", catalog.ConstitutionalScenarios);
        CounterReviews.Register(catalog);
        CounterPolicyReview.Validate(catalog);
        if (catalog.CounterEnabled && operations is not null)
            foreach (var operation in CounterReviews.Operations)
                if (!operations.Contains(operation.Id)) operations.Register(operation);
        catalog.Validate(content ?? ContentCatalog.Load(root), operations ?? catalog.CreateOperations());
        return catalog;
    }

    public void ThrowIfInvalid()
    {
        if (Errors.Count > 0) throw new InvalidOperationException("Government validation failed: " + string.Join("; ", Errors));
    }

    private void Validate(ContentCatalog content, OperationRegistry operations)
    {
        void Unique(IEnumerable<string> values, string kind)
        {
            foreach (var group in values.GroupBy(x => x, StringComparer.OrdinalIgnoreCase).Where(x => x.Count() > 1))
                Errors.Add($"Duplicate {kind}: {group.Key}");
        }
        Unique(Agencies.Select(x => x.Id), "agency");
        Unique(Patterns.Select(x => x.Id), "pattern");
        Unique(Scenarios.Select(x => x.Id).Concat(ConstitutionalScenarios.Select(x => x.Id)), "scenario");
        Unique(Scenarios.SelectMany(x => x.Cases).Select(x => x.Id).Concat(ConstitutionalScenarios.Select(x => x.CaseId)), "scenario case");
        var ids = Agencies.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
        if (Agencies.Any(a => a.IntelligenceDesks.Any(d => d.Country is not null)))
            Errors.AddRange(ContentValidator.Validate(content).Where(i => i.Severity == "ERROR")
                .Select(i => $"Country-scoped intelligence requires valid content: {i.Message}"));
        HistoricalIncidentIds.UnionWith(content.Incidents.Select(x => x.Id));
        var policies = content.Standards.Select(x => $"{x.Country}:{x.Id}").ToHashSet(StringComparer.Ordinal);
        foreach (var agency in Agencies)
        {
            if (agency.Parent != "EXECUTIVE" && !ids.Contains(agency.Parent)) Errors.Add($"{agency.Id}: unknown parent {agency.Parent}.");
            var ancestors = new HashSet<string>(StringComparer.Ordinal) { agency.Id };
            var parent = agency.Parent;
            while (parent != "EXECUTIVE" && Agencies.FirstOrDefault(x => x.Id == parent) is { } ancestor)
            {
                if (!ancestors.Add(parent)) { Errors.Add($"{agency.Id}: hierarchy cycle."); break; }
                parent = ancestor.Parent;
            }
            Unique(agency.Subscriptions.Select(x => $"{agency.Id}:{x.EventType}"), "subscription");
            Unique(agency.Schedules.Select(x => $"{agency.Id}:{x.Cadence}:{x.EventType}"), "schedule");
            Unique(agency.IntelligenceDesks.Select(d => d.Role), $"{agency.Id} desk role");
            foreach (var desk in agency.IntelligenceDesks)
                if (desk.Country is { } country && !content.Countries.Any(c => c.Id == country))
                    Errors.Add($"{agency.Id}: unregistered intelligence country {country}.");
            foreach (var schedule in agency.Schedules)
            {
                if (schedule.EventType == ConstitutionalRuntime.Operation)
                    Errors.Add($"{agency.Id}: constitutional simulations cannot be scheduled.");
                if (schedule.Scenario is { } scenario && !Scenarios.Any(s => s.Id == scenario && s.Cases.Count == 1 &&
                    s.Cases[0].Agency == agency.Id && s.Cases[0].EventType == schedule.EventType))
                    Errors.Add($"{agency.Id}: scheduled scenario must have one matching seed.");
                if (!agency.Subscriptions.Any(x => x.EventType == schedule.EventType)) Errors.Add($"{agency.Id}: scheduled event has no registered route.");
            }
            foreach (var route in agency.Subscriptions)
            {
                if ((route.Operation == ConstitutionalRuntime.Operation || route.EventType == ConstitutionalRuntime.Operation) &&
                    (agency.Id != ConstitutionalRuntime.Agency || route.Operation != ConstitutionalRuntime.Operation ||
                     route.EventType != ConstitutionalRuntime.Operation || route.NextAgency is not null) ||
                    route.NextEvent == ConstitutionalRuntime.Operation)
                    Errors.Add($"{agency.Id}: constitutional simulations require an isolated local route.");
                var role = InstitutionalOperations.RequiredRole(route.Operation);
                if (role is not null && !agency.IntelligenceDesks.Any(d => d.Role == role))
                    Errors.Add($"{agency.Id}: {route.Operation} requires a registered {role} desk.");
                if (route.NextDay && route.NextAgency is null) Errors.Add($"{agency.Id}: delayed route needs a recipient.");
                if (!operations.Contains(route.Operation)) Errors.Add($"{agency.Id}: unregistered operation {route.Operation}.");
                if ((route.NextAgency is null) != (route.NextEvent is null)) Errors.Add($"{agency.Id}: next agency and event must be supplied together.");
                if (route.NextAgency is { } next && !Agencies.Any(x => x.Id == next && x.Subscriptions.Any(y => y.EventType == route.NextEvent)))
                    Errors.Add($"{agency.Id}: next event has no registered recipient route.");
            }
            if (!GovernmentNarrative.IsValidTemplate(agency.ReportTemplate)) Errors.Add($"{agency.Id}: report template needs a decision and allowlisted placeholders.");
            Unique(agency.ReportVariants.Select(x => x.Id), $"{agency.Id} report variant");
            foreach (var variant in agency.ReportVariants)
            {
                if (!agency.Subscriptions.Any(x => x.Operation == variant.Operation)) Errors.Add($"{agency.Id}: variant references an unsubscribed operation.");
                if (!GovernmentNarrative.IsValidTemplate(variant.Body)) Errors.Add($"{agency.Id}: variant {variant.Id} needs a decision and allowlisted placeholders.");
            }
        }
        Unique(Agencies.SelectMany(a => a.IntelligenceDesks).Select(d => d.Id), "synthetic desk");
        foreach (var policy in Agencies.SelectMany(x => x.Policies).Concat(Patterns.SelectMany(x => x.Policies)))
            if (!policies.Contains(policy)) Errors.Add($"Unknown scoped policy {policy}.");
        Errors.AddRange(ValidatePatternLinks(content, Patterns, ids, Scenarios, ConstitutionalScenarios)
            .Select(issue => issue.Message));
        foreach (var item in Scenarios.SelectMany(x => x.Cases))
        {
            if (item.EventType == ConstitutionalRuntime.Operation || item.Origin == ConstitutionalRuntime.Origin)
                Errors.Add($"{item.Id}: constitutional simulations require a separate reviewed plan.");
            foreach (var pattern in item.Patterns)
                if (!Patterns.Any(x => x.Id == pattern)) Errors.Add($"{item.Id}: unknown scenario pattern.");
            foreach (var incident in item.HistoricalIncidents)
                if (!content.Incidents.Any(x => x.Id == incident)) Errors.Add($"{item.Id}: unknown historical inspiration.");
            if (item.Procurement is not null)
                try { ProcurementOperation.ValidatePlan(item.Procurement); }
                catch (InvalidOperationException ex) { Errors.Add($"{item.Id}: {ex.Message}"); }
            if (!Agencies.Any(x => x.Id == item.Agency && x.Subscriptions.Any(y => y.EventType == item.EventType)))
                Errors.Add($"{item.Id}: scenario event has no registered recipient route.");
        }
        foreach (var simulation in ConstitutionalScenarios)
        {
            if (!Agencies.Any(x => x.Id == ConstitutionalRuntime.Agency && x.Subscriptions.Any(r => r.Operation == ConstitutionalRuntime.Operation)))
                Errors.Add($"{simulation.Id}: missing local constitutional review route.");
            if (simulation.Patterns.Any(id => !Patterns.Any(p => p.Id == id)) ||
                simulation.HistoricalIncidents.Any(id => !HistoricalIncidentIds.Contains(id)))
                Errors.Add($"{simulation.Id}: invalid simulation reference.");
            try { ConstitutionalTimelines.TryAdd(simulation.CaseId, ConstitutionalRuntime.Replay(simulation)); }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException)
            { Errors.Add($"{simulation.Id}: {ex.Message}"); }
        }
    }
}
