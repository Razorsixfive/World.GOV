using System.Text.Json;
using System.Text.RegularExpressions;

namespace World.GOV.Web.Services;

internal sealed record BrowserEvidence(string Time, bool Passed);
internal sealed record SourceIdentity(string Revision, string Commit, bool Dirty, string Fingerprint);
internal sealed record ProjectEvidence(string Name, string Path, long Lines, string[] References, bool Test);
internal sealed record LanguageEvidence(string Language, long Production, long Tests);
internal sealed record SuiteEvidence(string Name, long Passed, long Failed, long Skipped, long? Mcp);
internal sealed record RunEvidence(SourceIdentity Source, string Channel, string Time, string Os, string Sdk,
    string Runtime, bool? Build, long? Warnings, long? Errors, bool? Tests, bool? Validation, SuiteEvidence[] Suites)
{
    internal bool Passed => Build == true && Errors is null or 0 && Tests == true && Validation == true &&
        Suites.Length > 0 && Suites.All(s => s.Failed == 0);
}
internal sealed record ArchiveEvidence(string Revision, string Commit, string Date, string Os, string Runtime,
    string Sdk, string Report, string Channel, long Warnings, long Errors, SuiteEvidence[] Suites);
internal sealed record BenchmarkPass(long? LoadMs, long ExportMs, long Bytes, long Peak);
internal sealed record BenchmarkEvidence(string Revision, string Commit, string Date, string Os, string Runtime,
    string Sdk, string Report, string Profile, long Seed, long Countries, long Incidents, long? Relationships,
    long? Files, BenchmarkPass[] Passes);
internal sealed record ResearchEvidence(string Commit, string Date, long SourceLines, long TestLines,
    long Definitions, long Verified, long Published, long Replays, string[] Contracts);
internal sealed record ContentEvidence(string PublicationId, string Profile, string? SelectionDigest,
    string? ExternalVersion, long ExternalIncidents, long ExternalSources, string[] Packs, long Countries, long Incidents, long Sources, long Relationships,
    long Translations, long Satire, long Developer, long[] Schemas);
internal sealed record EngineeringEvidence(SourceIdentity Source, string Measured, ProjectEvidence[] Projects,
    LanguageEvidence[] Languages, long Documentation, long Decisions, long Schemas, long[]? Mcp,
    long ManifestVersion, long? HistoryVersion, ContentEvidence Content, ResearchEvidence? Research,
    BrowserEvidence? Browser, RunEvidence? Attempt, RunEvidence? Previous, ArchiveEvidence[] History, BenchmarkEvidence[] Benchmarks, string[] Reports)
{
    private static T Resource<T>(string name)
    {
        using var stream = typeof(EngineeringEvidence).Assembly.GetManifestResourceStream("engineering." + name)!;
        return JsonSerializer.Deserialize<T>(stream)!;
    }

    private static readonly JsonElement Schema = Resource<JsonElement>("schema");
    internal static readonly Dictionary<string, string> Danish = Resource<Dictionary<string, string>>("da");

    // The closed subset emitted by engineering_contract.py. Never interpret a schema from HTTP.
    private static bool Valid(JsonElement rule, JsonElement value)
    {
        if (rule.TryGetProperty("anyOf", out var choices))
            return value.ValueKind == JsonValueKind.Null || Valid(choices[0], value);
        switch (rule.GetProperty("type").GetString())
        {
            case "object":
                var properties = rule.GetProperty("properties");
                return value.ValueKind == JsonValueKind.Object &&
                    value.EnumerateObject().Count() == properties.EnumerateObject().Count() &&
                    properties.EnumerateObject().All(p => value.TryGetProperty(p.Name, out var item) && Valid(p.Value, item));
            case "array":
                return value.ValueKind == JsonValueKind.Array && value.GetArrayLength() <= rule.GetProperty("maxItems").GetInt32()
                    && value.EnumerateArray().All(item => Valid(rule.GetProperty("items"), item));
            case "integer":
                return value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out var number) &&
                    number >= rule.GetProperty("minimum").GetInt64() && number <= rule.GetProperty("maximum").GetInt64();
            case "boolean":
                return value.ValueKind is JsonValueKind.True or JsonValueKind.False;
            case "string":
                return value.ValueKind == JsonValueKind.String && value.GetString() is { } text &&
                    text.Length <= rule.GetProperty("maxLength").GetInt32() && !text.Any(char.IsControl) &&
                    Regex.IsMatch(text, rule.GetProperty("pattern").GetString()!, RegexOptions.CultureInvariant);
            default:
                return false;
        }
    }

    internal static EngineeringEvidence Parse(ReadOnlyMemory<byte> bytes, string? publication)
    {
        using var document = JsonDocument.Parse(bytes, new() { AllowDuplicateProperties = false, MaxDepth = 12 });
        if (!Valid(Schema, document.RootElement)) throw new JsonException();
        var result = document.RootElement.Deserialize<EngineeringEvidence>(new JsonSerializerOptions(JsonSerializerDefaults.Web)
            { RespectRequiredConstructorParameters = true })!;
        if (result.Content.PublicationId != publication || result.Mcp is { Length: not 2 } ||
            result.History.Any(h => h.Errors != 0 || h.Suites.Length == 0 || h.Suites.Any(s => s.Failed != 0)) ||
            result.Previous is { Passed: false } || result.Benchmarks.Any(b => b.Passes.Length == 0))
            throw new JsonException();
        return result;
    }
}

public sealed partial class PortalDataService
{
    internal async Task<EngineeringEvidence> EngineeringAsync(CancellationToken token)
    {
        // Verification may change independently of the catalog generation.
        var id = Manifest?.PublicationId ?? throw new InvalidDataException();
        using var response = await http.GetAsync($"data/engineering-v1.json?fresh={Guid.NewGuid():N}",
            HttpCompletionOption.ResponseHeadersRead, token);
        response.EnsureSuccessStatusCode();
        var bytes = new byte[65537];
        await using var stream = await response.Content.ReadAsStreamAsync(token);
        var length = 0;
        while (true)
        {
            var count = await stream.ReadAsync(bytes.AsMemory(length), token);
            if (count == 0) break;
            length += count;
            if (length == bytes.Length) throw new InvalidDataException();
        }
        token.ThrowIfCancellationRequested();
        return EngineeringEvidence.Parse(bytes.AsMemory(0, length), id);
    }
}
