using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Diagnostics.CodeAnalysis;
using World.GOV.Core;

namespace World.GOV.Tooling;

/// <summary>Read a complete, stationary local export. No URL or manifest path is followed.</summary>
public sealed record HistorySnapshot(HistoryApiIndex Index, IReadOnlyList<HistoryApiIncident> Incidents);

public static class HistoryApi
{
    private const int PageSize = 100;
    private const int MaxPages = 500;
    private const int FileLimit = 1024 * 1024;
    private const int TotalLimit = 32 * FileLimit;
    private const string IndexFile = "index.json";
    private static readonly JsonSerializerOptions Wire = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        AllowDuplicateProperties = false,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        MaxDepth = 12
    };

    private static string Page(int number) => FormattableString.Invariant($"incidents-{number:D4}.json");
    private static string Digest(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

    internal static string Write(string root, ContentCatalog catalog, string publicationId)
    {
        var directory = Path.Combine(root, "api-v1");
        ContentFixture.RequirePlainDirectories(directory);
        Directory.CreateDirectory(directory);
        var previous = Files(directory);
        // Only replace files owned by this version. Never clear a caller-supplied tree.
        if (previous.Any(name => name != IndexFile && !Regex.IsMatch(name, @"\Aincidents-[0-9]{4}\.json\z")))
            throw new InvalidDataException("Unexpected file in API directory.");
        foreach (var name in previous) File.Delete(Path.Combine(directory, name));

        string Save<T>(string name, T value)
        {
            var bytes = JsonSerializer.SerializeToUtf8Bytes(value, Wire);
            if (bytes.Length > FileLimit) throw new InvalidDataException("API file exceeds one MiB.");
            using var stream = new FileStream(Path.Combine(directory, name), FileMode.CreateNew);
            stream.Write(bytes);
            return Digest(bytes);
        }

        // Deliberately project individual historical fields. No government state or domain object serialization.
        var hashes = new List<string>();
        foreach (var chunk in catalog.Incidents.OrderBy(i => i.Id, StringComparer.Ordinal).Chunk(PageSize))
        {
            if (hashes.Count >= MaxPages) throw new InvalidDataException("Too many API pages.");
            var rows = chunk.Select(i => new HistoryApiIncident(i.Id, i.CountryIds.ToArray(), i.Date.DisplayText,
                i.Title, i.Historical.EvidenceStatus, i.Historical.Uncertainty, i.Historical.Sources.ToArray())).ToArray();
            hashes.Add(Save(Page(hashes.Count), rows));
        }
        var countries = catalog.Countries.OrderBy(c => c.Id, StringComparer.Ordinal)
            .Select(c => new HistoryApiCountry(c.Id, c.DisplayName)).ToArray();
        return Save(IndexFile, new HistoryApiIndex(1, publicationId, catalog.IsFixture, countries,
            catalog.Incidents.Count, hashes.ToArray()));
    }

    private static HashSet<string> Files(string directory)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var file in Directory.EnumerateFileSystemEntries(directory))
        {
            if ((File.GetAttributes(file) & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0 ||
                !names.Add(Path.GetFileName(file)) || names.Count > MaxPages + 1)
                throw new InvalidDataException("Invalid API directory.");
        }
        return names;
    }

    private static byte[] ReadFile(string path)
    {
        if (File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint)) throw new IOException("Linked API file.");
        using var stream = File.OpenRead(path);
        if (stream.Length is < 1 or > FileLimit) throw new InvalidDataException("Invalid API file length.");
        var bytes = new byte[stream.Length];
        stream.ReadExactly(bytes);
        return bytes;
    }

    private static T Decode<T>(byte[] bytes) where T : class =>
        JsonSerializer.Deserialize<T>(bytes, Wire) ?? throw new InvalidDataException("Null API payload.");

    private static void Require([DoesNotReturnIf(false)] bool valid)
    {
        if (!valid) throw new InvalidDataException("Inconsistent history API publication.");
    }

    /// <summary>Returns null for a legacy export without the API descriptor. Invalid advertised data fails closed.</summary>
    public static HistorySnapshot? Read(string root)
    {
        root = Path.GetFullPath(root);
        ContentFixture.RequirePlainDirectories(root);
        var metadata = ReadFile(Path.Combine(root, "manifest.json"));
        var manifest = Decode<PublishManifest>(metadata);
        Require(manifest.SchemaVersion == 1);
        if (manifest.ApiV1Sha256 is null)
        {
            using var legacy = JsonDocument.Parse(metadata);
            Require(!legacy.RootElement.TryGetProperty("apiV1Sha256", out _));
            return null;
        }
        Require(manifest.PublicationId is not null && Regex.IsMatch(manifest.PublicationId, @"\A[a-f0-9]{64}\z"));
        var directory = Path.Combine(root, "api-v1");
        ContentFixture.RequirePlainDirectories(directory);
        var files = Files(directory);
        var remaining = TotalLimit;
        T Load<T>(string name, string hash) where T : class
        {
            Require(files.Remove(name));
            var bytes = ReadFile(Path.Combine(directory, name));
            remaining -= bytes.Length;
            Require(remaining >= 0 && Digest(bytes) == hash);
            return Decode<T>(bytes);
        }

        var index = Load<HistoryApiIndex>(IndexFile, manifest.ApiV1Sha256);
        Require(index.SchemaVersion == 1 && index.PublicationId == manifest.PublicationId &&
            index.IncidentCount is >= 0 and <= MaxPages * PageSize &&
            index.PageSha256.Length == (index.IncidentCount + PageSize - 1) / PageSize);
        var ids = new HashSet<string>(StringComparer.Ordinal);
        string? last = null;
        foreach (var country in index.Countries)
        {
            Require(country is not null && !string.IsNullOrWhiteSpace(country.DisplayName) &&
                Regex.IsMatch(country.Id, @"\A[A-Z]{2,3}\z") && string.CompareOrdinal(last, country.Id) < 0);
            ids.Add(last = country.Id);
        }
        Require(manifest.Countries.SequenceEqual(index.Countries.Select(c => c.Id)));

        var rows = new List<HistoryApiIncident>(index.IncidentCount);
        last = null;
        for (var n = 0; n < index.PageSha256.Length; n++)
        {
            var page = Load<HistoryApiIncident[]>(Page(n), index.PageSha256[n]);
            Require(page.Length == Math.Min(PageSize, index.IncidentCount - rows.Count));
            foreach (var row in page)
            {
                Require(row is not null && Regex.IsMatch(row.Id, @"\A[A-Z]{2,3}-[0-9]{4}-[0-9]{3,}\z") &&
                    string.CompareOrdinal(last, row.Id) < 0 && !string.IsNullOrWhiteSpace(row.Title) &&
                    !string.IsNullOrWhiteSpace(row.Date) &&
                    row.EvidenceStatus is "Documented" or "Interpretive" or "Uncertain" or "Disputed" &&
                    (row.EvidenceStatus == "Documented" || !string.IsNullOrWhiteSpace(row.Uncertainty)) &&
                    row.CountryIds.Length > 0 && row.CountryIds.All(ids.Contains) &&
                    row.CountryIds.Contains(row.Id[..row.Id.IndexOf('-')], StringComparer.Ordinal) &&
                    row.CountryIds.Distinct().Count() == row.CountryIds.Length &&
                    row.SourceIds.Length > 0 && row.SourceIds.Distinct().Count() == row.SourceIds.Length &&
                    row.SourceIds.All(id => id is not null && Regex.IsMatch(id, @"\ASRC-[A-Z]{2,3}-[a-zA-Z0-9-]+\z")));
                last = row.Id;
                rows.Add(row);
            }
        }
        Require(files.Count == 0);
        return new(index, rows);
    }
}
