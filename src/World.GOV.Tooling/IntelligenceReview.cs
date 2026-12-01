using World.GOV.Core.Government;

namespace World.GOV.Tooling;

internal sealed partial class InstitutionalOperations
{
    // A small fixed signal set with known truth, wholly independent of repository observations.
    private static readonly (int Score, bool Threat)[] Signals = [(90, true), (65, false), (55, false), (45, false), (20, false)];

    private static string Authority(OperationContext c, string role)
    {
        var desk = c.Desks.Single(d => d.Role == role);
        return $"{desk.Country ?? "WORLD"}/{c.Event.Recipient}/{desk.Id}";
    }

    private static OperationOutcome Detect(OperationContext c)
    {
        const int initial = 80, target = 4;
        var originalCount = Signals.Count(signal => signal.Score >= initial);
        var threshold = originalCount < target ? initial / 2 : initial;
        var detected = Signals.Where(signal => signal.Score >= threshold).ToArray();
        const int intake = 12;
        var issuer = Authority(c, "assessment");
        return Record(c with { Case = c.Case with { Classification = "Restricted" } },
            "Lowering the threshold admitted routine signals to the threat register.",
            "The detection quota has been met.", new()
            {
                ["Original threshold"] = initial, ["Revised threshold"] = threshold, ["Original detections"] = originalCount,
                ["Reported detections"] = detected.Length, ["False positives"] = detected.Count(s => !s.Threat),
                ["Detection increase (%)"] = (detected.Length - originalCount) * 100m / originalCount,
                ["Synthetic signals received"] = intake, ["Signals analyzed"] = Signals.Length,
                ["Analytical backlog"] = intake - Signals.Length, ["Fictional storage capacity"] = 6,
                ["Units above storage capacity"] = Math.Max(0, intake - Signals.Length - 6), ["Author clearance"] = c.Desks.Single(d => d.Role == "assessment").Clearance
            }, [new("DOSSIER-A", issuer, "issued by"), new("DOSSIER-A", "SYNTHETIC-BATCH-1", "source"),
                new(issuer, "CRITICAL", "assesses")], status: "Under Investigation");
    }

    private static OperationOutcome ReviewSignals(OperationContext c)
    {
        var reviewer = Authority(c, "verification");
        var first = c.History.LastOrDefault(d => d.Operation == "signal.detect");
        if (first is null) return MissingAssessment(c);
        var issuer = Links(c, "issued by").FirstOrDefault(l => l.From == "DOSSIER-A")?.To;
        if (issuer is null) return MissingAssessment(c);
        var confirmed = Value(c, "Reported detections") - Value(c, "False positives");
        var assessment = confirmed >= 4 ? "CRITICAL" : "STABLE";
        var conflict = Links(c, "assesses").Any(l => l.To != assessment);
        var relationship = new InstitutionalLink(issuer, reviewer, "shares assessments with");
        var prior = c.PriorTrustReviews.FirstOrDefault(f => f.Links.Contains(relationship));
        var trust = prior?.Measures["Institutional trust (%)"] ?? 50;
        return Record(c, conflict ? "The reviewing desk disputes the issuing desk’s assessment." : "The desks agree.",
            "Both signed assessments are authoritative.", new()
            {
                ["Confirmed signals"] = confirmed, ["Contradictory assessments"] = conflict ? 2 : 0,
                ["Initial institutional trust (%)"] = trust, ["Institutional trust (%)"] = Math.Clamp(trust + (conflict ? -15 : 5), 0, 100),
                ["Synthetic liaison sponsors"] = new[] { issuer, reviewer }.Distinct().Count()
            }, [relationship, new("DOSSIER-B", reviewer, "issued by"), new(reviewer, assessment, "assesses"),
                new("DOSSIER-B", "DOSSIER-A", "cites dossier"), new(ReportId(c.Event.Id), ReportId(first.Id), "cites report"),
                new("SIM-LIAISON", issuer, "employed by"), new("SIM-LIAISON", reviewer, "employed by"),
                new("SIM-LIAISON", issuer == reviewer ? issuer : "UNRESOLVED", "sole employer"),
                new(reviewer, issuer, "investigates")], status: "Under Investigation");
    }

    private static OperationOutcome VerifySources(OperationContext c)
    {
        var previous = c.History.LastOrDefault(d => d.Operation == "signal.review");
        if (previous is null) return MissingAssessment(c);
        var reviewers = Links(c, "issued by");
        var issuer = Authority(c, "assessment");
        var reviewer = reviewers.FirstOrDefault(l => l.From == "DOSSIER-B")?.To;
        if (reviewer is null) return MissingAssessment(c);
        var reverse = new InstitutionalLink("DOSSIER-A", "DOSSIER-B", "cites dossier");
        var citations = Links(c, "cites dossier").Append(reverse).ToArray();
        var circular = HasCycle(citations);
        var reachable = new HashSet<string>(StringComparer.Ordinal) { "DOSSIER-A" };
        var queue = new Queue<string>(reachable);
        var references = citations.ToLookup(l => l.From);
        while (queue.TryDequeue(out var dossier))
            foreach (var link in references[dossier])
                if (reachable.Add(link.To)) queue.Enqueue(link.To);
        var independent = Links(c, "source").Where(l => reachable.Contains(l.From)).Select(l => l.To).Distinct().Count();
        var investigation = new InstitutionalLink(issuer, reviewer, "investigates");
        return Record(c, "The citation review traced both dossiers to the same synthetic batch.",
            "Confirmed by multiple independent sources.", new()
            {
                ["Independent sources"] = independent, ["Circular verification"] = circular ? 1 : 0,
                ["Official confidence (%)"] = Math.Min(100, 50 * citations.Length),
                ["Reciprocal investigation"] = HasCycle(Links(c, "investigates").Append(investigation)) ? 1 : 0,
                ["Institutional trust (%)"] = Math.Clamp(Value(c, "Institutional trust (%)") + (circular ? -15 : 5), 0, 100)
            }, [new(issuer, reviewer, "shares assessments with"), reverse, investigation, new(ReportId(c.Event.Id), ReportId(previous.Id), "cites report")], status: "Under Investigation");
    }

    private static OperationOutcome Classify(OperationContext c)
    {
        var verification = c.History.LastOrDefault(d => d.Operation == "signal.verify");
        if (verification is null) return MissingAssessment(c);
        var failed = Value(c, "Circular verification") != 0;
        var level = failed ? 3 : 1;
        const string required = "INDEPENDENT-CERTIFICATE";
        var missing = !Links(c, "issued by").Any(link => link.From == required);
        var revised = c.Case with { Classification = failed ? "Top Secret" : "Restricted" };
        return Record(c with { Case = revised }, "The independent certificate remains a prerequisite for clearance.",
            "The absence of evidence has been successfully classified.", new()
            {
                ["Original classification level"] = 1, ["Revised classification level"] = level,
                ["Author may read revision"] = Value(c, "Author clearance") >= level ? 1 : 0,
                ["Missing verification reports"] = missing ? 1 : 0
            }, [new("SECURITY-STRATEGY", required, "requires"), new(ReportId(c.Event.Id), ReportId(verification.Id), "revises")],
            missing ? "Pending Authorization" : "Under Review");
    }

    private static OperationOutcome Deny(OperationContext c)
    {
        var blocked = Value(c, "Missing verification reports") > 0;
        return Record(c, blocked ? "Verification failed for lack of an independent certificate." : "The verification file is available.",
            blocked ? "We cannot comment on an operation that never occurred." : "The operation is acknowledged.",
            new() { ["Verification completed"] = blocked ? 0 : 1, ["Operation officially acknowledged"] = blocked ? 0 : 1 },
            status: "Administratively Resolved");
    }

    private static OperationOutcome MissingAssessment(OperationContext c) => Record(c,
        "The required assessment has not been issued.", "Independent verification is pending.",
        new() { ["Missing verification reports"] = 1 }, status: "Pending Authorization");
}
