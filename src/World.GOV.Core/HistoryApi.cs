namespace World.GOV.Core;

/// <summary>Closed wire contracts for the optional static history API.</summary>
public sealed record HistoryApiIndex(int SchemaVersion, string PublicationId, bool Synthetic,
    HistoryApiCountry[] Countries, int IncidentCount, string[] PageSha256);

public sealed record HistoryApiCountry(string Id, string DisplayName);

public sealed record HistoryApiIncident(string Id, string[] CountryIds, string Date, string Title,
    string EvidenceStatus, string? Uncertainty, string[] SourceIds);
