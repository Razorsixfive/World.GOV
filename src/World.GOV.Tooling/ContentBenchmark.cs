using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public static class ContentBenchmark
{
    public static void ValidateFixture(string root, ContentCatalog content, GovernmentCatalog government)
    {
        if (!content.IsFixture) throw new InvalidOperationException("The generated fixture marker is missing.");
        var issues = ContentValidator.Validate(content);
        if (issues.Count != 0)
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
            TimeSpan schemaTime = default, indexTime = default;
            var (content, load) = Measure(() => ContentCatalog.LoadMeasured(fixtureRoot, out schemaTime, out indexTime));
            var (issues, semantic) = Measure(() => ContentValidator.Validate(content));
            if (issues.Count != 0)
                throw new InvalidDataException(string.Join(Environment.NewLine, issues.Select(i => $"{i.Code} {i.FilePath}: {i.Message}")));
            var government = GovernmentCatalog.LoadForContent(content);
            ValidateFixture(fixtureRoot, content, government);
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
            var (output, export) = Measure(() => StaticSiteExporter.ExportFixture(content, government, state));
            var (partitionRows, partition) = Measure(() => ReadCasePartition(output));
            var artifactBytes = Directory.EnumerateFiles(output, "*", SearchOption.AllDirectories).Sum(path => new FileInfo(path).Length);
            var dataPaths = new[] { "manifest.json", "countries.json", "sources/index.json", "locales/index.json", "standards/index.json", "build-report.json" }
                .Concat(content.Countries.SelectMany(c => new[] { $"incidents/{c.Id}.json", $"timelines/{c.Id}.json", $"diagnostics/{c.Id}.json" }));
            var landingBytes = dataPaths.Sum(path => new FileInfo(Path.Combine(output, path)).Length);
            using var process = Process.GetCurrentProcess();
            runs.Add(new(name, load, schemaTime.TotalMilliseconds, indexTime.TotalMilliseconds, semantic, resolve,
                timelines, countryLookup, incidentFilter, dateFilter, stateLoad, partition, export, artifactBytes, landingBytes,
                process.PeakWorkingSet64, edges, timelineRows, countryRows, filterRows, dateRows, partitionRows, output));
        }

        return new(info.Profile, info.Seed, info.Countries, info.Incidents, RuntimeInformation.OSDescription,
            RuntimeInformation.FrameworkDescription, RuntimeInformation.ProcessArchitecture.ToString(), Environment.ProcessorCount, runs);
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
    int DateFilterRows, int CasePartitionRows, string Output);
