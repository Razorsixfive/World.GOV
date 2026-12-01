using System.Globalization;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Each finding belongs to one signed decision. Reviews read only the journal for their case.</summary>
internal sealed partial class InstitutionalOperations(string id, Func<OperationContext, OperationOutcome> evaluate) : IAdministrativeOperation
{
    public string Id => id;
    public OperationOutcome Execute(OperationContext context) => evaluate(context);

    public static readonly InstitutionalOperations[] All =
    [
        new("application.file", FileApplication), new("application.retry", RetryApplication),
        new("application.charge", ChargeFees), new("application.close", ReviewService), new("application.return", ReportService),
        new("reform.oversight", AddOversight), new("reform.retain", RetainOffice),
        new("reform.return", OfficeReturn), new("reform.correct", ReviseTarget),
        new("law.wrap", WrapRule), new("law.permit", Permit), new("law.freeze", Freeze),
        new("law.wait", WaitForApproval), new("law.election", ReplaceStrategy),
        new("law.attribute", AssignCredit), new("law.revise", ReviseBulletin),
        new("signal.detect", Detect), new("signal.review", ReviewSignals), new("signal.verify", VerifySources),
        new("signal.classify", Classify), new("signal.deny", Deny)
    ];

    private static readonly HashSet<string> Ids = All.Select(op => op.Id).ToHashSet(StringComparer.Ordinal);
    public static bool Handles(string operation) => Ids.Contains(operation);
    public static string? RequiredRole(string operation) => operation switch
    {
        "signal.detect" or "signal.verify" => "assessment",
        "signal.review" or "signal.classify" => "verification",
        _ => null
    };

    private static decimal Value(OperationContext c, string key) =>
        c.History.Select(d => d.Finding?.Measures).LastOrDefault(m => m?.ContainsKey(key) == true)?.GetValueOrDefault(key) ?? 0;

    private static InstitutionalLink[] Links(OperationContext c, string kind) =>
        c.History.SelectMany(d => d.Finding?.Links ?? []).Where(link => link.Kind == kind).Distinct().ToArray();

    // Kahn's algorithm handles disconnected components and repeated edges without recursion.
    internal static bool HasCycle(IEnumerable<InstitutionalLink> dependencies)
    {
        var edges = dependencies.Select(e => (e.From, e.To)).Distinct().ToArray();
        var children = edges.ToLookup(e => e.From, e => e.To, StringComparer.Ordinal);
        var incoming = edges.SelectMany(e => new[] { e.From, e.To }).Distinct().ToDictionary(n => n, _ => 0);
        foreach (var edge in edges) incoming[edge.To]++;
        var ready = new Queue<string>(incoming.Where(n => n.Value == 0).Select(n => n.Key));
        var visited = 0;
        while (ready.TryDequeue(out var node))
        {
            visited++;
            foreach (var child in children[node])
                if (--incoming[child] == 0) ready.Enqueue(child);
        }
        return visited != incoming.Count;
    }

    private static OperationOutcome Record(OperationContext c, string actual, string official,
        Dictionary<string, decimal>? measures = null, InstitutionalLink[]? links = null, string status = "Under Review")
    {
        var finding = new InstitutionalFinding(actual, official, measures ?? [], links ?? []);
        var readings = string.Join(", ", finding.Measures.Select(m => $"{m.Key} = {m.Value.ToString(CultureInfo.InvariantCulture)}"));
        return new(c.Case with { Status = status }, $"{actual} {official}" + (readings.Length == 0 ? "" : $" Ledger: {readings}."), finding);
    }

    private static OperationOutcome FileApplication(OperationContext c)
    {
        InstitutionalLink[] forms = [new("FORM-A", "FORM-B", "requires"), new("FORM-B", "FORM-A", "requires")];
        return Record(c, "Neither certificate can be issued first.", "The applicant has provided insufficient documentation.",
            new() { ["Prerequisite cycles detected"] = HasCycle(forms) ? 1 : 0 }, forms, "Awaiting Documentation");
    }

    private static OperationOutcome RetryApplication(OperationContext c)
    {
        var blocked = HasCycle(Links(c, "requires"));
        var attempts = Math.Min(2, Value(c, "Repeat requests") + (blocked ? 1 : 0));
        return Record(c, blocked ? "The missing certificate still depends on the application." : "The checklist contains no cycle.",
            "The same checklist has been reviewed.", new() { ["Repeat requests"] = attempts },
            blocked ? [new(c.Case.Id, "FORM-B", "requests again")] : [],
            status: blocked ? "Awaiting Documentation" : "Under Review");
    }

    private static OperationOutcome ChargeFees(OperationContext c)
    {
        const decimal opening = 100.25m;
        var balance = opening;
        var amounts = new Dictionary<string, decimal> { ["Opening balance"] = opening };
        foreach (var (desk, rate) in new[] { ("Intake fee", .10m), ("Review fee", .05m), ("Receipt fee", .02m) })
        {
            var fee = decimal.Round(balance * rate, 2, MidpointRounding.ToEven);
            amounts.Add(desk, fee);
            balance -= fee;
        }
        amounts.Add("Total fees", opening - balance);
        amounts.Add("Closing balance", balance);
        return Record(c, "Each desk charged the remaining fictional balance.", "The receipt has itself been receipted.", amounts);
    }

    private static OperationOutcome ReviewService(OperationContext c)
    {
        var failed = Value(c, "Repeat requests");
        var closed = failed >= 2;
        var attempted = failed + 1;
        var accepted = Math.Min(attempted, 1);
        return Record(c, closed ? "The fictional application counter is closed." : "The fictional counter is open.",
            "Only accepted complaints enter the performance return.", new()
            {
                ["Failed requests before review"] = failed, ["Service available"] = closed ? 0 : 1,
                ["Requests admitted after review"] = closed ? 0 : 1,
                ["Failures after review"] = !closed && HasCycle(Links(c, "requires")) ? 1 : 0,
                ["Attempted complaints"] = attempted, ["Accepted complaints"] = accepted, ["Rejected complaints"] = attempted - accepted
            });
    }

    private static OperationOutcome ReportService(OperationContext c)
    {
        var available = Value(c, "Service available") == 1;
        return Record(c, available ? "The counter can receive applications." : "The applicant still has no route to a permit.",
            available ? "The counter is receiving applications." : "No further service failures have been reported.",
            new() { ["Underlying service available"] = available ? 1 : 0, ["Reported service healthy"] = Value(c, "Failures after review") == 0 ? 1 : 0 },
            status: "Administratively Resolved");
    }

    private static OperationOutcome AddOversight(OperationContext c)
    {
        var committees = c.Case.Committees;
        var parent = committees.LastOrDefault()?.Id ?? c.Case.Id;
        // The forecast may grow after the representative committee register is full.
        const int maximumRepresentatives = 4;
        var item = committees.Count < maximumRepresentatives ? GovernmentCaseRecords.Apply("committee.establish", c) : c.Case;
        var previous = Math.Max(1, Value(c, "Theoretical committees"));
        return Record(c with { Case = item }, "Oversight increased the number of standing committees.",
            "Each new committee has been assigned a reduction mandate.", new()
            {
                ["Initial committees"] = 1, ["Target committees"] = 0, ["Standing committees"] = item.Committees.Count,
                ["Theoretical committees"] = Math.Min(1024, 2 * previous),
                ["Mandate extensions"] = item.DeadlineRevisions.Count,
                ["Overlapping mandates"] = item.Committees.GroupBy(x => x.Mandate).Sum(group => group.Count() - 1)
            }, item.Committees.Count > committees.Count ? [new(item.Committees[^1].Id, parent, "oversees")] : []);
    }

    private static OperationOutcome RetainOffice(OperationContext c)
    {
        var posts = c.Case.Committees.Count;
        var allocation = c.Case.Funding.Sum(f => f.Allocated);
        return Record(c, "The review office closed with its appropriation and posts still assigned.",
            "The closure target has been achieved.", new()
            {
                ["Office terminated"] = 1, ["Retained posts"] = posts, ["Retained allocation"] = allocation
            }, status: "Closed");
    }

    private static OperationOutcome OfficeReturn(OperationContext c)
    {
        var active = Value(c, "Office terminated") == 1 && Value(c, "Retained allocation") > 0;
        return Record(c, active ? "The closed office filed a funded activity return." : "The closed office has no funded return.",
            "Institutional continuity confirmed.", new() { ["Post-termination returns"] = active ? 1 : 0 });
    }

    private static OperationOutcome ReviseTarget(OperationContext c)
    {
        var originalMet = Value(c, "Standing committees") <= Value(c, "Target committees");
        var returns = Value(c, "Post-termination returns");
        return Record(c, "The original reduction target remains on file.", "The revised target counts completed returns.", new()
        {
            ["Original objective met"] = originalMet ? 1 : 0, ["Revised target returns"] = 1,
            ["Completed returns"] = returns, ["Revised objective met"] = returns >= 1 ? 1 : 0
        }, status: "Administratively Resolved");
    }
}
