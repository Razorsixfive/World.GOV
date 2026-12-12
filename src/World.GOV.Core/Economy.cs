using System.Text.Json.Serialization;

namespace World.GOV.Core.Government;

[JsonConverter(typeof(JsonStringEnumConverter<EconomicAction>))]
public enum EconomicAction
{
    Issue, Tax, Fee, Reserve, Release, Approve, Supplement, Allocate, Spend, ReverseSpend,
    Borrow, Interest, Default, Repay, WriteOff, Open, Bid, Award, Sign, Amend, Delay,
    Milestone, Pay, Penalty, Insolvency, Transfer, Terminate, Complete, Report
}

public sealed record EconomicEvent(string Id, string Agency, EconomicAction Action, decimal Amount = 0,
    string? Reference = null, string? Supplier = null, bool IncludesContingency = false);

public sealed record EconomicPlan(int Version, ProcurementPlan Project, IReadOnlyList<EconomicEvent> Events);

/// <summary>One equal debit and credit in fictional units. Credit balances are negative.</summary>
public sealed record Posting(string EventId, string Debit, string Credit, decimal Amount);

public sealed record ContractPosition(string Stage, string? Contractor, decimal Award, decimal Ceiling,
    decimal Earned, decimal Cancelled, int Delays, int Milestones, int RetainedWorkers)
{
    public decimal OutstandingWork => Ceiling - Earned - Cancelled;
    public decimal Overrun => Math.Max(0, Earned - Award);
}

public sealed record EconomicReceipt(EconomicEvent Fact, Posting? Entry, ContractPosition Contract);
public sealed record EconomicStatement(string EventId, FictionalBudget Budget, decimal Deficit,
    string DeficitLabel, decimal ContingentSavings, bool DeclaredSuccess);

public sealed record FictionalEconomy(int Version, ProcurementPlan Project, IReadOnlyList<EconomicReceipt> Audit,
    IReadOnlyDictionary<string, decimal> Balances, IReadOnlyList<FundingDecision> Funding,
    IReadOnlyList<EconomicStatement> Reports, FictionalBudget Budget, decimal Appropriation,
    decimal Debt, bool InDefault, decimal Payable, decimal Deficit);
