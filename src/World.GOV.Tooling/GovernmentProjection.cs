using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public static class GovernmentProjection
{
    // Never serialize GovernmentState, pending messages, deduplication or publication bookkeeping.
    public static IReadOnlyDictionary<string, object> Create(GovernmentCatalog catalog, GovernmentState state, DateTimeOffset generatedAt)
    {
        catalog.ThrowIfInvalid();
        GovernmentStateStore.Validate(state, catalog);
        var cases = state.Cases.Where(x => x.ApprovedForPublicRelease).OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id, StringComparer.Ordinal).ToArray();
        var ids = cases.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
        var reports = state.Reports.Where(x => x.ApprovedForPublicRelease && ids.Contains(x.CaseId)).OrderBy(x => x.Id, StringComparer.Ordinal).ToArray();
        var activity = state.Audit.Where(x => ids.Contains(x.Event.CaseId)).OrderByDescending(x => x.Event.At).ThenBy(x => x.Id, StringComparer.Ordinal).ToArray();
        var result = new SortedDictionary<string, object>(StringComparer.Ordinal)
        {
            ["manifest.json"] = new GovernmentManifest(1, generatedAt, state.LastRunAt, state.Revision,
                catalog.Configuration.Enabled ? "Enabled" : "Disabled", catalog.Configuration.Repository, catalog.Configuration.Executive,
                cases.Length, reports.Length,
                [new("Dictator approval", 100, "%", "Fixed satirical value"),
                 new("Administrative closures", activity.Count(x => x.Operation == "case.close"), "cases", "Derived from fictional records"),
                 new("Underlying problems solved", cases.Count(x => x.ProblemSolved), "cases", "Derived from fictional records"),
                 new("Original budget overrun", cases.Sum(x => x.Budget.OriginalOverrun), "fictional units", "Derived from fictional records"),
                 new("Reported budget overrun", cases.Sum(x => x.Budget.ReportedOverrun), "fictional units", "Reclassified fictional result"),
                 new("Money recovered", 0, "fictional units", "Fictional simulation")]),
            ["agencies.json"] = catalog.Agencies.OrderBy(x => x.Id, StringComparer.Ordinal).Select(x => new PublicAgency(
                x.Id, x.Name, x.Mandate, x.Motto, x.Parent, x.Emblem, x.Enabled,
                x.Subscriptions.Select(y => y.Operation).Distinct().Order(StringComparer.Ordinal).ToArray(), x.Policies)
                { Cases = cases.Count(c => c.AssignedAgency == x.Id || c.ParticipatingAgencies.Contains(x.Id)),
                  Reports = reports.Count(r => r.Agency == x.Id), Decisions = activity.Count(a => a.Event.Recipient == x.Id),
                  Allocated = cases.SelectMany(c => c.Funding).Where(f => f.Agency == x.Id).Sum(f => f.Allocated) }).ToArray(),
            ["cases/index.json"] = cases.Select(x => new PublicCaseSummary(x.Id, x.Title, x.Status, x.AssignedAgency, x.Classification, x.Origin, x.CreatedAt, x.ProblemSolved)
            {
                ParticipatingAgencies = x.ParticipatingAgencies, Policies = x.Policies,
                EventTypes = activity.Where(a => a.Event.CaseId == x.Id).Select(a => a.Event.Type).Distinct().Order(StringComparer.Ordinal).ToArray(),
                Budget = new(x.Budget.Approved, x.Budget.Expenditure, x.Budget.ReportingBaseline, x.Budget.OriginalOverrun,
                    x.Budget.ReportedOverrun, x.Budget.RecoveredMoney, x.Budget.Revisions.Count),
                OriginalDeadline = x.OriginalDeadline, CurrentDeadline = x.CurrentDeadline, DeadlineExtensions = x.DeadlineRevisions.Count
            }).ToArray(),
            ["activity.json"] = activity.Take(100).ToArray(),
            ["reports/index.json"] = reports.OrderByDescending(x => x.At).ThenBy(x => x.Id, StringComparer.Ordinal).Select(x => new { x.Id, x.CaseId, x.Agency, x.At, x.Title, x.Origin }).ToArray(),
            ["patterns.json"] = catalog.Patterns.OrderBy(x => x.Id, StringComparer.Ordinal).ToArray()
        };
        result["revolutions.json"] = new RevolutionRegistry(state.ForksObservedAt, state.Revolutions.OrderBy(x => x.RepositoryId).ToArray());
        foreach (var item in cases)
        {
            // Reconstruct only approved public fields; future internal fields are not copied.
            var record = new AdministrativeCase
            {
                Id = item.Id, Title = item.Title, OriginalProblem = item.OriginalProblem, CreatedAt = item.CreatedAt,
                Status = item.Status, ProblemSolved = item.ProblemSolved, AssignedAgency = item.AssignedAgency,
                ParticipatingAgencies = item.ParticipatingAgencies, Policies = item.Policies,
                Classification = item.Classification, Origin = item.Origin, ApprovedForPublicRelease = true,
                Budget = item.Budget, OriginalDeadline = item.OriginalDeadline, CurrentDeadline = item.CurrentDeadline,
                DeadlineRevisions = item.DeadlineRevisions,
                Funding = item.Funding, Evidence = item.Evidence, Committees = item.Committees,
                RetentionReviews = item.RetentionReviews.Where(x => item.Documents.Any(d => d.Id == x.DocumentId && d.ApprovedForPublicRelease)).ToArray()
            };
            result[$"cases/{item.Id}.json"] = new PublicCase(record,
                activity.Where(x => x.Event.CaseId == item.Id).OrderBy(x => x.Event.At).ThenBy(x => x.Id, StringComparer.Ordinal).ToArray(),
                reports.Where(x => x.CaseId == item.Id).OrderBy(x => x.At).ToArray(),
                state.Outbox.Where(x => x.Status == "Published" && x.RemoteUrl is not null && reports.Any(r => r.Id == x.ReportId && r.CaseId == item.Id))
                    .Select(x => x.RemoteUrl!).Distinct().Order(StringComparer.Ordinal).ToArray(),
                state.Observations.Where(x => x.CaseId == item.Id).OrderBy(x => x.At).ThenBy(x => x.Id, StringComparer.Ordinal).ToArray())
            {
                Documents = item.Documents.Where(x => x.ApprovedForPublicRelease).Select(x => new PublicDocument(x.Id, item.Id, x.Agency, x.Kind, x.At, x.PublicBody,
                    item.RetentionReviews.LastOrDefault(r => r.DocumentId == x.Id)?.VisibleInkPercent ?? 100)).ToArray(),
                RelatedCases = cases.Where(x => x.Id != item.Id && x.Policies.Intersect(item.Policies).Any()).OrderByDescending(x => x.CreatedAt)
                    .ThenBy(x => x.Id, StringComparer.Ordinal).Take(10).Select(x => x.Id).ToArray()
            };
        }
        foreach (var report in reports) result[$"reports/{report.Id}.json"] = report;
        var documents = result.Values.OfType<PublicCase>().SelectMany(x => x.Documents).OrderByDescending(x => x.At).ThenBy(x => x.Id, StringComparer.Ordinal).ToArray();
        foreach (var document in documents) result[$"documents/{document.Id}.json"] = document;
        result["documents/index.json"] = documents.Select(x => new { x.Id, x.CaseId, x.Agency, x.At, Title = x.Kind, Origin = cases.Single(c => c.Id == x.CaseId).Origin }).ToArray();
        var recentCaseIds = activity.Take(100).Select(x => x.Event.CaseId).ToHashSet(StringComparer.Ordinal);
        result["activity-cases.json"] = ((PublicCaseSummary[])result["cases/index.json"]).Where(x => recentCaseIds.Contains(x.Id)).ToArray();
        foreach (var registry in new[] { "cases", "reports", "documents" })
        {
            // Small independent fetches; never make the browser download the complete growing registry.
            const int pageSize = 100;
            var entries = ((System.Collections.IEnumerable)result[$"{registry}/index.json"]).Cast<object>().ToArray();
            var pages = new List<PublicIndexPage>();
            foreach (var page in entries.Chunk(pageSize))
            {
                var path = $"{registry}/pages/{pages.Count + 1:D6}.json";
                result[path] = page;
                pages.Add(new(path, page.Length, []));
            }
            result[$"{registry}/index.json"] = new PublicIndex(1, entries.Length, pageSize, pages);
        }
        return result;
    }
}
