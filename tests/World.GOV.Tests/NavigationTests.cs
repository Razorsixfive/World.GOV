using World.GOV.Web.Services;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class ContentPipelineTests
{
    [Theory]
    [InlineData("government/cases/opaque?mode=a#b", "government/cases", "Case details")]
    [InlineData("government/trace/opaque", "government/operations", "Case trace")]
    [InlineData("government/documents/opaque", "government/transparency", "Document details")]
    [InlineData("government/reports/opaque", "government/reports", "Report details")]
    [InlineData("government/agencies/opaque", "government/agencies", "Agency")]
    [InlineData("country/DE", "countries", "Country")]
    [InlineData("incident/DK-1915-001", "incidents", "Incident")]
    [InlineData("laboratory/council/4211/consent", "laboratory", "Recorded trial")]
    public void NavigationUsesPublicParentsWithoutEchoingRouteValues(string uri, string parent, string detail)
    {
        var location = Assert.IsType<PortalNavigation.Location>(PortalNavigation.Resolve(uri));
        Assert.Equal(parent, location.Link.Path);
        Assert.Equal(detail, location.Detail);
    }

    [Fact]
    public void NavigationHasUniqueDestinationsAndLocalizedLabels()
    {
        var locales = Load().WebsiteLocales.Where(x => x.Locale is "en-US" or "da-DK").ToArray();
        Assert.Equal(2, locales.Length);
        var paths = new HashSet<string>();
        foreach (var section in PortalNavigation.Sections)
        {
            foreach (var group in section.Groups)
            {
                foreach (var link in group.Links)
                {
                    Assert.True(paths.Add(link.Path));
                    Assert.Equal(section, PortalNavigation.Resolve(link.Path + "/?q=x#y")?.Section);
                    foreach (var locale in locales)
                    {
                        if (section.Id is "community" or "laboratory")
                        {
                            using var shell = new HttpClient();
                            var expected = section.Id == "community" ? "Fællesskab" : "Laboratorium";
                            Assert.Equal(locale.Locale == "da-DK" ? expected : section.Label,
                                new PortalDataService(shell).Translate(section.Label, locale.Locale));
                            Assert.Equal(section.Label, group.Label);
                        }
                        else
                        {
                            if (section.Id != "developer") Assert.Contains(section.Label, locale.Strings.Keys);
                            if (group.Label != null) Assert.Contains(group.Label, locale.Strings.Keys);
                        }
                        if (link.Path is "studio" or "community" or "laboratory")
                        {
                            using var http = new HttpClient();
                            Assert.Equal(locale.Locale == "da-DK" ?
                                (link.Path switch { "studio" => "Indholdsværksted", "laboratory" => "Laboratorium", _ => "Fællesskab" }) : link.Label,
                                new PortalDataService(http).Translate(link.Label, locale.Locale));
                        }
                        else if (!link.English) Assert.Contains(link.Label, locale.Strings.Keys);
                    }
                }
            }
            Assert.Contains(section.Landing, paths);
        }
        Assert.Equal("community", PortalNavigation.Resolve("studio?incident=DE-1940-001")?.Section.Id);
        Assert.Equal("laboratory", PortalNavigation.Resolve("laboratory/council/4211/first")?.Section.Id);
        Assert.Equal("government", PortalNavigation.Resolve("history/what-if")?.Section.Id);
        Assert.Null(PortalNavigation.Resolve("government/unknown"));
        Assert.Null(PortalNavigation.Resolve("government/cases/id/extra"));
    }
}
