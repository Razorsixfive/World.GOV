using System.Globalization;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Deterministic period keys deduplicate retries. Scheduling never pretends to be a live daemon.</summary>
public static class GovernmentScheduler
{
    public static GovernmentRun Run(GovernmentCatalog catalog, GovernmentState state, DateTimeOffset at,
        bool preview = false, string? agency = null, CancellationToken cancellationToken = default, bool includeBootstrap = false)
    {
        catalog.ThrowIfInvalid();
        // Use the period clock for new deadlines and report text as well as deduplication.
        at = at.ToUniversalTime();
        if (!preview && !catalog.Configuration.Enabled)
            return new(state, 0, "Scheduled operations disabled");
        if (!preview && !catalog.Configuration.ScheduledOperations)
            return includeBootstrap ? new GovernmentEngine(catalog).Run(state, "bootstrap", at, cancellationToken: cancellationToken) :
                new(state, 0, "Scheduled operations disabled");
        var utc = at.UtcDateTime;
        var seeds = new List<ScenarioCase>();
        var institutionalReviews = new List<ScenarioCase>();
        if (includeBootstrap) seeds.AddRange(catalog.Scenarios.Single(x => x.Id == "bootstrap").Cases);
        GovernmentCommunity.Plan? community = null;
        if (catalog.Configuration.RepositoryObservations && agency is null)
        {
            GovernmentStateStore.Validate(state, catalog);
            community = GovernmentCommunity.Prepare(catalog, state, preview);
            seeds.AddRange(community.Cases);
        }
        foreach (var (office, schedule, seed) in Period(catalog, utc, preview, agency))
            if (office.Enabled) (schedule.Scenario is null ? seeds : institutionalReviews).Add(seed);
        if (agency is null && catalog.CounterEnabled && catalog.Configuration.MonthlyCounterReviews == true)
            institutionalReviews.AddRange(CounterReviews.Monthly(catalog, utc, preview));
        // One-time reviewed intakes wait behind recurring work and retain their identity across UTC periods.
        if (agency is null && catalog.Configuration.CounterPolicy is { } policy)
            foreach (var id in policy.Intake)
                institutionalReviews.AddRange(catalog.Scenarios.Single(s => s.Id == id).Cases
                    .Where(c => CounterReviews.Admit(catalog, c.Id))
                    .Select(c => c with { Origin = preview ? "Seeded demonstration" : "Fictional simulation" }));
        // Use the same engine and limits, without persisting generated configuration.
        const string scenarioId = "scheduled-review";
        if (catalog.Scenarios.Any(x => x.Id == scenarioId)) throw new InvalidOperationException("Reserved scheduler scenario id.");
        // Legacy retries can recover excess keys only within the period. Schedule-v1 retains them explicitly.
        var capacity = Math.Max(0, Math.Min(catalog.Configuration.Limits.CasesPerRun, catalog.Configuration.Limits.PendingMessages - state.Pending.Count));
        var due = seeds.Concat(institutionalReviews).Where(x => state.Cases.All(c => c.Id != x.Id)).Take(capacity).ToArray();
        catalog.Scenarios.Add(new(1, scenarioId, "Generated period review", due));
        try
        {
            var run = new GovernmentEngine(catalog).Run(state, scenarioId, at, demonstration: preview,
                agencyFilter: agency, cancellationToken: cancellationToken);
            if (community is not null) run = run with { State = run.State with { CommunityRegistry = GovernmentCommunity.Complete(community, run.State) } };
            GovernmentStateStore.Validate(run.State, catalog);
            return run;
        }
        finally { catalog.Scenarios.RemoveAll(x => x.Id == scenarioId); }
    }

    internal static IEnumerable<(AgencyManifest Office, AgencySchedule Schedule, ScenarioCase Seed)> Period(
        GovernmentCatalog catalog, DateTime utc, bool preview, string? agency = null)
    {
        foreach (var item in catalog.Agencies.Where(x => agency is null || x.Id == agency))
            foreach (var schedule in item.Schedules)
            {
                var period = schedule.Cadence switch
                {
                    "daily" => utc.ToString("yyyyMMdd", CultureInfo.InvariantCulture),
                    "weekly" => $"{ISOWeek.GetYear(utc)}W{ISOWeek.GetWeekOfYear(utc):00}",
                    "monthly" => utc.ToString("yyyyMM", CultureInfo.InvariantCulture),
                    _ => throw new InvalidOperationException("Unsupported schedule cadence.")
                };
                var id = GovernmentEngine.StableId(item.Id, schedule.Cadence, period, schedule.EventType);
                if (schedule.Scenario is { } templateId)
                {
                    var template = catalog.Scenarios.Single(s => s.Id == templateId).Cases.Single();
                    yield return (item, schedule, template with { Id = id, Origin = preview ? "Seeded demonstration" : "Fictional simulation" });
                    continue;
                }
                yield return (item, schedule, new(id, GovernmentNarrative.ScheduledTitle(item, period),
                    "Scheduled fictional review. No observation about real individuals is implied.", item.Id, schedule.EventType,
                    preview ? "Seeded demonstration" : "Fictional simulation"));
            }
    }
}
