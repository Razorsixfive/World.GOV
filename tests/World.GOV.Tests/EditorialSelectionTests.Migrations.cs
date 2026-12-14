using System.Text.Json;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class EditorialSelectionTests
{
    private readonly string _migration = Directory.CreateTempSubdirectory("worldgov-packs-").FullName;

    private ContentMigrations.Report Preview()
    {
        File.WriteAllBytes(LockPath, Resolve(Plan()));
        return ContentMigrations.Run(_engine, _root, Descriptor, PlanPath, LockPath);
    }

    private ContentMigrations.Report Apply(string digest, CancellationToken token = default) =>
        ContentMigrations.Run(_engine, _root, Descriptor, PlanPath, LockPath, _migration, digest, token: token);

    [Fact]
    public void UpgradeAndRecoveryKeepAllOriginalBytesAndRequireIndependentLockReview()
    {
        var inventory = Pin();
        File.WriteAllText(FileAt("LICENSE"), "review only");
        var preview = Preview();
        Assert.Empty(Directory.GetFileSystemEntries(_migration));
        Assert.Equal(inventory, preview.InventorySha256);
        Assert.NotEqual(preview.BeforeDescriptorSha256, preview.AfterDescriptorSha256);
        Assert.Equal(preview.AfterDescriptorSha256, Apply(preview.BackupSha256).AfterDescriptorSha256);
        var view = Path.Combine(_migration, "view");
        var source = Path.Combine(view, "data");
        var plan = Path.Combine(view, "plan.json");
        var descriptor = Path.Combine(view, "pack.json");
        Assert.False(File.Exists(Path.Combine(view, "content.lock.json")));
        Assert.Equal(2, ContentPacks.Inspect(_engine, source, descriptor, preview.AfterDescriptorSha256).Manifest!.Format);
        Assert.Throws<InvalidDataException>(() => ContentProfiles.Load(_engine, "development", plan, LockPath, source, descriptor));
        var proposed = Path.Combine(_store, "proposed.lock");
        File.WriteAllBytes(proposed, ContentProfiles.CreateLock(_engine, "development", plan, source, descriptor));
        Assert.Empty(ContentMigrations.Run(_engine, source, descriptor, plan, proposed).ChangedFiles);
        Assert.Throws<InvalidDataException>(() => Apply(preview.BackupSha256));

        var backup = Path.Combine(_migration, "backup");
        var recovery = Directory.CreateTempSubdirectory("worldgov-packs-").FullName;
        try
        {
            void Restore() => ContentMigrations.Run(_engine, Path.Combine(backup, "data"), Path.Combine(backup, "pack.json"),
                Path.Combine(backup, "plan.json"), Path.Combine(backup, "content.lock.json"), recovery, preview.BackupSha256, true);
            File.Delete(descriptor);
            Restore();
            var restored = Path.Combine(recovery, "restored");
            foreach (var file in Directory.EnumerateFiles(_root, "*", SearchOption.AllDirectories))
                foreach (var copy in new[] { view, backup, restored })
                    Assert.Equal(File.ReadAllBytes(file), File.ReadAllBytes(Path.Combine(copy, "data", Path.GetRelativePath(_root, file))));
            foreach (var (file, name) in new[] { (Descriptor, "pack.json"), (PlanPath, "plan.json"), (LockPath, "content.lock.json") })
                Assert.Equal(File.ReadAllBytes(file), File.ReadAllBytes(Path.Combine(restored, name)));
            File.AppendAllText(Path.Combine(backup, "data", "LICENSE"), "changed");
            Assert.Throws<InvalidDataException>(Restore);
        }
        finally { Directory.Delete(recovery, true); }
    }

    [Fact]
    public void MigrationRejectsStaleBytesAndCancellationBeforeWriting()
    {
        var preview = Preview();
        Assert.Throws<OperationCanceledException>(() => Apply(preview.BackupSha256, new CancellationToken(true)));
        Assert.Throws<InvalidDataException>(() => Apply("stale"));
        File.AppendAllText(PlanPath, " ");
        Assert.Throws<InvalidDataException>(() => Apply(preview.BackupSha256));
        File.AppendAllText(LockPath, " ");
        Assert.Throws<InvalidDataException>(() => Apply(preview.BackupSha256));
        Assert.Empty(Directory.GetFileSystemEntries(_migration));
        Assert.Equal(preview.InventorySha256, Pin());
    }

    [Fact]
    public void InterruptedAndBusyStoresCannotBeReused()
    {
        var preview = Preview();
        using (File.Open(Path.Combine(_migration, "pack.lock"), FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
            Assert.ThrowsAny<IOException>(() => Apply(preview.BackupSha256));
        var interrupted = Directory.CreateDirectory(Path.Combine(_migration, "pending-interrupted"));
        Assert.Throws<InvalidDataException>(() => Apply(preview.BackupSha256));
        Assert.True(interrupted.Exists);
        Assert.Equal(preview.InventorySha256, Pin());
    }

    [Theory]
    [InlineData(3, 1)]
    [InlineData(2, 0)]
    [InlineData(1, 1)]
    public void UnknownOrAmbiguousSchemaPathsFailClosed(int format, int incident)
    {
        var plan = Plan();
        plan["descriptorSha256"] = Describe(pack =>
        {
            pack["format"] = format;
            pack["recordSchemas"] = JsonSerializer.SerializeToNode(new
            {
                country = 1, sourceRegistry = 1, historicalPeriods = 1, historicalPostmortems = 1, incident
            });
        });
        Assert.Throws<InvalidDataException>(() => Resolve(plan));
    }
}
