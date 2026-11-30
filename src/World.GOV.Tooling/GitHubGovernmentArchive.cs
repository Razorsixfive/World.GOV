using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public sealed partial class GitHubGovernmentClient
{
    private string BranchPath => Uri.EscapeDataString(_catalog.Configuration.StateBranch).Replace("%2F", "/", StringComparison.OrdinalIgnoreCase);
    public async Task<bool> StateBranchExistsAsync(CancellationToken token = default)
    {
        try { await RequestJson(HttpMethod.Get, $"git/ref/heads/{BranchPath}", null, token); return true; }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound) { return false; }
    }
    private async Task<JsonElement> RequestJson(HttpMethod method, string path, object? body, CancellationToken token)
    {
        using var response = await SendAsync(method, $"repos/{_repository}/{path}", body, token);
        return await response.Content.ReadFromJsonAsync<JsonElement>(token);
    }
    private static string GitSha(JsonElement value)
    {
        var sha = value.GetProperty("sha").GetString()!;
        if (!Regex.IsMatch(sha, "^[a-f0-9]{40,64}$")) throw new InvalidDataException("Invalid Git object receipt.");
        return sha;
    }
    private async Task<string> ReadFile(string path, string reference, CancellationToken token)
    {
        var data = await RequestJson(HttpMethod.Get, $"contents/{path}?ref={Uri.EscapeDataString(reference)}", null, token);
        if (data.GetProperty("type").GetString() != "file" || data.GetProperty("encoding").GetString() != "base64") throw new InvalidDataException("Expected a regular archive file.");
        var encoded = data.GetProperty("content").GetString()!;
        if (encoded.Length > GovernmentArchive.MaximumFileBytes * 2) throw new InvalidDataException("Remote archive file exceeds its byte budget.");
        var bytes = Convert.FromBase64String(encoded);
        if (bytes.Length > GovernmentArchive.MaximumFileBytes) throw new InvalidDataException("Remote archive file exceeds its byte budget.");
        return Encoding.UTF8.GetString(bytes);
    }
    public async Task<RemoteGovernmentState> ReadStateAtRevisionAsync(string head, CancellationToken token = default)
    {
        if (!Regex.IsMatch(head, "^[a-f0-9]{40,64}$")) throw new ArgumentException("A complete canonical commit SHA is required.");
        return await ReadArchiveAsync(token, head);
    }
    private async Task<RemoteGovernmentState> ReadArchiveAsync(CancellationToken token, string? head = null)
    {
        if (head is null)
        {
            var reference = await RequestJson(HttpMethod.Get, $"git/ref/heads/{BranchPath}", null, token);
            head = GitSha(reference.GetProperty("object"));
        }
        var json = await ReadFile("state.json", head, token);
        var index = GovernmentArchive.ReadIndex(json, _catalog);
        var files = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var part in index.Parts) files.Add(part.Path, await ReadFile(part.Path, head, token));
        var state = GovernmentArchive.Unpack(json, p => files[p], _catalog, _schemaPath);
        RequireCanonical(state);
        return new(head, state, head, files.Keys.ToArray());
    }

    public void RequireCanonical(GovernmentState state)
    {
        if (state.CanonicalRepository != _repository || state.Cases.Any(x => x.Origin == "Seeded demonstration") ||
            state.Reports.Any(x => x.Origin == "Seeded demonstration"))
            throw new InvalidOperationException("Live commands require canonical state for this repository. Demonstrations cannot be promoted or published.");
    }

    private async Task<RemoteGovernmentState> SaveArchiveAsync(RemoteGovernmentState previous, GovernmentState state, CancellationToken token)
    {
        RequireCanonical(state);
        if (GovernmentArchive.Pack(previous.State, _catalog).Index == GovernmentArchive.Pack(state, _catalog).Index) return previous;
        var updated = state with { Revision = checked(previous.State.Revision + 1) };
        var package = GovernmentArchive.Pack(updated, _catalog);
        // Validate exactly what will be committed, including schema and every checksum.
        GovernmentArchive.Unpack(package.Index, p => package.Files[p], _catalog, _schemaPath);
        var commit = await RequestJson(HttpMethod.Get, $"git/commits/{previous.Head}", null, token);
        var tree = GitSha(commit.GetProperty("tree"));
        var entries = package.Files.Where(x => previous.Objects?.Contains(x.Key) != true)
            .Select(x => new { path = x.Key, mode = "100644", type = "blob", content = x.Value }).ToList();
        entries.Add(new { path = "state.json", mode = "100644", type = "blob", content = package.Index });
        var createdTree = await RequestJson(HttpMethod.Post, "git/trees", new { base_tree = tree, tree = entries }, token);
        var createdCommit = await RequestJson(HttpMethod.Post, "git/commits", new
        { message = "chore(government): checkpoint canonical state", tree = GitSha(createdTree), parents = new[] { previous.Head } }, token);
        var head = GitSha(createdCommit);
        // A sibling concurrent commit is not a fast-forward: GitHub rejects it. No force, merge or retry.
        await RequestJson(HttpMethod.Patch, $"git/refs/heads/{BranchPath}", new { sha = head, force = false }, token);
        return new(head, GovernmentArchive.Unpack(package.Index, p => package.Files[p], _catalog, _schemaPath), head, package.Files.Keys.ToArray());
    }

    public async Task<RemoteGovernmentState> InitializeAsync(DateTimeOffset at, bool explicitlyAuthorized, CancellationToken token = default)
    {
        if (!explicitlyAuthorized) throw new InvalidOperationException("Initialization requires explicit authorization.");
        try
        {
            var existing = await ReadStateAsync(token);
            RequireCanonical(existing.State);
            return existing; // Never reset, reseed, overwrite or repair an existing branch implicitly.
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound) { }
        try
        {
            await RequestJson(HttpMethod.Get, $"git/ref/heads/{BranchPath}", null, token);
            throw new InvalidOperationException("State branch exists without a readable complete snapshot. Restore it explicitly; initialization will not overwrite it.");
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound) { }
        var state = GovernmentInitialization.Create(_catalog, at);
        var package = GovernmentArchive.Pack(state, _catalog);
        GovernmentArchive.Unpack(package.Index, p => package.Files[p], _catalog, _schemaPath);
        var entries = package.Files.Select(x => new { path = x.Key, mode = "100644", type = "blob", content = x.Value }).ToList();
        entries.Add(new { path = "state.json", mode = "100644", type = "blob", content = package.Index });
        entries.Add(new { path = "README.md", mode = "100644", type = "blob", content = "# World.GOV canonical state\n\nData only. No executable workflows. Fictional administrative records; not demonstration data. Initialization does not activate operations. Do not force-push or edit archive objects. See docs/government-operations.md on the reviewed source branch.\n" });
        var tree = await RequestJson(HttpMethod.Post, "git/trees", new { tree = entries }, token);
        var commit = await RequestJson(HttpMethod.Post, "git/commits", new { message = "chore(government): initialize dormant canonical state", tree = GitSha(tree), parents = Array.Empty<string>() }, token);
        var head = GitSha(commit);
        await RequestJson(HttpMethod.Post, "git/refs", new { @ref = "refs/heads/" + _catalog.Configuration.StateBranch, sha = head }, token);
        return new(head, state, head, package.Files.Keys.ToArray());
    }

    public async Task<RemoteGovernmentState> MigrateAsync(RemoteGovernmentState previous, bool explicitlyAuthorized, CancellationToken token = default)
    {
        if (!explicitlyAuthorized) throw new InvalidOperationException("Migration requires explicit authorization.");
        RequireCanonical(previous.State);
        if (previous.Head is not null) return previous;
        var reference = await RequestJson(HttpMethod.Get, $"git/ref/heads/{BranchPath}", null, token);
        var head = GitSha(reference.GetProperty("object"));
        var pinned = await ReadFile("state.json", head, token);
        var state = new ContentSchema(_schemaPath).ReadJson<GovernmentState>(pinned, GovernmentCatalog.JsonOptions);
        RequireCanonical(state);
        if (JsonSerializer.Serialize(state, GovernmentCatalog.JsonOptions) != JsonSerializer.Serialize(previous.State, GovernmentCatalog.JsonOptions))
            throw new InvalidOperationException("State changed during migration; reload before retrying.");
        // Force a format checkpoint while preserving every domain record and the previous Git history.
        return await SaveArchiveAsync(new(head, new GovernmentState { CanonicalRepository = _repository, Revision = state.Revision }, head), state, token);
    }
}
