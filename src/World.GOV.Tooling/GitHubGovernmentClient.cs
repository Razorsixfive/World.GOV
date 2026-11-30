using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public sealed record RemoteGovernmentState(string Sha, GovernmentState State, string? Head = null, IReadOnlyList<string>? Objects = null);
public sealed record GitHubGovernmentIssue(int Number, string Title, string Body, string Author, string Url);

/// <summary>Fixed GitHub API boundary. No shell, arbitrary endpoints, code checkout or fork writes.</summary>
public sealed partial class GitHubGovernmentClient
{
    private readonly HttpClient _http;
    private readonly GovernmentCatalog _catalog;
    private readonly string _schemaPath;
    private readonly string _repository;
    private int _requests;
    public const int MaximumRequests = 30;
    public const int MaximumPublications = 2;
    public const int MaximumStateBytes = 900_000;
    public TimeSpan ObservationPollInterval { get; private set; } = TimeSpan.FromDays(1);

    public GitHubGovernmentClient(HttpClient http, GovernmentCatalog catalog, string schemaPath)
    {
        catalog.ThrowIfInvalid();
        if (http.BaseAddress != new Uri("https://api.github.com/")) throw new ArgumentException("Only the fixed GitHub API host is supported.");
        _http = http; _catalog = catalog; _schemaPath = schemaPath;
        _repository = catalog.Configuration.Repository;
        var workflowRepository = Environment.GetEnvironmentVariable("GITHUB_REPOSITORY");
        if (workflowRepository is not null && !string.Equals(workflowRepository, _repository, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Reviewed repository identity differs from the executing repository. Forks must review their own configuration.");
        if (!Regex.IsMatch(_repository, "^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$")) throw new ArgumentException("Invalid repository identity.");
        if (catalog.Configuration.StateBranch is "main" or "master" ||
            string.Equals(catalog.Configuration.StateBranch, Environment.GetEnvironmentVariable("GITHUB_DEFAULT_BRANCH"), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Canonical government state must use a dedicated branch, never the source default branch.");
    }

    public async Task<RemoteGovernmentState> ReadStateAsync(CancellationToken token = default)
    {
        using var response = await SendAsync(HttpMethod.Get,
            $"repos/{_repository}/contents/state.json?ref={Uri.EscapeDataString(_catalog.Configuration.StateBranch)}", null, token);
        var data = await response.Content.ReadFromJsonAsync<JsonElement>(token);
        if (data.GetProperty("type").GetString() != "file" || data.GetProperty("encoding").GetString() != "base64")
            throw new InvalidOperationException("Canonical government state must be a regular base64-encoded file.");
        var encoded = data.GetProperty("content").GetString()!;
        if (encoded.Length > MaximumStateBytes * 2) throw new InvalidDataException("Canonical state exceeds the encoded byte limit.");
        var bytes = Convert.FromBase64String(encoded);
        if (bytes.Length > MaximumStateBytes) throw new InvalidOperationException("Government state needs archival before another run (900 KB limit).");
        using var document = JsonDocument.Parse(bytes);
        if (document.RootElement.GetProperty("schemaVersion").GetInt32() == 2) return await ReadArchiveAsync(token);
        var state = new ContentSchema(_schemaPath).ReadJson<GovernmentState>(Encoding.UTF8.GetString(bytes), GovernmentCatalog.JsonOptions);
        GovernmentStateStore.Validate(state, _catalog);
        return new(data.GetProperty("sha").GetString()!, state);
    }

    public async Task<RemoteGovernmentState> SaveStateAsync(RemoteGovernmentState previous, GovernmentState state,
        bool explicitlyAuthorized, CancellationToken token = default)
    {
        if (!explicitlyAuthorized || !_catalog.Configuration.Enabled) throw new InvalidOperationException("Remote state writes are disabled.");
        GovernmentStateStore.Validate(state, _catalog);
        if (previous.Head is not null) return await SaveArchiveAsync(previous, state, token);
        if (JsonSerializer.Serialize(previous.State, GovernmentCatalog.JsonOptions) == JsonSerializer.Serialize(state, GovernmentCatalog.JsonOptions)) return previous;
        var updated = state with { Revision = checked(previous.State.Revision + 1) };
        var json = JsonSerializer.Serialize(updated, GovernmentCatalog.JsonOptions);
        new ContentSchema(_schemaPath).ReadJson<GovernmentState>(json, GovernmentCatalog.JsonOptions);
        var bytes = Encoding.UTF8.GetBytes(json);
        if (bytes.Length > MaximumStateBytes) throw new InvalidOperationException("Government state needs archival before saving (900 KB limit).");
        using var response = await SendAsync(HttpMethod.Put, $"repos/{_repository}/contents/state.json", new
        {
            message = "chore(government): persist administrative state",
            content = Convert.ToBase64String(bytes), sha = previous.Sha, branch = _catalog.Configuration.StateBranch
        }, token);
        var receipt = await response.Content.ReadFromJsonAsync<JsonElement>(token);
        return new(receipt.GetProperty("content").GetProperty("sha").GetString()!, JsonSerializer.Deserialize<GovernmentState>(json, GovernmentCatalog.JsonOptions)!);
    }

    public async Task<GovernmentState> PublishAsync(GovernmentState input, DateTimeOffset at,
        bool explicitlyAuthorized, CancellationToken token = default, Func<GovernmentState, Task>? checkpoint = null)
    {
        if (!explicitlyAuthorized || !_catalog.Configuration.Enabled || !_catalog.Configuration.GitHubWrites)
            throw new InvalidOperationException("GitHub publication requires enabled government, gitHubWrites and explicit write authorization.");
        GovernmentStateStore.Validate(input, _catalog);
        var state = JsonSerializer.Deserialize<GovernmentState>(JsonSerializer.Serialize(input, GovernmentCatalog.JsonOptions), GovernmentCatalog.JsonOptions)!;
        var currentWindow = state.LastPublicationAt is { } previous && at - previous < TimeSpan.FromHours(24);
        if (currentWindow && state.PublicationCases.Count == 0) return state;
        var eligible = state.Cases.Where(x => x.ApprovedForPublicRelease &&
            state.Reports.Any(r => r.CaseId == x.Id && r.ApprovedForPublicRelease &&
                _catalog.Agencies.Any(a => a.Id == r.Agency && a.Enabled) &&
                state.Outbox.Any(o => o.ReportId == r.Id && o.Status == "Pending")))
            .Where(x => !currentWindow || state.PublicationCases.Contains(x.Id))
            .OrderBy(x => x.CreatedAt).ThenBy(x => x.Id, StringComparer.Ordinal).Take(MaximumPublications).ToArray();
        if (eligible.Length == 0) return state with { PublicationCases = [] };
        if (!currentWindow)
        {
            state = state with { LastPublicationAt = at, PublicationCases = eligible.Select(x => x.Id).ToList() };
            if (checkpoint is not null) await checkpoint(state); // Reserve the bounded window before the first external write.
        }
        // Read every page within a strict cap. An incomplete lookup must never lead to duplicate creation.
        var issues = await ReadIssuesAsync(token);
        foreach (var item in eligible)
        {
            token.ThrowIfCancellationRequested();
            var reports = state.Reports.Where(x => x.CaseId == item.Id && x.ApprovedForPublicRelease &&
                _catalog.Agencies.Any(a => a.Id == x.Agency && a.Enabled)).OrderBy(x => x.At).ThenBy(x => x.Id, StringComparer.Ordinal).ToArray();
            var pendingIds = state.Outbox.Where(x => x.Status == "Pending").Select(x => x.ReportId).ToHashSet(StringComparer.Ordinal);
            // Publish older pending records first. A bounded issue digest must not acknowledge omitted reports.
            var batch = reports.Where(x => pendingIds.Contains(x.Id)).Take(20).ToArray();
            var marker = $"<!-- worldgov-case:{item.Id} -->";
            var title = $"[World.GOV fiction] {item.Id} — {item.Title}";
            var body = marker + "\nFictional administrative case. This is not a real bug report or historical event.\n\n" +
                $"Administrative status: {item.Status}\nUnderlying problem solved: {item.ProblemSolved}\nOrigin: {item.Origin}\n\n" +
                "This issue contains a bounded publication batch. Complete public history is retained in the canonical case record.\n\n" +
                string.Join("\n\n---\n\n", batch.Select(x => $"<!-- worldgov:{x.Id} -->\n**{x.Agency}** · {x.At:O}\n\n{x.Body}"));
            if (body.Length > 60_000) throw new InvalidOperationException("Publication batch exceeds the reviewed issue body size limit; no write attempted.");
            var matches = issues.Where(x => x.Body.StartsWith(marker + "\n", StringComparison.Ordinal) &&
                x.Title.StartsWith($"[World.GOV fiction] {item.Id} — ", StringComparison.Ordinal)).ToArray();
            if (matches.Length > 1) throw new InvalidOperationException("Duplicate remote case markers require maintainer reconciliation.");
            var remote = matches.SingleOrDefault();
            string url;
            if (remote is not null && remote.Body == body && remote.Title == title) url = remote.Url;
            else
            {
                // Updates only touch the body/title of a matching bot-authored fictional issue.
                // No closing, labels, comments, merges or permission changes are implemented.
                using var response = await SendAsync(remote is null ? HttpMethod.Post : HttpMethod.Patch,
                    $"repos/{_repository}/issues" + (remote is null ? "" : $"/{remote.Number}"), new { title, body }, token);
                var receipt = await response.Content.ReadFromJsonAsync<JsonElement>(token);
                url = receipt.GetProperty("html_url").GetString()!;
            }
            if (!ValidIssueUrl(url)) throw new InvalidOperationException("Unexpected publication receipt URL.");
            var reportIds = batch.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
            for (var i = 0; i < state.Outbox.Count; i++)
                if (reportIds.Contains(state.Outbox[i].ReportId)) state.Outbox[i] = state.Outbox[i] with { Status = "Published", RemoteUrl = url };
            state.PublicationCases.Remove(item.Id);
            if (checkpoint is not null) await checkpoint(state); // Persist each acknowledged case before progressing.
        }
        return state;
    }

    public async Task<IReadOnlyList<PublicFork>> ReadPublicForksAsync(CancellationToken token = default)
    {
        var results = new List<PublicFork>();
        for (var page = 1; page <= 10; page++)
        {
            using var response = await SendAsync(HttpMethod.Get, $"repos/{_repository}/forks?per_page=100&page={page}&sort=oldest", null, token);
            var data = await response.Content.ReadFromJsonAsync<JsonElement[]>(token) ?? [];
            foreach (var item in data.Where(x => !x.GetProperty("private").GetBoolean() && x.GetProperty("fork").GetBoolean()))
            {
                var name = item.GetProperty("full_name").GetString()!;
                var url = item.GetProperty("html_url").GetString()!;
                if (!Regex.IsMatch(name, "^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$") || url != "https://github.com/" + name)
                    throw new InvalidOperationException("Invalid public fork metadata.");
                results.Add(new(item.GetProperty("id").GetInt64(), name, url,
                    item.GetProperty("created_at").GetDateTimeOffset(), item.GetProperty("updated_at").GetDateTimeOffset()));
            }
            if (data.Length < 100) return results.DistinctBy(x => x.RepositoryId).OrderBy(x => x.RepositoryId).ToArray();
        }
        throw new InvalidOperationException("Fork registry exceeds the bounded fetch limit; retain the previous complete snapshot.");
    }

    public async Task<IReadOnlyList<NormalizedRepositoryEvent>> ReadRepositoryEventsAsync(CancellationToken token = default)
    {
        if (!_catalog.Configuration.Enabled || !_catalog.Configuration.RepositoryObservations)
            throw new InvalidOperationException("Repository event observation is disabled.");
        using var response = await SendAsync(HttpMethod.Get, $"repos/{_repository}/events?per_page=100&page=1", null, token);
        // Persist a longer server-requested interval through the remote command's canonical state.
        if (response.Headers.TryGetValues("X-Poll-Interval", out var values))
            foreach (var value in values)
            {
                if (!int.TryParse(value, out var seconds) || seconds < 0) throw new InvalidOperationException("Invalid GitHub polling interval.");
                if (seconds > ObservationPollInterval.TotalSeconds) ObservationPollInterval = TimeSpan.FromSeconds(seconds);
            }
        return GovernmentEventIntake.Normalize(await response.Content.ReadAsStringAsync(token), _catalog.Configuration);
    }

    private async Task<List<GitHubGovernmentIssue>> ReadIssuesAsync(CancellationToken token)
    {
        var issues = new List<GitHubGovernmentIssue>();
        for (var page = 1; page <= 10; page++)
        {
            using var response = await SendAsync(HttpMethod.Get,
                $"repos/{_repository}/issues?state=all&creator={Uri.EscapeDataString(_catalog.Configuration.PublisherLogin)}&per_page=100&page={page}", null, token);
            var data = await response.Content.ReadFromJsonAsync<JsonElement[]>(token) ?? [];
            foreach (var item in data)
            {
                if (item.TryGetProperty("pull_request", out _) || item.GetProperty("user").GetProperty("login").GetString() != _catalog.Configuration.PublisherLogin) continue;
                var url = item.GetProperty("html_url").GetString()!;
                if (!ValidIssueUrl(url)) throw new InvalidOperationException("Issue belongs to an unexpected repository.");
                issues.Add(new(item.GetProperty("number").GetInt32(), item.GetProperty("title").GetString() ?? "",
                    item.GetProperty("body").GetString() ?? "", _catalog.Configuration.PublisherLogin, url));
            }
            if (data.Length < 100) return issues;
        }
        throw new InvalidOperationException("Issue lookup exceeded its bounded pagination limit; no publication attempted.");
    }

    private bool ValidIssueUrl(string url) => Regex.IsMatch(url, "^https://github\\.com/" + Regex.Escape(_repository) + "/issues/[1-9][0-9]*$");

    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, object? body, CancellationToken token)
    {
        for (var attempt = 0; ; attempt++)
        {
            if (++_requests > MaximumRequests) throw new InvalidOperationException("Actual GitHub API request budget exhausted.");
            using var request = new HttpRequestMessage(method, path);
            request.Headers.Accept.ParseAdd("application/vnd.github+json");
            request.Headers.TryAddWithoutValidation("X-GitHub-Api-Version", "2026-03-10");
            request.Headers.UserAgent.ParseAdd("World.GOV/1.0");
            if (body is not null) request.Content = JsonContent.Create(body);
            var response = await _http.SendAsync(request, token);
            if (response.IsSuccessStatusCode) return response;
            // Retry only reads. An ambiguous write is reconciled on the next run, never blindly retried.
            if (method == HttpMethod.Get && attempt == 0 && response.StatusCode is HttpStatusCode.TooManyRequests or HttpStatusCode.BadGateway or HttpStatusCode.ServiceUnavailable)
            {
                var delay = response.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(1);
                response.Dispose();
                if (delay > TimeSpan.FromSeconds(5)) throw new HttpRequestException("GitHub rate limit requires a later run.");
                await Task.Delay(delay > TimeSpan.Zero ? delay : TimeSpan.FromSeconds(1), token);
                continue;
            }
            var status = response.StatusCode;
            response.Dispose();
            throw new HttpRequestException($"GitHub request failed ({(int)status}); state and receipts must be reloaded before retrying.", null, status);
        }
    }
}
