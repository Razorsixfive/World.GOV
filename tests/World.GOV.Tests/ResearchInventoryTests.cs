using System.Text;
using System.Text.Json;
using World.GOV.Core;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed class ResearchInventoryTests
{
    private static readonly byte[] Evidence = "fixture"u8.ToArray();
    private static readonly string Hash = ResearchInventory.Digest(Evidence);
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    private static byte[] Json<T>(T data) => JsonSerializer.SerializeToUtf8Bytes(data, Options);
    private static Comparison Sample(string id) => new(id, "1.0.0", "Synthetic", "Test only", "test",
        "fixture", "method", "test configuration", Hash, Hash, new string('b', 40), "fixture", "synthetic",
        [new("Distance", "m"), new("Delay", "ms")],
        [new("a", "small", "alpha", 11, "complete", [new(1.25m), new(10)]),
         new("b", "large", "beta", 22, "failed", [new(2), new(20)])]);
    private static ResearchEntry Entry(string id, byte[] bytes) => new(id, "1.0.0", "comparison-v1",
        bytes.Length, ResearchInventory.Digest(bytes), Hash, true, true, true, true);
    private static byte[] Manifest(params ResearchEntry[] entries) => Json(new ResearchManifest(1, entries));
    private static ReviewedPack Identity(byte[] bytes, byte[] manifest) =>
        new(ResearchInventory.Repository, new string('a', 40), ResearchInventory.Contract, ResearchInventory.Digest(bytes))
        { LockSha256 = ResearchInventory.Digest(manifest), Discovery = "main", Observed = new string('a', 40) };

    [Fact]
    public void TrustedInventoryDiscoversComparisonsAndOutcomeOnlyStudiesAndWithdraws()
    {
        var a = Json(Sample("dispatch"));
        var b = Json(Sample("coordination") with
        {
            Metrics = [], Trials = [new("one", null, null, null, "stopped", [])]
        });
        var manifest = Manifest(Entry("dispatch", a), Entry("coordination", b));
        byte[] Read(string path, int limit) => path switch
        {
            "research/dispatch-1.0.0.json" => a,
            "research/coordination-1.0.0.json" => b,
            "research/dispatch-1.0.0.md" or "research/coordination-1.0.0.md" => Evidence,
            _ => throw new InvalidDataException()
        };
        var bytes = TrustedResearch.Assemble(manifest, Read);
        Assert.Equal(bytes, TrustedResearch.Assemble(manifest, Read));
        var identity = Identity(bytes, manifest);
        var studies = ResearchInventory.Read(bytes, identity);
        Assert.Equal(1.25m, studies[0].Comparison!.Trials[0].Values[0].Value);
        Assert.Equal("beta", studies[0].Comparison!.Trials[1].Algorithm);
        Assert.Empty(studies[1].Comparison!.Metrics);
        Assert.Null(studies[1].Comparison!.Trials[0].Seed);
        Assert.Throws<InvalidDataException>(() => ResearchInventory.Read(bytes, identity with { LockSha256 = Hash }));
        Assert.Throws<InvalidDataException>(() => ResearchInventory.Read([.. bytes, 32], identity));
        var empty = TrustedResearch.Assemble(Manifest(), Read);
        Assert.Empty(ResearchInventory.Read(empty, Identity(empty, Manifest())));
        Assert.Equal(bytes, TrustedResearch.Assemble(manifest, Read));
    }

    [Theory]
    [InlineData("100755", "1", "research/manifest.json")]
    [InlineData("120000", "1", "research/manifest.json")]
    [InlineData("100644", "16385", "research/manifest.json")]
    [InlineData("100644", "1", "research/Manifest.json")]
    public void TrustedInventoryRejectsBadTreeEntries(string mode, string size, string path)
    {
        byte[] Git(int limit, params string[] args)
        {
            Assert.Equal("ls-tree", args[0]);
            return Encoding.ASCII.GetBytes($"{mode} blob {new string('a', 40)} {size}\t{path}\0");
        }
        Assert.Throws<InvalidDataException>(() =>
            TrustedResearch.ReadBlob(Git, TrustedResearch.Bootstrap, "research/manifest.json", 16384));
    }

    [Fact]
    public void LocalInventoryReadsOnlyDeclaredWorkingFilesAndRejectsChangedEvidence()
    {
        var root = Directory.CreateTempSubdirectory("wg-local-studies-");
        try
        {
            var dir = root.CreateSubdirectory("research").FullName;
            var scope = new CatalogReadScope(root.FullName);
            byte[] Read(string path, int limit) => TrustedResearch.ReadLocal(scope, path, limit);
            byte[] manifest = Manifest(Entry("alpha", Json(Sample("alpha"))), Entry("beta", Json(Sample("beta"))));
            foreach (var id in new[] { "alpha", "beta" })
            {
                File.WriteAllBytes(Path.Combine(dir, id + "-1.0.0.json"), Json(Sample(id)));
                File.WriteAllBytes(Path.Combine(dir, id + "-1.0.0.md"), Evidence);
            }
            File.WriteAllText(Path.Combine(dir, "unlisted.json"), "invalid");
            var bytes = TrustedResearch.Assemble(manifest, Read);
            var identity = Identity(bytes, manifest) with { Discovery = "local-tree" };
            Assert.Equal(2, ResearchInventory.Read(bytes, identity).Length);
            File.AppendAllText(Path.Combine(dir, "beta-1.0.0.md"), "changed");
            Assert.Throws<InvalidDataException>(() => TrustedResearch.Assemble(manifest, Read));
            Assert.Throws<InvalidDataException>(() => Read("research/alpha-1.0.0.json", 10));
        }
        finally { root.Delete(true); }
    }

    [Fact]
    public void LocalInventoryUsesHeadWithoutPromotingItToRemoteDiscovery()
    {
        if (Environment.GetEnvironmentVariable("WORLDGOV_TEST_RESEARCH_GIT") is not { Length: > 0 } candidate) return;
        var source = new TrustedResearch(ResearchInventory.Repository, "main", null);
        var committed = source.Resolve(default, () => throw new InvalidOperationException(), candidate, "local-commit");
        var automatic = source.Resolve(default, () => throw new InvalidOperationException(), candidate);
        Assert.Equal("local-commit", committed.Identity.Discovery);
        Assert.Equal(automatic.Bytes, committed.Bytes);
        Assert.Equal(automatic.Identity, committed.Identity with { Discovery = "main" });
    }

    [Fact]
    public void TrustedInventoryRecoversMigrationCommit()
    {
        if (Environment.GetEnvironmentVariable("WORLDGOV_TEST_RESEARCH_GIT") is not { Length: > 0 } candidate) return;
        var source = new TrustedResearch(ResearchInventory.Repository, "main", TrustedResearch.Bootstrap);
        byte[] Bootstrap() => File.ReadAllBytes(Path.Combine(ContentCatalog.FindRepositoryRoot(), "release", "research-bootstrap.json"));
        var (bytes, identity) = source.Resolve(default, Bootstrap, candidate);
        Assert.Equal("pinned", identity.Discovery);
        Assert.Equal(TrustedResearch.Bootstrap, identity.Revision);
        var council = Assert.Single(ResearchInventory.Read(bytes, identity)).Council!;
        var trials = council.Registrations.SelectMany(r => r.Trials).ToArray();
        Assert.Equal(60, trials.Length);
        Assert.Equal(6, trials.Count(r => r.Failed));
        Assert.All(trials, trial => Assert.Equal(0, trial.Audit.Solved));
        var automatic = (source with { Pin = null }).Resolve(default, Bootstrap, candidate);
        Assert.Equal("main", automatic.Identity.Discovery);
        Assert.Equal(identity.Observed, automatic.Identity.Revision);
    }

    [Fact]
    public void TrustedInventoryRejectsUnsafeOrIncompatibleInputs()
    {
        var data = Json(Sample("test"));
        var entry = Entry("test", data);
        foreach (var bad in new[] { entry with { Contract = "future" }, entry with { Id = "../test" },
            entry with { Version = "1.0.0/secret" }, entry with { Bytes = 65537 }, entry with { Sha256 = Hash },
            entry with { EvidenceSha256 = entry.Sha256 }, entry with { ReplayVerified = false },
            entry with { RightsCleared = false }, entry with { PublicDisclosure = false }, entry with { MethodsReviewed = false } })
            Assert.Throws<InvalidDataException>(() => TrustedResearch.Assemble(Manifest(bad),
                (path, _) => path.EndsWith(".md", StringComparison.Ordinal) ? Evidence : data));
        Assert.Throws<InvalidDataException>(() => ResearchInventory.Entries(Manifest(entry, entry)));
        Assert.Throws<InvalidDataException>(() => ResearchInventory.Entries(new byte[16385]));
        Assert.Throws<InvalidDataException>(() => ResearchInventory.Entries(Manifest(Enumerable.Repeat(entry, 17).ToArray())));
        Assert.Throws<JsonException>(() => ResearchInventory.Entries("""{"format":1,"format":1,"packs":[]}"""u8.ToArray()));
        void Validate(byte[] bytes) => new ResearchInventory(Manifest(Entry("test", bytes)), [bytes]).Encode();
        Assert.Throws<JsonException>(() => Validate(Encoding.UTF8.GetBytes("{\"script\":true," + Encoding.UTF8.GetString(data)[1..])));
        Assert.Throws<InvalidDataException>(() => Validate(Json(Sample("other"))));
        Assert.Throws<InvalidDataException>(() => Validate(Json(Sample("test") with { Title = "<script>" })));
        Assert.Throws<InvalidDataException>(() => Validate(Json(Sample("test") with { Metrics = [] })));
        Assert.Throws<InvalidDataException>(() => Validate(Json(Sample("test") with { Trials = [] })));
        Assert.Throws<InvalidDataException>(() => new TrustedResearch(ResearchInventory.Repository, "other", null)
            .Resolve(default, () => []));
        Assert.Throws<InvalidDataException>(() => new TrustedResearch("other", "main", null).Resolve(default, () => []));
    }
}
