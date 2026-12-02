using World.GOV.Core;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed class HistoricalProjectionTests
{
    [Fact]
    public void MinimalFixtureUsesInclusiveStartAndExclusiveEndWithoutInventingLeadership()
    {
        var directory = Directory.CreateTempSubdirectory("worldgov-history-");
        try
        {
            var schemaPath = Directory.CreateDirectory(Path.Combine(directory.FullName, "schemas"));
            foreach (var source in Directory.EnumerateFiles(Path.Combine(ContentCatalog.FindRepositoryRoot(), "schemas"), "*.json"))
                File.Copy(source, Path.Combine(schemaPath.FullName, Path.GetFileName(source)));
            var catalog = ContentCatalog.Load(ContentFixture.Generate(directory.FullName, "minimal", 4202));
            Assert.Empty(ContentValidator.Validate(catalog));
            Assert.NotNull(catalog.FindHistoricalDataset("QAB"));
            var dataset = catalog.FindHistoricalDataset("QAA")!;
            var incidents = catalog.GetByCountry("QAA");
            HistoricalState State(string at) => HistoricalProjection.AsOf(dataset, incidents, Query(at));

            var before = State("1400-04-30");
            Assert.Equal("QAA-HIST-FIRST", Assert.Single(before.Periods).Period.Id);
            Assert.Equal("QAA-HIST-TRANSITION", Assert.Single(before.Next).Id);
            var exact = State("1400-05-01");
            var active = Assert.Single(exact.Periods);
            Assert.Equal("QAA-HIST-SECOND", active.Period.Id);
            Assert.Equal(HistoricalTiming.Throughout, active.Timing);
            Assert.Empty(active.Period.Leadership);
            Assert.Equal("SRC-QAA-FIXTURE-003", Assert.Single(active.Period.Evidence.Sources));
            Assert.Equal("QAA-1400-003", Assert.Single(active.Period.IncidentIds));
            Assert.Empty(exact.Previous);
            Assert.Empty(exact.Next);
            Assert.Equal(HistoricalTransitionTiming.Within, Assert.Single(exact.Transitions).Timing);
            Assert.Equal("QAA-HIST-TRANSITION", Assert.Single(State("1400-05-02").Previous).Id);

            var year = State("1400");
            Assert.Equal(2, year.Periods.Count);
            Assert.All(year.Periods, row => Assert.Equal(HistoricalTiming.Possible, row.Timing));
            Assert.False(year.HasPossibleCoverageGap);
            Assert.True(State("0899").HasPossibleCoverageGap);
            Assert.Empty(State("0899").Periods);
            var comparison = HistoricalProjection.Compare(dataset, incidents, Query("1400-04-30"), Query("1400-05-01"));
            Assert.Collection(comparison.Changes,
                row => { Assert.Equal(HistoricalTiming.Throughout, row.From); Assert.Null(row.To); },
                row => { Assert.Null(row.From); Assert.Equal(HistoricalTiming.Throughout, row.To); });
            Assert.Empty(HistoricalProjection.Compare(dataset, incidents, Query("1400"), Query("1400")).Changes);
        }
        finally { directory.Delete(recursive: true); }
    }

    [Fact]
    public void ImpreciseBoundariesAndOverlappingDisputedPeriodsKeepAllSupportedPossibilities()
    {
        var first = new HistoricalPeriod("A", "A", "A", Date(-10), Date(1),
            Evidence with { EvidenceStatus = "Disputed", Uncertainty = "Sources disagree." });
        var second = new HistoricalPeriod("B", "B", "B", Date(-5) with { Precision = "range", EndYear = -3 },
            Date(1, 7), Evidence);
        var approximate = new HistoricalPeriod("C", "C", "C", Date(-5) with { Precision = "approximate", Circa = true }, null, Evidence);
        var dataset = new HistoricalDataset { CountryId = "QAA", Periods = [approximate, second, first] };
        var early = HistoricalProjection.AsOf(dataset, [], Query("-0004"));
        Assert.Equal(["A", "B", "C"], early.Periods.Select(row => row.Period.Id));
        Assert.Equal(HistoricalTiming.Throughout, early.Periods[0].Timing);
        Assert.Equal("Disputed", early.Periods[0].Period.Evidence.EvidenceStatus);
        Assert.All(early.Periods.Skip(1), row => Assert.Equal(HistoricalTiming.Possible, row.Timing));

        var crossing = HistoricalProjection.AsOf(dataset, [], Query("0001"));
        Assert.True(crossing.HasPossibleCoverageGap);
        Assert.Equal(HistoricalTiming.Possible, crossing.Periods[0].Timing);
        Assert.Equal(HistoricalTiming.Possible, crossing.Periods[1].Timing);
        var justifiedOverlap = HistoricalProjection.AsOf(dataset, [], Query("-0002-01-01"));
        Assert.Equal(2, justifiedOverlap.Periods.Count(row => row.Timing == HistoricalTiming.Throughout));
    }

    [Fact]
    public void IncidentsUseCutoffsAndTransitionsRetainSameDayTiesAndUnknownCalendars()
    {
        var catalog = ContentCatalog.Load(ContentCatalog.FindRepositoryRoot());
        var incident = catalog.FindById("DK-1849-001")!;
        var day = Date(1849, 6, 5);
        var rows = new[]
        {
            incident with { Id = "Z", Date = day },
            incident with { Id = "A", Date = day },
            incident with { Id = "RANGE", Date = Date(1848) with { Precision = "range", EndYear = 1850 } },
            incident with { Id = "FUTURE", Date = Date(1850, 1, 1) },
            incident with { Id = "CALENDAR", Date = day with { Calendar = "julian" } },
            incident with { Id = "UNKNOWN", Date = day with { Precision = "unknown", StartYear = null, Month = null, Day = null } }
        };
        var dataset = new HistoricalDataset { CountryId = "DK", Transitions =
        [
            new("Z", "First tie", day, Evidence), new("A", "Second tie", day, Evidence),
            new("E", "Earlier", Date(1849, 5, 1), Evidence),
            new("U", "Unordered", day with { Calendar = "julian" }, Evidence)
        ] };
        var result = HistoricalProjection.AsOf(dataset, rows, Query("1849-06-05"));
        Assert.Equal(["RANGE", "A", "Z", "CALENDAR", "UNKNOWN"], result.Incidents.Select(row => row.Incident.Id));
        Assert.Equal(["A", "Z"], result.Incidents.Where(row => row.Timing == HistoricalTiming.Throughout).Select(row => row.Incident.Id));
        Assert.Equal("E", Assert.Single(result.Previous).Id);
        Assert.Equal(HistoricalTransitionTiming.Indeterminate, result.Transitions[^1].Timing);
        var later = HistoricalProjection.AsOf(dataset, rows, Query("1849-06-06"));
        Assert.Equal(["A", "Z"], later.Previous.Select(row => row.Id));
        var earlier = HistoricalProjection.AsOf(dataset, rows, Query("1849-05-31"));
        Assert.Equal(["A", "Z"], earlier.Next.Select(row => row.Id));
    }

    [Theory]
    [InlineData("-0004-02-29", true)]
    [InlineData("-0001-12-31", true)]
    [InlineData("0001-01-01", true)]
    [InlineData("0000", false)]
    [InlineData("-0000-01-01", false)]
    [InlineData("1900-02-29", false)]
    [InlineData("2000-02-29", true)]
    [InlineData("1849-06", false)]
    [InlineData("1849\n", false)]
    public void DateQueryPreservesSignedGregorianConvention(string value, bool valid)
    {
        Assert.Equal(valid, HistoricalQuery.TryParse(value, out var query));
        if (valid) Assert.Equal(value, query!.ToString());
    }

    private static HistoricalQuery Query(string value)
    {
        Assert.True(HistoricalQuery.TryParse(value, out var query));
        return query!;
    }

    private static HistoricalDate Date(int year, int? month = null, int? day = null) => new()
    {
        StartYear = year, Month = month, Day = day, Calendar = "gregorian", DisplayText = year.ToString(),
        Precision = day is not null ? "day" : month is not null ? "month" : "year"
    };

    private static readonly HistoricalContext Evidence = new()
    {
        Summary = "Synthetic evidence.", EvidenceStatus = "Documented", Sources = ["SRC-QAA-FIXTURE-001"]
    };
}
