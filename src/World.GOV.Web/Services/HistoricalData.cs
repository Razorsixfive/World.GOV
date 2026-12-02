using World.GOV.Core;

namespace World.GOV.Web.Services;

public sealed partial class PortalDataService
{
    public Task<HistoricalDataset> GetHistoricalDatasetAsync(string country, CancellationToken cancellationToken)
    {
        var path = $"history/{country}.json";
        if (!SafeCountryId(country) || !Advertises(path))
            return Task.FromResult(new HistoricalDataset { CountryId = country });

        return ReadAsync<HistoricalDataset>(path, cancellationToken, dataset => dataset.SchemaVersion == 1 && dataset.CountryId == country &&
            dataset.Periods.All(period => period is not null && HistoricalTime.IsValid(period.Start) &&
                (period.EndExclusive is not { } end || HistoricalTime.IsValid(end)) &&
                period.Institutions.Concat(period.Leadership).All(claim => claim is not null)) &&
            dataset.Transitions.All(transition => transition is not null && HistoricalTime.IsValid(transition.Date)) &&
            dataset.Periods.Select(period => period.Id).Concat(dataset.Transitions.Select(transition => transition.Id))
                .Distinct(StringComparer.Ordinal).Count() == dataset.Periods.Count + dataset.Transitions.Count);
    }
}
