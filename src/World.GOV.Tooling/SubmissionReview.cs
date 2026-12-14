using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using World.GOV.Web.Services;

namespace World.GOV.Tooling;

// A projection of private maintainer records. Never an authorization token.
public sealed record SubmissionReview(string Owner, string Country, string Kind, string Id, string Publication,
    string BaseRevision, DraftBinding? Binding, string? LockSha256, string Sha256, string DuplicateKey,
    string[] Findings, string[] RequiredReviews, string Status, string Head);

public sealed partial class DraftCatalog
{
    private static readonly JsonSerializerOptions ReviewJson = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase, MaxDepth = 5, AllowDuplicateProperties = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true
    };

    private sealed record Decision(string Previous, string Action, string Reviewer, string Reason,
        string Sources, string Uncertainty, string Corrections, string Evidence);

    public SubmissionReview InspectSubmission(string publication, ReadOnlySpan<byte> proposal,
        string? trustedJournalPath = null, CancellationToken token = default)
        => InspectSubmission(publication, proposal, trustedJournalPath, token, out _);

    public CreditBasis InspectCreditBasis(string publication, ReadOnlySpan<byte> proposal,
        string trustedJournalPath, CancellationToken token = default)
    {
        InspectSubmission(publication, proposal, trustedJournalPath, token, out var basis);
        return basis ?? throw new InvalidDataException("A current reviewed inclusion is required.");
    }

    private SubmissionReview InspectSubmission(string publication, ReadOnlySpan<byte> proposal,
        string? trustedJournalPath, CancellationToken token, out CreditBasis? basis)
    {
        basis = null;
        token.ThrowIfCancellationRequested();
        if (publication.Length != 64 || publication.Any(c => !char.IsAsciiHexDigitLower(c)) ||
            proposal.Length is 0 or > StudioDraft.Limit || _authored.IsFixture ||
            _authored.Incidents.Count + _authored.Sources.Count > 8192)
            throw new InvalidDataException("Invalid intake bounds or selection.");

        var copy = proposal.ToArray();
        using var doc = JsonDocument.Parse(copy, new() { MaxDepth = 10, AllowDuplicateProperties = false });
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("status", out var status) ||
            !status.ValueEquals("proposal") || !root.TryGetProperty("fields", out var fields) ||
            fields.ValueKind != JsonValueKind.Object || fields.GetPropertyCount() > 20)
            throw new InvalidDataException("Expected one Studio proposal.");

        var draft = StudioDraft.Decode(StudioPublication.CreateIndex(_authored, publication), copy);
        foreach (var value in draft.Values.Values)
        {
            var run = 1;
            for (var i = 1; i < value.Length; i++)
            {
                run = value[i] == value[i - 1] ? run + 1 : 1;
                if (run > 64) throw new InvalidDataException("Repetitive input requires manual triage.");
            }
        }
        var complete = draft.Kind is "source" or "incident" or "satire" or "developer";
        var kind = draft.Kind == "source" ? "source" : "incident";
        var target = new DraftTarget(kind, draft.Id, draft.Country, null, "add");
        if (Profile is { } profile && complete)
        {
            var pack = profile.Plan.Packs.Single(p => p.Owner == draft.Country);
            if (draft.Owner == "World.GOV.Content" && kind == "incident" &&
                profile.Manifest?.RecordSchemas != PackManifest.Independent)
                throw new InvalidDataException("External incident requires independent schema support.");
            target = target with { Binding = new(pack.Id, draft.Country, profile.Fingerprint(pack), BaseRevision) };
        }

        string[] findings = [];
        if (complete)
        {
            var result = Evaluate([new("submission", 1, target, root.GetProperty("record"))], token);
            if (result.Changes.Single().Status != "proposed" || result.Findings.Any(f => f.Severity == "ERROR"))
                throw new InvalidDataException("Overlay failed. Review the proposal offline.");
            findings = result.Findings.Select(f => f.Code).Distinct().Order(StringComparer.Ordinal).ToArray();
        }

        // Stable across pretty-printing and field ordering. Never substitute this for the byte digest.
        var duplicate = Digest(new { draft.Country, draft.Kind, draft.Id,
            fields = draft.Values.OrderBy(pair => pair.Key, StringComparer.Ordinal).ToArray() });
        string[] reviews = draft.Kind switch
        {
            "satire" or "developer" => ["history", draft.Kind],
            "translation" => ["history", "language"],
            _ => ["history"]
        };
        var review = new SubmissionReview(draft.Owner, draft.Country, draft.Kind, draft.Id, publication,
            BaseRevision, target.Binding, Profile?.LockSha256, Convert.ToHexStringLower(SHA256.HashData(copy)),
            duplicate, findings, reviews, complete ? "validated" : "assembly-required", "");
        review = review with { Head = Digest(new { format = 1, review }) };
        if (trustedJournalPath != null)
            review = Replay(review, ContentProfiles.Input(trustedJournalPath, token), out basis);
        if (!IsCurrent(token)) throw new InvalidDataException("Restage against the current base.");
        token.ThrowIfCancellationRequested();
        return review;
    }

    private static string Digest<T>(T value) =>
        Convert.ToHexStringLower(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value, ReviewJson)));

    private static SubmissionReview Replay(SubmissionReview review, byte[] journal, out CreditBasis? basis)
    {
        basis = null;
        var rows = JsonSerializer.Deserialize<Decision[]>(journal, ReviewJson);
        if (rows is not { Length: > 0 and <= 12 }) throw new InvalidDataException("Invalid journal size.");
        var reviewers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var remaining = review.RequiredReviews.ToHashSet(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            if (row is null || row.Previous != review.Head || row.Reviewer.Length is < 1 or > 64 ||
                row.Reviewer.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-') ||
                new[] { row.Reason, row.Sources, row.Uncertainty, row.Corrections, row.Evidence }
                    .Any(s => string.IsNullOrWhiteSpace(s) || s.Length > 512 || s.Any(char.IsControl)))
                throw new InvalidDataException("Invalid or stale review entry.");

            var next = (review.Status, row.Action) switch
            {
                ("validated", "open") => "review",
                ("review", _) when remaining.Remove(row.Action) && reviewers.Add(row.Reviewer) => "review",
                ("review", "approve") when remaining.Count == 0 && reviewers.Add(row.Reviewer) => "approved",
                ("review" or "approved" or "assembly-required", "correct") => "corrections-requested",
                ("validated" or "assembly-required" or "review" or "approved", "reject") => "rejected",
                ("validated" or "assembly-required" or "review" or "approved" or "corrections-requested", "withdraw") => "withdrawn",
                ("approved", "include") when IsHash(row.Evidence, 40) => "included",
                ("included", "publish") when IsHash(row.Evidence, 64) && row.Evidence != review.Publication => "published",
                ("included" or "published", "revert") when IsHash(row.Evidence, 40) => "reverted",
                _ => throw new InvalidDataException("Unsupported review transition.")
            };
            if (next == "included")
                basis = new(review.Owner, review.Kind, review.Id, review.Sha256, review.DuplicateKey,
                    review.Head, row.Evidence);
            if (next == "reverted") basis = null;
            review = review with { Status = next, Head = Digest(row) };
        }
        return review;

        static bool IsHash(string value, int length) =>
            value.Length == length && value.All(char.IsAsciiHexDigitLower) && value.Any(c => c != '0');
    }
}
