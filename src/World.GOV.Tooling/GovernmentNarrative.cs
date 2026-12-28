using System.Globalization;
using System.Text.RegularExpressions;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Reviewed authored templates, selected by stable identity and rendered once from typed state.</summary>
public static partial class GovernmentNarrative
{
    private static readonly HashSet<string> Tokens = new(StringComparer.Ordinal)
    {
        "decision", "case", "agency", "problem", "status", "approved", "expenditure", "baseline",
        "originalOverrun", "reportedOverrun", "deadline", "fundingRequested", "fundingAllocated",
        "evidenceCount", "committeeCount", "documentCount", "retentionCount", "previousAgency", "event"
    };

    public static bool IsValidTemplate(string template) => template.Contains("{decision}", StringComparison.Ordinal) &&
        Placeholder().Matches(template).All(x => Tokens.Contains(x.Groups[1].Value)) &&
        !Placeholder().Replace(template, "").ContainsAnyBrace();

    private static bool ContainsAnyBrace(this string value) => value.Contains('{') || value.Contains('}');

    public static string Report(AgencyManifest agency, string operation, AdministrativeEvent message,
        AdministrativeCase original, OperationOutcome outcome)
    {
        var candidates = agency.ReportVariants.Where(x => x.Operation == operation).OrderBy(x => x.Id, StringComparer.Ordinal).ToArray();
        var template = candidates.Length == 0 ? agency.ReportTemplate : candidates[Variant(message.Id, candidates.Length)].Body;
        var record = outcome.Case;
        string Number(decimal value) => value.ToString("0.##", CultureInfo.InvariantCulture);
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["decision"] = outcome.Explanation, ["case"] = original.PublicReference ?? original.Id, ["agency"] = agency.Id,
            ["problem"] = original.OriginalProblem, ["status"] = record.Status,
            ["approved"] = Number(record.Budget.Approved), ["expenditure"] = Number(record.Budget.Expenditure),
            ["baseline"] = Number(record.Budget.ReportingBaseline), ["originalOverrun"] = Number(record.Budget.OriginalOverrun),
            ["reportedOverrun"] = Number(record.Budget.ReportedOverrun), ["deadline"] = record.CurrentDeadline.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["fundingRequested"] = Number(record.Funding.Sum(x => x.Requested)), ["fundingAllocated"] = Number(record.Funding.Sum(x => x.Allocated)),
            ["evidenceCount"] = record.Evidence.Count.ToString(CultureInfo.InvariantCulture),
            ["committeeCount"] = record.Committees.Count.ToString(CultureInfo.InvariantCulture),
            ["documentCount"] = record.Documents.Count.ToString(CultureInfo.InvariantCulture),
            ["retentionCount"] = record.RetentionReviews.Count.ToString(CultureInfo.InvariantCulture),
            ["previousAgency"] = original.AssignedAgency, ["event"] = message.Type
        };
        // A single replacement pass never interprets braces inside supplied values as new template content.
        return Placeholder().Replace(template, match => values[match.Groups[1].Value]);
    }

    internal static string Headline(string agency, string title, string operation) => operation switch
    {
        "review.receipt" => "DIA — Duty log closed without a new discrepancy",
        "review.compare" => "DIA — Earlier return checked against the counter log",
        "review.tally" => "DIA — Second count confirms a disagreement",
        "review.investigate" => "DIA — Missing entry prompts an inquiry",
        _ => $"{agency} — {title}"
    };

    public static string RepositoryTitle(NormalizedRepositoryEvent item)
    {
        string[] titles = item.Type switch
        {
            "PushEvent" => ["Infrastructure revision requests retrospective intelligence review", "National source infrastructure acquires another change record"],
            "PullRequestEvent" => ["Petition for administrative improvement enters intelligence review", "Proposed improvement requires a procedural compatibility assessment"],
            "IssuesEvent" => ["Public issue enters fictional procedural classification", "Repository concern receives an additional administrative file"],
            "ForkEvent" => ["Independent repository exercises its constitutional right to depart", "Territorial decentralization requires a fictional recognition file"],
            _ => throw new ArgumentException("Unsupported normalized event category.")
        };
        return "Fictional review: " + titles[Variant(item.Id, titles.Length)];
    }

    public static string ScheduledTitle(AgencyManifest agency, string period) => agency.Id switch
    {
        "DIA" => $"Absence of detected threats requires further investigation — {period}",
        "MFA" => $"Fictional allocation seeks a compliant reporting baseline — {period}",
        "DOJ" => $"Review of the justification for conducting this review — {period}",
        "BPA" => $"Responsibility transfer awaits procedural acknowledgment — {period}",
        "DEA" => $"Schedule assurance through prospective deadline relocation — {period}",
        "DPA" => $"Record retention review requests confirmation of retained records — {period}",
        "MOT" => $"Official administrative success bulletin awaits its conclusion — {period}",
        _ => $"{agency.Id} administrative review — {period}"
    };

    internal static int Variant(string id, int count) => (int)(Convert.ToUInt32(GovernmentEngine.StableId(id)[4..12], 16) % (uint)count);
    [GeneratedRegex("\\{([^{}]+)\\}")]
    private static partial Regex Placeholder();
}
