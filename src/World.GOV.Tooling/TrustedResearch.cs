using System.Text;
using System.Text.RegularExpressions;
using World.GOV.Core;

namespace World.GOV.Tooling;

internal sealed record TrustedResearch(string Repository, string Branch, string? Pin)
{
    internal const string Bootstrap = "04f08f8ee3898e1821f1e85d8a25cab008c6b7a1";

    internal (byte[] Bytes, ReviewedPack Identity) Resolve(CancellationToken token, Func<byte[]> bootstrap,
        string? candidate = null)
    {
        if (Repository != ResearchInventory.Repository || Branch != "main" ||
            Pin != null && !Regex.IsMatch(Pin, @"\A[a-f0-9]{40}\z"))
            throw new InvalidDataException("Invalid trusted research source.");
        var work = Directory.CreateTempSubdirectory("wg-research-");
        try
        {
            var (git, revision, head) = PublicationGit.Open(candidate ?? work.FullName, Repository, Pin, token, candidate);
            byte[] Blob(string path, int limit) => ReadBlob(git, revision, path, limit);
            if (ResearchInventory.Digest(Blob("LICENSE", 4096)) != "2babd5683442d3532de8e0afb8a4e635c7c76c5c7fbcc3e9921a1af2c9ae1cbd")
                throw new InvalidDataException("Unknown Experiments license.");
            // This exact pre-manifest commit is the only migration input. Never fall back on error.
            var manifest = revision == Bootstrap ? bootstrap() : Blob("research/manifest.json", 16384);
            var inventory = Assemble(manifest, Blob);
            return (inventory, new ReviewedPack(Repository, revision, ResearchInventory.Contract, ResearchInventory.Digest(inventory))
            {
                Observed = head, Discovery = Pin == null ? "main" : "pinned",
                LockSha256 = ResearchInventory.Digest(manifest)
            });
        }
        finally
        {
            if (OperatingSystem.IsWindows())
                foreach (var file in work.EnumerateFiles("*", SearchOption.AllDirectories)) file.IsReadOnly = false;
            work.Delete(true);
        }
    }

    internal static byte[] ReadBlob(PublicationGit.Reader git, string revision, string path, int limit)
    {
        var row = Encoding.ASCII.GetString(git(512, "ls-tree", "-zl", revision, "--", path));
        var match = Regex.Match(row, @"\A100644 blob ([a-f0-9]{40}) +([0-9]{1,8})\t([a-zA-Z0-9./-]+)\x00\z");
        if (!match.Success || match.Groups[3].Value != path ||
            !int.TryParse(match.Groups[2].Value, out var size) || size <= 0 || size > limit)
            throw new InvalidDataException($"Missing or invalid regular research blob {path}.");
        var bytes = git(size, "cat-file", "blob", match.Groups[1].Value);
        if (bytes.Length != size) throw new InvalidDataException("Research size mismatch.");
        return bytes;
    }

    internal static byte[] Assemble(byte[] manifest, Func<string, int, byte[]> blob)
    {
        var artifacts = ResearchInventory.Entries(manifest).Select(entry =>
        {
            var stem = $"research/{entry.Id}-{entry.Version}";
            var evidence = entry.Contract == "research-v1" ? "RESEARCH.md" : stem + ".md";
            if (ResearchInventory.Digest(blob(evidence, 32768)) != entry.EvidenceSha256)
                throw new InvalidDataException("Research evidence mismatch.");
            return blob(stem + ".json", entry.Bytes);
        }).ToArray();
        return new ResearchInventory(manifest, artifacts).Encode();
    }
}
