using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core;
using World.GOV.Tooling;
using World.GOV.Web.Services;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class ContentPipelineTests
{
    private const string RegisterFile = "government/fictional-register.json";

    private void IncludeGovernment()
    {
        var source = ContentCatalog.FindRepositoryRoot();
        foreach (var file in Directory.EnumerateFiles(Path.Combine(source, "government"), "*.json", SearchOption.AllDirectories))
        {
            var target = Path.Combine(_root, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target);
        }
    }

    [Theory]
    [InlineData("namespace")]
    [InlineData("classification")]
    [InlineData("duplicate")]
    [InlineData("diagnostic")]
    [InlineData("incident")]
    [InlineData("source")]
    [InlineData("empty")]
    [InlineData("link")]
    [InlineData("pattern")]
    [InlineData("resolution")]
    [InlineData("score")]
    public void FictionalRegisterFailsClosed(string mutation)
    {
        IncludeGovernment();
        Change(RegisterFile, document =>
        {
            var bug = document["bugs"]![0]!;
            var example = bug["examples"]![0]!;
            var vulnerability = document["vulnerabilities"]![0]!;
            switch (mutation)
            {
                case "namespace": vulnerability["id"] = "CVE-2020-1234"; break;
                case "classification": document["classification"] = "Official"; break;
                case "duplicate": document["bugs"]![1]!["title"] = bug["title"]!.GetValue<string>().ToUpperInvariant(); break;
                case "diagnostic": example["diagnosticId"] = "GOV1915"; break;
                case "incident": example["incidentId"] = "DK-1915-001"; break;
                case "source": example["sourceIds"]![0] = "SRC-DK-015"; break;
                case "empty": example["sourceIds"] = new JsonArray(); break;
                case "link": bug["vulnerabilityIds"]![0] = "GOV-VULN-9999"; break;
                case "pattern": vulnerability["patternIds"]![0] = "ADP-999"; break;
                case "resolution": document["bugs"]![1]!["successfulSolution"] = null; break;
                case "score": vulnerability["cvss"] = 10; break;
            }
        });
        var catalog = Load();
        Assert.Contains(ContentValidator.Validate(catalog, includeLoadLocations: true),
            issue => issue.FilePath == RegisterFile && issue.Severity == "ERROR");
        Assert.Throws<InvalidOperationException>(() => StaticSiteExporter.Export(catalog));
    }

    [Fact]
    public async Task FictionalRegisterIsBoundedOptionalAndPreservesHistory()
    {
        IncludeGovernment();
        var output = StaticSiteExporter.Export(Load(), "register-output");
        var history = Path.Combine(output, PublishedPostmortem.Path(BerlinAirport));
        var original = File.ReadAllBytes(history);
        var path = Path.Combine(output, FictionalRegister.Path);
        var bytes = File.ReadAllBytes(path);
        using var http = new HttpClient(new ExportedDataHandler(output)) { BaseAddress = new Uri("https://worldgov.test/") };
        var portal = new PortalDataService(http);
        await portal.PrepareNavigationAsync(default);
        File.WriteAllBytes(path, new byte[FictionalRegister.MaxBytes + 1]);
        await Assert.ThrowsAsync<InvalidDataException>(() => portal.GetFictionalRegisterAsync(default));
        var broken = JsonNode.Parse(bytes)!;
        broken["bugs"]![0]!["examples"]![0]!["reportId"] = "DE-PM-MISSING";
        File.WriteAllText(path, broken.ToJsonString());
        await Assert.ThrowsAsync<JsonException>(() => portal.GetFictionalRegisterAsync(default));
        File.WriteAllBytes(path, bytes);
        var register = (await portal.GetFictionalRegisterAsync(default))!;
        Assert.Contains(register.Bugs, b => b.FictionalStatus == "Actually resolved" && b.SuccessfulSolution is not null);
        Assert.Contains(register.Bugs, b => b.FictionalStatus == "Reopened");
        StaticSiteExporter.Export(Load(), "register-output");
        Assert.Equal(bytes, File.ReadAllBytes(path));
        File.Delete(Path.Combine(_root, RegisterFile));
        StaticSiteExporter.Export(Load(), "register-output");
        Assert.False(File.Exists(path));
        Assert.Equal(original, File.ReadAllBytes(history));
        Assert.DoesNotContain(FictionalRegister.Path, File.ReadAllText(Path.Combine(output, "manifest.json")));
        var legacy = new PortalDataService(http);
        await legacy.PrepareNavigationAsync(default);
        Assert.Null(await legacy.GetFictionalRegisterAsync(default));
    }
}
