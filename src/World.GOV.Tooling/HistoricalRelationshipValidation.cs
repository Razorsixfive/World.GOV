using World.GOV.Core;

namespace World.GOV.Tooling;

public static partial class ContentValidator
{
    private static void ValidateHistoricalRelationships(ContentCatalog catalog, string? countryId,
        List<ValidationIssue> issues, CancellationToken token)
    {
        if (catalog.RelationshipDatasets.Count == 0) return;
        var nodes = HistoricalGraphIndex.ReadNodes(catalog).ToLookup(node => node.Reference);
        var edgeIds = catalog.RelationshipDatasets.SelectMany(dataset => dataset.Relationships)
            .ToLookup(edge => edge.Id, StringComparer.OrdinalIgnoreCase);

        foreach (var dataset in catalog.RelationshipDatasets)
        {
            if (countryId is not null && !string.Equals(countryId, dataset.CountryId, StringComparison.OrdinalIgnoreCase))
                continue;
            var path = HistoricalGraphIndex.RelationshipPath(catalog, dataset);
            void Error(string id, string message) =>
                issues.Add(new("ERROR", "GOVDATA044", $"{id}: {message}", path) { RecordId = id });

            void CheckEvidence(string id, HistoricalContext evidence)
            {
                if (string.IsNullOrWhiteSpace(evidence.Summary) ||
                    evidence.EvidenceStatus != "Documented" && string.IsNullOrWhiteSpace(evidence.Uncertainty))
                    Error(id, "Evidence needs a summary and an explanation of any uncertainty, interpretation or dispute.");
                if (evidence.Sources.Count < (evidence.EvidenceStatus == "Disputed" ? 2 : 1))
                    Error(id, "Evidence needs registered sources, including at least two for a dispute.");
                foreach (var sourceId in evidence.Sources)
                    if (catalog.FindSource(sourceId) is not { } source || source.Id != sourceId)
                        Error(id, $"Source {sourceId} must exactly match a registered historical source.");
            }

            foreach (var entity in dataset.Entities)
            {
                token.ThrowIfCancellationRequested();
                var reference = entity.Reference;
                if (!reference.IsValid || reference.Kind is "Country" or "Incident" or "ConstitutionalPeriod" ||
                    !reference.Id.StartsWith(dataset.CountryId + "-ENTITY-", StringComparison.Ordinal) ||
                    nodes[reference].Count() != 1 || string.IsNullOrWhiteSpace(entity.Name))
                    Error(reference.Id, "An entity needs a unique country-owned ID, an eligible kind and a name.");
                CheckEvidence(reference.Id, entity.Evidence);
            }

            foreach (var edge in dataset.Relationships)
            {
                token.ThrowIfCancellationRequested();
                if (!edge.Id.StartsWith(dataset.CountryId + "-REL-", StringComparison.Ordinal) || edgeIds[edge.Id].Count() != 1)
                    Error(edge.Id, "A relationship needs a unique country-owned ID.");
                if (!edge.From.IsValid || !edge.To.IsValid || nodes[edge.From].Count() != 1 || nodes[edge.To].Count() != 1 || edge.From == edge.To)
                    Error(edge.Id, "Both endpoints must resolve to distinct historical nodes of the declared kinds.");
                else if (!nodes[edge.From].Single().Countries.Concat(nodes[edge.To].Single().Countries).Contains(dataset.CountryId))
                    Error(edge.Id, "At least one endpoint must include the country that owns the relationship.");
                if (!HistoricalRelationship.ValidSemantics(edge.Type, edge.Basis, edge.Evidence.EvidenceStatus))
                    Error(edge.Id, "Relationship type, basis and evidence status are incompatible.");
                if (!edge.HasValidVirtualOperation())
                    Error(edge.Id, "A virtual operation requires an explicitly supported relationship type and evidence basis.");
                if (string.IsNullOrWhiteSpace(edge.Attribution) || string.IsNullOrWhiteSpace(edge.ReviewReference))
                    Error(edge.Id, "Attribution and an editorial review reference are required.");
                if (!HistoricalTime.IsValid(edge.Period) ||
                    (edge.Period.Precision == "range" && (edge.Period.Month is not null || edge.Period.Day is not null)) ||
                    ((HistoricalTime.Bounds(edge.Period) is null || edge.Period.Circa) && string.IsNullOrWhiteSpace(edge.Evidence.Uncertainty)))
                    Error(edge.Id, "An applicable period is required. Unordered and approximate dates need an explanation.");
                CheckEvidence(edge.Id, edge.Evidence);
            }
        }
    }
}
