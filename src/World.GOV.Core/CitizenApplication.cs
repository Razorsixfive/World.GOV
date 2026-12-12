namespace World.GOV.Core.Government;

public static class InstitutionalDependencies
{
    // Kahn's algorithm handles disconnected components and repeated edges without recursion.
    public static bool HasCycle(IEnumerable<InstitutionalLink> dependencies)
    {
        var edges = dependencies.Select(e => (e.From, e.To)).Distinct().ToArray();
        var children = edges.ToLookup(e => e.From, e => e.To, StringComparer.Ordinal);
        var incoming = edges.SelectMany(e => new[] { e.From, e.To }).Distinct().ToDictionary(n => n, _ => 0);
        foreach (var edge in edges) incoming[edge.To]++;
        var ready = new Queue<string>(incoming.Where(n => n.Value == 0).Select(n => n.Key));
        var visited = 0;
        while (ready.TryDequeue(out var node))
        {
            visited++;
            foreach (var child in children[node])
                if (--incoming[child] == 0) ready.Enqueue(child);
        }
        return visited != incoming.Count;
    }
}

/// <summary>Rules shared by APP-001 and the disposable citizen desk.</summary>
public static class CitizenApplication
{
    public const int MaxRetries = 2;
    public const decimal OpeningBalance = 100.25m;
    public static bool CounterClosed(decimal failures) => failures >= MaxRetries;

    public static InstitutionalLink[] Checklist() =>
        [new("FORM-A", "FORM-B", "requires"), new("FORM-B", "FORM-A", "requires")];

    public static Dictionary<string, decimal> CalculateFees()
    {
        const decimal opening = OpeningBalance;
        var balance = opening;
        var amounts = new Dictionary<string, decimal> { ["Opening balance"] = opening };
        foreach (var (desk, rate) in new[] { ("Intake fee", .10m), ("Review fee", .05m), ("Receipt fee", .02m) })
        {
            var fee = decimal.Round(balance * rate, 2, MidpointRounding.ToEven);
            amounts.Add(desk, fee);
            balance -= fee;
        }
        amounts.Add("Total fees", opening - balance);
        amounts.Add("Closing balance", balance);
        return amounts;
    }
}
