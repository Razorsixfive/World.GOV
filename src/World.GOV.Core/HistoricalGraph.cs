using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace World.GOV.Core;

public sealed record HistoricalNodeRef(string Kind, string Id)
{
    public static IReadOnlyList<string> Kinds { get; } = Array.AsReadOnly(new[]
    {
        "Incident", "Country", "ConstitutionalPeriod", "Institution", "Government", "Legislation",
        "Treaty", "Technology", "Achievement", "AdministrativePattern", "Actor"
    });

    [JsonIgnore]
    public bool IsValid => Kinds.Contains(Kind, StringComparer.Ordinal) && Id is { Length: > 0 and <= 96 } &&
        Regex.IsMatch(Id, @"\A[A-Z0-9]+(?:-[A-Z0-9]+)*\z", RegexOptions.NonBacktracking);

    public static HistoricalNodeRef? Parse(string? value)
    {
        if (value is null || value.Length > 120) return null;
        var separator = value.IndexOf(':');
        if (separator < 0) return null;
        var reference = new HistoricalNodeRef(value[..separator], value[(separator + 1)..]);
        return reference.IsValid ? reference : null;
    }

    public override string ToString() => $"{Kind}:{Id}";
}

public sealed record HistoricalEntity(HistoricalNodeRef Reference, string Name, HistoricalContext Evidence);

public sealed record HistoricalRelationship(string Id, HistoricalNodeRef From, HistoricalNodeRef To, string Type,
    string Basis, HistoricalDate Period, HistoricalContext Evidence, string Attribution, string ReviewReference)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? VirtualOperation { get; init; }

    public bool HasValidVirtualOperation() => VirtualOperation is null ||
        Basis != "ChronologicalAssociation" && Evidence.EvidenceStatus is "Documented" or "Interpretive" &&
        (VirtualOperation, Type) is ("Fork", "Inherited") or ("CherryPick", "Inherited") or
            ("Merge", "Succeeded") or ("Revert", "Replaced");

    public static IReadOnlyList<string> Types { get; } = Array.AsReadOnly(new[]
    {
        "Influenced", "Inspired", "Enabled", "ContributedTo", "Replaced", "Inherited", "Opposed",
        "Accelerated", "Delayed", "Preceded", "Succeeded", "SharedContext", "Disputed", "Contradicted"
    });

    public static IReadOnlyList<string> Bases { get; } =
        Array.AsReadOnly(new[] { "DocumentedRelationship", "ScholarlyInterpretation", "ChronologicalAssociation" });

    public static bool ValidSemantics(string type, string basis, string status) =>
        Types.Contains(type, StringComparer.Ordinal) && Bases.Contains(basis, StringComparer.Ordinal) &&
        status is "Documented" or "Interpretive" or "Uncertain" or "Disputed" &&
        (type != "Preceded" || basis == "ChronologicalAssociation") &&
        (basis != "ChronologicalAssociation" || type is "Preceded" or "SharedContext") &&
        (type != "Disputed" || status == "Disputed") &&
        (basis != "ScholarlyInterpretation" || status != "Documented") &&
        (basis != "DocumentedRelationship" || status != "Interpretive");
}

public sealed record HistoricalRelationshipDataset(int SchemaVersion, string CountryId,
    IReadOnlyList<HistoricalEntity> Entities, IReadOnlyList<HistoricalRelationship> Relationships);

public sealed record HistoricalGraphNode(HistoricalNodeRef Reference, string Name, IReadOnlyList<string> Countries,
    HistoricalContext? EntityEvidence = null, string? Origin = null);

/// <summary>Legacy incident links have a label and origin, with no relationship-level evidence.</summary>
public sealed record HistoricalGraphEdge(string Id, HistoricalGraphNode From, HistoricalGraphNode To, string Type,
    string Origin, string? LegacyLabel, HistoricalRelationship? Relationship)
{
    public bool CrossCountry => From.Countries.Concat(To.Countries).Distinct(StringComparer.Ordinal).Skip(1).Any();
}

public sealed record PublishedHistoricalGraph(int SchemaVersion, IReadOnlyList<string> Buckets)
{
    public const string Directory = "history/graph-v1";
    public const int IndexMaxBytes = 4096;
    public const int BucketMaxBytes = 512 * 1024;
    internal static string NodeKey(HistoricalNodeRef reference) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(reference.ToString())));
    public static string Bucket(HistoricalNodeRef reference) => NodeKey(reference)[..2];
    public static string BucketPath(string bucket) => $"nodes/{bucket}.json";
    public static bool IsBucket(string value) => Regex.IsMatch(value, @"\A[0-9a-f]{2}\z");
    public static bool IsIndexPath(string path) => Regex.IsMatch(path, @"\Ahistory/graph-v1/[0-9a-f]{64}/index\.json\z");
}

public sealed record HistoricalGraphMember(HistoricalGraphNode Node, int Pages);

public sealed record PublishedHistoricalAdjacency(int SchemaVersion, int Page, HistoricalGraphNode Node,
    IReadOnlyList<HistoricalGraphEdge> Outgoing, IReadOnlyList<HistoricalGraphEdge> Incoming,
    int OutgoingCount, int IncomingCount, IReadOnlyList<PublishedSourceExcerpt> Sources)
{
    public const int DirectionLimit = 32;
    public const int MaxBytes = 1024 * 1024;
    public const int MaxPage = (int.MaxValue - 1) / DirectionLimit + 1;
    public static int PageCount(int edges) => edges == 0 ? 0 : (edges - 1) / DirectionLimit + 1;
    public static string Path(HistoricalNodeRef reference, int page)
    {
        var key = PublishedHistoricalGraph.NodeKey(reference);
        return FormattableString.Invariant($"adjacency/{key[..2]}/{key}-{page}.json");
    }
}

public enum HistoricalGraphDirection { Both, Outgoing, Incoming }

public sealed record HistoricalGraphQuery(HistoricalNodeRef Root, int Depth = 1,
    HistoricalGraphDirection Direction = HistoricalGraphDirection.Both, string? Type = null,
    string? EvidenceStatus = null, bool CrossCountryOnly = false, bool IncludeLegacy = true, int Page = 1)
{
    public static IReadOnlyList<string> EvidenceStatuses { get; } =
        Array.AsReadOnly(new[] { "Documented", "Interpretive", "Uncertain", "Disputed" });

    public bool IsValid => Root.IsValid && Depth is >= 1 and <= HistoricalGraph.MaxDepth && Enum.IsDefined(Direction) &&
        Page is >= 1 and <= PublishedHistoricalAdjacency.MaxPage &&
        (Type is null || !string.IsNullOrWhiteSpace(Type) && Type.Length <= 80) &&
        (EvidenceStatus is null || EvidenceStatuses.Contains(EvidenceStatus, StringComparer.Ordinal));
}

public sealed record HistoricalGraphStep(int Depth, HistoricalGraphEdge Edge);

public sealed record HistoricalGraphResult(HistoricalGraphNode? Root, IReadOnlyList<HistoricalGraphStep> Steps,
    IReadOnlyList<PublishedSourceExcerpt> Sources, int LoadedNodes, int InspectedEdges, bool HasCycle, bool Limited,
    bool HasMoreRootPages, bool HasRecordedRelationships);

public static class HistoricalGraph
{
    public const int MaxDepth = 4;
    public const int MaxNodes = 24;
    public const int MaxInspectedEdges = 256;

    public static async Task<HistoricalGraphResult> TraverseAsync(HistoricalGraphQuery query,
        Func<HistoricalNodeRef, int, CancellationToken, Task<PublishedHistoricalAdjacency?>> read,
        CancellationToken token = default)
    {
        if (!query.IsValid)
            throw new ArgumentException("Invalid historical graph query.", nameof(query));

        var pending = new Queue<(HistoricalNodeRef Node, int Depth)>();
        var discovered = new HashSet<HistoricalNodeRef> { query.Root };
        var steps = new Dictionary<string, HistoricalGraphStep>(StringComparer.Ordinal);
        var sources = new Dictionary<string, PublishedSourceExcerpt>(StringComparer.Ordinal);
        HistoricalGraphNode? root = null;
        var inspected = 0;
        var loaded = 0;
        var limited = false;
        var hasMoreRootPages = false;
        var hasRecordedRelationships = false;
        pending.Enqueue((query.Root, 0));
        while (pending.TryDequeue(out var task))
        {
            token.ThrowIfCancellationRequested();
            if (loaded == MaxNodes || inspected == MaxInspectedEdges)
            {
                limited = true;
                break;
            }

            var adjacency = await read(task.Node, task.Depth == 0 ? query.Page : 1, token);
            token.ThrowIfCancellationRequested();
            loaded++;
            if (adjacency is null)
            {
                if (task.Depth == 0) break;
                throw new InvalidDataException("A linked historical graph node is missing.");
            }
            if (task.Depth == 0)
            {
                root = adjacency.Node;
                hasRecordedRelationships = adjacency.OutgoingCount > 0 || adjacency.IncomingCount > 0;
                hasMoreRootPages = (query.Direction != HistoricalGraphDirection.Incoming &&
                        PublishedHistoricalAdjacency.PageCount(adjacency.OutgoingCount) > query.Page) ||
                    (query.Direction != HistoricalGraphDirection.Outgoing &&
                        PublishedHistoricalAdjacency.PageCount(adjacency.IncomingCount) > query.Page);
            }
            foreach (var source in adjacency.Sources) sources.TryAdd(source.Id, source);
            if (query.Direction != HistoricalGraphDirection.Incoming)
                Follow(adjacency.Outgoing, adjacency.OutgoingCount, outgoing: true, task.Depth);
            if (query.Direction != HistoricalGraphDirection.Outgoing)
                Follow(adjacency.Incoming, adjacency.IncomingCount, outgoing: false, task.Depth);
        }

        var visibleSources = steps.Values.SelectMany(step => step.Edge.Relationship?.Evidence.Sources ?? [])
            .Concat(root?.EntityEvidence?.Sources ?? []).ToHashSet(StringComparer.Ordinal);
        return new(root, steps.Values.ToArray(), sources.Values.Where(source => visibleSources.Contains(source.Id))
            .OrderBy(source => source.Id, StringComparer.Ordinal).ToArray(), loaded, inspected,
            ContainsCycle(steps.Values), limited, hasMoreRootPages, hasRecordedRelationships);

        void Follow(IReadOnlyList<HistoricalGraphEdge> edges, int total, bool outgoing, int depth)
        {
            limited |= depth > 0 && edges.Count < total;
            foreach (var edge in edges)
            {
                if (inspected == MaxInspectedEdges)
                {
                    limited = true;
                    break;
                }
                inspected++;
                if ((!query.IncludeLegacy && edge.Relationship is null) ||
                    (query.Type is not null && !string.Equals(query.Type, edge.Type, StringComparison.OrdinalIgnoreCase)) ||
                    (query.EvidenceStatus is not null && edge.Relationship?.Evidence.EvidenceStatus != query.EvidenceStatus) ||
                    (query.CrossCountryOnly && !edge.CrossCountry)) continue;

                steps.TryAdd(edge.Id, new(depth + 1, edge));
                var next = outgoing ? edge.To.Reference : edge.From.Reference;
                if (depth + 1 < query.Depth && discovered.Add(next)) pending.Enqueue((next, depth + 1));
            }
        }
    }

    private static bool ContainsCycle(IEnumerable<HistoricalGraphStep> steps)
    {
        var edges = steps.Select(step => step.Edge).ToLookup(edge => edge.From.Reference);
        var incoming = new Dictionary<HistoricalNodeRef, int>();
        foreach (var group in edges)
        {
            incoming.TryAdd(group.Key, 0);
            foreach (var edge in group)
                incoming[edge.To.Reference] = incoming.GetValueOrDefault(edge.To.Reference) + 1;
        }

        var ready = new Queue<HistoricalNodeRef>(incoming.Where(pair => pair.Value == 0).Select(pair => pair.Key));
        var removed = 0;
        while (ready.TryDequeue(out var node))
        {
            removed++;
            foreach (var edge in edges[node])
                if (--incoming[edge.To.Reference] == 0) ready.Enqueue(edge.To.Reference);
        }
        return removed != incoming.Count;
    }
}
