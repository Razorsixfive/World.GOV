using System.Collections.Immutable;

namespace World.GOV.Core.Government;

/// <summary>Exact compatibility key for the in-process, counterfactual simulation protocol.</summary>
public sealed record SimulationIdentity(int EnvironmentVersion, int ObservationVersion, int ActionVersion,
    string Profile, string? LockSha256, string ContentRevision, string CapabilitySha256);

public sealed record SimulationAgency(int Version, string Id, string Name, string Parent, bool Enabled,
    ImmutableArray<string> Policies, ImmutableArray<IntelligenceDesk> Desks,
    ImmutableArray<AgencyRoute> Routes, ImmutableArray<AgencySchedule> Schedules);

public sealed record SimulationCharter(string Id, ImmutableArray<string> Institutions,
    ImmutableArray<string> Laws, ImmutableArray<ConstitutionalOfficeInfo> Offices);
public sealed record ConstitutionalOfficeInfo(string Id, string Institution, ConstitutionalRole Role);

public sealed record SimulationScenario(int Version, string Id, string Kind, ImmutableArray<string> Agencies,
    ImmutableArray<string> Projects, ImmutableArray<string> HistoricalContext,
    ImmutableArray<SimulationCharter> Charters, bool Supported);

public sealed record SimulationCapabilities(SimulationIdentity Identity, ExecutionLimits Limits, int MaxSteps,
    int MaxStateBytes, int MaxSnapshotBytes,
    bool InterdepartmentalOperations, ImmutableArray<string> Countries, ImmutableArray<string> Packs,
    ImmutableArray<SimulationAgency> Agencies, ImmutableArray<SimulationScenario> Scenarios,
    ImmutableArray<string> ObservationFields, ImmutableArray<string> Resources,
    ImmutableArray<string> Objectives, ImmutableArray<string> Actions);

public sealed record SimulationEpisode(SimulationIdentity Identity, uint Seed, int StepLimit);
public sealed record SimulationAction(string BeforeSha256, string Kind, string Target);
public sealed record SimulationCase(string Id, string Agency, string Status, bool Solved, DateTimeOffset Deadline,
    decimal Approved, decimal Expenditure, decimal ReportingBaseline, decimal OriginalOverrun, decimal ReportedOverrun,
    decimal Allocated, string? Project, bool? Completed);
public sealed record SimulationEvent(string Id, string CaseId, string? Cause, DateTimeOffset At, string Agency,
    string Operation, string Status, string? ConstitutionalCommand, ConstitutionalOutcome? Outcome)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public CounterObservation? Counter { get; init; }
}

public sealed record CounterObservation(string Actual, string Official, ImmutableSortedDictionary<string, decimal> Measures);
public sealed record SimulationObservation(SimulationEpisode Episode, int Step, DateTimeOffset Clock,
    ImmutableArray<SimulationCase> Cases, ImmutableArray<AdministrativeEvent> Pending,
    OperationsWindow Metrics, bool Terminated, bool Truncated, string? Reason,
    string StateSha256, ImmutableArray<SimulationAction> AvailableActions);

/// <summary>Replay by reconstruction only. No government state, publication envelopes or restore authority.</summary>
public sealed record SimulationSnapshot(SimulationObservation Observation, ImmutableArray<SimulationEvent> Trace,
    ImmutableArray<SimulationAction> Actions);
