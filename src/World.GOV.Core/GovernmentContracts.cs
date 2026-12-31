using System.Text.Json.Serialization;

namespace World.GOV.Core.Government;

public sealed record ExecutiveProfile(string Holder, IReadOnlyList<string> Titles, IReadOnlyList<string> Articles);

public sealed record ExecutionLimits
{
    public int OperationsPerRun { get; init; } = 32;
    public int MessageDepth { get; init; } = 16;
    public int CasesPerRun { get; init; } = 8;
    public int PendingMessages { get; init; } = 64;
    public int ReportsPerRun { get; init; } = 32;
    public int DurationSeconds { get; init; } = 20;
}

public sealed record CounterCandidate(string Id, int Version, string Contract, string Category, string Run,
    string Artifact, string Decision, string Provider, string Model, string Evaluation, string Scenario,
    string CaseId, string Agency, string Operation, string Locale, string Output);
public sealed record CounterApproval(CounterCandidate Candidate, string Digest, string Owner, DateTimeOffset ApprovedAt);
public sealed record CounterPolicy(System.Collections.Immutable.ImmutableArray<string> Intake,
    System.Collections.Immutable.ImmutableArray<CounterApproval> Approved,
    System.Collections.Immutable.ImmutableArray<string> Active, System.Collections.Immutable.ImmutableArray<string> Revoked);

public sealed record GovernmentConfiguration
{
    public int SchemaVersion { get; init; } = 1;
    public bool Enabled { get; init; }
    public bool ScheduledOperations { get; init; }
    public bool RepositoryObservations { get; init; }
    public bool InterdepartmentalOperations { get; init; } = true;
    public bool GitHubWrites { get; init; }
    public bool WebsitePublication { get; init; }
    public string Repository { get; init; } = "Razorsixfive/World.GOV";
    public string StateBranch { get; init; } = "government-state";
    public string PublisherLogin { get; init; } = "github-actions[bot]";
    public ExecutiveProfile Executive { get; init; } = new("Razorsixfive", [], []);
    public ExecutionLimits Limits { get; init; } = new();
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? MonthlyCounterReviews { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CounterPolicy? CounterPolicy { get; init; }
    public int ActiveRetentionDays { get; init; } = 30;
}

public sealed record AgencyRoute(string EventType, string Operation, string? NextAgency = null, string? NextEvent = null, bool NextDay = false);
public sealed record AgencySchedule(string Cadence, string EventType, [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Scenario = null);
public sealed record IntelligenceDesk(string Id, string Role, int Clearance, [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Country = null);
public sealed record AgencyReportVariant(string Id, string Operation, string Body);

public sealed record AgencyManifest
{
    public int SchemaVersion { get; init; } = 1;
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Mandate { get; init; } = "";
    public string Motto { get; init; } = "";
    public string Parent { get; init; } = "EXECUTIVE";
    public string Emblem { get; init; } = "registry";
    public bool Enabled { get; init; } = true;
    public int OperationsPerRun { get; init; } = 12;
    public IReadOnlyList<string> Policies { get; init; } = [];
    public IReadOnlyList<AgencyRoute> Subscriptions { get; init; } = [];
    public IReadOnlyList<AgencySchedule> Schedules { get; init; } = [];
    public IReadOnlyList<IntelligenceDesk> IntelligenceDesks { get; init; } = [];
    public string ReportTemplate { get; init; } = "{decision}";
    public IReadOnlyList<AgencyReportVariant> ReportVariants { get; init; } = [];
}

public sealed record AdministrativePattern
{
    public int SchemaVersion { get; init; } = 1;
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Classification { get; init; } = "Behavioral";
    public string Intent { get; init; } = "";
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Concept { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Diagnostic { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Alias { get; init; }
    public string Motivation { get; init; } = "";
    public string Applicability { get; init; } = "";
    public string Behavior { get; init; } = "";
    public string Example { get; init; } = "";
    public string FictionalOutcome { get; init; } = "";
    public string ActualConsequence { get; init; } = "";
    public string FailureMode { get; init; } = "";
    public string Verification { get; init; } = "";
    public IReadOnlyList<string> Agencies { get; init; } = [];
    public IReadOnlyList<string> Policies { get; init; } = [];
    public IReadOnlyList<string> RelatedPatterns { get; init; } = [];
    public IReadOnlyList<string> HistoricalIncidents { get; init; } = [];
    public IReadOnlyList<string> Scenarios { get; init; } = [];
}

public sealed record BudgetRevision(DateTimeOffset At, decimal PreviousBaseline, decimal RevisedBaseline, string Reason);
public sealed record DeadlineRevision(DateTimeOffset At, DateTimeOffset PreviousDeadline, DateTimeOffset RevisedDeadline, string Reason);
public sealed record FundingDecision(string Id, string Agency, string RequestedBy, DateTimeOffset At, decimal Requested, decimal Allocated, string Outcome, string EventId);
public sealed record InvestigationEvidence(string Id, string SourceEventId, string SourceType, DateTimeOffset At, string Finding, string ThreatAssessment, string Provenance);
public sealed record AdministrativeCommittee(string Id, string Chair, IReadOnlyList<string> Members, DateTimeOffset EstablishedAt, string Mandate, string EventId);
public sealed record AdministrativeDocument(string Id, string Agency, string Kind, DateTimeOffset At, string Body, string PublicBody, bool ApprovedForPublicRelease, string EventId);
public sealed record RetentionReview(string Id, string DocumentId, DateTimeOffset At, int VisibleInkPercent, string Decision, string EventId);
public sealed record ProcurementPlan(string ProjectId, string WorkforceId, string OriginalContractor,
    string ReplacementContractor, int OriginalWorkers, int RetainedWorkers);
public sealed record ContractorRecord(string ContractorId, string Status, string WorkforceId, int RetainedWorkers,
    int ReplacementWorkers, DateTimeOffset At, string EventId);
public sealed record ProcurementState(ProcurementPlan Plan, IReadOnlyList<ContractorRecord> History, bool Completed = false);

public sealed record FictionalBudget(decimal Approved, decimal Expenditure, decimal ReportingBaseline)
{
    public decimal OriginalOverrun => Math.Max(0, Expenditure - Approved);
    public decimal ReportedOverrun => Math.Max(0, Expenditure - ReportingBaseline);
    public decimal RecoveredMoney => 0;
    public IReadOnlyList<BudgetRevision> Revisions { get; init; } = [];
}

public static class BudgetReportingPolicy
{
    public static decimal ReclassifyOverrunAsForecast(decimal baseline, decimal expenditure) => Math.Max(baseline, expenditure);
}

public sealed record AdministrativeCase
{
    public string Id { get; init; } = "";
    public string? PublicReference { get; init; }
    public string Title { get; init; } = "";
    public string OriginalProblem { get; init; } = "";
    public DateTimeOffset CreatedAt { get; init; }
    public string Status { get; init; } = "Registered";
    public bool ProblemSolved { get; init; }
    public string AssignedAgency { get; init; } = "";
    public IReadOnlyList<string> ParticipatingAgencies { get; init; } = [];
    public IReadOnlyList<string> Policies { get; init; } = [];
    public string Classification { get; init; } = "Publicly Available Top Secret";
    public bool ApprovedForPublicRelease { get; init; }
    public string Origin { get; init; } = "Seeded demonstration";
    public FictionalBudget Budget { get; init; } = new(2000, 4500, 2000);
    public DateTimeOffset OriginalDeadline { get; init; }
    public DateTimeOffset CurrentDeadline { get; init; }
    public IReadOnlyList<DeadlineRevision> DeadlineRevisions { get; init; } = [];
    public IReadOnlyList<FundingDecision> Funding { get; init; } = [];
    public IReadOnlyList<InvestigationEvidence> Evidence { get; init; } = [];
    public IReadOnlyList<AdministrativeCommittee> Committees { get; init; } = [];
    public IReadOnlyList<AdministrativeDocument> Documents { get; init; } = [];
    public IReadOnlyList<RetentionReview> RetentionReviews { get; init; } = [];
    public IReadOnlyList<string> Patterns { get; init; } = [];
    public IReadOnlyList<string> HistoricalIncidents { get; init; } = [];
    public ProcurementState? Procurement { get; init; }
}

public sealed record AdministrativeEvent(
    string Id, string Type, string Sender, string Recipient, DateTimeOffset At,
    string CaseId, string CorrelationId, string? CausationId, int Depth)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool ScheduledForLater { get; init; }
}

public sealed record AdministrativeDecision(
    string Id, AdministrativeEvent Event, string Operation, string Explanation,
    string PreviousStatus, string Status, IReadOnlyList<string> Policies)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public InstitutionalFinding? Finding { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ConstitutionalTransition? ConstitutionalTransition { get; init; }
}

public sealed record InstitutionalLink(string From, string To, string Kind);
public sealed record InstitutionalFinding(string Actual, string Official, IReadOnlyDictionary<string, decimal> Measures,
    IReadOnlyList<InstitutionalLink> Links);

public sealed record GovernmentReport(
    string Id, string CaseId, string Agency, DateTimeOffset At, string Title,
    string Body, string Classification, string Origin, bool ApprovedForPublicRelease);

public sealed record PublicationEnvelope(string Id, string ReportId, string Title, string Body,
    string Status = "Pending", string? RemoteUrl = null);
public sealed record CommunityRegistry(int Version, IReadOnlyList<string> Countries, bool ForkBaselineEstablished, IReadOnlyList<long> Forks);

public sealed record GovernmentState
{
    public int SchemaVersion { get; init; } = 1;
    public int CaseReferenceVersion { get; init; }
    public Dictionary<string, int> CaseReferenceCounters { get; init; } = new(StringComparer.Ordinal);
    public CommunityRegistry? CommunityRegistry { get; init; }
    public long Revision { get; init; }
    public string? CanonicalRepository { get; init; }
    public DateTimeOffset? LastRunAt { get; init; }
    public DateTimeOffset? LastPublicationAt { get; init; }
    public List<string> PublicationCases { get; init; } = [];
    public DateTimeOffset? ForksObservedAt { get; init; }
    public DateTimeOffset? LastObservationAt { get; init; }
    public DateTimeOffset? NextObservationAt { get; init; }
    public List<RepositoryObservation> Observations { get; init; } = [];
    public List<PublicFork> Revolutions { get; init; } = [];
    public List<AdministrativeCase> Cases { get; init; } = [];
    public List<AdministrativeEvent> Pending { get; init; } = [];
    public List<string> ProcessedEvents { get; init; } = [];
    public List<AdministrativeDecision> Audit { get; init; } = [];
    public List<GovernmentReport> Reports { get; init; } = [];
    public List<PublicationEnvelope> Outbox { get; init; } = [];
}

public sealed record ScenarioCase(string Id, string Title, string Problem, string Agency, string EventType,
    string Origin = "Seeded demonstration")
{
    public IReadOnlyList<string> Patterns { get; init; } = [];
    public IReadOnlyList<string> HistoricalIncidents { get; init; } = [];
    public ProcurementPlan? Procurement { get; init; }
}
public sealed record GovernmentScenario(int SchemaVersion, string Id, string Description, IReadOnlyList<ScenarioCase> Cases);

public sealed record OperationContext(AdministrativeCase Case, AdministrativeEvent Event)
{
    public IReadOnlyList<AdministrativeDecision> History { get; init; } = [];
    public IReadOnlyList<InstitutionalFinding> PriorTrustReviews { get; init; } = [];
    public IReadOnlyList<IntelligenceDesk> Desks { get; init; } = [];
    public ConstitutionalTransition? ConstitutionalTransition { get; init; }
}
public sealed record OperationOutcome(AdministrativeCase Case, string Explanation, InstitutionalFinding? Finding = null)
{
    public ConstitutionalTransition? ConstitutionalTransition { get; init; }
}

/// <summary>Reviewed, compile-time extensions only. Manifests cannot load executable code.</summary>
public interface IAdministrativeOperation
{
    string Id { get; }
    OperationOutcome Execute(OperationContext context);
}

public sealed record GovernmentMetric(string Name, decimal Value, string Unit, string Origin);
public sealed record GovernmentManifest(int SchemaVersion, DateTimeOffset GeneratedAt, DateTimeOffset? LastRunAt,
    long StateRevision, string OperationStatus, string Repository, ExecutiveProfile Executive,
    int Cases, int Reports, IReadOnlyList<GovernmentMetric> Metrics);
public sealed record PublicAgency(string Id, string Name, string Mandate, string Motto, string Parent, string Emblem,
    bool Enabled, IReadOnlyList<string> Operations, IReadOnlyList<string> Policies)
{
    public int Cases { get; init; }
    public int Reports { get; init; }
    public int Decisions { get; init; }
    public decimal Allocated { get; init; }
    public IReadOnlyList<GovernmentMetric> Metrics { get; init; } = [];
    public IReadOnlyList<string> RelatedAgencies { get; init; } = [];
}
public sealed record PublicCaseSummary(string Id, string Title, string Status, string Agency,
    string Classification, string Origin, DateTimeOffset CreatedAt, bool ProblemSolved)
{
    public string? PublicReference { get; init; }
    public IReadOnlyList<string> Patterns { get; init; } = [];
    public IReadOnlyList<string> ParticipatingAgencies { get; init; } = [];
    public IReadOnlyList<string> Policies { get; init; } = [];
    public IReadOnlyList<string> EventTypes { get; init; } = [];
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PublicIntelligenceSummary? Intelligence { get; init; }
    public PublicBudgetSummary? Budget { get; init; }
    public DateTimeOffset? OriginalDeadline { get; init; }
    public DateTimeOffset? CurrentDeadline { get; init; }
    public int DeadlineExtensions { get; init; }
}
public sealed record PublicIntelligenceSummary(IReadOnlyList<string> Desks, decimal? Trust, decimal? Backlog,
    decimal? IndependentSources, decimal? ConflictingAssessments, decimal? MissingReports);
public sealed record PublicBudgetSummary(decimal Approved, decimal Expenditure, decimal ReportingBaseline,
    decimal OriginalOverrun, decimal ReportedOverrun, decimal RecoveredMoney, int Revisions);
public sealed record PublicCase(AdministrativeCase Record, IReadOnlyList<AdministrativeDecision> Timeline,
    IReadOnlyList<GovernmentReport> Reports, IReadOnlyList<string>? GitHubReferences = null,
    IReadOnlyList<RepositoryObservation>? RepositoryEvents = null)
{
    public IReadOnlyList<PublicDocument> Documents { get; init; } = [];
    public IReadOnlyList<string> RelatedCases { get; init; } = [];
}
public sealed record PublicDocument(string Id, string CaseId, string Agency, string Kind, DateTimeOffset At, string Body, int VisibleInkPercent);
public sealed record PublicIndexPage(string Path, int Count, IReadOnlyList<string> Agencies);
public sealed record PublicIndex(int SchemaVersion, int Count, int PageSize, IReadOnlyList<PublicIndexPage> Pages);
public sealed record RepositoryObservation(string Id, string Type, string Action, DateTimeOffset At, string Url, string CaseId);
public sealed record PublicFork(long RepositoryId, string Name, string Url, DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt, string Classification = "Independent Administrative Territory");
public sealed record RevolutionRegistry(DateTimeOffset? ObservedAt, IReadOnlyList<PublicFork> Entries,
    string Origin = "Observed repository data");
