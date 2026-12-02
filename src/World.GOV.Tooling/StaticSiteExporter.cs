using System.Text.Json;
using World.GOV.Core;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public static class StaticSiteExporter
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };
    private static readonly JsonSerializerOptions FixtureJsonOptions = new(JsonOptions) { NewLine = "\n" };

    public static string Export(
        ContentCatalog catalog,
        string? outputPath = null,
        string? buildStatus = null,
        string? governmentStatePath = null)
    {
        if (catalog.IsFixture)
            throw new InvalidOperationException("The standard export refuses synthetic fixture catalogs. Use the isolated content benchmark.");
        var validationIssues = ContentValidator.Validate(catalog);
        var errors = validationIssues.Where(issue => issue.Severity == "ERROR").ToArray();
        if (errors.Length > 0)
            throw new InvalidOperationException($"Export refused because {errors.Length} content validation error(s) were found.");

        var outputRoot = Path.GetFullPath(Path.Combine(catalog.RepositoryRoot, outputPath ?? "publish-data"));
        var repositoryRoot = Path.GetFullPath(catalog.RepositoryRoot).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!outputRoot.StartsWith(repositoryRoot, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Export output must stay inside the World.GOV repository.");

        var government = GovernmentCatalog.LoadForContent(catalog);
        government.ThrowIfInvalid();
        if (governmentStatePath is not null && !File.Exists(governmentStatePath))
            throw new FileNotFoundException("Requested government state does not exist.", governmentStatePath);
        var state = governmentStatePath is null ? new GovernmentState() :
            new GovernmentStateStore(governmentStatePath, Path.Combine(catalog.RepositoryRoot, "schemas", "government-state-v1.schema.json"), government).Load();
        return WriteExport(catalog, government, state, outputRoot, GetGeneratedAt(), buildStatus);
    }

    internal static string ExportFixture(ContentCatalog catalog, GovernmentCatalog government, GovernmentState state)
    {
        if (!catalog.IsFixture) throw new InvalidOperationException("Fixture marker required.");
        ContentFixture.RequirePlainDirectories(catalog.RepositoryRoot);
        var output = Path.Combine(catalog.RepositoryRoot, $"published-{Guid.NewGuid():N}");
        return WriteExport(catalog, government, state, output, ContentFixture.Epoch, null);
    }

    private static string WriteExport(ContentCatalog catalog, GovernmentCatalog government, GovernmentState state,
        string outputRoot, DateTimeOffset generatedAt, string? buildStatus)
    {
        var fixture = catalog.IsFixture;
        var json = fixture ? FixtureJsonOptions : JsonOptions;
        void Write(string relative, object value) => WriteJson(outputRoot, relative, value, json);
        var governmentFiles = government.Available ? GovernmentProjection.Create(government, state, generatedAt) : null;
        Directory.CreateDirectory(outputRoot);
        var countries = catalog.Countries.OrderBy(country => country.Id, StringComparer.Ordinal).ToArray();
        var histories = catalog.HistoricalDatasets.OrderBy(dataset => dataset.CountryId, StringComparer.Ordinal).ToArray();
        static string HistoryPath(HistoricalDataset dataset) => $"history/{dataset.CountryId}.json";
        var diagnostics = catalog.Incidents
            .SelectMany(incident => incident.CountryIds.Select(countryId => ToDiagnostic(incident, countryId)))
            .ToLookup(diagnostic => diagnostic.Country, StringComparer.OrdinalIgnoreCase);
        var buildReport = new BuildReport
        {
            BuildStatus = NormalizeBuildStatus(buildStatus),
            StatusSource = fixture ? "Synthetic fixture export" : string.Equals(Environment.GetEnvironmentVariable("GITHUB_ACTIONS"), "true", StringComparison.OrdinalIgnoreCase)
                ? "GitHub Actions build step"
                : string.IsNullOrWhiteSpace(buildStatus) ? "Local export; no build result supplied" : "Local CLI build-status option",
            GeneratedAt = generatedAt,
            Commit = fixture ? null : Environment.GetEnvironmentVariable("GITHUB_SHA"),
            Workflow = fixture ? null : Environment.GetEnvironmentVariable("GITHUB_WORKFLOW"),
            RegisteredDiagnostics = diagnostics.Sum(group => group.Count())
        };

        Write("manifest.json", new PublishManifest(
            1,
            generatedAt,
            countries.Select(country => country.Id).ToArray(),
            ["countries.json", "incidents", "timelines", "diagnostics", "standards", "sources/index.json", "build-report.json", "locales/index.json",
                .. government.Available ? new[] { "government/manifest.json" } : Array.Empty<string>(), .. histories.Select(HistoryPath)],
            fixture ? null : GetRepositoryUrl(),
            fixture ? null : Environment.GetEnvironmentVariable("GITHUB_REF_NAME")));
        Write("countries.json", countries);
        Write("locales/index.json", catalog.WebsiteLocales.OrderBy(locale => locale.Locale, StringComparer.Ordinal).ToArray());
        Write("sources/index.json", catalog.GetSourceRegistry());
        Write("standards/index.json", catalog.Standards
            .OrderBy(standard => standard.Id, StringComparer.Ordinal)
            .Select(standard => new StandardIndexEntry(
                standard.Id,
                standard.Country,
                standard.Title,
                $"standards/docs/{standard.Country}-{standard.Id}.md"))
            .ToArray());
        Write("build-report.json", buildReport);
        foreach (var history in histories) Write(HistoryPath(history), history);

        foreach (var standard in catalog.Standards)
        {
            var relative = $"standards/docs/{standard.Country}-{standard.Id}.md";
            var fullPath = Path.Combine(outputRoot, relative.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            File.WriteAllText(fullPath, standard.Content, new System.Text.UTF8Encoding(false));
        }

        foreach (var country in countries)
        {
            var countryIncidents = catalog.GetByCountry(country.Id)
                .OrderBy(incident => incident.Date)
                .ThenBy(incident => incident.Id, StringComparer.Ordinal)
                .ToArray();
            Write($"incidents/{country.Id}.json", countryIncidents);
            Write($"timelines/{country.Id}.json", VirtualHistoryBuilder.Create(countryIncidents)
                .Select(commit => commit with { Country = country.Id }).ToArray());
            Write($"diagnostics/{country.Id}.json", diagnostics[country.Id]
                .OrderBy(diagnostic => diagnostic.Id, StringComparer.Ordinal)
                .ToArray());
        }

        if (governmentFiles is not null)
        {
            // Remove obsolete generated details, including records whose release approval was revoked.
            // The whole site is uploaded only after export/build succeeds; no live deployment happens here.
            var governmentOutput = Path.Combine(outputRoot, "government");
            if (Directory.Exists(governmentOutput)) Directory.Delete(governmentOutput, recursive: true);
            foreach (var (relative, value) in governmentFiles) Write($"government/{relative}", value);
        }
        return outputRoot;
    }

    private static GovernmentDiagnostic ToDiagnostic(GovernmentIncident incident, string countryId) => new()
    {
        Id = incident.Satire.DiagnosticId,
        Country = countryId,
        Severity = incident.Satire.Severity,
        Message = incident.Satire.DiagnosticMessage,
        IncidentId = incident.Id,
        StandardId = incident.Satire.Standards.FirstOrDefault(),
        SourceLocation = incident.SourcePath,
        Acknowledged = incident.Satire.Acknowledged,
        IgnoredByPolicy = incident.Satire.IgnoredByPolicy
    };

    private static void WriteJson(string outputRoot, string relativePath, object value, JsonSerializerOptions json)
    {
        var fullPath = Path.Combine(outputRoot, relativePath.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        File.WriteAllText(fullPath, JsonSerializer.Serialize(value, json), new System.Text.UTF8Encoding(false));
    }

    private static DateTimeOffset GetGeneratedAt()
    {
        var sourceDateEpoch = Environment.GetEnvironmentVariable("SOURCE_DATE_EPOCH");
        if (long.TryParse(sourceDateEpoch, out var seconds))
            return DateTimeOffset.FromUnixTimeSeconds(seconds);
        return DateTimeOffset.UtcNow;
    }

    private static string NormalizeBuildStatus(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "Not reported";
        if (string.Equals(value, "succeeded", StringComparison.OrdinalIgnoreCase)) return "Succeeded";
        if (string.Equals(value, "failed", StringComparison.OrdinalIgnoreCase)) return "Failed";
        return "Not reported";
    }

    private static string? GetRepositoryUrl()
    {
        var repository = Environment.GetEnvironmentVariable("GITHUB_REPOSITORY");
        return string.IsNullOrWhiteSpace(repository) ? null : $"https://github.com/{repository.Trim('/')}";
    }
}
