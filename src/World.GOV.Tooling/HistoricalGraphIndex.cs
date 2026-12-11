using System.Security.Cryptography;
using System.Text;
using World.GOV.Core;

namespace World.GOV.Tooling;

public sealed class HistoricalGraphIndex
{
    private readonly Dictionary<HistoricalNodeRef, HistoricalGraphNode> _nodes;
    private readonly Dictionary<HistoricalNodeRef, HistoricalGraphEdge[]> _outgoing;
    private readonly Dictionary<HistoricalNodeRef, HistoricalGraphEdge[]> _incoming;
    private readonly Dictionary<string, PublishedSourceExcerpt> _sources;

    public static HistoricalGraphIndex Create(ContentCatalog catalog, CancellationToken token = default)
    {
        if (ContentValidator.Validate(catalog, cancellationToken: token).Any(issue => issue.Severity == "ERROR"))
            throw new InvalidDataException("Resolve catalog validation errors before exploring the historical graph.");
        return new(catalog, token);
    }

    internal HistoricalGraphIndex(ContentCatalog catalog, CancellationToken token = default)
    {
        _nodes = ReadNodes(catalog).Where(node => node.Reference.IsValid).DistinctBy(node => node.Reference)
            .ToDictionary(node => node.Reference);
        _sources = catalog.Sources.ToDictionary(source => source.Id, PublishedSourceExcerpt.From, StringComparer.Ordinal);
        var edges = new List<HistoricalGraphEdge>();
        foreach (var dataset in catalog.RelationshipDatasets)
            foreach (var relationship in dataset.Relationships)
            {
                token.ThrowIfCancellationRequested();
                edges.Add(new(relationship.Id, _nodes[relationship.From], _nodes[relationship.To], relationship.Type,
                    RelationshipPath(catalog, dataset), null, relationship));
            }

        foreach (var incident in catalog.Incidents)
        {
            token.ThrowIfCancellationRequested();
            if (!_nodes.TryGetValue(new("Incident", incident.Id), out var from)) continue;
            var occurrences = new Dictionary<(string Target, string Type), int>();
            foreach (var relation in incident.Relations)
            {
                var target = catalog.FindById(relation.IncidentId);
                if (target is null || !_nodes.TryGetValue(new("Incident", target.Id), out var to)) continue;
                var key = (target.Id, relation.Type);
                var ordinal = occurrences.GetValueOrDefault(key);
                occurrences[key] = ordinal + 1;
                var identity = Encoding.UTF8.GetBytes(FormattableString.Invariant(
                    $"{incident.Id}\u001f{target.Id}\u001f{relation.Type}\u001f{ordinal}"));
                edges.Add(new("legacy-" + Convert.ToHexStringLower(SHA256.HashData(identity)), from, to,
                    relation.Type, incident.SourcePath ?? incident.Id, relation.Label, null));
            }
        }

        var ordered = edges.OrderBy(edge => edge.Relationship is null)
            .ThenBy(edge => edge.Id, StringComparer.Ordinal).ToArray();
        _outgoing = ordered.GroupBy(edge => edge.From.Reference).ToDictionary(group => group.Key, group => group.ToArray());
        _incoming = ordered.GroupBy(edge => edge.To.Reference).ToDictionary(group => group.Key, group => group.ToArray());
        EdgeCount = ordered.Length;
    }

    public int EdgeCount { get; }
    public IEnumerable<HistoricalGraphMember> Members => _nodes.Values.OrderBy(node => node.Reference.Kind, StringComparer.Ordinal)
        .ThenBy(node => node.Reference.Id, StringComparer.Ordinal).Select(node => new HistoricalGraphMember(node, PageCount(node)));

    public bool Contains(HistoricalNodeRef reference) => _nodes.ContainsKey(reference);

    internal ILookup<string, HistoricalGraphEdge> SourcedRelationshipsByCountry() =>
        _outgoing.Values.SelectMany(edges => edges).Where(edge => edge.Relationship is not null)
            .OrderBy(edge => edge.Id, StringComparer.Ordinal)
            .SelectMany(edge => edge.From.Countries.Union(edge.To.Countries, StringComparer.Ordinal)
                .Select(country => (Country: country, Edge: edge)))
            .ToLookup(item => item.Country, item => item.Edge, StringComparer.Ordinal);

    private int PageCount(HistoricalGraphNode node)
    {
        var edges = Math.Max(_outgoing.GetValueOrDefault(node.Reference)?.Length ?? 0,
            _incoming.GetValueOrDefault(node.Reference)?.Length ?? 0);
        return Math.Max(node.EntityEvidence is null ? 0 : 1, PublishedHistoricalAdjacency.PageCount(edges));
    }

    public PublishedHistoricalAdjacency? Read(HistoricalNodeRef reference, int page = 1)
    {
        if (!_nodes.TryGetValue(reference, out var node)) return null;
        if (page is < 1 or > PublishedHistoricalAdjacency.MaxPage)
            throw new ArgumentOutOfRangeException(nameof(page));
        var outgoingEdges = _outgoing.GetValueOrDefault(reference) ?? [];
        var incomingEdges = _incoming.GetValueOrDefault(reference) ?? [];
        var offset = (page - 1) * PublishedHistoricalAdjacency.DirectionLimit;
        if (page > 1 && offset >= Math.Max(outgoingEdges.Length, incomingEdges.Length)) return null;
        var outgoing = outgoingEdges.Skip(offset).Take(PublishedHistoricalAdjacency.DirectionLimit).ToArray();
        var incoming = incomingEdges.Skip(offset).Take(PublishedHistoricalAdjacency.DirectionLimit).ToArray();
        var sources = outgoing.Concat(incoming).SelectMany(edge => edge.Relationship?.Evidence.Sources ?? [])
            .Concat(node.EntityEvidence?.Sources ?? []).Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal).Select(id => _sources[id]).ToArray();
        return new(1, page, node, outgoing, incoming, outgoingEdges.Length, incomingEdges.Length, sources);
    }

    public Task<HistoricalGraphResult> TraverseAsync(HistoricalGraphQuery query, CancellationToken token = default) =>
        HistoricalGraph.TraverseAsync(query, (node, page, _) => Task.FromResult(Read(node, page)), token);

    internal static string RelationshipPath(ContentCatalog catalog, HistoricalRelationshipDataset dataset) =>
        $"countries/{catalog.FindCountry(dataset.CountryId)!.Slug}/relationships.json";

    internal static IEnumerable<HistoricalGraphNode> ReadNodes(ContentCatalog catalog)
    {
        foreach (var country in catalog.Countries)
            yield return new(new("Country", country.Id), country.DisplayName, [country.Id]);
        foreach (var incident in catalog.Incidents)
            yield return new(new("Incident", incident.Id), incident.Title, incident.CountryIds);
        foreach (var dataset in catalog.HistoricalDatasets)
            foreach (var period in dataset.Periods)
                yield return new(new("ConstitutionalPeriod", period.Id), period.Name, [dataset.CountryId]);
        foreach (var dataset in catalog.RelationshipDatasets)
            foreach (var entity in dataset.Entities)
                yield return new(entity.Reference, entity.Name, [dataset.CountryId], entity.Evidence, RelationshipPath(catalog, dataset));
    }
}
