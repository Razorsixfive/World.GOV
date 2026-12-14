using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using World.GOV.Tooling;

namespace World.GOV.Mcp;

internal sealed record DraftVersion(string DraftId, int Version);
internal sealed record StagedDraft(string DraftId, int Version, DraftTarget Target, DateTimeOffset CreatedUtc,
    DateTimeOffset UpdatedUtc, JsonElement Record)
{
    [JsonIgnore]
    public object Summary => new { DraftId, Version, Target, CreatedUtc, UpdatedUtc, status = "unreviewed", origin = "localMcp" };
}

internal sealed partial class DraftStorage
{
    internal const int MaxRecordBytes = 8 * 1024;
    internal const int MaxBatchRecords = 16;
    internal const int MaxBatchBytes = 48 * 1024;
    internal const string IdPattern = "^DRF-[0-9a-f]{32}$";
    private const int MaxDrafts = 128;
    private const int MaxFileBytes = MaxRecordBytes + 4096;
    private const string LockFile = "stage.lock";
    private const string PendingFile = "draft.pending";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static readonly StringComparison PathComparison = OperatingSystem.IsWindows()
        ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    private readonly string _root;
    private readonly string _workspace;
    private readonly string _marker;

    public DraftStorage(string workspace, string root, IEnumerable<string> protectedRoots, bool profiled)
    {
        if (!Path.IsPathFullyQualified(root) || OperatingSystem.IsWindows() &&
            (Path.GetPathRoot(root) is not { Length: 3 } ||
                root[3..].Replace('\\', '/').Split('/').Any(segment =>
                    segment.Contains(':') || segment.Contains('~') || segment.EndsWith(' ') || segment.EndsWith('.'))))
            throw new CatalogReadException("Use an absolute local staging directory with ordinary path components.");
        _workspace = workspace;
        _root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
        foreach (var path in protectedRoots)
        {
            var other = new CatalogReadScope(path).Root;
            if (Contains(other, _root) || Contains(_root, other)) throw Unavailable();
        }
        var binding = OperatingSystem.IsWindows() ? workspace.ToUpperInvariant() : workspace;
        if (profiled) binding += "\0profile-v1";
        _marker = $"worldgov-drafts-v1-{Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(binding)))}";
        Access((scope, files) =>
        {
            if (!scope.FileExists(Path.Combine(_root, _marker)))
            {
                if (files.Length != 0 || scope.FileExists(Path.Combine(_root, PendingFile)))
                    throw Unavailable();
                using var marker = File.Open(Path.Combine(_root, _marker), FileMode.CreateNew, FileAccess.Write, FileShare.None);
                marker.Flush(flushToDisk: true);
            }
            return true;
        }, default, initialize: true);
    }

    public StagedDraft Create(DraftTarget target, JsonElement record, CancellationToken token) =>
        Access((scope, files) =>
        {
            if (files.Length >= MaxDrafts)
                throw new ToolInputException("staging_limit", "This staging directory holds at most 128 drafts. Discard a draft before adding another.");
            var now = DateTimeOffset.UtcNow;
            var draft = new StagedDraft($"DRF-{Guid.NewGuid():N}", 1, target, now, now, record);
            Write(scope, draft, replace: false);
            return draft;
        }, token, mutation: true);

    public StagedDraft Update(DraftVersion version, JsonElement record, Action<DraftTarget> check, CancellationToken token) =>
        Access((scope, _) =>
        {
            var draft = Current(scope, version);
            check(draft.Target);
            if (draft.Version == int.MaxValue)
                throw new ToolInputException("staging_limit", "The draft reached its version limit. Create another draft.");
            draft = draft with { Version = draft.Version + 1, UpdatedUtc = DateTimeOffset.UtcNow, Record = record };
            Write(scope, draft, replace: true);
            return draft;
        }, token, mutation: true);

    public void Discard(DraftVersion version, CancellationToken token) =>
        Access((scope, _) =>
        {
            var draft = Current(scope, version);
            scope.CancellationToken.ThrowIfCancellationRequested();
            File.Delete(DraftPath(draft.DraftId));
            return true;
        }, token, mutation: true);

    public StagedDraft Get(string id, CancellationToken token) => Access((scope, _) => Read(scope, id), token);

    public StagedDraft[] List(int offset, int count, CancellationToken token) =>
        Access((scope, files) => files.Skip(offset).Take(count).Select(id => Read(scope, id)).ToArray(), token);

    public StagedDraft[] Batch(IReadOnlyList<DraftVersion> versions, CancellationToken token) =>
        Access((scope, _) =>
        {
            var drafts = versions.Select(version => Current(scope, version)).ToArray();
            if (drafts.Sum(draft => RecordSize(draft.Record)) > MaxBatchBytes)
                throw new ToolInputException("batch_limit", "The batch exceeds 48 KiB of staged records. Select fewer draft versions.");
            return drafts;
        }, token);

    private static void CheckRecord(JsonElement record)
    {
        if (record.ValueKind != JsonValueKind.Object)
            throw new ToolInputException("invalid_argument", "record must be a JSON object.");
        if (Encoding.UTF8.GetByteCount(record.GetRawText()) > MaxRecordBytes || RecordSize(record) > MaxRecordBytes)
            throw new ToolInputException("record_limit", "A draft record may occupy at most 8 KiB of JSON.");
        CheckKeys(record);

        static void CheckKeys(JsonElement value)
        {
            if (value.ValueKind == JsonValueKind.Object)
            {
                var names = new HashSet<string>(StringComparer.Ordinal);
                foreach (var property in value.EnumerateObject())
                {
                    if (!names.Add(property.Name))
                        throw new ToolInputException("invalid_argument", "Draft record JSON must have unique property names.");
                    CheckKeys(property.Value);
                }
            }
            if (value.ValueKind == JsonValueKind.Array)
                foreach (var item in value.EnumerateArray()) CheckKeys(item);
        }
    }

    private static int RecordSize(JsonElement record) => JsonSerializer.SerializeToUtf8Bytes(record, Json).Length;

    private T Access<T>(Func<CatalogReadScope, string[], T> action, CancellationToken token, bool mutation = false,
        bool initialize = false)
    {
        try
        {
            var scope = CheckRoot(token);
            var lockPath = Path.Combine(_root, LockFile);
            var markerPath = Path.Combine(_root, _marker);
            if (!scope.FileExists(lockPath))
            {
                if (!initialize || Directory.EnumerateFileSystemEntries(_root).Any())
                    throw Unavailable();
                try { using var created = File.Open(lockPath, FileMode.CreateNew, FileAccess.Write, FileShare.None); }
                catch (IOException) when (scope.FileExists(lockPath)) { /* Another initializer created the lock. */ }
            }
            using var handle = Lock(lockPath);
            var hasMarker = scope.FileExists(markerPath);
            if (!hasMarker && !initialize) throw Unavailable();
            var entries = Directory.EnumerateFileSystemEntries(_root).Take(MaxDrafts + 4).ToArray();
            if (entries.Length > MaxDrafts + 3) throw Unavailable();
            var ids = new List<string>();
            foreach (var path in entries)
            {
                if (!scope.FileExists(path)) throw Unavailable();
                var name = Path.GetFileName(path);
                if (name != LockFile && (OperatingSystem.IsWindows() || OperatingSystem.IsLinux()))
                    scope.RequirePrivateFile(path);
                if (name == PendingFile)
                {
                    if (new FileInfo(path).Length > MaxFileBytes) throw Unavailable();
                    if (mutation && hasMarker) File.Delete(path);
                    continue;
                }
                if (name is LockFile || name == _marker)
                {
                    if (new FileInfo(path).Length != 0) throw Unavailable();
                    continue;
                }
                if (!name.EndsWith(".json", StringComparison.Ordinal) || !DraftId().IsMatch(name[..^5]) ||
                    new FileInfo(path).Length > MaxFileBytes)
                    throw Unavailable();
                ids.Add(name[..^5]);
            }
            if (ids.Count > MaxDrafts) throw Unavailable();
            return action(scope, ids.Order(StringComparer.Ordinal).ToArray());
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or CatalogReadException or JsonException or InvalidDataException)
        {
            throw Unavailable();
        }
    }

    private CatalogReadScope CheckRoot(CancellationToken token)
    {
        var scope = new CatalogReadScope(_root, token);
        if (Contains(_workspace, _root) || Contains(_root, _workspace))
            throw Unavailable();
        for (DirectoryInfo? directory = new(_root); directory is not null; directory = directory.Parent)
        {
            token.ThrowIfCancellationRequested();
            if (directory.Name.StartsWith("worldgov-packs-", StringComparison.OrdinalIgnoreCase) ||
                new[] { "World.GOV", "World.GOV.Content", "World.GOV.Experiments", "government-state", "publish-data", "rehearsal" }
                    .Contains(directory.Name, StringComparer.OrdinalIgnoreCase) ||
                new[] { ".git", "World.GOV.sln", "countries", "_framework", ".nojekyll", "state.json", "manifest.json",
                    "pack.lock", "pack.json", "content.lock.json", "preview.json" }
                .Any(name => Exists(Path.Combine(directory.FullName, name))) ||
                Exists(Path.Combine(directory.FullName, "HEAD")) &&
                Exists(Path.Combine(directory.FullName, "objects")) &&
                Exists(Path.Combine(directory.FullName, "refs")))
                throw Unavailable();
        }
        return scope;

        static bool Exists(string path)
        {
            try { _ = File.GetAttributes(path); return true; }
            catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException) { return false; }
        }
    }

    private static bool Contains(string parent, string path) => path.Equals(parent, PathComparison) ||
        path.StartsWith(Path.EndsInDirectorySeparator(parent) ? parent : parent + Path.DirectorySeparatorChar, PathComparison);

    private static FileStream Lock(string path)
    {
        try { return File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None); }
        catch (IOException) { throw new ToolInputException("staging_busy", "The staging directory is busy. Retry the request."); }
    }

    private string DraftPath(string id) => DraftId().IsMatch(id)
        ? Path.Combine(_root, $"{id}.json")
        : throw new ToolInputException("invalid_argument", "Use a server-generated draft ID.");

    private StagedDraft Read(CatalogReadScope scope, string id)
    {
        var path = DraftPath(id);
        if (!scope.FileExists(path))
            throw new ToolInputException("draft_not_found", "The requested draft was not found.");
        var draft = JsonSerializer.Deserialize<StagedDraft>(scope.ReadText(path), Json);
        if (draft is null || draft.DraftId != id || draft.Version < 1 || draft.Target is null ||
            draft.Record.ValueKind != JsonValueKind.Object)
            throw Unavailable();
        return draft;
    }

    private StagedDraft Current(CatalogReadScope scope, DraftVersion expected)
    {
        var draft = Read(scope, expected.DraftId);
        if (draft.Version != expected.Version)
            throw new ToolInputException("draft_conflict", "The draft version changed. Read the current draft and reselect its version.");
        return draft;
    }

    private void Write(CatalogReadScope scope, StagedDraft draft, bool replace)
    {
        CheckRecord(draft.Record);
        var path = DraftPath(draft.DraftId);
        var pending = Path.Combine(_root, PendingFile);
        if (scope.FileExists(path) != replace || scope.FileExists(pending)) throw Unavailable();
        var bytes = JsonSerializer.SerializeToUtf8Bytes(draft, Json);
        if (bytes.Length > MaxFileBytes) throw Unavailable();
        using (var stream = File.Open(pending, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            stream.Write(bytes);
            stream.Flush(flushToDisk: true);
        }
        scope.CancellationToken.ThrowIfCancellationRequested();
        File.Move(pending, path, overwrite: replace);
    }

    private static ToolInputException Unavailable() =>
        new("staging_unavailable", "Use the dedicated staging directory initialized for this workspace. Check its location, contents and permissions.");

    [GeneratedRegex(IdPattern, RegexOptions.CultureInvariant)]
    private static partial Regex DraftId();
}
