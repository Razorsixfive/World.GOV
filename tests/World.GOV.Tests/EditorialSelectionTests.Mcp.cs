using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Tooling;
using Xunit;
using Session = World.GOV.Tests.McpProcessTests.Session;

namespace World.GOV.Tests;

public sealed partial class EditorialSelectionTests
{
    private string[] LaunchProfile() =>
        ["--profile", "development", "--plan", PlanPath, "--lock", LockPath, "--source", _root, "--descriptor", Descriptor];

    [Fact]
    public async Task LockedDiscoveryUsesSelectedBytesAndNoStagingAuthority()
    {
        var standard = FileAt(Country + "standards/GOV-DE-001.md");
        File.AppendAllText(standard, "\nSynthetic pack probe\n");
        File.WriteAllBytes(LockPath, Resolve(Plan()));
        await using var server = await Session.StartAsync(_engine, profile: LaunchProfile());
        var tools = (await server.Request("tools/list")).GetProperty("tools");
        Assert.Equal(18, tools.GetArrayLength());
        Assert.All(tools.EnumerateArray(), t => Assert.True(t.GetProperty("annotations").GetProperty("readOnlyHint").GetBoolean()));
        var info = await server.Tool("get_content_profile", new { limit = 1 });
        Assert.Equal(1, info.GetProperty("page").GetProperty("nextOffset").GetInt32());
        Assert.Equal(1, info.GetProperty("descriptorFormat").GetInt32());
        Assert.False(info.GetProperty("releaseAuthorized").GetBoolean());
        var edges = await server.Tool("get_content_profile", new { section = "dependencies" });
        Assert.Contains("omitted", edges.GetRawText());
        Assert.Contains("resolved", edges.GetRawText());
        Assert.Contains("Synthetic pack probe", (await server.Tool("get_standard", new { country = "DE", id = "GOV-DE-001" })).GetRawText());
        Assert.Contains("requiresHumanReview", (await server.Tool("research_history", new { country = "DE", section = "tasks" })).GetRawText());
        await server.StopAsync();
        File.AppendAllText(LockPath, " ");
        await using var denied = new Session(_engine, profile: LaunchProfile());
        Assert.Equal(1, await denied.ExitCodeAsync());
        Assert.False(File.Exists(FileAt("stage.lock")));
    }

    [Fact]
    public async Task VersionedPackPreviewChecksOwnerReferencesAndMigrationBase()
    {
        var stage = Directory.CreateTempSubdirectory("mcp-profile-");
        try
        {
            var preview = Preview();
            var before = Pin();
            await using var server = await Session.StartAsync(_engine, stage.FullName, LaunchProfile());
            var info = await server.Tool("get_content_profile");
            var de = info.GetProperty("page").GetProperty("items").EnumerateArray().Single(p => p.GetProperty("owner").GetString() == "DE");
            var record = JsonNode.Parse(File.ReadAllText(FileAt(Country + "incidents/DE-1940-001.json")))!;
            var args = new
            {
                country = "DE", recordId = "DE-1940-001", intent = "replace", record, packId = "worldgov.de",
                packFingerprint = de.GetProperty("packFingerprint").GetString(), baseRevision = info.GetProperty("baseRevision")
            };
            Assert.Equal("invalid_owner", (await server.Tool("draft_incident", args with { packId = "collection.review" }, true)).GetProperty("code").GetString());
            Assert.Equal("base_changed", (await server.Tool("draft_incident", args with { packFingerprint = new string('0', 64) }, true)).GetProperty("code").GetString());
            record.AsObject().Remove("sourcePath");
            var draft = await server.Tool("draft_incident", args);
            var draftId = draft.GetProperty("draftId");
            object Batch(int version) => new { drafts = new[] { new { draftId, version } } };
            var valid = await server.Tool("preview_draft_batch", Batch(1));
            Assert.True(valid.GetProperty("valid").GetBoolean(), valid.GetRawText());
            Assert.Contains(args.packFingerprint!, valid.GetRawText());
            record["relations"]![0]!["incidentId"] = "DK-1940-999";
            await server.Tool("update_draft", new { draftId, version = 1, record });
            Assert.Equal("draft_conflict", (await server.Tool("preview_draft_batch", Batch(1), true)).GetProperty("code").GetString());
            var invalid = await server.Tool("validate_draft_batch", Batch(2));
            Assert.False(invalid.GetProperty("valid").GetBoolean());
            Assert.Contains("DK-1940-999", invalid.GetRawText());
            Assert.Equal(before, Pin());
            var versionPath = FileAt("VERSION");
            var modified = File.GetLastWriteTimeUtc(versionPath);
            File.WriteAllText(versionPath, "1.0.1\n");
            File.SetLastWriteTimeUtc(versionPath, modified);
            Assert.Equal("base_changed", (await server.Tool("update_draft", new { draftId, version = 2, record }, true)).GetProperty("code").GetString());
            File.WriteAllText(versionPath, "1.0.0\n");
            Assert.Equal(before, Pin());
            Apply(preview.BackupSha256);
            File.AppendAllText(PlanPath, " ");
            Assert.Equal("base_changed", (await server.Tool("preview_draft_batch", Batch(2), true)).GetProperty("code").GetString());
            await server.StopAsync();
            await using var legacy = new Session(_engine, stage.FullName);
            Assert.Equal(1, await legacy.ExitCodeAsync());
            var view = Path.Combine(_migration, "view");
            var source = Path.Combine(view, "data");
            var descriptor = Path.Combine(view, "pack.json");
            var plan = Path.Combine(view, "plan.json");
            File.WriteAllBytes(LockPath, ContentProfiles.CreateLock(_engine, "development", plan, source, descriptor));
            await using var upgraded = await Session.StartAsync(_engine, stage.FullName,
                ["--profile", "development", "--plan", plan, "--lock", LockPath, "--source", source, "--descriptor", descriptor]);
            Assert.Equal(2, (await upgraded.Tool("get_content_profile")).GetProperty("descriptorFormat").GetInt32());
            Assert.Equal("base_changed", (await upgraded.Tool("validate_draft_batch", Batch(2), true)).GetProperty("code").GetString());
            var current = await upgraded.Tool("get_content_profile");
            var fresh = current.GetProperty("page").GetProperty("items").EnumerateArray().Single(p => p.GetProperty("owner").GetString() == "DE");
            record["relations"]![0]!["incidentId"] = "DK-1940-001";
            var restaged = await upgraded.Tool("draft_incident", args with
            {
                packFingerprint = fresh.GetProperty("packFingerprint").GetString(), baseRevision = current.GetProperty("baseRevision")
            });
            draftId = restaged.GetProperty("draftId");
            Assert.True((await upgraded.Tool("validate_draft_batch", Batch(1))).GetProperty("valid").GetBoolean());
            await upgraded.StopAsync();
        }
        finally { stage.Delete(true); }
    }
}
