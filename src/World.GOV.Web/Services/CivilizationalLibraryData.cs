using World.GOV.Core;

namespace World.GOV.Web.Services;

public sealed partial class PortalDataService
{
    public bool HasLibrary => Advertises(CivilizationalLibrary.Path);

    public async Task<(CivilizationalLibrary Library, IReadOnlyDictionary<string, PostmortemIndexEntry> Reports)?>
        GetLibraryAsync(CancellationToken token)
    {
        if (!HasLibrary) return null;
        using var request = CancellationTokenSource.CreateLinkedTokenSource(token, PublicationLifetime);
        var index = await GetPostmortemIndexAsync(request.Token)
            ?? throw new InvalidDataException("Missing achievement evidence index.");
        var reports = index.Reports.ToDictionary(row => row.Id, StringComparer.Ordinal);
        var library = await ReadBoundedAsync<CivilizationalLibrary>(CivilizationalLibrary.Path, CivilizationalLibrary.MaxBytes,
            value => value.ShapeError() is null && value.Achievements.All(a =>
                reports.TryGetValue(a.ReportId, out var report) && report.Kind == "Successful change"), request.Token);
        return (library, reports);
    }
}
