using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public sealed class OperationRegistry
{
    private readonly Dictionary<string, IAdministrativeOperation> _operations = new(StringComparer.Ordinal);

    public OperationRegistry(IEnumerable<IAdministrativeOperation>? extensions = null)
    {
        Register(new DecisionOperation("documentation.request", "Awaiting Documentation", "Additional documentation is required to establish why additional documentation is required."));
        Register(new DecisionOperation("investigation.open", "Under Investigation", "No evidence has been discovered. The absence of evidence is now under investigation."));
        Register(new DecisionOperation("legitimacy.audit", "Administratively Resolved", "The executive reviewed its own authority and found no irregularities. Independent review was deemed administratively unnecessary."));
        Register(new DecisionOperation("funding.reject", "Funding Rejected", "Funding rejected. The investigation remains necessary and unfunded."));
        Register(new DecisionOperation("funding.approve", "Pending Authorization", "The fictional allocation is approved. Actual execution limits remain unchanged."));
        Register(new DecisionOperation("justification.issue", "Under Review", "The decision is justified by the existence of a decision requiring justification."));
        Register(new DecisionOperation("retention.review", "Under Review", "Fictional ink decay has been classified as successful deletion. All actual records are retained."));
        Register(new DecisionOperation("committee.establish", "Under Review", "A committee has been established to investigate the need for further committees."));
        Register(new DecisionOperation("responsibility.refer", "Referred to Department", "Responsibility has been forwarded. The original problem remains available for further forwarding."));
        Register(new DecisionOperation("success.announce", "Administratively Resolved", "Government successfully resolves complaint without addressing underlying problem."));
        Register(new DecisionOperation("case.close", "Closed", "Administrative closure approved. The underlying problem remains unresolved."));
        Register(new DecisionOperation("case.reopen", "Reopened", "Previous administrative success is challenged by the continued existence of the original problem."));
        Register(new BudgetOperation());
        Register(new DeadlineOperation());
        foreach (var id in new[] { "project.register", "contractor.fail", "contractor.replace" }) Register(new ProcurementOperation(id));
        Register(new DecisionOperation("territory.assess", "Under Review", "The reviewed country catalog contains a new module. No historical discoveries are inferred from its registration."));
        Register(new DecisionOperation("territory.register", "Registered", "Documentation receipt recorded for the accepted country module. Real contributions remain subject to normal repository governance."));
        Register(new DecisionOperation("territory.announce", "Administratively Resolved", "Official fictional expansion proclamation: the country module is administratively recognized. Historical credit belongs to the reviewed contribution; fictional executive credit remains ceremonial."));
        Register(new DecisionOperation("revolution.assess", "Under Review", "A public independent repository has been observed. Its constitutional right to independence is recognized; no actual threat is asserted."));
        Register(new DecisionOperation("revolution.announce", "Administratively Resolved", "Official fictional proclamation: territorial fragmentation has been successfully decentralized. No message is sent to the independent repository."));
        foreach (var operation in InstitutionalOperations.All) Register(operation);
        Register(new ConstitutionalOperation());
        foreach (var extension in extensions ?? []) Register(extension);
    }

    public void Register(IAdministrativeOperation operation)
    {
        if (!_operations.TryAdd(operation.Id, operation)) throw new ArgumentException($"Operation already registered: {operation.Id}");
    }
    public bool Contains(string id) => _operations.ContainsKey(id);
    public OperationOutcome Execute(string id, OperationContext context) =>
        _operations.TryGetValue(id, out var operation) ? operation.Execute(context) : throw new InvalidOperationException($"Unregistered operation: {id}");

    private sealed class DecisionOperation(string id, string status, string explanation) : IAdministrativeOperation
    {
        public string Id => id;
        public OperationOutcome Execute(OperationContext context) => new(GovernmentCaseRecords.Apply(id, context) with { Status = status }, explanation);
    }

    private sealed class ConstitutionalOperation : IAdministrativeOperation
    {
        public string Id => ConstitutionalRuntime.Operation;

        public OperationOutcome Execute(OperationContext context)
        {
            var transition = context.ConstitutionalTransition ??
                throw new InvalidOperationException("Constitutional review requires a reviewed local plan.");
            return new(context.Case, $"Constitutional simulation recorded {transition.Outcome} for {transition.Command.Id}.")
            {
                ConstitutionalTransition = transition
            };
        }
    }

    private sealed class BudgetOperation : IAdministrativeOperation
    {
        public string Id => "budget.reclassify";
        public OperationOutcome Execute(OperationContext context)
        {
            var budget = context.Case.Budget;
            var revised = BudgetReportingPolicy.ReclassifyOverrunAsForecast(budget.ReportingBaseline, budget.Expenditure);
            const string reason = "An overrun becomes a forecast once it has already happened.";
            return new(context.Case with
            {
                Budget = budget with
                {
                    ReportingBaseline = revised,
                    Revisions = revised == budget.ReportingBaseline ? budget.Revisions :
                        [.. budget.Revisions, new(context.Event.At, budget.ReportingBaseline, revised, reason)]
                }
            }, reason);
        }
    }

    private sealed class DeadlineOperation : IAdministrativeOperation
    {
        public string Id => "deadline.extend";
        public OperationOutcome Execute(OperationContext context)
        {
            var original = context.Case.CurrentDeadline;
            var revised = original.AddYears(1);
            const string reason = "Schedule compliance restored through deadline revision. Implementation remains pending.";
            return new(context.Case with
            {
                Status = "Deadline Extended", CurrentDeadline = revised,
                DeadlineRevisions = [.. context.Case.DeadlineRevisions, new(context.Event.At, original, revised, reason)]
            }, reason);
        }
    }
}
