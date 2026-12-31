using System.Diagnostics;
using System.Text.Json;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public sealed record GovernmentRun(GovernmentState State, int Operations, string Status);

public sealed class GovernmentEngine(GovernmentCatalog catalog, OperationRegistry? operations = null)
{
    private readonly OperationRegistry _operations = operations ?? catalog.CreateOperations();

    internal static bool CanRoute(GovernmentConfiguration config, AgencyManifest agency, AdministrativeEvent message) =>
        agency.Enabled && message.Depth <= config.Limits.MessageDepth &&
        (config.InterdepartmentalOperations || message.Sender == "EXECUTIVE" || message.Sender == message.Recipient);

    public GovernmentRun Run(GovernmentState input, string? scenarioId, DateTimeOffset at,
        bool demonstration = false, string? agencyFilter = null, CancellationToken cancellationToken = default) =>
        Run(input, scenarioId, at, demonstration, agencyFilter, cancellationToken, null);

    internal GovernmentRun RunPrivateReview(GovernmentState input, ScenarioCase seed, DateTimeOffset at,
        CancellationToken cancellationToken)
    {
        if (input.CanonicalRepository is not null || input.Pending.Count != 0)
            throw new InvalidOperationException("Private reviews require isolated local state with an empty queue.");
        return Run(input, null, at, true, null, cancellationToken, seed);
    }

    internal GovernmentRun Tick(GovernmentState input, DateTimeOffset at, ScheduleSession session, CancellationToken token) =>
        Run(input, null, at, true, null, token, null, session);

    private GovernmentRun Run(GovernmentState input, string? scenarioId, DateTimeOffset at,
        bool demonstration, string? agencyFilter, CancellationToken cancellationToken, ScenarioCase? privateReview, ScheduleSession? schedule = null)
    {
        catalog.ThrowIfInvalid();
        if ((catalog.Permit is not null || catalog.Service is not null) && (scenarioId is not null || !demonstration))
            throw new InvalidOperationException("This registration accepts only private reviews.");
        GovernmentStateStore.Validate(input, catalog, allowUnassignedReferences: true);
        // All changes are detached; cancellation or failure cannot partially mutate caller state.
        var state = JsonSerializer.Deserialize<GovernmentState>(JsonSerializer.Serialize(input, GovernmentCatalog.JsonOptions), GovernmentCatalog.JsonOptions)!;
        var config = catalog.Configuration;
        if (!config.Enabled && !demonstration) return new(state, 0, "Disabled");
        if (agencyFilter is not null && !catalog.Agencies.Any(x => x.Id == agencyFilter)) throw new ArgumentException("Unknown agency filter.");
        var limits = schedule?.Limits ?? config.Limits;
        var constitutional = catalog.ConstitutionalScenarios.SingleOrDefault(x => x.Id == scenarioId);
        if (constitutional is not null && (!demonstration || state.CanonicalRepository is not null))
            throw new InvalidOperationException("Constitutional simulations require explicit local demonstration state.");
        if (scenarioId is not null || privateReview is not null || schedule is not null)
        {
            IReadOnlyList<ScenarioCase> seeds = schedule is not null ? schedule.Intake : privateReview is not null ? [privateReview] : constitutional is null
                ? (catalog.Scenarios.SingleOrDefault(x => x.Id == scenarioId) ?? throw new ArgumentException($"Unknown scenario: {scenarioId}")).Cases
                : [new(constitutional.CaseId, constitutional.Title, "Review the fictional constitutional transition.",
                    ConstitutionalRuntime.Agency, ConstitutionalRuntime.Operation, ConstitutionalRuntime.Origin)
                { Patterns = constitutional.Patterns, HistoricalIncidents = constitutional.HistoricalIncidents }];
            var newCases = seeds.Where(x => state.Cases.All(y => y.Id != x.Id)).ToArray();
            if (newCases.Length > limits.CasesPerRun || state.Pending.Count + newCases.Length > limits.PendingMessages)
                throw new InvalidOperationException("Scenario exceeds actual case or queue limits.");
            foreach (var seed in newCases)
            {
                if (agencyFilter is not null && seed.Agency != agencyFilter) continue;
                if (!catalog.Agencies.Single(x => x.Id == seed.Agency).Enabled) continue;
                if (catalog.CounterEnabled && !CounterReviews.Admit(catalog, seed.Id)) continue;
                var deadline = at.AddYears(1);
                state.Cases.Add(new()
                {
                    Id = seed.Id, Title = seed.Title, OriginalProblem = seed.Problem, CreatedAt = at,
                    OriginalDeadline = deadline, CurrentDeadline = deadline, AssignedAgency = seed.Agency,
                    Patterns = seed.Patterns, HistoricalIncidents = seed.HistoricalIncidents,
                    Procurement = seed.Procurement is null ? null : new(seed.Procurement, []),
                    ApprovedForPublicRelease = constitutional is null && privateReview is null,
                    Origin = state.CanonicalRepository is not null && seed.Origin == "Seeded demonstration" ? "Fictional simulation" : seed.Origin
                });
                state.Pending.Add(new(StableId(seed.Id, "initial"), seed.EventType, "EXECUTIVE", seed.Agency, at, seed.Id, seed.Id, null, 0));
            }
        }
        state = GovernmentCaseReferences.Assign(state);
        schedule?.Order(state.Pending);
        var choices = CounterPolicyReview.Prioritize(catalog, state, at, agencyFilter);
        var processed = state.ProcessedEvents.ToHashSet(StringComparer.Ordinal);
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var clock = Stopwatch.StartNew();
        var completed = 0;
        // One pass over deferred messages avoids a disabled recipient blocking other agencies.
        var deferred = new List<AdministrativeEvent>();
        while (state.Pending.Count > 0 && completed < Math.Min(limits.OperationsPerRun, limits.ReportsPerRun))
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (clock.Elapsed.TotalSeconds >= limits.DurationSeconds) break;
            var message = state.Pending[0];
            state.Pending.RemoveAt(0);
            if (processed.Contains(message.Id)) continue;
            // A renewal may never overtake a deferred repair test.
            if (catalog.CounterEnabled && (CounterReviews.Blocked(message, deferred, state.Pending) ||
                    message.Type == "access.open" && state.Pending.Count + deferred.Count + 2 > limits.PendingMessages) ||
                catalog.Service is not null && deferred.Count != 0 || schedule?.Blocked(message, deferred, state.Pending.Count) == true)
            {
                deferred.Add(message);
                continue;
            }
            var agency = catalog.Agencies.Single(x => x.Id == message.Recipient);
            var localConstitutionalReview = message.Type == ConstitutionalRuntime.Operation;
            if ((localConstitutionalReview ? constitutional?.CaseId != message.CaseId : constitutional is not null) ||
                (message.ScheduledForLater && message.At > at) || !CanRoute(config, agency, message) ||
                (agencyFilter is not null && agency.Id != agencyFilter) ||
                counts.GetValueOrDefault(agency.Id) >= agency.OperationsPerRun)
            {
                deferred.Add(message);
                continue;
            }
            var route = agency.Subscriptions.Single(x => x.EventType == message.Type);
            if (schedule is not null) route = schedule.Resolve(state, message, route);
            var index = state.Cases.FindIndex(x => x.Id == message.CaseId);
            var original = state.Cases[index];
            var context = new OperationContext(original, message);
            if (localConstitutionalReview)
            {
                var transition = catalog.ConstitutionalTimelines[original.Id][message.Depth];
                // Returned state must not share mutable JSON collections with the reviewed catalog.
                var receipt = JsonSerializer.Deserialize<ConstitutionalTransition>(
                    JsonSerializer.SerializeToUtf8Bytes(transition, GovernmentCatalog.JsonOptions), GovernmentCatalog.JsonOptions);
                context = context with { ConstitutionalTransition = receipt };
            }
            var permit = catalog.Permit is not null || schedule?.Permit(message) == true ||
                catalog.CounterEnabled && CounterReviews.IsPermit(message.CaseId);
            if (permit || catalog.CounterEnabled && CounterReviews.Service(message.CaseId) != null || InstitutionalOperations.Handles(route.Operation))
            {
                context = context with
                {
                    History = state.Audit.Where(d => d.Event.CaseId == original.Id)
                        .OrderBy(d => d.Event.Depth).ThenBy(d => d.Event.At).ThenBy(d => d.Id, StringComparer.Ordinal).ToArray(),
                    PriorTrustReviews = route.Operation == "signal.review"
                        ? state.Audit.Where(d => d.Event.CaseId != original.Id && d.Event.At < message.At &&
                            d.Finding?.Measures.ContainsKey("Institutional trust (%)") == true)
                            .OrderByDescending(d => d.Event.At).ThenBy(d => d.Id, StringComparer.Ordinal).Select(d => d.Finding!).ToArray()
                        : [],
                    Desks = agency.IntelligenceDesks
                };
            }
            var outcome = _operations.Execute(route.Operation, context);
            // Handlers cannot change provenance, identity, publication consent or original facts.
            if (outcome.Case.Id != original.Id || outcome.Case.PublicReference != original.PublicReference || outcome.Case.Title != original.Title || outcome.Case.CreatedAt != original.CreatedAt || outcome.Case.OriginalProblem != original.OriginalProblem ||
                outcome.Case.ApprovedForPublicRelease != original.ApprovedForPublicRelease ||
                outcome.Case.Origin != original.Origin || outcome.Case.Budget.Approved != original.Budget.Approved ||
                outcome.Case.Budget.Expenditure != original.Budget.Expenditure || outcome.Case.OriginalDeadline != original.OriginalDeadline)
                throw new InvalidOperationException("Operation attempted to rewrite protected case data.");
            if (!outcome.Case.Patterns.SequenceEqual(original.Patterns) || !outcome.Case.HistoricalIncidents.SequenceEqual(original.HistoricalIncidents) ||
                original.Procurement is { } project && (outcome.Case.Procurement is not { } revisedProject ||
                    revisedProject.Plan != project.Plan || revisedProject.Completed != project.Completed ||
                    !revisedProject.History.Take(project.History.Count).SequenceEqual(project.History)) ||
                original.Procurement is null && outcome.Case.Procurement is not null)
                throw new InvalidOperationException("Operation attempted to rewrite project provenance or retained contractor history.");
            if (!outcome.Case.Funding.Take(original.Funding.Count).SequenceEqual(original.Funding) ||
                !outcome.Case.Evidence.Take(original.Evidence.Count).SequenceEqual(original.Evidence) ||
                !outcome.Case.Committees.Take(original.Committees.Count).SequenceEqual(original.Committees) ||
                !outcome.Case.Documents.Take(original.Documents.Count).SequenceEqual(original.Documents) ||
                !outcome.Case.RetentionReviews.Take(original.RetentionReviews.Count).SequenceEqual(original.RetentionReviews))
                throw new InvalidOperationException("Operation attempted to rewrite retained agency records.");
            state.Cases[index] = outcome.Case with
            {
                AssignedAgency = agency.Id,
                ParticipatingAgencies = original.ParticipatingAgencies.Append(agency.Id).Distinct().Order(StringComparer.Ordinal).ToArray(),
                Policies = original.Policies.Concat(agency.Policies).Distinct().Order(StringComparer.Ordinal).ToArray()
            };
            var attribution = choices.TryGetValue(message.Id, out var choice) ? CounterPolicyReview.Credit(choice) : "";
            var caption = CounterPolicyReview.Caption(catalog, message);
            state.Audit.Add(new(message.Id, message, route.Operation, outcome.Explanation + attribution + caption.Credit, original.Status, outcome.Case.Status, agency.Policies)
            { Finding = outcome.Finding, ConstitutionalTransition = outcome.ConstitutionalTransition });
            var report = new GovernmentReport(StableId(message.Id, "report"), original.Id, agency.Id, message.At,
                GovernmentNarrative.Headline(agency.Id, original.Title, route.Operation),
                GovernmentNarrative.Report(agency, route.Operation, message, original, outcome) + caption.Text,
                outcome.Case.Classification, original.Origin, original.ApprovedForPublicRelease);
            state.Reports.Add(report);
            if (report.ApprovedForPublicRelease)
                state.Outbox.Add(new(report.Id, report.Id, report.Title,
                    $"<!-- worldgov:{report.Id} -->\n**{agency.Id} — {agency.Name}**\n\nFictional government · {report.Origin}\n\nCase: {report.CaseId}\nClassification (fictional): {report.Classification}\n\n{report.Body}"));
            processed.Add(message.Id);
            state.ProcessedEvents.Add(message.Id);
            counts[agency.Id] = counts.GetValueOrDefault(agency.Id) + 1;
            completed++;
            schedule?.Record(agency, state.Audit[^1], report);
            if ((catalog.Service ?? schedule?.Service(message) ?? (catalog.CounterEnabled ? CounterReviews.Service(message.CaseId) : null)) is { } service)
            {
                service.Schedule(state, message);
                continue;
            }
            var nextAgency = route.NextAgency;
            var nextEvent = !permit ? route.NextEvent : PermitReview.Successor(route.Operation, outcome);
            if (localConstitutionalReview && message.Depth + 1 < catalog.ConstitutionalTimelines[original.Id].Count)
            {
                nextAgency = agency.Id;
                nextEvent = message.Type;
            }
            if (nextAgency is not null && nextEvent is not null)
            {
                if (state.Pending.Count + deferred.Count >= limits.PendingMessages) throw new InvalidOperationException("Pending queue limit exceeded; run rolled back.");
                // Keep the next message durable even when depth or per-run limits prevent execution.
                var nextAt = permit && catalog.CounterEnabled ? message.At.AddDays(1) : route.NextDay
                    ? new DateTimeOffset((message.At > at ? message.At : at).UtcDateTime.Date.AddDays(1), TimeSpan.Zero)
                    : message.At.AddSeconds(1);
                state.Pending.Add(new(StableId(message.Id, nextAgency, nextEvent), nextEvent, agency.Id,
                    nextAgency, nextAt, message.CaseId, message.CorrelationId, message.Id, message.Depth + 1) { ScheduledForLater = route.NextDay });
            }
        }
        if (schedule is not null && clock.Elapsed.TotalSeconds >= limits.DurationSeconds)
            throw new TimeoutException("Schedule tick rolled back.");
        state.Pending.AddRange(deferred);
        var changed = completed > 0 || state.Cases.Count != input.Cases.Count;
        state = state with { LastRunAt = changed ? at : input.LastRunAt };
        GovernmentStateStore.Validate(state, catalog);
        return new(state, completed, state.Pending.Count > 0 ? "Pending operations" : completed > 0 ? "Executed" : "No changes");
    }

    public static string StableId(params string[] parts) => AdministrativeIdentity.StableId(parts);
}
