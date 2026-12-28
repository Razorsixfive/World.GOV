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
        var releasedReports = reports.Select(r => r.Id).ToHashSet(StringComparer.Ordinal);
        var activity = state.Audit.Where(x => ids.Contains(x.Event.CaseId) && (x.Finding is null ||
                releasedReports.Contains(GovernmentEngine.StableId(x.Id, "report"))))
            .Select(d => d.Finding is { } f ? d with { Finding = f with
                { Links = f.Links.Where(l => l.Kind is not ("cites report" or "reinterprets" or "revises") ||
                    releasedReports.Contains(l.To)).ToArray() } } : d)
            .OrderByDescending(x => x.Event.At).ThenBy(x => x.Id, StringComparer.Ordinal).ToArray();
        var decisions = activity.ToDictionary(d => GovernmentEngine.StableId(d.Id, "report"), StringComparer.Ordinal);
        object ReportEntry(GovernmentReport report)
        {
            decisions.TryGetValue(report.Id, out var decision);
            if (decision?.Event.CaseId != report.CaseId || decision.Event.Recipient != report.Agency || decision.Event.At != report.At)
                decision = null;
            return new
            {
                report.Id, report.CaseId, report.Agency, report.At, report.Title, report.Origin,
                Operation = decision?.Operation, PreviousStatus = decision?.PreviousStatus, Status = decision?.Status
            };
        }

        var intelligence = activity.Where(d => d.Finding is not null && d.Operation.StartsWith("signal.", StringComparison.Ordinal))
            .ToLookup(d => d.Event.CaseId, d => d.Finding!);
        var activityByCase = activity.ToLookup(x => x.Event.CaseId, StringComparer.Ordinal);
        var reportsByCase = reports.ToLookup(x => x.CaseId, StringComparer.Ordinal);
        var reportCases = reports.ToDictionary(x => x.Id, x => x.CaseId, StringComparer.Ordinal);
        var receiptsByCase = state.Outbox.Where(x => x.Status == "Published" && x.RemoteUrl is not null && reportCases.ContainsKey(x.ReportId))
            .ToLookup(x => reportCases[x.ReportId], x => x.RemoteUrl!, StringComparer.Ordinal);
        var observationsByCase = state.Observations.ToLookup(x => x.CaseId, StringComparer.Ordinal);
        var casesById = cases.ToDictionary(x => x.Id, StringComparer.Ordinal);
        var casesByPolicy = cases.SelectMany(item => item.Policies.Distinct(StringComparer.Ordinal).Select(policy => (policy, item)))
            .ToLookup(x => x.policy, x => x.item, StringComparer.Ordinal);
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
                x.Id, x.Name, x.Mandate, x.Motto, x.Parent, x.Emblem, x.Enabled && catalog.Service?.Paused(x.Id) != true,
                x.Subscriptions.Select(y => y.Operation).Where(id => id != ConstitutionalRuntime.Operation)
                    .Distinct().Order(StringComparer.Ordinal).ToArray(), x.Policies)
                { Cases = cases.Count(c => c.AssignedAgency == x.Id || c.ParticipatingAgencies.Contains(x.Id)),
                  Reports = reports.Count(r => r.Agency == x.Id), Decisions = activity.Count(a => a.Event.Recipient == x.Id),
                  Allocated = cases.SelectMany(c => c.Funding).Where(f => f.Agency == x.Id).Sum(f => f.Allocated),
                  Metrics = AgencyMetrics(x.Id, cases),
                  RelatedAgencies = cases.Where(c => c.ParticipatingAgencies.Contains(x.Id)).SelectMany(c => c.ParticipatingAgencies)
                    .Where(id => id != x.Id).Distinct().Order(StringComparer.Ordinal).ToArray() }).ToArray(),
            ["cases/index.json"] = cases.Select(x => new PublicCaseSummary(x.Id, x.Title, x.Status, x.AssignedAgency, x.Classification, x.Origin, x.CreatedAt, x.ProblemSolved)
            {
                PublicReference = x.PublicReference, Patterns = x.Patterns, Intelligence = IntelligenceSummary(intelligence[x.Id]),
                ParticipatingAgencies = x.ParticipatingAgencies, Policies = x.Policies,
                EventTypes = activityByCase[x.Id].Select(a => a.Event.Type).Distinct().Order(StringComparer.Ordinal).ToArray(),
                Budget = new(x.Budget.Approved, x.Budget.Expenditure, x.Budget.ReportingBaseline, x.Budget.OriginalOverrun,
                    x.Budget.ReportedOverrun, x.Budget.RecoveredMoney, x.Budget.Revisions.Count),
                OriginalDeadline = x.OriginalDeadline, CurrentDeadline = x.CurrentDeadline, DeadlineExtensions = x.DeadlineRevisions.Count
            }).ToArray(),
            ["activity.json"] = activity.Take(100).ToArray(),
            ["reports/index.json"] = reports.OrderByDescending(x => x.At).ThenBy(x => x.Id, StringComparer.Ordinal).Select(ReportEntry).ToArray(),
            ["patterns.json"] = catalog.Patterns.OrderBy(x => x.Id, StringComparer.Ordinal).ToArray()
        };
        if (catalog.ConstitutionalScenarios.Count > 0)
            result["constitutions.json"] = catalog.ConstitutionalScenarios.OrderBy(x => x.Id, StringComparer.Ordinal)
                .Select(x => new PublicConstitutionalScenario(x.Id, x.Title, x.HistoricalIncidents, x.Patterns, x.Opening.Systems,
                    catalog.ConstitutionalTimelines[x.CaseId].Select(t => new PublicConstitutionalTransition(
                        t.Command.Id, t.Command.Effective, t.Outcome, t.After.Arrangement.Id, t.After.Arrangement.Systems)).ToArray())).ToArray();
        result["revolutions.json"] = new RevolutionRegistry(state.ForksObservedAt, state.Revolutions.OrderBy(x => x.RepositoryId).ToArray());
        foreach (var item in cases)
        {
            // Reconstruct only approved public fields; future internal fields are not copied.
            var record = new AdministrativeCase
            {
                Id = item.Id, PublicReference = item.PublicReference, Title = item.Title, OriginalProblem = item.OriginalProblem, CreatedAt = item.CreatedAt,
                Status = item.Status, ProblemSolved = item.ProblemSolved, AssignedAgency = item.AssignedAgency,
                ParticipatingAgencies = item.ParticipatingAgencies, Policies = item.Policies,
                Classification = item.Classification, Origin = item.Origin, ApprovedForPublicRelease = true,
                Budget = item.Budget, OriginalDeadline = item.OriginalDeadline, CurrentDeadline = item.CurrentDeadline,
                DeadlineRevisions = item.DeadlineRevisions,
                Funding = item.Funding, Evidence = item.Evidence, Committees = item.Committees,
                Patterns = item.Patterns, HistoricalIncidents = item.HistoricalIncidents, Procurement = item.Procurement,
                RetentionReviews = item.RetentionReviews.Where(x => item.Documents.Any(d => d.Id == x.DocumentId && d.ApprovedForPublicRelease)).ToArray()
            };
            result[$"cases/{item.Id}.json"] = new PublicCase(record,
                activityByCase[item.Id].OrderBy(x => x.Event.At).ThenBy(x => x.Id, StringComparer.Ordinal).ToArray(),
                reportsByCase[item.Id].OrderBy(x => x.At).ToArray(),
                receiptsByCase[item.Id].Distinct().Order(StringComparer.Ordinal).ToArray(),
                observationsByCase[item.Id].OrderBy(x => x.At).ThenBy(x => x.Id, StringComparer.Ordinal).ToArray())
            {
                Documents = item.Documents.Where(x => x.ApprovedForPublicRelease).Select(x => new PublicDocument(x.Id, item.Id, x.Agency, x.Kind, x.At, x.PublicBody,
                    item.RetentionReviews.LastOrDefault(r => r.DocumentId == x.Id)?.VisibleInkPercent ?? 100)).ToArray(),
                // Each policy group is already ordered. Only the first ten other cases per policy
                // can appear in the first ten of their union.
                RelatedCases = item.Policies.Distinct(StringComparer.Ordinal)
                    .SelectMany(policy => casesByPolicy[policy].Where(x => x.Id != item.Id).Take(10))
                    .DistinctBy(x => x.Id, StringComparer.Ordinal).OrderByDescending(x => x.CreatedAt)
                    .ThenBy(x => x.Id, StringComparer.Ordinal).Take(10).Select(x => x.Id).ToArray()
            };
        }
        foreach (var report in reports) result[$"reports/{report.Id}.json"] = report;
        var documents = result.Values.OfType<PublicCase>().SelectMany(x => x.Documents).OrderByDescending(x => x.At).ThenBy(x => x.Id, StringComparer.Ordinal).ToArray();
        foreach (var document in documents) result[$"documents/{document.Id}.json"] = document;
        foreach (var item in cases.Where(x => x.PublicReference is not null))
            result[$"cases/{item.PublicReference}.json"] = result[$"cases/{item.Id}.json"];
        result["documents/index.json"] = documents.Select(x => new { x.Id, x.CaseId, x.Agency, x.At, Title = x.Kind, Origin = casesById[x.CaseId].Origin }).ToArray();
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

    private static PublicIntelligenceSummary? IntelligenceSummary(IEnumerable<InstitutionalFinding> findings)
    {
        var entries = findings.ToArray(); // Most recent first. An unmeasured quantity stays absent.
        if (entries.Length == 0) return null;
        decimal? Latest(string key) => entries.FirstOrDefault(f => f.Measures.ContainsKey(key))?.Measures[key];
        var desks = entries.SelectMany(f => f.Links).Where(l => l.Kind == "issued by")
            .Select(l => l.To).Distinct().Order(StringComparer.Ordinal).ToArray();
        return new(desks, Latest("Institutional trust (%)"), Latest("Analytical backlog"), Latest("Independent sources"),
            Latest("Contradictory assessments"), Latest("Missing verification reports"));
    }

    private static IReadOnlyList<GovernmentMetric> AgencyMetrics(string agency, IReadOnlyList<AdministrativeCase> cases)
    {
        var related = cases.Where(x => x.AssignedAgency == agency || x.ParticipatingAgencies.Contains(agency)).ToArray();
        GovernmentMetric Metric(string name, decimal value, string unit = "records") => new(name, value, unit, "Derived from approved fictional records.");
        return agency switch
        {
            "DIA" => [Metric("Active investigations", related.Count(x => x.Status == "Under Investigation")), Metric("Fictional findings", related.Sum(x => x.Evidence.Count))],
            "MFA" => [Metric("Funding requests", related.Sum(x => x.Funding.Count)), Metric("Funding disputes", related.Sum(x => x.Funding.Count(f => f.Allocated == 0))), Metric("Original overrun", related.Sum(x => x.Budget.OriginalOverrun), "fictional units"), Metric("Reported overrun", related.Sum(x => x.Budget.ReportedOverrun), "fictional units")],
            "BPA" => [Metric("Committees established", related.Sum(x => x.Committees.Count)), Metric("Contractor replacements", related.Sum(x => x.Procurement?.History.Count(h => h.ContractorId == x.Procurement.Plan.ReplacementContractor) ?? 0))],
            "DEA" => [Metric("Deadline extensions", related.Sum(x => x.DeadlineRevisions.Count)), Metric("Underlying problems solved", related.Count(x => x.ProblemSolved), "cases")],
            "DPA" => [Metric("Retention reviews", related.Sum(x => x.RetentionReviews.Count))],
            _ => [Metric("Retained agency documents", related.Sum(x => x.Documents.Count(d => d.Agency == agency)))]
        };
    }
}
