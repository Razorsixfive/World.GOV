using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core;
using World.GOV.Tooling;
using World.GOV.Web.Services;
using Xunit;

namespace World.GOV.Tests;

public class StudioTests
{
    private static readonly StudioIndex Index = new(1, new string('a', 64), "reference", null, null, ["DE"],
        [new(IndependentIncident.Id, "Original", "DE", 1, ["SRC-DE-001"]), new("DE-1990-001", "Second", "DE", 1, [])],
        [new("SRC-DE-001", "Original title", "DE")], [new("PERIOD", "Period", "DE")],
        [new("REPORT", "Report", "DE")], [new("ACH-A", "REPORT")], ["SAT-DE-TAKEN"]);

    [Theory]
    [InlineData(null, "World.GOV")]
    [InlineData("1.0.0", "World.GOV")]
    [InlineData("2.0.0", "World.GOV.Content")]
    [InlineData("2.0.1", "World.GOV.Content")]
    [InlineData("2.1.0", "World.GOV")]
    public void DanishOwnershipFollowsCombinedInventory(string? version, string owner)
    {
        var index = Index with { ExternalVersion = version, Countries = ["DK", "DE"] };
        Assert.Equal(owner, new StudioDraft(index, "DK", "correction").Owner);
        Assert.Equal("World.GOV", new StudioDraft(index, "DK", "pattern").Owner);
        Assert.Equal("World.GOV", new StudioDraft(index, "DK", "achievement").Owner);
    }

    private static StudioDraft Example(string kind, StudioIndex? index = null)
    {
        var draft = new StudioDraft(index ?? Index, "DE", kind);
        foreach (var field in draft.Fields())
            draft.Values[field.Key] = draft.Options(field.Key)?.First().Id ?? field.Key switch
            {
                "code" => "999", "year" => "1940", "url" => "https://example.org/studio-test",
                _ => "Synthetic review exercise"
            };
        return draft;
    }

    [Fact]
    public void SuggestionsRespectPublishedIdsUnicodeAndExhaustion()
    {
        var item = Example("incident");
        item.Values["year"] = "1990";
        Assert.Equal("002", item.SuggestCode());
        var full = Index with { Reserved = Enumerable.Range(1, 999).Select(n => $"DE-1940-{n:D3}").ToArray() };
        Assert.Empty(Example("incident", full).SuggestCode());
        var source = Example("source");
        source.Values["title"] = "Øresund · 日本";
        source.Values["code"] = source.SuggestCode();
        var copy = StudioDraft.Decode(Index, Encoding.UTF8.GetBytes(source.Encode(true)));
        Assert.Equal(source.Id, copy.Id);
        Assert.Equal(source["code"], copy.SuggestCode());
        var collision = Example("source", Index with { Reserved = [source.Id] });
        collision.Values["title"] = source["title"];
        Assert.Equal(source["code"] + "-1", collision.SuggestCode());
        Assert.Empty(Example("correction").SuggestCode());
    }

    [Fact]
    public void GuidedFormsRoundTripAndDoNotIncludeUnrelatedContent()
    {
        Assert.Equal(11, StudioDraft.Categories.Count);
        foreach (var kind in StudioDraft.Categories.Keys)
        {
            var d = Example(kind);
            foreach (var proposal in new[] { false, true })
            {
                var json = d.Encode(proposal);
                Assert.Equal(json, StudioDraft.Decode(Index, Encoding.UTF8.GetBytes(json)).Encode(proposal));
                Assert.DoesNotContain("interpretations", json);
                Assert.DoesNotContain("sourcePath", json);
            }
        }
        var translation = JsonNode.Parse(Example("translation").Encode(true))!["record"]!;
        Assert.Equal("da-DK", translation["locale"]!.GetValue<string>());
        Assert.Equal(3, translation.AsObject().Count);
        Assert.Equal("ACH-A", Example("achievement").Recognized);
        var correction = Example("correction");
        Assert.DoesNotContain("satire", correction.Encode(true));
        Assert.Null(correction.Issue(null));
        const string repository = "https://github.com/Razorsixfive/World.GOV";
        Assert.Null(correction.Issue(repository + ".invalid"));
        Assert.Contains("template=correction.yml", correction.Issue(repository));
        var external = Example("correction", Index with { ExternalVersion = "1.0.0" });
        Assert.Equal("World.GOV.Content", external.Owner);
        Assert.Null(external.Issue(repository));
    }

    [Fact]
    public void RejectsCorruptionDriftAndInjectedFields()
    {
        var json = Example("source").Encode(true);
        foreach (var value in new[] { "{", json.Replace("\"format\": 1", "\"format\": 2"),
            json.Replace("\"format\": 1", "\"format\": 1,\"format\":1"),
            json.Replace("\"fields\": {", "\"fields\": {\"approved\":\"yes\","),
            json.Replace("\"schemaVersion\": 1", "\"schemaVersion\": 2"),
            json.Replace("World.GOV", "World.GOV.Content"), json.Replace("\"record\": {", "\"record\": {\"path\":\"x\","),
            new string('[', 20) + new string(']', 20), new string(' ', StudioDraft.Limit) + json })
            Assert.Throws<InvalidDataException>(() => StudioDraft.Decode(Index, Encoding.UTF8.GetBytes(value)));
        Assert.Throws<InvalidDataException>(() => StudioDraft.Decode(Index, [0xff]));
        var localPath = Example("translation");
        localPath.Values["origin"] = "C:/Users/private/file";
        Assert.Throws<InvalidDataException>(() => localPath.Encode(false));
        Assert.Throws<InvalidDataException>(() => StudioDraft.Decode(Index with { PublicationId = "changed" }, Encoding.UTF8.GetBytes(json)));
        var partial = new StudioDraft(Index, "DE", "source");
        Assert.Empty(StudioDraft.Decode(Index, Encoding.UTF8.GetBytes(partial.Encode(false))).Values);
        Assert.Throws<InvalidDataException>(() => partial.Encode(true));
    }

    [Theory]
    [InlineData("source", "url", "javascript:alert(1)")]
    [InlineData("source", "url", "https://name:secret@example.com")]
    [InlineData("source", "title", "<img>")]
    [InlineData("source", "title", "test\u0000")]
    [InlineData("source", "code", "001")]
    [InlineData("satire", "code", "TAKEN")]
    [InlineData("developer", "target", "DK-1849-001")]
    [InlineData("incident", "year", "0000")]
    [InlineData("incident", "source", "SRC-DE-NONE")]
    [InlineData("relationship", "type", "invented")]
    public void RejectsInvalidField(string kind, string field, string input)
    {
        var draft = Example(kind);
        draft.Values[field] = input;
        Assert.Contains(field, draft.Errors().Keys);
        Assert.Throws<InvalidDataException>(() => draft.Encode(true));
    }

    [Fact]
    public void ExportedItemsUseExistingSchemaAndOverlayWithoutWrites()
    {
        var root = ContentCatalog.FindRepositoryRoot();
        var catalog = new DraftCatalog(root, default);
        var before = File.ReadAllBytes(Path.Combine(root, IndependentIncident.FileName));
        var incident = Example("incident");
        var source = Example("source");
        var synthetic = Index with { Incidents = [new(incident.Id, "Synthetic", "DE", 2, ["SRC-DE-001"])] };
        DraftContent Item(StudioDraft d)
        {
            using var doc = JsonDocument.Parse(d.Encode(true));
            return new(d.Id, 1, new(d.Kind == "source" ? "source" : "incident", d.Id, "DE", null, "add"),
                doc.RootElement.GetProperty("record").Clone());
        }
        var result = catalog.Evaluate([Item(source), Item(incident), Item(Example("satire", synthetic)),
            Item(Example("developer", synthetic))], default);
        Assert.DoesNotContain(result.Findings, f => f.Severity == "ERROR");
        Assert.Contains(catalog.Evaluate([Item(Example("satire"))], default).Findings, f => f.Code == "GOVDRAFT004");
        Assert.True(catalog.IsCurrent(default));
        Assert.Equal(before, File.ReadAllBytes(Path.Combine(root, IndependentIncident.FileName)));
    }
}
