using World.GOV.Core;
using World.GOV.Core.Government;

namespace World.GOV.Web.Services;

public sealed partial class PortalDataService
{
    public bool HasOperations => Advertises("government/manifest.json");

    public Task<GovernmentManifest> ReadOperationsManifestAsync(CancellationToken token) =>
        ReadBoundedAsync<GovernmentManifest>("government/manifest.json", 64 * 1024, m =>
            m.SchemaVersion == 1 && m.GeneratedAt == Manifest?.GeneratedAt && m.StateRevision >= 0 &&
            m.Cases >= 0 && m.Reports >= 0, token);

    public Task<PublicAgency[]> ReadWorkloadAsync(CancellationToken token) =>
        ReadBoundedAsync<PublicAgency[]>("government/agencies.json", 512 * 1024, rows =>
            rows.Length <= 128 && rows.All(a => a is not null && AdministrativeIdentity.Valid(a.Id) &&
                a.Decisions >= 0 && a.Cases >= 0 && a.Reports >= 0) &&
            rows.DistinctBy(a => a.Id).Count() == rows.Length && ValidAllocations(rows), token);

    private static bool ValidAllocations(PublicAgency[] agencies)
    {
        // The status page displays the total. Valid individual decimals can still overflow it.
        if (agencies.Any(a => a.Allocated < 0)) return false;
        try { _ = agencies.Sum(a => a.Allocated); }
        catch (OverflowException) { return false; }
        return true;
    }

    public Task<BuildReport> ReadStatusAsync(CancellationToken token) =>
        ReadBoundedAsync<BuildReport>("build-report.json", 64 * 1024,
            b => b.GeneratedAt == Manifest?.GeneratedAt && !string.IsNullOrWhiteSpace(b.BuildStatus), token);

    public Task<(PublicCaseSummary[] Rows, int Pages)> ReadOperationsWindowAsync(
        int page, int total, CancellationToken token) =>
        ReadWindowAsync<PublicCaseSummary>("cases", page, total, token);

    public async Task<(PublicReportIndex[] Rows, int Pages)> ReadPressAsync(
        int page, int total, CancellationToken token)
    {
        var result = await ReadWindowAsync<PublicReportIndex>("reports", page, total, token);
        if (result.Rows.Any(r => r is null || !AdministrativeIdentity.Valid(r.Id) ||
                !AdministrativeIdentity.Valid(r.CaseId) || !AdministrativeIdentity.Valid(r.Agency) ||
                string.IsNullOrWhiteSpace(r.Title) || r.At == default) ||
            result.Rows.DistinctBy(r => r.Id).Count() != result.Rows.Length ||
            !result.Rows.SequenceEqual(result.Rows.OrderByDescending(r => r.At).ThenBy(r => r.Id, StringComparer.Ordinal)))
            throw new InvalidDataException("Invalid report registry.");
        return result;
    }

    private async Task<(T[] Rows, int Pages)> ReadWindowAsync<T>(string registry,
        int page, int total, CancellationToken token)
    {
        var index = await ReadBoundedAsync<PublicIndex>($"government/{registry}/index.json", 2 * 1024 * 1024,
            value => value.SchemaVersion == 1 && value.PageSize == 100 && value.Pages.Count <= 10_000 &&
                value.Pages.All(p => p is { Count: >= 1 and <= 100 }) &&
                value.Pages.Sum(p => p.Count) == value.Count, token);
        if (index.Count != total || page < 1 || page > Math.Max(1, index.Pages.Count))
            throw new InvalidDataException("Mismatched registry.");
        if (total == 0) return ([], 0);
        var partition = index.Pages[page - 1];
        var path = FormattableString.Invariant($"{registry}/pages/{page:D6}.json");
        if (partition.Path != path) throw new InvalidDataException("Invalid registry partition.");
        var rows = await ReadBoundedAsync<T[]>("government/" + path, 512 * 1024, _ => true, token);
        if (rows.Length != partition.Count) throw new InvalidDataException("Invalid registry count.");
        return (rows, index.Pages.Count);
    }

    public Task<PublicCase> ReadTraceAsync(string id, CancellationToken token)
    {
        if (!AdministrativeIdentity.Valid(id)) throw new InvalidDataException("Invalid trace ID.");
        return ReadBoundedAsync<PublicCase>($"government/cases/{id}.json", 1024 * 1024,
            item => item.Record.Id == id && item.Record.ApprovedForPublicRelease, token);
    }
}
