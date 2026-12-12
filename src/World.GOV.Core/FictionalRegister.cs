using System.Text.RegularExpressions;

namespace World.GOV.Core;

public sealed record InstitutionalExample(string ReportId, string IncidentId, string DiagnosticId, IReadOnlyList<string> SourceIds)
{
    public bool Matches(HistoricalPostmortem report) =>
        ReportId == report.Id && IncidentId == report.IncidentId &&
        SourceIds.ToHashSet(StringComparer.Ordinal).SetEquals(report.Summary.Evidence.Sources);
}

public sealed record GovernmentBug(string Id, string Title, string Problem, string Institution, string FictionalStatus,
    string Attempt, string? SuccessfulSolution, string Recurrence, string Regression, string Reform,
    IReadOnlyList<string> VulnerabilityIds, IReadOnlyList<InstitutionalExample> Examples);

public sealed record InstitutionalVulnerability(string Id, string Title, string Metaphor, string Description,
    string FictionalComponent, string Preconditions, string Consequences, string Mitigation, string SuccessfulPattern,
    string FictionalResponse, IReadOnlyList<string> PatternIds);

// Historical context, diagnostics and patterns are reached through references, never copied as fictional claims.
public sealed record FictionalRegister(int SchemaVersion, string Classification,
    IReadOnlyList<GovernmentBug> Bugs, IReadOnlyList<InstitutionalVulnerability> Vulnerabilities)
{
    public const string Path = "fictional-register.json";
    public const int MaxBytes = 128 * 1024;

    public string? ShapeError()
    {
        static bool Text(params string?[] fields) => fields.All(s => !string.IsNullOrWhiteSpace(s) && s.Length <= 600);
        static bool Id(string? id, string format) => id is { Length: <= 96 } && Regex.IsMatch(id, format);
        static bool Unique(IEnumerable<string> values) =>
            values.Select(v => v.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() == values.Count();

        if (SchemaVersion != 1 || Classification != "Fictional" ||
            Bugs is not { Count: >= 1 and <= 64 } || Vulnerabilities is not { Count: >= 1 and <= 64 })
            return "Expected a version 1 fictional register with 1 to 64 records per collection.";
        foreach (var v in Vulnerabilities)
            if (v is null || !Id(v.Id, @"\AGOV-VULN-[0-9]{4}\z") ||
                !Text(v.Title, v.Metaphor, v.Description, v.FictionalComponent, v.Preconditions, v.Consequences,
                    v.Mitigation, v.SuccessfulPattern, v.FictionalResponse) ||
                v.PatternIds is not { Count: <= 8 } || v.PatternIds.Any(p => !Id(p, @"\AADP-[0-9]{3}\z")) || !Unique(v.PatternIds))
                return "Invalid fictional vulnerability, component or administrative pattern.";
        var ids = Vulnerabilities.Select(v => v.Id).ToHashSet(StringComparer.Ordinal);
        foreach (var bug in Bugs)
        {
            if (bug is null || !Id(bug.Id, @"\AGOV-BUG-[0-9]{4}\z") ||
                !Text(bug.Title, bug.Problem, bug.Institution, bug.Attempt, bug.Recurrence, bug.Regression, bug.Reform) ||
                bug.FictionalStatus is not ("Open" or "Deferred" or "Reopened" or "Administratively resolved" or "Actually resolved") ||
                (bug.SuccessfulSolution is not null || bug.FictionalStatus == "Actually resolved") && !Text(bug.SuccessfulSolution) ||
                bug.VulnerabilityIds is not { Count: >= 1 and <= 8 } || !bug.VulnerabilityIds.All(ids.Contains) ||
                !Unique(bug.VulnerabilityIds) || bug.Examples is not { Count: >= 1 and <= 8 })
                return "Invalid fictional issue, resolution or vulnerability link.";
            foreach (var example in bug.Examples)
                if (example is null || !PublishedPostmortem.IsId(example.ReportId) || !PublishedPostmortem.IsId(example.IncidentId) ||
                    !Id(example.DiagnosticId, @"\AGOV[0-9]{3,4}\z") || example.SourceIds is not { Count: >= 1 and <= 8 } ||
                    !example.SourceIds.All(HistoricalPostmortem.IsSourceId) || !Unique(example.SourceIds))
                    return "Every example needs report, incident, diagnostic and evidence references.";
            if (!Unique(bug.Examples.Select(e => e.ReportId))) return "Repeated historical example.";
        }
        if (ids.Count != Vulnerabilities.Count || !Unique(Bugs.Select(b => b.Id)) || !Unique(Bugs.Select(b => b.Title)) ||
            !Unique(Vulnerabilities.Select(v => v.Title)) || !ids.SetEquals(Bugs.SelectMany(b => b.VulnerabilityIds)))
            return "Consolidate duplicate concepts and link each vulnerability to an evidenced issue.";
        return null;
    }
}
