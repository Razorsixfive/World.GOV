using World.GOV.Web.Pages;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class ContentPipelineTests
{
    [Fact]
    public async Task CountryContributionSectionUsesActualRegistryAndDoesNotInventProposals()
    {
        var portal = await LoadPortalAsync();
        var html = await RenderPortalPageAsync<Countries>(portal);
        Assert.Contains($"Registered countries: {portal.Manifest!.Countries.Count}.", html);
        Assert.Contains("You do not need to be a programmer", html);
        Assert.DoesNotContain("country/EG", html);
        Assert.Contains("templates/NO_COUNTRY", html);
        var danish = await RenderPortalPageAsync<Countries>(portal, locale: "da-DK");
        Assert.Contains($"Registrerede lande: {portal.Manifest.Countries.Count}.", danish);
        Assert.Contains("Hjælp World.GOV", System.Net.WebUtility.HtmlDecode(danish));
    }
}
