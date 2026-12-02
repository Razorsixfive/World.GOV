using World.GOV.Core;
using World.GOV.Tooling;

namespace World.GOV.Mcp;

internal sealed partial class Workspace
{
    private (string Country, IReadOnlyList<ValidationIssue> Issues)? _countryValidation;

    private static ToolParameter DateParameter(string name) =>
        new(name, "A year, month or day in YYYY, YYYY-MM or YYYY-MM-DD format. Prefix BCE years with a minus sign.", Required: true);

    private static HistoricalQuery Date(ToolArguments args, string name) =>
        HistoricalQuery.TryParse(args.Text(name), out var query) ? query :
            throw new ToolInputException("invalid_date", $"{name} must be a valid signed historical year, month or date. There is no year zero.");

    private (HistoricalDataset Dataset, IReadOnlyCollection<GovernmentIncident> Incidents) HistoricalInput(
        ToolArguments args, CancellationToken token)
    {
        var catalog = Catalog(token);
        var country = Country(catalog, args.Text("country"))!;
        if (ContentIssues(catalog, country.Id, token).Any(issue => issue.Severity == "ERROR"))
            throw new ToolInputException("invalid_content", "The historical input has validation errors. Use validate_content for findings.");
        return (catalog.FindHistoricalDataset(country.Id) ?? new HistoricalDataset { CountryId = country.Id }, catalog.GetByCountry(country.Id));
    }

    private object Project(ToolArguments args, CancellationToken token)
    {
        var query = Date(args, "at");
        var (dataset, incidents) = HistoricalInput(args, token);
        var state = HistoricalProjection.AsOf(dataset, incidents, query);
        var section = args.Text("section") ?? "periods";
        var page = section switch
        {
            "incidents" => Page(state.Incidents, args, row => new
            {
                row.Incident.Id, row.Incident.Title, row.Incident.Date, row.Timing, sourceIds = row.Incident.Historical.Sources
            }),
            "transitions" => Page(state.Transitions, args, row => row),
            "previous" => Page(state.Previous, args, row => row),
            "next" => Page(state.Next, args, row => row),
            _ => Page(state.Periods, args, row => row)
        };
        return new
        {
            country = dataset.CountryId, at = state.Query.ToString(), state.HasPossibleCoverageGap,
            arrangementUnknown = state.Periods.Count == 0,
            counts = new { periods = state.Periods.Count, incidents = state.Incidents.Count, transitions = state.Transitions.Count,
                previous = state.Previous.Count, next = state.Next.Count },
            section, page
        };
    }

    private object Compare(ToolArguments args, CancellationToken token)
    {
        var from = Date(args, "from");
        var to = Date(args, "to");
        var (dataset, incidents) = HistoricalInput(args, token);
        var comparison = HistoricalProjection.Compare(dataset, incidents, from, to);
        return new
        {
            country = dataset.CountryId,
            from = new { at = from.ToString(), comparison.From.HasPossibleCoverageGap, arrangementUnknown = comparison.From.Periods.Count == 0 },
            to = new { at = to.ToString(), comparison.To.HasPossibleCoverageGap, arrangementUnknown = comparison.To.Periods.Count == 0 },
            changes = Page(comparison.Changes, args, row => new
            {
                row.Period.Id, row.Period.Name, row.Period.Arrangement, row.From, row.To,
                row.Period.Evidence.EvidenceStatus, row.Period.Evidence.Uncertainty, sourceIds = row.Period.Evidence.Sources
            })
        };
    }

    private object Validate(ToolArguments args, CancellationToken token)
    {
        var catalog = Catalog(token);
        var country = Country(catalog, args.Text("country"))?.Id;
        Patterns(token);
        var issues = ContentIssues(catalog, country, token).Concat(_patternIssues!)
            .OrderBy(row => row.Severity, StringComparer.Ordinal).ThenBy(row => row.Code, StringComparer.Ordinal)
            .ThenBy(row => row.FilePath, StringComparer.Ordinal).ToArray();
        var checks = issues.ToLookup(Check);
        var filter = args.Text("check");
        var errors = issues.Count(row => row.Severity == "ERROR");
        return new
        {
            country,
            scope = country is null ? "authored catalog and pattern structure" : "selected incidents and history, plus shared catalog checks and pattern structure",
            valid = errors == 0,
            errors,
            warnings = issues.Count(row => row.Severity == "WARNING"),
            checks = new
            {
                workspace = Status(checks["workspace"]),
                structure = Status(checks["structure"]),
                semantic = Status(checks["semantic"]),
                reference = Status(checks["reference"]),
                duplicate = Status(checks["duplicate"]),
                editorialCompleteness = new { automatedChecks = Status(checks["editorial"]), humanReview = "required" },
                historicalSourceVerification = "requiresHumanReview",
                maintainerApproval = "requiresHumanReview"
            },
            findings = Page(filter is null ? issues : checks[filter], args, row => new
            {
                row.Severity, row.Code, row.RecordId, path = row.FilePath, row.Field, message = Excerpt(row.Message, 1500),
                check = Check(row), suggestedAction = SuggestedAction(row)
            })
        };

        string Status(IEnumerable<ValidationIssue> rows)
        {
            if (rows.Any(row => row.Severity == "ERROR")) return "failed";
            if (checks["workspace"].Any() || checks["structure"].Any()) return "incomplete";
            return rows.Any() ? "findings" : "passed";
        }
    }

    private IReadOnlyList<ValidationIssue> ContentIssues(ContentCatalog catalog, string? country, CancellationToken token)
    {
        if (country is null)
            return _validation ??= ContentValidator.Validate(catalog, cancellationToken: token, includeLoadLocations: true);
        if (_countryValidation is { } cached && cached.Country == country) return cached.Issues;
        var issues = ContentValidator.Validate(catalog, country, token, includeLoadLocations: true);
        _countryValidation = (country, issues);
        return issues;
    }

    private static string Check(ValidationIssue issue) => issue.Check ?? issue.Code switch
    {
        "GOVDATA003" or "GOVDATA004" or "GOVDATA005" or "GOVDATA012" or "GOVDATA013" or "GOVDATA033" or "GOVDATA036" or "GOVI18N002" => "duplicate",
        "GOVDATA015" or "GOVDATA017" or "GOVDATA027" or "GOVDATA028" or "GOVDATA037" or "GOVDATA038" => "reference",
        "GOVDATA023" or "GOVDATA032" => "editorial",
        "GOVDATA002" or "GOVI18N001" => "workspace",
        _ => "semantic"
    };

    private static string? SuggestedAction(ValidationIssue issue) => Check(issue) switch
    {
        "workspace" => "Check that the required authored input is present and readable.",
        "structure" => "Check the record against the relevant schema or format resource.",
        "reference" => "Use discovery to confirm that the target ID exists and belongs to the expected country.",
        "duplicate" => "Check the stable IDs and manifest for repeated records.",
        "editorial" => "Review the evidence label, source references and uncertainty against the editorial policy.",
        _ => null
    };
}
