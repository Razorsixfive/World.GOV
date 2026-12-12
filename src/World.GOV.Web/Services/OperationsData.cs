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
            rows.DistinctBy(a => a.Id).Count() == rows.Length, token);

    public async Task<(PublicCaseSummary[] Rows, int Pages)> ReadOperationsWindowAsync(
        int page, int total, CancellationToken token)
    {
        var index = await ReadBoundedAsync<PublicIndex>("government/cases/index.json", 2 * 1024 * 1024,
            value => value.SchemaVersion == 1 && value.PageSize == 100 && value.Pages.Count <= 10_000 &&
                value.Pages.All(p => p is { Count: >= 1 and <= 100 }) &&
                value.Pages.Sum(p => p.Count) == value.Count, token);
        if (index.Count != total || page < 1 || page > Math.Max(1, index.Pages.Count))
            throw new InvalidDataException("Mismatched case registry.");
        if (total == 0) return ([], 0);
        var partition = index.Pages[page - 1];
        var path = FormattableString.Invariant($"cases/pages/{page:D6}.json");
        if (partition.Path != path) throw new InvalidDataException("Invalid case partition.");
        var rows = await ReadBoundedAsync<PublicCaseSummary[]>("government/" + path, 512 * 1024,
            values => values.Length == partition.Count, token);
        return (rows, index.Pages.Count);
    }

    public Task<PublicCase> ReadTraceAsync(string id, CancellationToken token)
    {
        if (!AdministrativeIdentity.Valid(id)) throw new InvalidDataException("Invalid trace ID.");
        return ReadBoundedAsync<PublicCase>($"government/cases/{id}.json", 1024 * 1024,
            item => item.Record.Id == id && item.Record.ApprovedForPublicRelease, token);
    }
}
