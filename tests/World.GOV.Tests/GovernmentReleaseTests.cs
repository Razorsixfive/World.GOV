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
    [Fact]
    public void RelatedCasesKeepGlobalOrderAcrossPolicyGroupsAndExcludePrivateCases()
    {
        var source = Assert.Single(Run().State.Cases);
        var cases = Enumerable.Range(0, 27).Select(index => new AdministrativeCase
        {
            Id = $"TEST-{index:D2}", Title = source.Title, OriginalProblem = source.OriginalProblem,
            AssignedAgency = source.AssignedAgency, CreatedAt = Epoch.AddDays(index / 2),
            OriginalDeadline = Epoch.AddYears(1), CurrentDeadline = Epoch.AddYears(1),
            ApprovedForPublicRelease = index != 25,
            Policies = index % 3 == 0 ? ["GOV-A", "GOV-B", "GOV-A"] : index % 3 == 1 ? ["GOV-B"] : ["gov-a"]
        }).Reverse().ToList();
        var projected = GovernmentProjection.Create(Catalog(), new() { Cases = cases }, Epoch);
        var record = Assert.IsType<PublicCase>(projected["cases/TEST-24.json"]);
        Assert.Equal(new[] { "TEST-22", "TEST-21", "TEST-18", "TEST-19", "TEST-16",
            "TEST-15", "TEST-12", "TEST-13", "TEST-10", "TEST-09" }, record.RelatedCases);
    }

    [Fact]
    public async Task SubstantiveAgencyRecordsRetainProvenanceAndPublishOnlyApprovedDocumentCopies()
    {
        var state = Run().State;
        var item = Assert.Single(state.Cases);
        Assert.NotEmpty(item.Funding); Assert.NotEmpty(item.Evidence); Assert.Single(item.Committees);
        Assert.NotEmpty(item.Documents); Assert.NotEmpty(item.RetentionReviews);
        Assert.All(item.Funding, x => Assert.Equal(0, x.Allocated));
        Assert.Contains(item.Documents, x => x.Body.Contains("COMMITTEE-47", StringComparison.Ordinal));
        var files = GovernmentProjection.Create(Catalog(), state, Epoch);
        var projection = JsonSerializer.Serialize(files, GovernmentCatalog.JsonOptions);
        Assert.DoesNotContain("COMMITTEE-47", projection);
        Assert.Contains("[FICTIONAL REDACTION]", projection);
        var publicCase = Assert.IsType<PublicCase>(files["cases/CASE-00001.json"]);
        Assert.Contains(publicCase.Documents, x => x.VisibleInkPercent == 75);
        Assert.Empty(publicCase.Record.Documents);
        var privateDocument = item.Documents[0];
        state.Cases[0] = item with { Documents = item.Documents.Select(x => x.Id == privateDocument.Id ? x with { ApprovedForPublicRelease = false, PublicBody = "PRIVATE DOCUMENT" } : x).ToArray() };
        var redacted = GovernmentProjection.Create(Catalog(), state, Epoch);
        Assert.DoesNotContain("PRIVATE DOCUMENT", JsonSerializer.Serialize(redacted));
        Assert.DoesNotContain("documents/" + privateDocument.Id + ".json", redacted.Keys);
        var portal = await Portal(state);
        Assert.Contains("Administrative organization", await Render(portal, new() { ["Section"] = "agencies" }));
        Assert.Contains("Agency activity", await Render(portal, new() { ["AgencyId"] = "MFA" }));
    }

    [Fact]
    public async Task RegistryPartitionsLoadIndependentlyAndAllMonthlyAgenciesRespectTheRunBudget()
    {
        Change("government/government.json", json => { json["enabled"] = true; json["scheduledOperations"] = true; });
        var state = new GovernmentState();
        for (var day = 0; day < 10; day++)
        {
            var run = GovernmentScheduler.Run(Catalog(), state, Epoch.AddDays(day));
            Assert.InRange(run.Operations, 0, Catalog().Configuration.Limits.OperationsPerRun);
            Assert.InRange(run.State.Cases.Count - state.Cases.Count, 0, Catalog().Configuration.Limits.CasesPerRun);
            state = run.State;
        }
        Assert.Equal(11, state.Audit.Select(x => x.Event.Recipient).Distinct().Count());
        for (var i = 0; i < 105; i++) state.Cases.Add(new() { Id = $"REGISTRY-{i:D4}", Title = "Registry fixture", OriginalProblem = "Fixture",
            CreatedAt = Epoch, AssignedAgency = "DIA", ApprovedForPublicRelease = true, OriginalDeadline = Epoch.AddYears(1), CurrentDeadline = Epoch.AddYears(1) });
        state = GovernmentCaseReferences.Assign(state);
        var files = GovernmentProjection.Create(Catalog(), state, Epoch);
        var index = Assert.IsType<PublicIndex>(files["cases/index.json"]);
        Assert.True(index.Count > 100);
        Assert.Equal(100, index.Pages[0].Count);
        var portal = await Portal(state);
        var first = await portal.GetGovernmentBatchAsync<PublicCaseSummary>("cases", 0);
        var second = await portal.GetGovernmentBatchAsync<PublicCaseSummary>("cases", 1, first.Index);
        Assert.Same(first.Index, second.Index);
        Assert.Equal(100, first.Items.Count);
        Assert.NotEmpty(second.Items);
        Assert.Empty(first.Items.Select(x => x.Id).Intersect(second.Items.Select(x => x.Id)));
        Assert.Contains("Filters apply to loaded records.", await Render(portal, new() { ["Section"] = "cases" }));
    }
    private GitHubGovernmentClient ArchiveClient(ArchiveGitHubStub stub) => new(new HttpClient(stub)
        { BaseAddress = new Uri("https://api.github.com/") }, Catalog(), Path.Combine(_root, "schemas/government-state-v1.schema.json"));

    [Fact]
    public async Task DormantInitializationCreatesDataOnlyOrphanBranchAndIsIdempotent()
    {
        var stub = new ArchiveGitHubStub();
        await Assert.ThrowsAsync<InvalidOperationException>(() => ArchiveClient(stub).InitializeAsync(Epoch, false));
        Assert.Empty(stub.Requests);
        var first = await ArchiveClient(stub).InitializeAsync(Epoch, true);
        Assert.False(Catalog().Configuration.Enabled);
        Assert.Equal(5, first.State.Cases.Count);
        Assert.All(first.State.Cases, x => Assert.Equal("Fictional simulation", x.Origin));
        Assert.All(first.State.Outbox, x => Assert.Equal("Pending", x.Status));
        Assert.Equal("Razorsixfive/World.GOV", first.State.CanonicalRepository);
        Assert.DoesNotContain(stub.CurrentFiles.Keys, x => x.StartsWith(".github/", StringComparison.Ordinal));
        Assert.Empty(stub.CommitParents[first.Head!]);
        var writes = stub.Requests.Count(x => !x.StartsWith("GET ", StringComparison.Ordinal));
        var again = await ArchiveClient(stub).InitializeAsync(Epoch.AddDays(1), true);
        Assert.Equal(first.Head, again.Head);
        Assert.Equal(writes, stub.Requests.Count(x => !x.StartsWith("GET ", StringComparison.Ordinal)));
        Assert.All(stub.Requests, x => Assert.DoesNotContain("/main", x));
    }

    [Fact]
    public async Task InterruptedInitializationRecoversWithoutReplacingAnExistingBranch()
    {
        var stub = new ArchiveGitHubStub { LoseNextRefResponse = true };
        Assert.False(await ArchiveClient(stub).StateBranchExistsAsync());
        await Assert.ThrowsAsync<HttpRequestException>(() => ArchiveClient(stub).InitializeAsync(Epoch, true));
        var head = stub.Head;
        var recovered = await ArchiveClient(stub).InitializeAsync(Epoch.AddDays(1), true);
        Assert.Equal(head, recovered.Head);
        Assert.Equal(5, recovered.State.Cases.Count);
        stub.CurrentFiles.Remove("state.json");
        Assert.True(await ArchiveClient(stub).StateBranchExistsAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => ArchiveClient(stub).InitializeAsync(Epoch, true));
        Assert.Equal(head, stub.Head);
    }

    [Fact]
    public async Task ArchiveCommitIsAtomicConcurrentSafeAndRecoversAnAmbiguousResponse()
    {
        EnablePublication();
        var stub = new ArchiveGitHubStub();
        var first = await ArchiveClient(stub).InitializeAsync(Epoch, true);
        var changed = new GovernmentEngine(Catalog()).Run(first.State, "administrative-closure", Epoch.AddDays(1)).State;
        stub.LoseNextRefResponse = true;
        await Assert.ThrowsAsync<HttpRequestException>(() => ArchiveClient(stub).SaveStateAsync(first, changed, true));
        var loaded = await ArchiveClient(stub).ReadStateAsync();
        Assert.Equal(6, loaded.State.Cases.Count);
        Assert.Equal(2, loaded.State.Revision);
        var savedHead = loaded.Head;
        var noChange = await ArchiveClient(stub).SaveStateAsync(loaded, loaded.State, true);
        Assert.Equal(savedHead, noChange.Head);
        await Assert.ThrowsAsync<HttpRequestException>(() => ArchiveClient(stub).SaveStateAsync(first, changed with { LastRunAt = Epoch.AddDays(2) }, true));
        Assert.Equal(savedHead, stub.Head);
        Assert.All(stub.RefForces, value => Assert.False(value));
    }

    [Fact]
    public void ArchivalRetainsCaseTombstonesEventDeduplicationAndPublicationReceipts()
    {
        var state = Run().State with { CanonicalRepository = Catalog().Configuration.Repository, LastRunAt = Epoch.AddDays(60), Revision = 4 };
        state.Cases[0] = state.Cases[0] with { Origin = "Fictional simulation" };
        for (var i = 0; i < state.Reports.Count; i++) state.Reports[i] = state.Reports[i] with { Origin = "Fictional simulation" };
        for (var i = 0; i < state.Outbox.Count; i++) state.Outbox[i] = state.Outbox[i] with { Status = "Published", RemoteUrl = "https://github.com/Razorsixfive/World.GOV/issues/123" };
        var package = GovernmentArchive.Pack(state, Catalog());
        Assert.All(GovernmentArchive.ReadIndex(package.Index, Catalog()).Cases, x => Assert.True(x.Archived));
        var directory = Path.Combine(_root, "backup");
        var schema = Path.Combine(_root, "schemas/government-state-v1.schema.json");
        GovernmentArchiveStore.Write(directory, state, Catalog(), schema);
        File.WriteAllText(Path.Combine(directory, "orphan.pending"), "interrupted write");
        var restored = GovernmentArchiveStore.Read(directory, Catalog(), schema);
        Assert.Equal(state.ProcessedEvents.Order(), restored.ProcessedEvents.Order());
        Assert.Equal(state.Audit.Count, restored.Audit.Count);
        Assert.All(restored.Outbox, x => Assert.EndsWith("/123", x.RemoteUrl));
        Assert.Equal(0, Run(restored).Operations);
        restored.Pending.Add(new("REOPEN-ARCHIVED", "case.challenged", "EXECUTIVE", "BPA", Epoch.AddDays(61), "CASE-00001", "CASE-00001", null, 0));
        var resumed = new GovernmentEngine(Catalog()).Run(restored, null, Epoch.AddDays(61), demonstration: true);
        Assert.Contains(resumed.State.Audit, x => x.Id == "REOPEN-ARCHIVED" && x.Operation == "case.reopen");
        Assert.Equal(state.Cases[0].OriginalProblem, resumed.State.Cases[0].OriginalProblem);
        Assert.False(GovernmentArchive.ReadIndex(GovernmentArchive.Pack(resumed.State, Catalog()).Index, Catalog()).Cases[0].Archived);
        var part = package.Files.First();
        File.WriteAllText(Path.Combine(directory, part.Key), "tampered");
        Assert.Throws<InvalidDataException>(() => GovernmentArchiveStore.Read(directory, Catalog(), schema));
    }

    [Fact]
    public async Task LegacyCanonicalMigrationPreservesRecordsAndRejectsDemonstrationPromotion()
    {
        var stub = new ArchiveGitHubStub();
        var initial = GovernmentInitialization.Create(Catalog(), Epoch);
        stub.SetLegacy(initial);
        var old = await ArchiveClient(stub).ReadStateAsync();
        Assert.Null(old.Head);
        var migrated = await ArchiveClient(stub).MigrateAsync(old, true);
        Assert.NotNull(migrated.Head);
        Assert.Equal(2, migrated.State.Revision);
        Assert.Equal(initial.Cases.Select(x => x.Id).Order(), migrated.State.Cases.Select(x => x.Id).Order());
        var historyCount = stub.CommitParents.Count;
        await ArchiveClient(stub).MigrateAsync(migrated, true);
        Assert.Equal(historyCount, stub.CommitParents.Count);
        stub.SetLegacy(Run().State);
        await Assert.ThrowsAsync<InvalidOperationException>(() => ArchiveClient(stub).InitializeAsync(Epoch, true));
    }

    [Fact]
    public async Task CorruptArchiveAndForeignRepositoryFailClosedWithoutWrites()
    {
        var stub = new ArchiveGitHubStub();
        await ArchiveClient(stub).InitializeAsync(Epoch, true);
        var path = stub.CurrentFiles.Keys.First(x => x.StartsWith("objects/", StringComparison.Ordinal));
        stub.CurrentFiles[path] += "broken";
        var head = stub.Head;
        await Assert.ThrowsAsync<InvalidDataException>(() => ArchiveClient(stub).InitializeAsync(Epoch, true));
        Assert.Equal(head, stub.Head);
        var package = GovernmentArchive.Pack(GovernmentInitialization.Create(Catalog(), Epoch), Catalog());
        var foreign = JsonNode.Parse(package.Index)!;
        foreign["repository"] = "somebody/fork";
        Assert.Throws<InvalidDataException>(() => GovernmentArchive.ReadIndex(foreign.ToJsonString(), Catalog()));
        foreign["repository"] = Catalog().Configuration.Repository;
        foreign["schemaVersion"] = 999;
        Assert.Throws<InvalidDataException>(() => GovernmentArchive.ReadIndex(foreign.ToJsonString(), Catalog()));
    }

    [Fact]
    public async Task PartialTwoCasePublicationResumesTheReservedWindowWithoutPublishingExtraCases()
    {
        EnablePublication();
        var stub = new GitHubStub { FailWriteNumber = 2 };
        var durable = Run(scenario: "bootstrap").State;
        Task Checkpoint(GovernmentState state)
        { durable = JsonSerializer.Deserialize<GovernmentState>(JsonSerializer.Serialize(state, GovernmentCatalog.JsonOptions), GovernmentCatalog.JsonOptions)!; return Task.CompletedTask; }
        await Assert.ThrowsAsync<HttpRequestException>(() => Client(stub).PublishAsync(durable, Epoch, true, checkpoint: Checkpoint));
        Assert.Single(stub.Issues);
        Assert.Single(durable.PublicationCases);
        Assert.Single(durable.Outbox, x => x.Status == "Published");
        stub.FailWriteNumber = 0;
        durable = await Client(stub).PublishAsync(durable, Epoch.AddMinutes(1), true, checkpoint: Checkpoint);
        Assert.Equal(2, stub.Issues.Count);
        Assert.Empty(durable.PublicationCases);
        await Client(stub).PublishAsync(durable, Epoch.AddHours(1), true, checkpoint: Checkpoint);
        Assert.Equal(2, stub.Issues.Count);
    }

    [Fact]
    public async Task FullCanonicalPublicationPipelineExportsVisibleCasesReportsAndAgencyActivity()
    {
        EnablePublication();
        Change("government/government.json", json => { json["scheduledOperations"] = true; json["websitePublication"] = true; });
        var stub = new ArchiveGitHubStub();
        var initial = await ArchiveClient(stub).InitializeAsync(Epoch, true);
        var operated = GovernmentScheduler.Run(Catalog(), initial.State, Epoch.AddDays(1), includeBootstrap: true);
        var remote = await ArchiveClient(stub).SaveStateAsync(initial, operated.State, true);
        var client = ArchiveClient(stub);
        var published = await client.PublishAsync(remote.State, Epoch.AddDays(1), true,
            checkpoint: async state => remote = await client.SaveStateAsync(remote, state with { Revision = remote.State.Revision }, true));
        var fetched = await ArchiveClient(stub).ReadStateAsync();
        Assert.Equal(2, fetched.State.Outbox.Count(x => x.Status == "Published"));
        Assert.NotEmpty(stub.Issues.Issues);
        var statePath = Path.Combine(_root, "canonical.json");
        Store(statePath).Save(fetched.State, 0, preserveRevision: true);
        var output = StaticSiteExporter.Export(ContentCatalog.Load(_root), "published", "succeeded", statePath);
        GovernmentPublicationVerifier.Verify(output, Catalog(), fetched.State);
        var compressedPath = Path.Combine(output, "government/cases/DIA-001.json.gz");
        using (var stream = File.Create(compressedPath))
        using (var zip = new System.IO.Compression.GZipStream(stream, System.IO.Compression.CompressionMode.Compress))
            zip.Write(Encoding.UTF8.GetBytes(File.ReadAllText(Path.Combine(output, "government/cases/DIA-001.json"))));
        GovernmentPublicationVerifier.Verify(output, Catalog(), fetched.State);
        using (var stream = File.Create(compressedPath))
        using (var zip = new System.IO.Compression.GZipStream(stream, System.IO.Compression.CompressionMode.Compress)) zip.Write(Encoding.UTF8.GetBytes("stale copy"));
        Assert.Throws<InvalidDataException>(() => GovernmentPublicationVerifier.Verify(output, Catalog(), fetched.State));
        File.Delete(compressedPath);
        var portal = await Portal(fetched.State);
        Assert.Contains("DIA-001", await Render(portal, new() { ["Section"] = "investigations" }));
        Assert.Contains("DIA", await Render(portal, new() { ["Section"] = "activity" }));
        Assert.Contains("DIA", await Render(portal, new() { ["Section"] = "reports" }));
        Assert.Contains("https://github.com/Razorsixfive/World.GOV/issues/", await Render(portal, new() { ["CaseId"] = "DIA-001" }));
        File.WriteAllText(Path.Combine(output, "government/cases/DIA-001.json"), "{}");
        Assert.Throws<InvalidDataException>(() => GovernmentPublicationVerifier.Verify(output, Catalog(), fetched.State));
    }

    private sealed class ArchiveGitHubStub : HttpMessageHandler
    {
        public List<string> Requests { get; } = [];
        public List<bool> RefForces { get; } = [];
        public Dictionary<string, string[]> CommitParents { get; } = [];
        private readonly Dictionary<string, Dictionary<string, string>> Trees = [];
        private readonly Dictionary<string, string> Commits = [];
        public string? Head { get; private set; }
        public Dictionary<string, string> CurrentFiles => Trees[Commits[Head!]];
        public bool LoseNextRefResponse { get; set; }
        public GitHubStub Issues { get; } = new();
        private int Serial;
        private string Sha() => (++Serial).ToString("x40");
        public void SetLegacy(GovernmentState state)
        {
            var tree = Sha(); Trees[tree] = new() { ["state.json"] = JsonSerializer.Serialize(state, GovernmentCatalog.JsonOptions) };
            Head = Sha(); Commits[Head] = tree; CommitParents[Head] = [];
        }
        private static HttpResponseMessage Json(object value) => new(HttpStatusCode.OK)
            { Content = new StringContent(JsonSerializer.Serialize(value, GovernmentCatalog.JsonOptions)) };
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri!.AbsolutePath.Replace("/repos/Razorsixfive/World.GOV/", "", StringComparison.Ordinal);
            Requests.Add(request.Method + " " + path);
            var body = request.Content is null ? null : JsonNode.Parse(await request.Content.ReadAsStringAsync(cancellationToken))!;
            if (path.StartsWith("contents/", StringComparison.Ordinal))
            {
                var reference = Uri.UnescapeDataString(request.RequestUri.Query.Split("ref=")[1]);
                var commit = reference == "government-state" ? Head : reference;
                if (commit is null || !Commits.ContainsKey(commit) || !Trees[Commits[commit]].TryGetValue(path[9..], out var content)) return new(HttpStatusCode.NotFound);
                return Json(new { type = "file", encoding = "base64", sha = "file-sha", content = Convert.ToBase64String(Encoding.UTF8.GetBytes(content)) });
            }
            if (path == "git/ref/heads/government-state") return Head is null ? new(HttpStatusCode.NotFound) : Json(new { @object = new { sha = Head } });
            if (path.StartsWith("git/commits/", StringComparison.Ordinal)) return Json(new { tree = new { sha = Commits[path[12..]] } });
            if (path == "git/trees")
            {
                var tree = body!["base_tree"] is { } baseline ? new Dictionary<string, string>(Trees[baseline.GetValue<string>()]) : new();
                foreach (var entry in body["tree"]!.AsArray()) tree[entry!["path"]!.GetValue<string>()] = entry["content"]!.GetValue<string>();
                var sha = Sha(); Trees[sha] = tree; return Json(new { sha });
            }
            if (path == "git/commits")
            {
                var sha = Sha(); Commits[sha] = body!["tree"]!.GetValue<string>();
                CommitParents[sha] = body["parents"]!.AsArray().Select(x => x!.GetValue<string>()).ToArray();
                return Json(new { sha });
            }
            if (path is "git/refs" or "git/refs/heads/government-state")
            {
                var sha = body!["sha"]!.GetValue<string>();
                if (path == "git/refs")
                {
                    Assert.Equal("refs/heads/government-state", body["ref"]!.GetValue<string>());
                    if (Head is not null) return new(HttpStatusCode.UnprocessableEntity);
                }
                else
                {
                    RefForces.Add(body["force"]!.GetValue<bool>());
                    if (CommitParents[sha].Single() != Head) return new(HttpStatusCode.UnprocessableEntity);
                }
                Head = sha;
                if (LoseNextRefResponse) { LoseNextRefResponse = false; throw new HttpRequestException("Lost ref acknowledgement"); }
                return Json(new { @object = new { sha } });
            }
            return await new HttpMessageInvoker(Issues, disposeHandler: false).SendAsync(request, cancellationToken);
        }
    }
}
