using System.Globalization;
using World.GOV.Tooling;

if (args is ["read", var directory])
{
    HistorySnapshot? snapshot;
    try
    {
        snapshot = HistoryApi.Read(directory);
    }
    catch (Exception error) when (error is IOException or InvalidDataException or
                                  UnauthorizedAccessException or System.Text.Json.JsonException or ArgumentException)
    {
        Console.Error.WriteLine("History unavailable. Check access and refresh the full export from a trusted source.");
        return 1;
    }
    if (snapshot is null)
    {
        Console.WriteLine("Legacy export. The history API is unavailable.");
        return 0;
    }

    var index = snapshot.Index;
    Console.WriteLine($"{index.PublicationId} synthetic={index.Synthetic} countries={index.Countries.Length} incidents={index.IncidentCount}");
    foreach (var incident in snapshot.Incidents.Take(5))
        Console.WriteLine($"{incident.Id} {incident.Date} {incident.Title} [{incident.EvidenceStatus}] " +
            $"{incident.Uncertainty} ({string.Join(", ", incident.SourceIds)})");
    return 0;
}

if (args is ["generate", var repository, var seed])
{
    // One compatible set of country, agency, government and simulation templates.
    var fixture = ContentFixture.Generate(Path.GetFullPath(repository), "minimal", int.Parse(seed, CultureInfo.InvariantCulture));
    var catalog = ContentCatalog.Load(fixture);
    var government = GovernmentCatalog.LoadForContent(catalog);
    ContentBenchmark.ValidateFixture(fixture, catalog, government);
    var engine = new GovernmentEngine(government);
    foreach (var scenario in new[] { "fixture-intelligence", "constitution-fixture" })
    {
        var run = engine.Run(new(), scenario, DateTimeOffset.UnixEpoch, demonstration: true);
        Console.WriteLine($"{scenario} operations={run.Operations} decisions={run.State.Audit.Count}");
    }

    var export = ContentBenchmark.Run(fixture).Passes[0].Output;
    Console.WriteLine($"Synthetic workspace {fixture}");
    Console.WriteLine(export);
    return 0;
}

Console.Error.WriteLine("Use read <data-directory> or generate <repository> <unused-integer-seed>.");
return 2;
