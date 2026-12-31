using System.Text.Json;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Versioned local persistence. Cross-process lock plus compare-and-swap revision, then atomic replacement.</summary>
public sealed class GovernmentStateStore(string path, string schemaPath, GovernmentCatalog catalog)
{
    public GovernmentState Load()
    {
        if (!File.Exists(path)) return new();
        var state = new ContentSchema(schemaPath).Read<GovernmentState>(path, GovernmentCatalog.JsonOptions);
        Validate(state, catalog);
        return state;
    }

    public GovernmentState Save(GovernmentState state, long expectedRevision, bool preserveRevision = false)
    {
        Validate(state, catalog);
        var fullPath = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        using var lease = new FileStream(fullPath + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        var current = Load();
        if (current.Revision != expectedRevision) throw new InvalidOperationException("Government state changed concurrently; reload and retry.");
        // Each validated private prefix is unique for this registration.
        if ((catalog.Permit is not null || catalog.Service is not null) && state.Audit.Count < current.Audit.Count)
            throw new InvalidOperationException("Cannot discard recorded private decisions.");
        if (File.Exists(fullPath) && JsonSerializer.Serialize(current, GovernmentCatalog.JsonOptions) == JsonSerializer.Serialize(state, GovernmentCatalog.JsonOptions)) return current;
        var updated = preserveRevision ? state : state with { Revision = checked(expectedRevision + 1) };
        var temporary = fullPath + ".pending-" + Guid.NewGuid().ToString("N");
        try
        {
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, updated, GovernmentCatalog.JsonOptions);
                stream.Flush(flushToDisk: true);
            }
            // Validate the exact bytes before replacing the last valid snapshot.
            new ContentSchema(schemaPath).Read<GovernmentState>(temporary, GovernmentCatalog.JsonOptions);
            File.Move(temporary, fullPath, overwrite: true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
        return updated;
    }

    public static void Validate(GovernmentState state, GovernmentCatalog catalog, bool allowUnassignedReferences = false)
    {
        if (state.SchemaVersion != 1 || state.Revision < 0) throw new InvalidOperationException("Unsupported government state version or revision.");
        void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException("Invalid government state: " + message); }
        void Unique(IEnumerable<string> ids) => Require(ids.Distinct(StringComparer.Ordinal).Count() == ids.Count(), "duplicate identifiers");
        Unique(state.Cases.Select(x => x.Id)); Unique(state.Pending.Select(x => x.Id)); Unique(state.ProcessedEvents);
        Unique(state.Audit.Select(x => x.Id)); Unique(state.Reports.Select(x => x.Id)); Unique(state.Outbox.Select(x => x.Id));
        Unique(state.Observations.Select(x => x.Id));
        var caseIds = state.Cases.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
        var auditById = state.Audit.ToDictionary(x => x.Id, StringComparer.Ordinal);
        var processed = state.ProcessedEvents.ToHashSet(StringComparer.Ordinal);
        Require(state.CaseReferenceVersion is 0 or 1, "unsupported public reference version");
        if (state.CommunityRegistry is { } community)
        {
            Require(community.Version == 1 && community.Countries.Count == community.Countries.Distinct().Count() &&
                community.Countries.All(x => System.Text.RegularExpressions.Regex.IsMatch(x, "^[A-Z]{2,3}$")) &&
                community.Forks.Count == community.Forks.Distinct().Count() && community.Forks.All(x => x > 0) &&
                (community.ForkBaselineEstablished || community.Forks.Count == 0), "invalid community baseline");
        }
        Unique(state.Cases.Select(x => x.PublicReference).OfType<string>());
        Require(state.CaseReferenceCounters.All(x => System.Text.RegularExpressions.Regex.IsMatch(x.Key, "^[0-9]{4}$") && x.Value is >= 1 and <= 999999), "invalid reference counter");
        if (state.CaseReferenceVersion == 0)
            Require(state.CaseReferenceCounters.Count == 0 && state.Cases.All(x => x.PublicReference is null), "partial legacy reference migration");
        foreach (var item in state.Cases)
        {
            if (item.PublicReference is not { } reference)
            { Require(state.CaseReferenceVersion == 0 || allowUnassignedReferences, "unassigned reference"); continue; }
            Require(System.Text.RegularExpressions.Regex.IsMatch(reference, "^GOV-[0-9]{4}-[0-9]{6}$"), "invalid public reference");
            var year = item.CreatedAt.UtcDateTime.Year.ToString("D4", System.Globalization.CultureInfo.InvariantCulture);
            Require(reference[4..8] == year && int.TryParse(reference[9..], out var sequence) && sequence > 0 &&
                state.CaseReferenceCounters.GetValueOrDefault(year) >= sequence && !caseIds.Contains(reference), "reference counter or canonical namespace conflict");
        }
        var agencies = catalog.Agencies.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
        Require(state.PublicationCases.Count <= GitHubGovernmentClient.MaximumPublications && state.PublicationCases.Distinct().Count() == state.PublicationCases.Count &&
            state.PublicationCases.All(caseIds.Contains) && (state.PublicationCases.Count == 0 || state.LastPublicationAt is not null), "invalid publication reservation");
        Require(state.Pending.Count <= catalog.Configuration.Limits.PendingMessages, "pending queue exceeds limit");
        Require(state.CanonicalRepository is null || state.CanonicalRepository == catalog.Configuration.Repository, "canonical state belongs to a different repository");
        Require(state.CanonicalRepository is null || (state.Cases.All(x => x.Origin != "Seeded demonstration") && state.Reports.All(x => x.Origin != "Seeded demonstration")), "demonstrations are not canonical state");
        ValidateConstitutionalCases(state, catalog);
        if (catalog.CounterEnabled) CounterReviews.Validate(state);
        catalog.Permit?.Validate(state, catalog);
        catalog.Service?.Validate(state, catalog);
        foreach (var item in state.Cases)
        {
            Unique(item.Funding.Select(x => x.Id)); Unique(item.Evidence.Select(x => x.Id)); Unique(item.Committees.Select(x => x.Id));
            Unique(item.Documents.Select(x => x.Id)); Unique(item.RetentionReviews.Select(x => x.Id));
            bool Source(string id) => auditById.TryGetValue(id, out var audit) && audit.Event.CaseId == item.Id;
            Require(item.Patterns.All(id => catalog.Patterns.Any(p => p.Id == id)) && item.HistoricalIncidents.All(catalog.HistoricalIncidentIds.Contains), "invalid case inspiration");
            if (item.Procurement is { } procurement)
            {
                ProcurementOperation.ValidatePlan(procurement.Plan);
                Require(!procurement.Completed && !item.ProblemSolved && procurement.History.Count <= 3, "procurement replacement cannot complete a project");
                for (var i = 0; i < procurement.History.Count; i++)
                {
                    var entry = procurement.History[i]; var plan = procurement.Plan;
                    var replacement = i == 2;
                    Require(entry.ContractorId == (replacement ? plan.ReplacementContractor : plan.OriginalContractor) &&
                        entry.Status == (i == 1 ? "Insolvent" : "Active") && entry.WorkforceId == plan.WorkforceId &&
                        entry.RetainedWorkers == (replacement ? plan.RetainedWorkers : plan.OriginalWorkers) &&
                        entry.ReplacementWorkers == (replacement ? plan.OriginalWorkers - plan.RetainedWorkers : 0) &&
                        auditById.TryGetValue(entry.EventId, out var audit) && audit.Event.CaseId == item.Id && audit.Event.At == entry.At &&
                        audit.Operation == (i == 0 ? "project.register" : i == 1 ? "contractor.fail" : "contractor.replace"), "invalid contractor continuity history");
                }
            }
            Require(item.Funding.All(x => agencies.Contains(x.Agency) && (x.RequestedBy == "EXECUTIVE" || agencies.Contains(x.RequestedBy)) && x.Requested >= 0 && x.Allocated >= 0 && x.Allocated <= x.Requested && Source(x.EventId)), "invalid funding ledger");
            Require(item.Evidence.All(x => Source(x.SourceEventId)), "invalid evidence provenance");
            Require(item.Committees.All(x => agencies.Contains(x.Chair) && x.Members.All(agencies.Contains) && Source(x.EventId)), "invalid committee");
            Require(item.Documents.All(x => agencies.Contains(x.Agency) && Source(x.EventId)), "invalid document provenance");
            Require(item.RetentionReviews.All(x => item.Documents.Any(d => d.Id == x.DocumentId) && x.VisibleInkPercent is >= 0 and <= 100 && Source(x.EventId)), "invalid retention review");
            Require(System.Text.RegularExpressions.Regex.IsMatch(item.Id, "^[A-Z][A-Z0-9-]{1,79}$"), "unsafe case id");
            Require(agencies.Contains(item.AssignedAgency) && item.ParticipatingAgencies.All(agencies.Contains), "unknown case agency");
            Require(item.Budget.Approved >= 0 && item.Budget.Expenditure >= 0 && item.Budget.ReportingBaseline >= item.Budget.Approved, "invalid budget");
            var baseline = item.Budget.Approved;
            foreach (var revision in item.Budget.Revisions)
            {
                Require(revision.PreviousBaseline == baseline && revision.RevisedBaseline >= baseline, "broken budget history");
                baseline = revision.RevisedBaseline;
            }
            Require(baseline == item.Budget.ReportingBaseline, "budget history does not match current baseline");
            var deadline = item.OriginalDeadline;
            foreach (var revision in item.DeadlineRevisions)
            {
                Require(revision.PreviousDeadline == deadline && revision.RevisedDeadline > deadline, "broken deadline history");
                deadline = revision.RevisedDeadline;
            }
            Require(deadline == item.CurrentDeadline, "deadline history does not match current deadline");
        }
        foreach (var message in state.Pending.Concat(state.Audit.Select(x => x.Event)))
        {
            Require(caseIds.Contains(message.CaseId) && message.CorrelationId == message.CaseId, "unknown case or correlation");
            Require(message.Depth >= 0 && (message.Sender == "EXECUTIVE" || agencies.Contains(message.Sender)), "invalid sender or depth");
            Require(catalog.Agencies.Any(x => x.Id == message.Recipient && x.Subscriptions.Any(y => y.EventType == message.Type)), "unknown event route");
            Require(message.CausationId is null || processed.Contains(message.CausationId), "missing causation");
        }
        Require(state.Audit.All(x => processed.Contains(x.Id) && x.Id == x.Event.Id), "audit/dedup mismatch");
        Require(state.ProcessedEvents.All(auditById.ContainsKey), "processed event without audit");
        Require(state.Reports.All(x => caseIds.Contains(x.CaseId) && agencies.Contains(x.Agency)), "unknown report references");
        var reportById = state.Reports.ToDictionary(r => r.Id, StringComparer.Ordinal);
        foreach (var decision in state.Audit.Where(d => d.Finding is not null))
        {
            var finding = decision.Finding!;
            var reportId = GovernmentEngine.StableId(decision.Id, "report");
            Require(reportById.TryGetValue(reportId, out var signed) && signed.CaseId == decision.Event.CaseId &&
                signed.Agency == decision.Event.Recipient, "finding lacks its issuing report");
            Require(finding.Measures.Count <= 24 && finding.Links.Count <= 16 &&
                finding.Links.Distinct().Count() == finding.Links.Count, "invalid institutional finding");
            foreach (var link in finding.Links.Where(l => l.Kind is "cites report" or "reinterprets" or "revises"))
                Require(link.From == reportId && link.To != reportId && reportById.TryGetValue(link.To, out var earlier) &&
                    earlier.CaseId == decision.Event.CaseId && earlier.At <= decision.Event.At, "invalid report provenance");
        }
        foreach (var observation in state.Observations)
        {
            Require(caseIds.Contains(observation.CaseId) && System.Text.RegularExpressions.Regex.IsMatch(observation.Id, "^ADM-[A-F0-9]{24}$"), "invalid observation reference");
            var repository = System.Text.RegularExpressions.Regex.Escape(catalog.Configuration.Repository);
            var pattern = observation.Type switch
            {
                "IssuesEvent" when observation.Action is "opened" or "reopened" => "^https://github\\.com/" + repository + "/issues/[1-9][0-9]*$",
                "PullRequestEvent" when observation.Action is "opened" or "reopened" or "closed" => "^https://github\\.com/" + repository + "/pull/[1-9][0-9]*$",
                "PushEvent" when observation.Action == "observed" => "^https://github\\.com/" + repository + "/commit/[a-fA-F0-9]{40,64}$",
                "ForkEvent" when observation.Action == "observed" => "^https://github\\.com/[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$",
                _ => "(?!)"
            };
            Require(System.Text.RegularExpressions.Regex.IsMatch(observation.Url, pattern), "invalid observation URL or type");
        }
        Require(state.Outbox.All(x => reportById.TryGetValue(x.ReportId, out var report) && report.ApprovedForPublicRelease), "invalid publication reference");
        foreach (var envelope in state.Outbox)
            Require(envelope.Status is "Pending" or "Published" && (envelope.RemoteUrl is null ||
                System.Text.RegularExpressions.Regex.IsMatch(envelope.RemoteUrl, "^https://github\\.com/" + System.Text.RegularExpressions.Regex.Escape(catalog.Configuration.Repository) + "/issues/[1-9][0-9]*$")), "invalid publication receipt");
        Require(state.Revolutions.Select(x => x.RepositoryId).Distinct().Count() == state.Revolutions.Count, "duplicate fork id");
        Require(state.Revolutions.All(x => x.RepositoryId > 0 &&
            System.Text.RegularExpressions.Regex.IsMatch(x.Name, "^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$") &&
            x.Url == "https://github.com/" + x.Name && x.Classification == "Independent Administrative Territory"), "invalid fork metadata");
    }

    private static void ValidateConstitutionalCases(GovernmentState state, GovernmentCatalog catalog)
    {
        var localCases = state.Cases.Where(x => x.Origin == ConstitutionalRuntime.Origin ||
            catalog.ConstitutionalTimelines.ContainsKey(x.Id)).ToDictionary(x => x.Id, StringComparer.Ordinal);
        var decisions = state.Audit.Where(x => x.Operation == ConstitutionalRuntime.Operation ||
            x.Event.Type == ConstitutionalRuntime.Operation || x.ConstitutionalTransition is not null).ToLookup(x => x.Event.CaseId);
        var queued = state.Pending.Where(x => x.Type == ConstitutionalRuntime.Operation).ToLookup(x => x.CaseId);
        void Require(bool condition)
        {
            if (!condition) throw new InvalidOperationException("Invalid government state: constitutional simulation history or provenance.");
        }
        Require((localCases.Count == 0 || state.CanonicalRepository is null) &&
            decisions.All(x => localCases.ContainsKey(x.Key)) && queued.All(x => localCases.ContainsKey(x.Key)));
        foreach (var item in localCases.Values)
        {
            var scenario = catalog.ConstitutionalScenarios.SingleOrDefault(x => x.CaseId == item.Id);
            Require(catalog.ConstitutionalTimelines.ContainsKey(item.Id) && item.Origin == ConstitutionalRuntime.Origin &&
                !item.ApprovedForPublicRelease && item.AssignedAgency == ConstitutionalRuntime.Agency &&
                scenario is not null && item.Title == scenario.Title && item.Patterns.SequenceEqual(scenario.Patterns) &&
                item.HistoricalIncidents.SequenceEqual(scenario.HistoricalIncidents));
            var expected = catalog.ConstitutionalTimelines[item.Id];
            var completed = decisions[item.Id].OrderBy(x => x.Event.Depth).ToArray();
            var reports = state.Reports.Where(x => x.CaseId == item.Id).ToDictionary(x => x.Id, StringComparer.Ordinal);
            Require(completed.Length <= expected.Count && completed.Length == state.Audit.Count(x => x.Event.CaseId == item.Id) &&
                reports.Count == completed.Length && !state.Reports.Any(x => x.CaseId == item.Id && x.ApprovedForPublicRelease) &&
                queued[item.Id].Count() == (completed.Length < expected.Count ? 1 : 0) &&
                queued[item.Id].Count() == state.Pending.Count(x => x.CaseId == item.Id));
            string? parent = null;
            var at = item.CreatedAt;
            string ValidateEvent(AdministrativeEvent message, int step)
            {
                var id = parent is null ? GovernmentEngine.StableId(item.Id, "initial") :
                    GovernmentEngine.StableId(parent, ConstitutionalRuntime.Agency, ConstitutionalRuntime.Operation);
                Require(message.Id == id && message.Type == ConstitutionalRuntime.Operation && message.Depth == step &&
                    message.Recipient == ConstitutionalRuntime.Agency && message.CorrelationId == item.Id &&
                    message.Sender == (parent is null ? "EXECUTIVE" : ConstitutionalRuntime.Agency) &&
                    message.CausationId == parent && message.At == at && !message.ScheduledForLater);
                return id;
            }
            for (var i = 0; i < completed.Length; i++)
            {
                var decision = completed[i];
                parent = ValidateEvent(decision.Event, i);
                var reportId = GovernmentEngine.StableId(decision.Id, "report");
                Require(decision.Operation == ConstitutionalRuntime.Operation && decision.Finding is null &&
                    reports.TryGetValue(reportId, out var report) && report.Agency == ConstitutionalRuntime.Agency &&
                    report.At == at && report.Origin == ConstitutionalRuntime.Origin &&
                    JsonSerializer.Serialize(decision.ConstitutionalTransition, GovernmentCatalog.JsonOptions) ==
                    JsonSerializer.Serialize(expected[i], GovernmentCatalog.JsonOptions));
                at = at.AddSeconds(1);
            }
            if (queued[item.Id].SingleOrDefault() is { } pending) ValidateEvent(pending, completed.Length);
        }
    }
}
