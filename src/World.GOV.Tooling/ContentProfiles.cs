using System.Text.Json;

namespace World.GOV.Tooling;

/// <summary>Closed offline graph. Each supplied identity has exactly one candidate.</summary>
public static class ContentProfiles
{
    public sealed record Plan(int Format, string Profile, string Engine, int Schema, string Origin,
        string? DescriptorSha256, string Root, Node[] Packs);
    public sealed record Node(string Id, string Version, string? Owner, string[] Incidents, Edge[] Dependencies);
    public sealed record Edge(string Id, string Range, bool Optional);

    private static Version Parse(string value) =>
        Version.TryParse(value, out var version) && version.Build >= 0 && version.Revision < 0 && version.ToString() == value
            ? version : throw new InvalidDataException("Expected a canonical major.minor.patch version.");

    private static bool Accepts(string range, Version? version)
    {
        if (!range.StartsWith('^')) return Parse(range) == version;
        var min = Parse(range[1..]);
        return version is not null && version >= min && min.Major == version.Major &&
            (min.Major != 0 || min.Minor == version.Minor && (min.Minor != 0 || min.Build == version.Build));
    }

    private static Node[] Resolve(Plan plan, CancellationToken token) =>
        ResolveGraph(plan.Packs, plan.Root, token);

    internal static Node[] ResolveDrafts(IEnumerable<World.GOV.Core.CountryDraft> packages)
    {
        static Edge ParseEdge(string dependency)
        {
            if (dependency.Split('@') is not [var id, var range]) throw new InvalidDataException("Expected package@version.");
            return new Edge(id, range, false);
        }
        return ResolveGraph(packages.Select(p => new Node(p.Package, p.Version, p.Id, [],
            p.Dependencies.Select(ParseEdge).ToArray())).ToArray(), null, default);
    }

    // Only private drafts have multiple independent roots. Locked profiles keep their original ownership rules.
    private static Node[] ResolveGraph(Node[] packs, string? root, CancellationToken token)
    {
        static void Id(string id)
        {
            if (id.Length is < 1 or > 64 || !char.IsAsciiLetterLower(id[0]) ||
                id.Any(c => !char.IsAsciiLetterLower(c) && !char.IsAsciiDigit(c) && c is not ('.' or '-')))
                throw new InvalidDataException("Invalid pack ID.");
        }

        if (packs.Length < (root == null ? 1 : 2) || packs.Length > 16 || packs.Any(p => p is null) ||
            packs.Sum(p => p.Dependencies.Length) > 48 || packs.Sum(p => p.Incidents.Length) > 128)
            throw new InvalidDataException("Expected 2â€“16 packs, at most 48 edges and 128 references.");
        var nodes = new Dictionary<string, Node>(StringComparer.Ordinal);
        var owners = new HashSet<string>();
        foreach (var node in packs.OrderBy(p => p.Id, StringComparer.Ordinal))
        {
            Id(node.Id);
            Parse(node.Version);
            if (node.Dependencies.Any(e => e is null) || node.Incidents.Any(string.IsNullOrWhiteSpace) ||
                node.Incidents.Distinct().Count() != node.Incidents.Length ||
                node.Dependencies.DistinctBy(e => e.Id).Count() != node.Dependencies.Length)
                throw new InvalidDataException($"Invalid or duplicate reference in {node.Id}.");
            if (!nodes.TryAdd(node.Id, node with
            {
                Incidents = node.Incidents.Order(StringComparer.Ordinal).ToArray(),
                Dependencies = node.Dependencies.OrderBy(e => e.Id, StringComparer.Ordinal).ToArray()
            })) throw new InvalidDataException($"Ambiguous version or duplicate pack: {node.Id}.");
            if (node.Owner is not null && !owners.Add(node.Owner))
                throw new InvalidDataException($"Conflicting owners for {node.Owner}.");
            if (root != null && (node.Owner != (node.Id switch { "worldgov.dk" => "DK", "worldgov.de" => "DE", _ => null }) ||
                node.Owner is null && !node.Id.StartsWith("collection.", StringComparison.Ordinal)))
                throw new InvalidDataException($"Unsupported ownership: {node.Id}.");
        }
        if (root != null) Id(root);
        if (root != null && (!owners.SetEquals(["DK", "DE"]) || !nodes.ContainsKey(root)))
            throw new InvalidDataException("Expected a root and both DK and DE owners.");
        var ordered = new List<Node>();
        var visiting = new HashSet<string>();
        var heights = new Dictionary<string, int>();
        if (root != null) Visit(root, 1);
        else foreach (var name in nodes.Keys.Order(StringComparer.Ordinal)) Visit(name, 1);
        if (ordered.Count != nodes.Count) throw new InvalidDataException("Unreachable packs must be removed.");
        return ordered.ToArray();

        int Visit(string id, int depth)
        {
            token.ThrowIfCancellationRequested();
            if (depth > 8) throw new InvalidDataException("Dependency depth exceeds eight.");
            if (heights.TryGetValue(id, out var height)) return height;
            if (!visiting.Add(id)) throw new InvalidDataException($"Dependency cycle at {id}.");
            height = 1;
            var node = nodes[id];
            foreach (var edge in node.Dependencies)
            {
                Id(edge.Id);
                nodes.TryGetValue(edge.Id, out var target);
                if (!Accepts(edge.Range, target is null ? null : Parse(target.Version)))
                {
                    if (target is null && edge.Optional) continue;
                    throw new InvalidDataException($"{id} requires {edge.Id} {edge.Range}, found {target?.Version ?? "missing"}.");
                }
                height = Math.Max(height, 1 + Visit(edge.Id, depth + 1));
            }
            if (height > 8) throw new InvalidDataException("Dependency depth exceeds eight.");
            visiting.Remove(id);
            heights.Add(id, height);
            ordered.Add(node);
            return height;
        }
    }

    internal static byte[] Input(string path, CancellationToken token)
    {
        path = Path.GetFullPath(path);
        var scope = new CatalogReadScope(Path.GetDirectoryName(path) ?? throw new InvalidDataException("Expected a file."), token);
        if (!scope.FileExists(path)) throw new InvalidDataException("Missing profile or lock.");
        EditorialSelection.RequireSingleFile(path);
        if (new FileInfo(path).Length > 32768) throw new InvalidDataException("Profile or lock exceeds 32 KiB.");
        var bytes = scope.ReadBytes(path);
        return bytes.Length <= 32768 ? bytes : throw new InvalidDataException("Input grew during read.");
    }

    public static string ExportPreview(ContentCatalog catalog, string output, string? status, string? state,
        CancellationToken token = default, bool engineering = false) =>
        StagePreview(catalog, output, token, stage => StaticSiteExporter.Export(catalog, stage, status, state, engineering));

    internal static string StagePreview(ContentCatalog catalog, string output, CancellationToken token, Action<string> write)
    {
        var parent = Path.GetFullPath(Path.Combine(catalog.RepositoryRoot, ".artifacts"));
        output = Path.GetFullPath(output, catalog.RepositoryRoot);
        if (Path.GetDirectoryName(output) != parent || Path.Exists(output) ||
            Path.GetFileName(output).Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('-' or '_')))
            throw new InvalidDataException("Expected a fresh direct child of .artifacts.");
        token.ThrowIfCancellationRequested();
        ContentFixture.RequirePlainDirectories(parent);
        var stage = Path.Combine(parent, ".pending-profile-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stage);
        try
        {
            write(stage);
            token.ThrowIfCancellationRequested();
            Directory.Move(stage, output);
            return output;
        }
        finally
        {
            if (Directory.Exists(stage)) Directory.Delete(stage, true);
        }
    }

    public static byte[] CreateLock(string engine, string profile, string plan, string? source = null,
        string? descriptor = null, CancellationToken token = default) =>
        Build(engine, profile, Input(plan, token), source, descriptor, token).Bytes;

    public static ContentCatalog Load(string engine, string profile, string plan, string lockFile,
        string? source = null, string? descriptor = null, CancellationToken token = default)
    {
        return ResolveSelection(engine, new(profile, plan, lockFile, source, descriptor), token).Catalog;
    }

    public sealed record Selection(string Profile, string Plan, string LockFile, string? Source, string? Descriptor);

    public sealed record Resolution(ContentCatalog Catalog, Plan Plan, string Revision, string LockSha256, PackManifest? Manifest)
    {
        public string Fingerprint(Node pack) => CatalogReadSnapshot.EntryDigest([pack.Id, Revision]);
    }

    internal static Resolution ResolveSelection(string engine, Selection selection, CancellationToken token)
    {
        var expected = Input(selection.LockFile, token);
        var input = Input(selection.Plan, token);
        var result = Build(engine, selection.Profile, input, selection.Source, selection.Descriptor, token);
        if (!expected.AsSpan().SequenceEqual(result.Bytes))
            throw new InvalidDataException("Content lock mismatch. Restore the selected inputs or review a new lock.");
        var hash = PackManifest.Hash(expected);
        var rows = new List<string> { "plan " + PackManifest.Hash(input), "lock " + hash };
        if (result.Pack is { } pack)
            foreach (var (name, bytes) in pack.Files)
                rows.Add(name + " " + PackManifest.Hash(bytes));
        result.Catalog.Profile = result.Plan.Profile;
        result.Catalog.SelectionDigest = hash;
        result.Catalog.SelectedPacks = result.Plan.Packs.Select(p => p.Id + "@" + p.Version).Order(StringComparer.Ordinal).ToArray();
        return new(result.Catalog, result.Plan, CatalogReadSnapshot.EntryDigest(rows), hash, result.Pack?.Manifest);
    }

    internal static (byte[] Bytes, ContentCatalog Catalog, ContentPacks.Candidate? Pack, Plan Plan) Build(string engine, string profile, byte[] input,
        string? source, string? descriptor, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var plan = JsonSerializer.Deserialize<Plan>(input, PackManifest.Options)
            ?? throw new InvalidDataException("Missing profile.");
        if (plan.Format != 1 || plan.Engine != "editorial-v1" || plan.Schema != 1 ||
            plan.Profile != profile || profile is not ("production" or "reference" or "development"))
            throw new InvalidDataException("Expected matching authored profile, format 1, editorial-v1 and schema 1.");
        var external = plan.Origin == "override";
        if (plan.Origin is not ("engine" or "override") || external && profile != "development" ||
            external != (source is not null) || external != (descriptor is not null) || external != (plan.DescriptorSha256 is not null))
            throw new InvalidDataException("Only a development override accepts a source, descriptor and digest together.");
        var ordered = Resolve(plan, token);
        if (profile == "production" && ordered.Length != 2)
            throw new InvalidDataException("Production accepts only the engine country pair.");
        engine = Path.GetFullPath(engine);
        var reads = new CatalogReadSnapshot(engine);
        var scope = new CatalogReadScope(engine, token) { Snapshot = reads };
        if (scope.FileExists(Path.Combine(engine, ContentFixture.MarkerFile)))
            throw new InvalidDataException("Fixture profiles require the isolated fixture runner.");
        var pack = external ? ContentPacks.Read(engine, source!, descriptor!, plan.DescriptorSha256, token, false, reads) : null;
        if (pack?.Manifest.Id == "collection.history" &&
            (plan.Root != pack.Manifest.Id || ordered[^1].Version != pack.Manifest.Version))
            throw new InvalidDataException("Combined history requires its matching collection root.");
        var catalog = pack?.Catalog ?? ContentCatalog.ValidateSelection(scope);
        if (catalog.Countries.Count != 2 || !catalog.Countries.Any(c => c.Id == "DK") || reads.Changed)
            throw new InvalidDataException("Expected stable DK and DE inputs.");
        var digest = reads.HistoricalRevision;
        // ddf454a, in Git LF, Git autocrlf and the retained mixed checkout respectively.
        // Changes to reviewed content require an independent review of these pins.
        if (profile == "production" && digest is not
            ("726d31bf6c1731da93c2a112bd3542babf275f7195750dde58aeffbaf3a81d3c" or
             "941d48a8d18b996b0aa8f15fbc67e2dccd497ca6c80886ddfce975726f5572f7" or
             "2c19dc89679eb6cefc7e57cda602f7066f6eb68e1ec6a68c0d0e2bdd018a5e0e"))
            throw new InvalidDataException("Production requires the pinned engine catalog.");
        var closure = new Dictionary<string, HashSet<string>>();
        foreach (var node in ordered)
        {
            var owners = new HashSet<string>();
            if (node.Owner is not null)
            {
                var version = pack is not null && (node.Owner == "DE" || pack.Manifest.Id == "collection.history")
                    ? pack.Manifest.Version : "1.0.0";
                if (node.Version != version) throw new InvalidDataException($"Expected {node.Id} {version}.");
                owners.Add(node.Owner);
            }
            foreach (var edge in node.Dependencies)
                if (closure.TryGetValue(edge.Id, out var inherited)) owners.UnionWith(inherited);
            foreach (var id in node.Incidents)
            {
                var incident = catalog.Incidents.SingleOrDefault(i => i.Id == id);
                if (incident is null || catalog.IncidentManifestOwner(incident) is not string owner || !owners.Contains(owner))
                    throw new InvalidDataException($"Unresolved incident {id} in {node.Id}.");
            }
            closure.Add(node.Id, owners);
        }
        var resolved = plan with { Packs = ordered };
        var bytes = JsonSerializer.SerializeToUtf8Bytes(new
        {
            format = 1, selection = resolved, catalogSha256 = digest,
            languages = new[] { "en-US", "da-DK" },
            provenance = profile == "production" ? "engine-baseline" : "local-worktree-unreviewed",
            revision = pack?.Manifest.Revision, inventorySha256 = pack?.Manifest.SelectionPin(),
            source = pack?.Manifest.Provenance, license = pack?.Manifest.License,
            releaseAuthorized = false
        }, PackManifest.Options);
        token.ThrowIfCancellationRequested();
        if (bytes.Length >= 32768) throw new InvalidDataException("Resolved lock exceeds 32 KiB.");
        return ([.. bytes, (byte)10], catalog, pack, resolved);
    }
}
