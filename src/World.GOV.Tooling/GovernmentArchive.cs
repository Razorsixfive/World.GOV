using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public sealed record ArchivePart(string Path, string Sha256, int Bytes);
public sealed record ArchivedCase(string Id, string Partition, bool Archived);
public sealed record GovernmentArchiveIndex(int SchemaVersion, string Repository, long Revision,
    int ActiveRetentionDays, GovernmentState Metadata, IReadOnlyList<ArchivedCase> Cases, IReadOnlyList<ArchivePart> Parts);
public sealed record GovernmentArchivePackage(string Index, IReadOnlyDictionary<string, string> Files);

/// <summary>Storage v2; domain records remain v1. Immutable checked partitions and one atomic index commit.
/// Archival changes storage temperature, never deletes history, deduplication IDs or publication receipts.</summary>
public static class GovernmentArchive
{
    public const int MaximumFileBytes = 900_000;
    public const int MaximumExpandedPartBytes = 8_000_000;
    public const int MaximumParts = 8;
    private static readonly JsonSerializerOptions Compact = new(GovernmentCatalog.JsonOptions) { WriteIndented = false };
    private sealed record Partition(string Key, GovernmentState State);

    public static GovernmentArchivePackage Pack(GovernmentState state, GovernmentCatalog catalog)
    {
        GovernmentStateStore.Validate(state, catalog);
        var reference = state.LastRunAt ?? state.Cases.Select(x => x.CreatedAt).DefaultIfEmpty(DateTimeOffset.MinValue).Max();
        var pendingCases = state.Pending.Select(x => x.CaseId).Concat(state.Outbox.Where(x => x.Status == "Pending")
            .Select(x => state.Reports.Single(r => r.Id == x.ReportId).CaseId)).ToHashSet(StringComparer.Ordinal);
        var latestAudit = state.Audit.GroupBy(x => x.Event.CaseId, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Max(x => x.Event.At), StringComparer.Ordinal);
        var cases = state.Cases.OrderBy(x => x.Id, StringComparer.Ordinal).Select(item =>
        {
            var latest = latestAudit.TryGetValue(item.Id, out var at) && at > item.CreatedAt ? at : item.CreatedAt;
            var archived = !pendingCases.Contains(item.Id) && (reference - latest).TotalDays >= catalog.Configuration.ActiveRetentionDays;
            var bucket = SHA256.HashData(Encoding.UTF8.GetBytes(item.Id))[0] % 4;
            return new ArchivedCase(item.Id, (archived ? "archive-" : "current-") + bucket, archived);
        }).ToArray();
        var files = new SortedDictionary<string, string>(StringComparer.Ordinal);
        var parts = new List<ArchivePart>();
        var assignedEvents = new HashSet<string>(StringComparer.Ordinal);
        foreach (var group in cases.GroupBy(x => x.Partition).OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            var ids = group.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
            var reports = state.Reports.Where(x => ids.Contains(x.CaseId)).OrderBy(x => x.Id, StringComparer.Ordinal).ToList();
            var reportIds = reports.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
            var audit = state.Audit.Where(x => ids.Contains(x.Event.CaseId)).OrderBy(x => x.Id, StringComparer.Ordinal).ToList();
            var eventIds = audit.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
            assignedEvents.UnionWith(eventIds);
            var partition = new Partition(group.Key, new()
            {
                Cases = state.Cases.Where(x => ids.Contains(x.Id)).OrderBy(x => x.Id, StringComparer.Ordinal).ToList(),
                Reports = reports, Audit = audit,
                Observations = state.Observations.Where(x => ids.Contains(x.CaseId)).OrderBy(x => x.Id, StringComparer.Ordinal).ToList(),
                Outbox = state.Outbox.Where(x => reportIds.Contains(x.ReportId)).OrderBy(x => x.Id, StringComparer.Ordinal).ToList(),
                ProcessedEvents = state.ProcessedEvents.Where(eventIds.Contains).Order(StringComparer.Ordinal).ToList()
            });
            var bytes = JsonSerializer.SerializeToUtf8Bytes(partition, Compact);
            if (bytes.Length > MaximumExpandedPartBytes) throw new InvalidOperationException("Archive partition exceeds its expanded size budget; retain the previous snapshot.");
            using var buffer = new MemoryStream();
            using (var gzip = new GZipStream(buffer, CompressionLevel.SmallestSize, leaveOpen: true)) gzip.Write(bytes);
            var content = Convert.ToBase64String(buffer.ToArray());
            if (content.Length > MaximumFileBytes) throw new InvalidOperationException("Archive partition exceeds its compressed size budget.");
            var hash = Hash(content);
            var path = $"objects/{hash}.gz.b64";
            files.Add(path, content);
            parts.Add(new(path, hash, content.Length));
        }
        var metadata = state with { Cases = [], Reports = [], Audit = [], Observations = [], Outbox = [],
            ProcessedEvents = state.ProcessedEvents.Where(x => !assignedEvents.Contains(x)).Order(StringComparer.Ordinal).ToList() };
        var index = new GovernmentArchiveIndex(2, catalog.Configuration.Repository, state.Revision,
            catalog.Configuration.ActiveRetentionDays, metadata, cases, parts);
        var json = JsonSerializer.Serialize(index, GovernmentCatalog.JsonOptions);
        if (Encoding.UTF8.GetByteCount(json) > MaximumFileBytes) throw new InvalidOperationException("Archive index exceeds its size budget.");
        return new(json, files);
    }

    public static GovernmentArchiveIndex ReadIndex(string json, GovernmentCatalog catalog)
    {
        if (Encoding.UTF8.GetByteCount(json) > MaximumFileBytes) throw new InvalidDataException("Archive index is too large.");
        GovernmentArchiveIndex index;
        try { index = new ContentSchema(Path.Combine(catalog.RepositoryRoot, "schemas/government-archive-v2.schema.json")).ReadJson<GovernmentArchiveIndex>(json, GovernmentCatalog.JsonOptions); }
        catch (JsonException ex) { throw new InvalidDataException("Invalid archive schema.", ex); }
        if (index.SchemaVersion != 2 || index.Repository != catalog.Configuration.Repository || index.Revision < 0 ||
            index.Metadata is null || index.Metadata.Revision != index.Revision || index.Parts is null || index.Cases is null ||
            index.ActiveRetentionDays is < 1 or > 3650 || index.Parts.Count > MaximumParts ||
            index.Parts.Any(p => p is null || !Regex.IsMatch(p.Sha256, "^[a-f0-9]{64}$") || p.Path != $"objects/{p.Sha256}.gz.b64" || p.Bytes is < 1 or > MaximumFileBytes) ||
            index.Parts.Select(x => x.Path).Distinct().Count() != index.Parts.Count ||
            index.Cases.Any(c => c is null || !Regex.IsMatch(c.Id, "^[A-Z][A-Z0-9-]{1,79}$") || !Regex.IsMatch(c.Partition, "^(current|archive)-[0-3]$") || c.Archived != c.Partition.StartsWith("archive-", StringComparison.Ordinal)) ||
            index.Cases.Select(c => c.Id).Distinct().Count() != index.Cases.Count ||
            index.Metadata.Cases.Count + index.Metadata.Audit.Count + index.Metadata.Reports.Count + index.Metadata.Outbox.Count + index.Metadata.Observations.Count != 0)
            throw new InvalidDataException("Invalid archive version, repository, index or partition descriptor.");
        return index;
    }

    public static GovernmentState Unpack(string json, Func<string, string> read, GovernmentCatalog catalog, string schemaPath)
    {
        var index = ReadIndex(json, catalog);
        var state = index.Metadata;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var part in index.Parts)
        {
            var content = read(part.Path);
            if (content.Length != part.Bytes || Hash(content) != part.Sha256) throw new InvalidDataException("Archive checksum mismatch.");
            using var compressed = new MemoryStream(Convert.FromBase64String(content));
            using var gzip = new GZipStream(compressed, CompressionMode.Decompress);
            using var expanded = new MemoryStream();
            var buffer = new byte[8192];
            int count;
            while ((count = gzip.Read(buffer)) > 0)
            {
                if (expanded.Length + count > MaximumExpandedPartBytes) throw new InvalidDataException("Archive expansion limit exceeded.");
                expanded.Write(buffer, 0, count);
            }
            var partition = JsonSerializer.Deserialize<Partition>(expanded.ToArray(), Compact) ?? throw new InvalidDataException("Missing archive partition.");
            var clean = partition.State with { Cases = [], Reports = [], Audit = [], Outbox = [], Observations = [], ProcessedEvents = [] };
            if (JsonSerializer.Serialize(clean, Compact) != JsonSerializer.Serialize(new GovernmentState(), Compact))
                throw new InvalidDataException("Archive partition contains misplaced metadata.");
            if (!seen.Add(partition.Key) || !index.Cases.Where(x => x.Partition == partition.Key).Select(x => x.Id).Order(StringComparer.Ordinal)
                    .SequenceEqual(partition.State.Cases.Select(x => x.Id).Order(StringComparer.Ordinal)))
                throw new InvalidDataException("Archive case index mismatch.");
            var caseIds = partition.State.Cases.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
            var reportIds = partition.State.Reports.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
            if (partition.State.Reports.Any(x => !caseIds.Contains(x.CaseId)) || partition.State.Audit.Any(x => !caseIds.Contains(x.Event.CaseId)) ||
                partition.State.Observations.Any(x => !caseIds.Contains(x.CaseId)) || partition.State.Outbox.Any(x => !reportIds.Contains(x.ReportId)))
                throw new InvalidDataException("Archive record belongs to a different partition.");
            state.Cases.AddRange(partition.State.Cases); state.Reports.AddRange(partition.State.Reports);
            state.Audit.AddRange(partition.State.Audit); state.Outbox.AddRange(partition.State.Outbox);
            state.Observations.AddRange(partition.State.Observations); state.ProcessedEvents.AddRange(partition.State.ProcessedEvents);
        }
        if (!seen.SetEquals(index.Cases.Select(x => x.Partition))) throw new InvalidDataException("Missing archive partition.");
        state = state with { Cases = state.Cases.OrderBy(x => x.Id, StringComparer.Ordinal).ToList(),
            Audit = state.Audit.OrderBy(x => x.Event.At).ThenBy(x => x.Id, StringComparer.Ordinal).ToList(),
            Reports = state.Reports.OrderBy(x => x.At).ThenBy(x => x.Id, StringComparer.Ordinal).ToList(),
            Observations = state.Observations.OrderBy(x => x.Id, StringComparer.Ordinal).ToList(),
            Outbox = state.Outbox.OrderBy(x => x.Id, StringComparer.Ordinal).ToList(), ProcessedEvents = state.ProcessedEvents.Order(StringComparer.Ordinal).ToList() };
        new ContentSchema(schemaPath).ReadJson<GovernmentState>(JsonSerializer.Serialize(state, GovernmentCatalog.JsonOptions), GovernmentCatalog.JsonOptions);
        GovernmentStateStore.Validate(state, catalog);
        return state;
    }

    public static string Hash(string content) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(content))).ToLowerInvariant();
}
