using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Substantive fictional records; money and ink never control real budgets or data retention.</summary>
internal static class GovernmentCaseRecords
{
    public static AdministrativeCase Apply(string operation, OperationContext context)
    {
        var item = context.Case;
        var message = context.Event;
        var id = GovernmentEngine.StableId(message.Id, operation, "record");
        switch (operation)
        {
            case "investigation.open":
            case "legitimacy.audit":
                item = item with { Evidence = [.. item.Evidence, new(id, message.Id, message.Type, message.At,
                    "No independently verified evidence of a real threat is asserted.", "Unsubstantiated fictional concern",
                    "Generated fictional assessment; source event identifiers describe administrative provenance, not evidence about people.")] };
                break;
            case "funding.approve":
            case "funding.reject":
                item = item with { Funding = [.. item.Funding, new(id, message.Recipient, message.Sender, message.At,
                    item.Budget.Approved, operation == "funding.approve" ? item.Budget.Approved : 0,
                    operation == "funding.approve" ? "Approved fictional allocation" : "Disputed unfunded mandate", message.Id)] };
                break;
            case "committee.establish":
                item = item with { Committees = [.. item.Committees, new(id, message.Recipient,
                    item.ParticipatingAgencies.Append(message.Recipient).Distinct().Order(StringComparer.Ordinal).ToArray(), message.At,
                    "Determine whether another committee is required. The original problem remains unresolved.", message.Id)] };
                break;
            case "retention.review":
                item = item with { RetentionReviews = [.. item.RetentionReviews, .. item.Documents.Select(document =>
                    new RetentionReview(GovernmentEngine.StableId(id, document.Id), document.Id, message.At,
                        Math.Max(0, item.RetentionReviews.LastOrDefault(x => x.DocumentId == document.Id)?.VisibleInkPercent - 25 ?? 75),
                        "Fictional ink reduced; the original document and every review remain retained.", message.Id))] };
                break;
        }
        if (operation is "documentation.request" or "justification.issue" or "success.announce" or "investigation.open")
        {
            var body = operation switch
            {
                "documentation.request" => "Form B-47: explain why Form B-47 has not already been completed. Fictional access code: COMMITTEE-47.",
                "justification.issue" => "Legal opinion: this administrative decision is justified by its own existence. No real legal opinion is expressed.",
                "success.announce" => "Official fictional bulletin: administrative success has been announced. The underlying problem remains unresolved.",
                _ => "Investigation memorandum: a fictional concern has been registered. No accusation about any real person is made."
            };
            item = item with { Documents = [.. item.Documents, new(id, message.Recipient, operation, message.At, body,
                body.Replace("COMMITTEE-47", "[FICTIONAL REDACTION]", StringComparison.Ordinal), true, message.Id)] };
        }
        return item;
    }
}
