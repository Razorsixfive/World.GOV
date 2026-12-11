using System.Text.Json;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using World.GOV.Core;

namespace World.GOV.Web.Services;

public enum HistoricalGraphAvailability { Available, Unavailable, UnknownNode, UnknownPage }

public sealed partial class PortalDataService
{
    public bool HasHistoricalGraph => Manifest?.Datasets.Any(IsGraphDataset) == true;

    public async Task<(HistoricalGraphAvailability Availability, HistoricalGraphResult? Result)> GetHistoricalGraphAsync(
        HistoricalGraphQuery query, CancellationToken token)
    {
        if (!query.IsValid) throw new ArgumentException("Invalid historical graph query.", nameof(query));
        using var request = CancellationTokenSource.CreateLinkedTokenSource(token, PublicationLifetime);
        token = request.Token;
        token.ThrowIfCancellationRequested();
        var indexPaths = Manifest?.Datasets.Where(IsGraphDataset).ToArray() ?? [];
        if (indexPaths.Length == 0) return (HistoricalGraphAvailability.Unavailable, null);
        if (indexPaths.Length != 1 || !PublishedHistoricalGraph.IsIndexPath(indexPaths[0]) || Manifest?.PublicationId is null)
            throw new InvalidDataException("Invalid graph dataset in the publication manifest.");

        var indexPath = indexPaths[0];
        var directory = indexPath[..indexPath.LastIndexOf('/')];
        var index = await ReadBoundedAsync<PublishedHistoricalGraph>(indexPath, PublishedHistoricalGraph.IndexMaxBytes,
            item => item.SchemaVersion == 1 && item.Buckets.Count <= 256 &&
                item.Buckets.All(bucket => bucket is not null && PublishedHistoricalGraph.IsBucket(bucket)) &&
                item.Buckets.Distinct(StringComparer.Ordinal).Count() == item.Buckets.Count, token);
        var bucket = PublishedHistoricalGraph.Bucket(query.Root);
        if (!index.Buckets.Contains(bucket, StringComparer.Ordinal)) return (HistoricalGraphAvailability.UnknownNode, null);

        var members = await ReadBoundedAsync<HistoricalGraphMember[]>($"{directory}/{PublishedHistoricalGraph.BucketPath(bucket)}",
            PublishedHistoricalGraph.BucketMaxBytes, items => items.Length > 0 &&
                items.All(item => item is not null && ValidGraphNode(item.Node) &&
                    item.Pages >= (item.Node.EntityEvidence is null ? 0 : 1) && item.Pages <= PublishedHistoricalAdjacency.MaxPage &&
                    PublishedHistoricalGraph.Bucket(item.Node.Reference) == bucket) &&
                items.Select(item => item.Node.Reference).Distinct().Count() == items.Length, token);
        var entry = members.FirstOrDefault(item => item.Node.Reference == query.Root);
        if (entry is null) return (HistoricalGraphAvailability.UnknownNode, null);
        if (query.Page > Math.Max(entry.Pages, 1)) return (HistoricalGraphAvailability.UnknownPage, null);

        var result = await HistoricalGraph.TraverseAsync(query, ReadAdjacencyAsync, token);
        return (HistoricalGraphAvailability.Available, result);

        Task<PublishedHistoricalAdjacency?> ReadAdjacencyAsync(HistoricalNodeRef node, int page, CancellationToken cancellation)
        {
            if (node == query.Root && entry.Pages == 0)
                return Task.FromResult<PublishedHistoricalAdjacency?>(new(1, 1, entry.Node, [], [], 0, 0, []));
            return ReadPublishedAdjacencyAsync(node, page, cancellation);
        }

        async Task<PublishedHistoricalAdjacency?> ReadPublishedAdjacencyAsync(HistoricalNodeRef node, int page, CancellationToken cancellation)
        {
            var value = await ReadBoundedAsync<PublishedHistoricalAdjacency>(
                $"{directory}/{PublishedHistoricalAdjacency.Path(node, page)}", PublishedHistoricalAdjacency.MaxBytes,
                item => ValidAdjacency(item, node, page), cancellation);
            if (node == query.Root && entry.Pages != Math.Max(value.Node.EntityEvidence is null ? 0 : 1,
                PublishedHistoricalAdjacency.PageCount(Math.Max(value.OutgoingCount, value.IncomingCount))))
                throw new InvalidDataException("Historical graph membership and adjacency disagree.");
            return value;
        }
    }

    private static bool IsGraphDataset(string? path) => path == PublishedHistoricalGraph.Directory ||
        path?.StartsWith(PublishedHistoricalGraph.Directory + "/", StringComparison.Ordinal) == true;

    private Task<T> ReadBoundedAsync<T>(string dataset, int byteLimit, Func<T, bool> valid, CancellationToken token) where T : class
    {
        var path = Versioned("data/" + dataset);
        return _requests.ReadAsync(path, async cancellation =>
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            if (OperatingSystem.IsBrowser()) request.SetBrowserResponseStreamingEnabled(true);
            using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellation);
            response.EnsureSuccessStatusCode();
            if (response.Content.Headers.ContentLength > byteLimit)
                throw new InvalidDataException("Published data exceeds its transfer budget.");
            await using var stream = await response.Content.ReadAsStreamAsync(cancellation);
            using var buffer = new MemoryStream();
            var block = new byte[16 * 1024];
            int count;
            while ((count = await stream.ReadAsync(block.AsMemory(0, Math.Min(block.Length, byteLimit + 1 - (int)buffer.Length)),
                cancellation)) != 0)
            {
                if (buffer.Length + count > byteLimit)
                    throw new InvalidDataException("Published data exceeds its transfer budget.");
                buffer.Write(block, 0, count);
            }
            cancellation.ThrowIfCancellationRequested();
            var value = JsonSerializer.Deserialize<T>(buffer.GetBuffer().AsSpan(0, (int)buffer.Length), CatalogJsonOptions);
            if (value is null || !valid(value)) throw new JsonException($"Invalid published data: {dataset}.");
            return value;
        }, token);
    }

    private static bool ValidGraphNode(HistoricalGraphNode? node) =>
        node?.Reference?.IsValid == true && !string.IsNullOrWhiteSpace(node.Name) &&
        node.Countries.Count > 0 && node.Countries.All(SafeCountryId) &&
        (node.EntityEvidence is null || ValidGraphEvidence(node.EntityEvidence) && !string.IsNullOrWhiteSpace(node.Origin));

    private static bool ValidGraphEvidence(HistoricalContext evidence) =>
        HistoricalGraphQuery.EvidenceStatuses.Contains(evidence.EvidenceStatus, StringComparer.Ordinal) &&
        !string.IsNullOrWhiteSpace(evidence.Summary) &&
        (evidence.EvidenceStatus == "Documented" || !string.IsNullOrWhiteSpace(evidence.Uncertainty)) &&
        evidence.Sources.Count >= (evidence.EvidenceStatus == "Disputed" ? 2 : 1) &&
        evidence.Sources.All(id => !string.IsNullOrWhiteSpace(id)) &&
        evidence.Sources.Distinct(StringComparer.Ordinal).Count() == evidence.Sources.Count;

    private static bool ValidAdjacency(PublishedHistoricalAdjacency data, HistoricalNodeRef node, int page)
    {
        if (data.SchemaVersion != 1 || data.Page != page || !ValidGraphNode(data.Node) || data.Node.Reference != node ||
            data.OutgoingCount < 0 || data.IncomingCount < 0 ||
            !data.Sources.All(item => item is not null && !string.IsNullOrWhiteSpace(item.Id) && IsSourceUrl(item.Url)) ||
            !UniqueSources(data.Sources.Select(item => item.Id), data.Sources.Count))
            return false;

        var sources = data.Sources.Select(item => item.Id).ToHashSet(StringComparer.Ordinal);
        var offset = (page - 1) * PublishedHistoricalAdjacency.DirectionLimit;
        return (data.Node.EntityEvidence?.Sources.All(sources.Contains) ?? true) &&
            ValidEdges(data.Outgoing, data.OutgoingCount, outgoing: true) &&
            ValidEdges(data.Incoming, data.IncomingCount, outgoing: false);

        bool ValidEdges(IReadOnlyList<HistoricalGraphEdge> edges, int total, bool outgoing) =>
            edges.Count == Math.Clamp(total - offset, 0, PublishedHistoricalAdjacency.DirectionLimit) &&
            edges.All(edge => edge is not null && ValidGraphNode(edge.From) && ValidGraphNode(edge.To) &&
                !string.IsNullOrWhiteSpace(edge.Id) && !string.IsNullOrWhiteSpace(edge.Type) && !string.IsNullOrWhiteSpace(edge.Origin) &&
                (outgoing ? edge.From : edge.To).Reference == node &&
                (edge.Relationship is { } relationship
                    ? relationship.Id == edge.Id && relationship.From == edge.From.Reference && relationship.To == edge.To.Reference &&
                        relationship.Type == edge.Type && ValidGraphEvidence(relationship.Evidence) &&
                        HistoricalRelationship.ValidSemantics(edge.Type, relationship.Basis, relationship.Evidence.EvidenceStatus) &&
                        relationship.HasValidVirtualOperation() &&
                        HistoricalTime.IsValid(relationship.Period) && relationship.Evidence.Sources.All(sources.Contains) &&
                        !string.IsNullOrWhiteSpace(relationship.Attribution) && !string.IsNullOrWhiteSpace(relationship.ReviewReference)
                    : !string.IsNullOrWhiteSpace(edge.LegacyLabel))) &&
            edges.Select(edge => edge.Id).Distinct(StringComparer.Ordinal).Count() == edges.Count;
    }
}
