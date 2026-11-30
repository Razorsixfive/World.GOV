using System.Net.Http.Headers;
using System.Text.Json;
using World.GOV.Core.Government;
using World.GOV.Tooling;

namespace World.GOV.Cli;

internal static class GovernmentRemoteCommand
{
    public static async Task<int> RunAsync(ContentCatalog content, GovernmentCatalog catalog, string[] args)
    {
        var action = args.ElementAtOrDefault(2) ?? throw new ArgumentException("Expected remote initialize|migrate|pull|run|publish|forks|observe.");
        if (args.Contains("--dry-run", StringComparer.Ordinal))
            throw new ArgumentException("Remote commands do not accept --dry-run. Use government run/tick --dry-run with a local snapshot; no remote request was made.");
        if (action is not "initialize" and not "migrate" and not "pull" and not "run" and not "publish" and not "forks" and not "observe") throw new ArgumentException("Unknown remote operation.");
        string? Option(string key)
        {
            var index = Array.IndexOf(args, key);
            return index < 0 ? null : index + 1 < args.Length && !args[index + 1].StartsWith("--", StringComparison.Ordinal)
                ? args[index + 1] : throw new ArgumentException($"{key} requires a value.");
        }
        var write = args.Contains("--allow-write", StringComparer.Ordinal);
        if (action is "initialize" or "migrate" && !write) throw new InvalidOperationException("Initialization/migration requires --allow-write.");
        var forWebsite = args.Contains("--for-website", StringComparer.Ordinal);
        if (action is "run" or "publish" or "observe" or "forks" && (!write || !catalog.Configuration.Enabled))
            throw new InvalidOperationException("Remote mutations require enabled government and --allow-write.");
        if (action == "observe" && !catalog.Configuration.RepositoryObservations) throw new InvalidOperationException("Repository observation is disabled.");
        var credential = Environment.GetEnvironmentVariable("GITHUB_TOKEN");
        if (string.IsNullOrWhiteSpace(credential)) throw new InvalidOperationException("GITHUB_TOKEN is required for remote government state access. Never put it in command arguments.");
        using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { BaseAddress = new Uri("https://api.github.com/"), Timeout = TimeSpan.FromSeconds(30), MaxResponseContentBufferSize = 8_000_000 };
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", credential);
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        var client = new GitHubGovernmentClient(http, catalog, Path.Combine(content.RepositoryRoot, "schemas", "government-state-v1.schema.json"));
        RemoteGovernmentState remote;
        try
        {
            remote = action == "initialize" ? await client.InitializeAsync(DateTimeOffset.UtcNow, write, cancellation.Token) :
                Option("--revision") is { } pinned ? await client.ReadStateAtRevisionAsync(pinned, cancellation.Token) : await client.ReadStateAsync(cancellation.Token);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound && action == "pull" && forWebsite &&
            args.Contains("--allow-uninitialized", StringComparer.Ordinal) && !catalog.Configuration.Enabled && !catalog.Configuration.WebsitePublication &&
            Environment.GetEnvironmentVariable("GOVERNMENT_WEBSITE_PUBLICATION") != "true")
        {
            if (await client.StateBranchExistsAsync(cancellation.Token)) throw new InvalidOperationException("Canonical branch exists but its snapshot is incomplete. Refusing historical-only replacement.");
            if (Option("--state") is { } existing && File.Exists(existing)) throw new InvalidOperationException("Stale local government snapshot would contaminate publication.");
            Console.WriteLine("No canonical state is initialized. Historical-only publication is permitted."); return 0;
        }
        client.RequireCanonical(remote.State);
        if (forWebsite && (!catalog.Configuration.WebsitePublication ||
            (Environment.GetEnvironmentVariable("GITHUB_ACTIONS") == "true" &&
                (Environment.GetEnvironmentVariable("GOVERNMENT_WEBSITE_PUBLICATION") != "true" || Environment.GetEnvironmentVariable("GOVERNMENT_AUTOMATION_ENABLED") != "true"))))
            throw new InvalidOperationException("Canonical state exists but publication is paused. Refusing a website rebuild that would erase government records.");
        if (action == "migrate") remote = await client.MigrateAsync(remote, write, cancellation.Token);
        var state = remote.State;
        if (action == "run")
        {
            var at = DateTimeOffset.UtcNow;
            var result = GovernmentScheduler.Run(catalog, state, at, cancellationToken: cancellation.Token, includeBootstrap: true);
            remote = await client.SaveStateAsync(remote, result.State, write, cancellation.Token);
            state = remote.State;
        }
        else if (action == "publish")
        {
            state = await client.PublishAsync(state, DateTimeOffset.UtcNow, write, cancellation.Token,
                async checkpoint => remote = await client.SaveStateAsync(remote, checkpoint with { Revision = remote.State.Revision }, write, cancellation.Token));
            // Checkpoint callbacks advance the durable revision; returned domain records retain their input revision.
            remote = await client.SaveStateAsync(remote, state with { Revision = remote.State.Revision }, write, cancellation.Token);
            state = remote.State;
        }
        else if (action == "forks")
        {
            state = state with { Revolutions = [.. await client.ReadPublicForksAsync(cancellation.Token)], ForksObservedAt = DateTimeOffset.UtcNow };
            if (write) { remote = await client.SaveStateAsync(remote, state, true, cancellation.Token); state = remote.State; }
        }
        else if (action == "observe")
        {
            var at = DateTimeOffset.UtcNow;
            if ((state.NextObservationAt is null || at >= state.NextObservationAt) &&
                (state.LastObservationAt is not { } observed || at - observed >= TimeSpan.FromHours(24)))
            {
                var events = await client.ReadRepositoryEventsAsync(cancellation.Token);
                var result = GovernmentEventIntake.Run(catalog, state, events, at, cancellationToken: cancellation.Token);
                remote = await client.SaveStateAsync(remote, result.State with { NextObservationAt = at + client.ObservationPollInterval }, write, cancellation.Token);
                state = remote.State;
            }
        }
        var path = Option("--state");
        if (path is not null)
        {
            var localStore = new GovernmentStateStore(path, Path.Combine(content.RepositoryRoot, "schemas", "government-state-v1.schema.json"), catalog);
            var local = localStore.Load();
            localStore.Save(state, local.Revision, preserveRevision: true);
        }
        if (args.Contains("--workflow-output", StringComparer.Ordinal) && remote.Head is { } head)
        {
            var output = Environment.GetEnvironmentVariable("GITHUB_OUTPUT") ?? throw new InvalidOperationException("GITHUB_OUTPUT is unavailable.");
            File.AppendAllText(output, $"canonical_commit={head}\n");
        }
        Console.WriteLine(JsonSerializer.Serialize(new { action, remoteRevision = remote.State.Revision, cases = state.Cases.Count,
            reports = state.Reports.Count, pendingPublications = state.Outbox.Count(x => x.Status == "Pending"), localSnapshot = path }, GovernmentCatalog.JsonOptions));
        return 0;
    }
}
