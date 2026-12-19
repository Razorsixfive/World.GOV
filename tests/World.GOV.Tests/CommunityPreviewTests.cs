using System.Text.Json;
using World.GOV.Core;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class ContentPipelineTests
{
    private static CountryDraft Example(string code) => new()
    {
        Id = code, Slug = code.ToLowerInvariant(), DisplayName = code, NativeName = code,
        Package = "history." + code.ToLowerInvariant(), Owner = "Fixture", License = "Fixture", Provenance = "Synthetic"
    };

    [Fact]
    public void CommunityCountryRoundTrip()
    {
        var index = new StudioIndex(1, "test", "reference", null, null, [], [], [], [], [], [], []);
        var draft = Example("XX");
        var source = draft.Start(index, "source");
        source.Values["code"] = "001";
        source.Values["title"] = "Example";
        source.Values["url"] = "https://example.org/source";
        draft.Append(source);
        var record = draft.Start(index, "incident");
        record.Values["year"] = "2001";
        record.Values["code"] = "001";
        record.Values["title"] = "Synthetic example";
        record.Values["summary"] = "Example only";
        record.Values["source"] = source.Id;
        record.Values["origin"] = "Synthetic";
        record.Values["category"] = "Other";
        record.Values["status"] = "Documented";
        draft.Append(record);
        draft.Files["standards/GOV-XX-001.md"] = "# GOV-XX-001: Example";
        Assert.Equal(draft.Export(), CountryDraft.Parse(draft.Export()).Export());
        var path = Path.Combine(_root, "example.json");
        File.WriteAllText(path, draft.Export());
        var second = Example("XY");
        second.Dependencies = ["history.xx@1.0.0"];
        var other = Path.Combine(_root, "second.json");
        File.WriteAllText(other, second.Export());
        Assert.Throws<InvalidDataException>(() => CommunityPreview.Discover(_root, [other]));
        Assert.Throws<InvalidDataException>(() => CommunityPreview.Discover(_root, [path, path]));
        var catalog = CommunityPreview.Discover(_root, [other, path]);
        Assert.Null(catalog.FindCountry("XX")!.ExtensionAssembly);
        Assert.Equal(record.Id, Assert.Single(catalog.GetByCountry("XX")).Id);
        Assert.True(catalog.HasStandard("XX", "GOV-XX-001"));
        Assert.Null(Load().FindCountry("XX"));
    }

    [Fact]
    public void AdditiveDraftKeepsBundledManifestAndRejectsReplacement()
    {
        var draft = Example("DK");
        draft.Extension = true;
        draft.Slug = "denmark";
        draft.Files["standards/GOV-DK-999.md"] = "# GOV-DK-999: Example";
        var file = Path.Combine(_root, "extension.json");
        File.WriteAllText(file, draft.Export());
        var combined = CommunityPreview.Discover(_root, [file]);
        Assert.True(combined.HasStandard("DK", "GOV-DK-999"));
        Assert.Equal(Load().FindCountry("DK")!.ExtensionAssembly, combined.FindCountry("DK")!.ExtensionAssembly);
        Assert.False(Load().HasStandard("DK", "GOV-DK-999"));
        draft = Example("DE");
        draft.Extension = true;
        draft.Slug = "germany";
        draft.Files["standards/GOV-DE-001.md"] = "# GOV-DE-001: Replaced";
        File.WriteAllText(file, draft.Export());
        Assert.Throws<InvalidDataException>(() => CommunityPreview.Discover(_root, [file]));
    }

    [Fact]
    public void CommunityDirectoryRejectsUnexpectedFiles()
    {
        var directory = Directory.CreateDirectory(Path.Combine(_root, "review")).FullName;
        File.WriteAllText(Path.Combine(directory, "xx.country.json"), Example("XX").Export());
        Assert.NotNull(CommunityPreview.Discover(_root, [directory]).FindCountry("XX"));
        File.WriteAllText(Path.Combine(directory, "run.cmd"), "unexpected");
        Assert.Throws<InvalidDataException>(() => CommunityPreview.Discover(_root, [directory]));
    }

    [Fact]
    public void TranslationReviewRequiresMatchingSourceAndPublication()
    {
        var catalog = Load();
        var publication = new string('a', 64);
        var draft = new RecordTranslation(1, publication, "country", "DK", "DK", catalog.FindCountry("DK")!.DisplayName, "fr-FR", "Danemark");
        string Encode(RecordTranslation t) => JsonSerializer.Serialize(t, CountryDraft.Options);
        Assert.Equal(draft, CommunityPreview.ValidateRecord(catalog, publication, Encode(draft)));
        Assert.Throws<InvalidDataException>(() => CommunityPreview.ValidateRecord(catalog, publication, Encode(draft with { Source = "Old" })));
        Assert.Throws<InvalidDataException>(() => CommunityPreview.ValidateRecord(catalog, new string('b', 64), Encode(draft)));
    }

    [Theory]
    [InlineData("../bad.json")]
    [InlineData("incidents/DE-2000-001.json")]
    [InlineData("evil.dll")]
    [InlineData("sources.json.exe")]
    public void CommunityFilesAreClosed(string name)
    {
        var draft = Example("XX");
        draft.Files[name] = "{}";
        Assert.Throws<InvalidDataException>(draft.Check);
    }

    [Fact]
    public void CommunityLocaleChecksEnglishSlots()
    {
        var key = Load().WebsiteLocales.Single(l => l.Locale == "en-US").Strings.Keys.First(k => k.Contains("{0}"));
        string Draft(string value) => JsonSerializer.Serialize(new WebsiteLocale
        {
            Locale = "fr-FR", EnglishName = "French", NativeName = "Français",
            Strings = new Dictionary<string, string> { [key] = value }
        }, CountryDraft.Options);
        Assert.Throws<InvalidDataException>(() => CommunityPreview.ValidateLocale(_root, Draft("Texte")));
        Assert.Equal("fr-FR", CommunityPreview.ValidateLocale(_root, Draft(key)).Locale);
    }
}
