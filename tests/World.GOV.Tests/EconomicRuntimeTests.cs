using System.Text.Json;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;
using static World.GOV.Core.Government.EconomicAction;

namespace World.GOV.Tests;

public sealed class EconomicRuntimeTests
{
    private static readonly ProcurementPlan Project = new("SIM-P", "SIM-W", "SIM-A", "SIM-B", 12, 9);
    private static FictionalEconomy Run(params EconomicEvent[] events) => EconomicRuntime.Preview(new(1, Project, events));
    private static void Reject(params EconomicEvent[] events) => Assert.Throws<InvalidOperationException>(() => Run(events));
    private static readonly EconomicEvent[] Tender =
    [
        new("budget", "MFA", Approve, 100), new("open", "BPA", Open),
        new("b", "BPA", Bid, 100, "SIM-B"), new("a", "BPA", Bid, 100, "SIM-A")
    ];
    private static readonly EconomicEvent[] Active = [.. Tender, new("award", "BPA", Award), new("sign", "BPA", Sign)];

    [Fact]
    public void ReviewedPlanReplaysAndEveryPostingReconcilesIndependently()
    {
        var catalog = GovernmentCatalog.Load(ContentCatalog.FindRepositoryRoot());
        var before = JsonSerializer.Serialize(catalog.Scenarios);
        var result = EconomicRuntime.Demonstrate(catalog);
        Assert.Equal(before, JsonSerializer.Serialize(catalog.Scenarios));
        var events = result.Audit.Select(x => x.Fact).ToArray();
        var input = new EconomicPlan(1, result.Project, events);
        var replay = EconomicRuntime.Preview(JsonSerializer.Deserialize<EconomicPlan>(JsonSerializer.Serialize(input))!);
        Assert.Equal(JsonSerializer.Serialize(result), JsonSerializer.Serialize(replay));
        var accounts = new Dictionary<string, decimal>();
        foreach (var receipt in replay.Audit)
        {
            if (receipt.Entry is not { } entry) continue;
            Assert.Equal(receipt.Fact.Id, entry.EventId);
            Assert.True(entry.Amount > 0);
            accounts[entry.Debit] = accounts.GetValueOrDefault(entry.Debit) + entry.Amount;
            accounts[entry.Credit] = accounts.GetValueOrDefault(entry.Credit) - entry.Amount;
            Assert.Equal(0, accounts.Values.Sum());
        }
        Assert.Equal(result.Balances.OrderBy(x => x.Key), accounts.OrderBy(x => x.Key));
        Assert.Equal(630, result.Debt);
        Assert.Equal(80, result.Payable);
        Assert.Equal(890, result.Deficit);
        Assert.Equal(1200, result.Funding.Sum(x => x.Allocated));
        var contract = result.Audit.Last().Contract;
        var prudent = events.Single(x => x.IncludesContingency);
        Assert.True(contract.Award < prudent.Amount && prudent.Amount < contract.Earned);
        Assert.Equal(350, contract.Overrun);
        Assert.Equal(80, contract.RetainedWorkers);
        Assert.Equal(result.Project.ReplacementContractor, contract.Contractor);
        var statement = Assert.Single(result.Reports);
        Assert.True(statement.DeclaredSuccess);
        Assert.Equal(20, statement.ContingentSavings);
        Assert.Equal(0, statement.Budget.ReportedOverrun);
        Assert.Equal(330, result.Budget.OriginalOverrun);
        var prior = EconomicRuntime.Preview(input with { Events = events[..^1] });
        Assert.Equal(prior.Budget, result.Budget);
        Assert.Equal(prior.Balances, result.Balances);
    }

    [Fact]
    public void CashReservesAppropriationsAndCorrectionsHaveSeparateLimits()
    {
        EconomicEvent[] facts = [new("issue", "MFA", Issue, 100), new("save", "MFA", Reserve, 20),
            new("release", "MFA", Release, 5), new("cap", "MFA", Approve, 80), new("grant", "MFA", Allocate, 80),
            new("purchase", "BPA", Spend, 75)];
        Reject([.. facts, new("excess", "MFA", Allocate, 1)]);
        Reject([.. facts, new("withdraw", "MFA", Release, 16)]);
        Reject([.. facts, new("more", "BPA", Spend, 6)]);
        Reject([.. facts, new("correct", "MFA", ReverseSpend, Reference: "purchase")]);
        EconomicEvent correction = new("correct", "DOJ", ReverseSpend, Reference: "purchase");
        var corrected = Run([.. facts, correction]);
        Assert.Equal(0, corrected.Budget.Expenditure);
        Assert.Equal(80, corrected.Balances["BPA"]);
        Assert.Equal(15, corrected.Balances["Reserve"]);
        Assert.Equal(5, corrected.Balances["Treasury"]);
        Assert.Equal(75, corrected.Audit.Last().Entry!.Amount);
        Reject([.. facts, correction, correction with { Id = "repeat" }]);
        Reject([.. facts, correction with { Reference = "grant" }]);
    }

    [Fact]
    public void DefaultPreservesDebtUntilExplicitRepaymentOrForgiveness()
    {
        EconomicEvent[] debt = [new("loan", "MFA", Borrow, 1.50m), new("miss", "MFA", Default),
            new("coupon", "MFA", Interest, 1)];
        Assert.Equal(1.52m, Run(debt).Debt);
        Assert.Equal(2.52m, Run([debt[0] with { Amount = 2.50m }, .. debt[1..]]).Debt);
        Reject([.. debt, new("loan2", "MFA", Borrow, 1)]);
        Reject([debt[0], new("erase", "DOJ", WriteOff, 1)]);
        Reject([.. debt, new("erase", "DOJ", WriteOff, 2)]);
        Reject([.. debt, new("erase", "MFA", WriteOff, 1)]);
        var paid = Run([.. debt, new("pay", "MFA", Repay, 1.50m), new("erase", "DOJ", WriteOff, .02m)]);
        Assert.False(paid.InDefault);
        Assert.Equal(0, paid.Debt);
        Assert.Equal(-.02m, paid.Balances["Forgiven"]);
        Assert.Equal(.02m, paid.Budget.Expenditure);
    }

    [Fact]
    public void TiesUseOrdinalIdentityAndDependenciesMustResolve()
    {
        Assert.Equal("SIM-A", Run(Active).Audit.Last().Contract.Contractor);
        Assert.Equal("SIM-A", Run([.. Tender[..2], Tender[3], Tender[2], .. Active[4..]]).Audit.Last().Contract.Contractor);
        Reject([.. Tender[..2], Tender[2], Active[4]]);
        Reject([.. Tender, Tender[3] with { Id = "again" }]);
        Reject([.. Tender[..3], Tender[3] with { Supplier = "SIM-MISSING" }, Active[4]]);
        Reject([.. Tender[..2], Tender[2] with { Supplier = "SIM-A" }, Tender[3] with { Supplier = "SIM-B" }, Active[4]]);
        Reject([.. Tender[..3], Tender[3] with { Reference = "actual" }]);
        Reject([.. Tender[..2], Tender[2] with { Supplier = "SIM-A" }, Tender[3], .. Active[4..],
            new("fail", "BPA", Insolvency), new("replace", "BPA", Transfer)]);
    }

    [Fact]
    public void InterruptedWorkPreservesAccruedInvoicesAndCancelsOnlyUnearnedWork()
    {
        EconomicEvent[] interrupted = [.. Active, new("work", "BPA", Milestone, 70), new("fail", "BPA", Insolvency)];
        Reject([.. interrupted, new("more", "BPA", Milestone, 1)]);
        var stopped = Run([.. interrupted, new("stop", "BPA", Terminate)]);
        Assert.Equal(30, stopped.Audit.Last().Contract.Cancelled);
        Assert.Equal(70, stopped.Payable);
        Assert.Equal(70, stopped.Budget.Expenditure);
        Reject([.. interrupted, new("stop", "BPA", Terminate), new("restart", "BPA", Transfer)]);
        var resumed = Run([.. interrupted, new("resume", "BPA", Transfer)]);
        Assert.Equal(70, resumed.Payable);
        Assert.Equal(9, resumed.Audit.Last().Contract.RetainedWorkers);
        Assert.Equal(30, resumed.Audit.Last().Contract.OutstandingWork);
    }

    [Fact]
    public void MilestonesAndPenaltiesCannotManufactureFunds()
    {
        Reject([.. Active, new("early", "BPA", Complete)]);
        Reject([.. Active, new("extra", "BPA", Amend, 1)]);
        Reject([.. Active, new("work", "BPA", Milestone, 101)]);
        Reject([.. Active, new("transfer", "BPA", Transfer)]);
        EconomicEvent[] work = [.. Active, new("work", "BPA", Milestone, 10)];
        EconomicEvent fine = new("fine", "BPA", Penalty, 6);
        Reject([.. work, fine]);
        Reject([.. work, new("late", "BPA", Delay), fine with { Amount = 11 }]);
        Reject([.. work, new("late", "BPA", Delay), fine, fine with { Id = "second", Amount = 1 }]);
        Reject([.. work, new("cash", "MFA", Issue, 20), new("grant", "MFA", Allocate, 20), new("pay", "MFA", Pay, 11)]);
    }

    [Fact]
    public void LimitsRejectMalformedAndOverflowingInputs()
    {
        EconomicEvent issue = new("mint", "MFA", Issue, 1_000_000_000);
        Reject(issue, issue);
        Reject(issue with { Amount = decimal.MaxValue });
        Reject(issue with { Amount = .001m });
        Reject(issue with { Amount = -1 });
        Reject(issue with { Agency = "BPA" });
        Reject(issue with { Action = (EconomicAction)999 });
        Reject(issue with { Id = "bad id" });
        Reject(issue with { Supplier = "SIM-A" });
        Reject(issue with { Action = Borrow }, new("one", "MFA", Interest, 100), new("two", "MFA", Interest, 100));
        Assert.Throws<InvalidOperationException>(() => EconomicRuntime.Preview(new(2, Project, [issue])));
        var events = Enumerable.Range(0, EconomicRuntime.Limit).Select(i => issue with { Id = $"e{i}" }).ToArray();
        Assert.Equal(256_000_000_000m, Run(events).Balances["Treasury"]);
        Reject([.. events, issue]);
        var bids = Enumerable.Range(0, EconomicRuntime.BidLimit).Select(i => Tender[2] with
            { Id = $"e{i}", Reference = $"SIM-{i}", Supplier = i == 0 ? null : $"SIM-{i-1}" }).ToArray();
        Assert.Equal("SIM-0", Run([.. Tender[..2], .. bids, Active[4]]).Audit.Last().Contract.Contractor);
        Reject([.. Tender[..2], .. bids, Tender[2]]);
    }
}
