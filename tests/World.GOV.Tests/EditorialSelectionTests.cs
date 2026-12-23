using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using World.GOV.Cli;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class EditorialSelectionTests : IDisposable
{
    private readonly string _engine = ContentCatalog.FindRepositoryRoot();
    private readonly string _root = Directory.CreateTempSubdirectory("worldgov-editorial-").FullName;
    private const string Country = "countries/germany/";
    private string FileAt(string path) => Path.Combine(_root, path);

    public EditorialSelectionTests()
    {
        File.WriteAllText(FileAt("VERSION"), "1.0.0\n");
        foreach (var path in Directory.EnumerateFiles(Path.Combine(_engine, Country), "*", SearchOption.AllDirectories))
        {
            if (Path.GetFileName(path) == "README.md") continue;
            var target = FileAt(Path.GetRelativePath(_engine, path));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(path, target);
        }
    }

    private string Pin()
    {
        var rows = Directory.EnumerateFiles(_root, "*", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(_root, path).Replace('\\', '/') + " " +
                Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path))) + "\n");
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Concat(rows.Order(StringComparer.Ordinal)))));
    }

    [Theory]
    [InlineData("2.0.0")]
    [InlineData("2.0.1")]
    [InlineData("2.0.17")]
    public void CombinedVersionRequiresBothCountryExtensions(string version)
    {
        File.WriteAllText(FileAt("VERSION"), version + "\n");
        var error = Assert.Throws<InvalidDataException>(() => ContentCatalog.LoadSelection(_engine, _root, Pin()));
        Assert.Contains("Missing editorial extensions", error.Message);
    }

    [Fact]
    public void ReadsExternalBytesOnceWithoutChangingEngineOrLogicalPaths()
    {
        var original = ContentCatalog.Load(_engine);
        var pin = Pin();
        var copy = ContentCatalog.LoadSelection(_engine, _root, pin);
        Assert.Equal(JsonSerializer.Serialize(original), JsonSerializer.Serialize(copy));
        var path = FileAt(Country + "standards/GOV-DE-001.md");
        File.AppendAllText(path, "\nSynthetic selection probe\n");
        Assert.Throws<InvalidDataException>(() => ContentCatalog.LoadSelection(_engine, _root, pin));
        var changed = ContentCatalog.LoadSelection(_engine, _root, Pin());
        Assert.Contains("Synthetic selection probe", JsonSerializer.Serialize(changed.Standards));
        Assert.DoesNotContain("Synthetic selection probe", JsonSerializer.Serialize(copy.Standards));
        Assert.Equal(JsonSerializer.Serialize(original), JsonSerializer.Serialize(ContentCatalog.Load(_engine)));
    }

    [Theory]
    [InlineData("government/state.json")]
    [InlineData("schemas/country-v1.schema.json")]
    [InlineData("countries/Germany2/country.json")]
    [InlineData("countries/germany/extension.dll")]
    [InlineData("countries/germany/incidents/extra.json")]
    [InlineData(".worldgov-fixture.json")]
    public void RejectsUnselectedInputs(string name)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FileAt(name))!);
        File.WriteAllText(FileAt(name), "{}");
        Assert.Throws<InvalidDataException>(() => ContentCatalog.LoadSelection(_engine, _root, Pin()));
    }

    [Theory]
    [InlineData("country.json", "null", "\"Untrusted.dll\"")]
    [InlineData("country.json", "incidents/", "../")]
    [InlineData("country.json", "\"DE\"", "\"DK\"")]
    [InlineData("incidents/DE-1940-001.json", "DE-1940-001", "DK-1849-001")]
    [InlineData("incidents/DE-1940-001.json", "DE-1940-001", "dk-1849-001")]
    public void RejectsOverridesAndCollisions(string name, string before, string after)
    {
        var path = FileAt(Country + name);
        File.WriteAllText(path, File.ReadAllText(path).Replace(before, after));
        Assert.Throws<InvalidDataException>(() => ContentCatalog.LoadSelection(_engine, _root, Pin()));
    }

    [Fact]
    public void RejectsMissingOverlappingOversizedAndMalformedInputs()
    {
        var pin = Pin();
        Assert.Throws<DirectoryNotFoundException>(() => ContentCatalog.LoadSelection(_engine, FileAt("missing"), pin));
        Assert.Throws<InvalidDataException>(() => ContentCatalog.LoadSelection(_engine, _engine, pin));
        var path = FileAt(Country + "history.json");
        File.WriteAllText(path, new string(' ', 262145));
        Assert.Throws<InvalidDataException>(() => ContentCatalog.LoadSelection(_engine, _root, Pin()));
        File.WriteAllText(path, new string('[', 33) + new string(']', 33));
        Assert.ThrowsAny<JsonException>(() => ContentCatalog.LoadSelection(_engine, _root, Pin()));
        File.Delete(path);
        Assert.Throws<InvalidDataException>(() => ContentCatalog.LoadSelection(_engine, _root, Pin()));
    }

    [Fact]
    public async Task RejectsLinkedRoot()
    {
        var link = _root + "-link";
        await McpProcessTests.CreateDirectoryLink(link, _root);
        try { Assert.Throws<CatalogReadException>(() => ContentCatalog.LoadSelection(_engine, link, Pin())); }
        finally { Directory.Delete(link); }
    }

    [Fact]
    public async Task RejectsHardLinkWithIdenticalBytes()
    {
        var path = FileAt(Country + "history.json");
        var pin = Pin();
        var other = _root + ".json";
        File.Move(path, other);
        try
        {
            var start = OperatingSystem.IsWindows()
                ? new System.Diagnostics.ProcessStartInfo("fsutil.exe") { ArgumentList = { "hardlink", "create", path, other } }
                : new System.Diagnostics.ProcessStartInfo("ln") { ArgumentList = { other, path } };
            using var process = System.Diagnostics.Process.Start(start)!;
            await process.WaitForExitAsync();
            Assert.Equal(0, process.ExitCode);
            Assert.Throws<InvalidDataException>(() => ContentCatalog.LoadSelection(_engine, _root, pin));
        }
        finally { File.Delete(other); }
    }

    [Fact]
    public async Task CliRejectsPartialDuplicateAndOperationalSelection()
    {
        string[] pair = ["--content-root", _root, "--content-sha256", Pin()];
        Assert.Equal(1, await WorldGovCommand.RunAsync(["export", "--content-root", _root]));
        Assert.Equal(1, await WorldGovCommand.RunAsync(["export", "--output", _engine, .. pair]));
        Assert.Equal(1, await WorldGovCommand.RunAsync(["validate", .. pair, .. pair]));
        Assert.Equal(1, await WorldGovCommand.RunAsync(["government", "state", .. pair]));
    }

    public void Dispose()
    {
        Directory.Delete(_root, true);
        Directory.Delete(_store, true);
        Directory.Delete(_migration, true);
        File.Delete(Descriptor);
    }
}
