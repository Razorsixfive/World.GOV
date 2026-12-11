using System.Text.Json;
using World.GOV.Core;

namespace World.GOV.Tooling;

public sealed class HistoricalCompilerCatalog
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly ContentCatalog _catalog;
    private readonly ILookup<string, HistoricalGraphEdge> _relationships;
    private readonly ILookup<string, RegistryPlace> _locations;

    public static HistoricalCompilerCatalog Open(ContentCatalog catalog) =>
        new(catalog, HistoricalGraphIndex.Create(catalog), TerritorialRegistry.Load(catalog));

    internal HistoricalCompilerCatalog(ContentCatalog catalog, HistoricalGraphIndex graph, TerritorialRegistry? registry)
    {
        _catalog = catalog;
        _relationships = graph.SourcedRelationshipsByCountry();
        _locations = (registry?.Places ?? []).ToLookup(item => item.IncidentId, StringComparer.Ordinal);
    }

    public HistoricalCompilerInput Read(string country) => Prepare(country).Input;

    internal (HistoricalCompilerInput Input, byte[] Bytes) Prepare(string countryId)
    {
        var country = _catalog.FindCountry(countryId) ?? throw new ArgumentException($"Unknown country {countryId}.");
        var id = country.Id;
        var history = _catalog.FindHistoricalDataset(id);
        var incidents = _catalog.GetByCountry(id);
        var relationships = _relationships[id].Take(HistoricalCompilerInput.MaxRelationships + 1).ToArray();
        if (incidents.Count > HistoricalCompilerInput.MaxIncidents || relationships.Length > HistoricalCompilerInput.MaxRelationships ||
            history?.Periods.Count > HistoricalCompilerInput.MaxPeriods || history?.Transitions.Count > HistoricalCompilerInput.MaxTransitions)
            return Limited();
        var locations = incidents.SelectMany(item => _locations[item.Id]).Take(HistoricalCompilerInput.MaxLocations + 1).ToArray();
        if (locations.Length > HistoricalCompilerInput.MaxLocations) return Limited();
        var input = new HistoricalCompilerInput(HistoricalCompilerInput.Version, id,
            history is null ? null : $"countries/{country.Slug}/history.json",
            history ?? new() { CountryId = id },
            incidents.OrderBy(item => item.Id, StringComparer.Ordinal).Select(item => new HistoricalObservation(
                item.Id, VirtualHistoryBuilder.Id(item), item.Title, item.Date, item.CountryIds, item.Historical, item.SourcePath ?? item.Id)).ToArray(),
            relationships.Select(edge => edge with
            {
                From = edge.From with { EntityEvidence = null, Origin = null },
                To = edge.To with { EntityEvidence = null, Origin = null }
            }).ToArray(),
            locations.OrderBy(item => item.IncidentId, StringComparer.Ordinal).ThenBy(item => item.GeographyId, StringComparer.Ordinal).ToArray(), []);
        var sources = input.Evidence().SelectMany(item => item.Sources).Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(id => PublishedSourceExcerpt.From(_catalog.FindSource(id) ??
                throw new InvalidDataException($"Missing historical source {id}.")))
            .OrderBy(item => item.Id, StringComparer.Ordinal).ToArray();
        input = input with { Sources = sources };
        var bytes = JsonSerializer.SerializeToUtf8Bytes(input, Json);
        return bytes.Length <= HistoricalCompilerInput.MaxBytes ? (input, bytes) : Limited();

        (HistoricalCompilerInput, byte[]) Limited()
        {
            var limited = HistoricalCompilerInput.Limited(id);
            return (limited, JsonSerializer.SerializeToUtf8Bytes(limited, Json));
        }
    }
}
