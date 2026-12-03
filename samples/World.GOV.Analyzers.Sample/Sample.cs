namespace World.GOV.Satire
{
    [System.AttributeUsage(System.AttributeTargets.Method, Inherited = false)]
    internal sealed class AdministrativeReviewAttribute : System.Attribute { }
}

namespace World.GOV.Analyzers.Sample
{
    using World.GOV.Satire;

    internal static class FictionalPermitDesk
    {
        [AdministrativeReview]
        internal static bool ResolveApplication() => true;

        internal static bool ResolveOrdinaryRequest() => true;

#pragma warning disable GOV9001 // Exception recorded in the fictional permit ledger.
        [AdministrativeReview]
        internal static bool ResolveExemptApplication() { return true; }
#pragma warning restore GOV9001
    }
}
