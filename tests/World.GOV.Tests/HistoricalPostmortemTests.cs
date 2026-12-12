using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core;
using World.GOV.Tooling;
using World.GOV.Web.Services;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class ContentPipelineTests
{
    private const string GermanPostmortems = "countries/germany/postmortems.json";
    private const string DanishPostmortems = "countries/denmark/postmortems.json";
    private const string BerlinAirport = "DE-PM-2020-BER";

    [Theory]
    [InlineData("source", "registered historical source")]
    [InlineData("date", "recorded date and precision")]
    [InlineData("place", "editorial provenance")]
    [InlineData("outcome", "evidence gap")]
    [InlineData("relationship", "explicitly authored edge")]
    [InlineData("node", "one historical record")]
    [InlineData("incident", "primary incident")]
    [InlineData("pattern", "patterns already linked")]
    public void PostmortemValidationRejectsUnresolvedOrUnsupportedContent(string member, string expected)
    {
        Change(GermanPostmortems, document =>
        {
            var report = document["reports"]![0]!;
            switch (member)
            {
                case "source": report["summary"]!["evidence"]!["sources"]![0] = "SRC-DE-NOT-REGISTERED"; break;
                case "date": report["timeline"]![3]!["date"]!["day"] = 30; break;
                case "place": report["place"] = " "; break;
                case "outcome": report["sections"]!["outcomes"]!["claims"] = new JsonArray(); break;
                case "relationship": report["relationshipIds"] = new JsonArray("DE-LEGACY-REL"); break;
                case "node": report["relatedNodes"] = JsonNode.Parse("""[{"kind":"Legislation","id":"DE-UNKNOWN"}]"""); break;
                case "incident":
                    report["incidentId"] = "DK-1915-001";
                    report["timeline"]![3]!["incidentId"] = "DK-1915-001";
                    break;
                case "pattern": report["fiction"]!["patternIds"] = new JsonArray("ADP-UNLINKED"); break;
            }
        });
        var catalog = Load();
        Assert.Contains(ContentValidator.Validate(catalog, "DE"),
            issue => issue.Code == "GOVDATA061" && issue.RecordId == BerlinAirport && issue.Message.Contains(expected));
        Assert.Throws<InvalidOperationException>(() => StaticSiteExporter.Export(catalog));
    }

    [Fact]
    public void PostmortemsAreOptionalAndObsoleteFilesAreRemovedOnReexport()
    {
        var before = Load().FindById("DE-2020-001");
        var output = StaticSiteExporter.Export(Load(), "postmortem-export");
        var incidents = File.ReadAllBytes(Path.Combine(output, "incidents/DE.json"));
        File.Delete(Path.Combine(_root, GermanPostmortems));
        File.Delete(Path.Combine(_root, DanishPostmortems));
        File.Delete(Path.Combine(_root, "schemas/historical-postmortems-v1.schema.json"));
        var legacy = Load();
        Assert.Empty(ContentValidator.Validate(legacy));
        Assert.Equal(before!.Date, legacy.FindById(before.Id)!.Date);
        StaticSiteExporter.Export(legacy, "postmortem-export");
        Assert.Equal(incidents, File.ReadAllBytes(Path.Combine(output, "incidents/DE.json")));
        Assert.False(File.Exists(Path.Combine(output, PublishedPostmortemIndex.Path)));
        Assert.False(File.Exists(Path.Combine(output, PublishedPostmortem.Path(BerlinAirport))));
        Assert.DoesNotContain(PublishedPostmortemIndex.Path, File.ReadAllText(Path.Combine(output, "manifest.json")));
    }

    [Fact]
    public async Task PublishedPostmortemsPreserveContextAndRejectInvalidDataBeforeRetry()
    {
        var output = StaticSiteExporter.Export(Load(), "postmortem-read");
        var path = Path.Combine(output, PublishedPostmortem.Path(BerlinAirport));
        var original = File.ReadAllBytes(path);
        using var http = new HttpClient(new ExportedDataHandler(output)) { BaseAddress = new Uri("https://worldgov.test/") };
        var portal = new PortalDataService(http);
        await portal.PrepareNavigationAsync(default);
        Assert.Equal(2, (await portal.GetPostmortemIndexAsync(default))!.Reports.Count);
        Assert.Null(await portal.GetPostmortemAsync("../DE-PM-2020-BER", default));
        Assert.Null(await portal.GetPostmortemAsync("DE-PM-UNKNOWN", default));
        File.Delete(path);
        await Assert.ThrowsAsync<HttpRequestException>(() => portal.GetPostmortemAsync(BerlinAirport, default));
        File.WriteAllBytes(path, new byte[PublishedPostmortem.MaxBytes + 1]);
        await Assert.ThrowsAsync<InvalidDataException>(() => portal.GetPostmortemAsync(BerlinAirport, default));
        foreach (Action<JsonNode> mutation in new Action<JsonNode>[]
        {
            row => row["entry"]!["countryId"] = "DK",
            row => row["report"]!["timeline"] = new JsonArray((JsonNode?)null),
            row => row["report"]!["sections"]!["interpretations"] = null,
            row => row["report"]!["summary"]!["attribution"] = " ",
            row => row["report"]!["summary"]!["evidence"]!["sources"]![0] = "SRC-DE-NOT-REGISTERED",
            row => row["sources"]![0]!["url"] = "javascript:void(0)",
            row => row["sources"] = new JsonArray()
        })
        {
            var broken = JsonNode.Parse(original)!;
            mutation(broken);
            File.WriteAllText(path, broken.ToJsonString());
            await Assert.ThrowsAsync<JsonException>(() => portal.GetPostmortemAsync(BerlinAirport, default));
        }
        File.WriteAllBytes(path, original);
        var berlin = (await portal.GetPostmortemAsync(BerlinAirport, default))!;
        var denmark = (await portal.GetPostmortemAsync("DK-PM-1915-SUFFRAGE", default))!;
        Assert.Equal("2010–2020", berlin.Report.Period);
        Assert.Equal("1908–1918", denmark.Report.Period);
        Assert.Equal("Berlin and Brandenburg, Germany", berlin.Report.Place);
        Assert.Equal("Denmark", denmark.Report.Place);
        Assert.All(berlin.Sources, source => Assert.StartsWith("SRC-DE-", source.Id));
        Assert.All(denmark.Sources, source => Assert.StartsWith("SRC-DK-", source.Id));
        Assert.Equal(2, berlin.Report.Sections["factors"].Claims.Count);
        Assert.Contains("quantify", berlin.Report.Sections["impact"].Uncertainty);
        Assert.NotNull(berlin.Report.Fiction);
        Assert.All(berlin.Report.Claims(), claim => Assert.DoesNotContain("Calendar Office", claim.Evidence.Summary));
        Assert.Null(denmark.Report.Fiction);
    }

    [Fact]
    public void SyntheticPostmortemDisagreementNeedsIndependentAttributionAndSeparateEvidence()
    {
        var fixture = ContentFixture.Generate(_root, "minimal", 42);
        var catalog = ContentCatalog.Load(fixture);
        var failure = catalog.PostmortemDatasets.Single(dataset => dataset.CountryId == "QAA").Reports.Single();
        var section = failure.Sections["interpretations"];
        Assert.Equal(2, section.Claims.Select(claim => claim.Attribution).Distinct().Count());
        Assert.Contains(section.Claims, claim => claim.Evidence.EvidenceStatus == "Disputed" && claim.Evidence.Sources.Count == 2);
        Assert.Empty(failure.Sections["impact"].Claims);
        Assert.Contains("no usable impact measurement", failure.Sections["impact"].Uncertainty);
        var known = Assert.Single(failure.Timeline);
        var uncertain = known with
        {
            Date = new() { Precision = "unknown", Calendar = "gregorian", DisplayText = "Unknown date" },
            Claim = known.Claim with
            {
                Evidence = known.Claim.Evidence with { EvidenceStatus = "Uncertain", Uncertainty = "The event's date is unresolved." }
            }
        };
        Assert.Null((failure with { Timeline = [uncertain] }).ShapeError());
        var path = Path.Combine(fixture, "countries/synthetic-fixture-qaa/postmortems.json");
        var data = JsonNode.Parse(File.ReadAllText(path))!;
        var claims = data["reports"]![0]!["sections"]!["interpretations"]!["claims"]!;
        claims[1]!["attribution"] = claims[0]!["attribution"]!.GetValue<string>();
        File.WriteAllText(path, data.ToJsonString());
        Assert.Contains(ContentValidator.Validate(ContentCatalog.Load(fixture)),
            issue => issue.Code == "GOVDATA061" && issue.Message.Contains("Competing interpretations"));
    }
}
