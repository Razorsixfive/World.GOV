using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Tooling;
using World.GOV.Web.Components;
using World.GOV.Web.Pages;
using Xunit;
using Session = World.GOV.Tests.McpProcessTests.Session;

namespace World.GOV.Tests;

internal static class IndependentIncident
{
    internal const string Id = "DE-1940-001";
    internal const string FileName = "countries/germany/incidents/DE-1940-001.json";

    internal static void Separate(JsonObject row)
    {
        row["schemaVersion"] = 2;
        row["provenance"] = "Review copy of the DE account";
        row.Remove("sourcePath");
        row.Remove("satire");
        var translation = row["translations"]!["da-DK"]!.AsObject();
        translation.Remove("publicSummary");
        translation.Remove("evidenceStatus");
    }

    internal static JsonObject Item(string id, string target = Id)
    {
        var technical = id.StartsWith("DEV-", StringComparison.Ordinal);
        return new()
        {
            ["id"] = id, ["incidentId"] = target, ["kind"] = technical ? "developer" : "satire",
            ["form"] = technical ? "diagnostic" : "memo", ["text"] = "Invented " + id,
            ["provenance"] = "Review " + id
        };
    }
}

public sealed partial class ContentPipelineTests
{
    [Theory]
    [InlineData(false, "en-US")]
    [InlineData(false, "da-DK")]
    [InlineData(true, "en-US")]
    [InlineData(true, "da-DK")]
    public async Task IndependentHistorySurvivesPublication(bool interpretations, string locale)
    {
        const string id = IndependentIncident.Id;
        Change(IndependentIncident.FileName, row =>
        {
            IndependentIncident.Separate(row);
            if (!interpretations) return;
            var translated = IndependentIncident.Item("SAT-DE-B");
            translated["translations"] = new JsonObject { ["da-DK"] = "Opdigtet brev" };
            row["interpretations"] = new JsonArray(translated, IndependentIncident.Item("DEV-DE-B"),
                IndependentIncident.Item("SAT-DE-A"), IndependentIncident.Item("DEV-DE-A"));
        });
        var catalog = Load();
        Assert.Empty(ContentValidator.Validate(catalog));
        Assert.DoesNotContain(catalog.GetHistory("DE"), c => c.IncidentId == id);
        Assert.DoesNotContain(catalog.GetBlame(id), c => c.IncidentId == id);
        var portal = await LoadPortalAsync();
        var incident = (await portal.GetIncidentAsync(id, default))!.Incident;
        Assert.Null(incident.Satire);
        Assert.Null((await portal.GetTimelineAsync(default)).Single(i => i.IncidentId == id).Hash);
        var output = Path.Combine(_root, "publish-data");
        Assert.Contains(HistoryApi.Read(output)!.Incidents, i => i.Id == id);
        foreach (var file in new[] { "history/compiler-v1/DE.json", "api-v1/incidents-0000.json",
                     "catalog/incidents.json", "catalog/diagnostics.json", "catalog/timeline.json" })
            Assert.DoesNotContain("Invented ", File.ReadAllText(Path.Combine(output, file)));
        Assert.DoesNotContain(id, File.ReadAllText(Path.Combine(output, "diagnostics/DE.json")));
        var html = await RenderPortalPageAsync<IncidentDetails>(portal, new Dictionary<string, object?>
            { [nameof(IncidentDetails.IncidentId)] = id }, locale);
        Assert.Contains("SRC-DE-001", incident.Historical.Sources);
        Assert.Contains(id, html);
        Assert.DoesNotContain("Invented DEV", html);
        Assert.DoesNotContain("diagnostic-box", html);
        if (!interpretations)
        {
            Assert.DoesNotContain("public-note", html);
            Assert.DoesNotContain("Developer view", html);
            return;
        }
        Assert.Contains("Invented SAT-DE-A", html);
        Assert.Contains(locale == "da-DK" ? "Opdigtet brev" : "Invented SAT-DE-B", html);
        var developer = await RenderPortalPageAsync<DeveloperImplementation>(portal,
            new Dictionary<string, object?> { [nameof(DeveloperImplementation.Incident)] = incident }, locale);
        Assert.Contains("Invented DEV-DE-A", developer);
        Assert.Contains("Invented DEV-DE-B", developer);
        Assert.DoesNotContain("Invented SAT", developer);
        Assert.DoesNotContain("Opdigtet brev", developer);
        Assert.Contains("lang=\"en\"", developer);
        Assert.Contains("diagnostic-box", developer);
        Assert.Contains("Fictional interpretation", developer);
        Assert.Contains("not a compiler diagnostic", developer);
    }

    [Theory]
    [InlineData("duplicate")]
    [InlineData("wrong owner")]
    [InlineData("wrong target")]
    [InlineData("fictional citation")]
    [InlineData("synthetic citation")]
    [InlineData("evidence")]
    [InlineData("translation")]
    [InlineData("legacy")]
    [InlineData("overflow")]
    public void IndependentRecordsRejectContaminationAndInvalidLinks(string mutation)
    {
        Change(IndependentIncident.FileName, row =>
        {
            IndependentIncident.Separate(row);
            var item = IndependentIncident.Item("DEV-DE-A");
            var list = new JsonArray(item);
            row["interpretations"] = list;
            switch (mutation)
            {
                case "duplicate": list.Add(item.DeepClone()); break;
                case "wrong owner": item["id"] = "DEV-DK-A"; break;
                case "wrong target": item["incidentId"] = "DE-1990-001"; break;
                case "fictional citation": row["historical"]!["sources"]![0] = "DEV-DE-A"; break;
                case "synthetic citation": row["historical"]!["sources"]![0] = "SRC-QAA-001"; break;
                case "evidence": item["evidenceStatus"] = "Documented"; break;
                case "translation": item["translations"] = new JsonObject { ["da-DK"] = "Test" }; break;
                case "legacy": row["translations"]!["da-DK"]!["publicSummary"] = "Test"; break;
                case "overflow": for (var n = 0; n < 16; n++) list.Add(IndependentIncident.Item($"SAT-DE-{n}")); break;
            }
        });
        Assert.Contains(ContentValidator.Validate(Load()), issue => issue.Severity == "ERROR");
    }

    [Fact]
    public void FixtureSourceCannotBeRelabelledAsLocalEvidence()
    {
        Change("countries/germany/sources.json", row =>
            row["sources"]![0]!["url"] = "https://worldgov-fixture.invalid/sources/SRC-QAA-001");
        Assert.Contains(ContentValidator.Validate(Load()), issue => issue.Code == "GOVDATA042");
    }
}

public sealed partial class EditorialSelectionTests
{
    [Fact]
    public async Task IndependentPackRequiresExplicitSchemaAndSeparateReview()
    {
        var path = FileAt(IndependentIncident.FileName);
        var history = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
        IndependentIncident.Separate(history);
        history["interpretations"] = new JsonArray(IndependentIncident.Item("SAT-DE-A"));
        File.WriteAllText(path, history.ToJsonString());
        var plan = Plan();
        Assert.Throws<InvalidDataException>(() => Resolve(plan));
        plan["descriptorSha256"] = Describe(pack =>
        {
            pack["format"] = 2;
            pack["recordSchemas"] = JsonSerializer.SerializeToNode(new
                { country = 1, sourceRegistry = 1, historicalPeriods = 1, historicalPostmortems = 1, incident = 2 });
            pack["kinds"]!.AsArray().Add("satire");
            pack["kinds"]!.AsArray().Add("developer");
        });
        File.WriteAllBytes(LockPath, Resolve(plan));
        var catalog = new DraftCatalog(_engine, default, new("development", PlanPath, LockPath, _root, Descriptor));
        foreach (var kind in new[] { "satire", "developer" })
        {
            var proposal = Proposal(catalog.Profile, kind);
            proposal.Values["code"] = "SEPARATE";
            var review = catalog.InspectSubmission(Publication, Bytes(proposal));
            Assert.Equal(["history", kind], review.RequiredReviews);
            Assert.Equal("World.GOV.Content", review.Owner);
            Assert.Equal("validated", review.Status);
        }
        var report = ContentMigrations.Run(_engine, _root, Descriptor, PlanPath, LockPath);
        Assert.Empty(report.MigrationSteps);
        var stage = Directory.CreateTempSubdirectory("independent-review-");
        try
        {
            await using var server = await Session.StartAsync(_engine, stage.FullName, LaunchProfile());
            var info = await server.Tool("get_content_profile");
            var de = info.GetProperty("page").GetProperty("items").EnumerateArray().Single(p => p.GetProperty("owner").GetString() == "DE");
            async Task<object> Stage(JsonObject record, string intent = "add")
            {
                var result = await server.Tool("draft_incident", new
                {
                    country = "DE", recordId = record["id"], intent, record, packId = "worldgov.de",
                    packFingerprint = de.GetProperty("packFingerprint"), baseRevision = info.GetProperty("baseRevision")
                });
                return new { draftId = result.GetProperty("draftId"), version = 1 };
            }
            async Task<JsonElement> Preview(params object[] drafts) =>
                await server.Tool("preview_draft_batch", new { drafts });
            var bundled = await Stage(history, "replace");
            Assert.False((await Preview(bundled)).GetProperty("valid").GetBoolean());
            history.Remove("interpretations");
            history["title"] = "Proposed correction";
            var correction = await Stage(history, "replace");
            var memo = await Stage(IndependentIncident.Item("SAT-DE-A"), "replace");
            var technical = await Stage(IndependentIncident.Item("DEV-DE-X"));
            foreach (var draft in new[] { correction, memo, technical })
            {
                var review = await Preview(draft);
                Assert.True(review.GetProperty("valid").GetBoolean(), review.GetRawText());
            }
            var combined = await Preview(technical, memo, correction);
            Assert.True(combined.GetProperty("valid").GetBoolean(), combined.GetRawText());
            Assert.DoesNotContain("interpretations", combined.GetRawText());
            var broken = await Stage(IndependentIncident.Item("SAT-DE-F", "DE-1940-999"));
            Assert.False((await Preview(broken)).GetProperty("valid").GetBoolean());
            Assert.Contains("SAT-DE-A", File.ReadAllText(path));
            Assert.DoesNotContain("Proposed correction", File.ReadAllText(path));
        }
        finally { stage.Delete(true); }
    }
}
