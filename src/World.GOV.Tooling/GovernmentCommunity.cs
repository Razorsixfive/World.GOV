using World.GOV.Core;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Reviewed catalog additions and verified public fork metadata; never contributor text or PR claims.</summary>
internal static class GovernmentCommunity
{
    internal sealed record Plan(CommunityRegistry Registry, IReadOnlyList<ScenarioCase> Cases,
        IReadOnlyDictionary<string, string> CountryCases, IReadOnlyDictionary<string, long> ForkCases);

    public static Plan Prepare(GovernmentCatalog catalog, GovernmentState state, bool preview)
    {
        var content = ContentCatalog.Load(catalog.RepositoryRoot);
        if (ContentValidator.Validate(content).Any(x => x.Severity == "ERROR"))
            throw new InvalidOperationException("Community registration requires a validated country catalog.");
        var countries = content.Countries.Where(c => content.Incidents.Any(i => i.CountryIds.Contains(c.Id))).OrderBy(x => x.Id, StringComparer.Ordinal).ToArray();
        var registry = state.CommunityRegistry ?? new(1, countries.Select(x => x.Id).ToArray(),
            state.ForksObservedAt is not null, state.Revolutions.Select(x => x.RepositoryId).Order().ToArray());
        if (!registry.ForkBaselineEstablished && state.ForksObservedAt is not null)
            registry = registry with { ForkBaselineEstablished = true, Forks = state.Revolutions.Select(x => x.RepositoryId).Order().ToArray() };
        var cases = new List<ScenarioCase>();
        var countryCases = new Dictionary<string, string>(StringComparer.Ordinal);
        var forkCases = new Dictionary<string, long>(StringComparer.Ordinal);
        var origin = preview ? "Seeded demonstration" : "Fictional simulation";
        foreach (var country in countries.Where(x => !registry.Countries.Contains(x.Id)))
        {
            var id = GovernmentEngine.StableId("country-registration-v1", country.Id);
            countryCases[id] = country.Id;
            cases.Add(new(id, $"Fictional territorial registration: {country.DisplayName}",
                $"Reviewed country module {country.Id} ({country.Slug}) is present in the validated catalog. This fictional acknowledgment makes no historical finding and grants no actual sovereignty.",
                "DIA", "country.registered", origin));
        }
        if (registry.ForkBaselineEstablished)
            foreach (var fork in state.Revolutions.Where(x => !registry.Forks.Contains(x.RepositoryId)).OrderBy(x => x.RepositoryId))
            {
                var id = GovernmentEngine.StableId("fork-recognition-v1", fork.RepositoryId.ToString(System.Globalization.CultureInfo.InvariantCulture));
                forkCases[id] = fork.RepositoryId;
                cases.Add(new(id, $"Fictional recognition of an independent repository: {fork.Name}",
                    $"Verified public repository {fork.Url} exercises the constitutional right to fork. No political belief, threat, misconduct or endorsement by its owner is inferred.",
                    "DIA", "revolution.registered", origin));
            }
        return new(registry, cases, countryCases, forkCases);
    }

    public static CommunityRegistry Complete(Plan plan, GovernmentState state) => plan.Registry with
    {
        Countries = plan.Registry.Countries.Concat(plan.CountryCases.Where(x => state.Cases.Any(c => c.Id == x.Key)).Select(x => x.Value)).Distinct().Order(StringComparer.Ordinal).ToArray(),
        Forks = plan.Registry.Forks.Concat(plan.ForkCases.Where(x => state.Cases.Any(c => c.Id == x.Key)).Select(x => x.Value)).Distinct().Order().ToArray()
    };
}
