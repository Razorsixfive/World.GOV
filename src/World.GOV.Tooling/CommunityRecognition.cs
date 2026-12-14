using System.Security.Cryptography;
using System.Text.Json;
using World.GOV.Core;

namespace World.GOV.Tooling;

// Current private publication review, independent of consent to keep the credit journal.
public sealed record ProfileReview(long Account, string Alias, long ReservedFor, bool Consented,
    bool Approved, DateTimeOffset ReviewedUtc);

public static class CommunityRecognition
{
    // Null means remove any old projection. Do not accept caller-constructed balances.
    public static byte[]? Project(ReadOnlySpan<byte> history, string checkpoint, long issuerId, ECDsa verifier,
        Func<long, long, VerifiedInclusion?> current, Func<long, ProfileReview?> review,
        string publication, DateTimeOffset reviewedUtc, CancellationToken token = default)
    {
        var statement = ContributorCredits.Reconcile(history, checkpoint, issuerId, verifier, current, token: token);
        var profiles = new List<CommunityProfile>();
        var aliases = new HashSet<string>();
        var surviving = statement.History.Select(row => row.Evidence.Decision)
            .GroupBy(d => (d.Admission.RepositoryId, d.Admission.PullRequest))
            .Select(group => group.Last()).Where(d => d.Action != "reverse")
            .Select(d => d.Admission).GroupBy(a => a.ContributorId);
        if (statement.History.Any(row => row.Evidence.Decision.Utc > reviewedUtc))
            throw new InvalidDataException();

        foreach (var group in surviving)
        {
            token.ThrowIfCancellationRequested();
            var consent = review(group.Key);
            if (consent is not { Consented: true, Approved: true }) continue;
            if (consent.Account != group.Key || consent.ReservedFor != group.Key ||
                !consent.ReviewedUtc.EqualsExact(reviewedUtc) || !CommunityBoard.ValidAlias(consent.Alias) ||
                !aliases.Add(consent.Alias)) throw new InvalidDataException();
            int Count(string category) => group.Count(a => a.Basis.Category == category);
            var profile = new CommunityProfile(consent.Alias, Count("source"), Count("incident"),
                Count("developer"), Count("satire"));
            if (profile.Count != group.Count() || profile.Credits != statement.Balances[group.Key])
                throw new InvalidDataException();
            profiles.Add(profile);
        }

        token.ThrowIfCancellationRequested();
        if (profiles.Count < CommunityBoard.Minimum) return null;
        var board = new CommunityBoard(1, publication, reviewedUtc, profiles.OrderByDescending(p => p.Credits)
            .ThenBy(p => p.Alias, StringComparer.Ordinal).ToArray());
        var bytes = JsonSerializer.SerializeToUtf8Bytes(board);
        CommunityBoard.Read(bytes, Convert.ToHexStringLower(SHA256.HashData(bytes)), publication, reviewedUtc);
        return bytes;
    }
}
