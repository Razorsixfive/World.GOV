namespace World.GOV.Core;

// Public discovery only. No draft records, repository paths or review decisions.
public sealed record StudioIndex(int Format, string PublicationId, string Profile, string? SelectionDigest,
    string? ExternalVersion, string[] Countries, StudioIncident[] Incidents, StudioChoice[] Sources,
    StudioChoice[] Periods, StudioChoice[] Reports, Achievement[] Achievements, string[] Reserved)
{
    public const int Limit = 1_048_576;
}
public sealed record StudioIncident(string Id, string Title, string Country, int SchemaVersion, string[] Sources);
public sealed record StudioChoice(string Id, string Title, string Country);
