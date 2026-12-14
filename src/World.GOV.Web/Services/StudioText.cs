using System.Text.Json;
using System.Text.Json.Serialization;
using World.GOV.Core;

namespace World.GOV.Web.Services;

internal static class StudioText
{
    internal static readonly Dictionary<string, string> Danish = JsonSerializer.Deserialize<Dictionary<string, string>>(
        typeof(StudioText).Assembly.GetManifestResourceStream("studio.da")!)!;
}

public sealed partial class PortalDataService
{
    public async Task<StudioIndex> StudioAsync(CancellationToken token)
    {
        using var response = await http.GetAsync(Versioned("data/studio-v1.json"), HttpCompletionOption.ResponseHeadersRead, token);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(token);
        var bytes = new byte[StudioIndex.Limit + 1];
        var length = await stream.ReadAtLeastAsync(bytes, bytes.Length, false, token);
        if (length > StudioIndex.Limit) throw new InvalidDataException();
        var index = JsonSerializer.Deserialize<StudioIndex>(bytes.AsSpan(0, length), new JsonSerializerOptions(CatalogJsonOptions)
        { MaxDepth = 8, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, PropertyNameCaseInsensitive = false });
        if (index is not { Format: 1 } || index.PublicationId != Manifest?.PublicationId ||
            index.Countries.Length == 0 || !index.Countries.Order().SequenceEqual(Manifest.Countries.Order()) ||
            index.Countries.Any(c => !SafeCountryId(c)) ||
            index.Incidents.Any(i => i is null || i.SchemaVersion is not (1 or 2) || !index.Countries.Contains(i.Country) ||
                !System.Text.RegularExpressions.Regex.IsMatch(i.Id, @"\A[A-Z]{2,3}-[0-9]{4}-[0-9]{3,}\z")) ||
            index.Achievements.Any(a => a is null || a.Id is null || a.ReportId is null) ||
            index.Sources.Concat(index.Periods).Concat(index.Reports).Any(s => s is null || !index.Countries.Contains(s.Country)) ||
            index.Incidents.Select(i => i.Id).Distinct().Count() != index.Incidents.Length ||
            index.Sources.Select(s => s.Id).Distinct().Count() != index.Sources.Length)
            throw new InvalidDataException();
        return index;
    }
}
