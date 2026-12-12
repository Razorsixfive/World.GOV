using System.Text.RegularExpressions;

namespace World.GOV.Core;

public sealed record PostmortemClaim(string Attribution, HistoricalContext Evidence);
public sealed record PostmortemEvent(HistoricalDate Date, PostmortemClaim Claim, string? IncidentId = null);
public sealed record PostmortemSection(IReadOnlyList<PostmortemClaim> Claims, string? Uncertainty = null);
public sealed record PostmortemFiction(string Response, IReadOnlyList<string> PatternIds);

public sealed record HistoricalPostmortem(string Id, string Title, string Kind, string IncidentId, string Place, string Period,
    string ReviewReference, PostmortemClaim Summary, PostmortemClaim Context, IReadOnlyList<PostmortemEvent> Timeline,
    IReadOnlyDictionary<string, PostmortemSection> Sections, IReadOnlyList<HistoricalNodeRef> RelatedNodes,
    IReadOnlyList<string> RelationshipIds, PostmortemFiction? Fiction = null)
{
    public static IReadOnlyList<string> SectionKeys { get; } = Array.AsReadOnly(new[]
    {
        "factors", "interpretations", "impact", "responses", "corrections", "outcomes", "recurrence", "lessons"
    });

    public IEnumerable<PostmortemClaim> Claims() =>
        new[] { Summary, Context }.Concat(Timeline.Select(step => step.Claim))
            .Concat(SectionKeys.SelectMany(key => Sections[key].Claims));

    public string? ShapeError()
    {
        static bool Text(string? value) => !string.IsNullOrWhiteSpace(value);
        if (!Text(Title) || !Text(Place) || !Text(Period) || !Text(ReviewReference) ||
            Kind is not ("Failure" or "Successful change") || !PublishedPostmortem.IsId(IncidentId))
            return "Title, kind, incident, place, period and editorial provenance are required.";
        if (Timeline is not { Count: >= 1 and <= 20 } ||
            Timeline.Any(step => step?.Date is null || !HistoricalTime.IsValid(step.Date) ||
                !Text(step.Date.DisplayText) || step.Date.Precision == "range" && (step.Date.Month is not null || step.Date.Day is not null) ||
                (HistoricalTime.Bounds(step.Date) is null || step.Date.Circa) && !Text(step.Claim?.Evidence?.Uncertainty) ||
                step.IncidentId is not null && !PublishedPostmortem.IsId(step.IncidentId)) ||
            !Timeline.Any(step => step.IncidentId == IncidentId))
            return "Timeline steps need supported dates or explicit uncertainty, and must include the primary incident.";
        if (Sections?.Count != SectionKeys.Count || SectionKeys.Any(key =>
                !Sections.TryGetValue(key, out var section) || section?.Claims is not { Count: <= 8 } ||
                section.Claims.Count == 0 && !Text(section.Uncertainty)))
            return "Every analysis section needs claims or an explicit explanation of the evidence gap.";
        if (Claims().Any(claim => claim is null || !Text(claim.Attribution) || !ValidEvidence(claim.Evidence)))
            return "Claims need attribution, registered source IDs and an explanation of interpretation, uncertainty or dispute.";
        var alternatives = Sections["interpretations"].Claims;
        if (alternatives.Count > 0 && (!Text(Sections["interpretations"].Uncertainty) ||
            alternatives.Select(claim => claim.Attribution.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() < 2 ||
            alternatives.Any(claim => claim.Evidence.EvidenceStatus is not ("Interpretive" or "Disputed" or "Uncertain")) ||
            alternatives.SelectMany(claim => claim.Evidence.Sources).Distinct(StringComparer.Ordinal).Count() < 2))
            return "Competing interpretations need separate attribution and sources, and a description of the disagreement.";
        if (RelatedNodes is not { Count: <= 12 } || RelatedNodes.Any(node => node?.IsValid != true || node.Kind == "AdministrativePattern") ||
            RelatedNodes.Distinct().Count() != RelatedNodes.Count ||
            RelationshipIds is not { Count: <= 8 } || !RelationshipIds.All(PublishedPostmortem.IsId) || !Unique(RelationshipIds))
            return "Historical links need distinct typed nodes or explicit relationship IDs.";
        if (Fiction is { } fiction && (!Text(fiction.Response) || fiction.PatternIds is not { Count: <= 8 } ||
            !fiction.PatternIds.All(id => id is not null && Regex.IsMatch(id, @"\A[A-Z][A-Z0-9-]{1,79}\z")) || !Unique(fiction.PatternIds)))
            return "The fictional response needs text and valid, distinct pattern IDs.";
        return null;
    }

    public static bool ValidEvidence(HistoricalContext? evidence) =>
        evidence is not null && !string.IsNullOrWhiteSpace(evidence.Summary) &&
        evidence.EvidenceStatus is "Documented" or "Interpretive" or "Uncertain" or "Disputed" &&
        (evidence.EvidenceStatus == "Documented" || !string.IsNullOrWhiteSpace(evidence.Uncertainty)) &&
        evidence.Sources is { Count: >= 1 and <= 8 } &&
        (evidence.EvidenceStatus != "Disputed" || evidence.Sources.Count >= 2) &&
        evidence.Sources.All(IsSourceId) && Unique(evidence.Sources);

    public static bool IsSourceId(string? id) =>
        id is { Length: <= 96 } && Regex.IsMatch(id, @"\ASRC-[A-Z]{2,3}-[A-Za-z0-9-]+\z", RegexOptions.NonBacktracking);
    private static bool Unique(IReadOnlyList<string> ids) => ids.Distinct(StringComparer.Ordinal).Count() == ids.Count;
}

public sealed record HistoricalPostmortemDataset(int SchemaVersion, string CountryId, IReadOnlyList<HistoricalPostmortem> Reports);
public sealed record PostmortemIndexEntry(string Id, string CountryId, string IncidentId, string Title, string Kind);

public sealed record PublishedPostmortemIndex(int SchemaVersion, IReadOnlyList<PostmortemIndexEntry> Reports)
{
    public const string Path = "postmortems/index.json";
    public const int Version = 1;
    public const int MaxReports = 512;
    public const int MaxBytes = 256 * 1024;
}

public sealed record PublishedPostmortem(int SchemaVersion, PostmortemIndexEntry Entry, HistoricalPostmortem Report,
    IReadOnlyList<HistoricalRelationship> Relationships, IReadOnlyList<PublishedSourceExcerpt> Sources)
{
    public const int MaxBytes = 256 * 1024;
    public static bool IsId(string? id) => id is not null && new HistoricalNodeRef("Incident", id).IsValid;
    public static bool IsReportId(string? id, string countryId) =>
        IsId(id) && id!.StartsWith(countryId + "-PM-", StringComparison.Ordinal);
    public static string Path(string id) => IsId(id)
        ? $"postmortems/{id}.json"
        : throw new ArgumentException("Expected a postmortem ID.", nameof(id));
}
