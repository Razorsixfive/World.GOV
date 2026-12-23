using System.Diagnostics;
using System.Text;

namespace World.GOV.Tooling;

internal static class PublicationGit
{
    internal delegate byte[] Reader(int limit, params string[] args);

    internal static (Reader Git, string Revision, string Head) Open(string repo, string Repository,
        string? Pin, CancellationToken token, string? candidate, bool workingTree = false)
    {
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
                throw new InvalidDataException("Publication Git output exceeds limit.");
            }
            process.WaitForExit();
            if (process.ExitCode != 0) throw new InvalidDataException($"Publication Git {args[0]} failed.");
            return buffer[..count];
        }
        if (candidate == null)
        {
            Git(1024, "init", "--bare", "--quiet");
            string[] depth = Pin == null ? ["--depth=1"] : [];
            var url = $"https://github.com/{Repository}.git";
            if (Repository == World.GOV.Core.ResearchInventory.Repository)
            {
                Git(1024, "remote", "add", "origin", url);
                Git(1024, ["fetch", "--quiet", "--no-tags", "--no-recurse-submodules", "--filter=blob:none",
                    .. depth, "origin", "refs/heads/main"]);
            }
            else Git(1024, ["fetch", "--quiet", "--no-tags", "--no-recurse-submodules", .. depth,
                url, "refs/heads/main"]);
        }
        if (workingTree && candidate == null) throw new InvalidDataException("A working-tree preview requires a local checkout.");
        var head = Encoding.ASCII.GetString(Git(64, "rev-parse", "--verify", candidate == null ? "FETCH_HEAD^{commit}" : "HEAD^{commit}")).Trim();
        var revision = Pin ?? head;
        Console.Error.WriteLine(candidate == null ? $"Source {Repository} main {head}, selected {revision}"
            : workingTree ? $"Local working-tree preview based on {head}" : $"Local validation only, candidate {head}");
        if (Pin != null)
        {
            if (Encoding.ASCII.GetString(Git(64, "rev-parse", "--verify", Pin + "^{commit}")).Trim() != Pin)
                throw new InvalidDataException("Recovery requires a commit object.");
            Git(64, "merge-base", "--is-ancestor", Pin, head);
        }
        return (Git, revision, head);
    }
}
