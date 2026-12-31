using System.Globalization;
using System.Text.Json;
using World.GOV.Core.Government;
using World.GOV.Tooling;

namespace World.GOV.Cli;

internal static class GovernmentCommand
{
    public static int Run(ContentCatalog content, string[] args)
    {
        if (args.ElementAtOrDefault(1) == "schedule-v1")
        {
            if (args.Length != 5 || args[2] is not ("original" or "expanded") ||
                !int.TryParse(args[3], NumberStyles.None, CultureInfo.InvariantCulture, out int seed) || args[4] != "--dry-run")
                throw new ArgumentException("Use schedule-v1 original|expanded SEED --dry-run.");
            Print(ScheduleRehearsal.Compare(content.RepositoryRoot, args[2] == "expanded", seed));
            return 0;
        }
        if (args.ElementAtOrDefault(1) == "service-v1")
        {
            if (args.Length is not (4 or 6) || args[^1] != "--dry-run" || args.Length == 6 && args[3] != "--pause")
                throw new ArgumentException("Use service-v1 INPUT [--pause OFFICE] --dry-run.");
            var local = GovernmentCatalog.LoadServiceV1(content.RepositoryRoot, args[2], args.Length == 6 ? [args[4]] : []);
            var review = ServiceReview.Demonstrate(local);
            Print(new { registration = "service-v1", input = args[2], intake = review.Cases.Count == 0 ? "Paused" : "Admitted",
                roster = GovernmentProjection.Create(local, review, PermitReview.Start)["agencies.json"], review });
            return 0;
        }
        if (args.ElementAtOrDefault(1) == "permit-v1")
        {
            if (args.Length != 4 || args[3] != "--dry-run")
                throw new ArgumentException("Use permit-v1 brief|register|recurring --dry-run.");
            var local = GovernmentCatalog.LoadPermitV1(content.RepositoryRoot, args[2]);
            Print(new { registration = "permit-v1", request = args[2], review = PermitReview.Demonstrate(local) });
            return 0;
        }
        var catalog = GovernmentCatalog.Load(content.RepositoryRoot);
        catalog.ThrowIfInvalid();
        if (!catalog.Available) throw new InvalidOperationException("No government configuration is installed.");
        if (args.ElementAtOrDefault(1) == "remote") return GovernmentRemoteCommand.RunAsync(content, catalog, args).GetAwaiter().GetResult();
        string? Option(string option)
        {
            var index = Array.IndexOf(args, option);
            return index < 0 ? null : index + 1 < args.Length && !args[index + 1].StartsWith("--", StringComparison.Ordinal)
                ? args[index + 1] : throw new ArgumentException($"{option} requires a value.");
        }
        var command = args.ElementAtOrDefault(1) ?? "status";
        var subcommand = args.ElementAtOrDefault(2);
        if (command == "evaluate-counter")
        {
            if (args.Length != 3 || args[2] != "--dry-run" || !Console.IsInputRedirected)
                throw new ArgumentException("Supply one counter candidate on stdin with --dry-run.");
            var buffer = new char[8193];
            var count = Console.In.ReadBlock(buffer, 0, buffer.Length);
            if (count == buffer.Length) throw new InvalidDataException("Candidate exceeds limit.");
            var candidate = JsonSerializer.Deserialize<CounterCandidate>(buffer.AsSpan(0, count), GovernmentCatalog.JsonOptions)
                ?? throw new InvalidDataException("Missing candidate.");
            Print(new { candidate, digest = CounterPolicyReview.Evaluate(catalog, candidate), status = "validated proposal" });
            return 0;
        }
        if (command == "economy")
        {
            if (args.Length != 3 || subcommand != "--dry-run")
                throw new ArgumentException("Economy requires --dry-run alone. Saved state is unavailable.");
            Print(EconomicRuntime.Demonstrate(catalog));
            return 0;
        }
        if (args.Contains("--dry-run", StringComparer.Ordinal) && command is not "bootstrap" and not "scenario" and not "tick" and not "run" and not "observe" and not "constitution")
            throw new ArgumentException("--dry-run is supported for bootstrap, scenario run, constitution run, run, tick and observe.");
        if (command == "constitution" && subcommand == "legislation")
        {
            if (args.Length != 4 || args[3] != "--dry-run")
                throw new ArgumentException("Legislation requires --dry-run alone. Saved state is unavailable.");
            Print(LegislativeRuntime.Demonstrate(catalog));
            return 0;
        }
        var explicitState = Option("--state");
        var statePath = Path.GetFullPath(explicitState ?? Path.Combine(content.RepositoryRoot, ".artifacts", "government",
            command == "constitution" ? "constitution-local.json" : "state.json"));
        var store = new GovernmentStateStore(statePath, Path.Combine(content.RepositoryRoot, "schemas", "government-state-v1.schema.json"), catalog);
        var state = store.Load();
        void Print(object value) => Console.WriteLine(JsonSerializer.Serialize(value, GovernmentCatalog.JsonOptions));
        switch (command, subcommand)
        {
            case ("status", _):
                Print(new { enabled = catalog.Configuration.Enabled, catalog.Configuration.ScheduledOperations, catalog.Configuration.RepositoryObservations,
                    catalog.Configuration.GitHubWrites, catalog.Configuration.WebsitePublication,
                    executive = catalog.Configuration.Executive.Holder, agencies = catalog.Agencies.Count,
                    state.Revision, state.LastRunAt, cases = state.Cases.Count, pending = state.Pending.Count }); return 0;
            case ("validate", _): Console.WriteLine("Government configuration and state validation passed."); return 0;
            case ("agencies", "list"): Print(catalog.Agencies); return 0;
            case ("agency", "show"): Print(catalog.Agencies.SingleOrDefault(x => x.Id.Equals(args.ElementAtOrDefault(3), StringComparison.OrdinalIgnoreCase)) ?? throw new ArgumentException("Unknown agency.")); return 0;
            case ("patterns", "list"): Print(catalog.Patterns); return 0;
            case ("scenario", "list"): Print(catalog.Scenarios); return 0;
            case ("constitution", "list"):
                Print(catalog.ConstitutionalScenarios.Select(x => new { x.Id, x.Title, systems = x.Opening.Systems, steps = x.Commands.Count }));
                return 0;
            case ("constitution", "run"):
                var id = args.ElementAtOrDefault(3) ?? throw new ArgumentException("Constitutional scenario id required.");
                var simulation = catalog.ConstitutionalScenarios.SingleOrDefault(x => x.Id == id) ??
                    throw new ArgumentException($"Unknown constitutional scenario: {id}");
                var run = new GovernmentEngine(catalog).Run(state, id, new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), demonstration: true);
                var constitutionalPreview = explicitState is null || args.Contains("--dry-run", StringComparer.Ordinal);
                if (!constitutionalPreview && (run.Operations > 0 || run.State.Cases.Count != state.Cases.Count)) store.Save(run.State, state.Revision);
                Print(new { simulation.Id, run.Operations, preview = constitutionalPreview, transitions = run.State.Audit
                    .Where(x => x.Event.CaseId == simulation.CaseId).OrderBy(x => x.Event.Depth).Select(x => x.ConstitutionalTransition),
                    pending = run.State.Pending.Count(x => x.CaseId == simulation.CaseId) });
                return 0;
            case ("cases", "list"): Print(state.Cases); return 0;
            case ("case", "show"): Print(state.Cases.SingleOrDefault(x => x.Id.Equals(args.ElementAtOrDefault(3), StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.PublicReference, args.ElementAtOrDefault(3), StringComparison.OrdinalIgnoreCase)) ?? throw new ArgumentException("Unknown case.")); return 0;
            case ("investigations", "list"): Print(state.Cases.Where(x => x.ParticipatingAgencies.Contains("DIA"))); return 0;
            case ("reports", "list"): Print(state.Reports); return 0;
            case ("payloads", "list"): Print(state.Outbox); return 0;
            case ("state", "inspect"): Print(state); return 0;
            case ("observe", _):
                var eventPath = Option("--events") ?? throw new ArgumentException("--events requires a local GitHub Events API JSON snapshot.");
                if (new FileInfo(eventPath).Length > GovernmentEventIntake.MaximumPayloadBytes) throw new ArgumentException("Event snapshot exceeds 2 MB.");
                var events = GovernmentEventIntake.Normalize(File.ReadAllText(eventPath), catalog.Configuration);
                var preview = args.Contains("--dry-run", StringComparer.Ordinal);
                var observedRun = GovernmentEventIntake.Run(catalog, state, events, DateTimeOffset.UtcNow, preview);
                var observedState = preview ? observedRun.State : store.Save(observedRun.State, state.Revision);
                Print(new { observedRun.Status, observedRun.Operations, dryRun = preview, observations = observedState.Observations.Count, observedState.Revision }); return 0;
            case ("state", "initialize"):
                if (File.Exists(statePath)) throw new InvalidOperationException("State already exists; initialization refuses to overwrite it.");
                store.Save(new(), 0, preserveRevision: true);
                Console.WriteLine($"Initialized empty version 1 state at {statePath}."); return 0;
            case ("state", "initialize-canonical"):
                if (File.Exists(statePath))
                {
                    if (state.CanonicalRepository != catalog.Configuration.Repository) throw new InvalidOperationException("Existing state is not canonical for this repository; refusing replacement.");
                    Print(new { status = "Already initialized", state.Revision }); return 0;
                }
                var initialized = GovernmentInitialization.Create(catalog, DateTimeOffset.UtcNow);
                store.Save(initialized, 0, preserveRevision: true);
                Print(new { status = "Initialized dormant canonical state", initialized.Revision, cases = initialized.Cases.Count }); return 0;
            case ("state", "backup"):
                if (!File.Exists(statePath)) throw new FileNotFoundException("State does not exist.", statePath);
                GovernmentArchiveStore.Write(Option("--output") ?? throw new ArgumentException("--output requires a backup directory."), state, catalog,
                    Path.Combine(content.RepositoryRoot, "schemas", "government-state-v1.schema.json"));
                Print(new { status = "Verified archive backup", state.Revision }); return 0;
            case ("state", "restore"):
                if (File.Exists(statePath)) throw new InvalidOperationException("Restore requires a new destination; existing state is never overwritten.");
                var restored = GovernmentArchiveStore.Read(Option("--archive") ?? throw new ArgumentException("--archive requires a backup directory."), catalog,
                    Path.Combine(content.RepositoryRoot, "schemas", "government-state-v1.schema.json"));
                store.Save(restored, 0, preserveRevision: true);
                Print(new { status = "Verified archive restored", restored.Revision }); return 0;
            case ("export", _):
                if (Option("--state") is not null && !File.Exists(statePath)) throw new FileNotFoundException("The requested government state does not exist.", statePath);
                Console.WriteLine(StaticSiteExporter.Export(content, Option("--output"), null, File.Exists(statePath) ? statePath : null)); return 0;
            case ("verify-publication", _):
                if (!File.Exists(statePath)) throw new FileNotFoundException("Verification requires explicit saved state.", statePath);
                GovernmentPublicationVerifier.Verify(Option("--data") ?? throw new ArgumentException("--data requires a public data directory."), catalog, state,
                    requireCanonical: !args.Contains("--demonstration", StringComparer.Ordinal));
                Print(new { status = "Verified complete public projection", state.Revision, cases = state.Cases.Count, reports = state.Reports.Count }); return 0;
            case ("bootstrap", _):
            case ("scenario", "run"):
            case ("tick", _):
            case ("run", _):
                var scenario = command == "bootstrap" ? "bootstrap" : command == "scenario" ? args.ElementAtOrDefault(3) ?? throw new ArgumentException("Scenario id required.") : null;
                if (scenario is not null && state.CanonicalRepository is not null)
                    throw new InvalidOperationException("Demonstration commands require a separate demonstration state file. Canonical bootstrap belongs to the initializer.");
                // Explicit local scenarios are demonstrations; autonomous run obeys the global kill switch.
                var epoch = Option("--at") ?? (command is "tick" or "run" ? DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture) : "2026-01-01T00:00:00Z");
                if (!DateTimeOffset.TryParse(epoch, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var at)) throw new ArgumentException("--at requires an ISO timestamp.");
                using (var cancellation = new CancellationTokenSource())
                {
                    ConsoleCancelEventHandler onCancel = (_, e) => { e.Cancel = true; cancellation.Cancel(); };
                    Console.CancelKeyPress += onCancel;
                    try
                    {
                        var dryRun = args.Contains("--dry-run", StringComparer.Ordinal);
                        var result = command == "tick" ? GovernmentScheduler.Run(catalog, state, at,
                            preview: dryRun, agency: Option("--agency")?.ToUpperInvariant(), cancellationToken: cancellation.Token) :
                            new GovernmentEngine(catalog).Run(state, scenario, at, demonstration: scenario is not null,
                                agencyFilter: Option("--agency")?.ToUpperInvariant(), cancellationToken: cancellation.Token);
                        var saved = dryRun ? result.State : store.Save(result.State, state.Revision);
                        Print(new { result.Status, result.Operations, dryRun, saved.Revision, cases = saved.Cases.Count,
                            pending = saved.Pending.Count, publicationPayloads = saved.Outbox,
                            externalWrites = false, note = "Fictional outcomes; actual execution completed locally." });
                    }
                    finally { Console.CancelKeyPress -= onCancel; }
                }
                return 0;
            default: throw new ArgumentException("Unknown government command. Run help for supported commands.");
        }
    }
}
