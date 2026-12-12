using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using World.GOV.Core.Government;

namespace World.GOV.Web.Services;

public sealed partial class PortalDataService
{
    private Task? _governmentTask;
    public GovernmentManifest? Government { get; private set; }
    public IReadOnlyList<PublicAgency> Agencies { get; private set; } = [];
    public string? GovernmentError { get; private set; }
    public bool GovernmentStale => Government?.LastRunAt is { } at && at < DateTimeOffset.UtcNow.AddDays(-7);

    public Task EnsureGovernmentLoadedAsync() => _governmentTask ??= LoadGovernmentAsync();

    private void ResetGovernment()
    {
        _governmentTask = null;
        Government = null;
        Agencies = [];
        GovernmentError = null;
    }

    private async Task LoadGovernmentAsync()
    {
        if (Manifest?.Datasets.Contains("government/manifest.json") != true) return;
        var version = PublicationVersion;
        try
        {
            var manifestRead = http.GetFromJsonAsync<GovernmentManifest>(Versioned("data/government/manifest.json"), JsonOptions);
            var agencyRead = http.GetFromJsonAsync<PublicAgency[]>(Versioned("data/government/agencies.json"), JsonOptions);
            await Task.WhenAll(manifestRead, agencyRead);
            var government = await manifestRead;
            var agencies = await agencyRead;
            if (government is null || government.SchemaVersion != 1 || string.IsNullOrWhiteSpace(government.Repository) || government.Executive?.Articles is null ||
                government.Executive.Titles is null || government.Metrics is null || agencies is null ||
                agencies.Any(x => x is null || !SafeId(x.Id) || x.Operations is null || x.Policies is null) ||
                !ValidAllocations(agencies))
                throw new JsonException("Invalid government publication.");
            if (version == PublicationVersion)
            {
                Government = government;
                Agencies = agencies;
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or NotSupportedException)
        { if (version == PublicationVersion) GovernmentError = "Government data could not be loaded. Historical records remain available."; }
    }

    public async Task<T?> GetGovernmentDataAsync<T>(string dataset)
    {
        // Callers use fixed dataset names or validated record identifiers, never supplied URLs.
        if (!Regex.IsMatch(dataset, "^((cases|reports|documents)/(index|pages/[0-9]{6}|[A-Z][A-Z0-9-]{1,79})|activity|activity-cases|patterns|revolutions|constitutions)\\.json$"))
            throw new ArgumentException("Invalid government dataset path.");
        try
        {
            var value = await http.GetFromJsonAsync<T>(Versioned("data/government/" + dataset), JsonOptions);
            var valid = value switch
            {
                PublicCase detail => detail.Record is { Budget: not null, DeadlineRevisions: not null, ParticipatingAgencies: not null, Policies: not null }
                    && detail.Documents is not null && detail.RelatedCases is not null && detail.RelatedCases.All(SafeId)
                    && detail.Documents.All(x => SafeId(x.Id) && SafeId(x.CaseId) && x.Body is not null)
                    && detail.Record.Budget.Revisions is not null && detail.Timeline is not null && detail.Reports is not null
                    && detail.Timeline.All(x => x?.Event is not null && x.Policies is not null)
                    && detail.Record.Budget.Revisions.All(x => x is not null) && detail.Record.DeadlineRevisions.All(x => x is not null)
                    && (detail.GitHubReferences is null || detail.GitHubReferences.All(SafeGitHubIssue))
                    && (detail.RepositoryEvents is null || detail.RepositoryEvents.All(x => x is not null && SafeId(x.Id) &&
                        Regex.IsMatch(x.Url, "^https://github\\.com/[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+(/(issues|pull)/[1-9][0-9]*|/commit/[a-fA-F0-9]{40,64})?$"))),
                PublicCaseSummary[] entries => entries.All(x => x is not null && SafeId(x.Id) && x.Title is not null && x.Status is not null
                    && x.ParticipatingAgencies is not null && x.Policies is not null && x.EventTypes is not null),
                AdministrativeDecision[] entries => entries.All(x => x?.Event is not null && x.Explanation is not null),
                PublicReportIndex[] entries => entries.All(x => x is not null && SafeId(x.Id) && SafeId(x.CaseId)),
                AdministrativePattern[] entries => entries.All(x => x is not null && SafeId(x.Id) && x.Agencies is not null && x.Policies is not null),
                PublicConstitutionalScenario[] entries => entries.All(x => x is not null && x.Id is not null && x.Title is not null &&
                    Regex.IsMatch(x.Id, "^[a-z][a-z0-9-]{0,59}$") && x.Patterns is not null && x.Patterns.All(SafeId) &&
                    x.HistoricalIncidents is not null && x.HistoricalIncidents.All(SafeId) && x.OpeningSystems is not null &&
                    x.OpeningSystems.All(Enum.IsDefined) && x.Transitions is not null && x.Transitions.Count is >= 1 and <= 12 &&
                    x.Transitions.All(t => t is not null && t.Version is not null && Enum.IsDefined(t.Outcome) &&
                        t.Systems is not null && t.Systems.All(Enum.IsDefined))),
                GovernmentReport report => SafeId(report.Id) && SafeId(report.CaseId) && report.Body is not null,
                PublicDocument document => SafeId(document.Id) && SafeId(document.CaseId) && document.Body is not null,
                PublicIndex index => index.SchemaVersion == 1 && index.PageSize == 100 && index.Count >= 0 && index.Pages is not null &&
                    index.Pages.Count <= 10_000 && index.Pages.Sum(x => x.Count) == index.Count && index.Pages.Select(x => x.Path).Distinct().Count() == index.Pages.Count &&
                    index.Pages.All(x => x is not null && x.Count is >= 1 and <= 100 && x.Agencies is not null &&
                        Regex.IsMatch(x.Path, "^(cases|reports|documents)/pages/[0-9]{6}\\.json$")),
                RevolutionRegistry registry => registry.Entries is not null && registry.Entries.All(x => x is not null
                    && Regex.IsMatch(x.Name, "^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$") && x.Url == "https://github.com/" + x.Name),
                _ => false
            };
            if (!valid) throw new JsonException("Invalid public government data.");
            return value;
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound) { return default; }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or NotSupportedException)
        { throw new InvalidDataException("The selected government dataset could not be loaded.", ex); }
    }

    public async Task<(IReadOnlyList<T> Items, PublicIndex Index)> GetGovernmentBatchAsync<T>(string registry, int batch, PublicIndex? loadedIndex = null)
    {
        if (registry is not "cases" and not "reports" and not "documents" || batch < 0) throw new ArgumentException("Invalid registry batch.");
        var index = loadedIndex ?? await GetGovernmentDataAsync<PublicIndex>($"{registry}/index.json") ?? throw new InvalidDataException("Missing registry index.");
        if (batch >= index.Pages.Count) return (Array.Empty<T>(), index);
        var page = index.Pages[batch];
        if (!page.Path.StartsWith(registry + "/pages/", StringComparison.Ordinal)) throw new InvalidDataException("Registry partition mismatch.");
        var values = await GetGovernmentDataAsync<T[]>(page.Path) ?? throw new InvalidDataException("Missing registry partition.");
        if (values.Length != page.Count) throw new InvalidDataException("Registry partition count mismatch.");
        return (values, index);
    }

    public static bool SafeId(string? id) => id is not null && Regex.IsMatch(id, "^[A-Z][A-Z0-9-]{1,79}$");
    private bool SafeGitHubIssue(string? url) => url is not null && Government is not null &&
        Regex.IsMatch(url, "^https://github\\.com/" + Regex.Escape(Government.Repository) + "/issues/[1-9][0-9]*$");
}

public sealed record PublicReportIndex(string Id, string CaseId, string Agency, DateTimeOffset At, string Title, string Origin)
{
    public string? Operation { get; init; }
    public string? PreviousStatus { get; init; }
    public string? Status { get; init; }
    public DateOnly Edition => DateOnly.FromDateTime(At.UtcDateTime);
    public string Section => Operation switch
    {
        "success.announce" or "territory.announce" or "revolution.announce" => "Announcements",
        "law.revise" => "Official corrections",
        string op when op.StartsWith("law.", StringComparison.Ordinal) => "Legislative developments",
        null => "Reports",
        _ => "Administrative changes"
    };
}
