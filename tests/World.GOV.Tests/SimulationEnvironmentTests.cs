using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests
{
    private static SimulationSnapshot Finish(SimulationEnvironment env, SimulationEpisode episode, string scenario)
    {
        var view = env.Reset(episode);
        view = env.Step(view.AvailableActions.Single(a => a.Kind == "scenario" && a.Target == scenario));
        while (!view.AvailableActions.IsEmpty) view = env.Step(view.AvailableActions[0]);
        return env.Snapshot();
    }

    [Fact]
    public void SimulationDiscoversNewMinistryAndRejectsUnregisteredCode()
    {
        var original = SimulationEnvironment.Discover(_root);
        var directory = Directory.CreateDirectory(Path.Combine(_root, "government/agencies/MOTEST"));
        File.WriteAllText(Path.Combine(directory.FullName, "agency.json"), """
            {"schemaVersion":1,"id":"MOTEST","name":"Ministry of Testing","mandate":"Review fictional tests.",
             "motto":"Test twice.","parent":"EXECUTIVE","emblem":"registry","enabled":true,
             "operationsPerRun":1,"policies":["DK:GOV-002"],"subscriptions":[{"eventType":"case.registered",
             "operation":"documentation.request"}],"reportTemplate":"{decision}"}
            """);
        Change("government/scenarios/administrative-closure.json", j => j["cases"]![0]!["agency"] = "MOTEST");
        var env = SimulationEnvironment.Discover(_root);
        Assert.Contains(env.Capabilities.Agencies, a => a.Id == "MOTEST" && a.Policies.Contains("DK:GOV-002"));
        Assert.NotEqual(original.Capabilities.Identity.CapabilitySha256, env.Capabilities.Identity.CapabilitySha256);
        Assert.Throws<InvalidDataException>(() => env.Reset(new(original.Capabilities.Identity, 1, 2)));
        Change("government/agencies/MOTEST/agency.json", j => j["subscriptions"]![0]!["operation"] = "unknown.operation");
        Assert.Throws<InvalidOperationException>(() => SimulationEnvironment.Discover(_root));
        var result = Finish(env, new(env.Capabilities.Identity, 42, 4), "administrative-closure");
        Assert.Equal("MOTEST", Assert.Single(result.Trace).Agency);
        Assert.True(result.Observation.Terminated);
        Assert.False(File.Exists(Path.Combine(_root, "state.json")));
    }

    [Fact]
    public void SimulationRejectsStaleActionsMalformedReplayAndInvalidResetsAtomically()
    {
        var env = SimulationEnvironment.Discover(_root);
        var id = env.Capabilities.Identity;
        var episode = new SimulationEpisode(id, 0, 1);
        Assert.Throws<InvalidOperationException>(() => env.Snapshot());
        var start = env.Reset(episode);
        var action = start.AvailableActions.Single(a => a.Target == "administrative-closure");
        foreach (var bad in new[] { id with { ObservationVersion = 2 }, id with { ActionVersion = 2 },
            id with { EnvironmentVersion = 2 }, id with { LockSha256 = "wrong" }, id with { Profile = "other" } })
            Assert.Throws<InvalidDataException>(() => env.Reset(episode with { Identity = bad }));
        foreach (var limit in new[] { 0, SimulationEnvironment.MaxSteps + 1 })
            Assert.Throws<InvalidDataException>(() => env.Reset(episode with { StepLimit = limit }));
        Assert.Throws<InvalidDataException>(() => env.Step(action with { Kind = "unknown" }));
        Assert.Throws<InvalidDataException>(() => env.Step(action with { Target = "unknown" }));
        Assert.Throws<OperationCanceledException>(() => env.Step(action, new(true)));
        Assert.Same(start, env.Snapshot().Observation);
        var end = env.Step(action);
        Assert.True(end.Truncated);
        Assert.False(end.Terminated);
        Assert.Empty(end.AvailableActions);
        Assert.Throws<InvalidDataException>(() => env.Step(action));
        Assert.Throws<InvalidDataException>(() => env.Replay(episode, [action], start.StateSha256));
        Assert.Throws<InvalidDataException>(() => env.Replay(episode, [action, action], end.StateSha256));
        Assert.Throws<InvalidDataException>(() => env.Replay(episode, [.. Enumerable.Repeat(action, 257)], end.StateSha256));
        Assert.Same(end, env.Snapshot().Observation);
        Assert.NotEqual(start.Clock, env.Reset(episode with { Seed = 1 }).Clock);
        Assert.Throws<InvalidDataException>(() => env.Step(action));
        Assert.Equal(start.StateSha256, env.Reset(episode).StateSha256);
        Assert.Empty(env.Snapshot().Trace);
        Assert.Single(end.Cases);
    }

    [Fact]
    public async Task SimulationParallelReplayMatchesEngineAndResetsAcrossAllRegisteredScenarios()
    {
        var left = SimulationEnvironment.Discover(_root);
        var right = SimulationEnvironment.Discover(_root);
        var episode = new SimulationEpisode(left.Capabilities.Identity, 4202, 64);
        Assert.Equal(episode.Identity, right.Capabilities.Identity);
        Assert.Contains(left.Capabilities.Scenarios, s => s.Charters.Any(c => c.Laws.Length > 0 && c.Offices.Length > 0));
        Assert.Contains(left.Capabilities.Scenarios, s => !s.Projects.IsEmpty);
        var catalog = Catalog();
        var stopwatch = Stopwatch.StartNew();
        foreach (var scenario in left.Capabilities.Scenarios)
        {
            Assert.True(scenario.Supported);
            var results = await Task.WhenAll(Task.Run(() => Finish(left, episode, scenario.Id)),
                Task.Run(() => Finish(right, episode, scenario.Id)));
            var first = results[0];
            Assert.Equal(JsonSerializer.Serialize(first), JsonSerializer.Serialize(results[1]));
            Assert.Equal(first.Trace.Length, first.Observation.Step);
            var at = left.Reset(episode).Clock;
            var direct = new GovernmentEngine(catalog).Run(new(), scenario.Id, at, demonstration: true);
            Assert.Equal(direct.State.Audit[0].Id, first.Trace[0].Id);
            if (direct.State.Pending.Count == 0)
            {
                Assert.True(first.Observation.Terminated);
                Assert.Equal(direct.State.Audit.Select(d => d.Id), first.Trace.Select(d => d.Id));
                Assert.Equal(direct.State.Cases.Sum(c => c.Budget.ReportingBaseline), first.Observation.Cases.Sum(c => c.ReportingBaseline));
            }
            var replay = left.Replay(episode, first.Actions, first.Observation.StateSha256);
            Assert.Equal(JsonSerializer.Serialize(first), JsonSerializer.Serialize(replay));
            Assert.Empty(left.Snapshot().Trace);
            Assert.Same(results[1], right.Snapshot());
        }
        Assert.True(stopwatch.Elapsed < TimeSpan.FromMinutes(2));
    }

    [Fact]
    public void SimulationSchedulerUsesPrivateUtcKeysAndBlockedQueuesTruncate()
    {
        Change("government/government.json", j => j["interdepartmentalOperations"] = false);
        var env = SimulationEnvironment.Discover(_root);
        var episode = new SimulationEpisode(env.Capabilities.Identity, 17, 16);
        var start = env.Reset(episode);
        var catalog = Catalog();
        var schedules = start.AvailableActions.Where(a => a.Kind == "schedule").ToArray();
        Assert.NotEmpty(schedules);
        foreach (var schedule in schedules)
        {
            env.Reset(episode);
            var expected = GovernmentScheduler.Run(catalog, new(), start.Clock, preview: true, agency: schedule.Target);
            env.Step(schedule);
            Assert.Equal(expected.State.Audit[0].Id, Assert.Single(env.Snapshot().Trace).Id);
        }
        var result = Finish(env, episode, "administrative-closure");
        Assert.True(result.Observation.Truncated);
        Assert.Equal("blocked", result.Observation.Reason);
        Assert.NotEmpty(result.Observation.Pending);
    }

    [Fact]
    public void SimulationRegistryOrderDoesNotDependOnPathsAndVersionsFailClosed()
    {
        var original = SimulationEnvironment.Discover(_root);
        Directory.Move(Path.Combine(_root, "government/agencies/bpa"), Path.Combine(_root, "government/agencies/zzz"));
        var relocated = SimulationEnvironment.Discover(_root);
        Assert.Equal(JsonSerializer.Serialize(original.Capabilities), JsonSerializer.Serialize(relocated.Capabilities));
        Change("government/agencies/zzz/agency.json", j => j["schemaVersion"] = 2);
        Assert.Throws<InvalidOperationException>(() => SimulationEnvironment.Discover(_root));
    }

    [Fact]
    public void SimulationPinsLockedContentAndDetectsReferenceDrift()
    {
        var root = ContentCatalog.FindRepositoryRoot();
        // The recovery rehearsal pins one historical checkout. Bind this test to the
        // reviewed bytes in this checkout, then keep the lock fixed across discovery.
        var plan = Path.Combine(root, "docs/specifications/revision-6.4-production.json");
        var profile = new ContentProfiles.Selection("production", plan, Path.Combine(_root, "candidate.lock"), null, null);
        var bytes = ContentProfiles.CreateLock(root, profile.Profile, plan);
        File.WriteAllBytes(profile.LockFile, bytes);
        var locked = SimulationEnvironment.Discover(root, profile);
        Assert.Equal("production", locked.Capabilities.Identity.Profile);
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(bytes)), locked.Capabilities.Identity.LockSha256);
        Assert.Equal(2, locked.Capabilities.Packs.Length);
        File.AppendAllText(profile.LockFile, " ");
        Assert.Throws<InvalidDataException>(() => SimulationEnvironment.Discover(root, profile));

        var before = SimulationEnvironment.Discover(_root);
        File.AppendAllText(Path.Combine(_root, "countries/germany/country.json"), " ");
        var after = SimulationEnvironment.Discover(_root);
        Assert.NotEqual(before.Capabilities.Identity.ContentRevision, after.Capabilities.Identity.ContentRevision);
        Assert.Throws<InvalidDataException>(() => after.Reset(new(before.Capabilities.Identity, 0, 4)));
    }
}
