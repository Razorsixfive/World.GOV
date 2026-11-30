using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public static class GovernmentInitialization
{
    public static GovernmentState Create(GovernmentCatalog catalog, DateTimeOffset at)
    {
        catalog.ThrowIfInvalid();
        var state = new GovernmentState { CanonicalRepository = catalog.Configuration.Repository };
        // This narrow, explicitly invoked seed operation runs while all autonomous switches remain off.
        var result = new GovernmentEngine(catalog).Run(state, "bootstrap", at, demonstration: true);
        if (result.State.Cases.Count != catalog.Scenarios.Single(x => x.Id == "bootstrap").Cases.Count || result.State.Pending.Count != 0)
            throw new InvalidOperationException("Initial bootstrap must complete within reviewed limits with every initial agency enabled.");
        return result.State with { Revision = 1 };
    }
}
