using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using World.GOV.Core;

namespace World.GOV.Tooling;

/// <summary>Detached inventory. Only engine-accepted snapshot keys are used for I/O.</summary>
public sealed record PackManifest(int Format, string Id, string Version, string Engine, int Schema, string Owner,
    string[] Kinds, string[] Languages, string[] Dependencies, string Provenance, string License,
    string Revision, byte[]? Commit, Dictionary<string, string> Files)
{
    public sealed record Schemas(int Country, int SourceRegistry, int HistoricalPeriods, int HistoricalPostmortems, int Incident);
    internal static readonly Schemas Supported = new(1, 1, 1, 1, 1);

    internal static readonly Schemas Independent = Supported with { Incident = 2 };

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Schemas? RecordSchemas { get; init => field = value ?? throw new JsonException("Omit recordSchemas in format 1."); }

    internal static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        AllowDuplicateProperties = false,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        MaxDepth = 8
    };

    internal static string Hash(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

    internal static PackManifest Read(byte[] bytes)
    {
        var pack = JsonSerializer.Deserialize<PackManifest>(bytes, Options)
            ?? throw new InvalidDataException("Missing pack descriptor.");
        if (pack.Engine != "editorial-v1" || pack.Schema != 1 ||
            !(pack.Format == 1 && pack.RecordSchemas is null || pack.Format == 2 && (pack.RecordSchemas == Supported || pack.RecordSchemas == Independent)))
            throw new InvalidDataException("Expected editorial-v1 and schema 1 with format 1 or format 2 with explicit compatible record schemas. Restore a compatible pack.");
        string[] kinds = ["country", "sources", "history", "postmortems", "incidents", "standards"];
        if (pack.RecordSchemas == Independent) kinds = [.. kinds, "satire", "developer"];
        var combined = ReviewedPack.IsCombinedEditorialVersion(pack.Version);
        if ((combined ? pack.Id != "collection.history" || pack.Owner != "DK+DE" || pack.RecordSchemas != Independent
                      : pack.Id != "worldgov.de" || pack.Owner != "DE") ||
            !pack.Kinds.SequenceEqual(kinds) ||
            !pack.Languages.SequenceEqual(["en-US", "da-DK"]))
            throw new InvalidDataException("Expected the German overlay or the combined historical inventory.");
        if (pack.Dependencies.Length != 0)
            throw new InvalidDataException("This engine requires an empty dependency list.");
        if (!System.Version.TryParse(pack.Version, out var version) || version.Build < 0 ||
            version.Revision >= 0 || version.ToString() != pack.Version ||
            !Label(pack.License) || !Label(pack.Provenance))
            throw new InvalidDataException("Expected major.minor.patch, provenance and license.");
        if ((combined ? pack.Files.Count is < 46 or > 120 : pack.Files.Count != 12) || pack.Files.Values.Any(hash => hash is not { Length: 64 } || !hash.All(char.IsAsciiHexDigitLower)))
            throw new InvalidDataException("Expected a complete inventory of lowercase SHA-256 file pins.");
        return pack;

        static bool Label(string value) => value.Length <= 512 && !string.IsNullOrWhiteSpace(value) && !value.Any(char.IsControl);
    }

    internal string SelectionPin()
    {
        var rows = Files.Select(pair => $"{pair.Key} {pair.Value}\n").Order(StringComparer.Ordinal);
        return Hash(Encoding.UTF8.GetBytes(string.Concat(rows)));
    }

    internal void Verify(Dictionary<string, byte[]> snapshot)
    {
        if (Encoding.UTF8.GetString(snapshot["VERSION"]).Trim() != Version ||
            Files.Any(pair => !snapshot.TryGetValue(pair.Key, out var bytes) || Hash(bytes) != pair.Value))
            throw new InvalidDataException("Pack inventory or VERSION differs from the selected snapshot.");
        if (Revision == "local" && Commit is null) return;
        if (Commit is null || Revision.Length != 40 || Convert.ToHexStringLower(ObjectId("commit", Commit)) != Revision ||
            !Commit.AsSpan().StartsWith(Encoding.ASCII.GetBytes($"tree {Convert.ToHexStringLower(Tree(""))}\n")))
            throw new InvalidDataException("Expected a full Git commit ID, raw commit and matching regular-file tree.");

        // Git's SHA-1 object format is only for matching an offline revision.
        // Independent SHA-256 pins bind both the descriptor and all data files.
        static byte[] ObjectId(string kind, byte[] data) =>
            SHA1.HashData([.. Encoding.ASCII.GetBytes(FormattableString.Invariant($"{kind} {data.Length}\0")), .. data]);

        byte[] Tree(string prefix)
        {
            using var tree = new MemoryStream();
            var children = snapshot.Keys.Where(key => key.StartsWith(prefix, StringComparison.Ordinal))
                .Select(key => key[prefix.Length..].Split('/')[0]).Distinct().Order(StringComparer.Ordinal);
            foreach (var name in children)
            {
                var file = snapshot.TryGetValue(prefix + name, out var bytes);
                tree.Write(Encoding.UTF8.GetBytes($"{(file ? "100644" : "40000")} {name}\0"));
                tree.Write(file ? ObjectId("blob", bytes!) : Tree(prefix + name + "/"));
            }
            return ObjectId("tree", tree.ToArray());
        }
    }
}
