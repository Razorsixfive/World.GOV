using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core.Federation;
using World.GOV.Tooling;
using Xunit;
using static World.GOV.Core.Federation.FederationDeliveryStatus;
using static World.GOV.Core.Federation.FederationMessageType;

namespace World.GOV.Tests;

public sealed class FederationTests
{
    private static readonly string Root = ContentCatalog.FindRepositoryRoot();
    private static readonly string Schemas = Path.Combine(Root, "schemas");
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static readonly DateTimeOffset At = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly FederationManifest First = new(1, "mock-a", "Synthetic Scheduling Office", 8405,
        "https://worldgov-federation.invalid/mock/scheduling", 1, true);
    private static readonly FederationManifest Second = new(1, "mock-b", "Synthetic Calendar Office", 8406,
        "https://worldgov-federation.invalid/mock/calendar", 1, true);

    [Fact]
    public void Seed4202DemonstratesBilateralConsentIndependentReviewsAndWithdrawal()
    {
        var result = FederationDemo.Run(Root, 4202);
        Assert.Equal(JsonSerializer.Serialize(result, Json), JsonSerializer.Serialize(FederationDemo.Run(Root, 4202), Json));
        Assert.Equal(MutualRecognitionPending, result.Exchange[0].Delivery.Status);
        Assert.Equal(new[] { 0, 0, 0, 1, 0, 1, 0, 0, 0 }, result.Exchange.Select(step => step.Delivery.Operations));
        var statement = result.Exchange[3].Delivery.Receipt!;
        Assert.Equal(Statement, statement.Envelope.Type);
        Assert.Equal("public-fictional", statement.Envelope.Provenance);
        Assert.Equal(statement, result.Exchange[4].Delivery.Receipt);
        Assert.Equal(statement, result.Exchange[^1].Delivery.Receipt);
        Assert.Equal(Closed, result.Exchange[^2].Delivery.Status);
        Assert.Equal(result.First.InstanceId, result.FirstState.Consent.Single(item => item.Action == FederationConsentAction.Approve).Authority);
        Assert.Equal(result.Second.InstanceId, result.SecondState.Consent.Single(item => item.Action == FederationConsentAction.Approve).Authority);
        Assert.All(new[] { result.FirstState, result.SecondState }, state =>
        {
            Assert.Equal(FederationRelation.Withdrawn, state.Relation);
            Assert.Single(state.GovernmentAudit);
            Assert.Equal(1, state.Reports);
            Assert.Equal(0, state.ApprovedReports);
            Assert.Equal(0, state.Pending);
            Assert.Equal(0, state.Outbox);
        });
        var review = Assert.Single(result.SecondState.GovernmentAudit);
        Assert.Equal(statement.ReviewDecisionId, review.Id);
        Assert.Equal(statement.Id, review.Event.CorrelationId);
        Assert.Null(review.Event.CausationId);
        var disagreement = result.Exchange[5].Delivery.Receipt!;
        Assert.Equal(statement.Envelope.MessageId, disagreement.Envelope.Payload.StatementId);
        Assert.Equal("committee.establish", result.FirstState.GovernmentAudit[0].Operation);
        Assert.NotEqual(result.FirstState.GovernmentAudit[0].Id, review.Id);
    }

    [Fact]
    public void PeerManifestAndSourceObjectAreIndependentlyPinned()
    {
        var (a, b) = Established();
        var packet = StatementFrom(a);
        var unknown = Instance(First with { InstanceId = "unknown" }, Second);
        var conflicting = Instance(First with { RepositoryId = 9999 }, Second);
        var clone = Instance(First, Second);
        AssertRejected(b, unknown, packet, UnknownParticipant);
        AssertRejected(b, conflicting, packet, IdentityConflict);
        AssertRejected(b, clone, packet, IdentityConflict);
        AssertRejected(b, a, Mutate(packet, data => data["origin"] = "mock-b"), IdentityConflict);
        AssertRejected(b, a, Mutate(packet, data => data["recipient"] = "mock-a"), WrongRecipient);
        AssertRejected(b, a, Mutate(packet, data => data["protocolVersion"] = 2), DiplomaticProtocolMismatch);
        AssertRejected(b, a, Mutate(packet, data => data["relationshipId"] = "different-relationship"), WrongRelationship);
        Assert.Equal(Accepted, b.ReceiveMock(a, packet, At).Status);
    }

    [Fact]
    public void OneSidedApprovalCannotBeImitatedByManuallyConstructingRecognition()
    {
        var (a, b) = Requested();
        a.ApproveRecognition(At);
        var packet = a.Prepare(Recognition, "approval-a", At);
        AssertRejected(b, a, packet, MutualRecognitionPending);
        Assert.Throws<InvalidOperationException>(() => a.EstablishRelations(At));
        Assert.Throws<InvalidOperationException>(() => b.Prepare(Recognition, "approval-b", At));
        var forged = Mutate(packet, data =>
        {
            data["messageId"] = "approval-b";
            data["origin"] = Second.InstanceId;
            data["recipient"] = First.InstanceId;
        });
        AssertRejected(a, b, forged, UnissuedEnvelope);
        Assert.Equal(FederationRelation.RecognitionRequested, a.Snapshot().Relation);
        b.ApproveRecognition(At);
        Assert.Equal(Accepted, b.ReceiveMock(a, packet, At).Status);
        Assert.Throws<InvalidOperationException>(() => StatementFrom(b));
    }

    [Fact]
    public void VersionMismatchAndDisabledParticipationNeverOpenRelations()
    {
        var newer = Second with { ProtocolVersion = 2 };
        var (a, b) = Requested(newer);
        a.ApproveRecognition(At);
        b.ApproveRecognition(At);
        Assert.Throws<InvalidOperationException>(() => a.Prepare(Recognition, "approval-a", At));
        var notice = b.Prepare(Withdrawal, "withdrawal-b", At);
        AssertRejected(a, b, notice, DiplomaticProtocolMismatch);
        Assert.Throws<InvalidOperationException>(() => a.EstablishRelations(At));

        var disabled = Second with { FederationEnabled = false };
        var enabledSide = Instance(First, disabled);
        var disabledSide = Instance(disabled, First);
        Assert.Throws<InvalidOperationException>(() => enabledSide.RequestRecognition(disabledSide, At));
        Assert.Throws<InvalidOperationException>(() => disabledSide.RequestRecognition(enabledSide, At));
    }

    [Theory]
    [InlineData("https://127.0.0.1/mock/scheduling")]
    [InlineData("http://worldgov-federation.invalid/mock/scheduling")]
    [InlineData("https://worldgov-federation.invalid:443/mock/scheduling")]
    [InlineData("https://operator@worldgov-federation.invalid/mock/scheduling")]
    [InlineData("https://worldgov-federation.invalid/mock/scheduling?next=anything")]
    [InlineData("https://worldgov-federation.invalid/mock/scheduling\n")]
    public void RejectsUnreviewableManifestLocations(string repository) =>
        Assert.Throws<JsonException>(() => Instance(First with { Repository = repository }, Second));

    [Fact]
    public void RejectsMalformedManifestAndConflictingRepositoryIdentity()
    {
        Assert.Throws<JsonException>(() => new FederationInstance(Schemas, new byte[2049], Manifest(Second), "mock-relation"));
        Assert.Throws<JsonException>(() => new FederationInstance(Schemas,
            Mutate(Manifest(First), data => data["endpoint"] = "https://example.invalid"), Manifest(Second), "mock-relation"));
        Assert.Throws<ArgumentException>(() => Instance(First, Second with { RepositoryId = First.RepositoryId }));
    }

    [Theory]
    [InlineData("unknown-type")]
    [InlineData("unknown-field")]
    [InlineData("wrong-payload")]
    [InlineData("unknown-payload-field")]
    [InlineData("wrong-classification")]
    [InlineData("oversized-text")]
    [InlineData("duplicate-field")]
    [InlineData("deep")]
    [InlineData("truncated")]
    [InlineData("unicode-surrogate")]
    [InlineData("markup")]
    [InlineData("non-utc")]
    [InlineData("identifier-newline")]
    [InlineData("control-character")]
    [InlineData("invalid-utf8")]
    [InlineData("body-limit")]
    public void RejectsUntrustedWireDataBeforeRunningGovernmentWork(string problem)
    {
        var (a, b) = Established();
        var packet = StatementFrom(a);
        var malformed = problem switch
        {
            "unknown-type" => Mutate(packet, data => data["type"] = "run"),
            "unknown-field" => Mutate(packet, data => data["next"] = "https://example.invalid"),
            "wrong-payload" => Mutate(packet, data => data["payload"] = new JsonArray()),
            "unknown-payload-field" => Mutate(packet, data => data["payload"]!["command"] = "sample"),
            "wrong-classification" => Mutate(packet, data => data["provenance"] = "private"),
            "oversized-text" => Mutate(packet, data => data["payload"]!["text"] = new string('a', 513)),
            "duplicate-field" => Encoding.UTF8.GetBytes("""{"type":"statement","type":"statement","other":null}"""),
            "deep" => Encoding.UTF8.GetBytes("""{"payload":{"text":[[[[[[]]]]]]}}"""),
            "truncated" => packet[..^1],
            "unicode-surrogate" => Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(packet)
                .Replace("A synthetic public statement.", @"\ud800", StringComparison.Ordinal)),
            "markup" => Mutate(packet, data => data["payload"]!["text"] = "<em>Fictional</em>"),
            "non-utc" => Mutate(packet, data => data["createdAt"] = "2026-01-01T01:00:00+01:00"),
            "identifier-newline" => Mutate(packet, data => data["messageId"] = "statement-a\n"),
            "control-character" => Mutate(packet, data => data["payload"]!["text"] = "Before\u202eAfter"),
            "invalid-utf8" => Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(packet)
                .Replace("A synthetic public statement.", "?", StringComparison.Ordinal)).Select(value => value == '?' ? (byte)0xFF : value).ToArray(),
            "body-limit" => new byte[4097],
            _ => throw new ArgumentOutOfRangeException(nameof(problem))
        };
        AssertRejected(b, a, malformed, problem is "body-limit" ? Oversized : Malformed);
    }

    [Fact]
    public void ValidityConflictAndExpiryPreserveTheOriginalReceipt()
    {
        var (a, b) = Established();
        var packet = StatementFrom(a);
        AssertRejected(b, a, packet, OutsideValidity, At.AddTicks(-1));
        AssertRejected(b, a, packet, OutsideValidity, At.AddDays(1));
        AssertRejected(b, a, Mutate(packet, data => data["expiresAt"] = At.AddDays(2)), OutsideValidity);
        var accepted = b.ReceiveMock(a, packet, At);
        Assert.Equal(Accepted, accepted.Status);
        Assert.Equal(1, accepted.Operations);
        var conflict = Mutate(packet, data => data["payload"]!["text"] = "The statement changed.");
        AssertRejected(b, a, conflict, ConflictingDuplicate);
        var replay = b.ReceiveMock(a, packet, At.AddDays(2));
        Assert.Equal(Replay, replay.Status);
        Assert.Equal(accepted.Receipt, replay.Receipt);
        Assert.Equal(0, replay.Operations);
        Assert.Single(b.Snapshot().GovernmentAudit);
    }

    [Fact]
    public void DisagreementRequiresEarlierPeerStatementAndCannotChainOrEcho()
    {
        var (a, b) = Established();
        var statement = StatementFrom(a);
        Assert.Throws<InvalidOperationException>(() => b.Prepare(Disagreement, "protest-b", At, new("Fictional protest.", "statement-a")));
        var forgedDisagreement = Mutate(statement, data =>
        {
            data["type"] = "disagreement";
            data["payload"]!["statementId"] = "statement-a";
        });
        AssertRejected(b, a, forgedDisagreement, InvalidStatementReference);
        Assert.Equal(Accepted, b.ReceiveMock(a, statement, At).Status);
        var protest = b.Prepare(Disagreement, "protest-b", At, new("Fictional protest.", "statement-a"));
        Assert.Equal(Accepted, a.ReceiveMock(b, protest, At).Status);
        Assert.Throws<InvalidOperationException>(() => b.Prepare(Disagreement, "another-protest", At, new("Fictional protest.", "statement-a")));
        Assert.Throws<InvalidOperationException>(() => a.Prepare(Disagreement, "protest-about-protest", At, new("Fictional protest.", "protest-b")));
        Assert.Single(a.Snapshot().GovernmentAudit);
        Assert.Single(b.Snapshot().GovernmentAudit);
    }

    [Fact]
    public void CapacityReservesControlsAndWithdrawalDoesNotRenewConsent()
    {
        var (a, b) = Established();
        var delayed = StatementFrom(a, "delayed-a");
        for (var index = 1; index < FederationInstance.DataMessagesPerDirection; index++)
            Assert.Equal(Accepted, b.ReceiveMock(a, StatementFrom(a, $"statement-{index}"), At).Status);
        Assert.Equal(Accepted, b.ReceiveMock(a, delayed, At).Status);
        Assert.Throws<InvalidOperationException>(() => StatementFrom(a, "over-capacity"));
        AssertRejected(b, a, Mutate(delayed, data => data["messageId"] = "over-capacity"), CapacityReached);

        var reverseDelayed = StatementFrom(b, "reverse-delayed");
        var suspension = a.Prepare(Suspension, "suspension-a", At);
        AssertRejected(a, b, reverseDelayed, Closed);
        Assert.Equal(Accepted, b.ReceiveMock(a, suspension, At).Status);
        Assert.Equal(FederationRelation.Suspended, b.Snapshot().Relation);
        Assert.Throws<InvalidOperationException>(() => StatementFrom(b, "after-suspension"));
        var withdrawal = a.Prepare(Withdrawal, "withdrawal-a", At);
        Assert.Equal(Accepted, b.ReceiveMock(a, withdrawal, At).Status);
        Assert.Equal(Replay, b.ReceiveMock(a, withdrawal, At).Status);
        Assert.Equal(FederationRelation.Withdrawn, b.Snapshot().Relation);
        Assert.Throws<InvalidOperationException>(() => b.ApproveRecognition(At));
        Assert.Throws<InvalidOperationException>(() => b.RequestRecognition(a, At));
        Assert.Equal(FederationInstance.DataMessagesPerDirection, b.Snapshot().GovernmentAudit.Count);
        Assert.Equal(FederationInstance.DataMessagesPerDirection + 3, b.Snapshot().Receipts.Count);
        Assert.Equal(0, b.Snapshot().Outbox);
        Assert.Equal(0, b.Snapshot().Pending);

        var (freshA, freshB) = Established("new-epoch");
        AssertRejected(freshB, freshA, withdrawal, WrongRelationship);
        Assert.Equal(Accepted, freshB.ReceiveMock(freshA, StatementFrom(freshA, "delayed-a"), At).Status);
    }

    [Fact]
    public async Task ConcurrentDuplicateDeliveriesPerformExactlyOneReviewPerInstance()
    {
        var (a, b) = Established();
        var forward = StatementFrom(a);
        var reverse = StatementFrom(b);
        using var canceled = new CancellationTokenSource();
        canceled.Cancel();
        Assert.Throws<OperationCanceledException>(() => b.ReceiveMock(a, forward, At, canceled.Token));
        var results = await Task.WhenAll(Enumerable.Range(0, 12).Select(index => Task.Run(() =>
            index % 2 == 0 ? b.ReceiveMock(a, forward, At) : a.ReceiveMock(b, reverse, At))));
        Assert.Equal(2, results.Count(result => result.Status == Accepted));
        Assert.Equal(10, results.Count(result => result.Status == Replay));
        Assert.Equal(2, results.Sum(result => result.Operations));
        Assert.Single(a.Snapshot().GovernmentAudit);
        Assert.Single(b.Snapshot().GovernmentAudit);
    }

    private static byte[] StatementFrom(FederationInstance source, string id = "statement-a") =>
        source.Prepare(Statement, id, At, new("A synthetic public statement."));

    private static (FederationInstance A, FederationInstance B) Established(string relationship = "mock-relation")
    {
        var (a, b) = Requested(Second, relationship);
        a.ApproveRecognition(At);
        b.ApproveRecognition(At);
        Assert.Equal(Accepted, b.ReceiveMock(a, a.Prepare(Recognition, "recognition-a", At), At).Status);
        Assert.Equal(Accepted, a.ReceiveMock(b, b.Prepare(Recognition, "recognition-b", At), At).Status);
        a.EstablishRelations(At);
        b.EstablishRelations(At);
        return (a, b);
    }

    private static (FederationInstance A, FederationInstance B) Requested(FederationManifest? peer = null,
        string relationship = "mock-relation")
    {
        peer ??= Second;
        var a = Instance(First, peer, relationship);
        var b = Instance(peer, First, relationship);
        a.RequestRecognition(b, At);
        b.RequestRecognition(a, At);
        return (a, b);
    }

    private static FederationInstance Instance(FederationManifest local, FederationManifest peer, string relationship = "mock-relation") =>
        new(Schemas, Manifest(local), Manifest(peer), relationship);

    private static byte[] Manifest(FederationManifest input) => JsonSerializer.SerializeToUtf8Bytes(input, Json);

    private static byte[] Mutate(byte[] packet, Action<JsonNode> edit)
    {
        var data = JsonNode.Parse(packet)!;
        edit(data);
        return JsonSerializer.SerializeToUtf8Bytes(data, Json);
    }

    private static void AssertRejected(FederationInstance receiver, FederationInstance sender, byte[] packet,
        FederationDeliveryStatus status, DateTimeOffset? at = null)
    {
        var before = JsonSerializer.Serialize(receiver.Snapshot(), Json);
        var result = receiver.ReceiveMock(sender, packet, at ?? At);
        Assert.Equal(status, result.Status);
        Assert.Equal(0, result.Operations);
        Assert.Null(result.Receipt);
        Assert.Equal(before, JsonSerializer.Serialize(receiver.Snapshot(), Json));
    }
}
