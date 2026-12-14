using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Cli;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class EditorialSelectionTests
{
    private string PlanPath => Path.Combine(_store, "plan.json");
    private string LockPath => Path.Combine(_store, "content.lock.json");

    private JsonNode Plan()
    {
        var plan = JsonNode.Parse(File.ReadAllText(Path.Combine(_engine, "docs/specifications/revision-6.4-profile.json")))!;
        plan["descriptorSha256"] = Describe();
        return plan;
    }

    private byte[] Resolve(JsonNode plan)
    {
        File.WriteAllText(PlanPath, plan.ToJsonString());
        return ContentProfiles.CreateLock(_engine, "development", PlanPath, _root, Descriptor);
    }

    [Fact]
    public void DirectSelectionCountsExternalFilesOnce()
    {
        var selected = ContentCatalog.LoadSelection(_engine, _root, Pin());
        var path = Path.Combine(_engine, ".artifacts", "direct-" + Guid.NewGuid().ToString("N"));
        try
        {
            StaticSiteExporter.Export(selected, path, engineering: true);
            var evidence = JsonNode.Parse(File.ReadAllText(Path.Combine(path, "engineering-content.json")))!;
            var owner = JsonNode.Parse(File.ReadAllText(FileAt(Country + "country.json")))!;
            Assert.Equal(owner["incidentFiles"]!.AsArray().Count, evidence["externalIncidents"]!.GetValue<int>());
            Assert.Equal(ContentCatalog.Load(_engine).Incidents.Count, evidence["incidents"]!.GetValue<int>());
            Assert.Equal(Pin(), evidence["selectionDigest"]!.GetValue<string>());
            var studio = JsonNode.Parse(File.ReadAllText(Path.Combine(path, "studio-v1.json")))!;
            Assert.Equal(Pin(), studio["selectionDigest"]!.GetValue<string>());
            Assert.Equal("1.0.0", studio["externalVersion"]!.GetValue<string>());
            Assert.DoesNotContain(_root, studio.ToJsonString());
        }
        finally
        {
            if (Directory.Exists(path)) Directory.Delete(path, true);
        }
    }

    [Fact]
    public void EngineeringCountsOnlyResolvedOwnersAndDisclosesNoPrivateMetadata()
    {
        File.WriteAllBytes(LockPath, Resolve(Plan()));
        var catalog = ContentProfiles.Load(_engine, "development", PlanPath, LockPath, _root, Descriptor);
        var path = Path.Combine(_engine, ".artifacts", "engineering-" + Guid.NewGuid().ToString("N"));
        try
        {
            ContentProfiles.ExportPreview(catalog, path, null, null, engineering: true);
            var text = File.ReadAllText(Path.Combine(path, "engineering-content.json"));
            var evidence = JsonNode.Parse(text)!;
            Assert.Equal("development", evidence["profile"]!.GetValue<string>());
            Assert.Equal("1.0.0", evidence["externalVersion"]!.GetValue<string>());
            Assert.Equal(catalog.Incidents.Select(i => i.Id).Distinct().Count(), evidence["incidents"]!.GetValue<int>());
            Assert.Equal(Plan()["packs"]!.AsArray().Count, evidence["packs"]!.AsArray().Count);
            Assert.DoesNotContain(_root, text);
            Assert.DoesNotContain("provenance", text);
            Assert.Equal(JsonNode.Parse(File.ReadAllText(Path.Combine(path, "manifest.json")))!["publicationId"]!.ToString(),
                evidence["publicationId"]!.ToString());
        }
        finally
        {
            if (Directory.Exists(path)) Directory.Delete(path, true);
        }
    }

    [Fact]
    public void GraphOrderIsPortableAndStaleInputsCannotRefreshTheLock()
    {
        var plan = Plan();
        var bytes = Resolve(plan);
        File.WriteAllBytes(LockPath, bytes);
        var packs = plan["packs"]!.AsArray();
        var edges = packs[0]!["dependencies"]!.AsArray();
        edges.Add(edges[0]!.DeepClone());
        edges.RemoveAt(0);
        packs.Add(packs[0]!.DeepClone());
        packs.RemoveAt(0);
        Assert.Equal(bytes, Resolve(plan));
        Assert.DoesNotContain(_root, Encoding.UTF8.GetString(bytes));
        ContentCatalog Load() => ContentProfiles.Load(_engine, "development", PlanPath, LockPath, _root, Descriptor);
        Assert.Equal(22, Load().Incidents.Count);
        File.AppendAllText(FileAt(Country + "standards/GOV-DE-001.md"), "local edit");
        Assert.Throws<InvalidDataException>(() => Load());
        plan["descriptorSha256"] = Describe();
        Assert.NotEqual(bytes, Resolve(plan));
        Assert.Throws<InvalidDataException>(() => Load());
        Assert.Equal(bytes, File.ReadAllBytes(LockPath));
    }

    [Fact]
    public void PresentOptionalCollectionMustSatisfyItsRangeAndReferences()
    {
        var plan = Plan();
        var packs = plan["packs"]!.AsArray();
        var optional = packs[0]!["dependencies"]![1]!;
        optional["range"] = "^0.2.0";
        var extra = packs[0]!.DeepClone();
        extra["id"] = optional["id"]!.DeepClone();
        extra["version"] = "0.2.3";
        extra["dependencies"]!.AsArray().RemoveAt(1);
        packs.Add(extra);
        var resolved = JsonNode.Parse(Resolve(plan))!["selection"]!["packs"]!;
        Assert.Equal("collection.more", resolved[2]!["id"]!.GetValue<string>());
        extra["version"] = "0.3.0";
        Assert.Throws<InvalidDataException>(() => Resolve(plan));
    }

    [Theory]
    [InlineData("cycle")]
    [InlineData("optional-cycle")]
    [InlineData("required")]
    [InlineData("range")]
    [InlineData("owner")]
    [InlineData("duplicate")]
    [InlineData("unknown")]
    [InlineData("scope")]
    [InlineData("schema")]
    [InlineData("engine")]
    [InlineData("nodes")]
    [InlineData("depth")]
    [InlineData("edges")]
    [InlineData("version")]
    public void InvalidCompositionFailsClosed(string kind)
    {
        var plan = Plan();
        var packs = plan["packs"]!.AsArray();
        var edges = packs[0]!["dependencies"]!.AsArray();
        var dk = packs[2]!;
        switch (kind)
        {
            case "cycle": dk["dependencies"] = edges.DeepClone(); break;
            case "optional-cycle": edges[1]!["id"] = plan["root"]!.DeepClone(); break;
            case "required": edges[1]!["optional"] = false; break;
            case "range": edges[0]!["range"] = "^2.0.0"; break;
            case "owner": dk["owner"] = "DE"; break;
            case "duplicate": packs.Add(dk.DeepClone()); break;
            case "unknown": packs[0]!["incidents"]![0] = "unknown"; break;
            case "scope": dk["incidents"]!.AsArray().Add("DE-1940-001"); break;
            case "schema": plan["schema"] = 2; break;
            case "engine": plan["engine"] = "future"; break;
            case "nodes": for (var i = 0; i < 15; i++) packs.Add(dk.DeepClone()); break;
            case "edges": for (var i = 0; i < 48; i++) edges.Add(edges[0]!.DeepClone()); break;
            case "version": packs[1]!["version"] = "1.1.0"; break;
            case "depth":
                for (var i = 0; i < 6; i++)
                {
                    var next = packs[0]!.DeepClone();
                    next["id"] = $"collection.test{i}";
                    next["dependencies"]![0]!["id"] = plan["root"]!.DeepClone();
                    plan["root"] = next["id"]!.DeepClone();
                    packs.Add(next);
                }
                break;
        }
        Assert.Throws<InvalidDataException>(() => Resolve(plan));
    }

    [Fact]
    public async Task ProductionRefusesOverridesAndMixedCliSelections()
    {
        var plan = Plan();
        plan["profile"] = "production";
        File.WriteAllText(PlanPath, plan.ToJsonString());
        Assert.Throws<InvalidDataException>(() => ContentProfiles.CreateLock(_engine, "production", PlanPath, _root, Descriptor));
        var production = Path.Combine(_engine, "docs/specifications/revision-6.4-production.json");
        var bytes = ContentProfiles.CreateLock(_engine, "production", production);
        File.WriteAllBytes(LockPath, bytes);
        Assert.Equal(22, ContentProfiles.Load(_engine, "production", production, LockPath).Incidents.Count);
        File.AppendAllText(LockPath, " ");
        Assert.Throws<InvalidDataException>(() => ContentProfiles.Load(_engine, "production", production, LockPath));
        Assert.Equal(1, await WorldGovCommand.RunAsync(["export", "--profile", "development"]));
        Assert.Equal(1, await WorldGovCommand.RunAsync(["content", "profiles", "validate", "--profile",
            "production", "--plan", production, "--lock", LockPath, "--pack-store", _store]));
    }

    [Fact]
    public void ProfileLimitsCancellationAndStrictJsonPreserveInputs()
    {
        var plan = Plan().ToJsonString();
        File.WriteAllText(PlanPath, plan.PadRight(32769));
        byte[] Read() => ContentProfiles.CreateLock(_engine, "development", PlanPath, _root, Descriptor);
        Assert.Throws<InvalidDataException>(() => Read());
        File.WriteAllText(PlanPath, plan.Insert(1, "\"format\":1,"));
        Assert.Throws<JsonException>(() => Read());
        Assert.Throws<OperationCanceledException>(() => ContentProfiles.CreateLock(_engine, "development",
            PlanPath, _root, Descriptor, new CancellationToken(true)));
        Assert.False(File.Exists(LockPath));
    }
}
