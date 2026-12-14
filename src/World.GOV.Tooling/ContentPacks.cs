namespace World.GOV.Tooling;

public sealed record PackStatus(string Status, string? Sha256, PackManifest? Manifest);

/// <summary>One private, offline installation. No ambient selection or repository execution.</summary>
public static class ContentPacks
{
    private const string Lock = "pack.lock";
    private const string Descriptor = "pack.json";
    private const string Data = "data";

    internal sealed record Candidate(byte[] Bytes, PackManifest Manifest, Dictionary<string, byte[]> Files, ContentCatalog Catalog);

    internal static Candidate Read(string engine, string source, string descriptor, string? pin, CancellationToken token, bool installed, CatalogReadSnapshot? reads = null)
    {
        token.ThrowIfCancellationRequested();
        var path = Path.GetFullPath(descriptor);
        if (Path.GetFileName(path).Length == 0) throw new InvalidDataException("Expected a descriptor file.");
        var scope = new CatalogReadScope(Path.GetDirectoryName(path)!, token);
        if (!scope.FileExists(path)) throw new InvalidDataException("Missing pack descriptor.");
        EditorialSelection.RequireSingleFile(path);
        if (new FileInfo(path).Length > 16384) throw new InvalidDataException("Descriptor exceeds 16 KiB.");
        var bytes = scope.ReadBytes(path);
        if (bytes.Length > 16384 || pin is not null && PackManifest.Hash(bytes) != pin)
            throw new InvalidDataException("Descriptor differs from the selected SHA-256 pin.");
        var manifest = PackManifest.Read(bytes);
        var files = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        var selection = EditorialSelection.Open(engine, source, manifest.SelectionPin(), token, files, installed, reads);
        manifest.Verify(files);
        if (installed && manifest.Commit is null && files.Count != manifest.Files.Count)
            throw new InvalidDataException("Unexpected cached metadata.");
        var catalog = ContentCatalog.ValidateSelection(selection);
        var independent = catalog.Incidents.Any(i => i.SchemaVersion == 2 &&
            i.SourcePath?.StartsWith("countries/germany/", StringComparison.Ordinal) == true);
        if (independent != (manifest.RecordSchemas == PackManifest.Independent))
            throw new InvalidDataException("Independent DE incidents require the explicit incident 2 map and both interpretation kinds.");
        token.ThrowIfCancellationRequested();
        catalog.Profile = "pack";
        catalog.SelectionDigest = PackManifest.Hash(bytes);
        catalog.ExternalVersion = manifest.Version;
        catalog.SelectedPacks = [manifest.Id + "@" + manifest.Version];
        return new(bytes, manifest, files, catalog);
    }

    public static PackStatus Inspect(string engine, string source, string descriptor, string? pin = null, CancellationToken token = default)
    {
        var candidate = Read(engine, source, descriptor, pin, token, false);
        return new("authored", PackManifest.Hash(candidate.Bytes), candidate.Manifest);
    }

    public static PackStatus Install(string engine, string store, string source, string descriptor, string pin,
        CancellationToken token = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(pin);
        var target = Path.TrimEndingDirectorySeparator(Path.GetFullPath(store));
        if (Overlaps(target, Path.TrimEndingDirectorySeparator(Path.GetFullPath(source))) || EditorialSelection.Contains(target, Path.GetFullPath(descriptor)))
            throw new InvalidDataException("Pack storage must be separate from authored inputs.");
        using var guard = Enter(engine, store, token, out var root);
        if (Current(root) is not null) throw new InvalidDataException("Slot occupied. Use a fresh private store.");
        var candidate = Read(engine, source, descriptor, pin, token, false);
        var stage = Path.Combine(root, "pending-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stage);
        try
        {
            Write(Descriptor, candidate.Bytes);
            foreach (var (key, bytes) in candidate.Files)
                if (candidate.Manifest.Commit is not null || candidate.Manifest.Files.ContainsKey(key))
                    Write(Path.Combine(Data, key), bytes);
            Check(engine, stage, pin, token);
            token.ThrowIfCancellationRequested();
            Directory.Move(stage, Path.Combine(root, "disabled-" + pin));
            return new("disabled", pin, candidate.Manifest);
        }
        finally
        {
            if (Directory.Exists(stage)) Directory.Delete(stage, recursive: true);
        }

        void Write(string name, byte[] bytes)
        {
            token.ThrowIfCancellationRequested();
            var path = Path.Combine(stage, name);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            stream.Write(bytes);
            stream.Flush(flushToDisk: true);
        }
    }

    public static PackStatus Status(string engine, string store, CancellationToken token = default) =>
        Access(engine, store, null, null, token).Status;

    public static PackStatus SetEnabled(string engine, string store, string pin, bool enabled, CancellationToken token = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(pin);
        return Access(engine, store, pin, enabled, token).Status;
    }

    public static ContentCatalog Load(string engine, string store, string pin, CancellationToken token = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(pin);
        var result = Access(engine, store, pin, null, token);
        return result.Status.Status == "enabled" ? result.Catalog! :
            throw new InvalidDataException("Enable the selected pack before use.");
    }

    private static (PackStatus Status, ContentCatalog? Catalog) Access(string engine, string store, string? pin,
        bool? enable, CancellationToken token)
    {
        using var guard = Enter(engine, store, token, out var root);
        var path = Current(root);
        if (path is null && pin is null) return (new("empty", null, null), null);
        var parts = Path.GetFileName(path)?.Split('-');
        if (parts is null || pin is not null && parts[1] != pin)
            throw new InvalidDataException("No installation matches that descriptor pin.");
        pin = parts[1];
        var state = parts[0];
        var candidate = enable == false ? null : Check(engine, path!, pin, token);
        if (enable.HasValue)
        {
            var next = enable.Value ? "enabled" : "disabled";
            token.ThrowIfCancellationRequested();
            if (state != next) Directory.Move(path!, Path.Combine(root, next + "-" + pin));
            state = next;
        }
        return (new(state, pin, candidate?.Manifest), candidate?.Catalog);
    }

    private static Candidate Check(string engine, string folder, string pin, CancellationToken token)
    {
        if (!Directory.EnumerateFileSystemEntries(folder).Select(Path.GetFileName).Take(3).Order(StringComparer.Ordinal)
                .SequenceEqual([Data, Descriptor]))
            throw new InvalidDataException("Unexpected installed inventory.");
        return Read(engine, Path.Combine(folder, Data), Path.Combine(folder, Descriptor), pin, token, true);
    }

    private static string? Current(string root)
    {
        var entries = Directory.EnumerateFileSystemEntries(root).Where(p => Path.GetFileName(p) != Lock).Take(2).ToArray();
        if (entries.Length == 0) return null;
        var parts = Path.GetFileName(entries[0]).Split('-');
        if (entries.Length != 1 || parts is not ["disabled" or "enabled", { Length: 64 }] ||
            !parts[1].All(char.IsAsciiHexDigitLower) || !new CatalogReadScope(root).DirectoryExists(entries[0]))
            throw new InvalidDataException("Unexpected or interrupted installation. Preserve it and use a fresh store.");
        return entries[0];
    }

    private static bool Overlaps(string a, string b) => EditorialSelection.Contains(a, b) || EditorialSelection.Contains(b, a);

    internal static FileStream Enter(string engine, string store, CancellationToken token, out string root)
    {
        token.ThrowIfCancellationRequested();
        var scope = new CatalogReadScope(store, token);
        root = scope.Root;
        var name = Path.GetFileName(root);
        if (!name.StartsWith("worldgov-packs-", StringComparison.Ordinal) || name.Length > 80 ||
            name.EndsWith('.') || name.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('-' or '.')) ||
            Path.GetDirectoryName(root) != Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.GetTempPath())) ||
            Overlaps(root, Path.TrimEndingDirectorySeparator(Path.GetFullPath(engine))))
            throw new InvalidDataException("Use a private worldgov-packs-NAME directory directly under the system temporary directory.");
        var path = Path.Combine(root, Lock);
        if (!scope.FileExists(path))
        {
            if (Directory.EnumerateFileSystemEntries(root).Any()) throw new InvalidDataException("Expected an empty private store.");
            return File.Open(path, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None);
        }
        EditorialSelection.RequireSingleFile(path);
        if (new FileInfo(path).Length != 0) throw new InvalidDataException("Invalid pack lock.");
        return File.Open(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    }
}
