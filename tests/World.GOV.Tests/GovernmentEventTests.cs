using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests
{
    private void EnableObservations() => Change("government/government.json", x => { x["enabled"] = true; x["repositoryObservations"] = true; });
    private static JsonObject RepositoryEvent(int id, string type = "IssuesEvent", string action = "opened", string actor = "contributor", string author = "contributor", int number = 12) => new()
    {
        ["id"] = id.ToString(), ["type"] = type, ["public"] = true, ["created_at"] = Epoch.ToString("O"),
        ["repo"] = new JsonObject { ["name"] = "Razorsixfive/World.GOV" },
        ["actor"] = new JsonObject { ["login"] = actor, ["private_note"] = "do-not-retain-profile" },
        ["payload"] = new JsonObject
        {
            ["action"] = action, ["head"] = new string('a', 40), ["ref"] = "$(untrusted-branch)",
            ["issue"] = new JsonObject { ["number"] = number, ["html_url"] = $"https://github.com/Razorsixfive/World.GOV/issues/{number}",
                ["user"] = new JsonObject { ["login"] = author }, ["title"] = "<script>untrusted-title</script>", ["body"] = "$(run-untrusted-command)", ["labels"] = new JsonArray("government-authorized") },
            ["pull_request"] = new JsonObject { ["number"] = number, ["html_url"] = $"https://github.com/Razorsixfive/World.GOV/pull/{number}", ["user"] = new JsonObject { ["login"] = author } },
            ["forkee"] = new JsonObject { ["private"] = false, ["full_name"] = "citizen/republic", ["html_url"] = "https://github.com/citizen/republic" }
        }
    };
    private IReadOnlyList<NormalizedRepositoryEvent> NormalizeEvents(params JsonObject[] events) =>
        GovernmentEventIntake.Normalize(JsonSerializer.Serialize(events), Catalog().Configuration);

    [Fact]
    public void EventNormalizationAcceptsOnlyPublicAllowlistedMetadataAndDropsBotActivity()
    {
        var privateEvent = RepositoryEvent(3); privateEvent["public"] = false;
        var events = NormalizeEvents(RepositoryEvent(1), RepositoryEvent(2, actor: "github-actions[bot]"), privateEvent,
            RepositoryEvent(4, "PushEvent"), RepositoryEvent(5, "PullRequestEvent"), RepositoryEvent(6, "ForkEvent"), RepositoryEvent(7, "IssueCommentEvent"));
        Assert.Equal(4, events.Count);
        var json = JsonSerializer.Serialize(events);
        Assert.DoesNotContain("untrusted", json); Assert.DoesNotContain("do-not-retain-profile", json);
        Assert.DoesNotContain("labels", json); Assert.DoesNotContain("contributor", json);
        Assert.Contains("/commit/", json); Assert.Contains("/pull/", json);
    }

    [Fact]
    public void MalformedForeignAndUnsafeEventReferencesFailClosed()
    {
        var foreign = RepositoryEvent(1); foreign["repo"]!["name"] = "different/repository";
        Assert.Throws<JsonException>(() => NormalizeEvents(foreign));
        var unsafeLink = RepositoryEvent(2); unsafeLink["payload"]!["issue"]!["html_url"] = "javascript:alert(1)";
        Assert.Throws<JsonException>(() => NormalizeEvents(unsafeLink));
        Assert.Throws<JsonException>(() => GovernmentEventIntake.Normalize("{}", Catalog().Configuration));
        var conflict = RepositoryEvent(1, action: "reopened");
        Assert.Throws<JsonException>(() => NormalizeEvents(RepositoryEvent(1), conflict));
    }

    [Fact]
    public void EventIntakeIsBoundedDeduplicatedPersistentAndGated()
    {
        var events = NormalizeEvents(Enumerable.Range(1, 10).Select(i => RepositoryEvent(i)).ToArray());
        Assert.Empty(GovernmentEventIntake.Run(Catalog(), new(), events, Epoch).State.Cases);
        EnableObservations();
        var input = new GovernmentState();
        var first = GovernmentEventIntake.Run(Catalog(), input, events, Epoch);
        Assert.Empty(input.Cases);
        Assert.Equal(8, first.State.Cases.Count); Assert.Equal(8, first.Operations);
        Assert.All(first.State.Cases, x => Assert.Equal("Fictional response to repository metadata", x.Origin));
        var store = Store(); store.Save(first.State, 0);
        var next = GovernmentEventIntake.Run(Catalog(), store.Load(), events, Epoch.AddDays(1));
        Assert.Equal(10, next.State.Cases.Count); Assert.Equal(2, next.Operations);
        var duplicate = GovernmentEventIntake.Run(Catalog(), next.State, events, Epoch.AddDays(2));
        Assert.Equal(0, duplicate.Operations); Assert.Equal(10, duplicate.State.Observations.Count);
        Assert.Equal(0, GovernmentEventIntake.Run(Catalog(), next.State, events, Epoch.AddDays(1).AddHours(1)).Operations);
    }

    [Fact]
    public void ReopeningRequiresAuthorAndCanonicalReceiptAndPreservesPriorSuccess()
    {
        EnableObservations();
        var original = Run().State;
        var reopened = NormalizeEvents(RepositoryEvent(1, action: "reopened", author: "github-actions[bot]"));
        Assert.Equal(0, GovernmentEventIntake.Run(Catalog(), original, reopened, Epoch).Operations);
        for (var i = 0; i < original.Outbox.Count; i++)
            original.Outbox[i] = original.Outbox[i] with { Status = "Published", RemoteUrl = "https://github.com/Razorsixfive/World.GOV/issues/12" };
        var realIssue = NormalizeEvents(RepositoryEvent(2, action: "reopened"));
        Assert.Equal(0, GovernmentEventIntake.Run(Catalog(), original, realIssue, Epoch).Operations);
        var result = GovernmentEventIntake.Run(Catalog(), original, reopened, Epoch.AddDays(1));
        Assert.Equal(2, result.Operations); Assert.Single(result.State.Cases);
        Assert.Equal(14, result.State.Audit.Count); Assert.Equal(12, original.Audit.Count);
        Assert.Contains(result.State.Audit, x => x.Status == "Closed");
        Assert.Equal(2, result.State.Audit.Count(x => x.Status == "Reopened"));
        Assert.False(result.State.Cases[0].ProblemSolved);
        Assert.Equal(JsonSerializer.Serialize(original.Cases[0].Budget), JsonSerializer.Serialize(result.State.Cases[0].Budget));
        Assert.Single(result.State.Observations);
    }

    [Fact]
    public async Task EventPreviewWritesNoStateAndPublicCaseLinksHaveDistinctProvenance()
    {
        var path = Path.Combine(_root, "events.json");
        File.WriteAllText(path, JsonSerializer.Serialize(new[] { RepositoryEvent(1) }));
        var statePath = Path.Combine(_root, "event-preview.json");
        Assert.Equal(0, await World.GOV.Cli.WorldGovCommand.RunAsync(["government", "observe", "--events", path, "--dry-run", "--root", _root, "--state", statePath]));
        Assert.False(File.Exists(statePath));
        EnableObservations();
        var state = GovernmentEventIntake.Run(Catalog(), new(), NormalizeEvents(RepositoryEvent(1)), Epoch).State;
        var html = await Render(await Portal(state), new() { ["CaseId"] = state.Cases[0].Id });
        Assert.Contains("Observed repository events", html);
        Assert.Contains("The administrative response is fictional", html);
        Assert.Contains("https://github.com/Razorsixfive/World.GOV/issues/12", html);
        Assert.DoesNotContain("untrusted-title", html);
    }

    [Fact]
    public async Task RemoteEventReadsRequireEnablementAndHonorLongerPollingIntervals()
    {
        var stub = new GitHubStub();
        stub.Events.Add(RepositoryEvent(1));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Client(stub).ReadRepositoryEventsAsync());
        Assert.Empty(stub.Methods);
        EnableObservations();
        Assert.Single(await Client(stub).ReadRepositoryEventsAsync());
        Assert.All(stub.Methods, x => Assert.Equal("GET", x));
        stub.PollInterval = "100000";
        var client = Client(stub);
        await client.ReadRepositoryEventsAsync();
        Assert.Equal(TimeSpan.FromSeconds(100000), client.ObservationPollInterval);
        var waiting = new GovernmentState { LastObservationAt = Epoch, NextObservationAt = Epoch.AddSeconds(100000) };
        Assert.Equal(0, GovernmentEventIntake.Run(Catalog(), waiting, NormalizeEvents(RepositoryEvent(1)), Epoch.AddDays(1)).Operations);
    }
}
