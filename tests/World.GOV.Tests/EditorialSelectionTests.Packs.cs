using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Cli;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class EditorialSelectionTests
{
    private readonly string _store = Directory.CreateTempSubdirectory("worldgov-packs-").FullName;
    private string Descriptor => _root + ".json";

    private string Describe(Action<JsonObject>? change = null)
    {
        var pack = JsonNode.Parse(File.ReadAllText(Path.Combine(_engine, "docs/specifications/revision-6.3-pack.json")))!.AsObject();
        foreach (var key in pack["files"]!.AsObject().Select(pair => pair.Key).ToArray())
            pack["files"]![key] = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(FileAt(key))));
        change?.Invoke(pack);
        File.WriteAllText(Descriptor, pack.ToJsonString());
        return Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Descriptor)));
    }

    [Fact]
    public void OfflineGitProofBindsEveryByteWithoutReadingRepositoryConfiguration()
    {
        // Independently calculated Git tree of the 6.2 reference payload with LF line endings.
        foreach (var path in Directory.GetFiles(_root, "*", SearchOption.AllDirectories))
            File.WriteAllBytes(path, Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(File.ReadAllBytes(path)).ReplaceLineEndings("\n")));
        var commit = Encoding.UTF8.GetBytes("tree 97d691150833421d0d43b78332d577825ff503ac\n" +
            "author Test <test@example.invalid> 1 +0000\ncommitter Test <test@example.invalid> 1 +0000\n\nSynthetic proof\n");
        void Git(JsonObject pack)
        {
            pack["commit"] = Convert.ToBase64String(commit);
            pack["revision"] = Convert.ToHexStringLower(SHA1.HashData([.. Encoding.ASCII.GetBytes($"commit {commit.Length}\0"), .. commit]));
        }
        var pin = Describe(Git);
        ContentPacks.Install(_engine, _store, _root, Descriptor, pin);
        File.AppendAllText(FileAt(Country + "standards/GOV-DE-001.md"), "changed");
        Assert.Throws<InvalidDataException>(() => ContentPacks.Inspect(_engine, _root, Descriptor, Describe(Git)));
        Assert.Equal("enabled", ContentPacks.SetEnabled(_engine, _store, pin, true).Status);
    }

    [Fact]
    public async Task PackLifecycleIsExplicitOfflineAndReversible()
    {
        File.AppendAllText(FileAt(Country + "standards/GOV-DE-001.md"), "\nSynthetic pack probe\n");
        var pin = Describe();
        string[] pair = ["--pack-store", _store, "--pack-sha256", pin];
        Task<int> Run(params string[] args) => WorldGovCommand.RunAsync(["content", "packs", .. args]);
        string[] authored = ["--source", _root, "--descriptor", Descriptor];
        Assert.Equal(0, await Run(["inspect", .. authored]));
        Assert.Equal(0, await Run(["validate", .. authored, "--pack-sha256", pin]));
        Assert.Equal(0, await Run(["install", .. authored, .. pair]));
        Assert.Equal(0, await Run(["list", "--pack-store", _store]));
        Assert.Throws<InvalidDataException>(() => ContentPacks.Load(_engine, _store, pin));
        Assert.Equal(0, await Run(["enable", .. pair]));
        Assert.Throws<InvalidDataException>(() => ContentPacks.Install(_engine, _store, _root, Descriptor, pin));
        Assert.Equal(1, await Run(["disable", "--pack-store", _store, "--pack-sha256", Pin()]));
        Assert.Equal(0, await WorldGovCommand.RunAsync(["validate", .. pair]));
        Assert.Equal(1, await WorldGovCommand.RunAsync(["export", .. pair]));
        Assert.Equal(1, await WorldGovCommand.RunAsync(["government", "state", .. pair]));
        Assert.Equal(1, await WorldGovCommand.RunAsync(["validate", .. pair, "--content-root", _root, "--content-sha256", Pin()]));
        Assert.Equal(1, await Run(["disable", .. pair, .. pair]));
        Assert.Equal(0, await Run(["disable", .. pair]));
        Assert.True(File.Exists(FileAt("VERSION")));
        File.Delete(FileAt("VERSION"));
        File.Delete(Descriptor);
        Assert.Equal(0, await Run(["enable", .. pair]));
        Assert.Equal(0, await Run(["status", "--pack-store", _store]));
        Assert.Contains("Synthetic pack probe", JsonSerializer.Serialize(ContentPacks.Load(_engine, _store, pin).Standards));
        Assert.DoesNotContain("Synthetic pack probe", JsonSerializer.Serialize(ContentCatalog.Load(_engine).Standards));
        File.AppendAllText(Path.Combine(_store, "enabled-" + pin, "data", "VERSION"), "x");
        Assert.Throws<InvalidDataException>(() => ContentPacks.Load(_engine, _store, pin));
        ContentPacks.SetEnabled(_engine, _store, pin, false);
        Assert.Throws<InvalidDataException>(() => ContentPacks.SetEnabled(_engine, _store, pin, true));
        Assert.True(Directory.Exists(Path.Combine(_store, "disabled-" + pin)));
    }

    [Theory]
    [InlineData("format", "2")]
    [InlineData("schema", "0")]
    [InlineData("version", "\"1.0.1\"")]
    [InlineData("id", "\"WorldGov.de\"")]
    [InlineData("owner", "\"DK\"")]
    [InlineData("dependencies", "[\"worldgov.de\"]")]
    [InlineData("languages", "[]")]
    [InlineData("engine", "\"editorial-v2\"")]
    [InlineData("license", "null")]
    [InlineData("provenance", "\"\"")]
    [InlineData("revision", "\"main\"")]
    [InlineData("script", "\"run\"")]
    public void InvalidPackCannotRegister(string key, string json)
    {
        var pin = Describe(p => p[key] = JsonNode.Parse(json));
        var error = Record.Exception(() => ContentPacks.Install(_engine, _store, _root, Descriptor, pin));
        Assert.True(error is JsonException or InvalidDataException, error?.ToString());
        Assert.Equal("empty", ContentPacks.Status(_engine, _store).Status);
    }

    [Theory]
    [InlineData("../VERSION")]
    [InlineData("/VERSION")]
    [InlineData("C:/VERSION")]
    [InlineData("version")]
    public void InventoryKeysNeverBecomePaths(string key)
    {
        var pin = Describe(p =>
        {
            var files = p["files"]!.AsObject();
            files[key] = files["VERSION"]!.DeepClone();
            files.Remove("VERSION");
        });
        Assert.Throws<InvalidDataException>(() => ContentPacks.Inspect(_engine, _root, Descriptor, pin));
    }

    [Fact]
    public void BoundedIntakeAndInterruptedMaterialization()
    {
        var pin = Describe();
        var text = File.ReadAllText(Descriptor);
        File.WriteAllText(Descriptor, "{\"format\":1," + text[1..]);
        Assert.ThrowsAny<JsonException>(() => ContentPacks.Inspect(_engine, _root, Descriptor));
        File.WriteAllText(Descriptor, text.PadRight(16384));
        Assert.Equal("authored", ContentPacks.Inspect(_engine, _root, Descriptor).Status);
        File.AppendAllText(Descriptor, " ");
        Assert.Throws<InvalidDataException>(() => ContentPacks.Inspect(_engine, _root, Descriptor));
        Assert.Throws<OperationCanceledException>(() => ContentPacks.Install(_engine, _store, _root, Descriptor, pin, new(true)));
        Assert.Empty(Directory.EnumerateFileSystemEntries(_store));
        Assert.Throws<InvalidDataException>(() => ContentPacks.Install(_engine, _root, _root, Descriptor, pin));
        ContentPacks.Status(_engine, _store);
        using (File.Open(Path.Combine(_store, "pack.lock"), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            Assert.Throws<IOException>(() => ContentPacks.Status(_engine, _store));
        Directory.CreateDirectory(Path.Combine(_store, "pending-interrupted"));
        Assert.Throws<InvalidDataException>(() => ContentPacks.Status(_engine, _store));
        Assert.Throws<InvalidDataException>(() => ContentPacks.SetEnabled(_engine, _store, pin, true));
    }

    [Fact]
    public void RejectsExcessAggregateAndRecordCountsBeforeLoading()
    {
        File.WriteAllText(FileAt(Country + "history.json"), "[" + string.Join(",", Enumerable.Repeat("{}", 1001)) + "]");
        Assert.Contains("objects", Assert.Throws<InvalidDataException>(() => ContentPacks.Inspect(_engine, _root, Descriptor, Describe())).Message);
        File.WriteAllText(FileAt(Country + "history.json"), "[" + string.Join(",", Enumerable.Repeat("1", 10001)) + "]");
        Assert.Contains("values", Assert.Throws<InvalidDataException>(() => ContentPacks.Inspect(_engine, _root, Descriptor, Describe())).Message);
        foreach (var file in Directory.GetFiles(FileAt(Country), "*.json", SearchOption.AllDirectories))
        {
            var json = file.EndsWith("history.json") ? "[]" : File.ReadAllText(file);
            File.WriteAllText(file, json + new string(' ', 262144 - Encoding.UTF8.GetByteCount(json)));
        }
        Assert.Contains("byte limits", Assert.Throws<InvalidDataException>(() => ContentPacks.Inspect(_engine, _root, Descriptor, Describe())).Message);
    }
}
