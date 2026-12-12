using System.Text;
using System.Text.Json;
using World.GOV.Core.Federation;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed class FederationUniverseTests
{
    private static readonly string Root = ContentCatalog.FindRepositoryRoot();
    private static readonly DateTimeOffset At = new(2100, 1, 5, 0, 0, 0, TimeSpan.Zero);

    private static FederationUniverse New(string name, int number, string signer = "sim-heir")
    {
        var day = DateOnly.FromDateTime(At.UtcDateTime);
        return new(Root, GovernmentCatalog.Load(Root),
            new(1, name, name, number, $"https://worldgov-federation.invalid/mock/{name}", 1, true),
            new(name, $"rule-{name}", number, "constitution-monarchy", "sign-records-act",
                new("mandate", day, "sim-clerk", "sim-clerk", 5, 1, signer, "central", "exchange",
                    "diplomacy", true, day), "shared", $"extension-{name}"));
    }

    private static (FederationUniverse A, FederationUniverse B) Pair(string signer = "sim-heir")
    {
        var a = New("alpha", 10);
        var b = New("beta", 5, signer);
        FederationUniverse.Wire(a, b, "pair");
        a.Request(b, At);
        b.Request(a, At);
        var first = a.Recognize(b, At);
        Assert.Equal(FederationDeliveryStatus.MutualRecognitionPending, b.ReceiveControl(a, first, At).Status);
        var second = b.Recognize(a, At);
        Assert.Equal(FederationDeliveryStatus.Accepted, b.ReceiveControl(a, first, At).Status);
        Assert.Equal(FederationDeliveryStatus.Accepted, a.ReceiveControl(b, second, At).Status);
        a.Establish(b, At);
        b.Establish(a, At);
        return (a, b);
    }

    private static string State(FederationUniverse instance) => JsonSerializer.Serialize(instance.Snapshot());

    [Fact]
    public void ThreeIndependentOfficesConvergeOnlyAfterDelivery()
    {
        var json = JsonSerializer.Serialize(FederationDemo.Multiverse(Root, 4202));
        Assert.Equal(json, JsonSerializer.Serialize(FederationDemo.Multiverse(Root, 4202)));
        var result = JsonSerializer.Deserialize<JsonElement>(json);
        Assert.Equal("Pending", result.GetProperty("partial").GetProperty("Status").GetString());
        var agreed = result.GetProperty("agreed");
        for (var i = 0; i < 3; i++)
        {
            Assert.Equal("Active", agreed[i][0].GetProperty("Status").GetString());
            Assert.Equal(i == 2 ? "Inactive" : "Active", result.GetProperty("disconnected")[i][0].GetProperty("Status").GetString());
            var final = result.GetProperty("final")[i];
            Assert.Equal(0, final.GetProperty("released").GetInt32());
            var agreements = final.GetProperty("state").GetProperty("Agreements");
            Assert.Equal("Inactive", agreements[0].GetProperty("Status").GetString());
            if (i < 2) Assert.Equal("Active", agreements[1].GetProperty("Status").GetString());
        }
    }

    [Fact]
    public void FailedLegislationAndUnknownCapabilitiesDoNotConferAuthority()
    {
        var (a, b) = Pair("sim-clerk");
        Assert.Contains(b.Snapshot().LegalAudit, r => r.Outcome == "GOV-LEG-005");
        Assert.Throws<InvalidOperationException>(() => b.Permission(a, ExchangeKind.Trade, true, At));
        Assert.Throws<InvalidOperationException>(() => a.Permission(b, (ExchangeKind)999, true, At));
        Assert.Throws<InvalidOperationException>(() => FederationUniverse.Wire(a, New("beta", 7), "another"));
        Assert.Empty(a.Snapshot().Grants);
        Assert.Empty(b.Snapshot().Grants);
    }

    [Fact]
    public void LimitsConflictsAndPrivateReviewStayLocal()
    {
        var (a, b) = Pair();
        foreach (var kind in new[] { ExchangeKind.Mission, ExchangeKind.Trade, ExchangeKind.Negotiation,
                     ExchangeKind.Treaty, ExchangeKind.Sanction, ExchangeKind.Peace })
        {
            var id = kind.ToString().ToLowerInvariant();
            var terms = new Accord(id, kind, a.Id, b.Id, null, "A purely fictional undertaking.", kind == ExchangeKind.Trade ? 6 : 0);
            a.Permission(b, kind, true, At);
            a.Approve(terms, At);
            var packet = a.Endorse(b, id, At);
            var before = State(b);
            Assert.Equal("Denied", b.Receive(a, packet, At).Status);
            Assert.Equal(before, State(b));
            b.Permission(a, kind, true, At);
            if (kind == ExchangeKind.Treaty) b.Approve(terms with { Terms = "Different terms." }, At);
            if (kind is ExchangeKind.Trade or ExchangeKind.Treaty)
            {
                before = State(b);
                Assert.Equal("IncompatibleTerms", b.Receive(a, packet, At).Status);
                Assert.Equal(before, State(b));
                continue;
            }
            var accepted = b.Receive(a, packet, At);
            Assert.Equal("Accepted", accepted.Status);
            Assert.Equal("Pending", b.Snapshot().Agreements.Single(x => x.Terms.Id == id).Status);
            Assert.Throws<InvalidOperationException>(() => b.Approve(terms with { Terms = "Altered." }, At));
            b.Approve(terms, At);
            Assert.Equal("Active", b.Snapshot().Agreements.Single(x => x.Terms.Id == id).Status);
            var decision = b.Snapshot().Relations[a.Id].GovernmentAudit.Single(x => x.Id == accepted.Receipt!.Review!.ReviewDecisionId);
            Assert.Equal("BETA", decision.Event.Recipient);
            Assert.Contains("rule-beta", decision.Policies);
            Assert.Equal(accepted.Receipt!.Review!.Id, decision.Event.CaseId);
            Assert.Throws<InvalidOperationException>(() => b.PreviewHistory(a, id, null!, default));
        }
        Assert.Equal(0, b.ReleasedReports(At));
        Assert.Empty(a.Snapshot().Relations[b.Id].GovernmentAudit);
    }

    [Fact]
    public void CancellationRevocationAndDisconnectedClosurePreserveReceipts()
    {
        var (a, b) = Pair();
        a.Permission(b, ExchangeKind.Mission, true, At);
        b.Permission(a, ExchangeKind.Mission, true, At);
        byte[] Send(string id)
        {
            a.Approve(new(id, ExchangeKind.Mission, a.Id, b.Id, null, "Open a fictional office."), At);
            return a.Endorse(b, id, At);
        }
        var packet = Send("first");
        var delayed = Send("later");
        var before = State(b);
        Assert.Throws<OperationCanceledException>(() => b.Receive(a, packet, At, new(true)));
        Assert.Equal("OutsideValidity", b.Receive(a, packet, At.AddDays(1)).Status);
        Assert.Equal("Oversized", b.Receive(a, new byte[4097], At).Status);
        Assert.Equal("UnissuedEnvelope", b.Receive(a, packet[..^1], At).Status);
        Assert.Equal("UnissuedEnvelope", b.Receive(a, Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(packet)
            .Replace("\"version\":1", "\"version\":2", StringComparison.Ordinal)), At).Status);
        Assert.Equal(before, State(b));
        var accepted = b.Receive(a, packet, At);
        Assert.Equal("Accepted", accepted.Status);
        Assert.Equal("Replay", b.Receive(a, packet, At).Status);
        b.Permission(a, ExchangeKind.Mission, false, At);
        Assert.Throws<InvalidOperationException>(() => b.Permission(a, ExchangeKind.Mission, true, At));
        Assert.Equal("Denied", b.Receive(a, delayed, At).Status);
        var notice = b.Close(a, true, At);
        Assert.Equal(FederationRelation.RelationsEstablished, a.Snapshot().Relations[b.Id].Relation);
        before = State(b);
        Assert.Equal("Denied", b.Receive(a, delayed, At).Status);
        Assert.Same(accepted.Receipt, b.Receive(a, packet, At.AddDays(2)).Receipt);
        Assert.Equal(before, State(b));
        Assert.Equal(FederationDeliveryStatus.Accepted, a.ReceiveControl(b, notice, At).Status);
    }

    [Fact]
    public void HistoricalExchangeRequiresLocalEvidenceReviewAndCannotSpendControlCapacity()
    {
        var (a, b) = Pair();
        var drafts = new DraftCatalog(Root, default);
        a.Permission(b, ExchangeKind.History, true, At);
        b.Permission(a, ExchangeKind.History, true, At);
        using var file = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Root, "countries/germany/sources.json")));
        var record = file.RootElement.GetProperty("sources")[0];
        var offer = new HistoryOffer("Mock editor", "snapshot-one", "Source passage requires local verification.", "reviewed",
            new("source", record.GetProperty("id").GetString()!, "DE", null, "replace"), record.GetRawText());
        foreach (var bad in new[] { "{", """{"id":"a","id":"b"}""", new string('a', 4097), """{"a":[[[[]]]]}""" })
            Assert.ThrowsAny<JsonException>(() => a.ProposeHistory(b, "bad", offer with { RecordJson = bad }, At));
        Assert.Throws<JsonException>(() => a.ProposeHistory(b, "bad", offer with { Target = offer.Target with { Kind = "standard" } }, At));
        var packet = a.ProposeHistory(b, "metadata", offer, At);
        var accepted = b.Receive(a, packet, At);
        Assert.Equal(offer, accepted.Receipt!.Transfer.History);
        Assert.Equal("RequiresEditorialReview", accepted.Receipt.LocalReview);
        var preview = b.PreviewHistory(a, "metadata", drafts, default);
        Assert.Equal("proposed", Assert.Single(preview.Changes).Status);
        Assert.DoesNotContain(preview.Findings, x => x.Severity == "ERROR");
        for (var i = 1; i < FederationInstance.DataMessagesPerDirection; i++)
        {
            var invalid = a.ProposeHistory(b, $"record-{i}", offer with { RecordJson = """{"fiction":"approve"}""" }, At);
            Assert.Equal("Accepted", b.Receive(a, invalid, At).Status);
        }
        Assert.Equal("excluded", Assert.Single(b.PreviewHistory(a, "record-1", drafts, default).Changes).Status);
        Assert.True(drafts.IsCurrent(default));
        Assert.Throws<InvalidOperationException>(() => a.ProposeHistory(b, "overflow", offer, At));
        Assert.Equal(FederationDeliveryStatus.Accepted, b.ReceiveControl(a, a.Close(b, false, At), At).Status);
        Assert.Equal(FederationDeliveryStatus.Accepted, b.ReceiveControl(a, a.Close(b, true, At), At).Status);
        Assert.Same(accepted.Receipt, b.Receive(a, packet, At.AddDays(2)).Receipt);
        Assert.Empty(b.Snapshot().Relations[a.Id].GovernmentAudit);
        Assert.Equal(0, b.ReleasedReports(At));
    }
}
