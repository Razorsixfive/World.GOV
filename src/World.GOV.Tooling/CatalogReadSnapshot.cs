using System.Security.Cryptography;
using System.Text;

namespace World.GOV.Tooling;

internal enum CatalogReadKind { Directory, File, Directories, Files, Contents }

internal sealed class CatalogReadSnapshot(string root)
{
    private readonly Dictionary<(string Path, CatalogReadKind Kind, string Pattern), string> _reads = [];
    internal bool Changed { get; private set; }

    public void Observe(string path, CatalogReadKind kind, string value, string pattern = "")
    {
        var key = (Path.GetRelativePath(root, path).Replace(Path.DirectorySeparatorChar, '/'), kind, pattern);
        if (!_reads.TryAdd(key, value) && _reads[key] != value) Changed = true;
    }

    public void ObserveBytes(string path, ReadOnlySpan<byte> bytes) =>
        Observe(path, CatalogReadKind.Contents, Convert.ToHexString(SHA256.HashData(bytes)));

    public string Revision => EntryDigest(_reads.Select(read =>
        $"{read.Key.Path}\0{read.Key.Kind}\0{read.Key.Pattern}\0{read.Value}"));

    public bool IsCurrent(CancellationToken token)
    {
        if (Changed) return false;
        var seen = new CatalogReadSnapshot(root);
        try
        {
            var scope = new CatalogReadScope(root, token) { Snapshot = seen };
            foreach (var ((path, kind, pattern), expected) in _reads)
            {
                var fullPath = Path.Combine(root, path);
                switch (kind)
                {
                    case CatalogReadKind.Directory: scope.DirectoryExists(fullPath); break;
                    case CatalogReadKind.File:
                        // The content check revalidates the same path and records file existence.
                        // Keep standalone probes for optional and absent entries.
                        if (_reads.ContainsKey((path, CatalogReadKind.Contents, ""))) continue;
                        scope.FileExists(fullPath);
                        break;
                    case CatalogReadKind.Directories: scope.Enumerate(fullPath, pattern, directories: true); break;
                    case CatalogReadKind.Files: scope.Enumerate(fullPath, pattern); break;
                    case CatalogReadKind.Contents: scope.RecheckContents(fullPath); break;
                }
                if (seen.Changed || seen._reads[(path, kind, pattern)] != expected) return false;
            }
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or CatalogReadException)
        {
            return false;
        }
    }

    internal static string EntryDigest(IEnumerable<string> entries)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var entry in entries.Order(StringComparer.Ordinal))
        {
            hash.AppendData(Encoding.UTF8.GetBytes(entry));
            hash.AppendData([0]);
        }
        return Convert.ToHexStringLower(hash.GetHashAndReset());
    }
}
