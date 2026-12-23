using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using World.GOV.Core;

namespace World.GOV.Tooling;

internal sealed record TrustedEditorial(string Repository, string Branch, string? Pin)
{
    internal const string Allowed = "Razorsixfive/World.GOV.Content";

    internal void Check()
    {
        if (Repository != Allowed || Branch != "main" ||
            Pin != null && !Regex.IsMatch(Pin, @"\A[a-f0-9]{40}\z"))
            throw new InvalidDataException("Invalid trusted editorial repository, branch or recovery commit.");
    }

    // Only the production caller can select the fixed upstream. CI can validate a local Git tree separately.
    internal (ContentCatalog Catalog, ReviewedPack Pack) Resolve(string engine, CancellationToken token, string? candidate = null, string? save = null, bool workingTree = false)
    {
        Check();
        var work = Directory.CreateTempSubdirectory("wg-trusted-");
        try
        {
            var repo = candidate ?? work.FullName;
            byte[] Git(int limit, params string[] args)
            {
                var info = new ProcessStartInfo("git") { WorkingDirectory = repo, RedirectStandardOutput = true, UseShellExecute = false };
                info.Environment["GIT_TERMINAL_PROMPT"] = "0";
                info.Environment["GIT_NO_REPLACE_OBJECTS"] = "1";
                foreach (var arg in args) info.ArgumentList.Add(arg);
                using var process = Process.Start(info)!;
                using var stop = token.Register(() => { if (!process.HasExited) process.Kill(true); });
                var buffer = new byte[limit + 1];
                var count = process.StandardOutput.BaseStream.ReadAtLeast(buffer, buffer.Length, false);
                if (count > limit)
                {
                    if (!process.HasExited) process.Kill(true);
                    throw new InvalidDataException("Editorial Git output exceeds limit.");
                }
                process.WaitForExit();
                if (process.ExitCode != 0) throw new InvalidDataException($"Editorial Git {args[0]} failed.");
                return buffer[..count];
            }
            if (candidate == null)
            {
                Git(1024, "init", "--bare", "--quiet");
                string[] depth = Pin == null ? ["--depth=1"] : [];
                Git(1024, ["fetch", "--quiet", "--no-tags", "--no-recurse-submodules", .. depth,
                    $"https://github.com/{Repository}.git", "refs/heads/main"]);
            }
            if (workingTree && candidate == null) throw new InvalidDataException("A working-tree preview requires a local Content checkout.");
            var head = Encoding.ASCII.GetString(Git(64, "rev-parse", "--verify", candidate == null ? "FETCH_HEAD^{commit}" : "HEAD^{commit}")).Trim();
            var revision = Pin ?? head;
            Console.Error.WriteLine(candidate == null ? $"Editorial {Repository} main {head}, selected {revision}"
                : workingTree ? $"Local working-tree preview based on {head}" : $"Local validation only, candidate {head}");
            if (Pin != null)
            {
                if (Encoding.ASCII.GetString(Git(64, "rev-parse", "--verify", Pin + "^{commit}")).Trim() != Pin)
                    throw new InvalidDataException("Recovery requires a commit object.");
                Git(64, "merge-base", "--is-ancestor", Pin, head);
            }
            var source = Directory.CreateDirectory(Path.Combine(work.FullName, "data")).FullName;
            var files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var tree = workingTree ? null : Encoding.ASCII.GetString(Git(32768, "ls-tree", "-rzl", revision));
            var total = 0;
            var license = false;
            IEnumerable<string> WorkingFiles()
            {
                var pending = new Stack<string>();
                pending.Push(repo);
                while (pending.TryPop(out var directory))
                {
                    foreach (var child in Directory.EnumerateDirectories(directory))
                    {
                        if (Path.GetFileName(child).Equals(".git", StringComparison.OrdinalIgnoreCase)) continue;
                        if ((File.GetAttributes(child) & FileAttributes.ReparsePoint) != 0)
                            throw new InvalidDataException("Working-tree editorial directories must not be links.");
                        pending.Push(child);
                    }
                    foreach (var file in Directory.EnumerateFiles(directory))
                        yield return Path.GetRelativePath(repo, file).Replace(Path.DirectorySeparatorChar, '/');
                }
            }
            var rows = (workingTree ? WorkingFiles() : tree!.Split('\0', StringSplitOptions.RemoveEmptyEntries))
                .Order(StringComparer.Ordinal);
            foreach (var row in rows)
            {
                Match match = workingTree ? Match.Empty : Regex.Match(row, @"\A100644 blob ([a-f0-9]{40}) +([0-9]+)\t([a-zA-Z0-9_./-]+)\z");
                if (!workingTree && !match.Success) throw new InvalidDataException("Expected regular editorial files.");
                var path = workingTree ? row : match.Groups[3].Value;
                var localPath = Path.Combine(repo, path.Replace('/', Path.DirectorySeparatorChar));
                if (workingTree && (File.GetAttributes(localPath) & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidDataException("Working-tree editorial files must not be links.");
                if (IsGuidance(path)) continue;
                if (path != "LICENSE" && path != "VERSION" &&
                    !Regex.IsMatch(path, @"\Acountries/(denmark|germany)/((incidents|standards)/)?[A-Za-z0-9_-]+\.(json|md)\z"))
                    throw new InvalidDataException($"Unexpected editorial path {path}.");
                if (Regex.IsMatch(Path.GetFileNameWithoutExtension(path), @"\A(CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])\z",
                        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
                    throw new InvalidDataException("Reserved editorial filename.");
                var bytes = workingTree ? File.ReadAllBytes(localPath) : [];
                var size = workingTree ? bytes.Length : int.Parse(match.Groups[2].Value);
                if (size is <= 0 or > 262144 || (total += size) > 2097152 || files.Count >= 120)
                    throw new InvalidDataException("Editorial inventory exceeds limits.");
                if (!workingTree) bytes = Git(size, "cat-file", "blob", match.Groups[1].Value);
                var hash = PackManifest.Hash(bytes);
                if (path == "LICENSE")
                {
                    if (workingTree)
                        hash = PackManifest.Hash(Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(bytes).Replace("\r\n", "\n", StringComparison.Ordinal)));
                    license = hash == "2babd5683442d3532de8e0afb8a4e635c7c76c5c7fbcc3e9921a1af2c9ae1cbd";
                    continue;
                }
                if (!files.TryAdd(path, hash)) throw new InvalidDataException("Duplicate editorial path.");
                var target = Path.Combine(source, path);
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.WriteAllBytes(target, bytes);
            }
            if (!license) throw new InvalidDataException("Missing or unsupported Content license and attribution.");
            var result = Build(engine, source, work.FullName, files, workingTree ? "local" : revision, head, token);
            if (save != null)
            {
                var persistentSource = Directory.CreateTempSubdirectory("wg-content-preview-");
                try
                {
                    foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
                    {
                        var relative = Path.GetRelativePath(source, file);
                        var target = Path.Combine(persistentSource.FullName, relative);
                        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                        File.Copy(file, target);
                    }
                ContentProfiles.StagePreview(result.Catalog, Path.Combine(".artifacts", save), token, stage =>
                {
                    foreach (var name in new[] { "pack.json", "plan.json", "content.lock" })
                        File.Copy(Path.Combine(work.FullName, name), Path.Combine(stage, name));
                    File.WriteAllText(Path.Combine(stage, "source-path.txt"), persistentSource.FullName, new UTF8Encoding(false));
                });
                }
                catch
                {
                    persistentSource.Delete(true);
                    throw;
                }
            }
            return result;
        }
        finally
        {
            if (OperatingSystem.IsWindows())
                foreach (var file in work.EnumerateFiles("*", SearchOption.AllDirectories))
                    file.IsReadOnly = false;
            work.Delete(true);
        }
    }

    internal static bool IsGuidance(string path) =>
        path is ".github/workflows/verify.yml" or "README.md" or "AGENTS.md" or "CONTRIBUTING.md" or
            "SECURITY.md" or ".gitignore" or ".gitattributes" ||
        Regex.IsMatch(path, @"\A(?:docs/|research/[0-9]{4}-[0-9]{2}-[0-9]{2}-)[A-Za-z0-9][A-Za-z0-9_-]*\.md\z");

    internal (ContentCatalog Catalog, ReviewedPack Pack) Build(string engine, string source, string work,
        Dictionary<string, string> files, string revision, string head, CancellationToken token)
    {
        var version = File.ReadAllText(Path.Combine(source, "VERSION")).Trim();
        if (!ReviewedPack.IsCombinedEditorialVersion(version)) throw new InvalidDataException("Expected editorial 2.0.x.");
        var pack = new PackManifest(2, "collection.history", version, "editorial-v1", 1, "DK+DE",
            ["country", "sources", "history", "postmortems", "incidents", "standards", "satire", "developer"],
            ["en-US", "da-DK"], [], $"{Repository}@{revision}", "MIT, 2026 World.GOV contributors. Third-party sources excluded.",
            "local", null, files.OrderBy(p => p.Key, StringComparer.Ordinal).ToDictionary()) { RecordSchemas = PackManifest.Independent };
        string Write(string name, byte[] bytes)
        {
            var path = Path.Combine(work, name);
            File.WriteAllBytes(path, bytes);
            return path;
        }
        var descriptor = JsonSerializer.SerializeToUtf8Bytes(pack, PackManifest.Options);
        var file = Write("pack.json", descriptor);
        ContentProfiles.Node Country(string slug, string id) => new("worldgov." + id.ToLowerInvariant(), version, id,
            pack.Files.Keys.Where(k => k.StartsWith($"countries/{slug}/incidents/", StringComparison.Ordinal))
                .Select(k => Path.GetFileNameWithoutExtension(k)).ToArray(), []);
        var plan = new ContentProfiles.Plan(1, "development", pack.Engine, 1, "override", PackManifest.Hash(descriptor), pack.Id,
            [Country("denmark", "DK"), Country("germany", "DE"), new(pack.Id, version, null, [],
                [new("worldgov.dk", version, false), new("worldgov.de", version, false)])]);
        var planFile = Write("plan.json", JsonSerializer.SerializeToUtf8Bytes(plan, PackManifest.Options));
        var locked = ContentProfiles.CreateLock(engine, plan.Profile, planFile, source, file, token);
        var catalog = ContentProfiles.Load(engine, plan.Profile, planFile, Write("content.lock", locked), source, file, token);
        return (catalog, new(Repository, revision, version, pack.SelectionPin(), null)
            { Discovery = Pin == null ? "main" : "pinned", Observed = head, LockSha256 = PackManifest.Hash(locked) });
    }
}
