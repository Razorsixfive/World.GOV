using World.GOV.Core;
using World.GOV.Tooling;

namespace World.GOV.Cli;

internal static class HistoricalCommand
{
    public static int Run(ContentCatalog catalog, string[] args, bool show = false)
    {
        if (args.Length < 3 || !show && args[1] is not ("compare" or "checkout") ||
            args[2].StartsWith("--", StringComparison.Ordinal))
            throw new ArgumentException("Expected history COUNTRY --at DATE or historical compare/checkout COUNTRY with dates.");
        var comparison = args[1] == "compare";
        var options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var index = 3; index < args.Length; index += 2)
        {
            var option = args[index].ToLowerInvariant();
            if (option != "--root" && (comparison ? option is not ("--from" or "--to") : option != "--at") ||
                index + 1 == args.Length || args[index + 1].StartsWith("--", StringComparison.Ordinal) ||
                !options.TryAdd(option, args[index + 1]))
                throw new ArgumentException($"Unexpected, repeated or incomplete option {args[index]}.");
        }

        HistoricalQuery Date(string option) => HistoricalQuery.TryParse(options.GetValueOrDefault(option), out var query)
            ? query : throw new ArgumentException($"{option} requires YYYY or YYYY-MM-DD. Prefix BCE years with a minus sign. There is no year zero.");

        var from = Date(comparison ? "--from" : "--at");
        var to = comparison ? Date("--to") : null;
        var country = catalog.FindCountry(args[2]) ?? throw new ArgumentException($"Unknown country {args[2]}.");
        var errors = ContentValidator.Validate(catalog, country.Id).Where(issue => issue.Severity == "ERROR").ToArray();
        if (errors.Length > 0)
            throw new InvalidDataException(string.Join(Environment.NewLine, errors.Select(issue => $"{issue.FilePath} {issue.Code}: {issue.Message}")));

        var dataset = catalog.FindHistoricalDataset(country.Id) ?? new HistoricalDataset { CountryId = country.Id };
        var incidents = catalog.GetByCountry(country.Id);
        if (args[1] == "checkout")
            Console.WriteLine("VIRTUAL HISTORICAL CHECKOUT (read-only historical projection)");
        if (to is null)
            Print(catalog, country, HistoricalProjection.AsOf(dataset, incidents, from));
        else
        {
            var result = HistoricalProjection.Compare(dataset, incidents, from, to);
            Print(catalog, country, result.From);
            Print(catalog, country, result.To);
            Console.WriteLine("Recorded period differences:");
            if (result.Changes.Count == 0) Console.WriteLine("  None recorded.");
            foreach (var change in result.Changes)
                Console.WriteLine($"  [{change.Period.Id}] {change.Period.Name}: {PeriodTiming(change.From)} → {PeriodTiming(change.To)}");
        }
        return 0;
    }

    private static void Print(ContentCatalog catalog, CountryDefinition country, HistoricalState state)
    {
        var sources = new HashSet<string>(StringComparer.Ordinal);
        void Evidence(HistoricalContext evidence)
        {
            Console.WriteLine($"    {evidence.EvidenceStatus}: {evidence.Summary} [{string.Join(", ", evidence.Sources)}]");
            if (!string.IsNullOrWhiteSpace(evidence.Uncertainty)) Console.WriteLine($"    Note: {evidence.Uncertainty}");
            sources.UnionWith(evidence.Sources);
        }
        void References(IReadOnlyList<string> ids)
        {
            if (ids.Count > 0) Console.WriteLine($"    Related incidents: {string.Join(", ", ids)}");
        }
        void Claims(string section, IReadOnlyList<HistoricalClaim> claims)
        {
            Console.WriteLine($"  {section}:");
            if (claims.Count == 0) Console.WriteLine("    Unknown.");
            foreach (var claim in claims)
            {
                Console.WriteLine($"    {claim.Name}");
                Evidence(claim.Evidence);
            }
        }

        Console.WriteLine($"{country.DisplayName} [{country.Id}] at {state.Query}");
        if (state.HasPossibleCoverageGap)
            Console.WriteLine(state.Periods.Count == 0 ? "Government arrangement unknown." : "Coverage is uncertain for some or all of the selection.");
        foreach (var row in state.Periods)
        {
            var period = row.Period;
            Console.WriteLine($"  [{period.Id}] {period.Name} ({PeriodTiming(row.Timing)}): {period.Arrangement}");
            Console.WriteLine($"    Start: {period.Start}. Exclusive end: {period.EndExclusive?.DisplayText ?? "open"}.");
            Evidence(period.Evidence);
            Claims("Institutions", period.Institutions);
            Claims("Leadership", period.Leadership);
            References(period.IncidentIds);
        }
        Console.WriteLine("Incidents by the selected time:");
        if (state.Incidents.Count == 0) Console.WriteLine("  None recorded.");
        foreach (var item in state.Incidents)
        {
            Console.WriteLine($"  [{item.Incident.Id}] {item.Incident.Date} {item.Incident.Title} ({(item.Timing == HistoricalTiming.Throughout ? "already occurred" : "possibly occurred")})");
            Evidence(item.Incident.Historical);
        }

        Console.WriteLine("Constitutional transitions:");
        if (state.Transitions.Count == 0) Console.WriteLine("  None recorded.");
        foreach (var item in state.Transitions)
        {
            var transition = item.Transition;
            Console.WriteLine($"  [{transition.Id}] {transition.Date} {transition.Name} ({item.Timing})");
            Console.WriteLine($"    From: {transition.FromPeriodId ?? "unknown"}; to: {transition.ToPeriodId ?? "unknown"}");
            Evidence(transition.Evidence);
            References(transition.IncidentIds);
        }
        Console.WriteLine($"Previous: {TransitionIds(state.Previous)}");
        Console.WriteLine($"Next: {TransitionIds(state.Next)}");
        if (sources.Count > 0) Console.WriteLine("Sources:");
        foreach (var id in sources.Order(StringComparer.Ordinal))
            if (catalog.FindSource(id) is { } source) Console.WriteLine($"  [{id}] {source.Title} — {source.Url}");
    }

    private static string TransitionIds(IReadOnlyList<HistoricalTransition> transitions) =>
        transitions.Count == 0 ? "None recorded" : string.Join(", ", transitions.Select(item => item.Id));

    private static string PeriodTiming(HistoricalTiming? timing) => timing switch
    {
        HistoricalTiming.Throughout => "throughout the selection",
        HistoricalTiming.Possible => "possibly active",
        _ => "no projected record"
    };
}
