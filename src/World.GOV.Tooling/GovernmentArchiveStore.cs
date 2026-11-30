using System.Text;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Portable backup/restore package. Objects precede atomic index replacement; stale objects are harmless.</summary>
public static class GovernmentArchiveStore
{
    public static GovernmentState Read(string directory, GovernmentCatalog catalog, string schemaPath) =>
        GovernmentArchive.Unpack(File.ReadAllText(Path.Combine(directory, "state.json")),
            path => File.ReadAllText(Path.Combine(directory, path)), catalog, schemaPath);

    public static void Write(string directory, GovernmentState state, GovernmentCatalog catalog, string schemaPath)
    {
        var package = GovernmentArchive.Pack(state, catalog);
        GovernmentArchive.Unpack(package.Index, p => package.Files[p], catalog, schemaPath);
        Directory.CreateDirectory(directory);
        using var lease = new FileStream(Path.Combine(directory, "archive.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        var index = Path.Combine(directory, "state.json");
        if (File.Exists(index))
        {
            var previous = Read(directory, catalog, schemaPath);
            if (previous.CanonicalRepository != state.CanonicalRepository || previous.Revision > state.Revision)
                throw new InvalidOperationException("Backup would replace a different or newer canonical snapshot.");
            if (File.ReadAllText(index) == package.Index) return;
            if (previous.Revision == state.Revision) throw new InvalidOperationException("Conflicting backup revision.");
        }
        foreach (var file in package.Files)
        {
            var path = Path.Combine(directory, file.Key);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            if (File.Exists(path))
            {
                if (File.ReadAllText(path) != file.Value) throw new InvalidDataException("Immutable archive object was changed.");
            }
            else WriteAtomically(path, file.Value);
        }
        WriteAtomically(index, package.Index);
    }

    private static void WriteAtomically(string path, string content)
    {
        var temporary = path + ".pending-" + Guid.NewGuid().ToString("N");
        try
        {
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            { stream.Write(Encoding.UTF8.GetBytes(content)); stream.Flush(flushToDisk: true); }
            File.Move(temporary, path, overwrite: true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
}
