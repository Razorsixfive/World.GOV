using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using World.GOV.Tooling;

namespace World.GOV.Cli;

internal static class ContentCommand
{
    public static int Run(string root, string[] args, Func<string, string?> option)
    {
        switch (args.ElementAtOrDefault(1))
        {
            case "generate":
                var profile = RequireArgument(args, "profile name");
                var seedText = option("--seed") ?? "42";
                if (!int.TryParse(seedText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seed))
                    throw new ArgumentException("--seed must be a signed 32-bit integer.");
                Console.WriteLine(ContentFixture.Generate(root, profile, seed));
                return 0;
            case "validate-fixture":
                var fixture = SelectFixture(root, option);
                var content = ContentCatalog.Load(fixture);
                ContentBenchmark.ValidateFixture(fixture, content, GovernmentCatalog.LoadForContent(content));
                Console.WriteLine($"Synthetic fixture validated: {content.Countries.Count} countries, {content.Incidents.Count} incidents, {content.Sources.Count} sources.");
                return 0;
            case "benchmark":
                Print(ContentBenchmark.Run(SelectFixture(root, option)));
                return 0;
            case "benchmark-government":
                Print(GovernmentBenchmark.Run(root, option("--fixture") ?? throw new ArgumentException("--fixture is required."),
                    RequireArgument(args, "government workload")));
                return 0;
            case "benchmark-constitutions":
                Print(GovernmentBenchmark.RunConstitutions(root));
                return 0;
            case "validate-country":
                var country = RequireArgument(args, "country ID");
                var authored = ContentCatalog.Load(root);
                if (authored.IsFixture) throw new InvalidOperationException("Use content validate-fixture for generated data.");
                var issues = ContentValidator.Validate(authored, country);
                foreach (var issue in issues) Console.WriteLine($"{issue.Severity} {issue.Code} {issue.FilePath}: {issue.Message}");
                Console.WriteLine($"Focused historical validation of {country}. Run validate for complete content and government checks.");
                return issues.Any(i => i.Severity == "ERROR") ? 1 : 0;
            case "check-canonical":
                var archive = option("--archive") ?? throw new ArgumentException("--archive requires a local copy of a canonical archive.");
                var catalog = GovernmentCatalog.Load(root);
                catalog.ThrowIfInvalid();
                if (!catalog.Available) throw new InvalidOperationException("A government configuration is required.");
                var start = Stopwatch.GetTimestamp();
                var state = GovernmentArchiveStore.Read(archive, catalog, Path.Combine(root, "schemas", "government-state-v1.schema.json"));
                if (state.CanonicalRepository != catalog.Configuration.Repository)
                    throw new InvalidDataException("A canonical archive is required.");
                Print(new { state.Revision, cases = state.Cases.Count, reports = state.Reports.Count,
                    decisions = state.Audit.Count, pending = state.Pending.Count, publicReferences = state.Cases.Count(c => c.PublicReference is not null),
                    receipts = state.Outbox.Count(o => o.Status == "Published"), countries = state.CommunityRegistry?.Countries,
                    forkBaselineEstablished = state.CommunityRegistry?.ForkBaselineEstablished, revolutions = state.Revolutions.Count,
                    loadMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds });
                return 0;
            default:
                throw new ArgumentException("Expected content generate, validate-fixture, benchmark, benchmark-government, benchmark-constitutions, validate-country or check-canonical.");
        }
    }

    private static string SelectFixture(string root, Func<string, string?> option)
    {
        if (option("--fixture") is not { } path) throw new ArgumentException("--fixture is required.");
        return ContentFixture.Open(root, path);
    }

    private static string RequireArgument(string[] args, string name) =>
        args.ElementAtOrDefault(2) is { } value && !value.StartsWith("--", StringComparison.Ordinal) ? value :
            throw new ArgumentException($"A {name} is required.");

    private static void Print<T>(T value) => Console.WriteLine(JsonSerializer.Serialize(value, GovernmentCatalog.JsonOptions));
}
