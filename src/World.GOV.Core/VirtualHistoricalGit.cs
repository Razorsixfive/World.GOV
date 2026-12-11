namespace World.GOV.Core;

public sealed record VirtualHistoricalResult<T>(int SchemaVersion, string Domain, string CountryId, bool ResourceLimit,
    IReadOnlyList<T> Records, IReadOnlyList<PublishedSourceExcerpt> Sources);

public sealed record VirtualHistoricalTag(string Id, string Kind, string Name, HistoricalDate Date, HistoricalContext Evidence, string Origin);
public sealed record VirtualHistoricalOperation(string Id, string Operation, HistoricalGraphEdge Edge);
public sealed record HistoricalObservationCandidate(string Id, string Kind, string Name, HistoricalDate Date, HistoricalContext Evidence, string Origin);
public sealed record HistoricalBisectResult(int SchemaVersion, string Domain, string CountryId, HistoricalNodeRef Target, bool ResourceLimit,
    IReadOnlyList<HistoricalObservationCandidate> EarliestSupported, IReadOnlyList<HistoricalObservationCandidate> Unranked,
    IReadOnlyList<PublishedSourceExcerpt> Sources);

public static class VirtualHistoricalGit
{
    public const string Domain = "VirtualHistorical";

    public static VirtualHistoricalResult<HistoricalObservation> Log(HistoricalCompilerInput input, string? id = null)
    {
        var records = input.Incidents.Where(item => id is null || item.Id == id || item.VirtualId == id)
            .OrderBy(item => HistoricalTime.Bounds(item.Date)?.First ?? int.MaxValue)
            .ThenBy(item => item.Id, StringComparer.Ordinal).ToArray();
        return Result(input, records, records.Select(item => item.Evidence));
    }

    public static VirtualHistoricalResult<VirtualHistoricalTag> Tags(HistoricalCompilerInput input)
    {
        var records = input.History.Periods.Select(item => new VirtualHistoricalTag(item.Id, "Period", item.Name, item.Start, item.Evidence, input.HistoryOrigin!))
            .Concat(input.History.Transitions.Select(item =>
                new VirtualHistoricalTag(item.Id, "Transition", item.Name, item.Date, item.Evidence, input.HistoryOrigin!)))
            .OrderBy(item => HistoricalTime.Bounds(item.Date)?.First ?? int.MaxValue).ThenBy(item => item.Id, StringComparer.Ordinal).ToArray();
        return Result(input, records, records.Select(item => item.Evidence));
    }

    public static VirtualHistoricalResult<VirtualHistoricalOperation> Operations(HistoricalCompilerInput input, string operation)
    {
        if (operation is not ("Fork" or "Merge" or "Revert" or "CherryPick"))
            throw new ArgumentException("Unknown virtual relationship operation.", nameof(operation));
        var records = input.Relationships.Where(item =>
                item.Relationship is { } relationship && relationship.VirtualOperation == operation && relationship.HasValidVirtualOperation())
            .OrderBy(item => item.Id, StringComparer.Ordinal)
            .Select(item => new VirtualHistoricalOperation($"VIRTUAL-{operation}-{item.Id}", operation, item)).ToArray();
        return Result(input, records, records.Select(item => item.Edge.Relationship!.Evidence));
    }

    public static HistoricalBisectResult Bisect(HistoricalCompilerInput input, HistoricalNodeRef target)
    {
        if (!target.IsValid || target.Kind == "Country" && target.Id != input.CountryId)
            throw new ArgumentException("Select a typed historical node in the chosen country scope.", nameof(target));
        var wholeCountry = target.Kind == "Country";
        var candidates = Log(input).Records.Where(item => wholeCountry || target == new HistoricalNodeRef("Incident", item.Id))
            .Select(item => new HistoricalObservationCandidate(item.Id, "Incident", item.Title, item.Date, item.Evidence, item.Origin))
            .Concat(Tags(input).Records.Where(item => wholeCountry || target.Kind == "ConstitutionalPeriod" && item.Id == target.Id)
                .Select(item => new HistoricalObservationCandidate(item.Id, item.Kind, item.Name, item.Date, item.Evidence, item.Origin)))
            .Concat(input.Relationships.Where(item => wholeCountry || target == item.From.Reference || target == item.To.Reference)
                .Select(item => new HistoricalObservationCandidate(item.Id, "Relationship", item.Type, item.Relationship!.Period,
                    item.Relationship.Evidence, item.Origin)))
            .Select(item => (Record: item, Bounds: HistoricalTime.Bounds(item.Date)))
            .OrderBy(item => item.Bounds?.First ?? int.MaxValue).ThenBy(item => item.Record.Id, StringComparer.Ordinal).ToArray();

        var supported = candidates.Where(item => item.Bounds.HasValue && item.Record.Evidence.EvidenceStatus == "Documented").ToArray();
        var earliestEnd = supported.Length == 0 ? int.MinValue : supported.Min(item => item.Bounds!.Value.Last);
        var earliest = supported.Where(item => item.Bounds!.Value.First <= earliestEnd).Select(item => item.Record).ToArray();
        var unranked = candidates.Where(item => !item.Bounds.HasValue || item.Record.Evidence.EvidenceStatus != "Documented")
            .Select(item => item.Record).ToArray();
        return new(HistoricalCompilerInput.Version, Domain, input.CountryId, target, input.ResourceLimit, earliest, unranked,
            HistoricalCompiler.SelectSources(input, earliest.Concat(unranked).Select(item => item.Evidence)));
    }

    private static VirtualHistoricalResult<T> Result<T>(HistoricalCompilerInput input, IReadOnlyList<T> records,
        IEnumerable<HistoricalContext> evidence) =>
        new(HistoricalCompilerInput.Version, Domain, input.CountryId, input.ResourceLimit, records,
            HistoricalCompiler.SelectSources(input, evidence));
}
