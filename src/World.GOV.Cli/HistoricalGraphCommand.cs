using System.Globalization;
using System.Text.Json;
using World.GOV.Core;
using World.GOV.Tooling;

namespace World.GOV.Cli;

internal static class HistoricalGraphCommand
{
    public static int Run(ContentCatalog catalog, string[] args)
    {
        var root = HistoricalNodeRef.Parse(args.ElementAtOrDefault(1)) ??
            throw new ArgumentException("Expected a historical node in KIND:ID form, such as Incident:DE-1990-001.");
        var query = new HistoricalGraphQuery(root);
        var json = false;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 2; index < args.Length; index++)
        {
            var option = args[index];
            if (!seen.Add(option)) throw new ArgumentException($"Duplicate option: {option}.");
            string Value()
            {
                if (++index == args.Length || args[index].StartsWith("--", StringComparison.Ordinal))
                    throw new ArgumentException($"{option} requires a value.");
                return args[index];
            }
            int Integer() => int.TryParse(Value(), NumberStyles.None, CultureInfo.InvariantCulture, out var value)
                ? value : throw new ArgumentException($"{option} requires a positive integer.");
            switch (option)
            {
                case "--root": Value(); break;
                case "--json": json = true; break;
                case "--depth": query = query with { Depth = Integer() }; break;
                case "--page": query = query with { Page = Integer() }; break;
                case "--type": query = query with { Type = Value() }; break;
                case "--evidence": query = query with { EvidenceStatus = Value() }; break;
                case "--cross-country": query = query with { CrossCountryOnly = true }; break;
                case "--reviewed-only": query = query with { IncludeLegacy = false }; break;
                case "--direction":
                    query = query with { Direction = Value() switch
                    {
                        "both" => HistoricalGraphDirection.Both,
                        "outgoing" => HistoricalGraphDirection.Outgoing,
                        "incoming" => HistoricalGraphDirection.Incoming,
                        _ => throw new ArgumentException("Direction must be both, incoming or outgoing.")
                    } };
                    break;
                default: throw new ArgumentException($"Unknown graph option: {option}.");
            }
        }

        if (!query.IsValid) throw new ArgumentException("Invalid historical graph query. Depth must be 1–4 and evidence must use a supported status.");
        var graph = HistoricalGraphIndex.Create(catalog);
        var result = graph.TraverseAsync(query).GetAwaiter().GetResult();
        if (result.Root is null)
            throw new ArgumentException(graph.Contains(root) ? "The selected graph page is unrecorded." : "The selected historical node is unrecorded.");
        if (json)
            Console.WriteLine(JsonSerializer.Serialize(result, new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true }));
        else
            Print(result);
        return 0;
    }

    private static void Print(HistoricalGraphResult result)
    {
        var root = result.Root!;
        Console.WriteLine($"{root.Name} [{root.Reference}]");
        if (root.EntityEvidence is { } entity)
            Console.WriteLine($"{entity.EvidenceStatus}: {entity.Summary} {entity.Uncertainty} [{string.Join(", ", entity.Sources)}]");
        foreach (var (depth, edge) in result.Steps)
        {
            Console.WriteLine($"{depth} · {edge.From.Reference} → {edge.To.Reference} · {edge.Type} [{edge.Id}]");
            if (edge.Relationship is { } relationship)
            {
                var evidence = relationship.Evidence;
                Console.WriteLine($"  {relationship.Period} · {relationship.Basis} · {evidence.EvidenceStatus} · {relationship.Attribution}");
                Console.WriteLine($"  {evidence.Summary} {evidence.Uncertainty} [{string.Join(", ", evidence.Sources)}]");
                Console.WriteLine($"  {edge.Origin} · {relationship.ReviewReference}");
            }
            else
                Console.WriteLine($"  Legacy context: {edge.LegacyLabel} [{edge.Origin}]");
        }
        foreach (var source in result.Sources)
            Console.WriteLine($"[{source.Id}] {source.Title} · {source.Url}");
        if (result.Steps.Count == 0)
            Console.WriteLine(result.HasRecordedRelationships
                ? "No recorded relationships match this selection. Coverage may be incomplete."
                : "No relationships are recorded for this node. Coverage is unknown or incomplete.");
        if (result.HasCycle) Console.WriteLine("A directed cycle is present among the displayed relationships.");
        if (result.Limited) Console.WriteLine("This view covers a bounded portion of the graph.");
        if (result.HasMoreRootPages) Console.WriteLine("More direct relationships are available with --page.");
    }
}
