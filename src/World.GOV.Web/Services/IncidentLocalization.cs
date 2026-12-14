using World.GOV.Core;

namespace World.GOV.Web.Services;

public static class IncidentLocalization
{
    public static IncidentTranslation? ForLocale(GovernmentIncident? incident, string? locale)
    {
        if (incident is null || string.IsNullOrWhiteSpace(locale) || string.Equals(locale, "en-US", StringComparison.OrdinalIgnoreCase)) return null;
        return incident.Translations.FirstOrDefault(item =>
            string.Equals(item.Key, locale, StringComparison.OrdinalIgnoreCase)).Value;
    }

    public static bool HasTranslation(GovernmentIncident? incident, string? locale) => ForLocale(incident, locale) is not null;

    public static string Title(GovernmentIncident incident, string? locale) =>
        ForLocale(incident, locale)?.Title ?? incident.Title;

    public static string Category(GovernmentIncident incident, string? locale) =>
        ForLocale(incident, locale)?.Category ?? incident.Category;

    public static string EvidenceStatus(GovernmentIncident incident, string? locale) =>
        ForLocale(incident, locale)?.EvidenceStatus ?? incident.Historical.EvidenceStatus;

    public static string Summary(GovernmentIncident incident, string? locale) =>
        ForLocale(incident, locale)?.HistoricalSummary ?? incident.Historical.Summary;

    public static string? PublicSummary(GovernmentIncident incident, string? locale) =>
        ForLocale(incident, locale)?.PublicSummary ?? incident.Interpretations?.FirstOrDefault(i => i.Kind == "satire")?.LocalizedText(locale) ??
        incident.Satire?.PublicSummary ?? incident.Satire?.DiagnosticMessage;

    public static string LocalizedText(this IncidentInterpretation item, string? locale) =>
        item.Kind == "satire" && locale is not null ? item.Translations?.GetValueOrDefault(locale) ?? item.Text : item.Text;

    public static string? CommitMessage(GovernmentIncident incident, string? locale) =>
        incident.Satire?.CommitMessage;

    public static string? DiagnosticMessage(GovernmentIncident incident, string? locale) =>
        incident.Satire?.DiagnosticMessage;

    public static string RelationLabel(GovernmentIncident incident, IncidentRelation relation, string? locale)
    {
        var translation = ForLocale(incident, locale);
        return translation is not null && translation.RelationLabels.TryGetValue(relation.IncidentId, out var label)
            ? label
            : relation.Label;
    }
}
