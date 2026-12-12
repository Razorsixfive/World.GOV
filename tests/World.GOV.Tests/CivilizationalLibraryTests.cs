using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core;
using World.GOV.Tooling;
using World.GOV.Web.Services;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class ContentPipelineTests
{
    private void IncludeLibrary()
    {
        IncludeGovernment();
        File.Copy(Path.Combine(ContentCatalog.FindRepositoryRoot(), CivilizationalLibrary.Path),
            Path.Combine(_root, CivilizationalLibrary.Path));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("failure")]
    [InlineData("orphan")]
    [InlineData("tradeoff")]
    [InlineData("fiction")]
    [InlineData("dependency")]
    [InlineData("anti-pattern")]
    [InlineData("duplicate")]
    [InlineData("review")]
    [InlineData("oversize")]
    public void LibraryRejectsInvalidEvidenceAndCrossovers(string mutation)
    {
        IncludeLibrary();
        Change(CivilizationalLibrary.Path, doc =>
        {
            var achievement = doc["achievements"]![0]!;
            var pattern = doc["patterns"]![0]!;
            switch (mutation)
            {
                case "missing": achievement["reportId"] = "DK-PM-UNKNOWN"; break;
                case "failure": achievement["reportId"] = BerlinAirport; break;
                case "orphan": pattern["achievementIds"]![0] = "ACH-UNKNOWN"; break;
                case "tradeoff": pattern["limitation"] = " "; break;
                case "fiction": achievement["merge"] = "Approved"; break;
                case "dependency": pattern["dependencies"]![0]!["id"] = "DK-1915-999"; break;
                case "anti-pattern": pattern["antiPatternIds"]![0] = "ADP-999"; break;
                case "duplicate": doc["achievements"]!.AsArray().Add(achievement.DeepClone()); break;
                case "review": doc["fictionalPullRequests"]![0]!["achievementId"] = "ACH-MISSING"; break;
                case "oversize": pattern["title"] = new string('x', CivilizationalLibrary.MaxBytes); break;
            }
        });
        var catalog = Load();
        Assert.Contains(ContentValidator.Validate(catalog, includeLoadLocations: true),
            i => i.FilePath == CivilizationalLibrary.Path && i.Severity == "ERROR");
        Assert.Throws<InvalidOperationException>(() => StaticSiteExporter.Export(catalog));
    }

    [Fact]
    public void LibraryRequiresDocumentedResultsEvenForSuccessfulReports()
    {
        IncludeLibrary();
        Change("countries/denmark/postmortems.json", doc =>
        {
            var outcome = doc["reports"]![0]!["sections"]!["outcomes"]!["claims"]![0]!["evidence"]!;
            outcome["evidenceStatus"] = "Disputed";
            outcome["uncertainty"] = "Synthetic disagreement about the outcome.";
            outcome["sources"]!.AsArray().Add("SRC-DK-015");
        });
        Assert.Contains(ContentValidator.Validate(Load()), issue => issue.Code == "GOVDATA063");
    }

    [Fact]
    public async Task LibraryIsOptionalBoundedAndIndependentOfHistoricalAndGovernmentBytes()
    {
        IncludeLibrary();
        var output = StaticSiteExporter.Export(Load(), "library-test");
        var path = Path.Combine(output, CivilizationalLibrary.Path);
        var original = File.ReadAllBytes(path);
        var history = Path.Combine(output, PublishedPostmortem.Path("DK-PM-1915-SUFFRAGE"));
        var evidence = File.ReadAllBytes(history);
        var register = File.ReadAllBytes(Path.Combine(output, FictionalRegister.Path));
        using var http = new HttpClient(new ExportedDataHandler(output)) { BaseAddress = new Uri("https://worldgov.test/") };
        var portal = new PortalDataService(http);
        await portal.PrepareNavigationAsync(default);
        File.WriteAllBytes(path, new byte[CivilizationalLibrary.MaxBytes + 1]);
        await Assert.ThrowsAsync<InvalidDataException>(() => portal.GetLibraryAsync(default));
        var invalid = JsonNode.Parse(original)!;
        invalid["achievements"]![0]!["reportId"] = BerlinAirport;
        File.WriteAllText(path, invalid.ToJsonString());
        await Assert.ThrowsAsync<JsonException>(() => portal.GetLibraryAsync(default));
        StaticSiteExporter.Export(Load(), "library-test");
        Assert.Equal(original, File.ReadAllBytes(path));
        var data = (await portal.GetLibraryAsync(default))!.Value;
        var entry = Assert.Single(data.Library.Achievements);
        Assert.Equal("Successful change", data.Reports[entry.ReportId].Kind);
        var report = (await portal.GetPostmortemAsync(entry.ReportId, default))!.Report;
        Assert.True(CivilizationalLibrary.SupportsAchievement(report));
        Assert.Contains("without a fixed residence", report.Sections["impact"].Claims.Single().Evidence.Summary);
        Assert.NotNull(report.Sections["recurrence"].Uncertainty);
        Change(CivilizationalLibrary.Path, doc => doc["fictionalPullRequests"] = new JsonArray());
        StaticSiteExporter.Export(Load(), "library-test");
        Assert.Equal(evidence, File.ReadAllBytes(history));
        Assert.Equal(register, File.ReadAllBytes(Path.Combine(output, FictionalRegister.Path)));
        File.Delete(Path.Combine(_root, CivilizationalLibrary.Path));
        StaticSiteExporter.Export(Load(), "library-test");
        Assert.False(File.Exists(path));
        var legacy = new PortalDataService(http);
        await legacy.PrepareNavigationAsync(default);
        Assert.Null(await legacy.GetLibraryAsync(default));
    }
}
