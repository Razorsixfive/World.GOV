using System.Net;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using World.GOV.Tooling;
using World.GOV.Web.Pages;
using World.GOV.Web.Services;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class ContentPipelineTests
{
    [Theory]
    [InlineData("en-US", true)]
    [InlineData("da-DK", true)]
    [InlineData("en-US", false)]
    [InlineData("da-DK", false)]
    public async Task EngineeringSeparatesCheckoutPhaseCiAndDeployment(string locale, bool pass)
    {
        var output = StaticSiteExporter.Export(Load());
        using var http = new HttpClient(new ExportedDataHandler(output)) { BaseAddress = new Uri("https://worldgov.test/") };
        var portal = new PortalDataService(http);
        await portal.PrepareNavigationAsync(default);
        var source = new { revision = "88.4", commit = new string('a', 40), dirty = false, fingerprint = new string('b', 64) };
        const string time = "2001-02-03T04:05:06Z";
        var snapshot = System.Text.Json.JsonSerializer.SerializeToNode(new
        {
            format = 1, source, measured = time, implemented = "88.3", compatibilityReport = "88.3", manifestVersion = 1, historyVersion = (int?)null,
            documentation = 0, decisions = 0, schemas = 0, mcp = (int[]?)null, languages = Array.Empty<object>(),
            projects = new[] { new { name = "Suite", path = "tests/Suite/Suite.csproj", lines = 0, references = Array.Empty<string>(), test = true } },
            content = new { format = 1, publicationId = portal.Manifest!.PublicationId, profile = "reference",
                selectionDigest = (string?)null, externalVersion = (string?)null, packs = Array.Empty<string>(),
                externalIncidents = 0, externalSources = 0, countries = 0, incidents = 0, sources = 0, relationships = 0,
                translations = 0, satire = 0, developer = 0, schemas = Array.Empty<int>() },
            attempt = new { format = 1, source, channel = "ci", time, os = "Linux", sdk = "1.0", runtime = "1.0",
                build = true, warnings = 0, errors = 0, tests = pass, validation = pass,
                suites = new[] { new { name = "Suite", passed = pass ? 1 : 0, failed = pass ? 0 : 1, skipped = 0, mcp = (int?)null } } },
            browser = (object?)null, previous = (object?)null, research = (object?)null,
            history = Array.Empty<object>(), benchmarks = Array.Empty<object>(), reports = Array.Empty<string>()
        })!;
        if (pass)
        {
            snapshot["ciRun"] = "123";
            snapshot["ciAttempt"] = "2";
        }
        File.WriteAllText(Path.Combine(output, "engineering-v1.json"), snapshot.ToJsonString());
        var html = WebUtility.HtmlDecode(await RenderPortalPageAsync<Engineering>(portal, locale: locale));
        Assert.Contains("/commit/" + source.commit, html);
        Assert.Contains("revision-88.3-implementation.md", html);
        Assert.Contains(locale == "da-DK" ? "Udviklingsrevision 88.4" : "Development revision 88.4", html);
        Assert.Equal(pass, html.Contains(locale == "da-DK" ? "Kildekode verificeret i CI" : "CI-verified source"));
        Assert.Equal(pass, html.Contains("/actions/runs/123/attempts/2"));
        Assert.Contains(locale == "da-DK" ? "Dokumentation for idriftsættelse mangler" : "Deployment evidence unavailable", html);
        Assert.DoesNotContain("6.24", html);
        if (!pass) return;

        const string publishedAt = "2001-02-03T04:06:01Z";
        snapshot["pagesRun"] = "123";
        snapshot["pagesAttempt"] = "2";
        snapshot["deployment"] = System.Text.Json.JsonSerializer.SerializeToNode(new
        {
            repository = "Razorsixfive/World.GOV", environment = "github-pages", source.commit,
            publicationId = portal.Manifest.PublicationId, run = "123", attempt = "1",
            time = "2001-02-03T04:06:09Z", outcome = "success", publishedAt
        });
        foreach (var attempt in new[] { "1", "2" })
        {
            snapshot["deployment"]!["attempt"] = attempt;
            File.WriteAllText(Path.Combine(output, "engineering-v1.json"), snapshot.ToJsonString());
            var rendered = await RenderPortalPageAsync<Engineering>(portal, locale: locale);
            Assert.Equal(attempt == "2", rendered.Contains(publishedAt));
        }
    }

    [Theory]
    [InlineData("https://github.com/owner/project", true)]
    [InlineData("https://github.com/owner/..", false)]
    [InlineData("https://github.com.example.org/owner/repo", false)]
    [InlineData("javascript:untrusted", false)]
    public async Task OptionalRepositoryMetadataCannotOverrideNavigation(string url, bool accepted)
    {
        var output = StaticSiteExporter.Export(Load());
        var path = Path.Combine(output, "manifest.json");
        var manifest = JsonNode.Parse(File.ReadAllText(path))!;
        manifest["repositoryUrl"] = url;
        File.WriteAllText(path, manifest.ToJsonString());
        using var http = new HttpClient(new ExportedDataHandler(output)) { BaseAddress = new Uri("https://worldgov.test/") };
        var portal = new PortalDataService(http);
        await portal.PrepareNavigationAsync(default);
        Assert.NotNull(portal.Manifest);
        Assert.Equal(accepted ? url : null, portal.Manifest.RepositoryUrl);
        Assert.Null(portal.GetSourceCodeUrl("../other"));
        await Assert.ThrowsAsync<ArgumentException>(() => portal.GetStandardContentAsync("../other", default));
    }

    [Fact]
    public async Task PortalTimelineAndRenderedHistoryUseHistoricalDates()
    {
        var portal = await LoadPortalAsync();
        Assert.Null(portal.LoadError);
        Assert.Equal("DK-0965-001", (await portal.GetTimelineAsync(default))[0].IncidentId);

        var html = await RenderPortalPageAsync<History>(portal);
        var jelling = html.IndexOf("href=\"incident/DK-0965-001\"", StringComparison.Ordinal);
        var constitution = html.IndexOf("href=\"incident/DK-1849-001\"", StringComparison.Ordinal);
        var membership = html.IndexOf("href=\"incident/DK-1973-001\"", StringComparison.Ordinal);
        Assert.True(jelling >= 0 && constitution > jelling && membership > constitution,
            "The rendered timeline must place approximate medieval dates before 1849 and 1973.");
    }

    [Fact]
    public async Task PortalLoadsSharedIncidentsOnceAndIncludesEveryListedCountry()
    {
        Change(IncidentFile, json => json["countryIds"] = new JsonArray("DK", "DE"));
        var portal = await LoadPortalAsync();
        Assert.Null(portal.LoadError);
        var incidents = await portal.GetSearchAsync(default);
        Assert.Equal(Load().Incidents.Count, incidents.Length);
        Assert.Single(incidents, incident => incident.Id == "DK-1849-001");
        Assert.Contains(await portal.GetCountryIncidentsAsync("DK", default), incident => incident.Id == "DK-1849-001");
        Assert.Contains(await portal.GetCountryIncidentsAsync("de", default), incident => incident.Id == "DK-1849-001");
        var entry = Assert.Single(await portal.GetTimelineAsync(default), commit => commit.IncidentId == "DK-1849-001");
        Assert.Equal(new[] { "DE", "DK" }, entry.Countries);

        var countryHtml = await RenderPortalPageAsync<CountryDetails>(portal,
            new Dictionary<string, object?> { [nameof(CountryDetails.CountryId)] = "DE" });
        Assert.Contains("href=\"incident/DK-1849-001\"", countryHtml);

        var historyHtml = await RenderPortalPageAsync<History>(portal);
        Assert.Single(Regex.Matches(historyHtml, "href=\"incident/DK-1849-001\""));
    }

    [Fact]
    public async Task PortalKeepsDistinctCountryPerspectivesOnOneSharedTimelineEvent()
    {
        var portal = await LoadPortalAsync();
        var html = await RenderPortalPageAsync<History>(portal);
        Assert.Contains("Denmark perspective", html);
        Assert.Contains("Germany perspective", html);
        Assert.Single(Regex.Matches(html, "href=\"incident/DK-1940-001\""));
        Assert.Single(Regex.Matches(html, "href=\"incident/DE-1940-001\""));
    }

    [Fact]
    public async Task PortalOffersOnlyEnglishAndAvailableIncidentTranslations()
    {
        Change("countries/denmark/country.json", json => json["supportedLocales"]!.AsArray().Add("fr-FR"));
        var portal = await LoadPortalAsync();
        Assert.Null(portal.LoadError);
        Assert.Contains((await portal.GetCountrySourcesAsync("DE", default)).Values, source => source.Language == "de-DE");
        Assert.Contains(await portal.GetCountriesAsync(default), country => country.SupportedLocales.Contains("fr-FR"));
        Assert.Equal(new[] { "en-US", "da-DK" }, portal.AvailableLocales);
    }

    private async Task<PortalDataService> LoadPortalAsync()
    {
        var output = StaticSiteExporter.Export(Load());
        var http = new HttpClient(new ExportedDataHandler(output))
        {
            BaseAddress = new Uri("https://worldgov.test/")
        };
        _portalClients.Add(http);
        var portal = new PortalDataService(http);
        await portal.PrepareNavigationAsync(default);
        return portal;
    }

    private static async Task<string> RenderPortalPageAsync<TComponent>(PortalDataService portal,
        IDictionary<string, object?>? parameters = null, string? locale = null) where TComponent : IComponent
    {
        using var services = new ServiceCollection().AddLogging().AddSingleton(portal).BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());
        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            if (locale is not null)
            {
                RenderFragment content = builder =>
                {
                    builder.OpenComponent<TComponent>(0);
                    if (parameters is not null)
                        foreach (var parameter in parameters) builder.AddAttribute(1, parameter.Key, parameter.Value);
                    builder.CloseComponent();
                };
                var localizedPage = await renderer.RenderComponentAsync<CascadingValue<string>>(ParameterView.FromDictionary(
                    new Dictionary<string, object?> { ["Value"] = locale, ["ChildContent"] = content }));
                return localizedPage.ToHtmlString();
            }
            var page = await renderer.RenderComponentAsync<TComponent>(parameters is null ? ParameterView.Empty : ParameterView.FromDictionary(parameters));
            return page.ToHtmlString();
        });
    }

    private sealed class ExportedDataHandler(string outputRoot) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var relativePath = request.RequestUri!.AbsolutePath["/data/".Length..];
            var path = Path.Combine(outputRoot, relativePath.Replace('/', Path.DirectorySeparatorChar));
            return Task.FromResult(File.Exists(path)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(File.ReadAllText(path)) }
                : new HttpResponseMessage(HttpStatusCode.NotFound));
        }
    }
}
