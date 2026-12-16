using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using World.GOV.Tooling;

namespace World.GOV.Cli;

internal static class ContentCommand
{
    internal static ContentProfiles.Selection? ParseSelection(string[] options) =>
        options switch
        {
            [] => null,
            [var profile, var plan, var pin] => new(profile, plan, pin, null, null),
            [var profile, var plan, var pin, var source, var descriptor] => new(profile, plan, pin, source, descriptor),
            _ => throw new ArgumentException()
        };

    internal static int Packs(string root, string[] args)
    {
        var options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 3; i < args.Length; i += 2)
            if (i + 1 == args.Length || args[i + 1].StartsWith("--", StringComparison.Ordinal) ||
                string.IsNullOrWhiteSpace(args[i + 1]) || !options.TryAdd(args[i], args[i + 1]))
                throw new ArgumentException("Expected unique pack option and value pairs.");
        options.Remove("--root");
        var operation = args.ElementAtOrDefault(2);
        string Take(string key) => options.Remove(key, out var value) ? value : throw new ArgumentException($"Missing {key}.");
        if (args[1] == "profiles") return Profiles(root, operation, options, Take);
        if (args[1] == "migrations")
        {
            if (operation == "list" && options.Count == 0)
            {
                Print(ContentMigrations.Steps);
                return 0;
            }
            if (operation is not ("dry-run" or "apply" or "restore"))
                throw new ArgumentException("Expected migrations list, dry-run, apply or restore.");
            var migrationSource = Take("--source");
            var manifest = Take("--descriptor");
            var plan = Take("--plan");
            var locked = Take("--lock");
            var target = operation == "dry-run" ? null : Take("--pack-store");
            var backup = operation == "dry-run" ? null : Take("--backup-sha256");
            if (options.Count != 0) throw new ArgumentException("Unexpected migration option.");
            using var stop = new CancellationTokenSource();
            void Interrupt(object? sender, ConsoleCancelEventArgs e) { e.Cancel = true; stop.Cancel(); }
            Console.CancelKeyPress += Interrupt;
            try
            {
                Print(ContentMigrations.Run(root, migrationSource, manifest, plan, locked, target, backup,
                    operation == "restore", stop.Token));
                return 0;
            }
            finally { Console.CancelKeyPress -= Interrupt; }
        }
        var authored = operation is "inspect" or "validate" or "install";
        var source = authored ? Take("--source") : null;
        var descriptor = authored ? Take("--descriptor") : null;
        var store = operation is "inspect" or "validate" ? null : Take("--pack-store");
        var pin = operation is "inspect" or "list" or "status" ? null : Take("--pack-sha256");
        if (options.Count != 0) throw new ArgumentException("Unexpected option for this pack operation.");
        using var cancellation = new CancellationTokenSource();
        void Cancel(object? sender, ConsoleCancelEventArgs e) { e.Cancel = true; cancellation.Cancel(); }
        Console.CancelKeyPress += Cancel;
        try
        {
            var token = cancellation.Token;
            Print(operation switch
            {
                "inspect" or "validate" => ContentPacks.Inspect(root, source!, descriptor!, pin, token),
                "install" => ContentPacks.Install(root, store!, source!, descriptor!, pin!, token),
                "enable" or "disable" => ContentPacks.SetEnabled(root, store!, pin!, operation == "enable", token),
                "list" or "status" => ContentPacks.Status(root, store!, token),
                _ => throw new ArgumentException("Expected packs inspect, validate, install, enable, disable, list or status.")
            });
            return 0;
        }
        finally { Console.CancelKeyPress -= Cancel; }
    }

    private static int Profiles(string root, string? operation, Dictionary<string, string> options, Func<string, string> take)
    {
        var profile = take("--profile");
        var plan = take("--plan");
        options.Remove("--source", out var source);
        options.Remove("--descriptor", out var descriptor);
        var locked = operation == "resolve" ? null : take("--lock");
        var output = operation == "export" ? take("--output") : null;
        string? state = null, status = null;
        var engineering = output is not null && options.Remove("--engineering", out var value) && value == "v1";
        if (output is not null)
        {
            options.Remove("--government-state", out state);
            options.Remove("--build-status", out status);
            output = Path.GetFullPath(output, Path.GetFullPath(root));
            if (Path.GetDirectoryName(output) != Path.GetFullPath(Path.Combine(root, ".artifacts")) || Path.Exists(output))
                throw new ArgumentException("Use a fresh direct child of .artifacts for a profile export.");
        }
        if (options.Count != 0 || operation is not ("resolve" or "validate" or "export"))
            throw new ArgumentException("Unexpected profile operation or option.");
        using var cancellation = new CancellationTokenSource();
        void Cancel(object? sender, ConsoleCancelEventArgs e) { e.Cancel = true; cancellation.Cancel(); }
        Console.CancelKeyPress += Cancel;
        try
        {
            if (locked is null)
            {
                var bytes = ContentProfiles.CreateLock(root, profile, plan, source, descriptor, cancellation.Token);
                Console.OpenStandardOutput().Write(bytes);
                return 0;
            }
            var catalog = ContentProfiles.Load(root, profile, plan, locked, source, descriptor, cancellation.Token);
            if (output is not null)
            {
                cancellation.Token.ThrowIfCancellationRequested();
                Console.WriteLine(ContentProfiles.ExportPreview(catalog, output, status, state, cancellation.Token, engineering));
            }
            Console.WriteLine($"Verified {profile} lock, {catalog.Countries.Count} countries, {catalog.Incidents.Count} incidents.");
            return 0;
        }
        finally { Console.CancelKeyPress -= Cancel; }
    }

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
