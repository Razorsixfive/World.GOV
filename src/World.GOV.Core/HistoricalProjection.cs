using System.Globalization;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace World.GOV.Core;

public sealed record HistoricalDataset
{
    [JsonRequired]
    public int SchemaVersion { get; init; } = 1;
    public required string CountryId { get; init; }
    [JsonRequired]
    public IReadOnlyList<HistoricalPeriod> Periods { get; init; } = [];
    [JsonRequired]
    public IReadOnlyList<HistoricalTransition> Transitions { get; init; } = [];
}

public sealed record HistoricalClaim(string Name, HistoricalContext Evidence);

public sealed record HistoricalPeriod(string Id, string Name, string Arrangement, HistoricalDate Start,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.Never)] HistoricalDate? EndExclusive, HistoricalContext Evidence)
{
    public IReadOnlyList<HistoricalClaim> Institutions { get; init; } = [];
    public IReadOnlyList<HistoricalClaim> Leadership { get; init; } = [];
    public IReadOnlyList<string> IncidentIds { get; init; } = [];
}

public sealed record HistoricalTransition(string Id, string Name, HistoricalDate Date, HistoricalContext Evidence)
{
    public string? FromPeriodId { get; init; }
    public string? ToPeriodId { get; init; }
    public IReadOnlyList<string> IncidentIds { get; init; } = [];
}

public sealed partial record HistoricalQuery
{
    private HistoricalQuery(int year, int? month, int? day) => (Year, Month, Day) = (year, month, day);

    public int Year { get; }
    public int? Month { get; }
    public int? Day { get; }

    public static bool TryParse(string? value, [NotNullWhen(true)] out HistoricalQuery? query)
    {
        query = null;
        if (value is null || value.Length is < 4 or > 11) return false;
        var match = QueryPattern().Match(value);
        if (!match.Success) return false;
        var year = int.Parse(match.Groups["year"].ValueSpan, CultureInfo.InvariantCulture);
        if (year == 0) return false;
        int? month = null;
        int? day = null;
        if (match.Groups["month"].Success)
        {
            month = int.Parse(match.Groups["month"].ValueSpan, CultureInfo.InvariantCulture);
            day = int.Parse(match.Groups["day"].ValueSpan, CultureInfo.InvariantCulture);
            if (month is < 1 or > 12 || day < 1 || day > HistoricalTime.DaysInMonth(year, month.Value)) return false;
        }
        query = new HistoricalQuery(year, month, day);
        return true;
    }

    public override string ToString()
    {
        var year = FormattableString.Invariant($"{Year:D4}");
        return Month is null ? year : FormattableString.Invariant($"{year}-{Month:D2}-{Day:D2}");
    }

    internal (int First, int Last) Bounds => (HistoricalTime.Key(Year, Month ?? 1, Day ?? 1),
        HistoricalTime.Key(Year, Month ?? 12, Day ?? 31));

    [GeneratedRegex(@"\A(?<year>-?[0-9]{4})(?:-(?<month>[0-9]{2})-(?<day>[0-9]{2}))?\z", RegexOptions.CultureInvariant)]
    private static partial Regex QueryPattern();
}

public static class HistoricalTime
{
    internal static int Key(int year, int month, int day) => year * 10000 + month * 100 + day;

    internal static int DaysInMonth(int year, int month) => DateTime.DaysInMonth(Math.Abs(year), month);

    public static bool IsValid(HistoricalDate date)
    {
        if (date.StartYear is 0 or < -9999 or > 9999 || date.EndYear is 0 or < -9999 or > 9999 ||
            date.EndYear < date.StartYear || date.Month is < 1 or > 12 || date.Day is < 1 or > 31 ||
            date.Day is not null && date.Month is null || string.IsNullOrWhiteSpace(date.Calendar) ||
            string.IsNullOrWhiteSpace(date.DisplayText)) return false;

        var shape = date.Precision switch
        {
            "day" => date.StartYear is not null && date.Day is not null && date.EndYear is null,
            "month" => date.StartYear is not null && date.Month is not null && date.Day is null && date.EndYear is null,
            "year" => date.StartYear is not null && date.Month is null && date.EndYear is null,
            "range" => date.StartYear is not null && date.EndYear is not null,
            "approximate" => date.StartYear is not null,
            "unknown" => date.StartYear is null && date.Month is null && date.EndYear is null,
            _ => false
        };
        return shape && (!date.Calendar.Equals("gregorian", StringComparison.OrdinalIgnoreCase) ||
            date.Day is not int day || day <= DaysInMonth(date.StartYear!.Value, date.Month!.Value));
    }

    public static (int First, int Last)? Bounds(HistoricalDate date)
    {
        // A nominal circa date supplies no defensible tolerance. An explicit range supplies bounds.
        if (!IsValid(date) || !date.Calendar.Equals("gregorian", StringComparison.OrdinalIgnoreCase) ||
            date.StartYear is not int year || (date.Circa || date.Precision == "approximate") && date.EndYear is null)
            return null;
        var first = Key(year, date.Month ?? 1, date.Day ?? 1);
        var last = date.EndYear is int end ? Key(end, 12, 31) : date.Month is int month
            ? Key(year, month, date.Day ?? DaysInMonth(year, month)) : Key(year, 12, 31);
        return (first, last);
    }

    public static string? NavigationDate(HistoricalDate date)
    {
        if (Bounds(date) is null) return null;
        return date.Precision == "day"
            ? FormattableString.Invariant($"{date.StartYear:D4}-{date.Month:D2}-{date.Day:D2}")
            : FormattableString.Invariant($"{date.StartYear:D4}");
    }

    public static bool Overlaps(HistoricalDate date, HistoricalQuery query) =>
        Bounds(date) is { } bounds && bounds.First <= query.Bounds.Last && bounds.Last >= query.Bounds.First;
}

public enum HistoricalTiming { Throughout, Possible }
public enum HistoricalTransitionTiming { Past, Within, Future, Indeterminate }

public sealed record ProjectedPeriod(HistoricalPeriod Period, HistoricalTiming Timing);
public sealed record ProjectedIncident(GovernmentIncident Incident, HistoricalTiming Timing);
public sealed record ProjectedTransition(HistoricalTransition Transition, HistoricalTransitionTiming Timing);
public sealed record HistoricalState(HistoricalQuery Query, IReadOnlyList<ProjectedPeriod> Periods,
    bool HasPossibleCoverageGap, IReadOnlyList<ProjectedIncident> Incidents, IReadOnlyList<ProjectedTransition> Transitions,
    IReadOnlyList<HistoricalTransition> Previous, IReadOnlyList<HistoricalTransition> Next);
public sealed record HistoricalPeriodChange(HistoricalPeriod Period, HistoricalTiming? From, HistoricalTiming? To);
public sealed record HistoricalComparison(HistoricalState From, HistoricalState To, IReadOnlyList<HistoricalPeriodChange> Changes);

public static class HistoricalProjection
{
    public static HistoricalState AsOf(HistoricalDataset dataset, IEnumerable<GovernmentIncident> incidents, HistoricalQuery query)
    {
        var (first, last) = query.Bounds;
        var periods = new List<ProjectedPeriod>();
        var coverage = new List<(int Start, int End)>();
        foreach (var period in dataset.Periods.OrderBy(item => HistoricalTime.Bounds(item.Start)?.First ?? int.MaxValue)
                     .ThenBy(item => item.Id, StringComparer.Ordinal))
        {
            var start = HistoricalTime.Bounds(period.Start) ?? (int.MinValue, int.MaxValue);
            var end = period.EndExclusive is null ? (int.MaxValue, int.MaxValue)
                : HistoricalTime.Bounds(period.EndExclusive) ?? (int.MinValue, int.MaxValue);
            if (start.Item1 > last || end.Item2 <= first) continue;
            periods.Add(new(period, start.Item2 <= first && end.Item1 > last
                ? HistoricalTiming.Throughout : HistoricalTiming.Possible));
            if (start.Item2 < end.Item1) coverage.Add((start.Item2, end.Item1));
        }

        var coveredUntil = first;
        foreach (var (start, end) in coverage.OrderBy(span => span.Start))
        {
            if (start > coveredUntil) break;
            coveredUntil = Math.Max(coveredUntil, end);
        }

        var pastIncidents = SelectIncidents(incidents, item => item.Date, item => item.Id, query)
            .Select(item => new ProjectedIncident(item.Record, item.Timing ?? HistoricalTiming.Possible)).ToArray();

        var transitions = dataset.Transitions.Select(item => (Transition: item, Bounds: HistoricalTime.Bounds(item.Date)))
            .OrderBy(item => item.Bounds?.First ?? int.MaxValue)
            .ThenBy(item => item.Transition.Id, StringComparer.Ordinal)
            .Select(item => new ProjectedTransition(item.Transition, item.Bounds switch
            {
                null => HistoricalTransitionTiming.Indeterminate,
                { Last: var end } when end < first => HistoricalTransitionTiming.Past,
                { First: var start } when start > last => HistoricalTransitionTiming.Future,
                _ => HistoricalTransitionTiming.Within
            })).ToArray();

        var previous = transitions.Where(item => item.Timing == HistoricalTransitionTiming.Past)
            .Select(item => item.Transition).ToArray();
        var next = transitions.Where(item => item.Timing == HistoricalTransitionTiming.Future)
            .Select(item => item.Transition).ToArray();
        // Keep candidates that could be nearest. Overlapping date windows cannot be ranked with certainty.
        var latestEarlierStart = previous.Select(item => HistoricalTime.Bounds(item.Date)!.Value.First).DefaultIfEmpty().Max();
        var earliestLaterEnd = next.Select(item => HistoricalTime.Bounds(item.Date)!.Value.Last).DefaultIfEmpty().Min();
        return new(query, periods, coveredUntil <= last, pastIncidents, transitions,
            previous.Where(item => HistoricalTime.Bounds(item.Date)!.Value.Last >= latestEarlierStart).ToArray(),
            next.Where(item => HistoricalTime.Bounds(item.Date)!.Value.First <= earliestLaterEnd).ToArray());
    }

    internal static IEnumerable<(T Record, HistoricalTiming? Timing)> SelectIncidents<T>(IEnumerable<T> incidents,
        Func<T, HistoricalDate> date, Func<T, string> id, HistoricalQuery query)
    {
        var (first, last) = query.Bounds;
        return incidents.Select(item => (Record: item, Bounds: HistoricalTime.Bounds(date(item))))
            .Where(item => item.Bounds is null || item.Bounds.Value.First <= last)
            .OrderBy(item => item.Bounds?.First ?? int.MaxValue)
            .ThenBy(item => id(item.Record), StringComparer.Ordinal)
            .Select(item => (item.Record, item.Bounds is null ? (HistoricalTiming?)null :
                item.Bounds.Value.Last <= first ? HistoricalTiming.Throughout : HistoricalTiming.Possible));
    }

    public static HistoricalComparison Compare(HistoricalDataset dataset, IEnumerable<GovernmentIncident> incidents,
        HistoricalQuery from, HistoricalQuery to)
    {
        var rows = incidents.ToArray();
        var left = AsOf(dataset, rows, from);
        var right = AsOf(dataset, rows, to);
        var leftById = left.Periods.ToDictionary(item => item.Period.Id, StringComparer.Ordinal);
        var rightById = right.Periods.ToDictionary(item => item.Period.Id, StringComparer.Ordinal);
        var changes = leftById.Keys.Union(rightById.Keys).Order(StringComparer.Ordinal)
            .Select(id => new HistoricalPeriodChange((leftById.GetValueOrDefault(id) ?? rightById[id]).Period,
                leftById.GetValueOrDefault(id)?.Timing, rightById.GetValueOrDefault(id)?.Timing))
            .Where(item => item.From != item.To).ToArray();
        return new(left, right, changes);
    }
}
