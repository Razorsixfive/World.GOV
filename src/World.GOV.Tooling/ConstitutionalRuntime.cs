using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Fictional authority and deterministic transitions for reviewed local scenarios.</summary>
internal static class ConstitutionalRuntime
{
    public const string Agency = "DOJ";
    public const string Operation = "constitution.review";
    public const string Origin = "Fictional constitutional simulation";
    public static IReadOnlyList<ConstitutionalTransition> Replay(ConstitutionalScenario scenario) =>
        ConstitutionalRules.Replay(scenario);

    internal static bool Holds(ConstitutionalSnapshot state, string actor, ConstitutionalGrant grant, DateOnly effective) =>
        ConstitutionalRules.Holds(state, actor, grant, effective);
}
