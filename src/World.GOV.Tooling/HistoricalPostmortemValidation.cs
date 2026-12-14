using World.GOV.Core;

namespace World.GOV.Tooling;

public static partial class ContentValidator
{
    private static void ValidateHistoricalPostmortems(ContentCatalog catalog, string? countryId,
        List<ValidationIssue> issues, CancellationToken token)
    {
        if (catalog.PostmortemDatasets.Count == 0) return;
        var ids = catalog.PostmortemDatasets.SelectMany(dataset => dataset.Reports).ToLookup(report => report.Id, StringComparer.OrdinalIgnoreCase);
        if (ids.Sum(group => group.Count()) > PublishedPostmortemIndex.MaxReports)
        {
            issues.Add(new("ERROR", "GOVDATA061", "The historical postmortem directory exceeds 512 reports."));
            return;
        }

        var nodes = HistoricalGraphIndex.ReadNodes(catalog).ToLookup(node => node.Reference);
        var edges = catalog.RelationshipDatasets.SelectMany(dataset => dataset.Relationships)
            .ToLookup(edge => edge.Id, StringComparer.Ordinal);
        foreach (var dataset in catalog.PostmortemDatasets)
        {
            if (countryId is not null && !countryId.Equals(dataset.CountryId, StringComparison.OrdinalIgnoreCase)) continue;
            var path = $"countries/{catalog.FindCountry(dataset.CountryId)!.Slug}/postmortems.json";
            foreach (var report in dataset.Reports)
            {
                token.ThrowIfCancellationRequested();
                void Error(string message) =>
                    issues.Add(new("ERROR", "GOVDATA061", $"{report.Id}: {message}", path) { RecordId = report.Id });
                if (!PublishedPostmortem.IsReportId(report.Id, dataset.CountryId) || ids[report.Id].Count() != 1)
                    Error("A postmortem needs a unique country-owned ID.");
                if (report.ShapeError() is { } shapeError)
                {
                    Error(shapeError);
                    continue;
                }

                var incident = catalog.FindById(report.IncidentId);
                if (incident?.Id != report.IncidentId || !incident.CountryIds.Contains(dataset.CountryId, StringComparer.Ordinal))
                    Error("The primary incident must resolve and include the report's country.");
                foreach (var step in report.Timeline.Where(step => step.IncidentId is not null))
                    if (catalog.FindById(step.IncidentId!) is not { } entry || entry.Id != step.IncidentId || entry.Date != step.Date)
                        Error($"Timeline incident {step.IncidentId} must resolve and retain its recorded date and precision.");
                foreach (var sourceId in report.Claims().SelectMany(claim => claim.Evidence.Sources).Distinct(StringComparer.Ordinal))
                    if (catalog.FindSource(sourceId)?.Id != sourceId)
                        Error($"Source {sourceId} must exactly match a registered historical source.");
                foreach (var node in report.RelatedNodes)
                    if (nodes[node].Count() != 1)
                        Error($"Related node {node} must resolve to one historical record.");
                foreach (var id in report.RelationshipIds)
                    if (edges[id].Count() != 1)
                        Error($"Relationship {id} must resolve to one explicitly authored edge.");
                if (report.Fiction is { } fiction &&
                    fiction.PatternIds.Any(id => incident?.Satire?.AdministrativePatterns.Contains(id, StringComparer.Ordinal) != true))
                    Error("Fictional pattern links must use the patterns already linked from the primary incident.");
            }
        }
    }
}
