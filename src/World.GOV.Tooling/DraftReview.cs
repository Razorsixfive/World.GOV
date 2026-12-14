using System.Text.Json;
using World.GOV.Core;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public sealed partial class DraftCatalog
{
    private static DraftChange Excluded(DraftContent draft) =>
        new(draft.DraftId, draft.Version, draft.Target, "excluded", null, null, null, [], 0, [], 0, []);

    private static DraftChange Describe(Selection selection)
    {
        var (draft, value, previous, authoredPath) = selection;
        var before = previous is null ? default : JsonSerializer.SerializeToElement(Comparable(previous), Json);
        var after = JsonSerializer.SerializeToElement(Comparable(value), Json);
        var fields = after.EnumerateObject().Where(property => before.ValueKind == JsonValueKind.Undefined ||
            !before.TryGetProperty(property.Name, out var old) || !JsonElement.DeepEquals(property.Value, old))
            .Select(property => property.Name).Order(StringComparer.Ordinal).ToArray();
        var oldReferences = References(previous).ToHashSet(StringComparer.Ordinal);
        var newReferences = References(value).ToHashSet(StringComparer.Ordinal);
        var added = PrioritizeEvidence(newReferences.Except(oldReferences));
        var removed = PrioritizeEvidence(oldReferences.Except(newReferences));
        var manifestChange = value is not IncidentInterpretation && draft.Target.Intent == "add" ? draft.Target.Kind switch
        {
            "incident" => "Add the incident file to incidentFiles in its country manifest.",
            "standard" => "Add the standard file to standardFiles in its country manifest.",
            _ => null
        } : null;
        return new(draft.DraftId, draft.Version, draft.Target, "proposed", Title(value), authoredPath, manifestChange,
            fields, added.Length, added.Take(3).ToArray(), removed.Length, removed.Take(3).ToArray());

        static string[] PrioritizeEvidence(IEnumerable<string> references) => references
            .OrderBy(reference => reference.StartsWith("source:", StringComparison.Ordinal) ? 0 : 1)
            .ThenBy(reference => reference, StringComparer.Ordinal).ToArray();
    }

    private static object Comparable(object value) => value switch
    {
        StandardDocument standard => new { markdown = standard.Content },
        GovernmentIncident incident => incident with { Interpretations = null, SourcePath = null, IntroducedInGitCommit = null },
        _ => value
    };

    private static string? Title(object value) => value switch
    {
        HistoricalRelationship row => row.Type,
        HistoricalPostmortem row => row.Title,
        ConstructivePattern row => row.Title,
        Achievement row => row.ReportId,
        IncidentInterpretation row => row.Form,
        GovernmentIncident row => row.Title,
        SourceReference row => row.Title,
        StandardDocument row => row.Title,
        HistoricalPeriod row => row.Name,
        AdministrativePattern row => row.Name,
        _ => null
    };

    private static IEnumerable<string> References(object? value)
    {
        return value switch
        {
            HistoricalRelationship row => WithPrefix("source", row.Evidence.Sources).Concat([row.From.ToString(), row.To.ToString()]),
            HistoricalPostmortem row => WithPrefix("source", row.Claims().SelectMany(c => c.Evidence.Sources))
                .Concat(WithPrefix("relationship", row.RelationshipIds)).Concat(row.RelatedNodes.Select(n => n.ToString()))
                .Concat(WithPrefix("incident", row.Timeline.Select(s => s.IncidentId).OfType<string>().Append(row.IncidentId)))
                .Concat(WithPrefix("pattern", row.Fiction?.PatternIds ?? [])),
            ConstructivePattern row => WithPrefix("achievement", row.AchievementIds).Concat(row.Dependencies.Select(n => n.ToString()))
                .Concat(WithPrefix("pattern", row.AntiPatternIds)),
            Achievement row => [$"report:{row.ReportId}"],
            IncidentInterpretation row => [$"incident:{row.IncidentId}"],
            GovernmentIncident row => WithPrefix("country", row.CountryIds)
                .Concat(WithPrefix("source", row.Historical.Sources))
                .Concat(WithPrefix("incident", row.Relations.Select(link => link.IncidentId)))
                .Concat(WithPrefix("standard", row.Satire?.Standards ?? []))
                .Concat(WithPrefix("pattern", row.Satire?.AdministrativePatterns ?? []))
                .Concat(row.GlobalEventId is null ? [] : [$"event:{row.GlobalEventId}"]),
            HistoricalPeriod row => WithPrefix("source", row.Evidence.Sources.Concat(
                    row.Institutions.Concat(row.Leadership).SelectMany(claim => claim.Evidence.Sources)))
                .Concat(WithPrefix("incident", row.IncidentIds)),
            AdministrativePattern row => WithPrefix("agency", row.Agencies).Concat(WithPrefix("standard", row.Policies))
                .Concat(WithPrefix("scenario", row.Scenarios)).Concat(WithPrefix("pattern", row.RelatedPatterns))
                .Concat(WithPrefix("incident", row.HistoricalIncidents)),
            _ => []
        };

        static IEnumerable<string> WithPrefix(string type, IEnumerable<string> ids) => ids.Select(id => $"{type}:{id}");
    }

    private static void AddReviewFindings(IReadOnlyList<Selection> selected, ContentCatalog catalog,
        IReadOnlyList<AdministrativePattern> patterns, List<ValidationIssue> findings, CancellationToken token)
    {
        foreach (var selection in selected)
        {
            token.ThrowIfCancellationRequested();
            var draft = selection.Draft;
            switch (selection.Value)
            {
                case GovernmentIncident incident:
                    Suggest("GOVDRAFT010", "Records share a global event ID", catalog.Incidents
                        .Where(row => incident.GlobalEventId is not null && IdsEqual(incident.GlobalEventId, row.GlobalEventId ?? ""))
                        .Select(row => row.Id));
                    Suggest("GOVDRAFT011", "Incidents share a country, overlapping recorded dates, and a title or source",
                        IncidentCandidates(catalog, incident));
                    MissingTranslations(catalog.WebsiteLocales.Where(locale => locale.Locale != WebsiteTranslations.EnglishLocale &&
                        !incident.Translations.TryGetValue(locale.Locale, out _)).Select(locale => locale.Locale));
                    break;
                case SourceReference source:
                    var url = ComparableUrl(source.Url);
                    Suggest("GOVDRAFT012", "Sources use the same normalized URL", catalog.Sources
                        .Where(row => url is not null && ComparableUrl(row.Url) == url).Select(row => row.Id));
                    break;
                case StandardDocument standard:
                    Suggest("GOVDRAFT013", "A standard with the same title may be reusable", catalog.Standards
                        .Where(row => IdsEqual(row.Title.Trim(), standard.Title.Trim()) &&
                            (row.Country != standard.Country || row.Id != standard.Id))
                        .Select(row => $"{row.Country}:{row.Id}"));
                    break;
                case AdministrativePattern pattern:
                    Suggest("GOVDRAFT014", "Patterns share a name or alias", patterns
                        .Where(row => IdsEqual(row.Name.Trim(), pattern.Name.Trim()) ||
                            !string.IsNullOrWhiteSpace(row.Alias) && !string.IsNullOrWhiteSpace(pattern.Alias) && IdsEqual(row.Alias.Trim(), pattern.Alias.Trim()))
                        .Select(row => row.Id));
                    break;
                case HistoricalPeriod period:
                    Suggest("GOVDRAFT015", "Constitutional periods may overlap", catalog.FindHistoricalDataset(draft.Target.Country!)!.Periods
                        .Where(row => PeriodsOverlap(period, row)).Select(row => row.Id));
                    break;
                case TranslationEntry when draft.Target.Locale == WebsiteTranslations.EnglishLocale:
                    MissingTranslations(catalog.WebsiteLocales.Where(locale => locale.Locale != WebsiteTranslations.EnglishLocale &&
                        string.IsNullOrWhiteSpace(locale.Strings.GetValueOrDefault(draft.Target.RecordId))).Select(locale => locale.Locale));
                    break;
            }

            void Suggest(string code, string message, IEnumerable<string> ids) =>
                AddFinding(code, message, ids.Where(id => id != draft.Target.RecordId), "duplicate");

            void MissingTranslations(IEnumerable<string> locales) =>
                AddFinding("GOVDRAFT016", "English fallback applies where a translation is missing", locales, "editorial");

            void AddFinding(string code, string message, IEnumerable<string> candidates, string check)
            {
                var ids = candidates.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
                if (ids.Length == 0) return;
                findings.Add(Issue(draft, code, $"{message} ({ids.Length}): {string.Join(", ", ids.Take(3))}.", check, severity: "WARNING"));
            }
        }
    }

    private static IEnumerable<string> IncidentCandidates(ContentCatalog catalog, GovernmentIncident candidate)
    {
        if (HistoricalTime.Bounds(candidate.Date) is not { } expected) yield break;
        var sources = candidate.Historical.Sources.ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var row in candidate.CountryIds.SelectMany(catalog.GetByCountry).DistinctBy(row => row.Id, StringComparer.Ordinal))
            if (HistoricalTime.Bounds(row.Date) is { } actual && expected.First <= actual.Last && actual.First <= expected.Last &&
                (IdsEqual(candidate.Title.Trim(), row.Title.Trim()) || row.Historical.Sources.Any(sources.Contains)))
                yield return row.Id;
    }

    public static string? ComparableUrl(string value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps) return null;
        return uri.GetComponents(UriComponents.SchemeAndServer | UriComponents.PathAndQuery, UriFormat.UriEscaped);
    }

    private static bool PeriodsOverlap(HistoricalPeriod left, HistoricalPeriod right)
    {
        if (HistoricalTime.Bounds(left.Start) is not { } leftStart || HistoricalTime.Bounds(right.Start) is not { } rightStart)
            return false;
        var leftEnd = End(left.EndExclusive);
        var rightEnd = End(right.EndExclusive);
        return leftEnd is not null && rightEnd is not null && leftStart.First < rightEnd && rightStart.First < leftEnd;

        static int? End(HistoricalDate? date) => date is null ? int.MaxValue : HistoricalTime.Bounds(date)?.Last;
    }
}
