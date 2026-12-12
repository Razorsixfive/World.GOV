using System.Security.Cryptography;
using System.Text;

namespace World.GOV.Core.Government;

public static class AdministrativeIdentity
{
    public static string StableId(params string[] parts) => "ADM-" + Convert.ToHexString(
        SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('\n', parts))).AsSpan(0, 12));

    public static bool Valid(string? id) => id is { Length: >= 2 and <= 80 } && char.IsAsciiLetterUpper(id[0]) &&
        id.All(c => char.IsAsciiLetterUpper(c) || char.IsAsciiDigit(c) || c == '-');
}

public sealed record OperationsWindow(int Cases, int Processed, int Closed, int Resolved, int Solved, long? Extensions)
{
    public int Unsolved => Cases - Solved;
    public long? Debt => Unsolved + Extensions;

    public static OperationsWindow Measure(IReadOnlyList<PublicCaseSummary> rows)
    {
        if (rows.Count > 100 || rows.Any(row => row is null || !AdministrativeIdentity.Valid(row.Id) ||
            row.EventTypes is null || row.DeadlineExtensions < 0 || string.IsNullOrWhiteSpace(row.Status)) ||
            rows.DistinctBy(row => row.Id).Count() != rows.Count)
            throw new InvalidDataException("Invalid case window.");

        return new(rows.Count, rows.Count(r => r.EventTypes.Count > 0), rows.Count(r => r.Status == "Closed"),
            rows.Count(r => r.Status == "Administratively Resolved"), rows.Count(r => r.ProblemSolved),
            rows.All(r => r.OriginalDeadline.HasValue && r.CurrentDeadline.HasValue)
                ? rows.Sum(r => (long)r.DeadlineExtensions) : null);
    }
}

public sealed record TraceStep(AdministrativeDecision Decision, int? Parent, IReadOnlyList<int> Children,
    bool Repeated, FundingDecision? Funding, AdministrativeCommittee? Committee, GovernmentReport? Report)
{
    public bool Rejected => Decision.Operation == "funding.reject" ||
        Decision.ConstitutionalTransition?.Outcome == ConstitutionalOutcome.AuthorityDenied;
}

public sealed record AdministrativeTrace(IReadOnlyList<TraceStep> Steps)
{
    public const int MaxNodes = 256, MaxDepth = 64, MaxChildren = 32;

    public static AdministrativeTrace Create(PublicCase detail)
    {
        var record = detail.Record;
        if (record is not { ApprovedForPublicRelease: true, Funding.Count: <= MaxNodes, Committees.Count: <= MaxNodes }
            || !AdministrativeIdentity.Valid(record.Id) || detail.Timeline is not { Count: <= MaxNodes }
            || detail.Reports is not { Count: <= MaxNodes })
            throw new InvalidDataException("Invalid trace scope.");

        var events = new Dictionary<string, int>(StringComparer.Ordinal);
        var reports = new Dictionary<string, GovernmentReport>(StringComparer.Ordinal);
        var funding = new Dictionary<string, FundingDecision>(StringComparer.Ordinal);
        var committees = new Dictionary<string, AdministrativeCommittee>(StringComparer.Ordinal);
        foreach (var report in detail.Reports)
            if (report is not { ApprovedForPublicRelease: true } || report.CaseId != record.Id ||
                !AdministrativeIdentity.Valid(report.Id) || !reports.TryAdd(report.Id, report))
                throw new InvalidDataException("Invalid trace report.");
        foreach (var item in record.Funding)
            if (item is null || !AdministrativeIdentity.Valid(item.EventId) || !funding.TryAdd(item.EventId, item))
                throw new InvalidDataException("Invalid trace funding.");
        foreach (var item in record.Committees)
            if (item is null || !AdministrativeIdentity.Valid(item.EventId) || !committees.TryAdd(item.EventId, item))
                throw new InvalidDataException("Invalid trace committee.");

        foreach (var decision in detail.Timeline)
        {
            if (decision?.Event is not { } e || e.CaseId != record.Id || e.CorrelationId != record.Id ||
                !AdministrativeIdentity.Valid(e.Id) || decision.Id != e.Id || !events.TryAdd(e.Id, events.Count) ||
                e.Depth is < 0 or > MaxDepth || e.CausationId is not null && !AdministrativeIdentity.Valid(e.CausationId) ||
                string.IsNullOrWhiteSpace(decision.Operation) ||
                decision.Finding is { } finding && (finding.Links is not { Count: <= 16 } ||
                    finding.Links.Any(l => l is null) || finding.Links.Distinct().Count() != finding.Links.Count))
                throw new InvalidDataException("Invalid trace event.");
        }

        // Links use event identity only. Strictly increasing depth excludes cycles without recursion.
        var children = detail.Timeline.Select(_ => new List<int>()).ToArray();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var steps = new List<TraceStep>();
        foreach (var decision in detail.Timeline)
        {
            var e = decision.Event;
            int? parent = null;
            if (e.CausationId is { } cause && events.TryGetValue(cause, out var index))
            {
                if (detail.Timeline[index].Event.Depth + 1 != e.Depth || children[index].Count >= MaxChildren)
                    throw new InvalidDataException("Invalid causal edge.");
                children[index].Add(steps.Count);
                parent = index;
            }
            var report = reports.GetValueOrDefault(AdministrativeIdentity.StableId(e.Id, "report"));
            if (report is not null && (report.Agency != e.Recipient || report.At != e.At))
                throw new InvalidDataException("Report provenance mismatch.");
            if (decision.Finding is { } finding)
            {
                if (report is null) throw new InvalidDataException("Missing issuing report.");
                foreach (var link in finding.Links.Where(l => l.Kind is "cites report" or "reinterprets" or "revises"))
                    if (link.From != report.Id || link.To == report.Id || !AdministrativeIdentity.Valid(link.To) ||
                        !reports.TryGetValue(link.To, out var cited) || cited.At > e.At)
                        throw new InvalidDataException("Invalid report citation.");
            }
            steps.Add(new(decision, parent, children[steps.Count], !seen.Add(decision.Operation),
                funding.GetValueOrDefault(e.Id), committees.GetValueOrDefault(e.Id), report));
        }
        return new(steps);
    }
}
