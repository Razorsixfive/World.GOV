using System.Text.Json;
using System.Text.Json.Nodes;

namespace World.GOV.Tooling;

/// <summary>Explicit, offline migration of a locked development override. Never changes the selected slot.</summary>
public static class ContentMigrations
{
    public sealed record Step(string Id, int From, int To);
    public static IReadOnlyList<Step> Steps { get; } = Array.AsReadOnly<Step>([new("explicit-record-schemas", 1, 2)]);

    public sealed record Report(string Operation, string Pack, string Version, string BackupSha256,
        string InventorySha256, string BeforeDescriptorSha256, string AfterDescriptorSha256,
        string BeforePlanSha256, string AfterPlanSha256, string OriginalLockSha256,
        Step[] MigrationSteps, string[] ChangedFiles, string[] Unresolved);

    public static Report Run(string engine, string source, string descriptor, string plan, string lockFile,
        string? store = null, string? backupSha256 = null, bool restore = false, CancellationToken token = default)
    {
        var original = ContentProfiles.Input(plan, token);
        var locked = ContentProfiles.Input(lockFile, token);
        var result = ContentProfiles.Build(engine, "development", original, source, descriptor, token);
        if (!locked.AsSpan().SequenceEqual(result.Bytes))
            throw new InvalidDataException("Stale development lock. Recover the reviewed inputs before migrating.");
        var pack = result.Pack!;
        var manifest = pack.Manifest;
        var digest = Identity(pack, original, locked);
        if (store is null && (restore || backupSha256 is not null) || store is not null && backupSha256 != digest)
            throw new InvalidDataException("Use a fresh store and the reviewed dry-run backup SHA-256.");

        var next = pack.Bytes;
        var proposed = original;
        Step[] steps = [];
        string[] changes = [];
        if (!restore && manifest.Format != 2)
        {
            var step = Steps.SingleOrDefault(s => s.From == manifest.Format && s.To == 2)
                ?? throw new InvalidDataException("No reviewed path to format 2. Retain the working version.");
            steps = [step];
            next = JsonSerializer.SerializeToUtf8Bytes(manifest with
            {
                Format = step.To, RecordSchemas = PackManifest.Supported
            }, PackManifest.Options);
            PackManifest.Read(next).Verify(pack.Files);
            proposed = Repin(original, PackManifest.Hash(next));
            if (next.Length > 16384 || proposed.Length > 32768)
                throw new InvalidDataException("Migrated descriptor or plan exceeds the reader limit. Retain the original.");
            changes = ["pack.json", "plan.json"];
        }
        var report = new Report(restore ? "restore" : store is null ? "dry-run" : "apply", manifest.Id,
            manifest.Version, digest, manifest.SelectionPin(), PackManifest.Hash(pack.Bytes), PackManifest.Hash(next),
            PackManifest.Hash(original), PackManifest.Hash(proposed), PackManifest.Hash(locked), steps, changes, []);
        token.ThrowIfCancellationRequested();
        if (store is null || !restore && changes.Length == 0) return report;

        var target = Path.TrimEndingDirectorySeparator(Path.GetFullPath(store));
        foreach (var input in new[] { source, descriptor, plan, lockFile })
            if (EditorialSelection.Contains(target, Path.GetFullPath(input)) ||
                EditorialSelection.Contains(Path.TrimEndingDirectorySeparator(Path.GetFullPath(input)), target))
                throw new InvalidDataException("Keep migration storage separate from all inputs.");

        using var guard = ContentPacks.Enter(engine, target, token, out var root);
        if (Directory.EnumerateFileSystemEntries(root).Any(p => Path.GetFileName(p) != "pack.lock"))
            throw new InvalidDataException("Occupied or interrupted migration. Preserve the backup and retry in a fresh store.");

        Publish(restore ? "restored" : "backup", pack.Bytes, original, locked);
        if (!restore) Publish("view", next, proposed, null);
        return report;

        void Publish(string name, byte[] metadata, byte[] selection, byte[]? retainedLock)
        {
            var stage = Path.Combine(root, "pending-" + Guid.NewGuid().ToString("N"));
            var written = new Dictionary<string, byte[]>(StringComparer.Ordinal);
            Directory.CreateDirectory(stage);
            try
            {
                Write("pack.json", metadata);
                Write("plan.json", selection);
                if (retainedLock is not null) Write("content.lock.json", retainedLock);
                foreach (var (key, bytes) in pack.Files) Write(Path.Combine("data", key), bytes);

                var readPlan = ContentProfiles.Input(Path.Combine(stage, "plan.json"), token);
                var check = ContentProfiles.Build(engine, "development", readPlan, Path.Combine(stage, "data"),
                    Path.Combine(stage, "pack.json"), token);
                var expected = retainedLock ?? Repin(locked, report.AfterDescriptorSha256);
                if (!check.Bytes.AsSpan().SequenceEqual(expected))
                    throw new InvalidDataException($"Failed {name} lock check. Preserve original inputs and retry.");

                // Catalog validation can outlive its input snapshot. Recheck the staged tree at the rename boundary.
                VerifyStage(stage, written, token);
                token.ThrowIfCancellationRequested();
                Directory.Move(stage, Path.Combine(root, name));
            }
            finally
            {
                if (Directory.Exists(stage)) Directory.Delete(stage, true);
            }

            void Write(string key, byte[] bytes)
            {
                token.ThrowIfCancellationRequested();
                var path = Path.GetFullPath(key, stage);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                output.Write(bytes);
                output.Flush(true);
                written.Add(path, bytes);
            }
        }
    }

    private static void VerifyStage(string stage, Dictionary<string, byte[]> written, CancellationToken token)
    {
        var scope = new CatalogReadScope(stage, token);
        var folders = new HashSet<string>(StringComparer.Ordinal);
        foreach (var file in written.Keys)
            for (var parent = Path.GetDirectoryName(file)!; parent != stage; parent = Path.GetDirectoryName(parent)!)
                folders.Add(parent);

        Visit(stage);
        if (written.Count != 0 || folders.Count != 0)
            throw new InvalidDataException("Missing staged inputs. Preserve the originals and retry.");

        void Visit(string directory)
        {
            foreach (var path in Directory.EnumerateFileSystemEntries(directory))
            {
                token.ThrowIfCancellationRequested();
                if (folders.Remove(path) && scope.DirectoryExists(path))
                {
                    Visit(path);
                    continue;
                }
                if (!written.Remove(path, out var bytes) || !scope.FileExists(path))
                    throw new InvalidDataException("Unexpected staged input. Preserve the originals and retry.");
                EditorialSelection.RequireSingleFile(path);
                if (new FileInfo(path).Length != bytes.Length || !scope.ReadBytes(path).AsSpan().SequenceEqual(bytes))
                    throw new InvalidDataException($"Staged bytes changed at {Path.GetRelativePath(stage, path)}. Retry in a fresh store.");
            }
        }
    }

    private static byte[] Repin(byte[] input, string pin)
    {
        var json = JsonNode.Parse(input)!.AsObject();
        var locked = json["selection"] is not null;
        (locked ? json["selection"]! : json)["descriptorSha256"] = pin;
        var bytes = JsonSerializer.SerializeToUtf8Bytes(json, PackManifest.Options);
        return locked ? [.. bytes, (byte)10] : bytes;
    }

    private static string Identity(ContentPacks.Candidate pack, byte[] plan, byte[] locked)
    {
        var files = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["pack.json"] = PackManifest.Hash(pack.Bytes),
            ["plan.json"] = PackManifest.Hash(plan),
            ["content.lock.json"] = PackManifest.Hash(locked)
        };
        foreach (var (key, bytes) in pack.Files) files.Add("data/" + key, PackManifest.Hash(bytes));
        return PackManifest.Hash(JsonSerializer.SerializeToUtf8Bytes(files));
    }
}
