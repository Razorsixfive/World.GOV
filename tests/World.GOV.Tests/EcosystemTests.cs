using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class ContentPipelineTests
{
    [Fact]
    public void WebsiteChangesRefreshPublicationAndDraftButNotHistoricalInputs()
    {
        var source = ContentCatalog.FindRepositoryRoot();
        foreach (var file in Directory.EnumerateFiles(Path.Combine(source, "government"), "*", SearchOption.AllDirectories))
        {
            var target = Path.Combine(_root, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target);
        }
        string Identity() => SimulationEnvironment.Discover(_root).Capabilities.Identity.ContentRevision;
        var before = Identity();
        var draft = new DraftCatalog(_root, default);
        string Publication(string output) => JsonNode.Parse(File.ReadAllText(Path.Combine(
            StaticSiteExporter.Export(Load(), output), "manifest.json")))!["publicationId"]!.GetValue<string>();
        var original = Publication("before");
        WebsiteTranslations.CreateTemplate(Load(), "fr-FR", "Français", "French");
        Change("locales/fr-FR.json", row => row["strings"]!["Laboratory"] = "Laboratoire");
        Assert.Equal(before, Identity());
        Assert.NotEqual(draft.BaseRevision, new DraftCatalog(_root, default).BaseRevision);
        Assert.NotEqual(original, Publication("after"));
        File.AppendAllText(Path.Combine(_root, IncidentFile), " ");
        Assert.NotEqual(before, Identity());
    }

    [Fact]
    public void SignedSelectionRequiresApprovalAndAllowsIndependentWithdrawal() => ExerciseSelection(null);

    [Fact]
    public void SignedSelectionRespectsCombinedInventory()
    {
        var root = ContentCatalog.FindRepositoryRoot();
        var descriptor = File.ReadAllBytes(Path.Combine(root, "scripts/candidate624/pack.json"));
        var pack = PackManifest.Read(descriptor);
        Assert.Equal("collection.history", pack.Id);
        Assert.Equal("2314fa67e6476b3ec78ebe706768b2f7dd24dea128d66ea76657c8a0937fcb65", pack.SelectionPin());
        var changed = JsonNode.Parse(descriptor)!;
        changed["files"]!.AsObject().Remove("countries/denmark/sources-add.json");
        Assert.Throws<InvalidDataException>(() => PackManifest.Read(JsonSerializer.SerializeToUtf8Bytes(changed)));
        if (Environment.GetEnvironmentVariable("WORLDGOV_TEST_CONTENT_624") is { Length: > 0 } candidate)
            ExerciseSelection(candidate);
    }

    private void ExerciseSelection(string? candidateRoot)
    {
        var release = Directory.CreateDirectory(Path.Combine(_root, "release")).FullName;
        string PathAt(string path) => Path.Combine(release, path);
        var source = ContentCatalog.FindRepositoryRoot();
        string Docs(string path) => Path.Combine(source, "docs/specifications", path);
        var files = new Dictionary<string, byte[]> { ["VERSION"] = "1.0.0\n"u8.ToArray() };
        string CandidateFile(string name) => Path.Combine(source, "scripts/candidate624", name);
        var pack = JsonNode.Parse(File.ReadAllText(candidateRoot is null ? Docs("revision-6.3-pack.json") : CandidateFile("pack.json")))!;
        foreach (var path in pack["files"]!.AsObject().Select(pair => pair.Key).ToArray())
        {
            if (candidateRoot != null)
            {
                files[path] = File.ReadAllBytes(Path.Combine(candidateRoot, path));
                Assert.Equal(pack["files"]![path]!.GetValue<string>(), PackManifest.Hash(files[path]));
                continue;
            }
            if (path != "VERSION") files[path] = File.ReadAllBytes(Path.Combine(_root, path));
            pack["files"]![path] = PackManifest.Hash(files[path]);
        }
        var descriptor = JsonSerializer.SerializeToUtf8Bytes(pack);
        File.WriteAllBytes(PathAt("pack.json"), descriptor);
        var plan = JsonNode.Parse(File.ReadAllText(candidateRoot is null ? Docs("revision-6.4-profile.json") : CandidateFile("plan.json")))!;
        plan["descriptorSha256"] = PackManifest.Hash(descriptor);
        File.WriteAllText(PathAt("plan.json"), plan.ToJsonString());
        var temp = Directory.CreateTempSubdirectory();
        byte[] locked;
        try
        {
            foreach (var (key, bytes) in files)
            {
                var file = Path.Combine(temp.FullName, key);
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                File.WriteAllBytes(file, bytes);
            }
            locked = ContentProfiles.CreateLock(_root, "development", PathAt("plan.json"), temp.FullName, PathAt("pack.json"));
        }
        finally { temp.Delete(true); }
        File.WriteAllBytes(PathAt("content.lock"), locked);
        var decision = JsonSerializer.SerializeToUtf8Bytes(new
        {
            repository = "Razorsixfive/World.GOV.Content", revision = new string('a', 40), version = pack["version"]!.GetValue<string>(),
            sha256 = PackManifest.Read(descriptor).SelectionPin(), contract = "editorial-v1",
            evidenceSha256 = new string('b', 64), expires = DateTimeOffset.UtcNow.AddDays(1),
            lockSha256 = PackManifest.Hash(locked), rightsCleared = true, publicDisclosure = true, replayVerified = false
        });
        var id = PackManifest.Hash(decision);
        string? research = null;
        void Select(string? content, params string[] revoked) =>
            File.WriteAllText(PathAt("selection.json"), JsonSerializer.Serialize(new { format = 1, content, research, revoked }));
        using var keyPair = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        File.WriteAllBytes(PathAt("content.json"), decision);
        File.WriteAllText(PathAt("content.pub"), keyPair.ExportSubjectPublicKeyInfoPem());
        File.WriteAllBytes(PathAt("content.sig"), new byte[70]);
        using var client = new HttpClient(new EditorialResponse(files));
        string Export(string name) => EcosystemRelease.Export(_root, name, null, client, default);
        Select(id);
        Assert.Throws<InvalidDataException>(() => Export("invalid"));
        File.WriteAllBytes(PathAt("content.sig"), keyPair.SignData(decision, HashAlgorithmName.SHA256,
            DSASignatureFormat.Rfc3279DerSequence));
        Select(id, id);
        Assert.Throws<InvalidDataException>(() => Export("revoked"));
        Select(id);
        Change("locales/da-DK.json", row => row["strings"]!["Engineering"] = "Teknik!");
        var manifest = Path.Combine(Export("valid"), "manifest.json");
        var prior = File.ReadAllText(manifest);
        Assert.Contains(id, prior);
        if (candidateRoot != null)
        {
            var studio = File.ReadAllText(Path.Combine(Path.GetDirectoryName(manifest)!, "studio-v1.json"));
            Assert.Contains("DK-1939-001", studio);
            Assert.Contains("DE-1990-011", studio);
        }
        // The integration job supplies only the pinned public JSON. Ordinary tests stay offline.
        if (Environment.GetEnvironmentVariable("WORLDGOV_TEST_RESEARCH") is { Length: > 0 } candidate)
        {
            var bytes = StaticSiteExporter.ReadResearchPreview(candidate);
            files["research/council-1.0.0.json"] = bytes;
            var study = JsonNode.Parse(decision)!;
            study["repository"] = "Razorsixfive/World.GOV.Experiments";
            study["version"] = "council-1.0.0";
            study["contract"] = "research-v1";
            study["lockSha256"] = null;
            study["sha256"] = PackManifest.Hash(bytes);
            study["replayVerified"] = true;
            var approval = JsonSerializer.SerializeToUtf8Bytes(study);
            research = PackManifest.Hash(approval);
            File.WriteAllBytes(PathAt("research.json"), approval);
            File.WriteAllText(PathAt("research.pub"), keyPair.ExportSubjectPublicKeyInfoPem());
            File.WriteAllBytes(PathAt("research.sig"), keyPair.SignData(approval, HashAlgorithmName.SHA256,
                DSASignatureFormat.Rfc3279DerSequence));
            Select(id);
            var pair = Export("both");
            Assert.Equal(bytes, File.ReadAllBytes(Path.Combine(pair, "research-v1.json")));
            var paired = File.ReadAllText(Path.Combine(pair, "manifest.json"));
            Assert.Contains(id, paired);
            Assert.Contains(research, paired);
            Select(null);
            var single = File.ReadAllText(Path.Combine(Export("research"), "manifest.json"));
            Assert.DoesNotContain(id, single);
            Assert.Contains(research, single);
            files["research/council-1.0.0.json"] = [];
            Assert.Throws<InvalidDataException>(() => Export("damaged"));
            research = null;
            Select(id);
            Assert.False(File.Exists(Path.Combine(Export("editorial"), "research-v1.json")));
        }
        files["VERSION"] = "2.0.0"u8.ToArray(); // Even a newline change invalidates the signed inventory.
        Assert.Throws<InvalidDataException>(() => Export("drift"));
        Select(null);
        Assert.DoesNotContain(id, File.ReadAllText(Path.Combine(Export("withdrawn"), "manifest.json")));
        Assert.Equal(prior, File.ReadAllText(manifest));
        Assert.False(Directory.Exists(Path.Combine(_root, ".artifacts/drift")));
    }

    private sealed class EditorialResponse(Dictionary<string, byte[]> files) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            var url = request.RequestUri!.AbsoluteUri;
            var repo = url.EndsWith("council-1.0.0.json", StringComparison.Ordinal) ? "Experiments" : "Content";
            var prefix = $"https://raw.githubusercontent.com/Razorsixfive/World.GOV.{repo}/" + new string('a', 40) + "/";
            Assert.StartsWith(prefix, url);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(files[url[prefix.Length..]]) });
        }
    }
}
