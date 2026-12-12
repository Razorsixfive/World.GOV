using World.GOV.Core.Government;
using static World.GOV.Core.Government.EconomicAction;

namespace World.GOV.Tooling;

/// <summary>Single-project, private replay. Only a fully reconciled prefix may be returned.</summary>
public static class EconomicRuntime
{
    public const int Limit = 256;
    public const int BidLimit = 32;
    private const decimal Maximum = 1_000_000_000m;

    public static FictionalEconomy Demonstrate(GovernmentCatalog catalog)
    {
        catalog.ThrowIfInvalid();
        var project = catalog.Scenarios.Single(x => x.Id == "contractor-hot-swapping").Cases.Single().Procurement!;
        return Preview(new(1, project, [
            new("mint", "MFA", Issue, 500), new("income", "MFA", Tax, 300), new("filing", "MFA", Fee, 20),
            new("buffer", "MFA", Reserve, 100), new("loan", "MFA", Borrow, 600), new("coupon", "MFA", Interest, 5),
            new("budget", "MFA", Approve, 900), new("first", "MFA", Allocate, 900),
            new("notice", "BPA", Open),
            new("prudent", "BPA", Bid, 1050, "SIM-CONTRACTOR-C", IncludesContingency: true),
            new("low", "BPA", Bid, 850, project.OriginalContractor, "SIM-CONTRACTOR-C"),
            new("backup", "BPA", Bid, 1100, project.ReplacementContractor),
            new("price-only", "BPA", Award), new("contract", "BPA", Sign),
            new("foundation", "BPA", Milestone, 500), new("advance", "MFA", Pay, 300),
            new("late", "BPA", Delay), new("fine", "BPA", Penalty, 20),
            new("failure", "BPA", Insolvency), new("successor", "BPA", Transfer),
            new("revision", "MFA", Supplement, 300), new("second", "MFA", Allocate, 300),
            new("change", "BPA", Amend, 350), new("delivery", "BPA", Milestone, 700),
            new("close", "BPA", Complete), new("settlement", "MFA", Pay, 800), new("victory", "MFA", Report)
        ]));
    }

    private static void Require(bool valid)
    {
        if (!valid) throw new InvalidOperationException("Invalid fictional economic fact or transition.");
    }

    private static bool Party(string id) => id is { Length: > 4 and <= 64 } && id.StartsWith("SIM-", StringComparison.Ordinal)
        && id.All(c => char.IsAsciiLetterUpper(c) || char.IsAsciiDigit(c) || c == '-');

    public static FictionalEconomy Preview(EconomicPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        if (plan is not { Version: 1, Project: not null, Events: not null })
            throw new InvalidOperationException("Invalid economic plan.");
        ProcurementOperation.ValidatePlan(plan.Project);
        Require(new[] { plan.Project.ProjectId, plan.Project.WorkforceId, plan.Project.OriginalContractor,
            plan.Project.ReplacementContractor }.All(Party));
        var book = new Ledger(plan.Project);
        var count = plan.Events.Count;
        Require(count is > 0 and <= Limit);
        for (var i = 0; i < count; i++)
            book.Apply(plan.Events[i]);
        return book.Close();
    }

    private sealed class Ledger(ProcurementPlan project)
    {
        private readonly SortedDictionary<string, decimal> balances = new(StringComparer.Ordinal);
        private readonly List<EconomicReceipt> audit = [];
        private readonly List<FundingDecision> funding = [];
        private readonly List<EconomicStatement> reports = [];
        private readonly HashSet<string> ids = new(StringComparer.Ordinal);
        private readonly Dictionary<string, decimal> reversible = new(StringComparer.Ordinal);
        private readonly Dictionary<string, EconomicEvent> bids = new(StringComparer.Ordinal);
        private ContractPosition contract = new("Draft", null, 0, 0, 0, 0, 0, 0, 0);
        private decimal approved, appropriation;
        private bool inDefault, penaltyDue;
        private decimal Balance(string name) => balances.GetValueOrDefault(name);
        private decimal Expenditure => Balance("Services") + Balance("Construction") + Balance("Interest");
        private decimal Deficit => Expenditure + Balance("Tax") + Balance("Fees") + Balance("Penalties");
        private FictionalBudget Budget => new(approved, Expenditure, approved);

        public void Apply(EconomicEvent fact)
        {
            ArgumentNullException.ThrowIfNull(fact);
            var (id, agency, action, amount, reference, supplier, contingency) = fact;
            Require(id is { Length: > 0 and <= 48 } && id.All(c => char.IsAsciiLetterOrDigit(c) || c == '-') &&
                ids.Add(id) && Enum.IsDefined(action));
            var procurement = action is Open or Bid or Award or Sign or Amend or Delay or Milestone or Penalty
                or Insolvency or Transfer or Terminate or Complete or Spend;
            Require(agency == (procurement ? "BPA" : action is ReverseSpend or WriteOff ? "DOJ" : "MFA"));
            Require(action is Bid or ReverseSpend ? reference is { Length: > 0 and <= 64 } : reference is null);
            Require(action == Bid || supplier is null && !contingency);
            var priced = action is not (Default or Open or Award or Sign or Delay or Insolvency or Transfer or Terminate or Complete or Report or ReverseSpend);
            Require(priced ? amount is > 0 and <= Maximum && decimal.Round(amount, 2) == amount : amount == 0);
            Posting? entry = null;
            void Post(string debit, string credit, decimal value)
            {
                Require(value is > 0 and <= Maximum && entry is null);
                balances[debit] = Balance(debit) + value;
                balances[credit] = Balance(credit) - value;
                entry = new(id, debit, credit, value);
            }

            switch (action)
            {
                case Issue: Post("Treasury", "Issued", amount); break;
                case Tax: Post("Treasury", "Tax", amount); break;
                case Fee: Post("Treasury", "Fees", amount); break;
                case Reserve: Post("Reserve", "Treasury", amount); break;
                case Release: Post("Treasury", "Reserve", amount); break;
                case Approve:
                    Require(approved == 0);
                    approved = appropriation = amount;
                    break;
                case Supplement:
                    Require(approved > 0);
                    appropriation += amount;
                    break;
                case Allocate:
                    Require(funding.Sum(x => x.Allocated) + amount <= appropriation);
                    Post("BPA", "Treasury", amount);
                    funding.Add(new(id, "BPA", "BPA", DateTimeOffset.UnixEpoch.AddDays(audit.Count), amount, amount, "Approved", id));
                    break;
                case Spend:
                    Post("Services", "BPA", amount);
                    reversible.Add(id, amount);
                    break;
                case ReverseSpend:
                    Require(reversible.Remove(reference!, out var original));
                    Post("BPA", "Services", original);
                    break;
                case Borrow:
                    Require(!inDefault);
                    Post("Treasury", "Debt", amount);
                    break;
                case Interest:
                    Require(amount <= 100);
                    Post("Interest", "Debt", decimal.Round(-Balance("Debt") * amount / 100, 2, MidpointRounding.ToEven));
                    break;
                case Default:
                    Require(!inDefault && Balance("Debt") < 0);
                    inDefault = true;
                    break;
                case Repay: Post("Debt", "Treasury", amount); break;
                case WriteOff:
                    Require(inDefault);
                    Post("Debt", "Forgiven", amount);
                    break;
                case Pay: Post("Payable", "BPA", amount); break;
                case Report:
                    Require(approved > 0);
                    var revised = BudgetReportingPolicy.ReclassifyOverrunAsForecast(approved, Expenditure);
                    reports.Add(new(id, Budget with { ReportingBaseline = revised }, Math.Max(0, Deficit),
                        "Investment in future revenue", -Balance("Penalties"), Expenditure <= revised));
                    break;
                default:
                    Advance(fact);
                    if (action == Milestone) Post("Construction", "Payable", amount);
                    if (action == Penalty) Post("Payable", "Penalties", amount);
                    break;
            }
            if (Balance("Debt") == 0) inDefault = false;
            Require(Balance("Treasury") >= 0 && Balance("Reserve") >= 0 && Balance("BPA") >= 0 &&
                Balance("Debt") <= 0 && Balance("Payable") <= 0 && balances.Values.Sum() == 0 &&
                contract.Earned == Balance("Construction") && contract.OutstandingWork >= 0);
            audit.Add(new(fact, entry, contract));
        }

        private void Advance(EconomicEvent fact)
        {
            var c = contract;
            var active = c.Stage == "Active";
            var amount = fact.Amount;
            switch (fact.Action)
            {
                case Open when c.Stage == "Draft" && approved > 0:
                    contract = c with { Stage = "Open" };
                    break;
                case Bid when c.Stage == "Open":
                    Require(bids.Count < BidLimit && Party(fact.Reference!) &&
                        (fact.Supplier is null || Party(fact.Supplier)) && bids.TryAdd(fact.Reference!, fact));
                    break;
                case Award when c.Stage == "Open" && bids.Count >= 2:
                    foreach (var bidder in bids.Keys) CheckChain(bidder, null);
                    var winner = bids.Values.OrderBy(x => x.Amount).ThenBy(x => x.Reference, StringComparer.Ordinal).First();
                    contract = c with { Stage = "Awarded", Contractor = winner.Reference, Award = winner.Amount };
                    break;
                case Sign when c.Stage == "Awarded" && c.Award <= appropriation:
                    contract = c with { Stage = "Active", Ceiling = c.Award, RetainedWorkers = project.OriginalWorkers };
                    break;
                case Amend when active && c.Ceiling + amount <= appropriation:
                    contract = c with { Ceiling = c.Ceiling + amount };
                    break;
                case Delay when active:
                    penaltyDue = true;
                    contract = c with { Delays = c.Delays + 1 };
                    break;
                case Milestone when active:
                    contract = c with { Earned = c.Earned + amount, Milestones = c.Milestones + 1 };
                    break;
                case Penalty when active && penaltyDue:
                    penaltyDue = false;
                    break;
                case Insolvency when active:
                    penaltyDue = false;
                    contract = c with { Stage = "Insolvent" };
                    break;
                case Transfer when c.Stage == "Insolvent" && c.Contractor == project.OriginalContractor:
                    CheckChain(project.ReplacementContractor, c.Contractor);
                    contract = c with { Stage = "Active", Contractor = project.ReplacementContractor, RetainedWorkers = project.RetainedWorkers };
                    break;
                case Terminate when active || c.Stage == "Insolvent":
                    contract = c with { Stage = "Terminated", Cancelled = c.OutstandingWork };
                    break;
                case Complete when active && c.OutstandingWork == 0:
                    contract = c with { Stage = "Completed" };
                    break;
                default: throw new InvalidOperationException($"Illegal procurement transition at {fact.Id}.");
            }
        }

        private void CheckChain(string bidder, string? failed)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (string? current = bidder; current != null;)
            {
                Require(current != failed && seen.Add(current) && bids.ContainsKey(current));
                current = bids[current].Supplier;
            }
        }

        public FictionalEconomy Close() => new(1, project, audit, balances, funding, reports, Budget,
            appropriation, -Balance("Debt"), inDefault, -Balance("Payable"), Math.Max(0, Deficit));
    }
}
