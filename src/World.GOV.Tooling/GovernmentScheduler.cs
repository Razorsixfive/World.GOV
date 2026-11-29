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
        if (!preview && !catalog.Configuration.Enabled)
            return new(state, 0, "Scheduled operations disabled");
        if (!preview && !catalog.Configuration.ScheduledOperations)
            return includeBootstrap ? new GovernmentEngine(catalog).Run(state, "bootstrap", at, cancellationToken: cancellationToken) :
                new(state, 0, "Scheduled operations disabled");
        var utc = at.UtcDateTime;
        var seeds = new List<ScenarioCase>();
        if (includeBootstrap) seeds.AddRange(catalog.Scenarios.Single(x => x.Id == "bootstrap").Cases);
        foreach (var item in catalog.Agencies.Where(x => x.Enabled && (agency is null || x.Id == agency)))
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
                seeds.Add(new(id, $"{item.Id} {schedule.Cadence} administrative review — {period}",
                    "Scheduled fictional review. No observation about real individuals is implied.", item.Id, schedule.EventType,
                    preview ? "Seeded demonstration" : "Fictional simulation"));
            }
        // Use the same engine and limits, without persisting generated configuration.
        const string scenarioId = "scheduled-review";
        if (catalog.Scenarios.Any(x => x.Id == scenarioId)) throw new InvalidOperationException("Reserved scheduler scenario id.");
        catalog.Scenarios.Add(new(1, scenarioId, "Generated period review", seeds));
        try
        {
            return new GovernmentEngine(catalog).Run(state, scenarioId, at, demonstration: preview,
                agencyFilter: agency, cancellationToken: cancellationToken);
        }
        finally { catalog.Scenarios.RemoveAll(x => x.Id == scenarioId); }
    }
}
