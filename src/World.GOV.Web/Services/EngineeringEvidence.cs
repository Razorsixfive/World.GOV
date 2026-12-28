using System.Text.Json;
using System.Text.RegularExpressions;

namespace World.GOV.Web.Services;

internal sealed record ArtifactSize(long Files, long Bytes);
internal sealed record InventoryGroup(string Category, string Kind, long Files, long? Lines, long Bytes);
internal sealed record SharedLines(long Production, long Tests);
internal sealed record CheckoutInventory(string Method, InventoryGroup[] Groups, SharedLines Shared)
{
    internal bool Reconciles(LanguageEvidence[] languages, ProjectEvidence[] projects)
    {
        if (Groups.Length == 0 || Groups.Any(g => g.Files == 0) ||
            Groups.DistinctBy(g => (g.Category, g.Kind)).Count() != Groups.Length ||
            languages.DistinctBy(l => l.Language).Count() != languages.Length ||
            projects.DistinctBy(p => p.Name).Count() != projects.Length) return false;
        var source = Groups.Where(g => g.Category is "Production" or "Tests").ToLookup(g => g.Kind);
        return source.Count == languages.Length && languages.All(l =>
        {
            var rows = source[l.Language];
            return l.Files > 0 && rows.Sum(g => g.Files) == l.Files && rows.All(g => g.Lines.HasValue) &&
                rows.Where(g => g.Category == "Production").Sum(g => g.Lines) == l.Production &&
                rows.Where(g => g.Category == "Tests").Sum(g => g.Lines) == l.Tests;
        }) && projects.Where(p => !p.Test).Sum(p => p.Lines) + Shared.Production == languages.Sum(l => l.Production) &&
            projects.Where(p => p.Test).Sum(p => p.Lines) + Shared.Tests == languages.Sum(l => l.Tests);
    }
}
internal sealed record BrowserChecks(string Engine, string Version, string Route, string[] Locales,
    string[] Sizes, long Errors, long Assets, ArtifactSize? Artifact = null);
internal sealed record BrowserEvidence(string Time, bool Passed, BrowserChecks? Checks = null);
internal sealed record HostEvidence(string? Target, string Arch, long? Processors, string? BuildRuntime, string[] TestRuntimes);
internal record Counts(long Lines, long Covered, long Branches, long Taken);
internal sealed record ProjectCoverage(string Name, long Lines, long Covered, long Branches, long Taken)
    : Counts(Lines, Covered, Branches, Taken);
internal sealed record Coverage(long Lines, long Covered, long Branches, long Taken, ProjectCoverage[] Projects)
    : Counts(Lines, Covered, Branches, Taken)
{
    internal bool Valid => Projects.Length > 0 && Projects.Select(p => p.Name).Distinct().Count() == Projects.Length &&
        Projects.All(p => p.Lines > 0 && p.Covered <= p.Lines && p.Taken <= p.Branches) &&
        Lines == Projects.Sum(p => p.Lines) && Covered == Projects.Sum(p => p.Covered) &&
        Taken == Projects.Sum(p => p.Taken) && Branches == Projects.Sum(p => p.Branches);
}
internal sealed record Inventory(string Revision, string Commit, string Date, long Production, long Tests,
    long Projects, long Decisions, long Schemas, long[]? Mcp = null, long? Incidents = null, long? Sources = null,
    string? Time = null, string? Profile = null, Coverage? Coverage = null, string? Fingerprint = null);
internal sealed record Deployment(string Repository, string Commit, string PublicationId, string Run,
    string Attempt, string Environment, string Time, string Outcome, string? PublishedAt = null);
internal sealed record SourceIdentity(string Revision, string Commit, bool Dirty, string Fingerprint);
internal sealed record ProjectEvidence(string Name, string Path, long Lines, string[] References, bool Test);
internal sealed record LanguageEvidence(string Language, long Production, long Tests, long? Files = null)
{
    internal long Total => Production + Tests;
}
internal sealed record SuiteEvidence(string Name, long Passed, long Failed, long Skipped, long? Mcp);
internal sealed record RunEvidence(SourceIdentity Source, string Channel, string Time, string Os, string Sdk,
    string? Runtime, bool? Build, long? Warnings, long? Errors, bool? Tests, bool? Validation, SuiteEvidence[] Suites,
    HostEvidence? Environment = null, Coverage? Coverage = null)
{
    internal bool Passed => Build == true && Errors is null or 0 && Tests == true && Validation == true &&
        Suites.Length > 0 && Suites.All(s => s.Failed == 0);
}
internal sealed record ArchiveEvidence(string Revision, string Commit, string Date, string Os, string Runtime,
    string Sdk, string Report, string Channel, long Warnings, long Errors, SuiteEvidence[] Suites,
    string? Fingerprint = null, bool? Validation = null, string? Time = null);
internal sealed record BenchmarkPass(long? LoadMs, long ExportMs, long Bytes, long Peak);
internal sealed record BenchmarkEvidence(string Revision, string Commit, string Date, string Os, string Runtime,
    string Sdk, string Report, string Profile, long Seed, long Countries, long Incidents, long? Relationships,
    long? Files, BenchmarkPass[] Passes, string? Arch = null, long? Processors = null, string? Fingerprint = null);
internal sealed record ResearchEvidence(string Commit, string Date, long SourceLines, long TestLines,
    long Definitions, long Verified, long Published, long Replays, string[] Contracts);
internal sealed record ContentEvidence(string PublicationId, string Profile, string? SelectionDigest,
    string? ExternalVersion, long ExternalIncidents, long ExternalSources, string[] Packs, long Countries, long Incidents, long Sources, long Relationships,
    long Translations, long Satire, long Developer, long[] Schemas);
internal sealed record EngineeringEvidence(SourceIdentity Source, string Measured, ProjectEvidence[] Projects,
    LanguageEvidence[] Languages, long Documentation, long Decisions, long Schemas, long[]? Mcp,
    long ManifestVersion, long? HistoryVersion, ContentEvidence Content, ResearchEvidence? Research,
    BrowserEvidence? Browser, RunEvidence? Attempt, RunEvidence? Previous, ArchiveEvidence[] History, BenchmarkEvidence[] Benchmarks, string[] Reports,
    Inventory[]? Observations = null, long? PinnedActions = null, long? ActionReferences = null,
    Deployment? Deployment = null, string? PagesRun = null, string? PagesAttempt = null, CheckoutInventory? Repository = null,
    string? Implemented = null, string? CompatibilityReport = null, string? CiRun = null, string? CiAttempt = null)
{
    internal Deployment? ConfirmedDeployment() =>
        Deployment is { Outcome: "success", Repository: "Razorsixfive/World.GOV", Environment: "github-pages" } receipt &&
        !Source.Dirty && receipt.Commit == Source.Commit && receipt.PublicationId == Content.PublicationId &&
        receipt.Run == PagesRun && receipt.Attempt == PagesAttempt ? receipt : null;

    private static T Resource<T>(string name)
    {
        using var stream = typeof(EngineeringEvidence).Assembly.GetManifestResourceStream("engineering." + name)!;
        return JsonSerializer.Deserialize<T>(stream)!;
    }

    private static readonly JsonElement Schema = Resource<JsonElement>("schema");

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
                    rule.GetProperty("required").EnumerateArray().All(k => value.TryGetProperty(k.GetString()!, out _)) &&
                    value.EnumerateObject().All(p => properties.TryGetProperty(p.Name, out var sub) && Valid(sub, p.Value));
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
        foreach (var run in new[] { result.Attempt, result.Previous }.OfType<RunEvidence>())
        {
            if (run.Coverage is { Valid: false } || run.Build == true && run.Errors > 0 ||
                run.Tests == true && (run.Build != true || run.Suites.Length == 0 || run.Suites.Any(s => s.Failed > 0)) ||
                run.Suites.Select(s => s.Name).Distinct().Count() != run.Suites.Length ||
                run.Suites.Any(s => s.Mcp > s.Passed || s.Passed + s.Failed + s.Skipped == 0) ||
                run.Tests == true && run.Source == result.Source &&
                    !run.Suites.Select(s => s.Name).Order().SequenceEqual(result.Projects.Where(p => p.Test).Select(p => p.Name).Order()))
                throw new JsonException();
        }
        if (result.CompatibilityReport != null && result.CompatibilityReport != result.Implemented ||
            result.Deployment is { PublishedAt: { } published } delivery &&
                (delivery.Outcome != "success" || string.CompareOrdinal(published, delivery.Time) > 0) ||
            (result.CiRun is null) != (result.CiAttempt is null) ||
            result.CiRun != null && (result.Attempt is not { Channel: "ci", Passed: true } ci ||
                ci.Source != result.Source || result.Source.Dirty) ||
            result.Repository?.Reconciles(result.Languages, result.Projects) == false ||
            result.Repository is null && result.Languages.Any(l => l.Files is not null) ||
            result.History.Any(h => h.Validation == false || h.Time is { } time && !time.StartsWith(h.Date, StringComparison.Ordinal)) ||
            result.Observations?.Any(o => o.Coverage is { Valid: false } || o.Mcp is { Length: not 2 }) == true ||
            result.Browser is { Passed: true, Checks: { } checks } && (checks.Errors != 0 || checks.Assets == 0 ||
                checks.Sizes.Length == 0 || !checks.Locales.SequenceEqual(["en-US", "da-DK"])) ||
            result.PinnedActions > result.ActionReferences || (result.PagesRun is null) != (result.PagesAttempt is null) ||
            result.Content.PublicationId != publication || result.Mcp is { Length: not 2 } ||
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
