using System.Text.Json.Serialization;

namespace World.GOV.Core;

public sealed record HistoricalObservation(string Id, string VirtualId, string Title, HistoricalDate Date,
    IReadOnlyList<string> Countries, HistoricalContext Evidence, string Origin);

public sealed record HistoricalCompilerInput(int SchemaVersion, string CountryId, string? HistoryOrigin,
    HistoricalDataset History, IReadOnlyList<HistoricalObservation> Incidents, IReadOnlyList<HistoricalGraphEdge> Relationships,
    IReadOnlyList<RegistryPlace> Locations, IReadOnlyList<PublishedSourceExcerpt> Sources, bool ResourceLimit = false)
{
    public const int Version = 1;
    public const string Directory = "history/compiler-v1";
    public const int MaxBytes = 2 * 1024 * 1024;
    public const int MaxIncidents = 1024;
    public const int MaxRelationships = 2048;
    public const int MaxPeriods = 256;
    public const int MaxTransitions = 512;
    public const int MaxLocations = 256;
    public static string Path(string country) => $"{Directory}/{country}.json";

    public static HistoricalCompilerInput Limited(string country) =>
        new(Version, country, null, new() { CountryId = country }, [], [], [], [], true);

    public IEnumerable<HistoricalContext> Evidence() =>
        Incidents.Select(item => item.Evidence).Concat(Relationships.Select(item => item.Relationship!.Evidence))
            .Concat(HistoricalCompiler.PeriodEvidence(History.Periods)).Concat(History.Transitions.Select(item => item.Evidence));
}

[JsonConverter(typeof(JsonStringEnumConverter<CompilationTiming>))]
public enum CompilationTiming { Throughout, Possible, Indeterminate, Past, Within }

public sealed record CompiledRecord<T>(T Record, CompilationTiming Timing);
public sealed record HistoricalCompilationCoverage(bool HasPeriodRecords, bool PossiblePeriodGap,
    bool HasRelationshipRecords, bool ResourceLimit);

public sealed record HistoricalCompilation(int SchemaVersion, string CountryId, string At, string? HistoryOrigin,
    HistoricalCompilationCoverage Coverage, IReadOnlyList<CompiledRecord<HistoricalPeriod>> Periods,
    IReadOnlyList<CompiledRecord<HistoricalTransition>> Transitions, IReadOnlyList<CompiledRecord<HistoricalObservation>> Incidents,
    IReadOnlyList<CompiledRecord<HistoricalGraphEdge>> Relationships, IReadOnlyList<CompiledRecord<RegistryPlace>> IncidentLocations,
    IReadOnlyList<PublishedSourceExcerpt> Sources);

public sealed record HistoricalCompilationChange(string Section, string Id, CompilationTiming? From, CompilationTiming? To);
public sealed record HistoricalCompilationComparison(int SchemaVersion, HistoricalCompilation From, HistoricalCompilation To,
    IReadOnlyList<HistoricalCompilationChange> Changes);
public sealed record HistoricalDependencies(int SchemaVersion, string CountryId, string At,
    bool HasRelationshipRecords, bool ResourceLimit, IReadOnlyList<CompiledRecord<HistoricalGraphEdge>> Relationships,
    IReadOnlyList<PublishedSourceExcerpt> Sources);

public static class HistoricalCompiler
{
    public static HistoricalCompilation Compile(HistoricalCompilerInput input, HistoricalQuery query)
    {
        var state = HistoricalProjection.AsOf(input.History, [], query);
        var periods = state.Periods.Select(item => new CompiledRecord<HistoricalPeriod>(item.Period, Timing(item.Timing))).ToArray();
        var transitions = state.Transitions.Where(item => item.Timing != HistoricalTransitionTiming.Future)
            .Select(item => new CompiledRecord<HistoricalTransition>(item.Transition, item.Timing switch
            {
                HistoricalTransitionTiming.Past => CompilationTiming.Past,
                HistoricalTransitionTiming.Within => CompilationTiming.Within,
                _ => CompilationTiming.Indeterminate
            })).ToArray();
        var incidents = HistoricalProjection.SelectIncidents(input.Incidents, item => item.Date, item => item.Id, query)
            .Select(item => new CompiledRecord<HistoricalObservation>(item.Record, Timing(item.Timing))).ToArray();
        var relationships = Dependencies(input, query).Relationships;
        var incidentTimings = incidents.ToDictionary(item => item.Record.Id, item => item.Timing, StringComparer.Ordinal);
        var locations = input.Locations.Where(item => incidentTimings.ContainsKey(item.IncidentId))
            .OrderBy(item => item.IncidentId, StringComparer.Ordinal).ThenBy(item => item.GeographyId, StringComparer.Ordinal)
            .Select(item => new CompiledRecord<RegistryPlace>(item, incidentTimings[item.IncidentId])).ToArray();
        var evidence = PeriodEvidence(periods.Select(item => item.Record))
            .Concat(transitions.Select(item => item.Record.Evidence))
            .Concat(incidents.Select(item => item.Record.Evidence))
            .Concat(relationships.Select(item => item.Record.Relationship!.Evidence));
        return new(HistoricalCompilerInput.Version, input.CountryId, query.ToString(), input.HistoryOrigin,
            new(input.History.Periods.Count > 0, state.HasPossibleCoverageGap, input.Relationships.Count > 0, input.ResourceLimit),
            periods, transitions, incidents, relationships, locations, SelectSources(input, evidence));
    }

    public static HistoricalDependencies Dependencies(HistoricalCompilerInput input, HistoricalQuery query)
    {
        var relationships = input.Relationships.OrderBy(item => item.Id, StringComparer.Ordinal)
            .Select(item => (Record: item, Timing: RelationshipTiming(item.Relationship!.Period, query)))
            .Where(item => item.Timing.HasValue)
            .Select(item => new CompiledRecord<HistoricalGraphEdge>(item.Record, item.Timing!.Value)).ToArray();
        return new(HistoricalCompilerInput.Version, input.CountryId, query.ToString(), input.Relationships.Count > 0,
            input.ResourceLimit, relationships, SelectSources(input, relationships.Select(item => item.Record.Relationship!.Evidence)));
    }

    public static HistoricalCompilationComparison Compare(HistoricalCompilerInput left, HistoricalQuery from,
        HistoricalCompilerInput right, HistoricalQuery to)
    {
        var first = Compile(left, from);
        var second = Compile(right, to);
        // A resource cutoff cannot establish a record-level change.
        var changes = first.Coverage.ResourceLimit || second.Coverage.ResourceLimit ? [] : new[]
        {
            Changes("Periods", first.Periods, second.Periods, item => item.Id),
            Changes("Transitions", first.Transitions, second.Transitions, item => item.Id),
            Changes("Incidents", first.Incidents, second.Incidents, item => item.Id),
            Changes("Relationships", first.Relationships, second.Relationships, item => item.Id),
            Changes("IncidentLocations", first.IncidentLocations, second.IncidentLocations, item => $"{item.IncidentId}/{item.GeographyId}")
        }.SelectMany(group => group).ToArray();
        return new(HistoricalCompilerInput.Version, first, second, changes);
    }

    private static IEnumerable<HistoricalCompilationChange> Changes<T>(string section, IReadOnlyList<CompiledRecord<T>> first,
        IReadOnlyList<CompiledRecord<T>> second, Func<T, string> key)
    {
        var left = first.ToDictionary(item => key(item.Record), item => (CompilationTiming?)item.Timing, StringComparer.Ordinal);
        var right = second.ToDictionary(item => key(item.Record), item => (CompilationTiming?)item.Timing, StringComparer.Ordinal);
        return left.Keys.Union(right.Keys, StringComparer.Ordinal).Order(StringComparer.Ordinal)
            .Select(id => new HistoricalCompilationChange(section, id, left.GetValueOrDefault(id), right.GetValueOrDefault(id)))
            .Where(item => item.From != item.To);
    }

    internal static IEnumerable<HistoricalContext> PeriodEvidence(IEnumerable<HistoricalPeriod> periods) =>
        periods.SelectMany(period => period.Institutions.Concat(period.Leadership).Select(claim => claim.Evidence).Prepend(period.Evidence));

    internal static PublishedSourceExcerpt[] SelectSources(HistoricalCompilerInput input, IEnumerable<HistoricalContext> evidence)
    {
        var wanted = evidence.SelectMany(item => item.Sources).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return input.Sources.Where(item => wanted.Contains(item.Id)).OrderBy(item => item.Id, StringComparer.Ordinal).ToArray();
    }

    private static CompilationTiming Timing(HistoricalTiming? timing) => timing switch
    {
        HistoricalTiming.Throughout => CompilationTiming.Throughout,
        HistoricalTiming.Possible => CompilationTiming.Possible,
        _ => CompilationTiming.Indeterminate
    };

    private static CompilationTiming? RelationshipTiming(HistoricalDate date, HistoricalQuery query)
    {
        if (HistoricalTime.Bounds(date) is not { } applicable) return CompilationTiming.Indeterminate;
        var (first, last) = query.Bounds;
        if (applicable.First > last || applicable.Last < first) return null;
        return date.Precision is "day" or "range" && !date.Circa && applicable.First <= first && applicable.Last >= last
            ? CompilationTiming.Throughout : CompilationTiming.Possible;
    }
}
