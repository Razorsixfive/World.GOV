using World.GOV.Core;

namespace World.GOV.Tooling;

public static partial class ContentValidator
{
    private static void ValidateHistoricalDatasets(ContentCatalog catalog, string? countryId, List<ValidationIssue> issues,
        CancellationToken cancellationToken, bool includeLocations)
    {
        foreach (var dataset in catalog.HistoricalDatasets)
        {
            if (countryId is null || dataset.CountryId.Equals(countryId, StringComparison.OrdinalIgnoreCase))
                ValidateHistoricalDataset(catalog, dataset, issues, cancellationToken, includeLocations);
        }
    }

    private static void ValidateHistoricalDataset(ContentCatalog catalog, HistoricalDataset dataset, List<ValidationIssue> issues,
        CancellationToken cancellationToken, bool includeLocations)
    {
        var country = dataset.CountryId;
        var path = $"countries/{catalog.FindCountry(country)!.Slug}/history.json";
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var periods = new Dictionary<string, HistoricalPeriod>(StringComparer.Ordinal);

        void Error(string id, string message, string? check = null, string? claim = null) =>
            issues.Add(new("ERROR", "GOVDATA043", $"{(claim is null ? id : $"{id} ({claim})")}: {message}", path)
                { RecordId = includeLocations ? id : null, Check = includeLocations ? check : null });
        void Record(string id, string name, HistoricalContext evidence, IReadOnlyList<string> incidentIds)
        {
            if (!id.StartsWith(country + "-HIST-", StringComparison.Ordinal)) Error(id, $"ID must start with {country}-HIST-.");
            if (!ids.Add(id)) Error(id, "Duplicate historical record ID.", "duplicate");
            if (string.IsNullOrWhiteSpace(name)) Error(id, "A name is required.");
            Evidence(id, evidence);
            foreach (var incidentId in incidentIds)
                if (catalog.FindById(incidentId) is not { } incident || incident.Id != incidentId ||
                    !incident.CountryIds.Contains(country, StringComparer.Ordinal))
                    Error(id, $"Incident {incidentId} is missing or does not include {country}.", "reference");
        }

        void Evidence(string id, HistoricalContext evidence, string? claim = null)
        {
            if (string.IsNullOrWhiteSpace(evidence.Summary)) Error(id, "An evidence summary is required.", claim: claim);
            if (evidence.EvidenceStatus != "Documented" && string.IsNullOrWhiteSpace(evidence.Uncertainty))
                Error(id, "Non-documented evidence requires an explanation.", claim: claim);
            if (evidence.Sources.Distinct(StringComparer.OrdinalIgnoreCase).Count() != evidence.Sources.Count)
                Error(id, "Duplicate source ID.", "duplicate", claim);
            foreach (var sourceId in evidence.Sources)
                if (catalog.FindSource(sourceId) is not { } source || source.Id != sourceId || source.CountryId != country)
                    Error(id, $"Source {sourceId} must match an ID in the {country} source registry.", "reference", claim);
        }

        void Date(string id, string field, HistoricalDate date, HistoricalContext evidence)
        {
            if (!HistoricalTime.IsValid(date)) Error(id, $"Invalid {field}. Check precision, calendar and date fields.");
            if ((date.Circa || date.Precision is "approximate" or "unknown" || HistoricalTime.Bounds(date) is null) &&
                string.IsNullOrWhiteSpace(evidence.Uncertainty))
                Error(id, $"An uncertainty note is required for {field}.");
        }

        foreach (var period in dataset.Periods)
        {
            cancellationToken.ThrowIfCancellationRequested();
            periods.TryAdd(period.Id, period);
            Record(period.Id, period.Name, period.Evidence, period.IncidentIds);
            if (string.IsNullOrWhiteSpace(period.Arrangement)) Error(period.Id, "An arrangement is required.");
            Date(period.Id, "start", period.Start, period.Evidence);
            if (period.EndExclusive is { } end)
            {
                Date(period.Id, "endExclusive", end, period.Evidence);
                if (HistoricalTime.Bounds(period.Start) is { } startBounds && HistoricalTime.Bounds(end) is { } endBounds &&
                    endBounds.Last <= startBounds.First)
                    Error(period.Id, "The end must be later than the start.");
            }
            foreach (var claims in new[] { period.Institutions, period.Leadership })
            {
                var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var claim in claims)
                {
                    if (string.IsNullOrWhiteSpace(claim.Name) || !names.Add(claim.Name.Trim()))
                        Error(period.Id, "Institution and leadership claim names must be nonempty and unique within each list.");
                    Evidence(period.Id, claim.Evidence, claim.Name);
                }
            }
        }

        void Link(HistoricalTransition transition, string? periodId, bool opening)
        {
            if (periodId is null) return;
            if (!periods.TryGetValue(periodId, out var period))
            {
                Error(transition.Id, $"Unknown linked period {periodId}.", "reference");
                return;
            }
            var boundary = opening ? period.Start : period.EndExclusive;
            if (boundary is null || HistoricalTime.Bounds(transition.Date) is { } transitionBounds &&
                HistoricalTime.Bounds(boundary) is { } boundaryBounds &&
                (transitionBounds.Last < boundaryBounds.First || boundaryBounds.Last < transitionBounds.First))
                Error(transition.Id, $"The transition date must overlap the linked boundary of {periodId}.");
        }

        foreach (var transition in dataset.Transitions)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Record(transition.Id, transition.Name, transition.Evidence, transition.IncidentIds);
            Date(transition.Id, "date", transition.Date, transition.Evidence);
            if (transition.FromPeriodId is not null && transition.FromPeriodId == transition.ToPeriodId)
                Error(transition.Id, "The transition cannot link a period to itself.");
            Link(transition, transition.FromPeriodId, opening: false);
            Link(transition, transition.ToPeriodId, opening: true);
        }
    }
}
