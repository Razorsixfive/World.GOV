using System.Text.RegularExpressions;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Fictional contractor lifecycle. No real business identity or historical record is mutated.</summary>
internal sealed class ProcurementOperation(string id) : IAdministrativeOperation
{
    public string Id => id;
    public OperationOutcome Execute(OperationContext context)
    {
        var project = context.Case.Procurement ?? throw new InvalidOperationException("Procurement operation requires an authored simulation plan.");
        var plan = project.Plan;
        ValidatePlan(plan);
        var history = project.History;
        var expectedCount = id switch { "project.register" => 0, "contractor.fail" => 1, "contractor.replace" => 2, _ => -1 };
        if (history.Count != expectedCount) throw new InvalidOperationException("Contractor operation is out of order or already applied.");
        var replacement = id == "contractor.replace";
        var record = new ContractorRecord(replacement ? plan.ReplacementContractor : plan.OriginalContractor,
            id == "contractor.fail" ? "Insolvent" : "Active", plan.WorkforceId,
            replacement ? plan.RetainedWorkers : plan.OriginalWorkers,
            replacement ? plan.OriginalWorkers - plan.RetainedWorkers : 0, context.Event.At, context.Event.Id);
        var explanation = id switch
        {
            "project.register" => $"Fictional project {plan.ProjectId} registered with {plan.OriginalContractor} and workforce {plan.WorkforceId}. Delivery remains incomplete.",
            "contractor.fail" => $"Fictional dependency {plan.OriginalContractor} is insolvent. Workforce and project identities remain retained; procurement continuity review is required.",
            _ => $"Fictional contractor {plan.ReplacementContractor} replaces {plan.OriginalContractor}. Workforce {plan.WorkforceId} retains {plan.RetainedWorkers} of {plan.OriginalWorkers} workers; {plan.OriginalWorkers - plan.RetainedWorkers} are replacements. Project state, original expenditure and unresolved problem are preserved. No money is recovered."
        };
        return new(context.Case with { Procurement = project with { History = [.. history, record] }, Status = "Under Review" }, explanation);
    }

    internal static void ValidatePlan(ProcurementPlan plan)
    {
        if (new[] { plan.ProjectId, plan.WorkforceId, plan.OriginalContractor, plan.ReplacementContractor }.Any(x =>
                x is null || !Regex.IsMatch(x, "^SIM-[A-Z0-9-]{1,60}$")) || plan.OriginalContractor == plan.ReplacementContractor ||
            plan.OriginalWorkers is < 1 or > 10000 || plan.RetainedWorkers < 0 || plan.RetainedWorkers > plan.OriginalWorkers)
            throw new InvalidOperationException("Invalid fictional procurement plan.");
    }
}
