using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace World.GOV.Core;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record Achievement(string Id, string ReportId);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ConstructivePattern(string Id, string Title, string Problem, string Mechanism, string Benefit,
    string Limitation, string FailureMode, string ReviewReference, IReadOnlyList<string> AchievementIds,
    IReadOnlyList<HistoricalNodeRef> Dependencies, IReadOnlyList<string> AntiPatternIds);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record FictionalPullRequest(string AchievementId, string Reviewer, string Review, string Merge);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CivilizationalLibrary(int SchemaVersion, IReadOnlyList<Achievement> Achievements,
    IReadOnlyList<ConstructivePattern> Patterns, IReadOnlyList<FictionalPullRequest> FictionalPullRequests)
{
    public const string Path = "civilizational-library.json";
    public const int MaxBytes = 128 * 1024;

    public static bool SupportsAchievement(HistoricalPostmortem report) =>
        report.Kind == "Successful change" && report.ShapeError() is null &&
        report.Summary.Evidence.EvidenceStatus == "Documented" &&
        report.Sections["outcomes"].Claims.Any(c => c.Evidence.EvidenceStatus == "Documented") &&
        report.Sections["impact"].Claims.Count > 0;

    public string? ShapeError()
    {
        static bool Text(string? s) => s is { Length: <= 600 } && !string.IsNullOrWhiteSpace(s);
        static bool Id(string? id, string prefix) => id is { Length: <= 80 } &&
            id.StartsWith(prefix, StringComparison.Ordinal) && PublishedPostmortem.IsId(id);
        static bool Unique<T>(IEnumerable<T> values) => values.Distinct().Count() == values.Count();

        if (SchemaVersion != 1 || Achievements is not { Count: >= 1 and <= 64 } ||
            Achievements.Any(a => a is null || !Id(a.Id, "ACH-") || !PublishedPostmortem.IsId(a.ReportId)) ||
            !Unique(Achievements.Select(a => a.Id)) || !Unique(Achievements.Select(a => a.ReportId)))
            return "Expected distinct achievements and report references.";
        var ids = Achievements.Select(a => a.Id).ToHashSet(StringComparer.Ordinal);
        if (Patterns is not { Count: >= 1 and <= 64 } ||
            Patterns.Any(p => p is null || !Id(p.Id, "CDP-") || !Text(p.Title) || !Text(p.Problem) ||
                !Text(p.Mechanism) || !Text(p.Benefit) || !Text(p.Limitation) || !Text(p.FailureMode) ||
                !Text(p.ReviewReference) || p.AchievementIds is not { Count: >= 1 and <= 8 } ||
                !Unique(p.AchievementIds) || !p.AchievementIds.All(ids.Contains) ||
                p.Dependencies is not { Count: <= 8 } || !Unique(p.Dependencies) ||
                p.Dependencies.Any(d => d?.IsValid != true || d.Kind == "AdministrativePattern") ||
                p.AntiPatternIds is not { Count: <= 8 } || !Unique(p.AntiPatternIds) ||
                p.AntiPatternIds.Any(id => id is null || !Regex.IsMatch(id, @"\AADP-[0-9]{3}\z"))) ||
            !Unique(Patterns.Select(p => p.Id)) || !ids.SetEquals(Patterns.SelectMany(p => p.AchievementIds)))
            return "Each pattern needs context, tradeoffs, review and valid links. Each achievement needs a pattern.";
        if (FictionalPullRequests is not { Count: <= 64 } ||
            FictionalPullRequests.Any(f => f is null || !ids.Contains(f.AchievementId) ||
                !Text(f.Reviewer) || !Text(f.Review) || !Text(f.Merge)) ||
            !Unique(FictionalPullRequests.Select(f => f.AchievementId)))
            return "Expected at most one fictional review per achievement.";
        return null;
    }
}
