using System.Text.Json;

namespace World.GOV.Tooling;

/// <summary>Fixed, local synthetic calendar only. No external actions, files or state accepted by the CLI.</summary>
public static class ScheduleRehearsal
{
    public static ScheduleJournal[] Compare(string root, bool expanded, int seed, CancellationToken token = default)
    {
        ScheduleJournal Run(bool contextual)
        {
            var session = new ScheduleSession(root, expanded, seed, contextual);
            for (int day = 1; day <= 98; day++)
            {
                session.Tick(day, token);
                if (day != 31) continue;
                var snapshot = ScheduleCheckpoint.Encode(session.Journal);
                session = ScheduleCheckpoint.Restore(root, snapshot, GovernmentArchive.Hash(snapshot), token);
                session.Tick(day, token);
            }
            var journal = session.Journal;
            var bytes = ScheduleCheckpoint.Encode(journal);
            ScheduleCheckpoint.Restore(root, bytes, GovernmentArchive.Hash(bytes), token);
            var state = journal.State;
            var archive = GovernmentArchive.Pack(state, session.Catalog);
            var restored = GovernmentArchive.Unpack(archive.Index, k => archive.Files[k], session.Catalog,
                Path.Combine(root, "schemas", "government-state-v1.schema.json"));
            if (GovernmentArchive.Pack(restored, session.Catalog).Index != archive.Index)
                throw new InvalidDataException("Archive reconciliation failed.");
            GovernmentProjection.Create(session.Catalog, restored, PermitReview.Start.AddDays(98));
            return journal;
        }
        return [Run(false), Run(true)];
    }
}

internal static class ScheduleCheckpoint
{
    private static readonly JsonSerializerOptions Compact = new(GovernmentCatalog.JsonOptions)
    {
        WriteIndented = false, AllowDuplicateProperties = false, PropertyNameCaseInsensitive = false
    };
    private const int MaximumBytes = 8_000_000;
    internal static string Encode(ScheduleJournal journal) => JsonSerializer.Serialize(journal, Compact);

    internal static ScheduleSession Restore(string root, string bytes, string digest, CancellationToken token = default)
    {
        if (System.Text.Encoding.UTF8.GetByteCount(bytes) > MaximumBytes || GovernmentArchive.Hash(bytes) != digest)
            throw new InvalidDataException("Checkpoint integrity failure.");
        var journal = JsonSerializer.Deserialize<ScheduleJournal>(bytes, Compact);
        if (journal is not { Version: "schedule-v1", Days.Length: <= 98, Policy: "legacy" or "contextual-v1" }
            || journal.Days.Any(d => d?.Choices is null || d.Choices.Any(c => c is null)))
            throw new InvalidDataException("Invalid schedule checkpoint.");
        var session = new ScheduleSession(root, journal.Expanded, journal.Seed, journal.Policy == "contextual-v1");
        if (session.Journal.Inputs != journal.Inputs) throw new InvalidDataException("Registration changed.");
        foreach (var day in journal.Days) session.Tick(day.Day, token, day);
        if (Encode(session.Journal) != bytes) throw new InvalidDataException("Checkpoint does not match replay.");
        return session;
    }

    internal static string Save(string path, ScheduleSession session, string? expected, CancellationToken token = default)
    {
        var root = session.Catalog.RepositoryRoot;
        var bytes = Encode(session.Journal);
        var digest = GovernmentArchive.Hash(bytes);
        using var lease = new FileStream(path + ".lock", FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
        if (File.Exists(path))
        {
            if (expected is null || new FileInfo(path).Length > MaximumBytes) throw new InvalidDataException("Unexpected checkpoint.");
            var prior = Restore(root, File.ReadAllText(path), expected, token).Journal;
            var next = session.Journal;
            if (prior.Inputs != next.Inputs || prior.Policy != next.Policy || prior.Seed != next.Seed ||
                JsonSerializer.Serialize(prior.Days) != JsonSerializer.Serialize(next.Days.Take(prior.Days.Length)))
                throw new InvalidDataException("Cannot replace committed choices.");
        }
        else if (expected is not null) throw new InvalidDataException("Missing checkpoint.");
        var temp = path + ".pending-" + Guid.NewGuid().ToString("N");
        try
        {
            using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                stream.Write(System.Text.Encoding.UTF8.GetBytes(bytes));
                stream.Flush(true);
            }
            Restore(root, File.ReadAllText(temp), digest, token);
            token.ThrowIfCancellationRequested();
            File.Move(temp, path, expected is not null);
            return digest;
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
}
