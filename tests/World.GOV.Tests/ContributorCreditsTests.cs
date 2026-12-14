using System.Security.Cryptography;
using System.Text.Json;
using World.GOV.Core;
using World.GOV.Tooling;
using Xunit;
using static World.GOV.Tooling.ContributorCredits;

namespace World.GOV.Tests;

public sealed partial class ContributorCreditsTests : IDisposable
{
    private readonly ECDsa _key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    private static readonly CreditBasis Basis = new("World.GOV", "source", "SRC-DE-TRIAL",
        new('a', 64), new('b', 64), new('c', 64), new('d', 40));
    private static readonly CreditAdmission Case = new(1451890424, 17, Basis, new('e', 64), 100, 200);
    private static readonly CreditDecision Award = new(Genesis, "award", null, Case, 300, new('f', 64),
        "Source accepted", DateTimeOffset.UnixEpoch);
    private static readonly VerifiedInclusion Verified = new(Case.RepositoryId, 17, Basis, Basis.Inclusion,
        Case.WorkId, [100], true, 200, true, true);

    public void Dispose() => _key.Dispose();

    private SignedCredit Sign(CreditDecision decision) =>
        new(decision, Convert.ToBase64String(_key.SignData(decision.SigningBytes(), HashAlgorithmName.SHA256)));

    private static byte[] Save(CreditStatement statement) =>
        JsonSerializer.SerializeToUtf8Bytes(statement.History.Select(t => t.Evidence));

    private CreditStatement Start(CreditDecision d) =>
        Reconcile("[]"u8, Genesis, 300, _key, (_, _) => Verified, [Sign(d)]);

    [Fact]
    public void CorrectionTransfersOnceAndReversalRetainsEvidence()
    {
        var first = Start(Award);
        Assert.Equal(100, first.Balances[100]);
        Assert.Equal(first.Head, Start(Award).Head);
        var bytes = Save(first);
        var move = Award with { Previous = first.Head, Replaces = first.Head, Action = "correct",
            DecisionRef = new('1', 64), Admission = Case with { ContributorId = 101 }, Reason = "Corrected attribution" };
        var corrected = Reconcile(bytes, first.Head, 300, _key, (_, _) => Verified with { Authors = [101] },
            [Sign(Award), Sign(move), Sign(move)]);
        Assert.Equal(100, corrected.Balances.Single().Value);
        Assert.Equal(101, corrected.Balances.Single().Key);
        Assert.Equal(0, corrected.History[1].Postings.Sum(p => p.Amount));
        var cancel = move with { Previous = corrected.Head, Replaces = corrected.Head, Action = "reverse",
            DecisionRef = new('2', 64), Reason = "Reviewed revert" };
        var reversed = Reconcile(Save(corrected), corrected.Head, 300, _key, (_, _) => null, [Sign(cancel)]);
        Assert.Throws<InvalidDataException>(() => Reconcile(bytes, first.Head, 300, _key, (_, _) => null,
            [Sign(move), Sign(cancel)]));
        Assert.Empty(reversed.Balances);
        Assert.Equal(3, reversed.History.Length);
        Assert.Equal(first.History[0].Id, reversed.History[0].Id);
        Assert.Equal(0, reversed.History.SelectMany(t => t.Postings).Sum(p => p.Amount));
        Assert.Equal(reversed.Head, Reconcile(Save(reversed), reversed.Head, 300, _key, (_, _) => null,
            [Sign(Award), Sign(cancel)]).Head);
        Assert.Throws<InvalidDataException>(() => Reconcile(bytes, corrected.Head, 300, _key, (_, _) => Verified));
        Assert.Throws<InvalidDataException>(() => Reconcile(Save(corrected), corrected.Head, 300, _key, (_, _) => null,
            [Sign(cancel with { Replaces = first.Head })]));
        Assert.Equal(first.Head, Reconcile(bytes, first.Head, 300, _key, (_, _) => Verified).Head);
    }

    [Fact]
    public void NoAuthorityFromNamesClaimsSignaturesAloneOrOutdatedApprovals()
    {
        foreach (var proof in new VerifiedInclusion?[] { null, Verified with { Consent = false }, Verified with { Authors = [] },
            Verified with { Authors = [100, 101] }, Verified with { Authors = [100, 100] },
            Verified with { Authors = [101] }, Verified with { ApprovingEditor = 100 },
            Verified with { RepositoryId = 1 }, Verified with { PullRequest = 18 },
            Verified with { IncludedInReviewedHistory = false }, Verified with { ApprovalCurrent = false },
            Verified with { MergedCommit = new('1', 40) }, Verified with { Review = Basis with { Approval = new('2', 64) } } })
            Assert.Throws<InvalidDataException>(() => Reconcile("[]"u8, Genesis, 300, _key, (_, _) => proof, [Sign(Award)]));
        foreach (var claim in new[] { Case with { ContributorId = 0 }, Case with { ContributorId = 200 },
            Case with { ContributorId = 300 }, Case with { ContributorId = ConstitutionalCredits.AccountId },
            Case with { RepositoryId = 2 }, Case with { Basis = Basis with { Owner = "World.GOV.Content" } },
            Case with { Basis = Basis with { Category = "commit" } }, Case with { EditorId = 300 } })
            Assert.Throws<InvalidDataException>(() => Reconcile("[]"u8, Genesis, 300, _key,
                (_, _) => Verified with { Authors = [claim.ContributorId], ApprovingEditor = claim.EditorId,
                    RepositoryId = claim.RepositoryId, Review = claim.Basis }, [Sign(Award with { Admission = claim })]));
        var signed = Sign(Award);
        using var rogue = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        Assert.Throws<InvalidDataException>(() => Reconcile("[]"u8, Genesis, 300, rogue, (_, _) => Verified, [signed]));
        Assert.Throws<InvalidDataException>(() => Reconcile("[]"u8, Genesis, 300, _key, (_, _) => Verified,
            [signed with { Decision = Award with { Reason = "Razorsixfive" } }]));
    }

    [Fact]
    public void ConflictsAndSplitClaimsCannotIncreaseThePool()
    {
        var first = Start(Award);
        var other = Case with { PullRequest = 18, WorkId = new('2', 64), Basis = Basis with {
            Target = "SRC-DE-OTHER", DuplicateKey = new('3', 64), Revision = new('4', 64), Approval = new('5', 64) } };
        var next = Award with { Previous = first.Head, Admission = other, DecisionRef = new('1', 64) };
        CreditStatement Add(CreditDecision decision) => Reconcile(Save(first), first.Head, 300, _key,
            (_, pull) => pull == 17 ? Verified : Verified with { PullRequest = pull, WorkId = decision.Admission.WorkId,
                Review = decision.Admission.Basis }, [Sign(decision)]);
        Assert.Equal(200, Add(next).Balances[100]);
        foreach (var duplicate in new[] { other with { WorkId = Case.WorkId }, other with { PullRequest = 17 },
            other with { Basis = other.Basis with { Target = Basis.Target } },
            other with { Basis = other.Basis with { DuplicateKey = Basis.DuplicateKey } },
            other with { Basis = other.Basis with { Approval = Basis.Approval } }, other with { Basis = other.Basis with { Revision = Basis.Revision } } })
            Assert.Throws<InvalidDataException>(() => Add(next with { Admission = duplicate }));
        foreach (var conflict in new[] { next with { Previous = Genesis }, next with { DecisionRef = Award.DecisionRef },
            next with { Utc = Award.Utc.AddTicks(-1) }, next with { Utc = Award.Utc.ToOffset(TimeSpan.FromHours(1)) } })
            Assert.Throws<InvalidDataException>(() => Add(conflict));
    }

    [Fact]
    public void FullLedgerReservesRoomToReverseEveryOutstandingAward()
    {
        static string Hash(int n) => n.ToString("x64");
        var awards = new List<SignedCredit>();
        var proofs = new Dictionary<long, VerifiedInclusion>();
        var previous = Genesis;
        for (int i = 1; i <= Limit / 2 + 1; i++)
        {
            var basis = Basis with { Category = "incident", Target = $"DE-1900-{i}", Approval = Hash(i),
                Revision = Hash(i + Limit), DuplicateKey = Hash(i + 2 * Limit) };
            var a = Case with { PullRequest = i, ContributorId = long.MaxValue, Basis = basis, WorkId = Hash(i + 3 * Limit) };
            proofs.Add(i, Verified with { PullRequest = i, Review = basis, WorkId = a.WorkId, Authors = [a.ContributorId] });
            var d = Award with { Previous = previous, Admission = a, DecisionRef = Hash(i + 4 * Limit) };
            awards.Add(Sign(d));
            previous = Convert.ToHexStringLower(SHA256.HashData(d.SigningBytes()));
        }
        var full = Reconcile("[]"u8, Genesis, 300, _key, (_, pull) => proofs[pull], [.. awards.SkipLast(1)]);
        Assert.Equal(Limit / 2 * 500L, full.Balances[long.MaxValue]);
        var saved = Save(full);
        Assert.Throws<InvalidDataException>(() =>
            Reconcile(saved, full.Head, 300, _key, (_, pull) => proofs[pull], [awards.Last()]));
        var undo = new List<SignedCredit>();
        previous = full.Head;
        foreach (var t in full.History)
        {
            var d = t.Evidence.Decision with { Action = "reverse", Previous = previous, Replaces = t.Id,
                DecisionRef = Hash(5 * Limit + undo.Count), Reason = "Reverted" };
            undo.Add(Sign(d));
            previous = Convert.ToHexStringLower(SHA256.HashData(d.SigningBytes()));
        }
        var empty = Reconcile(saved, full.Head, 300, _key, (_, _) => null, [.. undo]);
        Assert.Empty(empty.Balances);
        Assert.Equal(Limit, Reconcile(Save(empty), empty.Head, 300, _key, (_, _) => null).History.Length);
    }

    [Fact]
    public void StrictHistoryLimitsAndCancellation()
    {
        Assert.Throws<InvalidDataException>(() => Reconcile(new byte[4194305], Genesis, 300, _key, (_, _) => null));
        Assert.Throws<InvalidDataException>(() => Reconcile(JsonSerializer.SerializeToUtf8Bytes(new int[Limit + 1]),
            Genesis, 300, _key, (_, _) => null));
        Assert.Throws<OperationCanceledException>(() => Reconcile("[]"u8, Genesis, 300, _key, (_, _) => null, token: new(true)));
        foreach (var input in new[] { "[{\"Balance\":1}]", "[{\"Signature\":null,\"Signature\":1}]", "[[[[[[[]]]]]]]", "[{" })
            Assert.ThrowsAny<JsonException>(() => Reconcile(System.Text.Encoding.UTF8.GetBytes(input), Genesis, 300, _key, (_, _) => null));
    }
}
