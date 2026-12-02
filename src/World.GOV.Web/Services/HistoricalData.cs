using System.Net.Http.Json;
using System.Text.Json;
using World.GOV.Core;

namespace World.GOV.Web.Services;

public sealed partial class PortalDataService
{
    private static readonly JsonSerializerOptions HistoryJsonOptions = new(JsonSerializerDefaults.Web)
    {
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true
    };

    public async Task<HistoricalDataset> GetHistoricalDatasetAsync(CountryDefinition country, CancellationToken cancellationToken)
    {
        var path = $"history/{country.Id}.json";
        if (Manifest?.Datasets.Contains(path, StringComparer.Ordinal) != true)
            return new HistoricalDataset { CountryId = country.Id };

        var dataset = await http.GetFromJsonAsync<HistoricalDataset>(Versioned($"data/{path}"), HistoryJsonOptions, cancellationToken);
        if (dataset is null || dataset.SchemaVersion != 1 || dataset.CountryId != country.Id ||
            dataset.Periods.Any(period => period is null || !HistoricalTime.IsValid(period.Start) ||
                period.EndExclusive is { } end && !HistoricalTime.IsValid(end) ||
                period.Institutions.Concat(period.Leadership).Any(claim => claim is null)) ||
            dataset.Transitions.Any(transition => transition is null || !HistoricalTime.IsValid(transition.Date)) ||
            dataset.Periods.Select(period => period.Id).Concat(dataset.Transitions.Select(transition => transition.Id))
                .Distinct(StringComparer.Ordinal).Count() != dataset.Periods.Count + dataset.Transitions.Count)
            throw new JsonException($"Invalid historical dataset for {country.Id}.");

        return dataset;
    }
}
