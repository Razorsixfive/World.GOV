namespace World.GOV.Tooling;

/// <summary>Limits reads when loading authored content for a local interactive client.</summary>
public sealed class CatalogReadScope
{
    private const int MaxOperations = 65_536;
    private const int MaxFileBytes = 1024 * 1024;
    private const int MaxTotalBytes = 64 * 1024 * 1024;
    private int _operations;
    private long _totalBytes;

    public CatalogReadScope(string root, CancellationToken cancellationToken = default)
    {
        Root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
        if (OperatingSystem.IsWindows() && Path.GetPathRoot(Root) is not { Length: 3 })
            throw new CatalogReadException("Use a local drive path for the workspace.");
        CancellationToken = cancellationToken;
        var ancestors = new Stack<string>();
        for (DirectoryInfo? directory = new(Root); directory is not null; directory = directory.Parent)
            ancestors.Push(directory.FullName);
        foreach (var path in ancestors)
            if (Inspect(path) is not { } attributes || !attributes.HasFlag(FileAttributes.Directory))
                throw new DirectoryNotFoundException("The configured workspace does not exist.");
    }

    public string Root { get; }
    public void RequirePrivateFile(string path)
    {
        if (!FileExists(path)) throw new CatalogReadException("Expected a private regular file.");
        EditorialSelection.RequireSingleFile(path);
    }
    public CancellationToken CancellationToken { get; }
    internal CatalogReadSnapshot? Snapshot { get; init; }

    // A selected country is a closed snapshot. Missing optional files must never
    // fall through to the deselected engine copy.
    internal string[] DraftCountries { get; init; } = [];
    internal int AddedDanishSources { get; init; }
    internal string? SelectedDirectory { get; init; }
    internal IReadOnlyDictionary<string, string>? SelectedFiles { get; init; }

    private bool Selected(string path) => SelectedFiles?.ContainsKey(path) == true ||
        SelectedDirectory is not null && path.StartsWith(SelectedDirectory + Path.DirectorySeparatorChar, StringComparison.Ordinal);

    public bool DirectoryExists(string path)
    {
        var exists = Attributes(path) is { } attributes && attributes.HasFlag(FileAttributes.Directory);
        Snapshot?.Observe(path, CatalogReadKind.Directory, exists.ToString());
        return exists;
    }

    public bool FileExists(string path)
    {
        if (Selected(path)) return SelectedFiles!.ContainsKey(path);
        var exists = Attributes(path) is { } attributes && !attributes.HasFlag(FileAttributes.Directory);
        Snapshot?.Observe(path, CatalogReadKind.File, exists.ToString());
        return exists;
    }

    public IEnumerable<string> Enumerate(string directory, string pattern, bool directories = false)
    {
        if (Snapshot is null) return EnumerateCore(directory, pattern, directories);
        var entries = EnumerateCore(directory, pattern, directories).ToArray();
        Snapshot.Observe(directory, directories ? CatalogReadKind.Directories : CatalogReadKind.Files,
            CatalogReadSnapshot.EntryDigest(entries.Select(path => Path.GetFileName(path))), pattern);
        return entries;
    }

    private IEnumerable<string> EnumerateCore(string directory, string pattern, bool directories)
    {
        if (!DirectoryExists(directory)) yield break;
        if (directories && directory == Path.Combine(Root, "countries") && pattern == "*")
            foreach (var draft in DraftCountries) yield return Path.Combine(directory, draft);
        var entries = directories ? Directory.EnumerateDirectories(directory, pattern) : Directory.EnumerateFiles(directory, pattern);
        foreach (var path in entries)
        {
            CheckBudget();
            yield return path;
        }
    }

    public string ReadText(string path) =>
        ReadTextIfFile(path) ?? throw new FileNotFoundException("Expected an authored workspace file.");

    internal string? ReadTextIfFile(string path)
    {
        if (Selected(path)) return SelectedFiles!.GetValueOrDefault(path);
        if (!FileExists(path)) return null;
        var bytes = ReadBytes(path);
        using var reader = new StreamReader(new MemoryStream(bytes));
        return reader.ReadToEnd();
    }

    internal void RecheckContents(string path)
    {
        if (!FileExists(path)) throw new FileNotFoundException("Expected an authored workspace file.");
        ReadBytes(path);
    }

    internal byte[] ReadBytes(string path)
    {
        var length = new FileInfo(path).Length;
        if (length > MaxFileBytes || _totalBytes + length > MaxTotalBytes)
            throw new CatalogReadException("The authored workspace exceeded its read size budget.");
        // Empty entries need no open, including special files that report zero length.
        if (length == 0)
        {
            Snapshot?.ObserveBytes(path, []);
            return [];
        }
        var bytes = GC.AllocateUninitializedArray<byte>((int)length);
        using var stream = File.OpenRead(path);
        stream.ReadExactly(bytes);
        if (stream.ReadByte() != -1) throw new CatalogReadException("A workspace file changed during the read. Restart and try again.");
        _totalBytes += length;
        CancellationToken.ThrowIfCancellationRequested();
        Snapshot?.ObserveBytes(path, bytes);
        return bytes;
    }

    private FileAttributes? Attributes(string path)
    {
        CheckBudget();
        var relative = Path.GetRelativePath(Root, path);
        if (relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal) ||
            Path.IsPathRooted(relative) || relative.Contains(':') || relative.Contains('\\') && !OperatingSystem.IsWindows())
            throw new CatalogReadException("An authored path escaped the workspace or used an unsupported path syntax.");

        var current = Root;
        FileAttributes? attributes = Inspect(current);
        if (attributes is null) return null;
        foreach (var segment in relative.Split(Path.DirectorySeparatorChar))
        {
            if (segment == ".") continue;
            current = Path.Combine(current, segment);
            attributes = Inspect(current);
            if (attributes is null) break;
        }
        return attributes;
    }

    private static FileAttributes? Inspect(string path)
    {
        FileAttributes attributes;
        try { attributes = File.GetAttributes(path); }
        catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException) { return null; }
        if (attributes.HasFlag(FileAttributes.ReparsePoint) || attributes.HasFlag(FileAttributes.Device))
            throw new CatalogReadException("The workspace contains a link, reparse point or device on an authored path.");
        return attributes;
    }

    private void CheckBudget()
    {
        CancellationToken.ThrowIfCancellationRequested();
        if (++_operations > MaxOperations)
            throw new CatalogReadException("The authored workspace exceeded its filesystem operation budget.");
    }
}

public sealed class CatalogReadException(string message) : Exception(message);
