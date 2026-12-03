namespace World.GOV.Core.Federation;

public sealed record FederationManifest(int SchemaVersion, string InstanceId, string DisplayName, long RepositoryId,
    string Repository, int ProtocolVersion, bool FederationEnabled);

public enum FederationMessageType { Recognition, Statement, Disagreement, Suspension, Withdrawal }

public sealed record FederationPayload(string? Text = null, string? StatementId = null);

public sealed record FederationEnvelope(int SchemaVersion, int ProtocolVersion, string MessageId, string RelationshipId,
    string Origin, string Recipient, DateTimeOffset CreatedAt, DateTimeOffset ExpiresAt, FederationMessageType Type,
    string Provenance, FederationPayload Payload);

public enum FederationRelation
{
    Unrecognized, RecognitionRequested, Recognized, RelationsEstablished, Suspended, Withdrawn
}

public enum FederationConsentAction { Request, Approve, Recognize, Establish, Suspend, Withdraw }

public sealed record FederationConsentDecision(FederationConsentAction Action, FederationRelation Relation,
    string Authority, string PeerManifestSha256, DateTimeOffset At, string? MessageId = null);

public sealed record FederationReceipt(string Id, string EnvelopeSha256, FederationEnvelope Envelope,
    DateTimeOffset ReceivedAt, string? ReviewDecisionId);

public enum FederationDeliveryStatus
{
    Accepted, Replay, Oversized, Malformed, UnknownParticipant, IdentityConflict, WrongRecipient, WrongRelationship,
    DiplomaticProtocolMismatch, MutualRecognitionPending, Closed, OutsideValidity, ConflictingDuplicate,
    InvalidTransition, InvalidStatementReference, CapacityReached, UnissuedEnvelope, ProcessingLimit
}

public sealed record FederationDelivery(FederationDeliveryStatus Status, FederationReceipt? Receipt = null, int Operations = 0);
