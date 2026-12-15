using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using World.GOV.Core;

namespace World.GOV.Tooling;

public sealed record CreditBasis(string Owner, string Category, string Target, string Revision,
    string DuplicateKey, string Approval, string Inclusion);

public sealed record CreditAdmission(long RepositoryId, long PullRequest, CreditBasis Basis,
    string WorkId, long ContributorId, long EditorId);

// Supplied by a separate custodian from authenticated GitHub observations and fresh
// InspectCreditBasis replay. Never deserialize this from a proposal or signed ledger.
public sealed record VerifiedInclusion(long RepositoryId, long PullRequest, CreditBasis Review,
    string MergedCommit, string WorkId, ImmutableArray<long> Authors, bool Consent,
    long ApprovingEditor, bool ApprovalCurrent, bool IncludedInReviewedHistory);

public sealed record CreditDecision(string Previous, string Action, string? Replaces, CreditAdmission Admission,
    long IssuerId, string DecisionRef, string Reason, DateTimeOffset Utc)
{
    // Sign the canonical decision, never the envelope or a user-selected JSON representation.
    public byte[] SigningBytes() => JsonSerializer.SerializeToUtf8Bytes(new { domain = "World.GOV/credits/1", decision = this });
}

public sealed record SignedCredit(CreditDecision Decision, string Signature);
public sealed record CreditPosting(long ContributorId, long Amount);
public sealed record CreditTransaction(string Id, SignedCredit Evidence, ImmutableArray<CreditPosting> Postings);
public sealed record CreditStatement(string Head, ImmutableArray<CreditTransaction> History,
    ImmutableSortedDictionary<long, long> Balances);

// Offline custodian API. The verifier, checkpoint and current admissions must come from
// independent protected custody. No trust roots or balances are read from the ledger.
public static class ContributorCredits
{
    public const string Genesis = "World.GOV/credits/1";
    public const int Limit = 1024;
    private static readonly JsonSerializerOptions Strict = new()
    {
        MaxDepth = 6, AllowDuplicateProperties = false, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true
    };

    public static CreditStatement Reconcile(ReadOnlySpan<byte> history, string checkpoint,
        long issuerId, ECDsa verifier, Func<long, long, VerifiedInclusion?> current,
        ImmutableArray<SignedCredit> append = default, CancellationToken token = default)
        => ReconcileReviewed(history, checkpoint, issuerId, verifier, current, null, append, token);

    public static CreditStatement ReconcileReviewed(ReadOnlySpan<byte> history, string checkpoint,
        long issuerId, ECDsa verifier, Func<long, long, VerifiedInclusion?> current,
        Func<long, long, VerifiedExploit.Acceptance?>? discoveries,
        ImmutableArray<SignedCredit> append = default, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        Require(history.Length is > 0 and <= 4194304 && issuerId > 0 && verifier.KeySize == 256 &&
            (append.IsDefault || append.Length <= Limit));
        using var document = JsonDocument.Parse(history.ToArray(), new() { MaxDepth = 6, AllowDuplicateProperties = false });
        var root = document.RootElement;
        Require(root.ValueKind == JsonValueKind.Array && root.GetArrayLength() <= Limit);
        var head = Genesis;
        var rows = ImmutableArray.CreateBuilder<CreditTransaction>();
        var balances = ImmutableSortedDictionary.CreateBuilder<long, long>();
        var active = new Dictionary<(long Repository, long Pull), CreditTransaction>();
        var seen = new HashSet<string>();
        var decisions = new HashSet<string>();
        var work = new HashSet<string>();
        var targets = new HashSet<(string, string)>();
        var duplicates = new HashSet<string>();
        var revisions = new HashSet<string>();
        var approvals = new HashSet<string>();
        var pulls = new HashSet<(long, long)>();
        var changed = new HashSet<(long, long)>();

        foreach (var item in root.EnumerateArray())
            Apply(item.Deserialize<SignedCredit>(Strict) ?? throw Invalid(), false);
        Require(head == checkpoint);
        if (!append.IsDefault)
            foreach (var next in append) Apply(next ?? throw Invalid(), true);

        // Recheck only surviving awards so a revocation can itself be recorded.
        foreach (var (key, transaction) in active)
        {
            token.ThrowIfCancellationRequested();
            var a = transaction.Evidence.Decision.Admission;
            var proof = current(key.Repository, key.Pull) ?? throw Invalid();
            if (a.Basis.Category == "institutional")
            {
                var accepted = discoveries?.Invoke(key.Repository, key.Pull) ?? throw Invalid();
                Require(accepted.Admission == a && accepted.Approval.History[0].Utc <= transaction.Evidence.Decision.Utc &&
                    accepted.Approval.History.All(d => d.Editor != issuerId));
            }
            Require(proof.RepositoryId == a.RepositoryId && proof.PullRequest == a.PullRequest &&
                proof.ApprovalCurrent && proof.IncludedInReviewedHistory && proof.Review == a.Basis &&
                proof.MergedCommit == a.Basis.Inclusion && proof.WorkId == a.WorkId &&
                proof.ApprovingEditor == a.EditorId && proof.Consent && !proof.Authors.IsDefault &&
                proof.Authors is [var author] && author == a.ContributorId);
        }
        token.ThrowIfCancellationRequested();
        return new(head, rows.ToImmutable(), balances.ToImmutable());

        void Apply(SignedCredit signed, bool retry)
        {
            token.ThrowIfCancellationRequested();
            var d = signed.Decision ?? throw Invalid();
            var a = d.Admission ?? throw Invalid();
            var b = a.Basis ?? throw Invalid();
            Require(d.IssuerId == issuerId && a.RepositoryId > 0 && a.PullRequest > 0 &&
                a.ContributorId > 0 && a.ContributorId != ConstitutionalCredits.AccountId &&
                a.EditorId > 0 && a.EditorId != a.ContributorId && issuerId != a.ContributorId &&
                issuerId != a.EditorId && d.Utc.Offset == TimeSpan.Zero && d.Utc != default &&
                Hash(d.DecisionRef) && Hash(a.WorkId) && Hash(b.Revision) && Hash(b.DuplicateKey) &&
                Hash(b.Approval) && Hash(b.Inclusion, 40) && b.Owner == "World.GOV" && a.RepositoryId == 1451890424 &&
                b.Target is { Length: > 0 and <= 128 } && b.Target.All(c => char.IsAsciiLetterOrDigit(c) || c == '-') &&
                d.Reason is { Length: > 0 and <= 160 } && !string.IsNullOrWhiteSpace(d.Reason) &&
                !d.Reason.Any(c => char.IsControl(c) || char.IsSurrogate(c)) &&
                (d.Previous == Genesis || Hash(d.Previous)) &&
                d.Action is "award" or "correct" or "reverse" && (d.Replaces == null || Hash(d.Replaces)) &&
                signed.Signature is { Length: 88 });
            long amount = b.Category switch
            {
                "source" => 100,
                "incident" => 500,
                "developer" => 200,
                "satire" => 200,
                "institutional" => 1000,
                _ => throw Invalid()
            };
            var digest = SHA256.HashData(d.SigningBytes());
            Require(verifier.VerifyHash(digest, Convert.FromBase64String(signed.Signature)));
            var id = Convert.ToHexStringLower(digest);
            if (!seen.Add(id))
            {
                Require(retry);
                return;
            }
            Require(d.Previous == head && decisions.Add(d.DecisionRef) && rows.Count < Limit &&
                (rows.Count == 0 || rows[^1].Evidence.Decision.Utc <= d.Utc));

            var key = (a.RepositoryId, a.PullRequest);
            // A second transition in the same batch could hide a new award from
            // the independent inclusion check by immediately reversing it.
            if (retry) Require(changed.Add(key));
            ImmutableArray<CreditPosting> postings;
            if (d.Action == "award")
            {
                Require(d.Replaces == null && work.Add(a.WorkId) && targets.Add((b.Category, b.Target)) &&
                    duplicates.Add(b.DuplicateKey) && revisions.Add(b.Revision) && approvals.Add(b.Approval) &&
                    pulls.Add(key));
                postings = [new(a.ContributorId, amount)];
            }
            else
            {
                if (!active.Remove(key, out var prior) || prior.Id != d.Replaces) throw Invalid();
                var old = prior.Evidence.Decision.Admission;
                Require(old == (a with { ContributorId = old.ContributorId }) &&
                    (d.Action == "correct") == (old.ContributorId != a.ContributorId));
                postings = d.Action == "correct"
                    ? [new(old.ContributorId, -amount), new(a.ContributorId, amount)]
                    : [new(old.ContributorId, -amount)];
            }
            foreach (var posting in postings)
            {
                var value = checked(balances.GetValueOrDefault(posting.ContributorId) + posting.Amount);
                Require(value >= 0);
                if (value == 0) balances.Remove(posting.ContributorId);
                else balances[posting.ContributorId] = value;
            }
            var transaction = new CreditTransaction(id, signed, postings);
            if (d.Action != "reverse") active.Add(key, transaction);
            rows.Add(transaction);
            // Even at capacity every outstanding award must still be reversible.
            Require(rows.Count + active.Count <= Limit);
            head = id;
        }
    }

    private static bool Hash(string? value, int size = 64) =>
        value?.Length == size && value.All(char.IsAsciiHexDigitLower) && value.Any(c => c != '0');

    private static InvalidDataException Invalid() => new("Unverified or conflicting credit evidence.");
    private static void Require(bool valid)
    {
        if (!valid) throw Invalid();
    }
}
