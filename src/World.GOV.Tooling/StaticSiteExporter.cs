using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Diagnostics;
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
    private static readonly JsonSerializerOptions CompactJsonOptions = new(JsonOptions) { WriteIndented = false };

    public static string Export(
        ContentCatalog catalog,
        string? outputPath = null,
        string? buildStatus = null,
        string? governmentStatePath = null, bool engineering = false) =>
        ExportCore(catalog, outputPath, buildStatus, governmentStatePath, engineering, null);

    public static byte[] ReadResearchPreview(string file)
    {
        var input = new FileInfo(file);
        var scope = new CatalogReadScope(input.DirectoryName ?? throw new InvalidDataException("Expected a file."));
        scope.RequirePrivateFile(input.FullName);
        if (input.Length is <= 0 or > ResearchPack.Limit)
            throw new InvalidDataException("Expected a bounded local research file.");
        using var stream = input.OpenRead();
        var buffer = new byte[ResearchPack.Limit + 1];
        var count = stream.ReadAtLeast(buffer, buffer.Length, false);
        ResearchPack.ReadPreview(buffer.AsSpan(0, count));
        return buffer[..count];
    }

    public static string PreviewResearch(ContentCatalog catalog, string file, string name) =>
        PreviewResearch(catalog, file, name, null);

    internal static string PreviewResearch(ContentCatalog catalog, string file, string name, ReviewedPack? editorial)
    {
        var output = PreviewOutput(catalog, name);
        var research = ReadResearchPreview(file);
        return ContentProfiles.StagePreview(catalog, output, default,
            stage => ExportCore(catalog, stage, null, null, true, research, editorial));
    }

    internal static string PreviewInventory(ContentCatalog catalog, string name, ReviewedPack? editorial,
        ReviewedPack identity, byte[] bytes) =>
        ExportReviewed(catalog, PreviewOutput(catalog, name), null, null, editorial, identity, bytes);

    private static string PreviewOutput(ContentCatalog catalog, string name)
    {
        if (name.Length is < 1 or > 40 || !name.All(c => char.IsAsciiLetterOrDigit(c) || c == '-'))
            throw new ArgumentException("Expected a short preview name.");
        var output = Path.Combine(catalog.RepositoryRoot, ".artifacts", "research-" + name);
        ContentFixture.RequirePlainDirectories(output);
        if (Path.Exists(output) || new DirectoryInfo(output).LinkTarget is not null)
            throw new IOException("Use a fresh preview name.");
        return output;
    }

    internal static string ExportReviewed(ContentCatalog catalog, string output, string? state, string? buildStatus,
        ReviewedPack? editorial, ReviewedPack? study, byte[]? research) =>
        ContentProfiles.StagePreview(catalog, output, default,
            stage => ExportCore(catalog, stage, buildStatus, state, true, research, editorial, study));

    private static string ExportCore(ContentCatalog catalog, string? outputPath, string? buildStatus,
        string? governmentStatePath, bool engineering, byte[]? research, ReviewedPack? editorial = null, ReviewedPack? study = null)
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
        if (engineering) ContentFixture.RequirePlainDirectories(outputRoot);
        return WriteExport(catalog, government, state, outputRoot, GetGeneratedAt(), buildStatus, engineering: engineering, research: research, editorial: editorial, study: study);
    }

    internal static string ExportFixture(ContentCatalog catalog, GovernmentCatalog government, GovernmentState state,
        string? buildStatus = null, Action<double, double>? measureIndexes = null)
    {
        if (!catalog.IsFixture) throw new InvalidOperationException("Fixture marker required.");
        ContentFixture.RequirePlainDirectories(catalog.RepositoryRoot);
        var output = Path.Combine(catalog.RepositoryRoot, $"published-{Guid.NewGuid():N}");
        return WriteExport(catalog, government, state, output, ContentFixture.Epoch, buildStatus, measureIndexes);
    }

    private static string WriteExport(ContentCatalog catalog, GovernmentCatalog government, GovernmentState state,
        string outputRoot, DateTimeOffset generatedAt, string? buildStatus, Action<double, double>? measureIndexes = null,
        bool engineering = false, byte[]? research = null, ReviewedPack? editorial = null, ReviewedPack? study = null)
    {
        var fixture = catalog.IsFixture;
        var dataset = study?.Discovery == null ? ResearchPack.Dataset : ResearchInventory.DatasetName;
        string[] researchFiles = [ResearchPack.Dataset, ResearchInventory.DatasetName];
        foreach (var file in researchFiles)
        foreach (var suffix in new[] { "", ".br", ".gz" })
            if (new FileInfo(Path.Combine(outputRoot, file + suffix)).LinkTarget is not null)
                throw new IOException("Linked research output.");
        var registry = TerritorialRegistry.Load(catalog);
        var json = fixture ? FixtureJsonOptions : JsonOptions;
        var register = catalog.Register is null ? null : JsonSerializer.SerializeToUtf8Bytes(catalog.Register, CompactJsonOptions);
        if (register?.Length > FictionalRegister.MaxBytes) throw new InvalidDataException("Fictional register exceeds 128 KiB.");
        var registerPath = Path.Combine(outputRoot, FictionalRegister.Path);
        ContentFixture.RequirePlainDirectories(outputRoot);
        if (File.Exists(registerPath) && File.GetAttributes(registerPath).HasFlag(FileAttributes.ReparsePoint))
            throw new IOException("Fictional register cannot be a link.");
        var library = catalog.Library is null ? null : JsonSerializer.SerializeToUtf8Bytes(catalog.Library, CompactJsonOptions);
        if (library?.Length > CivilizationalLibrary.MaxBytes) throw new InvalidDataException("Civilizational library exceeds 128 KiB.");
        var libraryPath = Path.Combine(outputRoot, CivilizationalLibrary.Path);
        if (new FileInfo(libraryPath).LinkTarget is not null) throw new IOException("Library cannot be a link.");
        var postmortems = HistoricalPostmortemPublication.Prepare(catalog, CompactJsonOptions);
        var postmortemDirectory = Path.Combine(outputRoot, "postmortems");
        HistoricalPostmortemPublication.CheckOutput(postmortemDirectory);
        using var publicationHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        void Write(string relative, object value) => WriteBytes(relative, JsonSerializer.SerializeToUtf8Bytes(value, json));
        void WriteCompact(string relative, object value) => WriteBytes(relative, JsonSerializer.SerializeToUtf8Bytes(value, CompactJsonOptions));
        void WriteBytes(string relative, byte[] bytes)
        {
            publicationHash.AppendData(Encoding.UTF8.GetBytes(relative + "\0"));
            publicationHash.AppendData(SHA256.HashData(bytes));
            WriteFile(outputRoot, relative, bytes);
        }
        var governmentFiles = government.Available ? GovernmentProjection.Create(government, state, generatedAt) : null;
        Directory.CreateDirectory(outputRoot);
        var countries = catalog.Countries.OrderBy(country => country.Id, StringComparer.Ordinal).ToArray();
        var histories = catalog.HistoricalDatasets.OrderBy(dataset => dataset.CountryId, StringComparer.Ordinal).ToArray();
        static string HistoryPath(HistoricalDataset dataset) => $"history/{dataset.CountryId}.json";
        var diagnostics = catalog.Incidents.Where(i => i.Satire is not null)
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

        var orderedIncidents = catalog.Incidents.OrderBy(incident => incident.Date).ThenBy(incident => incident.Id, StringComparer.Ordinal).ToArray();
        var graph = new HistoricalGraphIndex(catalog);
        var graphIndexPath = WriteHistoricalGraph(outputRoot, graph);
        var compiler = new HistoricalCompilerCatalog(catalog, graph, registry);
        var manifest = new PublishManifest(
            1,
            generatedAt,
            countries.Select(country => country.Id).ToArray(),
            ["countries.json", "incidents", "timelines", "diagnostics", "standards", "sources/index.json", "build-report.json", "locales/index.json",
                .. government.Available ? new[] { "government/manifest.json" } : Array.Empty<string>(), .. histories.Select(HistoryPath),
                "catalog/landing.json", "catalog/countries.json", "catalog/incidents.json", "catalog/timeline.json",
                "catalog/diagnostics.json", "catalog/evidence",
                graphIndexPath, HistoricalCompilerInput.Directory,
                .. library is null ? Array.Empty<string>() : new[] { CivilizationalLibrary.Path },
                .. register is null ? Array.Empty<string>() : new[] { FictionalRegister.Path },
                .. research is null ? Array.Empty<string>() : new[] { dataset },
                .. postmortems.Count == 0 ? Array.Empty<string>() : new[] { PublishedPostmortemIndex.Path },
                .. registry is null ? Array.Empty<string>() : new[] { PublishedTerritorialRegistry.DatasetPath, PublishedTerritorialRegistry.GeometryPath }],
            fixture ? null : GetRepositoryUrl(),
            fixture ? null : Environment.GetEnvironmentVariable("GITHUB_REF_NAME"))
        {
            Editorial = editorial, Research = study,
            IncidentLocales = orderedIncidents.SelectMany(item => item.Translations.Keys)
                .Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.Ordinal).ToArray()
        };
        publicationHash.AppendData(JsonSerializer.SerializeToUtf8Bytes(manifest, json));
        Write("countries.json", countries);
        foreach (var file in researchFiles)
        {
            if (research != null && dataset == file) WriteBytes(file, research);
            else File.Delete(Path.Combine(outputRoot, file));
            File.Delete(Path.Combine(outputRoot, file + ".br"));
            File.Delete(Path.Combine(outputRoot, file + ".gz"));
        }
        if (library is not null) WriteBytes(CivilizationalLibrary.Path, library);
        else if (File.Exists(libraryPath)) File.Delete(libraryPath);
        if (register is not null) WriteBytes(FictionalRegister.Path, register);
        else if (File.Exists(registerPath)) File.Delete(registerPath);
        foreach (var (path, bytes) in postmortems) WriteBytes(path, bytes);
        Write("locales/index.json", catalog.WebsiteLocales.OrderBy(locale => locale.Locale, StringComparer.Ordinal).ToArray());
        var sources = catalog.GetSourceRegistry();
        Write("sources/index.json", sources);
        var sourceById = sources.ToDictionary(source => source.Id, StringComparer.OrdinalIgnoreCase);
        var historyByCountry = histories.ToDictionary(history => history.CountryId, StringComparer.OrdinalIgnoreCase);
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
        WriteCompact("catalog/landing.json", PublishedLanding.Create(buildReport.BuildStatus, orderedIncidents, countries.Length, buildReport.RegisteredDiagnostics));
        WriteCompact("catalog/countries.json", countries.Select(country => PublishedCountry.From(country, catalog.GetByCountry(country.Id).Count)).ToArray());
        var indexStart = measureIndexes is null ? 0 : Stopwatch.GetTimestamp();
        var searchIndex = orderedIncidents.Select(incident => PublishedIncidentRow.From(incident, searchable: true)).ToArray();
        var searchMs = measureIndexes is null ? 0 : Stopwatch.GetElapsedTime(indexStart).TotalMilliseconds;
        WriteCompact("catalog/incidents.json", searchIndex);
        indexStart = measureIndexes is null ? 0 : Stopwatch.GetTimestamp();
        var timelineIndex = orderedIncidents.Select(incident =>
            PublishedTimelineEntry.From(incident, incident.Satire is null ? null : VirtualHistoryBuilder.Create(incident))).ToArray();
        measureIndexes?.Invoke(searchMs, Stopwatch.GetElapsedTime(indexStart).TotalMilliseconds);
        WriteCompact("catalog/timeline.json", timelineIndex);
        WriteCompact("catalog/diagnostics.json", PublishedDiagnostics.Create(countries.SelectMany(country => diagnostics[country.Id]), catalog.FindById));
        if (registry is not null)
        {
            WriteBytes(PublishedTerritorialRegistry.DatasetPath, registry.Index);
            WriteBytes(PublishedTerritorialRegistry.GeometryPath, registry.Geometry);
        }

        foreach (var standard in catalog.Standards.OrderBy(standard => standard.Id, StringComparer.Ordinal)
                     .ThenBy(standard => standard.Country, StringComparer.Ordinal))
        {
            var relative = $"standards/docs/{standard.Country}-{standard.Id}.md";
            WriteBytes(relative, Encoding.UTF8.GetBytes(standard.Content));
        }

        foreach (var country in countries)
        {
            WriteBytes(HistoricalCompilerInput.Path(country.Id), compiler.Prepare(country.Id).Bytes);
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
            var sourceIds = countryIncidents.SelectMany(incident => incident.Historical.Sources);
            if (historyByCountry.TryGetValue(country.Id, out var history))
                sourceIds = sourceIds.Concat(history.Periods.SelectMany(period => period.Evidence.Sources
                        .Concat(period.Institutions.Concat(period.Leadership).SelectMany(claim => claim.Evidence.Sources))))
                    .Concat(history.Transitions.SelectMany(transition => transition.Evidence.Sources));
            WriteCompact($"catalog/evidence/{country.Id}.json", sourceIds.Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(id => PublishedSourceExcerpt.From(sourceById[id])).OrderBy(source => source.Id, StringComparer.Ordinal).ToArray());
        }

        if (governmentFiles is not null)
        {
            // Remove obsolete generated details, including records whose release approval was revoked.
            // The whole site is uploaded only after export/build succeeds; no live deployment happens here.
            var governmentOutput = Path.Combine(outputRoot, "government");
            if (Directory.Exists(governmentOutput)) Directory.Delete(governmentOutput, recursive: true);
            foreach (var (relative, value) in governmentFiles.OrderBy(file => file.Key, StringComparer.Ordinal)) Write($"government/{relative}", value);
        }
        var publicationId = Convert.ToHexStringLower(publicationHash.GetHashAndReset());
        var apiDigest = HistoryApi.Write(outputRoot, catalog, publicationId);
        WriteFile(outputRoot, "manifest.json", JsonSerializer.SerializeToUtf8Bytes(manifest with
        { PublicationId = publicationId, ApiV1Sha256 = apiDigest }, json));
        _ = HistoryApi.Read(outputRoot) ?? throw new InvalidDataException("Missing history API.");
        HistoricalPostmortemPublication.RemoveObsolete(postmortemDirectory, postmortems);
        var graphDirectory = Path.Combine(outputRoot, PublishedHistoricalGraph.Directory);
        var activeGraph = Path.GetFullPath(Path.Combine(outputRoot, Path.GetDirectoryName(graphIndexPath)!));
        foreach (var directory in Directory.EnumerateDirectories(graphDirectory))
            if (!string.Equals(Path.GetFullPath(directory), activeGraph, StringComparison.Ordinal))
                Directory.Delete(directory, recursive: true);
        if (engineering)
        {
            StudioPublication.Write(catalog, publicationId, outputRoot, CompactJsonOptions);
            // Use the validated, resolved catalog once. Never scan siblings, proposals or state.
            var incidents = catalog.Incidents.DistinctBy(i => i.Id).ToArray();
            var summary = new
            {
                format = 1, publicationId, catalog.Profile, catalog.SelectionDigest, catalog.ExternalVersion,
                catalog.ExternalIncidents, catalog.ExternalSources,
                packs = catalog.SelectedPacks, countries = catalog.Countries.Count, incidents = incidents.Length,
                sources = catalog.Sources.DistinctBy(s => s.Id).Count(),
                relationships = graph.EdgeCount,
                translations = incidents.Sum(i => i.Translations.Count),
                satire = incidents.Count(i => i.HasSatire), developer = incidents.Count(i => i.HasDeveloperView),
                schemas = incidents.Select(i => i.SchemaVersion).Distinct().Order().ToArray()
            };
            var target = Path.Combine(outputRoot, "engineering-content.json");
            var temporary = target + "." + Guid.NewGuid().ToString("N");
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write))
                JsonSerializer.Serialize(stream, summary, CompactJsonOptions);
            File.Move(temporary, target, true);
        }
        return outputRoot;
    }

    private static string WriteHistoricalGraph(string outputRoot, HistoricalGraphIndex graph)
    {
        var directory = Path.Combine(outputRoot, PublishedHistoricalGraph.Directory);
        ContentFixture.RequirePlainDirectories(directory);
        var staging = Path.Combine(outputRoot, $".graph-pending-{Guid.NewGuid():N}");
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        void Write(string relative, object value, int maxBytes)
        {
            var bytes = JsonSerializer.SerializeToUtf8Bytes(value, CompactJsonOptions);
            if (bytes.Length > maxBytes)
                throw new InvalidDataException($"Historical graph partition {relative} exceeds its byte budget.");
            hash.AppendData(Encoding.UTF8.GetBytes(relative + "\0"));
            hash.AppendData(SHA256.HashData(bytes));
            WriteFile(staging, relative, bytes);
        }

        try
        {
            var buckets = graph.Members.GroupBy(member => PublishedHistoricalGraph.Bucket(member.Node.Reference))
                .OrderBy(bucket => bucket.Key, StringComparer.Ordinal).ToArray();
            Write("index.json", new PublishedHistoricalGraph(1, buckets.Select(bucket => bucket.Key).ToArray()),
                PublishedHistoricalGraph.IndexMaxBytes);
            foreach (var bucket in buckets)
            {
                Write(PublishedHistoricalGraph.BucketPath(bucket.Key), bucket.ToArray(), PublishedHistoricalGraph.BucketMaxBytes);
                foreach (var (node, pages) in bucket)
                    for (var page = 1; page <= pages; page++)
                        Write(PublishedHistoricalAdjacency.Path(node.Reference, page), graph.Read(node.Reference, page)!,
                            PublishedHistoricalAdjacency.MaxBytes);
            }
            var generation = Convert.ToHexStringLower(hash.GetHashAndReset());
            Directory.CreateDirectory(directory);
            var destination = Path.Combine(directory, generation);
            ContentFixture.RequirePlainDirectories(destination);
            // A repeat export can be serving this exact generation. Never unlink a valid
            // graph just to replace it, and never trust the directory name alone.
            if (!Directory.Exists(destination) || !SameGraph(new DirectoryInfo(staging), new DirectoryInfo(destination)))
            {
                if (Directory.Exists(destination))
                    RetryGraphAccess(() => Directory.Delete(destination, recursive: true));
                RetryGraphAccess(() => Directory.Move(staging, destination));
            }
            return $"{PublishedHistoricalGraph.Directory}/{generation}/index.json";
        }
        finally
        {
            if (Directory.Exists(staging)) RetryGraphAccess(() => Directory.Delete(staging, recursive: true));
        }
    }

    private static bool SameGraph(DirectoryInfo staged, DirectoryInfo existing)
    {
        // Only descend into directories present in our own bounded graph layout.
        var expected = staged.EnumerateFileSystemInfos().ToDictionary(item => item.Name, StringComparer.Ordinal);
        foreach (var item in existing.EnumerateFileSystemInfos())
        {
            if ((item.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Historical graph cannot contain links.");
            if (!expected.Remove(item.Name, out var source)) return false;
            if (source is DirectoryInfo directory)
            {
                if (item is not DirectoryInfo other || !SameGraph(directory, other)) return false;
            }
            else if (source is not FileInfo file || item is not FileInfo candidate || file.Length != candidate.Length ||
                !File.ReadAllBytes(file.FullName).AsSpan().SequenceEqual(File.ReadAllBytes(candidate.FullName)))
                return false;
        }
        return expected.Count == 0;
    }

    private static void RetryGraphAccess(Action operation)
    {
        // Windows readers can briefly block directory renames or cleanup. Limit retries
        // to access denied, sharing violation and lock violation. Surface persistent errors.
        for (var attempt = 0; ; attempt++)
        {
            try { operation(); return; }
            catch (Exception ex) when (OperatingSystem.IsWindows() && attempt < 6 &&
                ex is IOException or UnauthorizedAccessException && (ex.HResult & 0xffff) is 5 or 32 or 33)
            {
                Thread.Sleep(50 << attempt);
            }
        }
    }

    private static GovernmentDiagnostic ToDiagnostic(GovernmentIncident incident, string countryId) => new()
    {
        Id = incident.Satire!.DiagnosticId,
        Country = countryId,
        Severity = incident.Satire.Severity,
        Message = incident.Satire.DiagnosticMessage,
        IncidentId = incident.Id,
        StandardId = incident.Satire.Standards.FirstOrDefault(),
        SourceLocation = incident.SourcePath,
        Acknowledged = incident.Satire.Acknowledged,
        IgnoredByPolicy = incident.Satire.IgnoredByPolicy
    };

    private static void WriteFile(string outputRoot, string relativePath, byte[] bytes)
    {
        var fullPath = Path.Combine(outputRoot, relativePath.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        File.WriteAllBytes(fullPath, bytes);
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
