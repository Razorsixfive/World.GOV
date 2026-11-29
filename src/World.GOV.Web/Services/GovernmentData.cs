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

    private async Task LoadGovernmentAsync()
    {
        await EnsureLoadedAsync();
        if (Manifest?.Datasets.Contains("government/manifest.json") != true) return;
        try
        {
            var government = await http.GetFromJsonAsync<GovernmentManifest>(Versioned("data/government/manifest.json"), JsonOptions);
            var agencies = await http.GetFromJsonAsync<PublicAgency[]>(Versioned("data/government/agencies.json"), JsonOptions);
            if (government is null || government.SchemaVersion != 1 || string.IsNullOrWhiteSpace(government.Repository) || government.Executive?.Articles is null ||
                government.Executive.Titles is null || government.Metrics is null || agencies is null ||
                agencies.Any(x => x is null || !SafeId(x.Id) || x.Operations is null || x.Policies is null))
                throw new JsonException("Invalid government publication.");
            Government = government;
            Agencies = agencies;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or NotSupportedException)
        { GovernmentError = "Government data could not be loaded. Historical records remain available."; }
    }

    public async Task<T?> GetGovernmentDataAsync<T>(string dataset)
    {
        // Callers use fixed dataset names or validated record identifiers, never supplied URLs.
        if (!Regex.IsMatch(dataset, "^(cases/(index|[A-Z][A-Z0-9-]{1,79})|reports/(index|[A-Z][A-Z0-9-]{1,79})|activity|patterns|revolutions)\\.json$"))
            throw new ArgumentException("Invalid government dataset path.");
        try
        {
            var value = await http.GetFromJsonAsync<T>(Versioned("data/government/" + dataset), JsonOptions);
            var valid = value switch
            {
                PublicCase detail => detail.Record is { Budget: not null, DeadlineRevisions: not null, ParticipatingAgencies: not null, Policies: not null }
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
                GovernmentReport report => SafeId(report.Id) && SafeId(report.CaseId) && report.Body is not null,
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

    public static bool SafeId(string? id) => id is not null && Regex.IsMatch(id, "^[A-Z][A-Z0-9-]{1,79}$");
    private bool SafeGitHubIssue(string? url) => url is not null && Government is not null &&
        Regex.IsMatch(url, "^https://github\\.com/" + Regex.Escape(Government.Repository) + "/issues/[1-9][0-9]*$");
}

public sealed record PublicReportIndex(string Id, string CaseId, string Agency, DateTimeOffset At, string Title, string Origin);
