using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests
{
    [Fact]
    public async Task ScheduleShadowsDrainWithoutChangingRestoredSevenOfficeReceipts()
    {
        EnablePublication();
        var catalog = Catalog();
        var prior = new GovernmentEngine(catalog).Run(new(), "administrative-closure", Epoch.AddDays(-2), true).State;
        prior = await Client(new GitHubStub()).PublishAsync(prior, Epoch.AddDays(-1), true);
        var archive = GovernmentArchive.Pack(prior, catalog);
        var original = JsonSerializer.Serialize(archive);
        var schema = Path.Combine(_root, "schemas", "government-state-v1.schema.json");
        var store = Store(Path.Combine(_root, "prior.json"));
        store.Save(GovernmentArchive.Unpack(archive.Index, key => archive.Files[key], catalog, schema), 0, true);
        var receipts = prior.Outbox.Where(o => o.Status == "Published").ToArray();
        Assert.Equal(12, receipts.Length);

        foreach (bool expanded in new[] { false, true })
        {
            ScheduleJournal? baseline = null;
            foreach (bool contextual in new[] { false, true })
            {
                var shadow = new ScheduleSession(_root, expanded, 101, contextual);
                for (int day = 1; day <= 32; day++) shadow.Tick(day);
                var path = Path.Combine(_root, $"shadow-{expanded}-{contextual}.json");
                var digest = ScheduleCheckpoint.Save(path, shadow, null);
                var pending = shadow.Journal.State.Pending;
                Assert.Equal(Enumerable.Repeat("BPA", expanded ? 2 : 1), pending.Select(p => p.Recipient));
                var deferred = shadow.Journal.Days.SelectMany(d => d.Arrivals).Select(a => a.Id)
                    .Except(shadow.Journal.State.Cases.Select(c => c.Id)).ToArray();
                Assert.Equal(11, deferred.Length);

                var resumed = ScheduleCheckpoint.Restore(_root, File.ReadAllText(path), digest);
                resumed.Tick(32);
                Assert.Equal(digest, GovernmentArchive.Hash(ScheduleCheckpoint.Encode(resumed.Journal)));
                for (int day = 33; day <= 98; day++) resumed.Tick(day);
                var final = resumed.Journal;
                Assert.Empty(final.State.Pending);
                Assert.Equal(0, final.Days.Last().Deferred);
                Assert.All(deferred, id => Assert.Single(final.State.Cases, c => c.Id == id));
                Assert.All(pending, p => Assert.Single(final.State.Audit, a => a.Id == p.Id));
                Assert.All(final.State.Reports, r => Assert.Single(final.State.Outbox,
                    o => o.ReportId == r.Id && o.Body.Contains($"<!-- worldgov:{r.Id} -->")));
                if (baseline is not null)
                {
                    Assert.Equal(baseline.State.Reports.Select(r => r.Id), final.State.Reports.Select(r => r.Id));
                    Assert.Equal(baseline.State.Cases.Select(c => (c.Id, c.ProblemSolved)),
                        final.State.Cases.Select(c => (c.Id, c.ProblemSolved)));
                    Assert.NotEqual(baseline.State.Reports.Select(r => r.Body), final.State.Reports.Select(r => r.Body));
                }
                baseline = final;
            }
        }

        var normal = GovernmentScheduler.Run(catalog, store.Load(), Epoch.AddDays(98), true);
        Assert.Equal(11, catalog.Agencies.Count);
        Assert.Equal(26, normal.Operations);
        Assert.All(receipts, receipt => Assert.Contains(receipt, normal.State.Outbox));
        Assert.Equal(original, JsonSerializer.Serialize(archive));
    }

    [Fact]
    public void SchedulePreservesDueKeysThroughRolloverAndRestart()
    {
        var session = new ScheduleSession(_root, true, 17, true);
        for (int day = 1; day <= 31; day++) session.Tick(day);
        var prior = session.Journal;
        var due = Assert.Single(prior.Days.Last().Arrivals);
        Assert.Equal(1, prior.Days.Last().Deferred);
        Assert.DoesNotContain(prior.State.Cases, c => c.Id == due.Id);
        var path = Path.Combine(_root, "schedule.json");
        var digest = ScheduleCheckpoint.Save(path, session, null);
        var bytes = File.ReadAllText(path);
        File.WriteAllText(path + ".pending-interrupted", "{");
        var recovered = ScheduleCheckpoint.Restore(_root, bytes, digest);
        recovered.Tick(31);
        Assert.Equal(bytes, ScheduleCheckpoint.Encode(recovered.Journal));
        recovered.Tick(32);
        Assert.Single(recovered.Journal.State.Cases, c => c.Id == due.Id);
        Assert.Equal(2, recovered.Journal.Days.Last().Choices.Length);
        Assert.Contains(recovered.Journal.Days.Last().Choices, c => c.Age == 1 && c.Owner == "DIA");
        var after = ScheduleCheckpoint.Save(path, recovered, digest);
        Assert.NotEqual(digest, after);
        Assert.Throws<InvalidDataException>(() => ScheduleCheckpoint.Save(path, session, digest));
        Assert.Throws<InvalidDataException>(() => ScheduleCheckpoint.Save(path, session, after));
        Assert.Equal(after, GovernmentArchive.Hash(File.ReadAllText(path)));
        var fresh = Path.Combine(_root, "restored.json");
        Assert.Equal(after, ScheduleCheckpoint.Save(fresh, recovered, null));
        for (int day = 33; day <= 98; day++) recovered.Tick(day);
        var final = recovered.Journal;
        Assert.Empty(final.State.Pending);
        Assert.Equal(0, final.Days.Last().Deferred);
        Assert.Equal(final.Days.SelectMany(d => d.Arrivals).Select(a => a.Id).Order(), final.State.Cases.Select(c => c.Id).Order());
        Assert.Equal(final.State.Reports.Select(r => r.Id), final.State.Outbox.Select(o => o.ReportId));
        Assert.Single(final.State.Audit, a => a.Operation == "access.renew");
        Assert.Single(final.State.Audit, a => a.Operation == "access.retire");
        Assert.Equal(5, final.State.Cases.Count(c => c.ProblemSolved));
        // The expanded repair test falls on the second DIA shutdown. It must still run.
        Assert.Equal("access.test", Assert.Single(final.Days[57].Choices).Operation);
        var original = new ScheduleSession(_root, false, 17, true);
        for (int day = 1; day <= 58; day++) original.Tick(day);
        Assert.Empty(original.Journal.Days[30].Choices);
        Assert.Empty(original.Journal.Days[57].Choices);
        Assert.Equal(1, original.Journal.Days[57].Deferred);
        Assert.Contains(final.Days, d => d.Choices is [{ Operation: "review.receipt" }]);
        Assert.Contains(final.Days.SelectMany(d => d.Choices), c => c.Reason == "counter-discrepancy");
        Assert.DoesNotContain(final.Days[32].Choices, c => c.Owner == "MFA");
        Assert.All(final.Days, d =>
        {
            Assert.InRange(d.Admitted, 0, 8);
            Assert.InRange(d.Choices.Length, 0, 32);
            Assert.InRange(d.Pending, 0, 64);
        });
    }

    [Fact]
    public void ScheduleRejectsDriftTamperingAndInvalidReplay()
    {
        var session = new ScheduleSession(_root, false, 17, true);
        session.Tick(1);
        Assert.Throws<ArgumentException>(() => session.Tick(3));
        Assert.Throws<OperationCanceledException>(() => session.Tick(2, new CancellationToken(true)));
        var bytes = ScheduleCheckpoint.Encode(session.Journal);
        void Restore(string text) => ScheduleCheckpoint.Restore(_root, text, GovernmentArchive.Hash(text));
        Assert.Throws<JsonException>(() => Restore(bytes.Insert(1, "\"version\":\"schedule-v1\",")));
        Assert.Throws<JsonException>(() => Restore(bytes.Insert(1, "\"rights\":true,")));
        Assert.Throws<InvalidDataException>(() => Restore(bytes.Replace("schedule-v1", "schedule-v9")));
        Assert.Throws<InvalidDataException>(() => ScheduleCheckpoint.Restore(_root, bytes, "stale"));
        var replay = JsonNode.Parse(bytes)!;
        replay["days"]![0]!["choices"]![0]!["operation"] = "funding.approve";
        Assert.Throws<InvalidDataException>(() => Restore(replay.ToJsonString()));
        session.Catalog.Agencies.Clear();
        Assert.Throws<InvalidDataException>(() => session.Tick(2));
        Assert.Equal(bytes, ScheduleCheckpoint.Encode(session.Journal));
        Assert.NotEqual(ScheduleSession.Tie("ab", "c"), ScheduleSession.Tie("a", "bc"));
    }

    [Fact]
    public void ScheduleSaturationRetainsUnfundedRequests()
    {
        Change("government/government.json", json =>
        {
            foreach (var key in new[] { "operationsPerRun", "reportsPerRun", "pendingMessages", "casesPerRun" })
                json["limits"]![key] = 1;
        });
        Change("government/agencies/mfa/agency.json", json =>
            json["schedules"]!.AsArray().Add(new JsonObject { ["cadence"] = "monthly", ["eventType"] = "funding.requested" }));
        foreach (bool contextual in new[] { false, true })
        {
            var session = new ScheduleSession(_root, false, 17, contextual);
            for (int day = 1; day <= 98; day++) session.Tick(day);
            var journal = session.Journal;
            Assert.Contains(journal.Days, d => d.Pending == 1 && d.Deferred > 0);
            Assert.All(journal.Days, d => Assert.InRange(d.Choices.Length, 0, 1));
            Assert.Equal(journal.Days.Sum(d => d.Arrivals.Length), journal.State.Cases.Count + journal.Days.Last().Deferred);
            Assert.Contains(journal.State.Cases, c => c.Funding.Any(f => f.Allocated == 0));
            Assert.Contains(journal.Days.SelectMany(d => d.Choices), c => c.Age >= 7);
        }
    }

    [Fact]
    public void ScheduleOneSlotHoldsCallbacksWithoutBlockingTheNextCounter()
    {
        Change("government/government.json", json => json["limits"]!["pendingMessages"] = 1);
        // Keep only the expanded intakes to isolate callback capacity from monthly overload.
        foreach (var office in Catalog().Agencies)
            Change($"government/agencies/{office.Id.ToLowerInvariant()}/agency.json", json => json["schedules"] = new JsonArray());
        var session = new ScheduleSession(_root, true, 17, true);
        for (int day = 1; day <= 98; day++) session.Tick(day);
        Assert.Equal(2, session.Journal.Days.Last().Deferred);
        Assert.Contains(session.Journal.State.Audit, a => a.Operation == "channel.verify");
        Assert.DoesNotContain(session.Journal.State.Audit, a => a.Operation == "access.open");
        Assert.Empty(session.Journal.State.Pending);
    }

    [Fact]
    public void ScheduleProseCannotChooseAndProjectionUsesApprovedReceipts()
    {
        var first = new ScheduleSession(_root, true, 17, true);
        var alternate = new ScheduleSession(_root, true, 17, true, 1);
        for (int day = 1; day <= 10; day++)
        {
            first.Tick(day);
            alternate.Tick(day);
        }
        var state = first.Journal.State;
        Assert.Equal(JsonSerializer.Serialize(state.Audit), JsonSerializer.Serialize(alternate.Journal.State.Audit));
        Assert.Equal(JsonSerializer.Serialize(state.Cases), JsonSerializer.Serialize(alternate.Journal.State.Cases));
        Assert.NotEqual(JsonSerializer.Serialize(state.Reports), JsonSerializer.Serialize(alternate.Journal.State.Reports));
        var output = StaticSiteExporter.Export(ContentCatalog.Load(_root), "export", "succeeded");
        var projection = GovernmentProjection.Create(first.Catalog, state, Epoch.AddDays(10));
        Assert.DoesNotContain("counter-discrepancy", JsonSerializer.Serialize(projection));
        foreach (var (file, value) in projection)
        {
            var path = Path.Combine(output, "government", file);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, JsonSerializer.Serialize(value, GovernmentCatalog.JsonOptions));
        }
        GovernmentPublicationVerifier.Verify(output, first.Catalog, state, false);
    }
}
