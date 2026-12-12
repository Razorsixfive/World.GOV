using World.GOV.Core;

namespace World.GOV.Web.Services;

public sealed partial class PortalDataService
{
    public bool HasFictionalRegister => Advertises(FictionalRegister.Path);

    public async Task<FictionalRegister?> GetFictionalRegisterAsync(CancellationToken token)
    {
        using var request = CancellationTokenSource.CreateLinkedTokenSource(token, PublicationLifetime);
        if (!HasFictionalRegister) return null;
        var index = await GetPostmortemIndexAsync(request.Token)
            ?? throw new InvalidDataException("Missing evidence directory.");
        var entries = index.Reports.ToDictionary(row => row.Id, StringComparer.Ordinal);
        return await ReadBoundedAsync<FictionalRegister>(FictionalRegister.Path, FictionalRegister.MaxBytes,
            value => value.ShapeError() is null && value.Bugs.SelectMany(b => b.Examples).All(e =>
                entries.TryGetValue(e.ReportId, out var entry) && entry.IncidentId == e.IncidentId), request.Token);
    }
}
