using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests
{
    private void EnablePublication() => Change("government/government.json", json => { json["enabled"] = true; json["gitHubWrites"] = true; });
    private GitHubGovernmentClient Client(GitHubStub handler) => new(new HttpClient(handler) { BaseAddress = new Uri("https://api.github.com/") }, Catalog(), Path.Combine(_root, "schemas", "government-state-v1.schema.json"));

    [Fact]
    public async Task PublicationRequiresAllActualAuthorizationGatesBeforeAnyHttpRequest()
    {
        var stub = new GitHubStub();
        await Assert.ThrowsAsync<InvalidOperationException>(() => Client(stub).PublishAsync(Run().State, Epoch, true));
        EnablePublication();
        await Assert.ThrowsAsync<InvalidOperationException>(() => Client(stub).PublishAsync(Run().State, Epoch, false));
        Assert.Empty(stub.Methods);
    }

    [Fact]
    public async Task PublicationAggregatesCanonicalReportsAndRecoversLostReceiptsWithoutDuplicateIssues()
    {
        EnablePublication();
        var stub = new GitHubStub();
        var original = Run().State;
        var published = await Client(stub).PublishAsync(original, Epoch, true);
        Assert.Single(stub.Issues);
        Assert.Equal(12, published.Outbox.Count(x => x.Status == "Published"));
        Assert.All(original.Outbox, x => Assert.Equal("Pending", x.Status));
        Assert.Contains(original.Reports[0].Body, stub.Issues[0]["body"]!.GetValue<string>());
        Assert.Contains("Underlying problem solved: False", stub.Issues[0]["body"]!.GetValue<string>());
        // Simulate successful issue publication followed by failed durable receipt persistence.
        var recovered = await Client(stub).PublishAsync(original, Epoch.AddMinutes(1), true);
        Assert.Single(stub.Issues);
        Assert.Single(stub.Methods, x => x == "POST");
        Assert.All(recovered.Outbox, x => Assert.Equal("Published", x.Status));
    }

    [Fact]
    public async Task AmbiguousWriteIsReconciledWithoutBlindHttpRetry()
    {
        EnablePublication();
        var stub = new GitHubStub { LoseNextWriteResponse = true };
        var state = Run().State;
        await Assert.ThrowsAsync<HttpRequestException>(() => Client(stub).PublishAsync(state, Epoch, true));
        Assert.Single(stub.Issues);
        Assert.Single(stub.Methods, x => x == "POST");
        var resumed = await Client(stub).PublishAsync(state, Epoch.AddMinutes(1), true);
        Assert.Single(stub.Issues);
        Assert.All(resumed.Outbox, x => Assert.Equal("Published", x.Status));
    }

    [Fact]
    public async Task RealContributorIssueWithForgedMarkerCannotBeModified()
    {
        EnablePublication();
        var stub = new GitHubStub();
        var forged = GitHubStub.Issue(10, "[World.GOV fiction] CASE-00001 — Implementation of common sense", "<!-- worldgov-case:CASE-00001 -->\nReal bug report", "real-contributor");
        stub.Issues.Add(forged);
        await Client(stub).PublishAsync(Run().State, Epoch, true);
        Assert.Equal("<!-- worldgov-case:CASE-00001 -->\nReal bug report", forged["body"]!.GetValue<string>());
        Assert.DoesNotContain("PATCH", stub.Methods);
        Assert.Equal(2, stub.Issues.Count);
    }

    [Fact]
    public async Task ActualPublicationFrequencyAndCountAreIndependentOfFictionalBudget()
    {
        EnablePublication();
        var stub = new GitHubStub();
        var state = Run(scenario: "bootstrap").State;
        var published = await Client(stub).PublishAsync(state, Epoch, true);
        Assert.Equal(GitHubGovernmentClient.MaximumPublications, stub.Issues.Count);
        var count = stub.Methods.Count;
        await Client(stub).PublishAsync(published, Epoch.AddHours(1), true);
        Assert.Equal(count, stub.Methods.Count);
        var later = await Client(stub).PublishAsync(published, Epoch.AddDays(1), true);
        Assert.Equal(4, stub.Issues.Count);
        Assert.Single(later.Outbox, x => x.Status == "Pending");
    }

    [Fact]
    public async Task DisabledAgencyCannotPublishItsQueuedReports()
    {
        EnablePublication();
        var state = Run(scenario: "bootstrap").State;
        Change("government/agencies/dia/agency.json", json => json["enabled"] = false);
        var stub = new GitHubStub();
        var result = await Client(stub).PublishAsync(state, Epoch, true);
        Assert.Empty(stub.Methods);
        Assert.All(result.Outbox, x => Assert.Equal("Pending", x.Status));
    }

    [Fact]
    public async Task StateBranchWriteUsesShaAndRejectsConcurrentChanges()
    {
        EnablePublication();
        var stub = new GitHubStub();
        var client = Client(stub);
        var first = await client.ReadStateAsync();
        var updated = await client.SaveStateAsync(first, Run().State, true);
        Assert.Equal(1, updated.State.Revision);
        Assert.Equal("revision-1", updated.Sha);
        await Assert.ThrowsAsync<HttpRequestException>(() => client.SaveStateAsync(first, Run(scenario: "bootstrap").State, true));
        Assert.Single(stub.State.Cases);
        Assert.Equal(2, stub.Methods.Count(x => x == "PUT"));
    }

    [Fact]
    public async Task PublicForkCollectionExcludesPrivateRepositoriesAndPersonalFields()
    {
        var stub = new GitHubStub();
        var forks = await Client(stub).ReadPublicForksAsync();
        var fork = Assert.Single(forks);
        Assert.Equal("citizen/public-republic", fork.Name);
        var json = JsonSerializer.Serialize(forks);
        Assert.DoesNotContain("private-republic", json);
        Assert.DoesNotContain("private-email", json);
        Assert.All(stub.Methods, x => Assert.Equal("GET", x));
    }

    [Fact]
    public async Task BoundedPublicationNeverAcknowledgesReportsOmittedFromTheIssue()
    {
        EnablePublication();
        var state = Run().State;
        var sample = state.Reports[0];
        for (var i = 0; i < 15; i++)
        {
            var report = sample with { Id = $"EXTRA-{i:D3}", At = Epoch.AddMinutes(i + 1) };
            state.Reports.Add(report);
            state.Outbox.Add(new(report.Id, report.Id, report.Title, report.Body));
        }
        var stub = new GitHubStub();
        var first = await Client(stub).PublishAsync(state, Epoch, true);
        Assert.Equal(20, first.Outbox.Count(x => x.Status == "Published"));
        Assert.Equal(7, first.Outbox.Count(x => x.Status == "Pending"));
        foreach (var receipt in first.Outbox.Where(x => x.Status == "Published"))
            Assert.Contains($"<!-- worldgov:{receipt.ReportId} -->", stub.Issues[0]["body"]!.GetValue<string>());
        var second = await Client(stub).PublishAsync(first, Epoch.AddDays(1), true);
        Assert.All(second.Outbox, x => Assert.Equal("Published", x.Status));
        Assert.Single(stub.Issues);
    }

    [Fact]
    public async Task RemoteDryRunFailsBeforeCredentialsOrAnySideEffect()
    {
        var path = Path.Combine(_root, "must-not-exist.json");
        Assert.Equal(1, await World.GOV.Cli.WorldGovCommand.RunAsync(["government", "remote", "run", "--dry-run", "--allow-write", "--root", _root, "--state", path]));
        Assert.False(File.Exists(path));
    }

    [Fact]
    public async Task PublicFinancialDeadlineAndRevolutionViewsUseCanonicalRecords()
    {
        var state = Run().State with { ForksObservedAt = Epoch, Revolutions = [new(1, "citizen/republic", "https://github.com/citizen/republic", Epoch, Epoch)] };
        var portal = await Portal(state);
        var budgets = await Render(portal, new() { ["Section"] = "budgets" });
        Assert.Contains("Original overrun", budgets);
        Assert.Contains("2,500", budgets);
        Assert.Contains("4,500", budgets);
        Assert.Contains("2028-01-01", await Render(portal, new() { ["Section"] = "deadlines" }));
        Assert.Contains("https://github.com/citizen/republic", await Render(portal, new() { ["Section"] = "revolutions" }));
        Assert.Contains("MOT", await Render(portal, new() { ["Section"] = "news" }));
        Assert.Contains("Only documents explicitly approved", await Render(portal, new() { ["Section"] = "transparency" }));
    }

    private sealed class GitHubStub : HttpMessageHandler
    {
        public List<string> Methods { get; } = [];
        public List<JsonObject> Issues { get; } = [];
        public List<JsonObject> Events { get; } = [];
        public string PollInterval { get; set; } = "60";
        public GovernmentState State { get; private set; } = new();
        public bool LoseNextWriteResponse { get; set; }
        public int FailWriteNumber { get; set; }
        private int IssueWrites;
        private int Revision;
        public static JsonObject Issue(int number, string title, string body, string author) => new()
        {
            ["number"] = number, ["title"] = title, ["body"] = body,
            ["user"] = new JsonObject { ["login"] = author },
            ["html_url"] = $"https://github.com/Razorsixfive/World.GOV/issues/{number}"
        };
        private static HttpResponseMessage Json(object value) => new(HttpStatusCode.OK)
        { Content = new StringContent(JsonSerializer.Serialize(value, GovernmentCatalog.JsonOptions)) };
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Methods.Add(request.Method.Method);
            var path = request.RequestUri!.AbsolutePath;
            if (path.EndsWith("/events", StringComparison.Ordinal))
            {
                var response = Json(Events);
                response.Headers.Add("X-Poll-Interval", PollInterval);
                return response;
            }
            if (path.EndsWith("/contents/state.json", StringComparison.Ordinal))
            {
                if (request.Method == HttpMethod.Get) return Json(new { type = "file", encoding = "base64", sha = "revision-" + Revision,
                    content = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(State, GovernmentCatalog.JsonOptions))) });
                var body = JsonNode.Parse(await request.Content!.ReadAsStringAsync(cancellationToken))!;
                if (body["sha"]!.GetValue<string>() != "revision-" + Revision) return new(HttpStatusCode.Conflict);
                Assert.Equal("government-state", body["branch"]!.GetValue<string>());
                State = JsonSerializer.Deserialize<GovernmentState>(Encoding.UTF8.GetString(Convert.FromBase64String(body["content"]!.GetValue<string>())), GovernmentCatalog.JsonOptions)!;
                Revision++;
                return Json(new { content = new { sha = "revision-" + Revision } });
            }
            if (path.EndsWith("/forks", StringComparison.Ordinal)) return Json(new[]
            {
                new { id = 1, full_name = "citizen/public-republic", html_url = "https://github.com/citizen/public-republic", created_at = Epoch, updated_at = Epoch, @private = false, fork = true, email = "private-email" },
                new { id = 2, full_name = "citizen/private-republic", html_url = "https://github.com/citizen/private-republic", created_at = Epoch, updated_at = Epoch, @private = true, fork = true, email = "private-email" }
            });
            if (request.Method == HttpMethod.Get) return Json(Issues);
            if (++IssueWrites == FailWriteNumber) return new(HttpStatusCode.ServiceUnavailable);
            var payload = JsonNode.Parse(await request.Content!.ReadAsStringAsync(cancellationToken))!;
            JsonObject issue;
            if (request.Method == HttpMethod.Post)
            {
                issue = Issue(Issues.Count + 100, payload["title"]!.GetValue<string>(), payload["body"]!.GetValue<string>(), "github-actions[bot]");
                Issues.Add(issue);
            }
            else
            {
                issue = Issues.Single(x => x["number"]!.GetValue<int>().ToString() == path.Split('/').Last());
                issue["title"] = payload["title"]!.DeepClone(); issue["body"] = payload["body"]!.DeepClone();
            }
            if (LoseNextWriteResponse) { LoseNextWriteResponse = false; throw new HttpRequestException("Simulated connection loss after server accepted the write."); }
            return Json(issue);
        }
    }
}
