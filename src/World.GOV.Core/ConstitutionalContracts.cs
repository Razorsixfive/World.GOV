using System.Text.Json.Serialization;

namespace World.GOV.Core.Government;

[JsonConverter(typeof(JsonStringEnumConverter<GovernmentSystem>))]
public enum GovernmentSystem { AbsoluteMonarchy, ConstitutionalMonarchy, RepresentativeDemocracy, Dictatorship, Federal, Coalition, Anarchy }

[JsonConverter(typeof(JsonStringEnumConverter<ConstitutionalRole>))]
public enum ConstitutionalRole { HeadOfState, HeadOfGovernment, Legislature, Judiciary, RegionalExecutive, Peer }

[JsonConverter(typeof(JsonStringEnumConverter<ConstitutionalPower>))]
public enum ConstitutionalPower { Ceremony, SignLaw, Legislate, Executive, Judge, Succession, Election, Coalition, Confidence, Amend }

[JsonConverter(typeof(JsonStringEnumConverter<SuccessionOrder>))]
public enum SuccessionOrder { UniqueEligible, Ranked }

[JsonConverter(typeof(JsonStringEnumConverter<ConstitutionalAction>))]
public enum ConstitutionalAction { UsePower, Abdicate, Accession, Regency, Election, FormCoalition, EndCoalition, Confidence, Migrate, Revolution, Rollback }

[JsonConverter(typeof(JsonStringEnumConverter<ConstitutionalOutcome>))]
public enum ConstitutionalOutcome
{
    Authorized, AuthorityDenied, AbdicationRecorded, AccessionRecorded, SuccessionCrisis, RegencyEstablished,
    ElectionResolved, ElectionPending, CoalitionFormed, CoalitionConflict, CoalitionEnded, MinoritySupportRequired,
    ConfidenceRetained, ConfidenceLost, ConstitutionMigrated, CeremonyRetained, InstitutionalFork, ConstitutionRolledBack
}

public sealed record ConstitutionalGrant(ConstitutionalPower Power, string Scope);
public sealed record ConstitutionalOffice(string Id, ConstitutionalRole Role, string Institution, IReadOnlyList<ConstitutionalGrant> Grants);
public sealed record SuccessionClaim(string Person, string House, bool Eligible, int Priority);
public sealed record SuccessionPolicy(string Office, SuccessionOrder Order, IReadOnlyList<SuccessionClaim> Claims,
    IReadOnlyList<string> Regents, IReadOnlyList<ConstitutionalGrant> RegentGrants);
public sealed record ElectionPolicy(string Office, int TermDays, int Quorum, bool RequireMajority,
    IReadOnlyList<string> Electors, IReadOnlyList<string> Candidates);
public sealed record ConstitutionalParty(string Id, int Seats, IReadOnlyDictionary<string, string> Requirements);
public sealed record CoalitionPolicy(int ConfidenceThreshold, IReadOnlyList<ConstitutionalParty> Parties);

public sealed record ConstitutionalArrangement(string Id, IReadOnlyList<GovernmentSystem> Systems,
    IReadOnlyList<string> Institutions, IReadOnlyList<string> Laws, IReadOnlyList<string> RequiredCeremonies,
    IReadOnlyList<ConstitutionalOffice> Offices)
{
    public SuccessionPolicy? Succession { get; init; }
    public ElectionPolicy? Election { get; init; }
    public CoalitionPolicy? Coalition { get; init; }
}

public sealed record Officeholder(string Office, string Person);
public sealed record SyntheticBallot(string Elector, string Candidate);
public sealed record CoalitionAgreement(IReadOnlyList<string> Parties, IReadOnlyDictionary<string, string> Compromises,
    IReadOnlyList<string> Approvals);

public sealed record ConstitutionalCommand(string Id, DateOnly Effective, ConstitutionalAction Action, string Actor)
{
    public ConstitutionalGrant? Grant { get; init; }
    public string? Subject { get; init; }
    public IReadOnlyList<SyntheticBallot> Ballots { get; init; } = [];
    public CoalitionAgreement? Agreement { get; init; }
    public IReadOnlyList<string> Support { get; init; } = [];
    public ConstitutionalArrangement? Arrangement { get; init; }
}

/// <summary>Reviewed, fictional input. Historical links provide context for the example.</summary>
public sealed record ConstitutionalScenario(int SchemaVersion, string Id, string Title, DateOnly Effective,
    ConstitutionalArrangement Opening, IReadOnlyList<Officeholder> Officeholders, IReadOnlyList<string> HistoricalIncidents,
    IReadOnlyList<string> Patterns, IReadOnlyList<ConstitutionalCommand> Commands)
{
    [JsonIgnore]
    public string CaseId => $"SIM-{Id.ToUpperInvariant()}";
}

public sealed record ConstitutionalSnapshot(ConstitutionalArrangement Arrangement, DateOnly Effective,
    IReadOnlyList<Officeholder> Officeholders, IReadOnlyList<string> InstitutionalRegister, IReadOnlyList<string> LawRegister)
{
    public string? Regent { get; init; }
    public DateOnly? TermEnds { get; init; }
    public CoalitionAgreement? Coalition { get; init; }
}

public sealed record ConstitutionalTransition(string Scenario, ConstitutionalCommand Command, ConstitutionalOutcome Outcome,
    ConstitutionalSnapshot Before, ConstitutionalSnapshot After, IReadOnlyList<string> Details);

public sealed record PublicConstitutionalScenario(string Id, string Title, IReadOnlyList<string> HistoricalIncidents,
    IReadOnlyList<string> Patterns, IReadOnlyList<GovernmentSystem> OpeningSystems,
    IReadOnlyList<PublicConstitutionalTransition> Transitions);

public sealed record PublicConstitutionalTransition(string Id, DateOnly Effective, ConstitutionalOutcome Outcome,
    string Version, IReadOnlyList<GovernmentSystem> Systems);
