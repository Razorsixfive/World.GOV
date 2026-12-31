using System.Text.Json;
using System.Text.RegularExpressions;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Only the reviewed engine configuration supplies decisions. Research files have no write path.</summary>
public static class CounterPolicyReview
{
    private static bool Label(string? s) => s is { Length: > 0 and <= 96 } &&
        Regex.IsMatch(s, @"\A[A-Za-z0-9][A-Za-z0-9 ._-]*\z");
    private static bool Hash(string? s) => s is { Length: 64 } && Regex.IsMatch(s, @"\A[a-f0-9]+\z");

    public static string Evaluate(GovernmentCatalog catalog, CounterCandidate c)
    {
        if (c.Contract != "counter-dispatch-v1" || c.Version < 1 || !Label(c.Id) || !Label(c.Run) ||
            !Label(c.Provider) || c.Model is null || !Regex.IsMatch(c.Model, @"\A[A-Za-z0-9][A-Za-z0-9._:/-]{0,127}\z") ||
            !Hash(c.Artifact) || !Hash(c.Decision) || !Hash(c.Evaluation) ||
            c.Scenario is null || !c.Scenario.StartsWith("counter-", StringComparison.Ordinal) ||
            catalog.Scenarios.FirstOrDefault(s => s.Id == c.Scenario) is not { } plan ||
            !plan.Cases.Any(seed => seed.Id == c.CaseId) || !CounterReviews.Supports(c.CaseId, c.Operation) ||
            !catalog.Agencies.Any(a => a.Id == c.Agency && a.Subscriptions.Any(r => r.Operation == c.Operation)) ||
            c.Locale != "en-US" || c.Output is not { Length: > 0 and <= 160 } ||
            (c.Category == "caption"
                ? !Regex.IsMatch(c.Output, @"\A[A-Za-z][A-Za-z ,!?'’-]*[.!?]\z")
                : c.Category is not ("dispatch" or "preference") || c.Output != c.Agency || plan.Cases.Count < 2))
            throw new InvalidDataException("Invalid counter candidate, context or operation.");
        return GovernmentArchive.Hash(JsonSerializer.Serialize(c));
    }

    internal static void Validate(GovernmentCatalog catalog)
    {
        if (catalog.Configuration.CounterPolicy is not { } policy) return;
        bool Unique(System.Collections.Immutable.ImmutableArray<string> values) => values.Length <= 32 && values.Distinct().Count() == values.Length;
        if (!catalog.CounterEnabled || !Unique(policy.Intake) || !Unique(policy.Active) || !Unique(policy.Revoked) ||
            policy.Intake.Any(id => !id.StartsWith("counter-", StringComparison.Ordinal) || !catalog.Scenarios.Any(s => s.Id == id)) ||
            policy.Approved.Length > 32 || policy.Approved.DistinctBy(a => (a.Candidate.Id, a.Candidate.Version)).Count() != policy.Approved.Length ||
            policy.Active.Intersect(policy.Revoked).Any() ||
            policy.Active.Concat(policy.Revoked).Except(policy.Approved.Select(a => a.Digest)).Any())
            catalog.Errors.Add("Invalid intake, duplicate version, missing approval or revoked selection.");
        foreach (var a in policy.Approved)
        {
            try
            {
                if (a.Owner != catalog.Configuration.Executive.Holder || !Label(a.Owner) ||
                    a.ApprovedAt == default || a.ApprovedAt.Offset != TimeSpan.Zero || a.Digest != Evaluate(catalog, a.Candidate))
                    catalog.Errors.Add("Counter approval identity, timestamp or digest mismatch.");
            }
            catch (InvalidDataException ex) { catalog.Errors.Add(ex.Message); }
        }
    }

    private static CounterApproval? Select(GovernmentCatalog catalog, AdministrativeEvent e, bool caption)
    {
        if (catalog.Configuration.CounterPolicy is not { } policy || !catalog.CounterEnabled) return null;
        var eligible = policy.Approved.Where(a =>
        {
            var c = a.Candidate;
            return policy.Active.Contains(a.Digest) && !policy.Revoked.Contains(a.Digest) && a.ApprovedAt <= e.At &&
                (c.Category == "caption") == caption && c.Agency == e.Recipient && c.Operation == e.Type &&
                (c.CaseId == e.CaseId || c.Category == "preference" && CounterReviews.Supports(e.CaseId, e.Type));
        }).OrderBy(a => a.Digest, StringComparer.Ordinal).ToArray();
        return eligible.Length == 0 ? null : eligible[GovernmentNarrative.Variant(e.Id, eligible.Length)];
    }

    internal static string Credit(CounterApproval a) =>
        FormattableString.Invariant($" [{a.Candidate.Category} {a.Candidate.Id} v{a.Candidate.Version} · {a.Owner} · {a.Digest}]");

    internal static (string Text, string Credit) Caption(GovernmentCatalog catalog, AdministrativeEvent e) =>
        Select(catalog, e, true) is { } a ? ("\nSatirical aside: " + a.Candidate.Output, Credit(a)) : ("", "");

    // Only reorder simultaneous discretionary referrals in their existing slots. No new events or capacity.
    internal static Dictionary<string, CounterApproval> Prioritize(GovernmentCatalog catalog, GovernmentState state,
        DateTimeOffset at, string? filter)
    {
        Dictionary<string, CounterApproval> selected = [];
        if (catalog.Configuration.CounterPolicy is null || filter != null) return selected;
        var queue = state.Pending;
        // A tie among approved preferences should not keep rewarding the busiest desk.
        // Look only at prior counter decisions and preserve chronological ordering across cohorts.
        var recent = state.Audit.Where(d => d.Event.At <= at && at - d.Event.At <= TimeSpan.FromDays(14) &&
                CounterReviews.IsCase(d.Event.CaseId))
            .OrderBy(d => d.Event.At).ThenBy(d => d.Id, StringComparer.Ordinal).TakeLast(16).ToArray();
        var ready = Enumerable.Range(0, queue.Count).Where(i =>
        {
            var e = queue[i];
            return e.At <= at && e.Depth == 1 && e.Sender == "BPA" && CounterReviews.Supports(e.CaseId, e.Type) &&
                GovernmentEngine.CanRoute(catalog.Configuration, catalog.Agencies.Single(a => a.Id == e.Recipient), e);
        });
        foreach (var group in ready.GroupBy(i => queue[i].At).Where(g => g.Count() > 1))
        {
            var options = group.Select(i => (Index: i, Approval: Select(catalog, queue[i], false)))
                .Where(x => x.Approval != null).OrderBy(x => x.Approval!.Digest, StringComparer.Ordinal).ToArray();
            if (options.Length == 0) continue;
            int Workload(int index) => recent.Count(d => d.Event.Recipient == queue[index].Recipient) +
                queue.Count(e => e.Recipient == queue[index].Recipient && e.At < queue[index].At);
            var least = options.Min(o => Workload(o.Index));
            var finalists = options.Where(o => Workload(o.Index) == least).ToArray();
            var winner = finalists[GovernmentNarrative.Variant(queue[group.First()].Id, finalists.Length)];
            var first = group.First();
            selected.Add(queue[winner.Index].Id, winner.Approval!);
            (queue[first], queue[winner.Index]) = (queue[winner.Index], queue[first]);
        }
        return selected;
    }
}
