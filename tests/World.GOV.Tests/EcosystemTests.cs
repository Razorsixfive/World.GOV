using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class ContentPipelineTests
{
    [Theory]
    [InlineData("docs/coverage-map.md", true)]
    [InlineData("docs/editorial-workbench.md", true)]
    [InlineData("research/2026-12-18-editorial-batch.md", true)]
    [InlineData("docs/extra.json", false)]
    [InlineData("docs/tools/run.md", false)]
    [InlineData("research/council-1.0.0.json", false)]
    [InlineData("countries/germany/standards/GOV-DE-001.md", false)]
    [InlineData("countries/denmark/notes.md", false)]
    [InlineData("LICENSE", false)]
    [InlineData("VERSION", false)]
    public void TrustedInventorySeparatesGuidance(string path, bool guidance) =>
        Assert.Equal(guidance, TrustedEditorial.IsGuidance(path));

    [Theory]
    [InlineData("fork/World.GOV.Content", "main", null)]
    [InlineData("Razorsixfive/World.GOV.Content", "refs/pull/42/head", null)]
    [InlineData("Razorsixfive/World.GOV.Content", "main", "HEAD")]
    public void RefuseUntrustedDiscovery(string repository, string branch, string? pin) =>
        Assert.Throws<InvalidDataException>(() => new TrustedEditorial(repository, branch, pin).Check());

    [Fact]
    public void TrustedInventoryResolvesAdditionalIncidentWithoutManualPins()
    {
        if (Environment.GetEnvironmentVariable("WORLDGOV_TEST_CONTENT_624") is not { Length: > 0 } candidate) return;
        var engine = ContentCatalog.FindRepositoryRoot();
        var source = Path.Combine(_root, "input");
        var paths = PackManifest.Read(File.ReadAllBytes(Path.Combine(engine, "scripts/candidate624/pack.json"))).Files.Keys;
        foreach (var path in paths)
        {
            var target = Path.Combine(source, path);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(Path.Combine(candidate, path), target);
        }
        var config = new TrustedEditorial(TrustedEditorial.Allowed, "main", null);
        var revision = new string('a', 40);
        ContentCatalog Resolve()
        {
            var files = Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories)
                .ToDictionary(p => Path.GetRelativePath(source, p).Replace('\\', '/'), p => PackManifest.Hash(File.ReadAllBytes(p)));
            return config.Build(engine, source, _root, files, revision, revision, default).Catalog;
        }
        var before = Resolve();
        var folder = Path.Combine(source, "countries/germany/incidents");
        var original = File.ReadAllText(Path.Combine(folder, "DE-1990-011.json"));
        var extra = Path.Combine(folder, "DE-1990-999.json");
        File.WriteAllText(extra, original.Replace("DE-1990-011", "DE-1990-999"));
        var after = Resolve();
        Assert.Equal(before.Incidents.Count + 1, after.Incidents.Count);
        Assert.NotEqual(before.SelectionDigest, after.SelectionDigest);
        Assert.Equal(after.SelectionDigest, Resolve().SelectionDigest);
        var output = Path.Combine(engine, ".artifacts", $"synthetic-{Guid.NewGuid():N}");
        try
        {
            ContentProfiles.ExportPreview(after, output, null, null);
            var index = JsonNode.Parse(File.ReadAllBytes(Path.Combine(output, "api-v1", "index.json")))!;
            Assert.Equal(after.Incidents.Count, index["incidentCount"]!.GetValue<int>());
        }
        finally
        {
            if (Directory.Exists(output)) Directory.Delete(output, true);
        }
        File.WriteAllText(extra, original);
        Assert.Throws<InvalidDataException>(() => Resolve());
    }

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

    [Theory]
    [InlineData("2.0.0")]
    [InlineData("2.0.17")]
    public void SignedSelectionRespectsCombinedInventory(string version)
    {
        var root = ContentCatalog.FindRepositoryRoot();
        var descriptor = File.ReadAllBytes(Path.Combine(root, "scripts/candidate624/pack.json"));
        var pack = PackManifest.Read(descriptor);
        Assert.Equal("collection.history", pack.Id);
        Assert.Equal("2314fa67e6476b3ec78ebe706768b2f7dd24dea128d66ea76657c8a0937fcb65", pack.SelectionPin());
        var changed = JsonNode.Parse(descriptor)!;
        changed["version"] = version;
        Assert.Equal(version, PackManifest.Read(JsonSerializer.SerializeToUtf8Bytes(changed)).Version);
        changed["files"]!.AsObject().Remove("countries/denmark/sources-add.json");
        Assert.Throws<InvalidDataException>(() => PackManifest.Read(JsonSerializer.SerializeToUtf8Bytes(changed)));
        if (Environment.GetEnvironmentVariable("WORLDGOV_TEST_CONTENT_624") is { Length: > 0 } candidate)
            ExerciseSelection(candidate, version);
    }

    [Theory]
    [InlineData("1.0.1")]
    [InlineData("2.1.0")]
    [InlineData("3.0.0")]
    [InlineData("2.0.01")]
    [InlineData("2.0.1.0")]
    [InlineData("2.0.1-rc.1")]
    public void CombinedInventoryRejectsUnsupportedVersions(string version)
    {
        var path = Path.Combine(ContentCatalog.FindRepositoryRoot(), "scripts/candidate624/pack.json");
        var pack = JsonNode.Parse(File.ReadAllBytes(path))!;
        pack["version"] = version;
        Assert.Throws<InvalidDataException>(() => PackManifest.Read(JsonSerializer.SerializeToUtf8Bytes(pack)));
    }

    private void ExerciseSelection(string? candidateRoot, string? combinedVersion = null)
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
        var plan = JsonNode.Parse(File.ReadAllText(candidateRoot is null ? Docs("revision-6.4-profile.json") : CandidateFile("plan.json")))!;
        if (combinedVersion != null && combinedVersion != pack["version"]!.GetValue<string>())
        {
            // Derive a disposable patch only after checking every original fixture byte.
            files["VERSION"] = System.Text.Encoding.UTF8.GetBytes(combinedVersion + "\n");
            pack["files"]!["VERSION"] = PackManifest.Hash(files["VERSION"]);
            pack["version"] = combinedVersion;
            foreach (var node in plan["packs"]!.AsArray())
            {
                node!["version"] = combinedVersion;
                foreach (var edge in node["dependencies"]!.AsArray()) edge!["range"] = combinedVersion;
            }
        }
        var descriptor = JsonSerializer.SerializeToUtf8Bytes(pack);
        File.WriteAllBytes(PathAt("pack.json"), descriptor);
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
            Assert.Equal(combinedVersion, JsonNode.Parse(studio)!["externalVersion"]!.GetValue<string>());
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
