using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using World.GOV.Core;
using World.GOV.Tooling;

namespace World.GOV.Cli;

public static class WorldGovCommand
{
    public static Task<int> RunAsync(string[] args)
    {
        if (args.Length == 0 || args[0] is "help" or "--help" or "-h")
        {
            PrintHelp();
            return Task.FromResult(0);
        }

        try
        {
            var root = ReadOption(args, "--root") ?? ContentCatalog.FindRepositoryRoot();
            var command = args[0].ToLowerInvariant();
            if (args is ["community", "record", var publication, var proposalFile])
            {
                var proposal = CommunityPreview.ValidateRecord(ContentCatalog.Load(new CatalogReadScope(root)),
                    publication, CommunityPreview.Read(proposalFile));
                Console.WriteLine($"Reference wording matched {proposal.Id}. Review publication provenance independently.");
                return Task.FromResult(0);
            }
            if (args is ["community", "locale", var localeFile])
            {
                var locale = CommunityPreview.ValidateLocale(root, CommunityPreview.Read(localeFile));
                Console.WriteLine($"Valid draft {locale.Locale}. Human review required.");
                return Task.FromResult(0);
            }
            if (args is ["community", "preview", var previewName, .. var packages])
            {
                var community = CommunityPreview.Discover(root, packages);
                Console.WriteLine(ContentProfiles.ExportPreview(community, Path.Combine(".artifacts", previewName), null, null, engineering: true));
                return Task.FromResult(0);
            }
            if (command == "ecosystem")
            {
                if (args.Length >= 3 && args[1] == "validate")
                {
                    var workingTree = args.Contains("--working-tree", StringComparer.Ordinal);
                    var save = ReadOption(args, "--save");
                    var extras = args.Skip(3).ToArray();
                    if (extras.Any(value => value is not "--working-tree" and not "--save" && value != save) ||
                        extras.Count(value => value == "--working-tree") > 1 || extras.Count(value => value == "--save") != (save is null ? 0 : 1))
                        throw new ArgumentException("Use ecosystem validate CONTENT_GIT_ROOT [--working-tree] [--save NAME].");
                    EcosystemRelease.ValidateEditorial(root, args[2], save, workingTree);
                    return Task.FromResult(0);
                }
                if (args is ["ecosystem", "preview-editorial", _] or ["ecosystem", "preview-editorial", _, "--government-state", _])
                {
                    Console.WriteLine(EcosystemRelease.PreviewEditorial(root, args[2], ReadOption(args, "--government-state")));
                    return Task.FromResult(0);
                }
                if (args is not ["ecosystem", "export", _] and not ["ecosystem", "export", _, "--government-state", _]
                    and not ["ecosystem", "export", _, "--build-status", "succeeded"]
                    and not ["ecosystem", "export", _, "--build-status", "succeeded", "--government-state", _])
                    throw new ArgumentException("Expected ecosystem export NAME [--build-status succeeded] [--government-state FILE].");
                Console.WriteLine(EcosystemRelease.Export(root, args[2], ReadOption(args, "--government-state"), ReadOption(args, "--build-status")));
                return Task.FromResult(0);
            }
            if (command == "research")
            {
                if (args is ["research", "inventory", var repository])
                    EcosystemRelease.ValidateResearch(root, repository);
                else if (args is ["research", "validate", var file])
                {
                    StaticSiteExporter.ReadResearchPreview(file);
                    Console.WriteLine($"{ResearchPack.Candidate} {ResearchPack.PreviewDigest} verified for local preview only.");
                }
                else if (args is ["research", "preview-inventory", var repo, var mode, var inventoryName, .. var inputs])
                {
                    ContentCatalog? local = null;
                    if (inputs is not ["trusted"])
                    {
                        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(3));
                        var profile = ContentCommand.ParseSelection(inputs) ?? throw new ArgumentException("Expected a content profile.");
                        local = ContentProfiles.Load(root, profile.Profile, profile.Plan, profile.LockFile,
                            profile.Source, profile.Descriptor, timeout.Token);
                    }
                    Console.WriteLine(EcosystemRelease.PreviewInventory(root, repo, mode, inventoryName, local));
                }
                else if (args is ["research", "preview", var study, var previewId, "trusted"])
                {
                    Console.WriteLine(EcosystemRelease.PreviewLaboratory(root, study, previewId));
                }
                else if (args is ["research", "preview", var input, var name, .. var options] &&
                    !args.Any(a => a.StartsWith("--", StringComparison.Ordinal)))
                {
                    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(45));
                    var selection = ContentCommand.ParseSelection(options);
                    var previewCatalog = selection is null ? ContentCatalog.Load(root) :
                        ContentProfiles.Load(root, selection.Profile, selection.Plan, selection.LockFile,
                            selection.Source, selection.Descriptor, timeout.Token);
                    Console.WriteLine(StaticSiteExporter.PreviewResearch(previewCatalog, input, name));
                }
                else throw new ArgumentException("Use research inventory EXPERIMENTS_GIT_ROOT, research preview-inventory ROOT local-commit|local-tree NAME trusted|PROFILE..., research validate FILE or research preview FILE NAME [trusted | PROFILE PLAN LOCK [SOURCE DESCRIPTOR]].");
                return Task.FromResult(0);
            }
            if (command == "submission") return SubmissionCommand.RunAsync(root, args);
            if (command == "content" && args.ElementAtOrDefault(1) is "packs" or "profiles" or "migrations")
                return Task.FromResult(ContentCommand.Packs(root, args));
            if (args.Any(a => a.StartsWith("--profile", StringComparison.OrdinalIgnoreCase) ||
                a.StartsWith("--plan", StringComparison.OrdinalIgnoreCase) || a.StartsWith("--lock", StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("Use content profiles for locked selections.");
            var store = ReadOption(args, "--pack-store");
            var packPin = ReadOption(args, "--pack-sha256");
            var packOptions = args.Count(a => a.StartsWith("--pack-", StringComparison.OrdinalIgnoreCase));
            var contentRoot = ReadOption(args, "--content-root");
            var digest = ReadOption(args, "--content-sha256");
            var selectionOptions = args.Count(a => a.StartsWith("--content-", StringComparison.OrdinalIgnoreCase));
            if (packOptions > 0 && (command is not ("validate" or "export") || selectionOptions != 0 ||
                packOptions != 2 || store is null || packPin is null))
                throw new ArgumentException("Only local validate and export accept one exclusive --pack-store and --pack-sha256 pair.");
            if (selectionOptions > 0 &&
                (command is not ("validate" or "export") || string.IsNullOrWhiteSpace(contentRoot) ||
                 digest is null || selectionOptions != 2))
                throw new ArgumentException("Only validate and export accept one --content-root and --content-sha256 pair.");
            if (command == "content") return Task.FromResult(ContentCommand.Run(root, args, option => ReadOption(args, option)));
            if (command == "federation") return Task.FromResult(RunFederationDemo(root, args));
            var catalog = store is not null ? ContentPacks.Load(root, store, packPin!) :
                contentRoot is null ? ContentCatalog.Load(root) :
                ContentCatalog.LoadSelection(root, contentRoot, digest!);
            if (catalog.IsFixture)
            {
                if (command is not ("countries" or "incident" or "history" or "historical" or "graph" or "trace" or "blame" or
                    "diagnostics" or "standards" or "compile" or "diff" or "dependencies" or "virtual"))
                    throw new InvalidOperationException("For generated data use an explicit content fixture command.");
                ContentFixture.Open(ContentCatalog.FindRepositoryRoot(), root);
            }
            var exitCode = command switch
            {
                "validate" => Validate(catalog),
                "export" => Export(catalog, args),
                "countries" => ListCountries(catalog, args),
                "incident" => ShowIncident(catalog, args),
                "history" => ShowHistory(catalog, args),
                "historical" => HistoricalCommand.Run(catalog, args),
                "compile" or "diff" or "dependencies" => HistoricalCompilerCommand.Run(catalog, args),
                "virtual" => args.ElementAtOrDefault(1) switch
                {
                    "graph" => HistoricalGraphCommand.Run(catalog, ["graph", .. args.Skip(2)]),
                    "blame" => ShowTrace(catalog, ["blame", .. args.Skip(2)]),
                    "checkout" => HistoricalCommand.Run(catalog, ["historical", "checkout", .. args.Skip(2)]),
                    _ => HistoricalCompilerCommand.Run(catalog, args)
                },
                "graph" => HistoricalGraphCommand.Run(catalog, args),
                "trace" or "blame" => ShowTrace(catalog, args),
                "diagnostics" => ShowDiagnostics(catalog, args),
                "standards" => ListStandards(catalog, args),
                "translations" => ManageTranslations(catalog, args),
                "government" => GovernmentCommand.Run(catalog, args),
                "build-report" => ShowBuildReport(root),
                "real-history" => RunGit(root, ["log", "--date=short", "--pretty=format:%h %ad %s"]),
                "real-blame" => RunRealBlame(root, args),
                _ => Unknown(command)
            };
            return Task.FromResult(exitCode);
        }
        catch (Exception exception) when (exception is CatalogReadException or IOException or InvalidDataException or UnauthorizedAccessException or InvalidOperationException or DirectoryNotFoundException or JsonException or ArgumentException or OperationCanceledException or HttpRequestException)
        {
            Console.Error.WriteLine($"worldgov: {exception.Message}");
            return Task.FromResult(1);
        }
    }

    private static int RunFederationDemo(string root, string[] args)
    {
        if (!int.TryParse(ReadOption(args, "--seed") ?? "4202", NumberStyles.Integer, CultureInfo.InvariantCulture, out var seed))
            throw new ArgumentException("--seed must be a signed 32-bit integer.");
        var json = new JsonSerializerOptions(GovernmentCatalog.JsonOptions) { Converters = { new JsonStringEnumConverter() } };
        object result = args.ElementAtOrDefault(1) switch
        {
            "demo" => FederationDemo.Run(root, seed),
            "multiverse" => FederationDemo.Multiverse(root, seed),
            "benchmark" => FederationDemo.Benchmark(root, seed),
            _ => throw new ArgumentException("Expected federation demo, multiverse or benchmark.")
        };
        Console.WriteLine(JsonSerializer.Serialize(result, json));
        return 0;
    }

    private static int Validate(ContentCatalog catalog)
    {
        var issues = ContentValidator.Validate(catalog).ToList();
        issues.AddRange(ContentValidator.ValidateGeography(catalog));
        issues.AddRange(GovernmentCatalog.LoadForContent(catalog).Errors.Select(error => new ValidationIssue("ERROR", "GOVADMIN001", error)));
        foreach (var issue in issues)
        {
            var location = string.IsNullOrWhiteSpace(issue.FilePath) ? string.Empty : $" ({issue.FilePath})";
            Console.WriteLine($"{issue.Severity} {issue.Code}{location}: {issue.Message}");
        }

        var errors = issues.Count(issue => issue.Severity == "ERROR");
        Console.WriteLine(errors == 0
            ? $"Content validation passed: {catalog.Countries.Count} countries, {catalog.Incidents.Count} incidents, {catalog.GetSourceRegistry().Count} registered sources."
            : $"Content validation failed: {errors} error(s), {issues.Count - errors} warning(s).");
        return errors == 0 ? 0 : 1;
    }

    private static int Export(ContentCatalog catalog, string[] args)
    {
        var output = ReadOption(args, "--output");
        if ((ReadOption(args, "--content-root") is not null || ReadOption(args, "--pack-store") is not null) &&
            (string.IsNullOrWhiteSpace(output) || Path.Exists(Path.GetFullPath(output, catalog.RepositoryRoot))))
            throw new ArgumentException("External selection requires a new --output directory.");
        if (ReadOption(args, "--format") is string format && !string.Equals(format, "json", StringComparison.OrdinalIgnoreCase))
            return Unknown("export format (supported: json)");
        var buildStatus = ReadOption(args, "--build-status");
        var path = StaticSiteExporter.Export(catalog, output, buildStatus, ReadOption(args, "--government-state"), ReadOption(args, "--engineering") == "v1");
        Console.WriteLine($"Static site data exported to {Path.GetRelativePath(catalog.RepositoryRoot, path).Replace(Path.DirectorySeparatorChar, '/')}");
        Console.WriteLine("GOV diagnostics were exported separately; they did not affect build status.");
        return 0;
    }

    private static int ListCountries(ContentCatalog catalog, string[] args)
    {
        if (args.Length < 2 || args[1] != "list") return Unknown("countries (expected: countries list)");
        Console.WriteLine("ID  COUNTRY      NATIVE NAME     INCIDENTS  LOCALES");
        foreach (var country in catalog.Countries.OrderBy(country => country.DisplayName, StringComparer.Ordinal))
        {
            Console.WriteLine($"{country.Id,-3} {country.DisplayName,-12} {country.NativeName,-15} {catalog.GetByCountry(country.Id).Count,9}  {string.Join(", ", country.SupportedLocales)}");
        }
        return 0;
    }

    private static int ShowIncident(ContentCatalog catalog, string[] args)
    {
        if (args.Length < 3 || args[1] != "show") return Unknown("incident (expected: incident show <id>)");
        var incident = catalog.FindById(args[2]);
        if (incident is null)
        {
            Console.Error.WriteLine($"Incident not found: {args[2]}");
            return 1;
        }

        PrintFacts(catalog, incident);
        if (string.Equals(ReadOption(args, "--view"), "developer", StringComparison.OrdinalIgnoreCase))
            PrintSatire(incident);
        return 0;
    }

    private static int ShowHistory(ContentCatalog catalog, string[] args)
    {
        if (args.Contains("--at", StringComparer.OrdinalIgnoreCase))
            return HistoricalCommand.Run(catalog, ["historical", "show", .. args.Skip(1)], show: true);
        var countryId = args.Length > 1 && !args[1].StartsWith("--", StringComparison.Ordinal) ? args[1] : "DK";
        var history = catalog.GetHistory(countryId);
        if (history.Count == 0)
        {
            Console.Error.WriteLine($"No historical simulation is registered for country {countryId}.");
            return 1;
        }

        Console.WriteLine("HISTORICAL SIMULATION — these entries are not authentic Git commits.");
        var year = ReadOption(args, "--year");
        if (year is not null && (year.Length != 4 || !int.TryParse(year, out var parsedYear) || parsedYear < 1))
            return Unknown("history year (expected: YYYY)");
        foreach (var commit in history.Where(item => year is null || YearOverlaps(item.HistoricalDate, int.Parse(year))))
            Console.WriteLine($"{commit.Date,-10} {commit.Hash,-14} {commit.Message} [{commit.IncidentId}]");
        if (args.Contains("--include-classified", StringComparer.OrdinalIgnoreCase))
            Console.WriteLine("[REDACTED] Fictional presentation effect. No classified information is being revealed.");
        return 0;
    }

    private static int ShowTrace(ContentCatalog catalog, string[] args)
    {
        if (args.Length < 2) return Unknown("trace (expected: trace <incident-id>)");
        var entity = args[1].EndsWith("/Government", StringComparison.OrdinalIgnoreCase) ? args[1].Split('/')[0] : args[1];
        var trace = catalog.GetBlame(entity);
        if (trace.Count == 0)
        {
            Console.Error.WriteLine($"Incident not found: {args[1]}");
            return 1;
        }

        Console.WriteLine("VIRTUAL TRACE — interpretive links, not git blame of source lines.");
        foreach (var commit in trace)
        {
            var tracedIncident = catalog.FindById(commit.IncidentId)!;
            Console.WriteLine($"{commit.Date} {commit.Hash} {tracedIncident.Title}");
            Console.WriteLine($"  Source file: {commit.SourcePath ?? "not recorded"}");
            Console.WriteLine($"  GOV standards: {(tracedIncident.Satire!.Standards.Count == 0 ? "none" : string.Join(", ", tracedIncident.Satire.Standards))}");
        }
        return 0;
    }

    private static int ShowDiagnostics(ContentCatalog catalog, string[] args)
    {
        var countryId = args.Length > 1 && !args[1].StartsWith("--", StringComparison.Ordinal) ? args[1] : null;
        var incidents = string.IsNullOrWhiteSpace(countryId) ? catalog.Incidents : catalog.GetByCountry(countryId);
        Console.WriteLine("GOV DOMAIN DIAGNOSTICS — satirical records; not compiler errors.");
        foreach (var incident in incidents.OrderBy(item => item.Date))
        {
            if (incident.Satire is null) continue;
            var standard = incident.Satire.Standards.FirstOrDefault() ?? "unmapped";
            Console.WriteLine($"{incident.Satire.DiagnosticId} {incident.Satire.Severity} (ignored by technical build policy) [{incident.Id}/{standard}]");
            Console.WriteLine($"  {incident.Satire.DiagnosticMessage}");
        }
        return 0;
    }

    private static int ListStandards(ContentCatalog catalog, string[] args)
    {
        if (args.Length < 2 || args[1] != "list") return Unknown("standards (expected: standards list)");
        foreach (var standard in catalog.Standards.OrderBy(item => item.Id, StringComparer.Ordinal))
            Console.WriteLine($"{standard.Id} [{standard.Country}] {standard.Title} — {standard.FilePath}");
        return 0;
    }

    private static int ManageTranslations(ContentCatalog catalog, string[] args)
    {
        if (args.Length > 1 && args[1] == "status")
        {
            foreach (var locale in WebsiteTranslations.GetStatus(catalog.WebsiteLocales))
                Console.WriteLine($"{locale.Locale,-12} {locale.NativeName,-20} {locale.Translated}/{locale.Total} website strings");
            Console.WriteLine("Missing or blank translations fall back to English. Developer output always remains English.");
            return 0;
        }
        if (args.Length < 3 || args[1] != "new") return Unknown("translations (expected: translations status or translations new <locale> --name NAME --english-name NAME)");
        var name = ReadOption(args, "--name") ?? throw new ArgumentException("--name is required, for example Français.");
        var englishName = ReadOption(args, "--english-name") ?? throw new ArgumentException("--english-name is required, for example French.");
        var path = WebsiteTranslations.CreateTemplate(catalog, args[2], name, englishName, ReadOption(args, "--direction") ?? "ltr");
        Console.WriteLine($"Created {Path.GetRelativePath(catalog.RepositoryRoot, path)}. Fill in any values; blank values use English.");
        Console.WriteLine("Then run validate and submit the language file in a pull request. See docs/contributing/translations.md.");
        return 0;
    }

    private static int ShowBuildReport(string root)
    {
        var reportPath = Path.Combine(root, "publish-data", "build-report.json");
        if (!File.Exists(reportPath))
        {
            Console.WriteLine("No published build report is available. Run 'worldgov export' after a build.");
            return 0;
        }
        var report = JsonSerializer.Deserialize<BuildReport>(File.ReadAllText(reportPath), new JsonSerializerOptions(JsonSerializerDefaults.Web));
        if (report is null)
        {
            Console.Error.WriteLine("The published build report is invalid.");
            return 1;
        }
        Console.WriteLine($"Technical build: {report.BuildStatus} ({report.StatusSource})");
        Console.WriteLine($"GOV domain diagnostics registered: {report.RegisteredDiagnostics} — {report.DiagnosticStatusLabel}");
        return 0;
    }

    private static int RunRealBlame(string root, string[] args)
    {
        if (args.Length < 2) return Unknown("real-blame (expected: real-blame <repository-relative-file>)");
        var target = Path.GetFullPath(Path.Combine(root, args[1]));
        var rootPrefix = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!target.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine("Path must remain inside the repository.");
            return 1;
        }
        var relative = Path.GetRelativePath(root, target).Replace(Path.DirectorySeparatorChar, '/');
        return RunGit(root, ["blame", "--", relative]);
    }

    private static int RunGit(string root, IReadOnlyList<string> arguments)
    {
        using var process = new Process
        {
            StartInfo = new ProcessStartInfo("git")
            {
                WorkingDirectory = root,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };
        foreach (var argument in arguments) process.StartInfo.ArgumentList.Add(argument);
        try
        {
            process.Start();
            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit();
            if (output.Length > 0) Console.WriteLine(output.TrimEnd());
            if (error.Length > 0) Console.Error.WriteLine(error.TrimEnd());
            return process.ExitCode;
        }
        catch (Exception exception) when (exception is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            Console.Error.WriteLine($"Could not run authentic git history: {exception.Message}");
            return 1;
        }
    }

    private static void PrintFacts(ContentCatalog catalog, GovernmentIncident incident)
    {
        Console.WriteLine($"{incident.Date.DisplayText} · {incident.Title} [{incident.Id}]");
        Console.WriteLine($"Country: {incident.Country} | Category: {incident.Category} | Evidence: {incident.Historical.EvidenceStatus}");
        Console.WriteLine("HISTORICAL FACTS");
        Console.WriteLine(incident.Historical.Summary);
        if (!string.IsNullOrWhiteSpace(incident.Historical.Uncertainty)) Console.WriteLine($"Uncertainty: {incident.Historical.Uncertainty}");
        Console.WriteLine("SOURCES");
        foreach (var sourceId in incident.Historical.Sources)
        {
            var source = catalog.FindSource(sourceId);
            if (source is not null) Console.WriteLine($"- {source.Title} — {source.Url} [{source.Id}]");
        }
    }

    private static bool YearOverlaps(HistoricalDate date, int year) =>
        date.StartYear is int start && year >= start && year <= (date.EndYear ?? start);

    private static void PrintSatire(GovernmentIncident incident)
    {
        foreach (var item in incident.Interpretations ?? [])
            Console.WriteLine($"FICTION {item.Id} ({item.Kind}, {item.Form}): {item.Text}");
        if (incident.Satire is null) return;
        Console.WriteLine("SATIRICAL IMPLEMENTATION (FICTION)");
        Console.WriteLine($"Simulated commit: {incident.Satire.CommitMessage}");
        Console.WriteLine($"{incident.Satire.DiagnosticId} {incident.Satire.Severity}: {incident.Satire.DiagnosticMessage}");
        Console.WriteLine($"Standards: {(incident.Satire.Standards.Count == 0 ? "none" : string.Join(", ", incident.Satire.Standards))}");
        Console.WriteLine("This is a historical simulation, not an authentic Git commit or historical quotation.");
    }

    private static int Unknown(string command)
    {
        Console.Error.WriteLine($"Unknown or incomplete command: {command}");
        PrintHelp();
        return 2;
    }

    private static string? ReadOption(string[] args, string option)
    {
        for (var index = 0; index < args.Length; index++)
            if (string.Equals(args[index], option, StringComparison.OrdinalIgnoreCase))
            {
                if (index + 1 == args.Length || args[index + 1].StartsWith("--", StringComparison.Ordinal))
                    throw new ArgumentException($"{option} requires a value.");
                return args[index + 1];
            }
        return null;
    }

    private static void PrintHelp()
    {
        Console.WriteLine("World.GOV CLI — sourced history and clearly labeled satire");
        Console.WriteLine("  submission inspect PUBLICATION [PROFILE PLAN LOCK [SOURCE DESCRIPTOR]] < proposal.json");
        Console.WriteLine("  submission replay PUBLICATION JOURNAL [PROFILE PLAN LOCK [SOURCE DESCRIPTOR]] < proposal.json");
        Console.WriteLine("  worldgov content migrations list|dry-run|apply|restore [--source PATH --descriptor FILE --plan FILE --lock FILE] [--pack-store PATH --backup-sha256 HEX]");
        Console.WriteLine("  worldgov community preview NAME FILE_OR_DIRECTORY [...]  (private data-only drafts)");
        Console.WriteLine("  worldgov community locale FILE");
        Console.WriteLine("  worldgov community record PUBLICATION_ID FILE");
        Console.WriteLine("  worldgov content profiles resolve|validate|export --profile NAME --plan FILE [--lock FILE] [--source PATH --descriptor FILE] [--output .artifacts/NAME]");
        Console.WriteLine("  Local validate/export can select DE with --content-root PATH --content-sha256 HEX");
        Console.WriteLine("  Or select an enabled installation with --pack-store PATH --pack-sha256 HEX");
        Console.WriteLine("  worldgov content packs inspect|validate|install --source PATH --descriptor FILE [--pack-sha256 HEX] [--pack-store PATH]");
        Console.WriteLine("  worldgov content packs list|status|enable|disable --pack-store PATH [--pack-sha256 HEX]");
        Console.WriteLine("  worldgov validate [--root PATH]");
        Console.WriteLine("  worldgov content generate <minimal|small|medium|large|extreme> [--seed N]");
        Console.WriteLine("  worldgov content validate-fixture --fixture PATH");
        Console.WriteLine("  worldgov content benchmark --fixture PATH");
        Console.WriteLine("  worldgov content benchmark-government WORKLOAD --fixture PATH");
        Console.WriteLine("  worldgov content benchmark-constitutions");
        Console.WriteLine("  worldgov content validate-country <id> [--root PATH]");
        Console.WriteLine("  worldgov content check-canonical --archive PATH");
        Console.WriteLine("  worldgov federation demo [--seed N]");
        Console.WriteLine("  worldgov federation multiverse [--seed N]");
        Console.WriteLine("  worldgov federation benchmark [--seed N]");
        Console.WriteLine("  worldgov export [--root PATH] [--output PATH] [--build-status succeeded|failed]");
        Console.WriteLine("  worldgov countries list [--root PATH]");
        Console.WriteLine("  worldgov incident show <id> [--view developer] [--root PATH]");
        Console.WriteLine("  worldgov history [country-id] [--year YYYY] [--include-classified] [--root PATH]");
        Console.WriteLine("  worldgov history <country-id> --at YYYY[-MM-DD] [--root PATH]");
        Console.WriteLine("  worldgov historical compare <country-id> --from DATE --to DATE [--root PATH]");
        Console.WriteLine("  worldgov historical checkout <country-id> --at DATE [--root PATH]");
        Console.WriteLine("  worldgov compile|dependencies COUNTRY --at DATE [--root PATH]");
        Console.WriteLine("  worldgov diff COUNTRY@DATE COUNTRY@DATE [--root PATH]");
        Console.WriteLine("  worldgov virtual log|tag|fork|merge|revert|cherry-pick COUNTRY [--root PATH]");
        Console.WriteLine("  worldgov virtual show COUNTRY INCIDENT-ID|SIM-ID [--root PATH]");
        Console.WriteLine("  worldgov virtual bisect COUNTRY KIND:ID [--root PATH]");
        Console.WriteLine("  worldgov virtual graph|blame|checkout (aliases of existing historical commands)");
        Console.WriteLine("  worldgov graph KIND:ID [--direction both|incoming|outgoing] [--depth N] [--page N]");
        Console.WriteLine("      [--type TYPE] [--evidence STATUS] [--cross-country] [--reviewed-only] [--json] [--root PATH]");
        Console.WriteLine("  worldgov blame <incident-id|country-id|COUNTRY/Government> [--root PATH]");
        Console.WriteLine("  worldgov trace <incident-id> [--root PATH]");
        Console.WriteLine("  worldgov diagnostics [country-id] [--root PATH]");
        Console.WriteLine("  worldgov standards list [--root PATH]");
        Console.WriteLine("  worldgov translations status [--root PATH]");
        Console.WriteLine("  worldgov translations new <locale> --name NAME --english-name NAME [--direction ltr|rtl] [--root PATH]");
        Console.WriteLine("  worldgov build-report [--root PATH]");
        Console.WriteLine("  worldgov real-history [--root PATH]      authentic local git log");
        Console.WriteLine("  worldgov government status|validate|agencies list|agency show ID|patterns list");
        Console.WriteLine("  worldgov government bootstrap [--dry-run] [--state PATH]");
        Console.WriteLine("  worldgov government scenario list|run ID [--dry-run] [--state PATH]");
        Console.WriteLine("  worldgov government economy --dry-run");
        Console.WriteLine("  worldgov government schedule-v1 original|expanded 17|101|202|303 --dry-run");
        Console.WriteLine("  worldgov government service-v1 INPUT [--pause MAS|MPTS|MDT] --dry-run");
        Console.WriteLine("  worldgov government permit-v1 brief|register|recurring --dry-run");
        Console.WriteLine("  worldgov government constitution legislation --dry-run");
        Console.WriteLine("  worldgov government constitution list|run ID [--dry-run] [--state LOCAL-PATH]");
        Console.WriteLine("  worldgov government run [--agency ID|--all] [--dry-run] [--state PATH]");
        Console.WriteLine("  worldgov government tick [--dry-run] [--at ISO_TIMESTAMP] [--agency ID] [--state PATH]");
        Console.WriteLine("  worldgov government remote initialize|migrate|pull|run|publish|forks|observe [--state PATH] [--allow-write]");
        Console.WriteLine("  worldgov government observe --events PATH [--dry-run] [--state PATH]");
        Console.WriteLine("  worldgov government state initialize|initialize-canonical --state PATH");
        Console.WriteLine("  worldgov government state backup --state PATH --output DIRECTORY");
        Console.WriteLine("  worldgov government state restore --archive DIRECTORY --state NEW_PATH");
        Console.WriteLine("  worldgov government verify-publication --state PATH --data DIRECTORY [--demonstration]");
        Console.WriteLine("  worldgov government cases list|case show ID|reports list|investigations list|state inspect|payloads list [--state PATH]");
        Console.WriteLine("  worldgov export --government-state PATH --output PATH");
        Console.WriteLine("  worldgov ecosystem validate CONTENT_GIT_ROOT [--working-tree] [--save NAME]");
        Console.WriteLine("  worldgov ecosystem export NAME [--build-status succeeded] [--government-state FILE]");
        Console.WriteLine("  worldgov ecosystem preview-editorial NAME [--government-state FILE]");
        Console.WriteLine("  worldgov research inventory EXPERIMENTS_GIT_ROOT");
        Console.WriteLine("  worldgov research validate FILE | research preview FILE NAME [trusted | PROFILE PLAN LOCK [SOURCE DESCRIPTOR]]");
        Console.WriteLine("  worldgov real-blame <file> [--root PATH] authentic local git blame");
    }
}
