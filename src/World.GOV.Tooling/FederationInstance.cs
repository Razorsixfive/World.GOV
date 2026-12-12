using System.Diagnostics;
using System.Text.Json;
using World.GOV.Core.Federation;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public sealed record FederationSnapshot(FederationRelation Relation, IReadOnlyList<FederationConsentDecision> Consent,
    IReadOnlyList<FederationReceipt> Receipts, IReadOnlyList<AdministrativeDecision> GovernmentAudit,
    int Reports, int ApprovedReports, int Pending, int Outbox);

/// <summary>One side of an explicitly wired in-process synthetic exchange. Owns its local consent and review state.</summary>
public sealed class FederationInstance
{
    public const int DataMessagesPerDirection = 16;
    private readonly string _agency;
    private readonly GovernmentCatalog _catalog = new();
    private const string StatementEvent = "federation.statement";
    private const string DisagreementEvent = "federation.disagreement";
    private static readonly TimeSpan Validity = TimeSpan.FromHours(24);
    private static readonly TimeSpan DeliveryBudget = TimeSpan.FromSeconds(5);
    private readonly FederationWire _wire;
    private readonly FederationManifest _peerManifest;
    private readonly string _manifestDigest;
    private readonly string _peerDigest;
    private readonly object _gate = new();
    private readonly List<FederationConsentDecision> _consent = [];
    private readonly Dictionary<string, (FederationEnvelope Envelope, string Digest)> _sent = new(StringComparer.Ordinal);
    private readonly Dictionary<(string Origin, string MessageId), FederationReceipt> _received = [];
    private readonly GovernmentEngine _engine;
    private FederationInstance? _peer;
    private FederationRelation _relation;
    private bool _approved;
    private GovernmentState _government = new();

    public FederationManifest Manifest { get; }
    public string RelationshipId { get; }

    public FederationInstance(string schemaDirectory, ReadOnlyMemory<byte> manifest, ReadOnlyMemory<byte> reviewedPeerManifest,
        string relationshipId) : this(schemaDirectory, manifest, reviewedPeerManifest, relationshipId, "DIPLOMACY", null) { }

    internal FederationInstance(string schemaDirectory, ReadOnlyMemory<byte> manifest, ReadOnlyMemory<byte> reviewedPeerManifest,
        string relationshipId, string agency, string? standard)
    {
        if (!FederationWire.IsIdentifier(relationshipId)) throw new ArgumentException("Invalid federation relationship ID.");
        _wire = new(schemaDirectory);
        (Manifest, _manifestDigest) = _wire.ReadManifest(manifest);
        (_peerManifest, _peerDigest) = _wire.ReadManifest(reviewedPeerManifest);
        if (Manifest.InstanceId == _peerManifest.InstanceId || Manifest.RepositoryId == _peerManifest.RepositoryId ||
            Manifest.Repository == _peerManifest.Repository)
            throw new ArgumentException("Federation requires two distinct instance and repository identities.");
        RelationshipId = relationshipId;
        _agency = agency;
        _catalog.Agencies.Add(new()
        {
            Id = agency,
            Policies = standard is null ? [] : [standard],
            Name = "Synthetic Office of Diplomatic Review",
            OperationsPerRun = 1,
            Subscriptions = [new(StatementEvent, "justification.issue"), new(DisagreementEvent, "committee.establish")]
        });
        _engine = new(_catalog);
    }

    internal FederationRelation Relation { get { lock (_gate) return _relation; } }

    internal int ReleasedReports(DateTimeOffset at)
    {
        lock (_gate) return ((PublicIndex)GovernmentProjection.Create(_catalog, _government, at)["reports/index.json"]).Count;
    }

    public FederationSnapshot Snapshot()
    {
        lock (_gate)
            return new(_relation, _consent.ToArray(), _received.Values.ToArray(), _government.Audit.ToArray(),
                _government.Reports.Count, _government.Reports.Count(report => report.ApprovedForPublicRelease),
                _government.Pending.Count, _government.Outbox.Count);
    }

    public void RequestRecognition(FederationInstance peer, DateTimeOffset at)
    {
        RequireUtc(at);
        lock (_gate)
        {
            if (_relation != FederationRelation.Unrecognized || _peerDigest != peer._manifestDigest || RelationshipId != peer.RelationshipId ||
                !Manifest.FederationEnabled || !peer.Manifest.FederationEnabled)
                throw new InvalidOperationException("Recognition requires an enabled, reviewed source and a fresh relationship.");
            _peer = peer;
            Record(FederationConsentAction.Request, FederationRelation.RecognitionRequested, Manifest.InstanceId, at);
        }
    }

    public void ApproveRecognition(DateTimeOffset at)
    {
        RequireUtc(at);
        lock (_gate)
        {
            if (_relation != FederationRelation.RecognitionRequested || _approved)
                throw new InvalidOperationException("A fresh local recognition request is required for approval.");
            _approved = true;
            Record(FederationConsentAction.Approve, _relation, Manifest.InstanceId, at);
        }
    }

    public void EstablishRelations(DateTimeOffset at)
    {
        RequireUtc(at);
        lock (_gate)
        {
            if (_relation != FederationRelation.Recognized || !Sent(FederationMessageType.Recognition))
                throw new InvalidOperationException("Relations require locally issued recognition and accepted peer recognition.");
            Record(FederationConsentAction.Establish, FederationRelation.RelationsEstablished, Manifest.InstanceId, at);
        }
    }

    /// <summary>Issue one bounded envelope. A retry uses the original bytes instead of issuing a new message.</summary>
    public byte[] Prepare(FederationMessageType type, string messageId, DateTimeOffset at, FederationPayload? payload = null)
    {
        RequireUtc(at);
        if (!FederationWire.IsIdentifier(messageId) || payload?.Text?.Length > 1024 || payload?.StatementId?.Length > 64)
            throw new ArgumentException("Federation message fields exceed their limits or use an invalid identifier.");
        lock (_gate)
        {
            if (_peer is null || _relation == FederationRelation.Withdrawn || _sent.ContainsKey(messageId))
                throw new InvalidOperationException("A reviewed peer, open relationship and unused message ID are required.");
            var allowed = type switch
            {
                FederationMessageType.Recognition => Compatible(_peer) && _approved &&
                    _relation != FederationRelation.Suspended && !Sent(type),
                FederationMessageType.Suspension => _relation == FederationRelation.RelationsEstablished && !Sent(type),
                FederationMessageType.Withdrawal => true,
                FederationMessageType.Statement or FederationMessageType.Disagreement =>
                    _relation == FederationRelation.RelationsEstablished,
                _ => false
            };
            if (!allowed) throw new InvalidOperationException("The current consent does not allow this message.");
            if (IsData(type) && _sent.Values.Count(item => IsData(item.Envelope.Type)) >= DataMessagesPerDirection)
                throw new InvalidOperationException("Federation data message capacity has been reached.");
            var message = new FederationEnvelope(1, Manifest.ProtocolVersion, messageId, RelationshipId,
                Manifest.InstanceId, _peerManifest.InstanceId, at, at.Add(Validity), type,
                FederationWire.Provenance, payload ?? new());
            var bytes = FederationWire.Write(message);
            _wire.ReadEnvelope(bytes);
            if (type == FederationMessageType.Disagreement &&
                (!ReferencesStatement(message, FindReceivedStatement(message.Payload.StatementId!)) ||
                    _sent.Values.Any(item => SameDisagreement(message, item.Envelope))))
                throw new InvalidOperationException("A disagreement must cite an earlier, undisputed peer statement.");
            _sent.Add(messageId, (message, FederationWire.Digest(bytes)));
            if (type == FederationMessageType.Suspension)
                Record(FederationConsentAction.Suspend, FederationRelation.Suspended, Manifest.InstanceId, at, messageId);
            if (type == FederationMessageType.Withdrawal)
                Record(FederationConsentAction.Withdraw, FederationRelation.Withdrawn, Manifest.InstanceId, at, messageId);
            return bytes;
        }
    }

    /// <summary>The local driver provides the observed source independently of the untrusted envelope bytes.</summary>
    public FederationDelivery ReceiveMock(FederationInstance source, ReadOnlyMemory<byte> bytes, DateTimeOffset at,
        CancellationToken cancellationToken = default)
        => ReceiveMock(source, bytes, at, cancellationToken, false);

    internal FederationDelivery ReceiveMock(FederationInstance source, ReadOnlyMemory<byte> bytes, DateTimeOffset at,
        CancellationToken cancellationToken, bool controlsOnly)
    {
        RequireUtc(at);
        cancellationToken.ThrowIfCancellationRequested();
        var started = Stopwatch.GetTimestamp();
        if (bytes.Length > FederationWire.EnvelopeBytes) return new(FederationDeliveryStatus.Oversized);
        if (source.Manifest.InstanceId != _peerManifest.InstanceId) return new(FederationDeliveryStatus.UnknownParticipant);
        if (source._manifestDigest != _peerDigest) return new(FederationDeliveryStatus.IdentityConflict);

        var snapshot = bytes.ToArray();
        var digest = FederationWire.Digest(snapshot);
        // Obtain the bounded source attestation before locking the receiver. Opposite deliveries never nest endpoint locks.
        var issued = source.Issued(digest);
        lock (_gate)
        {
            if (_peer is not null && !ReferenceEquals(_peer, source)) return new(FederationDeliveryStatus.IdentityConflict);
            FederationEnvelope message;
            try { message = _wire.ReadEnvelope(snapshot); }
            catch (JsonException) { return new(FederationDeliveryStatus.Malformed); }
            if (controlsOnly && IsData(message.Type)) return new(FederationDeliveryStatus.InvalidTransition);

            var status = CheckDelivery(source, message, digest, at, out var previous);
            if (status != FederationDeliveryStatus.Accepted) return new(status, previous);
            if (!issued) return new(FederationDeliveryStatus.UnissuedEnvelope);
            cancellationToken.ThrowIfCancellationRequested();
            if (Stopwatch.GetElapsedTime(started) >= DeliveryBudget) return new(FederationDeliveryStatus.ProcessingLimit);

            var receiptId = GovernmentEngine.StableId("federation", Manifest.InstanceId, RelationshipId, message.Origin, message.MessageId);
            GovernmentRun? review = null;
            if (IsData(message.Type))
            {
                review = Review(message.Type, receiptId, at, cancellationToken);
                if (review.Operations != 1 || review.State.Pending.Count != 0 || review.State.Outbox.Count != 0)
                    throw new InvalidOperationException("A federation review must produce one private operation and no follow-up.");
            }

            cancellationToken.ThrowIfCancellationRequested();
            if (Stopwatch.GetElapsedTime(started) >= DeliveryBudget) return new(FederationDeliveryStatus.ProcessingLimit);
            var receipt = new FederationReceipt(receiptId, digest, message, at, review?.State.Audit[^1].Id);
            _received.Add((message.Origin, message.MessageId), receipt);
            if (review is not null) _government = review.State;
            switch (message.Type)
            {
                case FederationMessageType.Recognition:
                    Record(FederationConsentAction.Recognize, FederationRelation.Recognized, message.Origin, at, message.MessageId);
                    break;
                case FederationMessageType.Suspension:
                    Record(FederationConsentAction.Suspend, FederationRelation.Suspended, message.Origin, at, message.MessageId);
                    break;
                case FederationMessageType.Withdrawal:
                    Record(FederationConsentAction.Withdraw, FederationRelation.Withdrawn, message.Origin, at, message.MessageId);
                    break;
            }
            return new(FederationDeliveryStatus.Accepted, receipt, review?.Operations ?? 0);
        }
    }

    private FederationDeliveryStatus CheckDelivery(FederationInstance source, FederationEnvelope message,
        string digest, DateTimeOffset at, out FederationReceipt? previous)
    {
        previous = null;
        if (message.Origin != source.Manifest.InstanceId) return FederationDeliveryStatus.IdentityConflict;
        if (message.Recipient != Manifest.InstanceId) return FederationDeliveryStatus.WrongRecipient;
        if (message.RelationshipId != RelationshipId) return FederationDeliveryStatus.WrongRelationship;
        if (!Compatible(source) || message.ProtocolVersion != FederationWire.Version) return FederationDeliveryStatus.DiplomaticProtocolMismatch;
        if (_received.TryGetValue((message.Origin, message.MessageId), out var receipt))
        {
            if (receipt.EnvelopeSha256 != digest) return FederationDeliveryStatus.ConflictingDuplicate;
            previous = receipt;
            return FederationDeliveryStatus.Replay;
        }
        if (_relation == FederationRelation.Withdrawn ||
            (_relation == FederationRelation.Suspended && message.Type is not (FederationMessageType.Withdrawal or FederationMessageType.Suspension)))
            return FederationDeliveryStatus.Closed;
        if (message.CreatedAt.Offset != TimeSpan.Zero || message.ExpiresAt.Offset != TimeSpan.Zero ||
            at < message.CreatedAt || at >= message.ExpiresAt || message.ExpiresAt - message.CreatedAt > Validity)
            return FederationDeliveryStatus.OutsideValidity;
        if (_peer is null || !Manifest.FederationEnabled || !source.Manifest.FederationEnabled)
            return FederationDeliveryStatus.MutualRecognitionPending;
        if (IsData(message.Type))
        {
            if (_relation != FederationRelation.RelationsEstablished) return FederationDeliveryStatus.MutualRecognitionPending;
            if (_received.Values.Count(item => IsData(item.Envelope.Type)) >= DataMessagesPerDirection)
                return FederationDeliveryStatus.CapacityReached;
            if (message.Type == FederationMessageType.Disagreement &&
                (!_sent.TryGetValue(message.Payload.StatementId!, out var statement) ||
                    !ReferencesStatement(message, statement.Envelope) ||
                    _received.Values.Any(item => SameDisagreement(message, item.Envelope))))
                return FederationDeliveryStatus.InvalidStatementReference;
            return FederationDeliveryStatus.Accepted;
        }
        return message.Type switch
        {
            FederationMessageType.Recognition when !_approved => FederationDeliveryStatus.MutualRecognitionPending,
            FederationMessageType.Recognition when _relation == FederationRelation.RecognitionRequested => FederationDeliveryStatus.Accepted,
            FederationMessageType.Suspension when _relation is FederationRelation.Recognized or FederationRelation.RelationsEstablished or FederationRelation.Suspended
                && !_received.Values.Any(item => item.Envelope.Type == FederationMessageType.Suspension) => FederationDeliveryStatus.Accepted,
            FederationMessageType.Withdrawal => FederationDeliveryStatus.Accepted,
            _ => FederationDeliveryStatus.InvalidTransition
        };
    }

    private GovernmentRun Review(FederationMessageType type, string caseId, DateTimeOffset at, CancellationToken token)
    {
        var seed = type == FederationMessageType.Statement
            ? new ScenarioCase(caseId, "Review a public fictional statement",
                "Record a local administrative opinion on an accepted mock statement.", _agency, StatementEvent)
            : new ScenarioCase(caseId, "Review a fictional diplomatic disagreement",
                "Convene one local committee on the disputed statement.", _agency, DisagreementEvent);
        return _engine.RunPrivateReview(_government, seed, at, token);
    }

    private void Record(FederationConsentAction action, FederationRelation relation, string authority,
        DateTimeOffset at, string? messageId = null)
    {
        _relation = relation;
        _consent.Add(new(action, relation, authority, _peerDigest, at, messageId));
    }

    private bool Issued(string digest)
    {
        lock (_gate) return _sent.Values.Any(item => item.Digest == digest);
    }

    private bool Compatible(FederationInstance source) =>
        Manifest.ProtocolVersion == FederationWire.Version && source.Manifest.ProtocolVersion == FederationWire.Version;

    private bool Sent(FederationMessageType type) => _sent.Values.Any(item => item.Envelope.Type == type);
    private FederationEnvelope? FindReceivedStatement(string id) =>
        _received.TryGetValue((_peerManifest.InstanceId, id), out var receipt) ? receipt.Envelope : null;

    private static bool IsData(FederationMessageType type) => type is FederationMessageType.Statement or FederationMessageType.Disagreement;
    private static bool ReferencesStatement(FederationEnvelope disagreement, FederationEnvelope? statement) =>
        statement?.Type == FederationMessageType.Statement && statement.CreatedAt <= disagreement.CreatedAt;
    private static bool SameDisagreement(FederationEnvelope left, FederationEnvelope right) =>
        right.Type == FederationMessageType.Disagreement && left.Payload.StatementId == right.Payload.StatementId;
    private static void RequireUtc(DateTimeOffset at)
    {
        if (at.Offset != TimeSpan.Zero) throw new ArgumentException("Federation deliveries and decisions require UTC.");
    }
}
