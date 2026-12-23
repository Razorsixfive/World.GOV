using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using static World.GOV.Core.ResearchPack;

namespace World.GOV.Core;

public sealed record ResearchEntry(string Id, string Version, string Contract, int Bytes, string Sha256,
    string EvidenceSha256, bool RightsCleared, bool PublicDisclosure, bool MethodsReviewed, bool ReplayVerified);

public sealed record ResearchManifest(int Format, ResearchEntry[] Packs);
public sealed record ResearchStudy(ResearchEntry? Entry, ResearchPack? Council, Comparison? Comparison);
public sealed record ResearchInventory(byte[] Manifest, byte[][] Artifacts)
{
    public const string DatasetName = "research-index-v1.json";
    public const string Contract = "research-index-v1";
    public const string Repository = "Razorsixfive/World.GOV.Experiments";
    public const int Maximum = 1600000;
    public static string Digest(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
    internal static bool Hash(string s) => s is { Length: 64 } && s.All(char.IsAsciiHexDigitLower) && s.Any(c => c != '0');
    internal static bool Id(string s) => Regex.IsMatch(s, @"\A[a-z][a-z0-9-]{0,47}\z");

    public static ResearchEntry[] Entries(byte[] bytes)
    {
        Require(bytes.Length is > 0 and <= 16384);
        var source = JsonSerializer.Deserialize<ResearchManifest>(bytes, Options);
        Require(source is { Format: 1, Packs.Length: <= 16 });
        var ids = new HashSet<string>();
        foreach (var e in source!.Packs)
        {
            if (e is null) throw new InvalidDataException("Null research entry.");
            Require(ids.Add(e.Id) && Id(e.Id) &&
                Regex.IsMatch(e.Version, @"\A(0|[1-9][0-9]{0,5})(\.(0|[1-9][0-9]{0,5})){2}\z") &&
                e.Bytes is > 0 and <= Limit && Hash(e.Sha256) && Hash(e.EvidenceSha256) &&
                e.PublicDisclosure && e.RightsCleared && e.MethodsReviewed && e.ReplayVerified);
            if (e.Contract == "research-v1")
                Require($"{e.Id}-{e.Version}" == Candidate && e.Sha256 == PreviewDigest);
            else if (e.Contract != "comparison-v1" || e.Id == "council")
                throw new InvalidDataException("Unsupported research contract or reserved identity.");
        }
        return source.Packs;
    }

    public byte[] Encode()
    {
        Validate();
        return JsonSerializer.SerializeToUtf8Bytes(this, Options);
    }

    public static ResearchStudy[] Read(byte[] bytes, ReviewedPack identity)
    {
        Require(bytes.Length <= Maximum && identity.Repository == Repository && identity.Version == Contract &&
            Digest(bytes) == identity.Sha256);
        var inventory = JsonSerializer.Deserialize<ResearchInventory>(bytes, Options) ?? throw new JsonException();
        Require(Digest(inventory.Manifest) == identity.LockSha256);
        return inventory.Validate();
    }

    private ResearchStudy[] Validate()
    {
        var entries = Entries(Manifest);
        Require(entries.Length == Artifacts.Length);
        return entries.Select((entry, i) =>
        {
            var bytes = Artifacts[i];
            Require(bytes != null && bytes.Length == entry.Bytes && Digest(bytes) == entry.Sha256);
            return entry.Contract == "research-v1"
                ? new ResearchStudy(entry, ReadPreview(bytes), null)
                : new ResearchStudy(entry, null, Comparison.Read(bytes!, entry));
        }).ToArray();
    }
}

public sealed record Measure(string Name, string Unit);
public sealed record Observation(string Trial, string? Environment, string? Algorithm, int? Seed,
    string Outcome, Reading[] Values);

// Avoid silently rounding over-precise measurements during deserialization.
[JsonConverter(typeof(ReadingConverter))]
public readonly record struct Reading(decimal Value);

public sealed class ReadingConverter : JsonConverter<Reading>
{
    public override Reading Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.Number || reader.ValueSpan.Length > 28 ||
            reader.ValueSpan.ContainsAny((byte)'e', (byte)'E') || !reader.TryGetDecimal(out var value))
            throw new JsonException("Expected a fixed-point measurement of at most 28 characters.");
        return new(value);
    }

    public override void Write(Utf8JsonWriter writer, Reading value, JsonSerializerOptions options) =>
        writer.WriteNumberValue(value.Value);
}
public sealed record Comparison(string Id, string Version, string Title, string Description, string Category,
    string Attribution, string Method, string Configuration, string InputsSha256, string EnvironmentSha256,
    string SourceCommit, string Reproduction, string Limitations, Measure[] Metrics, Observation[] Trials)
{
    internal static Comparison Read(byte[] bytes, ResearchEntry entry)
    {
        var study = JsonSerializer.Deserialize<Comparison>(bytes, Options) ?? throw new JsonException();
        static bool Text(string? s, int max = 512) => !string.IsNullOrWhiteSpace(s) && s.Length <= max &&
            s == s.Trim() && !s.Any(c => char.IsControl(c) || c is '<' or '>' ||
                char.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.Format);
        Require(study.Id == entry.Id && study.Version == entry.Version && Text(study.Title, 96) &&
            Text(study.Description) && Text(study.Category, 48) && Text(study.Attribution) &&
            Text(study.Method) && Text(study.Configuration) && Text(study.Reproduction) && Text(study.Limitations) &&
            ResearchInventory.Hash(study.InputsSha256) && ResearchInventory.Hash(study.EnvironmentSha256) &&
            study.SourceCommit.Any(c => c != '0') && Regex.IsMatch(study.SourceCommit, @"\A[a-f0-9]{40}\z") &&
            study.Metrics.Length <= 12 && study.Trials.Length is > 0 and <= 256);
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var m in study.Metrics)
            Require(m != null && Text(m.Name, 48) && Text(m.Unit, 24) && names.Add(m.Name));
        var first = study.Trials[0] ?? throw new JsonException();
        var ids = new HashSet<string>();
        foreach (var row in study.Trials)
            Require(row != null && Text(row.Trial, 48) && ids.Add(row.Trial) && Text(row.Outcome, 160) &&
                (row.Seed == null) == (first.Seed == null) &&
                (first.Environment == null ? row.Environment == null : Text(row.Environment, 48)) &&
                (first.Algorithm == null ? row.Algorithm == null : Text(row.Algorithm, 48)) &&
                row.Values.Length == study.Metrics.Length);
        return study;
    }
}
