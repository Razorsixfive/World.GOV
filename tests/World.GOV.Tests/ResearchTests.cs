using World.GOV.Core;
using World.GOV.Tooling;
using World.GOV.Web.Services;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class ContentPipelineTests
{
    [Theory]
    [InlineData("null", "\"signed-research\"")]
    [InlineData("\"signed-content\"", "null")]
    public void TrustedLaboratoryPreviewCannotReplaceSignedSelections(string content, string research)
    {
        var release = Directory.CreateDirectory(Path.Combine(_root, "release"));
        File.WriteAllText(Path.Combine(release.FullName, "selection.json"), $$"""
            {"format":1,"revoked":[],"content":{{content}},"research":{{research}},
             "trustedEditorial":{"repository":"Razorsixfive/World.GOV.Content","branch":"main","pin":null} }
            """);
        Assert.Throws<InvalidDataException>(() => EcosystemRelease.PreviewLaboratory(_root, "missing", "sample"));
    }

    [Fact]
    public void ResearchRejectsUnselectedDataAndOversizedFilesBeforeWriting()
    {
        var input = Path.Combine(_root, "candidate.json");
        File.WriteAllText(input, """{"version":1,"review":"published","command":"untrusted"}""");
        Assert.Throws<InvalidDataException>(() => StaticSiteExporter.PreviewResearch(Load(), input, "sample"));
        Assert.False(Path.Exists(Path.Combine(_root, ".artifacts", "research-sample")));
        Assert.Throws<ArgumentException>(() => StaticSiteExporter.PreviewResearch(Load(), input, "../other"));
        File.WriteAllBytes(input, new byte[ResearchPack.Limit + 1]);
        Assert.Throws<InvalidDataException>(() => StaticSiteExporter.ReadResearchPreview(input));
        Assert.Throws<InvalidDataException>(() => ResearchPack.ReadPreview([]));
    }

    [Fact]
    public void DefaultExportDeselectsResearchWithoutChangingPublication()
    {
        var catalog = Load();
        var output = StaticSiteExporter.Export(catalog, "preview");
        var path = Path.Combine(output, ResearchPack.Dataset);
        File.WriteAllText(path, "{}");
        File.WriteAllText(path + ".gz", "stale");
        File.WriteAllText(path + ".br", "stale");
        StaticSiteExporter.Export(catalog, "preview");
        Assert.False(File.Exists(path));
        Assert.False(File.Exists(path + ".gz"));
        Assert.False(File.Exists(path + ".br"));
        Assert.DoesNotContain(ResearchPack.Dataset, File.ReadAllText(Path.Combine(output, "manifest.json")));
    }

    [Fact]
    public async Task LegacyPortalNeedsNoResearchRequest()
    {
        using var http = new HttpClient();
        var service = new PortalDataService(http);
        Assert.Null(await service.ResearchAsync(default));
        Assert.Equal("Laboratory", service.Translate("Laboratory", "fr-FR"));
        Assert.Equal("Recorded trial", service.Translate("Recorded trial", "da-DK"));
    }

    [Fact]
    public void DeadlockPreservesLiveObservationAndRejectsFalseTransitions()
    {
        var frame = new ResearchFrame("DOJ", "justification.issue", 3, ["DEA", "DOJ"], 1, 0, 0, 0, [["DEA"], ["DOJ"]]);
        var audit = new ResearchAudit(0, 0, 0, 2, 3, 1, null, 13500, 6000);
        var trial = new ResearchTrial(4211, "consent", 0, 0, "council-deadlock", new string('a', 64), [frame], audit);
        trial.Validate();
        foreach (var invalid in new[]
        {
            trial with { Official = 1 }, trial with { Revised = 1 },
            trial with { Frames = [frame, frame] },
            trial with { Frames = [frame with { Ballots = [["DEA"], ["DEA"]] }] },
            trial with { Frames = [frame with { Legal = [] }] },
            trial with { Audit = audit with { Stop = "step-limit" } },
            trial with { Audit = audit with { Solved = 1 } },
            trial with { Audit = audit with { Pending = 0 } }
        }) Assert.Throws<InvalidDataException>(invalid.Validate);
    }
}
