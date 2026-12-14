using System.Text.Json;
using System.Text.Json.Nodes;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class McpProcessTests
{
    [Fact]
    public async Task OptedInSessionPreviewsASeedIncidentWithoutChangingAuthoredInputsOrDrafts()
    {
        var fixture = Fixture();
        var staging = StageDirectory();
        var before = Hashes(fixture);
        await using var server = await Session.StartAsync(fixture, staging);
        var tools = (await server.Request("tools/list")).GetProperty("tools").EnumerateArray()
            .ToDictionary(tool => tool.GetProperty("name").GetString()!, tool => tool.GetProperty("annotations"));
        Assert.Equal(33, tools.Count);
        Assert.False(tools["draft_incident"].GetProperty("readOnlyHint").GetBoolean());
        Assert.False(tools["draft_incident"].GetProperty("destructiveHint").GetBoolean());
        Assert.True(tools["discard_draft"].GetProperty("destructiveHint").GetBoolean());
        Assert.True(tools["preview_draft_batch"].GetProperty("readOnlyHint").GetBoolean());
        Assert.True((await server.Tool("get_repository_context")).GetProperty("draftingEnabled").GetBoolean());

        var record = IncidentDraft(fixture);
        var incident = await Stage(server, "incident", "QAA-1400-999", record, country: "QAA");
        Assert.Equal("unreviewed", incident.GetProperty("status").GetString());
        Assert.Equal("localMcp", incident.GetProperty("origin").GetString());
        Assert.Equal(1, incident.GetProperty("version").GetInt32());
        Assert.Equal(TimeSpan.Zero, incident.GetProperty("createdUtc").GetDateTimeOffset().Offset);
        var stagedBefore = Hashes(staging);
        var preview = await Review(server, "preview_draft_batch", [incident]);
        Assert.True(preview.GetProperty("valid").GetBoolean(), preview.GetRawText());
        Assert.Equal("requiresHumanReview", preview.GetProperty("historicalSourceVerification").GetString());
        Assert.Equal("requiresHumanReview", preview.GetProperty("maintainerApproval").GetString());
        var change = Items(preview).Single();
        Assert.Equal("proposed", change.GetProperty("status").GetString());
        Assert.Contains("incidentFiles", change.GetProperty("manifestChange").GetString());
        Assert.Contains(change.GetProperty("addedReferences").EnumerateArray(), item => item.GetString() == "incident:QAA-0900-002");
        Assert.Equal("unknown_incident", await ToolCode(server, "get_incident", new { id = "QAA-1400-999" }));
        Assert.True((await server.Tool("validate_content")).GetProperty("valid").GetBoolean());
        Assert.Equal(stagedBefore, Hashes(staging));
        Assert.Equal(before, Hashes(fixture));
        await server.StopAsync();

        await using var restarted = await Session.StartAsync(fixture, staging);
        var read = await restarted.Tool("get_draft", new { draftId = DraftKey(incident) });
        Assert.Equal(record["historical"]!["uncertainty"]!.GetValue<string>(),
            read.GetProperty("record").GetProperty("historical").GetProperty("uncertainty").GetString());
        var pinned = preview.GetProperty("baseRevision").GetString();
        var repeated = await Review(restarted, "preview_draft_batch", [incident], pinned);
        Assert.True(JsonElement.DeepEquals(preview, repeated));

        var incidentPath = FixtureIncident(fixture);
        var oldTime = File.GetLastWriteTimeUtc(incidentPath);
        var oldText = File.ReadAllText(incidentPath);
        File.WriteAllText(incidentPath, oldText.Replace("Synthetic fixture diagnostic.", "Synthetic updated diagnostic.", StringComparison.Ordinal));
        File.SetLastWriteTimeUtc(incidentPath, oldTime);
        var afterEdit = Hashes(fixture);
        await Review(restarted, "validate_draft_batch", [incident], error: "base_changed");
        Assert.Equal(afterEdit, Hashes(fixture));
        await restarted.StopAsync();

        await using var revised = await Session.StartAsync(fixture, staging);
        await Review(revised, "preview_draft_batch", [incident], pinned, error: "base_changed");
        var latest = await Review(revised, "preview_draft_batch", [incident]);
        Assert.NotEqual(pinned, latest.GetProperty("baseRevision").GetString());
        Assert.True(latest.GetProperty("valid").GetBoolean(), latest.GetRawText());
        await revised.StopAsync();
    }

    [Fact]
    public async Task BatchChecksAllRecordKindsCombinedReferencesAndDeterministicReviewFindings()
    {
        var fixture = Fixture();
        var before = Hashes(fixture);
        var country = Path.GetDirectoryName(Path.GetDirectoryName(FixtureIncident(fixture))!)!;
        await using var server = await Session.StartAsync(fixture, StageDirectory());
        var incident = IncidentDraft(fixture);
        incident["historical"]!["sources"] = new JsonArray("SRC-QAA-FIXTURE-DRAFT");
        incident["satire"]!["standards"] = new JsonArray("GOV-FIXTURE-999");
        incident["satire"]!["administrativePatterns"] = new JsonArray("ADP-999");
        incident["globalEventId"] = "draft-shared-1400";
        SetRecordedYear(incident);
        var first = await Stage(server, "incident", "QAA-1400-999", incident, country: "QAA");
        var missing = await Review(server, "validate_draft_batch", [first]);
        Assert.False(missing.GetProperty("valid").GetBoolean());
        Assert.Contains("GOVDATA017", Codes(missing));
        Assert.Contains("GOVDATA037", Codes(missing));
        Assert.Contains("GOVADMIN002", Codes(missing));

        var source = JsonNode.Parse(File.ReadAllText(Path.Combine(country, "sources.json")))!["sources"]![2]!.DeepClone();
        source["id"] = "SRC-QAA-FIXTURE-DRAFT";
        source["url"] = source["url"]!.GetValue<string>().Replace("worldgov", "WORLDGOV", StringComparison.Ordinal) + "#draft";
        var sourceDraft = await Stage(server, "source", "SRC-QAA-FIXTURE-DRAFT", source, country: "QAA");
        var standard = await Stage(server, "standard", "GOV-FIXTURE-999",
            new { markdown = "# GOV-FIXTURE-999: Synthetic evidence handling\n\nSynthetic fixture only." }, country: "QAA");
        var patternPath = Directory.EnumerateFiles(Path.Combine(fixture, "government", "patterns"), "*.json", SearchOption.AllDirectories).Single();
        var pattern = JsonNode.Parse(File.ReadAllText(patternPath))!;
        pattern["id"] = "ADP-999";
        pattern["relatedPatterns"] = new JsonArray("ADP-901");
        pattern["scenarios"] = new JsonArray();
        pattern["historicalIncidents"] = new JsonArray("QAA-1400-999");
        pattern["policies"] = new JsonArray("QAA:GOV-FIXTURE-999");
        var patternDraft = await Stage(server, "administrative_pattern", "ADP-999", pattern);
        var period = JsonNode.Parse(File.ReadAllText(Path.Combine(country, "history.json")))!["periods"]![1]!.DeepClone();
        period["id"] = "QAA-HIST-DRAFT";
        period["evidence"]!["sources"] = new JsonArray("SRC-QAA-FIXTURE-DRAFT");
        period["incidentIds"] = new JsonArray("QAA-1400-999");
        var periodDraft = await Stage(server, "constitutional_period", "QAA-HIST-DRAFT", period, country: "QAA");
        var english = await Stage(server, "translation", "Synthetic count {0}", new { value = "Synthetic count {0}" }, locale: "en-US");
        var danish = await Stage(server, "translation", "Synthetic count {0}", new { value = "Syntetisk antal {0}" }, locale: "da-DK");

        var peer = IncidentDraft(fixture);
        peer["id"] = "QAA-1400-998";
        peer["relations"]![0]!["incidentId"] = "QAA-1400-999";
        peer["globalEventId"] = "draft-shared-1400";
        peer["historical"]!["sources"] = new JsonArray("SRC-QAA-FIXTURE-DRAFT");
        SetRecordedYear(peer);
        var second = await Stage(server, "incident", "QAA-1400-998", peer, country: "QAA");
        JsonElement[] batch = [first, sourceDraft, standard, patternDraft, periodDraft, english, danish, second];
        var validated = await Review(server, "validate_draft_batch", batch);
        Assert.True(validated.GetProperty("valid").GetBoolean(), validated.GetRawText());
        var findings = await Review(server, "preview_draft_batch", batch, section: "findings", limit: 25);
        foreach (var expected in new[] { "GOVDRAFT010", "GOVDRAFT011", "GOVDRAFT012", "GOVDRAFT014", "GOVDRAFT015", "GOVDRAFT016" })
            Assert.Contains(expected, Codes(findings));
        var paged = await Review(server, "preview_draft_batch", batch, limit: 1);
        Assert.Equal(1, paged.GetProperty("page").GetProperty("nextOffset").GetInt32());
        Assert.Contains("source:SRC-QAA-FIXTURE-DRAFT", Items(paged).Single().GetProperty("addedReferences").GetRawText());
        Assert.Contains("GOVDRAFT004", Codes(await Review(server, "validate_draft_batch", [danish])));

        var wrongTranslation = await server.Tool("update_draft", new { draftId = DraftKey(danish), version = 1, record = new { value = "Syntetisk antal {1}" } });
        var wrong = await Review(server, "validate_draft_batch", [english, wrongTranslation]);
        Assert.Contains("GOVI18N005", Codes(wrong));
        var duplicate = await Stage(server, "incident", "QAA-1400-003", JsonNode.Parse(File.ReadAllText(FixtureIncident(fixture)))!, country: "QAA");
        var duplicateReview = await Review(server, "validate_draft_batch", [duplicate]);
        Assert.Contains("GOVDRAFT003", Codes(duplicateReview));
        var alternative = await Stage(server, "incident", "QAA-1400-999", incident, country: "QAA");
        Assert.Equal(2, Codes(await Review(server, "validate_draft_batch", [first, alternative])).Count(code => code == "GOVDRAFT003"));
        var malformed = await Stage(server, "incident", "QAA-1400-997", new { title = "Incomplete" }, country: "QAA");
        Assert.Contains("GOVDRAFT001", Codes(await Review(server, "validate_draft_batch", [malformed])));
        Assert.Equal(before, Hashes(fixture));
        await server.StopAsync();

        static void SetRecordedYear(JsonNode record)
        {
            record["date"]!["precision"] = "year";
            record["date"]!["circa"] = false;
        }
    }

    [Fact]
    public async Task ExplicitReplacementShowsChangedFieldsAndReferenceRemovals()
    {
        var fixture = Fixture();
        var before = Hashes(fixture);
        await using var server = await Session.StartAsync(fixture, StageDirectory());
        var record = JsonNode.Parse(File.ReadAllText(FixtureIncident(fixture)))!;
        record["title"] = "Edited synthetic title";
        record["relations"] = new JsonArray();
        var draft = await Stage(server, "incident", "QAA-1400-003", record, country: "QAA", intent: "replace");
        var preview = await Review(server, "preview_draft_batch", [draft]);
        Assert.True(preview.GetProperty("valid").GetBoolean(), preview.GetRawText());
        var change = Items(preview).Single();
        Assert.Contains("QAA-1400-003.json", change.GetProperty("authoredPath").GetString());
        Assert.Equal(new[] { "relations", "title" }, change.GetProperty("changedFields").EnumerateArray().Select(value => value.GetString()));
        Assert.Equal("incident:QAA-0900-002", change.GetProperty("removedReferences")[0].GetString());
        Assert.Equal(0, change.GetProperty("addedReferenceCount").GetInt32());
        Assert.Equal(before, Hashes(fixture));
        var wrongId = await Stage(server, "incident", "QAA-1400-999", record, country: "QAA", intent: "replace");
        Assert.Contains("GOVDRAFT002", Codes(await Review(server, "validate_draft_batch", [wrongId])));
        await server.StopAsync();
    }

    [Fact]
    public async Task StagingChecksEveryPathAndEnforcesTransportRecordAndBatchLimits()
    {
        var fixture = Fixture();
        var inside = Directory.CreateDirectory(Path.Combine(fixture, "staging")).FullName;
        var occupied = StageDirectory("occupied");
        File.WriteAllText(Path.Combine(occupied, "keep.txt"), "Keep this independent content.");
        var linked = Path.Combine(_temp.FullName, "linked-staging");
        await CreateDirectoryLink(linked, occupied);
        var editorial = StageDirectory("editorial");
        var insideEditorial = Directory.CreateDirectory(Path.Combine(editorial, "countries", "germany")).FullName;
        var reserved = StageDirectory("worldgov-packs-empty");
        var protectedRoot = StageDirectory("independent");
        var child = Directory.CreateDirectory(Path.Combine(protectedRoot, "child")).FullName;
        foreach (var pair in new[] { (child, protectedRoot), (protectedRoot, child), (child, child) })
        {
            await using var denied = new Session(fixture, pair.Item1, pair.Item2);
            Assert.Equal(1, await denied.ExitCodeAsync());
        }
        Assert.Empty(Directory.EnumerateFileSystemEntries(child));
        var git = StageDirectory("other-checkout");
        Directory.CreateDirectory(Path.Combine(git, ".git"));
        var insideGit = Directory.CreateDirectory(Path.Combine(git, "drafts")).FullName;
        var bareGit = StageDirectory("other-git-metadata");
        File.WriteAllText(Path.Combine(bareGit, "HEAD"), "ref: refs/heads/main\n");
        Directory.CreateDirectory(Path.Combine(bareGit, "objects"));
        var insideBareGit = Directory.CreateDirectory(Path.Combine(bareGit, "refs", "heads")).FullName;
        var before = Hashes(fixture);
        var occupiedBefore = Hashes(occupied);
        try
        {
            foreach (var invalid in new[] { inside, occupied, linked, reserved, editorial, insideEditorial, insideGit, insideBareGit,
                StageDirectory("World.GOV.Content"), StageDirectory("World.GOV.Experiments"), StageDirectory("rehearsal"),
                Path.GetDirectoryName(fixture)! })
            {
                await using var denied = new Session(fixture, invalid);
                Assert.Equal(1, await denied.ExitCodeAsync());
                Assert.Null(await denied.Process.StandardOutput.ReadLineAsync());
            }
        }
        finally { Directory.Delete(linked); }
        Assert.Empty(Directory.EnumerateFileSystemEntries(insideBareGit));
        await using (var relative = new Session(fixture, "../stage"))
            Assert.Equal(2, await relative.ExitCodeAsync());

        var staging = StageDirectory();
        await using var server = await Session.StartAsync(fixture, staging);
        Assert.Equal("record_limit", await ToolCode(server, "draft_standard", new { recordId = "GOV-DRAFT-LIMIT", country = "QAA",
            record = new { markdown = new string('x', 8192) } }));
        Assert.Equal("invalid_argument", await ToolCode(server, "draft_incident", new { recordId = "QAA-1400-999", country = "QAA",
            record = new { }, path = inside }));
        using var duplicateJson = JsonDocument.Parse("""{"title":"first","title":"second"}""");
        Assert.Equal("invalid_argument", await ToolCode(server, "draft_incident", new { recordId = "QAA-1400-999", country = "QAA",
            record = duplicateJson.RootElement }));
        Assert.Equal("invalid_argument", await ToolCode(server, "discard_draft", new { draftId = "../outside", version = 1 }));
        var drafts = new List<JsonElement>();
        for (var index = 0; index < 7; index++)
        {
            var id = $"GOV-DRAFT-LIMIT-{index}";
            drafts.Add(await Stage(server, "standard", id, new { markdown = $"# {id}: Bounded record {index}\n{new string('x', 7500)}" }, country: "QAA"));
        }
        await Review(server, "validate_draft_batch", [.. drafts], error: "batch_limit");
        await Review(server, "validate_draft_batch", Enumerable.Repeat(drafts[0], 17).ToArray(), error: "batch_limit");
        await Review(server, "validate_draft_batch", [drafts[0], drafts[0]], error: "invalid_argument");
        var redirected = Path.Combine(staging, "draft.pending");
        await CreateDirectoryLink(redirected, occupied);
        Assert.Equal("staging_unavailable", await ToolCode(server, "update_draft", new { draftId = DraftKey(drafts[0]), version = 1,
            record = new { markdown = "change" } }));
        Assert.Equal(occupiedBefore, Hashes(occupied));
        Directory.Delete(redirected);
        Assert.Equal(1, (await server.Tool("get_draft", new { draftId = DraftKey(drafts[0]) })).GetProperty("draft").GetProperty("version").GetInt32());
        Assert.Equal(before, Hashes(fixture));
        await server.StopAsync();
    }

    [Fact]
    public async Task HardLinkedDraftCannotBeReadOrReplaced()
    {
        if (!OperatingSystem.IsWindows() && !OperatingSystem.IsLinux()) return;
        var fixture = Fixture();
        var staging = StageDirectory();
        await using var server = await Session.StartAsync(fixture, staging);
        var record = new { markdown = "# GOV-TEST: Private proposal" };
        var draftId = DraftKey(await Stage(server, "standard", "GOV-TEST", record, country: "QAA"));
        var file = Path.Combine(staging, draftId + ".json");
        var alias = Path.Combine(_temp.FullName, "alias.json");
        var start = OperatingSystem.IsWindows()
            ? new System.Diagnostics.ProcessStartInfo("fsutil.exe") { ArgumentList = { "hardlink", "create", alias, file } }
            : new System.Diagnostics.ProcessStartInfo("ln") { ArgumentList = { file, alias } };
        using var process = System.Diagnostics.Process.Start(start)!;
        await process.WaitForExitAsync();
        Assert.Equal(0, process.ExitCode);
        Assert.Equal("staging_unavailable", await ToolCode(server, "get_draft", new { draftId }));
        Assert.Equal("staging_unavailable", await ToolCode(server, "update_draft", new { draftId, version = 1, record }));
        Assert.Equal(File.ReadAllBytes(alias), File.ReadAllBytes(file));
        await server.StopAsync();
    }

    [Fact]
    public async Task RecoversInterruptedWritesAndProtectsOptimisticVersionsAcrossProcesses()
    {
        var fixture = Fixture();
        var staging = StageDirectory();
        var before = Hashes(fixture);
        await using var first = await Session.StartAsync(fixture, staging);
        await using var second = await Session.StartAsync(fixture, staging);
        var initial = await Stage(first, "standard", "GOV-DRAFT-RACE", new { markdown = "# GOV-DRAFT-RACE: Initial" }, country: "QAA");
        var id = DraftKey(initial);
        var pending = Path.Combine(staging, "draft.pending");
        File.WriteAllText(pending, "{ partial");
        Assert.Equal(1, (await second.Tool("get_draft", new { draftId = id })).GetProperty("draft").GetProperty("version").GetInt32());
        Assert.True(File.Exists(pending));

        var outcomes = await Task.WhenAll(Update(first, "first"), Update(second, "second"));
        var saved = Assert.Single(outcomes, row => row.TryGetProperty("version", out _));
        var refused = Assert.Single(outcomes, row => row.TryGetProperty("code", out _));
        Assert.Contains(refused.GetProperty("code").GetString(), new[] { "draft_conflict", "staging_busy" });
        Assert.Equal(2, saved.GetProperty("version").GetInt32());
        Assert.Equal(initial.GetProperty("createdUtc").GetString(), saved.GetProperty("createdUtc").GetString());
        Assert.False(File.Exists(pending));
        Assert.Equal("draft_conflict", await ToolCode(first, "update_draft", new { draftId = id, version = 1, record = new { markdown = "stale" } }));
        Assert.Equal("draft_conflict", await ToolCode(second, "discard_draft", new { draftId = id, version = 1 }));
        await Review(first, "preview_draft_batch", [initial], error: "draft_conflict");
        Assert.Equal("discarded", (await second.Tool("discard_draft", new { draftId = id, version = 2 })).GetProperty("status").GetString());
        Assert.Equal("draft_not_found", await ToolCode(first, "get_draft", new { draftId = id }));
        Assert.Empty((await second.Tool("list_drafts")).GetProperty("items").EnumerateArray());
        Assert.Equal(before, Hashes(fixture));
        await first.StopAsync();
        await second.StopAsync();

        async Task<JsonElement> Update(Session server, string title) => (await server.Request("tools/call", new
        {
            name = "update_draft",
            arguments = new { draftId = id, version = 1, record = new { markdown = $"# GOV-DRAFT-RACE: {title}" } }
        })).GetProperty("structuredContent");
    }

    private string StageDirectory(string name = "drafts") => Directory.CreateDirectory(Path.Combine(_temp.FullName, name)).FullName;

    private static string FixtureIncident(string fixture) =>
        Path.Combine(fixture, "countries", "synthetic-fixture-qaa", "incidents", "QAA-1400-003.json");

    private static JsonNode IncidentDraft(string fixture)
    {
        var record = JsonNode.Parse(File.ReadAllText(FixtureIncident(fixture)))!;
        record["id"] = "QAA-1400-999";
        return record;
    }

    private static Task<JsonElement> Stage(Session server, string kind, string recordId, object record, string? country = null,
        string? locale = null, string? intent = null) =>
        server.Tool("draft_" + kind, new { recordId, record, country, locale, intent });

    private static async Task<JsonElement> Review(Session server, string tool, JsonElement[] entries, string? baseRevision = null,
        string? section = null, int limit = 10, string? error = null)
    {
        var drafts = entries.Select(entry => new { draftId = DraftKey(entry), version = entry.GetProperty("version").GetInt32() });
        var response = await server.Tool(tool, new { drafts, baseRevision, section, limit }, error: error is not null);
        if (error is not null) Assert.Equal(error, response.GetProperty("code").GetString());
        return response;
    }

    private static string DraftKey(JsonElement entry) => entry.GetProperty("draftId").GetString()!;
    private static JsonElement.ArrayEnumerator Items(JsonElement result) => result.GetProperty("page").GetProperty("items").EnumerateArray();
    private static IEnumerable<string?> Codes(JsonElement result) => Items(result).Select(row => row.GetProperty("code").GetString());
    private static async Task<string?> ToolCode(Session server, string tool, object args) =>
        (await server.Tool(tool, args, error: true)).GetProperty("code").GetString();
}
