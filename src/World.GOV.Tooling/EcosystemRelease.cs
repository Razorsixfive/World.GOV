using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using World.GOV.Core;

namespace World.GOV.Tooling;

/// <summary>Only the trusted engine checkout supplies selection, reviewer keys and decisions.</summary>
public static class EcosystemRelease
{
    private sealed record Policy(int Format, string? Content, string? Research, string[] Revoked, TrustedEditorial? TrustedEditorial = null,
        TrustedResearch? TrustedResearch = null);

    public static void ValidateEditorial(string root, string candidate, string? save = null, bool workingTree = false)
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        var (catalog, pack) = new TrustedEditorial(TrustedEditorial.Allowed, "main", null)
            .Resolve(root, deadline.Token, Path.GetFullPath(candidate), save, workingTree);
        Console.WriteLine($"{pack.Revision} {pack.Version} {pack.Sha256} {catalog.Countries.Count} countries, {catalog.Incidents.Count} incidents, {catalog.Sources.Count} sources");
    }
    public static void ValidateResearch(string root, string candidate)
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        var release = new CatalogReadScope(Path.Combine(root, "release"), deadline.Token);
        var source = new TrustedResearch(ResearchInventory.Repository, "main", null);
        var (bytes, identity) = source.Resolve(deadline.Token, () => ReadInput(release, "research-bootstrap.json"),
            Path.GetFullPath(candidate));
        foreach (var study in ResearchInventory.Read(bytes, identity))
            Console.WriteLine($"{study.Entry!.Id} {study.Entry.Version} {study.Entry.Contract} {study.Entry.Sha256}");
        Console.WriteLine($"Local validation only: {identity.Revision} {identity.Sha256}");
    }

    private sealed record Decision(string Repository, string Revision, string Version, string Sha256,
        string Contract, string EvidenceSha256, DateTimeOffset Expires, string? LockSha256,
        bool RightsCleared, bool PublicDisclosure, bool ReplayVerified);

    public static string PreviewEditorial(string root, string name, string? state)
    {
        if (!Regex.IsMatch(name, @"\A[a-zA-Z0-9_-]{1,48}\z")) throw new InvalidDataException("Invalid preview name.");
        using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        var policy = ReadPolicy(new CatalogReadScope(Path.Combine(root, "release"), deadline.Token));
        if (policy is not { TrustedEditorial: { } trusted, Content: null })
            throw new InvalidDataException("Editorial preview requires trusted Content.");
        var (catalog, editorial) = trusted.Resolve(root, deadline.Token);
        return StaticSiteExporter.ExportReviewed(catalog, Path.Combine(root, ".artifacts", name), state,
            "succeeded", editorial, null, null);
    }

    public static string Export(string root, string name, string? state, string? buildStatus = null)
    {
        using var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false })
        { Timeout = TimeSpan.FromSeconds(20), MaxResponseContentBufferSize = 256 * 1024 };
        using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        return Export(root, name, state, client, deadline.Token, buildStatus);
    }

    private static byte[] ReadInput(CatalogReadScope scope, string path)
    {
        var file = Path.Combine(scope.Root, path);
        scope.RequirePrivateFile(file);
        if (new FileInfo(file).Length is <= 0 or > 32768) throw new InvalidDataException($"Invalid release input {path}.");
        return scope.ReadBytes(file);
    }

    private static Policy ReadPolicy(CatalogReadScope scope)
    {
        var policy = JsonSerializer.Deserialize<Policy>(ReadInput(scope, "selection.json"), PackManifest.Options);
        if (policy is not { Format: 1 } || policy.Revoked.Any(id => !Digest(id)))
            throw new InvalidDataException("Invalid ecosystem policy.");
        return policy;
    }

    private static (ContentCatalog, ReviewedPack) PreviewEditorialSource(string root, CancellationToken token)
    {
        var policy = ReadPolicy(new CatalogReadScope(Path.Combine(root, "release"), token));
        if (policy is not { TrustedEditorial: { } trusted, Content: null, Research: null })
            throw new InvalidDataException("Expected trusted editorial content and no legacy signed research override.");
        return trusted.Resolve(root, token);
    }

    public static string PreviewLaboratory(string root, string file, string name)
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        var (catalog, editorial) = PreviewEditorialSource(root, deadline.Token);
        return StaticSiteExporter.PreviewResearch(catalog, file, name, editorial);
    }

    public static string PreviewInventory(string root, string repository, string mode, string name, ContentCatalog? local)
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        var token = deadline.Token;
        var release = new CatalogReadScope(Path.Combine(root, "release"), token);
        var source = new TrustedResearch(ResearchInventory.Repository, "main", null);
        var (bytes, identity) = source.Resolve(token, () => ReadInput(release, "research-bootstrap.json"),
            Path.GetFullPath(repository), mode);
        var (catalog, editorial) = local == null ? PreviewEditorialSource(root, token) : (local, (ReviewedPack?)null);
        return StaticSiteExporter.PreviewInventory(catalog, name, editorial, identity, bytes);
    }

    internal static string Export(string root, string name, string? state, HttpClient client, CancellationToken token, string? buildStatus = null)
    {
        if (!Regex.IsMatch(name, @"\A[a-zA-Z0-9_-]{1,48}\z")) throw new InvalidDataException("Invalid candidate name.");
        root = Path.GetFullPath(root);
        var directory = Path.Combine(root, "release");
        var scope = new CatalogReadScope(directory, token);
        string PathAt(string path) => Path.Combine(directory, path);
        byte[] Input(string path) => ReadInput(scope, path);
        var policy = ReadPolicy(scope);
        Decision? Review(string slot, string? id, string repository, string contract)
        {
            if (id is null) return null;
            if (!Digest(id) || policy.Revoked.Contains(id)) throw new InvalidDataException($"Invalid or revoked {slot} selection.");
            var bytes = Input(slot + ".json");
            if (PackManifest.Hash(bytes) != id) throw new InvalidDataException($"{slot} decision mismatch.");
            try
            {
                using var key = ECDsa.Create();
                key.ImportFromPem(System.Text.Encoding.ASCII.GetString(Input(slot + ".pub")));
                if (key.KeySize != 256 || !key.VerifyData(bytes, Input(slot + ".sig"), HashAlgorithmName.SHA256,
                    DSASignatureFormat.Rfc3279DerSequence))
                    throw new InvalidDataException($"Invalid {slot} approval.");
            }
            catch (CryptographicException error) { throw new InvalidDataException($"Invalid {slot} signature or key.", error); }
            var d = JsonSerializer.Deserialize<Decision>(bytes, PackManifest.Options);
            if (d is null || d.Repository != repository || d.Contract != contract || !Digest(d.Sha256) ||
                !Regex.IsMatch(d.Revision, @"\A[a-f0-9]{40}\z") || !Digest(d.EvidenceSha256) ||
                !d.RightsCleared || !d.PublicDisclosure || d.Expires <= DateTimeOffset.UtcNow ||
                (slot == "research" ? !d.ReplayVerified || d.LockSha256 != null : !Digest(d.LockSha256)))
                throw new InvalidDataException($"Expired, incompatible or incomplete {slot} review.");
            return d;
        }
        var content = Review("content", policy.Content, "Razorsixfive/World.GOV.Content", "editorial-v1");
        var research = Review("research", policy.Research, "Razorsixfive/World.GOV.Experiments", "research-v1");
        byte[] Fetch(Decision decision, string path, string pin)
        {
            var uri = $"https://raw.githubusercontent.com/{decision.Repository}/{decision.Revision}/{path}";
            using var response = client.GetAsync(uri, token).GetAwaiter().GetResult();
            if (response.StatusCode != HttpStatusCode.OK) throw new InvalidDataException($"Unavailable {decision.Repository} input {path}.");
            var bytes = response.Content.ReadAsByteArrayAsync(token).GetAwaiter().GetResult();
            if (PackManifest.Hash(bytes) != pin) throw new InvalidDataException($"SHA-256 mismatch for {path}.");
            return bytes;
        }

        ContentCatalog catalog;
        var editorial = Summary(content, policy.Content);
        if (policy.TrustedEditorial is { } trusted)
        {
            if (content != null) throw new InvalidDataException("Conflicting editorial selections.");
            (catalog, editorial) = trusted.Resolve(root, token);
        }
        else if (content is null) catalog = ContentCatalog.Load(root);
        else
        {
            var descriptor = PackManifest.Read(Input("pack.json"));
            if (descriptor.Version != content.Version || descriptor.SelectionPin() != content.Sha256 ||
                PackManifest.Hash(Input("content.lock")) != content.LockSha256)
                throw new InvalidDataException("Editorial version, inventory or lock differs from approval.");
            var temp = Directory.CreateTempSubdirectory("wg-editorial-");
            try
            {
                foreach (var (path, pin) in descriptor.Files)
                {
                    if (path != "VERSION" && !Regex.IsMatch(path, @"\Acountries/(?:germany|denmark)/(?:(?:incidents|standards)/)?[A-Za-z0-9_-]+\.(?:json|md)\z"))
                        throw new InvalidDataException("Unexpected editorial input.");
                    var file = Path.Combine(temp.FullName, path);
                    Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                    File.WriteAllBytes(file, Fetch(content, path, pin));
                }
                catalog = ContentProfiles.Load(root, "development", PathAt("plan.json"), PathAt("content.lock"),
                    temp.FullName, PathAt("pack.json"), token);
                if (catalog.SelectionDigest != content.LockSha256 || catalog.ExternalVersion != content.Version)
                    throw new InvalidDataException("Resolved content differs from approval.");
            }
            finally { temp.Delete(true); }
        }
        byte[]? study = null;
        var identity = Summary(research, policy.Research);
        if (policy.TrustedResearch is { } source)
        {
            if (research != null) throw new InvalidDataException("Conflicting research selections.");
            (study, identity) = source.Resolve(token, () => Input("research-bootstrap.json"));
        }
        else if (research is not null)
        {
            if (research.Version != ResearchPack.Candidate || research.Sha256 != ResearchPack.PreviewDigest)
                throw new InvalidDataException("Unsupported research revision.");
            study = Fetch(research, $"research/{ResearchPack.Candidate}.json", research.Sha256);
            ResearchPack.ReadPreview(study);
        }
        token.ThrowIfCancellationRequested();
        if (content?.Expires <= DateTimeOffset.UtcNow || research?.Expires <= DateTimeOffset.UtcNow)
            throw new InvalidDataException("Review expired during integration.");
        return StaticSiteExporter.ExportReviewed(catalog, Path.Combine(root, ".artifacts", name), state, buildStatus,
            editorial, identity, study);
    }

    private static ReviewedPack? Summary(Decision? decision, string? id) => decision is null ? null :
        new(decision.Repository, decision.Revision, decision.Version, decision.Sha256, id!);

    private static bool Digest(string? id) => id is { Length: 64 } && id.All(char.IsAsciiHexDigitLower);
}
