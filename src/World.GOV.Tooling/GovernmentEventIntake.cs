using System.Text.Json;
using System.Text.RegularExpressions;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public sealed record NormalizedRepositoryEvent(string Id, string Type, string Action, DateTimeOffset At,
    string Url, bool PublishedByGovernment = false);

/// <summary>Allowlisted metadata only: no titles, bodies, labels, branch names, commands or actor profiles are retained.</summary>
public static class GovernmentEventIntake
{
    public const int MaximumEvents = 100;
    public const int MaximumPayloadBytes = 2_000_000;

    public static IReadOnlyList<NormalizedRepositoryEvent> Normalize(string json, GovernmentConfiguration configuration)
    {
        if (System.Text.Encoding.UTF8.GetByteCount(json) > MaximumPayloadBytes) throw new JsonException("Repository event snapshot exceeds the payload limit.");
        using var document = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 32 });
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() > MaximumEvents)
            throw new JsonException("Expected at most 100 GitHub Events API entries.");
        var results = new List<NormalizedRepositoryEvent>();
        try
        {
            foreach (var item in root.EnumerateArray())
            {
                if (!item.GetProperty("public").GetBoolean()) continue;
                if (!string.Equals(item.GetProperty("repo").GetProperty("name").GetString(), configuration.Repository, StringComparison.OrdinalIgnoreCase))
                    throw new JsonException("Event belongs to an unexpected repository.");
                var actor = item.GetProperty("actor").GetProperty("login").GetString() ?? "";
                if (actor.EndsWith("[bot]", StringComparison.OrdinalIgnoreCase) || actor.Equals(configuration.PublisherLogin, StringComparison.OrdinalIgnoreCase)) continue;
                var type = item.GetProperty("type").GetString();
                if (type is not "IssuesEvent" and not "PullRequestEvent" and not "PushEvent" and not "ForkEvent") continue;
                var rawId = item.GetProperty("id").ToString();
                if (!Regex.IsMatch(rawId, "^[0-9]{1,30}$")) throw new JsonException("Invalid event id.");
                var id = GovernmentEngine.StableId(configuration.Repository, "repository-event", rawId);
                var at = item.GetProperty("created_at").GetDateTimeOffset();
                var payload = item.GetProperty("payload");
                var action = "observed";
                var publisher = false;
                string url;
                if (type is "IssuesEvent" or "PullRequestEvent")
                {
                    action = payload.GetProperty("action").GetString() ?? "";
                    if (action is not "opened" and not "reopened" and not "closed") continue;
                    if (type == "IssuesEvent" && action == "closed") continue;
                    var record = payload.GetProperty(type == "IssuesEvent" ? "issue" : "pull_request");
                    if (type == "IssuesEvent" && record.TryGetProperty("pull_request", out _)) continue;
                    var number = record.GetProperty("number").GetInt32();
                    if (number <= 0) throw new JsonException("Invalid repository record number.");
                    url = $"https://github.com/{configuration.Repository}/{(type == "IssuesEvent" ? "issues" : "pull")}/{number}";
                    if (record.GetProperty("html_url").GetString() != url) throw new JsonException("Unexpected repository record URL.");
                    publisher = record.GetProperty("user").GetProperty("login").GetString() == configuration.PublisherLogin;
                }
                else if (type == "PushEvent")
                {
                    var head = payload.GetProperty("head").GetString() ?? "";
                    if (!Regex.IsMatch(head, "^[a-fA-F0-9]{40,64}$")) throw new JsonException("Invalid observed commit id.");
                    url = $"https://github.com/{configuration.Repository}/commit/{head}";
                }
                else
                {
                    var fork = payload.GetProperty("forkee");
                    if (fork.GetProperty("private").GetBoolean()) continue;
                    var name = fork.GetProperty("full_name").GetString() ?? "";
                    if (!Regex.IsMatch(name, "^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$")) throw new JsonException("Invalid public fork name.");
                    url = "https://github.com/" + name;
                    if (fork.GetProperty("html_url").GetString() != url) throw new JsonException("Invalid public fork URL.");
                }
                results.Add(new(id, type, action, at, url, publisher));
            }
        }
        catch (Exception exception) when (exception is KeyNotFoundException or InvalidOperationException or FormatException)
        { throw new JsonException("Malformed repository event metadata.", exception); }
        var unique = results.DistinctBy(x => x.Id).ToArray();
        if (results.GroupBy(x => x.Id).Any(x => x.Distinct().Count() > 1)) throw new JsonException("Conflicting event identities.");
        return unique.OrderBy(x => x.At).ThenBy(x => x.Id, StringComparer.Ordinal).ToArray();
    }

    public static GovernmentRun Run(GovernmentCatalog catalog, GovernmentState input,
        IReadOnlyList<NormalizedRepositoryEvent> events, DateTimeOffset at, bool preview = false, CancellationToken cancellationToken = default)
    {
        catalog.ThrowIfInvalid(); GovernmentStateStore.Validate(input, catalog);
        if (!preview && (!catalog.Configuration.Enabled || !catalog.Configuration.RepositoryObservations)) return new(input, 0, "Repository observations disabled");
        if (!preview && input.NextObservationAt is { } next && at < next) return new(input, 0, "Repository observation interval not elapsed");
        if (!preview && input.LastObservationAt is { } previous && at - previous < TimeSpan.FromHours(24)) return new(input, 0, "Repository observation interval not elapsed");
        if (events.Count > MaximumEvents) throw new InvalidOperationException("Repository event batch exceeds the limit.");
        var state = JsonSerializer.Deserialize<GovernmentState>(JsonSerializer.Serialize(input, GovernmentCatalog.JsonOptions), GovernmentCatalog.JsonOptions)!;
        var accepted = 0;
        foreach (var item in events)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (accepted >= catalog.Configuration.Limits.CasesPerRun || state.Pending.Count >= catalog.Configuration.Limits.PendingMessages) break;
            if (state.Observations.Any(x => x.Id == item.Id)) continue;
            var agency = "DIA"; var eventType = "intelligence.periodic";
            AdministrativeCase? record = null;
            if (item.Type == "IssuesEvent" && item.Action == "reopened")
            {
                // Author identity and a durable publication receipt are both required. Labels/body markers alone grant nothing.
                if (!item.PublishedByGovernment) continue;
                var reportIds = state.Outbox.Where(x => x.Status == "Published" && x.RemoteUrl == item.Url).Select(x => x.ReportId).ToHashSet(StringComparer.Ordinal);
                var caseIds = state.Reports.Where(x => reportIds.Contains(x.Id)).Select(x => x.CaseId).Distinct().ToArray();
                if (caseIds.Length != 1) continue;
                record = state.Cases.Single(x => x.Id == caseIds[0]);
                if (!record.ApprovedForPublicRelease) continue;
                agency = "BPA"; eventType = "case.challenged";
            }
            if (!catalog.Agencies.Any(x => x.Id == agency && x.Enabled && x.Subscriptions.Any(y => y.EventType == eventType))) continue;
            if (record is null)
            {
                var caseId = "OBS-" + item.Id[4..];
                if (state.Cases.Any(x => x.Id == caseId)) throw new InvalidOperationException("Observed case exists without its delivery receipt.");
                record = new AdministrativeCase
                {
                    Id = caseId, Title = GovernmentNarrative.RepositoryTitle(item), OriginalProblem = "A public repository event was observed. This fictional review makes no claim about the actor or the merits of the contribution.",
                    CreatedAt = at, AssignedAgency = agency, ApprovedForPublicRelease = true,
                    Origin = preview && state.CanonicalRepository is null ? "Seeded demonstration" : "Fictional response to repository metadata",
                    OriginalDeadline = at.AddYears(1), CurrentDeadline = at.AddYears(1)
                };
                state.Cases.Add(record);
            }
            state.Pending.Add(new(GovernmentEngine.StableId(item.Id, "intake"), eventType, "EXECUTIVE", agency, at,
                record.Id, record.Id, null, 0));
            state.Observations.Add(new(item.Id, item.Type, item.Action, item.At, item.Url, record.Id));
            accepted++;
        }
        var result = new GovernmentEngine(catalog).Run(state, null, at, demonstration: preview, cancellationToken: cancellationToken);
        return result with { State = result.State with { LastObservationAt = preview ? input.LastObservationAt : at } };
    }
}
