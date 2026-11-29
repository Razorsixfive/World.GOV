using System.Net.Http.Headers;
using System.Text.Json;
using World.GOV.Core.Government;
using World.GOV.Tooling;

namespace World.GOV.Cli;

internal static class GovernmentRemoteCommand
{
    public static async Task<int> RunAsync(ContentCatalog content, GovernmentCatalog catalog, string[] args)
    {
        var action = args.ElementAtOrDefault(2) ?? throw new ArgumentException("Expected remote pull|run|publish|forks|observe.");
        if (args.Contains("--dry-run", StringComparer.Ordinal))
            throw new ArgumentException("Remote commands do not accept --dry-run. Use government run/tick --dry-run with a local snapshot; no remote request was made.");
        if (action is not "pull" and not "run" and not "publish" and not "forks" and not "observe") throw new ArgumentException("Unknown remote operation.");
        string? Option(string key)
        {
            var index = Array.IndexOf(args, key);
            return index < 0 ? null : index + 1 < args.Length && !args[index + 1].StartsWith("--", StringComparison.Ordinal)
                ? args[index + 1] : throw new ArgumentException($"{key} requires a value.");
        }
        var write = args.Contains("--allow-write", StringComparer.Ordinal);
        if (args.Contains("--for-website", StringComparer.Ordinal) && !catalog.Configuration.WebsitePublication)
            throw new InvalidOperationException("Government website publication is disabled in reviewed configuration.");
        if (action is "run" or "publish" or "observe" && (!write || !catalog.Configuration.Enabled))
            throw new InvalidOperationException("Remote mutations require enabled government and --allow-write.");
        if (action == "observe" && !catalog.Configuration.RepositoryObservations) throw new InvalidOperationException("Repository observation is disabled.");
        var credential = Environment.GetEnvironmentVariable("GITHUB_TOKEN");
        if (string.IsNullOrWhiteSpace(credential)) throw new InvalidOperationException("GITHUB_TOKEN is required for remote government state access. Never put it in command arguments.");
        using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { BaseAddress = new Uri("https://api.github.com/"), Timeout = TimeSpan.FromSeconds(30) };
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", credential);
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        var client = new GitHubGovernmentClient(http, catalog, Path.Combine(content.RepositoryRoot, "schemas", "government-state-v1.schema.json"));
        var remote = await client.ReadStateAsync(cancellation.Token);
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
            state = await client.PublishAsync(state, DateTimeOffset.UtcNow, write, cancellation.Token);
            remote = await client.SaveStateAsync(remote, state, write, cancellation.Token);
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
        Console.WriteLine(JsonSerializer.Serialize(new { action, remoteRevision = remote.State.Revision, cases = state.Cases.Count,
            reports = state.Reports.Count, pendingPublications = state.Outbox.Count(x => x.Status == "Pending"), localSnapshot = path }, GovernmentCatalog.JsonOptions));
        return 0;
    }
}
