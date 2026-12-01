using World.GOV.Core.Government;

namespace World.GOV.Tooling;

internal sealed partial class InstitutionalOperations
{
    private static OperationOutcome WrapRule(OperationContext c) => Record(c,
        "The original permit rule still executes beneath an exception layer.", "The permit code has been modernized.",
        new() { ["Original law version"] = 1, ["Central law version"] = 2, ["Exception layers"] = 1 },
        [new("RULE-2", "RULE-1", "wraps"), new("STRATEGY-1", "PROMISE-1", "sponsors")]);

    private static OperationOutcome Permit(OperationContext c) => Record(c,
        "The permit office authorized construction under its local copy.", "Housing supply measures are in force.",
        new() { ["Permit office version"] = Value(c, "Original law version") },
        [new(c.Event.Recipient, "SIM-SITE", "permits")]);

    private static OperationOutcome Freeze(OperationContext c)
    {
        var conflict = Links(c, "permits").Any(link => link.To == "SIM-SITE");
        return Record(c, conflict ? "The same site has both a permit and a moratorium." : "A moratorium is in force.",
            "The planning restriction has been implemented.", new()
            {
                ["Planning office version"] = Value(c, "Central law version"),
                ["Conflicting decisions"] = conflict ? 2 : 0
            }, [new(c.Event.Recipient, "SIM-SITE", "restricts")]);
    }

    private static OperationOutcome WaitForApproval(OperationContext c)
    {
        var conflict = Value(c, "Conflicting decisions") > 0;
        InstitutionalLink[] waits = conflict
            ? [new(c.Event.Recipient, c.Event.Sender, "awaits approval"), new(c.Event.Sender, c.Event.Recipient, "awaits approval")]
            : [];
        var blocked = HasCycle(waits);
        return Record(c, blocked ? "Both signatories are waiting for each other." : "The approval chain is clear.",
            "Both offices have processed the referral.", new() { ["Circular wait"] = blocked ? 1 : 0 }, waits,
            blocked ? "Pending Authorization" : "Under Review");
    }

    private static OperationOutcome ReplaceStrategy(OperationContext c)
    {
        var oldSponsors = Links(c, "sponsors");
        const string successor = "STRATEGY-2";
        var stillReferenced = oldSponsors.Any(l => l.From == successor && l.To == "PROMISE-1");
        return Record(c, "The election archived the first strategy with its permit reform unfinished.",
            "A successor strategy has been announced.", new()
            {
                ["Previous strategy version"] = 1, ["Current strategy version"] = 2,
                ["Active promise references"] = stillReferenced ? 1 : 0,
                ["Archived promises"] = oldSponsors.Count(l => l.To == "PROMISE-1" && l.From != successor)
            }, [new(successor, "STRATEGY-1", "supersedes")]);
    }

    private static OperationOutcome AssignCredit(OperationContext c)
    {
        var decision = c.History.LastOrDefault(d => d.Operation == "law.permit");
        var origin = decision?.Event.Recipient ?? c.Event.Sender;
        var failed = Value(c, "Circular wait") != 0;
        var popular = Value(c, "Conflicting decisions") == 0;
        return Record(c, "The first permit remains signed in the decision journal.",
            failed ? "Responsibility for the combined outcome is under investigation." : "Responsibility has been confirmed.",
            new() { ["Fictional popularity vote"] = popular ? 1 : 0 },
            [new("SIM-PERMIT", origin, "originated at"), new("SIM-PERMIT", popular ? "EXECUTIVE" : "DPA", "public referral"),
                new("SIM-REFORM", failed ? "UNRESOLVED" : origin, "official owner")]);
    }

    private static OperationOutcome ReviseBulletin(OperationContext c)
    {
        var first = c.History.FirstOrDefault(d => d.Operation == "law.freeze");
        InstitutionalLink[] links = first is null ? [] : [new(ReportId(c.Event.Id), ReportId(first.Id), "reinterprets")];
        return Record(c, "The moratorium and the original permit remain in the journal.",
            "Both initiatives have been successfully implemented.", links: links, status: "Administratively Resolved");
    }

    private static string ReportId(string eventId) => GovernmentEngine.StableId(eventId, "report");
}
