using System.Text.Json;
using World.GOV.Core.Federation;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public enum ExchangeKind { Mission, Treaty, Trade, Organization, Sanction, Negotiation, Peace, Multilateral, History }

public sealed record UniversePolicy(string Agency, string Standard, int TradeLimit, string Scenario, string Checkpoint,
    Bill Mandate, string Foundation, string? ReviewedExtension = null);

public sealed record Accord(string Id, ExchangeKind Kind, string First, string Second, string? Third, string Terms,
    int Units = 0)
{
    internal string[] Parties => Third is null ? [First, Second] : [First, Second, Third];
}

public sealed record HistoryOffer(string Author, string SourceRevision, string Uncertainty, string PeerReview,
    DraftTarget Target, string RecordJson);

public sealed record LocalTransfer(int Version, string Relationship, string Origin, string Recipient, string Id,
    DateTimeOffset Created, ExchangeKind Kind, Accord? Terms, HistoryOffer? History);

public sealed record ExchangeReceipt(LocalTransfer Transfer, string Digest, FederationReceipt? Review)
{
    public string? LocalReview => Transfer.History is null ? null : "RequiresEditorialReview";
}

public sealed record ExchangeResult(string Status, ExchangeReceipt? Receipt = null);
public sealed record GrantDecision(string Peer, ExchangeKind Kind, bool Granted, DateTimeOffset At);
public sealed record LocalAccord(Accord Terms, string Status, string[] Endorsements, DateTimeOffset? ApprovedAt);
public sealed record UniverseSnapshot(FederationManifest Identity, UniversePolicy Policy, LegalReceipt[] LegalAudit,
    GrantDecision[] Grants, LocalAccord[] Agreements, ExchangeReceipt[] Inbox, LocalTransfer[] Issued,
    Dictionary<string, FederationSnapshot> Relations);

/// <summary>One administrator in a sequential, in-process rehearsal. No transport or persisted authority.</summary>
public sealed class FederationUniverse
{
    private sealed class Link(FederationInstance endpoint)
    {
        public FederationInstance Endpoint { get; } = endpoint;
        public Dictionary<ExchangeKind, bool> Grants { get; } = [];
        public Dictionary<string, (LocalTransfer Transfer, string Digest, byte[]? Statement)> Sent { get; } = [];
        public Dictionary<string, ExchangeReceipt> Received { get; } = [];
    }

    private readonly Dictionary<FederationUniverse, Link> _links = [];
    private readonly List<GrantDecision> _audit = [];
    private readonly Dictionary<string, (Accord Terms, DateTimeOffset At)> _approved = [];
    private readonly FictionalLegislation _law;
    private readonly UniversePolicy _policy;
    private readonly byte[] _manifest;
    private readonly string _schemas;
    public FederationManifest Identity { get; }
    public string Id => Identity.InstanceId;

    public FederationUniverse(string root, GovernmentCatalog catalog, FederationManifest manifest, UniversePolicy policy)
    {
        _schemas = Path.Combine(root, "schemas");
        if (manifest is not { InstanceId.Length: <= 40, DisplayName.Length: <= 160, Repository.Length: <= 128 })
            throw new ArgumentException("Invalid manifest fields.");
        _manifest = FederationWire.Write(manifest);
        Identity = new FederationWire(_schemas).ReadManifest(_manifest).Manifest;
        if (policy.TradeLimit is < 0 or > 1000 || !FederationWire.IsIdentifier(policy.Agency) ||
            !FederationWire.IsIdentifier(policy.Standard) || !FederationWire.IsIdentifier(policy.Foundation) ||
            policy.ReviewedExtension is { } extension && !FederationWire.IsIdentifier(extension) ||
            policy.Mandate is not { Subject: "diplomacy", Require: true, Scope: "central", Change: LawChange.Enact })
            throw new ArgumentException("Invalid local federation policy.");
        _law = LegislativeRuntime.Preview(catalog, policy.Scenario, policy.Checkpoint,
            new(1, policy.Mandate.Effective, [policy.Mandate], []));
        _policy = policy with { Mandate = _law.Facts.Bills.Single() };
    }

    // The local operator supplies both reviewed identities. Merely wiring a pair grants no recognition.
    public static void Wire(FederationUniverse a, FederationUniverse b, string relationship)
    {
        var left = a.CreateLink(b, relationship);
        var right = b.CreateLink(a, relationship);
        a._links.Add(b, left);
        b._links.Add(a, right);
    }

    private Link CreateLink(FederationUniverse peer, string relationship)
    {
        if (_links.Count >= 2 || _links.Keys.Any(p => p.Id == peer.Id ||
            p.Identity.RepositoryId == peer.Identity.RepositoryId || p.Identity.Repository == peer.Identity.Repository) ||
            _links.Values.Any(l => l.Endpoint.RelationshipId == relationship))
            throw new InvalidOperationException("Duplicate peer, relationship or peer capacity reached.");
        return new(new(_schemas, _manifest, peer._manifest, relationship, _policy.Agency.ToUpperInvariant(), _policy.Standard));
    }

    private Link Peer(FederationUniverse peer) => _links.TryGetValue(peer, out var link)
        ? link : throw new InvalidOperationException("Unreviewed peer.");

    public void Request(FederationUniverse peer, DateTimeOffset at) =>
        Peer(peer).Endpoint.RequestRecognition(peer.Peer(this).Endpoint, at);

    public byte[] Recognize(FederationUniverse peer, DateTimeOffset at)
    {
        var endpoint = Peer(peer).Endpoint;
        endpoint.ApproveRecognition(at);
        return endpoint.Prepare(FederationMessageType.Recognition, "recognize", at);
    }

    public void Establish(FederationUniverse peer, DateTimeOffset at) => Peer(peer).Endpoint.EstablishRelations(at);

    public byte[] Close(FederationUniverse peer, bool withdraw, DateTimeOffset at) =>
        Peer(peer).Endpoint.Prepare(withdraw ? FederationMessageType.Withdrawal : FederationMessageType.Suspension,
            withdraw ? "withdraw" : "suspend", at);

    public FederationDelivery ReceiveControl(FederationUniverse peer, ReadOnlyMemory<byte> packet, DateTimeOffset at)
    {
        return Peer(peer).Endpoint.ReceiveMock(peer.Peer(this).Endpoint, packet, at, default, controlsOnly: true);
    }

    public void Permission(FederationUniverse peer, ExchangeKind kind, bool grant, DateTimeOffset at)
    {
        var link = Peer(peer);
        if (!Enum.IsDefined(kind) || at.Offset != TimeSpan.Zero ||
            link.Endpoint.Relation != FederationRelation.RelationsEstablished ||
            (grant ? link.Grants.ContainsKey(kind) || !Authorized(at) : !link.Grants.GetValueOrDefault(kind)))
            throw new InvalidOperationException("A fresh legal grant or an existing permission to revoke is required.");
        link.Grants[kind] = grant;
        _audit.Add(new(peer.Id, kind, grant, at));
    }

    private bool Authorized(DateTimeOffset at) => at.Offset == TimeSpan.Zero &&
        DateOnly.FromDateTime(at.UtcDateTime) == _law.Facts.Through &&
        _law.ControllingVersions.Contains(_policy.Mandate.Id);

    private bool Open(FederationUniverse peer, ExchangeKind kind) =>
        Peer(peer).Endpoint.Relation == FederationRelation.RelationsEstablished && Peer(peer).Grants.GetValueOrDefault(kind);

    private bool Allows(Accord terms)
    {
        var parties = terms.Parties;
        return terms.Kind != ExchangeKind.History && Enum.IsDefined(terms.Kind) &&
            FederationWire.IsIdentifier(terms.Id) && terms.Terms is { Length: <= 512 } && FederationWire.IsPlainText(terms.Terms) &&
            (terms.Kind == ExchangeKind.Trade ? terms.Units > 0 && terms.Units <= _policy.TradeLimit : terms.Units == 0) &&
            (terms.Kind is ExchangeKind.Multilateral or ExchangeKind.Organization) == (parties.Length == 3) &&
            parties.All(FederationWire.IsIdentifier) && parties.Distinct().Count() == parties.Length &&
            parties.SequenceEqual(parties.Order(StringComparer.Ordinal)) && parties.Contains(Id) &&
            parties.Where(id => id != Id).All(id => _links.Keys.Any(p => p.Id == id && Open(p, terms.Kind)));
    }

    private bool Conflict(Accord terms) =>
        _approved.TryGetValue(terms.Id, out var prior) && prior.Terms != terms ||
        _links.Values.SelectMany(l => l.Received.Values).Any(r => r.Transfer.Terms is { } other &&
            other.Id == terms.Id && other != terms);

    public void Approve(Accord terms, DateTimeOffset at)
    {
        if (!Authorized(at) || !Allows(terms) || Conflict(terms) ||
            _approved.Count >= 2 * FederationInstance.DataMessagesPerDirection || !_approved.TryAdd(terms.Id, (terms, at)))
            throw new InvalidOperationException("Local approval requires compatible, unique terms within the mandate.");
    }

    public byte[] Endorse(FederationUniverse peer, string id, DateTimeOffset at)
    {
        var (terms, approved) = _approved[id];
        if (at < approved || !Allows(terms) || !terms.Parties.Contains(peer.Id)) throw new InvalidOperationException("Inactive agreement.");
        return Issue(peer, id, terms.Kind, terms, null, at);
    }

    public byte[] ProposeHistory(FederationUniverse peer, string id, HistoryOffer offer, DateTimeOffset at)
    {
        ValidateHistory(offer);
        return Issue(peer, id, ExchangeKind.History, null, offer, at);
    }

    private byte[] Issue(FederationUniverse peer, string id, ExchangeKind kind, Accord? terms, HistoryOffer? history,
        DateTimeOffset at)
    {
        var link = Peer(peer);
        if (!Authorized(at) || !Open(peer, kind) || !FederationWire.IsIdentifier(id) ||
            link.Sent.Count >= FederationInstance.DataMessagesPerDirection || link.Sent.ContainsKey(id))
            throw new InvalidOperationException("Missing permission, duplicate ID or data capacity reached.");
        var transfer = new LocalTransfer(1, link.Endpoint.RelationshipId, Id, peer.Id, id, at, kind, terms, history);
        var bytes = FederationWire.Write(transfer);
        if (bytes.Length > FederationWire.EnvelopeBytes) throw new JsonException("Transfer exceeds 4 KiB.");
        var digest = FederationWire.Digest(bytes);
        var statement = terms is null ? null : link.Endpoint.Prepare(FederationMessageType.Statement,
            FormattableString.Invariant($"offer-{link.Sent.Count:D2}"), at, new($"Fictional endorsement SHA256 {digest}"));
        link.Sent.Add(id, (transfer, digest, statement));
        return bytes;
    }

    public ExchangeResult Receive(FederationUniverse peer, ReadOnlyMemory<byte> bytes, DateTimeOffset at,
        CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        if (bytes.Length > FederationWire.EnvelopeBytes) return new("Oversized");
        if (!_links.TryGetValue(peer, out var link)) return new("UnknownParticipant");
        // Resolve only exact issued bytes. Never deserialize unauthenticated input or trust a claimed origin.
        var digest = FederationWire.Digest(bytes.Span);
        var issued = peer.Peer(this).Sent.Values.SingleOrDefault(p => p.Digest == digest);
        if (issued.Transfer is not { } item) return new("UnissuedEnvelope");
        if (link.Received.TryGetValue(item.Id, out var prior))
            return prior.Digest == digest ? new("Replay", prior) : new("ConflictingDuplicate");
        if (at.Offset != TimeSpan.Zero || at < item.Created || at - item.Created >= TimeSpan.FromDays(1))
            return new("OutsideValidity");
        if (!Authorized(at) || !Open(peer, item.Kind)) return new("Denied");
        FederationReceipt? review = null;
        if (item.Terms is { } terms)
        {
            if (!Allows(terms) || Conflict(terms) || terms.Parties.Any(id => id != Id && id != peer.Id &&
                !_links.Keys.Any(p => p.Id == id && peer._links.ContainsKey(p)))) return new("IncompatibleTerms");
            var delivery = link.Endpoint.ReceiveMock(peer.Peer(this).Endpoint, issued.Statement!, at, token);
            if (delivery.Status != FederationDeliveryStatus.Accepted) return new(delivery.Status.ToString());
            review = delivery.Receipt;
        }
        var receipt = new ExchangeReceipt(item, digest, review);
        link.Received.Add(item.Id, receipt);
        return new("Accepted", receipt);
    }

    private static JsonElement ValidateHistory(HistoryOffer offer)
    {
        if (offer is not { Author.Length: <= 80, Uncertainty.Length: <= 256, RecordJson.Length: <= 4096,
                PeerReview: "draft" or "reviewed" or "disputed",
                Target: { Kind: "source" or "relationship", Intent: "add" or "replace", Locale: null,
                    Country.Length: 2 or 3, RecordId.Length: > 0 and <= 96 } } ||
            !FederationWire.IsPlainText(offer.Author) || !FederationWire.IsPlainText(offer.Uncertainty) ||
            !FederationWire.IsIdentifier(offer.SourceRevision) || !offer.Target.Country.All(char.IsAsciiLetterUpper) ||
            !offer.Target.RecordId.All(c => char.IsAsciiLetterOrDigit(c) || c == '-'))
            throw new JsonException("Expected a bounded, attributed historical proposal.");
        var raw = new System.Text.UTF8Encoding(false, true).GetBytes(offer.RecordJson);
        if (raw.Length > FederationWire.EnvelopeBytes) throw new JsonException("Record exceeds 4 KiB.");
        return FederationWire.ReadObject(raw);
    }

    public DraftEvaluation PreviewHistory(FederationUniverse peer, string id, DraftCatalog drafts, CancellationToken token)
    {
        var receipt = Peer(peer).Received[id];
        if (receipt.Transfer.History is not { } offer || !drafts.IsCurrent(token))
            throw new InvalidOperationException("Expected a historical proposal and current local evidence.");
        var draft = new DraftContent(receipt.Digest, 1, offer.Target, ValidateHistory(offer));
        return drafts.Evaluate([draft], token);
    }

    public UniverseSnapshot Snapshot()
    {
        var inbox = _links.Values.SelectMany(l => l.Received.Values).ToArray();
        var accords = _approved.Values.Select(a => a.Terms).Concat(inbox.Select(r => r.Transfer.Terms).OfType<Accord>()).Distinct()
            .OrderBy(t => t.Id, StringComparer.Ordinal).Select(t =>
            {
                var signers = inbox.Where(r => r.Transfer.Terms == t).Select(r => r.Transfer.Origin).ToList();
                DateTimeOffset? approvedAt = null;
                if (_approved.TryGetValue(t.Id, out var approval))
                {
                    signers.Add(Id);
                    approvedAt = approval.At;
                }
                var state = !Allows(t) ? "Inactive" : signers.Count == t.Parties.Length ? "Active" : "Pending";
                return new LocalAccord(t, state, signers.Order(StringComparer.Ordinal).ToArray(), approvedAt);
            }).ToArray();
        return new(Identity, _policy, _law.Audit.ToArray(), _audit.ToArray(), accords, inbox,
            _links.Values.SelectMany(l => l.Sent.Values.Select(s => s.Transfer)).ToArray(),
            _links.ToDictionary(p => p.Key.Id, p => p.Value.Endpoint.Snapshot()));
    }

    public int ReleasedReports(DateTimeOffset at) => _links.Values.Sum(link => link.Endpoint.ReleasedReports(at));
}
