using System.Text.Json.Serialization;

namespace World.GOV.Core;

public sealed record GovernmentIncident
{
    public int SchemaVersion { get; init; } = 1;
    public required string Id { get; init; }
    public IReadOnlyList<string> CountryIds { get; init; } = [];
    public string? GlobalEventId { get; init; }
    public IReadOnlyList<string> Regions { get; init; } = [];
    public required HistoricalDate Date { get; init; }
    public required string Category { get; init; }
    public required string Title { get; init; }
    public required HistoricalContext Historical { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SatiricalContext? Satire { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Provenance { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<IncidentInterpretation>? Interpretations { get; init; }

    [JsonIgnore]
    public bool HasDeveloperView => Satire is not null || Interpretations?.Any(i => i.Kind == "developer") == true;
    [JsonIgnore]
    public bool HasSatire => Satire is not null || Interpretations?.Any(i => i.Kind == "satire") == true;
    public IReadOnlyDictionary<string, IncidentTranslation> Translations { get; init; } = new Dictionary<string, IncidentTranslation>();
    public IReadOnlyList<IncidentRelation> Relations { get; init; } = [];
    public IReadOnlyList<string> Tags { get; init; } = [];
    public string? SourcePath { get; init; }
    public string? IntroducedInGitCommit { get; init; }

    [JsonIgnore]
    public string Country => CountryIds.FirstOrDefault() ?? string.Empty;
}

// Independently reviewed text. No evidence, executable behavior or operational diagnostics.
public sealed record IncidentInterpretation(string Id, string IncidentId, string Kind, string Form, string Text, string Provenance)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, string>? Translations { get; init; }
}

public sealed record IncidentTranslation
{
    public string? Title { get; init; }
    public string? Category { get; init; }
    public string? EvidenceStatus { get; init; }
    public string? HistoricalSummary { get; init; }
    public string? HistoricalUncertainty { get; init; }
    public string? PublicSummary { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ArchiveDocument? Archive { get; init; }
    // Legacy translation fields are retained for the v1 data contract but never used for developer output.
    public string? CommitMessage { get; init; }
    public string? DiagnosticMessage { get; init; }
    public IReadOnlyDictionary<string, string> RelationLabels { get; init; } = new Dictionary<string, string>();
}
