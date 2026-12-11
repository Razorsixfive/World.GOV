using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using World.GOV.Core;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public static class ContentBenchmark
{
    public static void ValidateFixture(string root, ContentCatalog content, GovernmentCatalog government)
    {
        RequireFixture(content);
        ValidateFixture(root, content, government, ContentValidator.Validate(content));
    }

    private static void RequireFixture(ContentCatalog content)
    {
        if (!content.IsFixture) throw new InvalidOperationException("The generated fixture marker is missing.");
    }

    private static void ValidateFixture(string root, ContentCatalog content, GovernmentCatalog government,
        IReadOnlyList<ValidationIssue> semanticIssues)
    {
        var issues = semanticIssues.Concat(ContentValidator.ValidateGeography(content)).ToArray();
        if (issues.Length != 0)
            throw new InvalidDataException(string.Join(Environment.NewLine, issues.Select(i => $"{i.Code} {i.FilePath}: {i.Message}")));
        government.ThrowIfInvalid();

        var info = ContentFixture.ReadInfo(root);
        if (content.Countries.Count != info.Countries || content.Incidents.Count != info.Incidents ||
            content.Countries.Any(c => !c.Slug.StartsWith(ContentFixture.SlugPrefix, StringComparison.Ordinal)) ||
            content.Incidents.Any(i => !i.Tags.Contains(ContentFixture.Tag)))
            throw new InvalidDataException("Fixture record counts or synthetic labels do not match the generated profile.");

        var periods = ContentFixture.ReadPeriods(root);
        if (periods.Length != info.Countries || periods.Select(p => p.Country).Distinct().Count() != info.Countries ||
            periods.Any(p => !Resolves(p.Country, p.OpeningIncident, p.StartYear) ||
                !Resolves(p.Country, p.TransitionIncident, p.EndYear) || p.StartYear >= p.EndYear))
            throw new InvalidDataException("Fixture period or transition has a missing or inconsistent incident.");

        bool Resolves(string country, string incident, int year) =>
            content.FindById(incident) is { } entry && entry.CountryIds.Contains(country) && entry.Date.StartYear == year;
    }

    public static ContentBenchmarkResult Run(string fixtureRoot)
    {
        if (!File.Exists(Path.Combine(fixtureRoot, ContentFixture.MarkerFile)))
            throw new InvalidDataException("Select a generated content fixture.");
        var info = ContentFixture.ReadInfo(fixtureRoot);
        var schema = Path.Combine(fixtureRoot, "schemas", "government-state-v1.schema.json");
        var runs = new List<ContentBenchmarkPass>();

        // First pass starts in a fresh CLI process. The second benefits from JIT and filesystem caches.
        foreach (var name in new[] { "first", "warm" })
        {
            ContentLoadTimings timings = default;
            var (content, load) = Measure(() => ContentCatalog.LoadMeasured(fixtureRoot, out timings));
            RequireFixture(content);
            var (issues, semantic) = Measure(() => ContentValidator.Validate(content));
            var government = GovernmentCatalog.LoadForContent(content);
            ValidateFixture(fixtureRoot, content, government, issues);
            var (edges, resolve) = Measure(() => content.Incidents.Sum(i => i.CountryIds.Count(id => content.FindCountry(id) is not null) +
                i.Historical.Sources.Count(id => content.FindSource(id) is not null) + i.Relations.Count(r => content.FindById(r.IncidentId) is not null)));
            var (timelineRows, timelines) = Measure(() => content.Countries.Sum(c => content.GetHistory(c.Id).Count));
            var (countryRows, countryLookup) = Measure(() => content.Countries.Sum(c => content.GetByCountry(c.Id).Count));
            var (filterRows, incidentFilter) = Measure(() => content.Incidents.Count(i => i.Category == "Political"));
            var (dateRows, dateFilter) = Measure(() => content.Incidents.Count(i =>
                i.Date.StartYear is int start && start <= 1400 && (i.Date.EndYear ?? start) >= 900));
            var simulation = new GovernmentEngine(government).Run(new(), ContentFixture.Scenario, ContentFixture.Epoch, demonstration: true).State;
            var package = GovernmentArchive.Pack(simulation, government);
            var (state, stateLoad) = Measure(() => GovernmentArchive.Unpack(package.Index, key => package.Files[key], government, schema));
            double searchIndex = 0, timelineIndex = 0;
            var (output, export) = Measure(() => StaticSiteExporter.ExportFixture(content, government, state,
                measureIndexes: (search, timeline) => (searchIndex, timelineIndex) = (search, timeline)));
            var (projections, projectionMs) = Measure(() => Project(content));
            var projectionHash = GovernmentArchive.Hash(JsonSerializer.Serialize(projections));
            var duplicateCatalog = content.WithDrafts([.. content.Incidents, content.Incidents[^1]], content.Standards,
                content.Sources, content.WebsiteLocales, content.HistoricalDatasets);
            var (duplicateIssues, duplicateMs) = Measure(() => ContentValidator.Validate(duplicateCatalog));
            if (duplicateIssues.Count(issue => issue.Code == "GOVDATA005") != 1)
                throw new InvalidDataException("Scale validation did not detect the injected duplicate incident ID.");
            var (partitionRows, partition) = Measure(() => ReadCasePartition(output));
            var graph = MeasureGraph(content, output);
            var compiler = MeasureCompiler(content, output);
            var artifactBytes = Directory.EnumerateFiles(output, "*", SearchOption.AllDirectories).Sum(path => new FileInfo(path).Length);
            string[] dataPaths = ["manifest.json", "locales/index.json", "catalog/landing.json"];
            var landingBytes = dataPaths.Sum(path => new FileInfo(Path.Combine(output, path)).Length);
            using var process = Process.GetCurrentProcess();
            runs.Add(new(name, load, timings.SchemaMs, timings.IndexMs, semantic, resolve,
                timelines, countryLookup, incidentFilter, dateFilter, stateLoad, partition, export, artifactBytes, landingBytes,
                process.PeakWorkingSet64, edges, timelineRows, countryRows, filterRows, dateRows, partitionRows, output,
                timings.FileReadMs, timings.ParseMs, timings.DeserializeMs, searchIndex, timelineIndex, projectionMs,
                content.HistoricalDatasets.Count, projections.Count(row => row.HasPossibleCoverageGap), projectionHash, duplicateMs)
                { HistoricalGraph = graph, HistoricalCompiler = compiler });
        }

        return new(info.Profile, info.Seed, info.Countries, info.Incidents, RuntimeInformation.OSDescription,
            RuntimeInformation.FrameworkDescription, RuntimeInformation.ProcessArchitecture.ToString(), Environment.ProcessorCount, runs);
    }

    private static HistoricalCompilerBenchmark MeasureCompiler(ContentCatalog catalog, string output)
    {
        var files = catalog.Countries.OrderBy(country => country.Id, StringComparer.Ordinal)
            .Select(country => new FileInfo(Path.Combine(output, HistoricalCompilerInput.Path(country.Id)))).ToArray();
        var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var (inputs, readMs) = Measure(() => files.Select(file =>
        {
            using var stream = file.OpenRead();
            return JsonSerializer.Deserialize<HistoricalCompilerInput>(stream, json) ??
                throw new InvalidDataException("Missing compiler input from the fixture export.");
        }).ToArray());
        HistoricalQuery.TryParse("0900", out var from);
        HistoricalQuery.TryParse("1400-05-01", out var to);
        var (comparisons, compareMs) = Measure(() => inputs.Select(input =>
            HistoricalCompiler.Compare(input, from!, input, to!)).ToArray());
        using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var result in comparisons)
            digest.AppendData(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(result, json)));
        var dense = inputs.MaxBy(input => input.Relationships.Count)!;
        var (dependencies, dependencyMs) = Measure(() => HistoricalCompiler.Dependencies(dense, from!));
        return new(files.Length, files.Sum(file => file.Length), files.Max(file => file.Length), readMs, compareMs,
            inputs.Count(input => input.ResourceLimit), Convert.ToHexStringLower(digest.GetHashAndReset()),
            dense.CountryId, dependencies.Relationships.Count, dependencyMs);
    }

    private static HistoricalState[] Project(ContentCatalog catalog)
    {
        HistoricalQuery.TryParse("1400", out var year);
        HistoricalQuery.TryParse("1400-05-01", out var day);
        return catalog.Countries.OrderBy(country => country.Id, StringComparer.Ordinal).SelectMany(country =>
        {
            var dataset = catalog.FindHistoricalDataset(country.Id) ?? new HistoricalDataset { CountryId = country.Id };
            var incidents = catalog.GetByCountry(country.Id);
            return new[] { HistoricalProjection.AsOf(dataset, incidents, year!), HistoricalProjection.AsOf(dataset, incidents, day!) };
        }).ToArray();
    }

    private static int ReadCasePartition(string output)
    {
        using var indexStream = File.OpenRead(Path.Combine(output, "government", "cases", "index.json"));
        var index = JsonSerializer.Deserialize<PublicIndex>(indexStream, GovernmentCatalog.JsonOptions)
            ?? throw new InvalidDataException("Missing fixture case index.");
        using var pageStream = File.OpenRead(Path.Combine(output, "government", index.Pages[0].Path));
        return JsonSerializer.Deserialize<PublicCaseSummary[]>(pageStream, GovernmentCatalog.JsonOptions)?.Length
            ?? throw new InvalidDataException("Missing fixture case partition.");
    }

    private static HistoricalGraphBenchmark MeasureGraph(ContentCatalog content, string output)
    {
        var (index, indexMs) = Measure(() => new HistoricalGraphIndex(content));
        var graphDirectory = Path.Combine(output, PublishedHistoricalGraph.Directory);
        var files = Directory.EnumerateFiles(graphDirectory, "*.json", SearchOption.AllDirectories)
            .Select(path => new FileInfo(path)).ToArray();
        var generation = Directory.EnumerateDirectories(graphDirectory).Single();
        var memberCount = index.Members.Count();
        var root = new HistoricalNodeRef("Incident", content.Incidents[0].Id);
        var queries = new List<(string Label, HistoricalGraphQuery Query)>
        {
            ("direct", new(root)),
            ("deep", new(root, HistoricalGraph.MaxDepth))
        };
        var dataset = content.RelationshipDatasets.FirstOrDefault();
        if (dataset is not null)
        {
            queries.Add(("explicit-cycle", new(dataset.Entities[0].Reference, HistoricalGraph.MaxDepth,
                Direction: HistoricalGraphDirection.Outgoing, IncludeLegacy: false)));
            if (dataset.Entities.Count > 1)
            {
                var dense = dataset.Entities[1].Reference;
                queries.Add(("dense", new(dense, HistoricalGraph.MaxDepth)));
                queries.Add(("high-degree-page-two", new(dense, Page: 2)));
            }
        }
        return new(memberCount, index.EdgeCount, indexMs, files.Length, files.Sum(file => file.Length), files.Max(file => file.Length),
            queries.Select(probe =>
            {
                long adjacencyBytes = 0;
                var (result, elapsed) = Measure(() => HistoricalGraph.TraverseAsync(probe.Query, (node, page, _) =>
                {
                    var path = Path.Combine(generation, PublishedHistoricalAdjacency.Path(node, page));
                    if (File.Exists(path)) adjacencyBytes += new FileInfo(path).Length;
                    return Task.FromResult(index.Read(node, page));
                }).GetAwaiter().GetResult());
                return new HistoricalGraphBenchmarkProbe(probe.Label, elapsed, result.LoadedNodes, result.InspectedEdges,
                    result.Steps.Count, adjacencyBytes, result.HasCycle, result.Limited, result.HasMoreRootPages);
            }).ToArray());
    }

    private static (T Value, double Milliseconds) Measure<T>(Func<T> run)
    {
        var start = Stopwatch.GetTimestamp();
        var value = run();
        return (value, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
    }
}

public sealed record ContentBenchmarkResult(string Profile, int Seed, int Countries, int Incidents,
    string OperatingSystem, string Runtime, string Architecture, int LogicalProcessors, IReadOnlyList<ContentBenchmarkPass> Passes);

public sealed record ContentBenchmarkPass(string Pass, double LoadMs, double SchemaMs, double IndexMs, double SemanticMs,
    double ResolveReferencesMs, double TimelinesMs, double CountryLookupMs, double IncidentFilterMs, double DateFilterMs,
    double GovernmentArchiveLoadMs, double RegistryPartitionMs, double ExportMs, long ArtifactBytes, long LandingDataBytes,
    long PeakWorkingSetBytes, int ResolvedReferences, int TimelineRows, int CountryRows, int IncidentFilterRows,
    int DateFilterRows, int CasePartitionRows, string Output, double FileReadMs, double ParseMs, double DeserializeMs,
    double SearchIndexMs, double TimelineIndexMs, double HistoricalProjectionMs, int HistoricalDatasets,
    int ProjectionsWithCoverageGaps, string HistoricalProjectionHash, double DuplicateValidationMs)
{
    public HistoricalGraphBenchmark? HistoricalGraph { get; init; }
    public HistoricalCompilerBenchmark? HistoricalCompiler { get; init; }
}

public sealed record HistoricalCompilerBenchmark(int Files, long Bytes, long LargestFileBytes, double ReadMs, double CompareMs,
    int LimitedCountries, string ComparisonHash, string DensestCountry, int DensestDependencyRows, double DependencyMs);

public sealed record HistoricalGraphBenchmark(int Nodes, int Edges, double IndexMs, int Files, long Bytes, long LargestFileBytes,
    IReadOnlyList<HistoricalGraphBenchmarkProbe> Queries);

public sealed record HistoricalGraphBenchmarkProbe(string Name, double Milliseconds, int NodePages, int InspectedEdges, int ReturnedEdges,
    long AdjacencyBytes, bool HasCycle, bool Limited, bool HasMoreRootPages);
