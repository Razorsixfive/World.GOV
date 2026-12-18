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

    public string Revision => Digest(_reads);

    // V1 included two website files. Reconstruct just those archived observations
    // from 1456d7ea (ADR 055). All live reads remain in Revision and IsCurrent.
    public string HistoricalRevision
    {
        get
        {
            var historical = _reads.Where(row => row.Key.Path != "locales" &&
                !row.Key.Path.StartsWith("locales/", StringComparison.Ordinal)).ToDictionary();
            var crlf = historical[("schemas/website-locale-v1.schema.json", CatalogReadKind.Contents, "")] ==
                "DDB15DF6085C58EC37DA7BB261BB7560BD57FCEF74DC940E831A466F1522E756";
            historical[("locales", CatalogReadKind.Directory, "")] = "True";
            historical[("locales", CatalogReadKind.Files, "*.json")] = EntryDigest(["da-DK.json", "en-US.json"]);
            foreach (var path in new[] { "locales/da-DK.json", "locales/en-US.json" })
                historical[(path, CatalogReadKind.File, "")] = "True";
            historical[("locales/da-DK.json", CatalogReadKind.Contents, "")] = crlf
                ? "769190B73D2E683486376BF9D19E5328591E67BDC0B7419972986323433DF9C9"
                : "0C7F1E6EFA49A624C5CBDF2B49870416D47449C1DE8FC09B3A1F2F241F554B9B";
            historical[("locales/en-US.json", CatalogReadKind.Contents, "")] = crlf
                ? "D2C228A5F032D5A5EA23B663ED667C133BF601977DA3635DBA4114CA89D53FC8"
                : "700EE981BA161ACC061257B168B45A3AADD40955C991AF17B02FAFBA3F0AEEE1";
            return Digest(historical);
        }
    }

    private static string Digest(Dictionary<(string Path, CatalogReadKind Kind, string Pattern), string> rows) =>
        EntryDigest(rows.Select(read => $"{read.Key.Path}\0{read.Key.Kind}\0{read.Key.Pattern}\0{read.Value}"));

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
