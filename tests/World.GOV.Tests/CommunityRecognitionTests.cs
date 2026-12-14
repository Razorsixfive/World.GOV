using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using World.GOV.Core;
using World.GOV.Tooling;
using Xunit;
using static World.GOV.Tooling.ContributorCredits;

namespace World.GOV.Tests;

public sealed partial class ContributorCreditsTests
{
    private static readonly string Publication = new('a', 64);
    private static string Pin(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
    private static ProfileReview Consent(long id) => new(id, $"Clerk-{id:x8}", id, true, true, Award.Utc);

    [Fact]
    public void RecognitionReplaysAttributionWithdrawalAndModeration()
    {
        var proofs = new Dictionary<long, VerifiedInclusion>();
        var decisions = new List<SignedCredit>();
        var head = Genesis;
        void Append(CreditDecision decision)
        {
            var a = decision.Admission;
            proofs[a.PullRequest] = Verified with { PullRequest = a.PullRequest, Review = a.Basis,
                WorkId = a.WorkId, Authors = [a.ContributorId] };
            decision = decision with { Previous = head, DecisionRef = (decisions.Count + 1).ToString("x64") };
            decisions.Add(Sign(decision));
            head = Pin(decision.SigningBytes());
        }

        string[] categories = ["source", "incident", "satire", "developer", "source", "source", "source", "source"];
        for (int i = 0; i < categories.Length; i++)
        {
            var basis = Basis with { Category = categories[i], Target = $"TEST-{i}", Approval = (10 + i).ToString("x64"),
                Revision = (20 + i).ToString("x64"), DuplicateKey = (30 + i).ToString("x64") };
            Append(Award with { Admission = Case with { ContributorId = 100 + Math.Max(0, i - 4),
                PullRequest = i + 1, Basis = basis, WorkId = (40 + i).ToString("x64") } });
        }

        byte[]? Project(Func<long, ProfileReview?> review) => CommunityRecognition.Project(
            JsonSerializer.SerializeToUtf8Bytes(decisions), head, 300, _key, (_, pull) => proofs[pull],
            review, Publication, Award.Utc);
        CommunityBoard Read(byte[] data) => CommunityBoard.Read(data, Pin(data), Publication, Award.Utc);
        var original = Project(Consent)!;
        Assert.Equal(original, Project(Consent));
        var leader = Read(original).Profiles[0];
        Assert.Equal(1100, leader.Credits);
        Assert.Equal(5, leader.Medals.Count());
        Assert.Equal(new[] { "Alias", "Sources", "Incidents", "Developer", "Satire" },
            JsonDocument.Parse(original).RootElement.GetProperty("Profiles")[0].EnumerateObject().Select(p => p.Name));
        Assert.Null(Project(id => id <= 101 ? Consent(id) : null));
        Assert.Null(Project(id => Consent(id) with { Approved = false }));
        Assert.DoesNotContain(Read(Project(id => Consent(id) with { Consented = id != 100 })!).Profiles,
            p => p.Alias == leader.Alias);
        foreach (var invalid in new[] { Consent(100) with { Alias = "Razorsixfive" }, Consent(100) with { Alias = "<img>" },
            Consent(100) with { ReservedFor = 101 }, Consent(100) with { ReviewedUtc = Award.Utc.AddDays(-1) },
            Consent(101), Consent(100) with { Alias = Consent(101).Alias } })
            Assert.Throws<InvalidDataException>(() => Project(id => id == 100 ? invalid : Consent(id)));

        var prior = decisions[1].Decision;
        proofs[2] = proofs[2] with { ApprovalCurrent = false };
        Assert.Throws<InvalidDataException>(() => Project(Consent));
        var correction = prior with { Action = "correct", Replaces = Pin(prior.SigningBytes()),
            Admission = prior.Admission with { ContributorId = 101 } };
        Append(correction);
        var corrected = Read(Project(Consent)!);
        Assert.Equal(600, corrected.Profiles[0].Credits);
        Assert.Equal(600, corrected.Profiles[1].Credits);
        Assert.DoesNotContain("Distinguished public servant", corrected.Profiles[0].Medals);
        Append(correction with { Action = "reverse", Replaces = head });
        Assert.All(Read(Project(Consent)!).Profiles, p => Assert.DoesNotContain("History keeper", p.Medals));
    }

    [Fact]
    public void BoundedPagesShareRanksAndRejectStaleOrMalformedSnapshots()
    {
        var profiles = Enumerable.Range(1, CommunityBoard.Maximum)
            .Select(i => new CommunityProfile(Consent(i).Alias, 1, 0, 0, 0)).ToArray();
        var board = new CommunityBoard(1, Publication, Award.Utc, profiles);
        var bytes = JsonSerializer.SerializeToUtf8Bytes(board);
        var parsed = CommunityBoard.Read(bytes, Pin(bytes), Publication, Award.Utc);
        Assert.Equal(2, parsed.Page(51).Count());
        Assert.All(parsed.Page(51), row => Assert.Equal(1, row.Rank));
        Assert.Throws<ArgumentOutOfRangeException>(() => parsed.Page(int.MaxValue));
        Assert.Throws<InvalidDataException>(() => CommunityBoard.Read(bytes, Genesis, Publication, Award.Utc));
        Assert.Throws<InvalidDataException>(() => CommunityBoard.Read(bytes, Pin(bytes), Basis.Approval, Award.Utc));
        foreach (var now in new[] { Award.Utc.AddDays(1), Award.Utc.AddTicks(-1) })
            Assert.Throws<InvalidDataException>(() => CommunityBoard.Read(bytes, Pin(bytes), Publication, now));
        foreach (var broken in new[] { board with { Format = 2 }, board with { Profiles = [] },
            board with { Profiles = profiles.Reverse().ToArray() },
            board with { Profiles = [.. profiles, profiles[0]] },
            board with { Profiles = [profiles[0] with { Sources = 2 }, .. profiles.Skip(1)] },
            board with { Profiles = [profiles[0] with { Sources = -1 }, .. profiles.Skip(1)] } })
        {
            var data = JsonSerializer.SerializeToUtf8Bytes(broken);
            Assert.Throws<InvalidDataException>(() => CommunityBoard.Read(data, Pin(data), Publication, Award.Utc));
        }
        var huge = new byte[CommunityBoard.Limit + 1];
        Assert.Throws<InvalidDataException>(() => CommunityBoard.Read(huge, Pin(huge), Publication, Award.Utc));
        var extra = Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(bytes).Replace("\"Alias\"", "\"Account\":42,\"Alias\""));
        Assert.ThrowsAny<JsonException>(() => CommunityBoard.Read(extra, Pin(extra), Publication, Award.Utc));
    }
}
