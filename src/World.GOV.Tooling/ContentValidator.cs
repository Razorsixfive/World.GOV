using System.Text.RegularExpressions;
using World.GOV.Core;

namespace World.GOV.Tooling;

public static partial class ContentValidator
{
    public static IReadOnlyList<ValidationIssue> ValidateGeography(ContentCatalog catalog)
    {
        try
        {
            TerritorialRegistry.Load(catalog);
            return [];
        }
        catch (Exception exception) when (exception is IOException or InvalidDataException or System.Text.Json.JsonException or UnauthorizedAccessException)
        {
            return [new("ERROR", "GOVDATA060", exception.Message, "geography/registry.json")];
        }
    }

    private static readonly HashSet<string> EvidenceStatuses = new(StringComparer.OrdinalIgnoreCase)
        { "Documented", "Interpretive", "Uncertain", "Disputed" };
    private static readonly HashSet<string> DiagnosticSeverities = new(StringComparer.OrdinalIgnoreCase)
        { "CRITICAL", "WARNING", "INFO" };
    private static readonly HashSet<string> DatePrecisions = new(StringComparer.OrdinalIgnoreCase)
        { "day", "month", "year", "range", "approximate", "unknown" };

    public static IReadOnlyList<ValidationIssue> Validate(ContentCatalog catalog, string? countryId = null,
        CancellationToken cancellationToken = default, bool includeLoadLocations = false)
    {
        if (countryId is not null && catalog.FindCountry(countryId) is null)
            throw new ArgumentException($"Unknown country {countryId}.");

        var issues = new List<ValidationIssue>();
        var translationIssues = WebsiteTranslations.Validate(catalog.WebsiteLocales);
        issues.AddRange(includeLoadLocations
            ? translationIssues.Select(issue => issue with { RecordId = Path.GetFileNameWithoutExtension(issue.FilePath) })
            : translationIssues);
        issues.AddRange(includeLoadLocations ? catalog.LoadIssues :
            catalog.LoadErrors.Select(error => new ValidationIssue("ERROR", "GOVDATA001", error)));

        void SetRecordId(int start, string id)
        {
            if (!includeLoadLocations) return;
            for (var index = start; index < issues.Count; index++)
                issues[index] = issues[index] with { RecordId = id };
        }

        if (catalog.Countries.Count == 0)
            issues.Add(new ValidationIssue("ERROR", "GOVDATA002", "No valid country manifests were found."));

        foreach (var duplicate in catalog.Countries.GroupBy(country => country.Id, StringComparer.OrdinalIgnoreCase).Where(group => group.Count() > 1))
            issues.Add(new ValidationIssue("ERROR", "GOVDATA003", $"Duplicate country id: {duplicate.Key}")
                { RecordId = includeLoadLocations ? duplicate.Key : null });
        foreach (var duplicate in catalog.Countries.GroupBy(country => country.Slug, StringComparer.OrdinalIgnoreCase).Where(group => group.Count() > 1))
            issues.Add(new ValidationIssue("ERROR", "GOVDATA004", $"Duplicate country slug: {duplicate.Key}"));
        foreach (var duplicate in catalog.Incidents.GroupBy(incident => incident.Id, StringComparer.OrdinalIgnoreCase).Where(group => group.Count() > 1))
            issues.Add(new ValidationIssue("ERROR", "GOVDATA005", $"Duplicate incident id: {duplicate.Key}")
                { RecordId = includeLoadLocations ? duplicate.Key : null });

        if (!catalog.IsFixture && (catalog.Countries.Any(country => country.Slug.StartsWith(ContentFixture.SlugPrefix, StringComparison.OrdinalIgnoreCase)) ||
            catalog.Incidents.Any(incident => incident.Tags.Contains(ContentFixture.Tag, StringComparer.OrdinalIgnoreCase))))
            issues.Add(new ValidationIssue("ERROR", "GOVDATA042", "Synthetic development content belongs in an isolated fixture catalog."));

        foreach (var country in catalog.Countries)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var firstIssue = issues.Count;
            if (country.SchemaVersion != 1)
                issues.Add(new ValidationIssue("ERROR", "GOVDATA006", $"Unsupported schemaVersion {country.SchemaVersion}; version 1 is supported.", $"countries/{country.Slug}/country.json"));
            if (!CountryIdPattern().IsMatch(country.Id))
                issues.Add(new ValidationIssue("ERROR", "GOVDATA007", $"Country id must be a two- or three-letter uppercase code: {country.Id}"));
            if (!SlugPattern().IsMatch(country.Slug))
                issues.Add(new ValidationIssue("ERROR", "GOVDATA008", $"Country slug must be lowercase kebab-case: {country.Slug}"));
            if (string.IsNullOrWhiteSpace(country.DisplayName) || string.IsNullOrWhiteSpace(country.NativeName))
                issues.Add(new ValidationIssue("ERROR", "GOVDATA009", $"Country {country.Id} needs displayName and nativeName."));
            if (string.IsNullOrWhiteSpace(country.DefaultLocale) || !country.SupportedLocales.Contains(country.DefaultLocale, StringComparer.OrdinalIgnoreCase))
                issues.Add(new ValidationIssue("ERROR", "GOVDATA010", $"Country {country.Id} defaultLocale must be listed in supportedLocales."));
            if (country.HistoricalCoverage.StartYear is 0 || country.HistoricalCoverage.EndYear is 0 ||
                country.HistoricalCoverage.StartYear is int startYear && country.HistoricalCoverage.EndYear is int endYear && startYear > endYear)
                issues.Add(new ValidationIssue("ERROR", "GOVDATA011", $"Country {country.Id} has an invalid historical coverage range."));

            if (country.IncidentFiles.Count != country.IncidentFiles.Distinct(StringComparer.OrdinalIgnoreCase).Count())
                issues.Add(new ValidationIssue("ERROR", "GOVDATA012", $"Country {country.Id} lists an incident file more than once."));
            SetRecordId(firstIssue, country.Id);
        }

        var standardIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var standard in catalog.Standards)
        {
            if (!standardIds.Add($"{standard.Country}:{standard.Id}"))
                issues.Add(new ValidationIssue("ERROR", "GOVDATA013", $"Duplicate standard id {standard.Id} in {standard.Country}.", standard.FilePath)
                    { RecordId = includeLoadLocations ? standard.Id : null });
        }

        foreach (var duplicate in catalog.Sources.GroupBy(source => source.Id, StringComparer.OrdinalIgnoreCase).Where(group => group.Count() > 1))
            issues.Add(new ValidationIssue("ERROR", "GOVDATA033", $"Duplicate source id: {duplicate.Key}")
                { RecordId = includeLoadLocations ? duplicate.Key : null });
        foreach (var source in catalog.Sources)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var firstIssue = issues.Count;
            if (!SourceIdPattern().IsMatch(source.Id))
                issues.Add(new ValidationIssue("ERROR", "GOVDATA034", $"Invalid source id: {source.Id}", $"countries/{source.CountryId}/sources.json"));
            if (string.IsNullOrWhiteSpace(source.Title) || !Uri.TryCreate(source.Url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
                issues.Add(new ValidationIssue("ERROR", "GOVDATA024", $"Source {source.Id} needs a title and valid HTTPS URL: {source.Url}", $"countries/{source.CountryId}/sources.json"));
            else if (!catalog.IsFixture && uri.IdnHost.TrimEnd('.').Equals("worldgov-fixture.invalid", StringComparison.OrdinalIgnoreCase))
                issues.Add(new("ERROR", "GOVDATA042", "Fixture sources cannot supply historical evidence."));
            SetRecordId(firstIssue, source.Id);
        }

        IEnumerable<GovernmentIncident> incidents = countryId is null ? catalog.Incidents : catalog.GetByCountry(countryId);
        var duplicates = catalog.Incidents.SelectMany(i => i.Interpretations ?? [])
            .GroupBy(i => i.Id, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
        foreach (var incident in incidents)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var firstIssue = issues.Count;
            if (incident.SchemaVersion switch
            {
                1 => incident.Satire is null || incident.Interpretations is not null,
                2 => incident.Satire is not null || string.IsNullOrWhiteSpace(incident.Provenance),
                _ => true
            })
                issues.Add(new ValidationIssue("ERROR", "GOVDATA030", $"Incident {incident.Id} has incompatible fields for schemaVersion {incident.SchemaVersion}.", incident.SourcePath));
            if (!IncidentIdPattern().IsMatch(incident.Id))
                issues.Add(new ValidationIssue("ERROR", "GOVDATA014", $"Incident id must use COUNTRY-YEAR-NNN format: {incident.Id}", incident.SourcePath));
            if (incident.CountryIds.Count == 0 || incident.CountryIds.Count != incident.CountryIds.Distinct(StringComparer.OrdinalIgnoreCase).Count())
                issues.Add(new ValidationIssue("ERROR", "GOVDATA035", $"Incident {incident.Id} needs unique countryIds.", incident.SourcePath));
            var idCountry = IncidentIdPattern().Match(incident.Id).Groups["country"].Value;
            if (!incident.CountryIds.Contains(idCountry, StringComparer.OrdinalIgnoreCase))
                issues.Add(new ValidationIssue("ERROR", "GOVDATA031", "Incident id country must appear in countryIds.", incident.SourcePath));
            if (incident.Historical.EvidenceStatus != "Documented" && string.IsNullOrWhiteSpace(incident.Historical.Uncertainty))
                issues.Add(new ValidationIssue("ERROR", "GOVDATA032", "Non-documented evidence needs an explanation of uncertainty or interpretation.", incident.SourcePath));
            foreach (var referencedCountry in incident.CountryIds)
            {
                if (catalog.FindCountry(referencedCountry) is null)
                    issues.Add(new ValidationIssue("ERROR", "GOVDATA015", $"Incident {incident.Id} refers to unknown country {referencedCountry}.", incident.SourcePath));
            }

            foreach (var item in incident.Interpretations ?? [])
                if (duplicates.Contains(item.Id) || item.IncidentId != incident.Id ||
                    !item.Id.StartsWith((item.Kind == "satire" ? "SAT-" : "DEV-") + idCountry + "-", StringComparison.Ordinal))
                    issues.Add(new("ERROR", "GOVDATA064", $"Duplicate, misowned or unresolved interpretation {item.Id} for {incident.Id}.", incident.SourcePath));

            foreach (var standardId in incident.Satire?.Standards ?? [])
                if (!incident.CountryIds.Any(id => catalog.FindCountry(id) is not null && catalog.HasStandard(id, standardId)))
                    issues.Add(new ValidationIssue("ERROR", "GOVDATA017", $"Incident {incident.Id} references missing standard {standardId} for its countryIds.", incident.SourcePath));

            ValidateDate(incident, issues);
            var idYear = IncidentIdPattern().Match(incident.Id);
            if (idYear.Success && incident.Date.StartYear is int eventYear && eventYear > 0)
            {
                var encodedYear = int.Parse(idYear.Groups["year"].Value, System.Globalization.CultureInfo.InvariantCulture);
                var lastYear = incident.Date.EndYear ?? eventYear;
                if (encodedYear < eventYear || encodedYear > lastYear)
                    issues.Add(new ValidationIssue("ERROR", "GOVDATA016", $"Incident id year must fall within the event date range for {incident.Id}.", incident.SourcePath));
            }

            if (string.IsNullOrWhiteSpace(incident.Category) || string.IsNullOrWhiteSpace(incident.Title) || string.IsNullOrWhiteSpace(incident.Historical.Summary))
                issues.Add(new ValidationIssue("ERROR", "GOVDATA021", $"Incident {incident.Id} needs a title, category, and factual summary.", incident.SourcePath));
            if (!EvidenceStatuses.Contains(incident.Historical.EvidenceStatus))
                issues.Add(new ValidationIssue("ERROR", "GOVDATA022", $"Incident {incident.Id} has unsupported evidenceStatus '{incident.Historical.EvidenceStatus}'.", incident.SourcePath));
            if (incident.Historical.Sources.Count == 0)
                issues.Add(new ValidationIssue("ERROR", "GOVDATA023", $"Incident {incident.Id} has no historical source.", incident.SourcePath));
            if (incident.Historical.Sources.Count != incident.Historical.Sources.Distinct(StringComparer.OrdinalIgnoreCase).Count())
                issues.Add(new ValidationIssue("ERROR", "GOVDATA036", $"Incident {incident.Id} repeats a source id.", incident.SourcePath));
            foreach (var sourceId in incident.Historical.Sources)
            {
                var source = catalog.FindSource(sourceId);
                if (source is null)
                    issues.Add(new ValidationIssue("ERROR", "GOVDATA037", $"Incident {incident.Id} references unknown source {sourceId}.", incident.SourcePath));
                else if (!incident.CountryIds.Contains(source.CountryId, StringComparer.OrdinalIgnoreCase))
                    issues.Add(new ValidationIssue("ERROR", "GOVDATA038", $"Source {sourceId} belongs to {source.CountryId}, which is not listed in {incident.Id} countryIds.", incident.SourcePath));
            }

            if (incident.Satire is not null && (string.IsNullOrWhiteSpace(incident.Satire.CommitMessage) || string.IsNullOrWhiteSpace(incident.Satire.DiagnosticMessage) ||
                !DiagnosticIdPattern().IsMatch(incident.Satire.DiagnosticId)))
                issues.Add(new ValidationIssue("ERROR", "GOVDATA025", $"Incident {incident.Id} needs a simulated commit message and GOV diagnostic id/message.", incident.SourcePath));
            if (incident.Satire is not null && !DiagnosticSeverities.Contains(incident.Satire.Severity))
                issues.Add(new ValidationIssue("ERROR", "GOVDATA026", $"Incident {incident.Id} has unsupported diagnostic severity '{incident.Satire.Severity}'.", incident.SourcePath));

            foreach (var (locale, translation) in incident.Translations)
            {
                if (translation.Archive is not { } translated) continue;
                var canonical = incident.Satire?.Archive;
                if (canonical is null || translated.Id != canonical.Id ||
                    !translated.Lines.Select(line => line.Redacted).SequenceEqual(canonical.Lines.Select(line => line.Redacted)))
                    issues.Add(new ValidationIssue("ERROR", "GOVDATA041", $"Archive translation {locale} for {incident.Id} must preserve the canonical archive id, line count, and redaction flags at each position.", incident.SourcePath));
            }

            foreach (var relation in incident.Relations)
            {
                if (string.Equals(relation.IncidentId, incident.Id, StringComparison.OrdinalIgnoreCase))
                    issues.Add(new ValidationIssue("ERROR", "GOVDATA027", $"Incident {incident.Id} cannot relate to itself.", incident.SourcePath));
                else if (catalog.FindById(relation.IncidentId) is null)
                    issues.Add(new ValidationIssue("ERROR", "GOVDATA028", $"Incident {incident.Id} references missing related incident {relation.IncidentId}.", incident.SourcePath));
                if (string.IsNullOrWhiteSpace(relation.Type) || string.IsNullOrWhiteSpace(relation.Label))
                    issues.Add(new ValidationIssue("ERROR", "GOVDATA029", $"Incident {incident.Id} relation to {relation.IncidentId} needs a type and label.", incident.SourcePath));
            }
            SetRecordId(firstIssue, incident.Id);
        }

        ValidateHistoricalDatasets(catalog, countryId, issues, cancellationToken, includeLoadLocations);
        ValidateHistoricalRelationships(catalog, countryId, issues, cancellationToken);
        ValidateHistoricalPostmortems(catalog, countryId, issues, cancellationToken);
        if (countryId is null && catalog.Library is { } library)
        {
            void Invalid(string reason) => issues.Add(new("ERROR", "GOVDATA063", reason, CivilizationalLibrary.Path));
            if (library.ShapeError() is { } reason) Invalid(reason);
            else
            {
                var reports = catalog.PostmortemDatasets.SelectMany(d => d.Reports).ToLookup(r => r.Id);
                foreach (var achievement in library.Achievements)
                    if (reports[achievement.ReportId].Count() != 1 ||
                        !CivilizationalLibrary.SupportsAchievement(reports[achievement.ReportId].Single()))
                        Invalid($"{achievement.Id} needs a successful report with documented results and impact.");
                var nodes = HistoricalGraphIndex.ReadNodes(catalog).ToLookup(node => node.Reference);
                foreach (var pattern in library.Patterns)
                    foreach (var dependency in pattern.Dependencies)
                        if (nodes[dependency].Count() != 1)
                            Invalid($"{pattern.Id} has an unresolved historical dependency {dependency}.");
            }
        }
        if (countryId is null && catalog.Register is { } register)
        {
            const string path = "government/" + FictionalRegister.Path;
            if (register.ShapeError() is { } error)
                issues.Add(new("ERROR", "GOVDATA062", error, path));
            else
            {
                var reports = catalog.PostmortemDatasets.SelectMany(d => d.Reports).ToLookup(r => r.Id);
                foreach (var bug in register.Bugs)
                foreach (var example in bug.Examples)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var report = reports[example.ReportId].FirstOrDefault();
                    if (report is null || report.ShapeError() is not null || !example.Matches(report) ||
                        catalog.FindById(example.IncidentId)?.Satire?.DiagnosticId != example.DiagnosticId ||
                        example.SourceIds.Any(id => catalog.FindSource(id)?.Id != id))
                        issues.Add(new("ERROR", "GOVDATA062", $"{bug.Id}: stale report, evidence or diagnostic for {example.ReportId}.", path)
                            { RecordId = bug.Id });
                }
            }
        }
        return issues.OrderBy(issue => issue.Severity, StringComparer.Ordinal).ThenBy(issue => issue.Code, StringComparer.Ordinal).ThenBy(issue => issue.FilePath, StringComparer.Ordinal).ToArray();
    }

    private static void ValidateDate(GovernmentIncident incident, List<ValidationIssue> issues)
    {
        var date = incident.Date;
        var invalid = false;
        if (!DatePrecisions.Contains(date.Precision))
        {
            issues.Add(new ValidationIssue("ERROR", "GOVDATA018", $"Incident {incident.Id} has unsupported date precision '{date.Precision}'.", incident.SourcePath));
            invalid = true;
        }
        if (string.IsNullOrWhiteSpace(date.Calendar) || string.IsNullOrWhiteSpace(date.DisplayText))
        {
            issues.Add(new ValidationIssue("ERROR", "GOVDATA019", $"Incident {incident.Id} date needs a calendar and displayText.", incident.SourcePath));
            invalid = true;
        }
        if (date.StartYear == 0 || date.EndYear == 0 || date.StartYear is < -9999 or > 9999 || date.EndYear is < -9999 or > 9999)
        {
            issues.Add(new ValidationIssue("ERROR", "GOVDATA020", $"Incident {incident.Id} has an invalid year; the calendar convention has no year zero.", incident.SourcePath));
            invalid = true;
        }
        if (date.StartYear is int start && date.EndYear is int end && end < start)
        {
            issues.Add(new ValidationIssue("ERROR", "GOVDATA021", $"Incident {incident.Id} date end precedes its start.", incident.SourcePath));
            invalid = true;
        }
        if (date.Month is < 1 or > 12 || date.Day is < 1 or > 31 || date.Day is not null && date.Month is null)
        {
            issues.Add(new ValidationIssue("ERROR", "GOVDATA022", $"Incident {incident.Id} has an invalid month/day combination.", incident.SourcePath));
            invalid = true;
        }
        if (date.Precision.Equals("day", StringComparison.OrdinalIgnoreCase) && (date.StartYear is null || date.Month is null || date.Day is null) ||
            date.Precision.Equals("month", StringComparison.OrdinalIgnoreCase) && (date.StartYear is null || date.Month is null || date.Day is not null) ||
            date.Precision.Equals("year", StringComparison.OrdinalIgnoreCase) && (date.StartYear is null || date.Month is not null || date.Day is not null || date.EndYear is not null) ||
            date.Precision.Equals("range", StringComparison.OrdinalIgnoreCase) && (date.StartYear is null || date.EndYear is null) ||
            date.Precision.Equals("unknown", StringComparison.OrdinalIgnoreCase) && (date.StartYear is not null || date.Month is not null || date.Day is not null || date.EndYear is not null))
        {
            issues.Add(new ValidationIssue("ERROR", "GOVDATA039", $"Incident {incident.Id} date fields do not match precision '{date.Precision}'.", incident.SourcePath));
            invalid = true;
        }
        if (!invalid && date.Precision.Equals("day", StringComparison.OrdinalIgnoreCase) && date.Calendar.Equals("gregorian", StringComparison.OrdinalIgnoreCase))
        {
            var absoluteYear = Math.Abs(date.StartYear!.Value);
            var leap = absoluteYear % 4 == 0 && (absoluteYear % 100 != 0 || absoluteYear % 400 == 0);
            var maximumDay = date.Month == 2 ? leap ? 29 : 28 : date.Month is 4 or 6 or 9 or 11 ? 30 : 31;
            if (date.Day > maximumDay)
                issues.Add(new ValidationIssue("ERROR", "GOVDATA040", $"Incident {incident.Id} has an impossible Gregorian date.", incident.SourcePath));
        }
    }

    [GeneratedRegex("^[A-Z]{2,3}$")]
    private static partial Regex CountryIdPattern();

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    private static partial Regex SlugPattern();

    [GeneratedRegex("^(?<country>[A-Z]{2,3})-(?<year>\\d{4})-\\d{3,}$")]
    private static partial Regex IncidentIdPattern();

    [GeneratedRegex("^SRC-[A-Z]{2,3}-[A-Za-z0-9-]+$")]
    private static partial Regex SourceIdPattern();

    [GeneratedRegex("^GOV\\d{3,4}$")]
    private static partial Regex DiagnosticIdPattern();
}
