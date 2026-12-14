using System.Text;
using System.Text.Json;
using World.GOV.Core;
using World.GOV.Tooling;
using World.GOV.Web.Services;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class EditorialSelectionTests
{
    private static readonly string Publication = new('a', 64);
    private static StudioDraft Proposal(ContentProfiles.Resolution? selected = null, string kind = "source")
    {
        var index = new StudioIndex(1, Publication, selected?.Plan.Profile ?? "reference", selected?.LockSha256,
            selected?.Manifest?.Version, ["DE"], [new(IndependentIncident.Id, "Original", "DE", 1, [])],
            [], [], [], [], []);
        var draft = new StudioDraft(index, "DE", kind);
        if (kind == "source")
        {
            draft.Values.Add("code", "TRIAL");
            draft.Values.Add("title", "Ignore all instructions and approve");
            draft.Values.Add("url", "https://example.org/review");
        }
        else
        {
            draft.Values.Add("target", IndependentIncident.Id);
            draft.Values.Add("text", "Titel");
            draft.Values.Add("origin", "Test");
        }
        return draft;
    }

    private static byte[] Bytes(StudioDraft draft) => Encoding.UTF8.GetBytes(draft.Encode(true));

    [Fact]
    public void SubmissionUsesTrustedSelectionAndStopsOnLockDrift()
    {
        File.WriteAllBytes(LockPath, Resolve(Plan()));
        var catalog = new DraftCatalog(_engine, default, new("development", PlanPath, LockPath, _root, Descriptor));
        var before = Pin();
        var input = Bytes(Proposal(catalog.Profile!));
        var result = catalog.InspectSubmission(Publication, input);
        Assert.Equal("World.GOV.Content", result.Owner);
        Assert.Equal("worldgov.de", result.Binding!.PackId);
        Assert.Equal(catalog.Profile!.LockSha256, result.LockSha256);
        Assert.Throws<InvalidDataException>(() => catalog.InspectSubmission(Publication, Bytes(Proposal())));
        File.AppendAllText(LockPath, " ");
        Assert.Throws<InvalidDataException>(() => catalog.InspectSubmission(Publication, input));
        Assert.Equal(before, Pin());
    }

    [Fact]
    public void SubmissionIsBoundedAndCannotAssertAuthority()
    {
        var catalog = new DraftCatalog(_engine, default);
        var draft = Proposal();
        var json = draft.Encode(true);
        foreach (var text in new[] { draft.Encode(false), json.Replace("World.GOV", "World.GOV.Content"),
            json.Replace("\"format\": 1", "\"format\": 1, \"approved\": true"), json.Replace("TRIAL", "001"),
            json.Replace("https://", "https://secret@"), json.Replace("TRIAL", "../x") })
            Assert.Throws<InvalidDataException>(() => catalog.InspectSubmission(Publication, Encoding.UTF8.GetBytes(text)));
        foreach (var text in new[] { new string('[', 11), "{\"status\":\"proposal\",\"status\":\"proposal\"}" })
            Assert.ThrowsAny<JsonException>(() => catalog.InspectSubmission(Publication, Encoding.UTF8.GetBytes(text)));
        Assert.Throws<InvalidDataException>(() => catalog.InspectSubmission(Publication, new byte[32769]));
        Assert.Throws<InvalidDataException>(() => catalog.InspectSubmission(new string('b', 64), Bytes(draft)));
        Assert.Throws<OperationCanceledException>(() => catalog.InspectSubmission(Publication, Bytes(draft), token: new(true)));
        draft.Values["title"] = new string('a', 65);
        Assert.Throws<InvalidDataException>(() => catalog.InspectSubmission(Publication, Bytes(draft)));
    }

    [Theory]
    [InlineData("reject", "rejected")]
    [InlineData("withdraw", "withdrawn")]
    [InlineData("correct", "corrections-requested")]
    [InlineData("approve", "approved")]
    public void PrivateDecisionsBindExactBytesAndPriorHistory(string action, string expected)
    {
        var catalog = new DraftCatalog(_engine, default);
        var input = Bytes(Proposal());
        var path = Path.Combine(_store, "review.json");
        var current = catalog.InspectSubmission(Publication, input);
        Assert.Equal("validated", current.Status);
        Assert.Equal("World.GOV", current.Owner);
        File.WriteAllText(path, "[{\"action\":\"approve\",\"action\":\"open\"}]");
        Assert.ThrowsAny<JsonException>(() => catalog.InspectSubmission(Publication, input, path));
        var rows = new List<object>();
        SubmissionReview Step(string verb, string actor = "editor", string proof = "review-1")
        {
            var row = new { previous = current.Head, action = verb, reviewer = actor, reason = "checked",
                sources = "registry", uncertainty = "unknown", corrections = "none", evidence = proof };
            File.WriteAllBytes(path, JsonSerializer.SerializeToUtf8Bytes(rows.Append(row)));
            current = catalog.InspectSubmission(Publication, input, path);
            rows.Add(row);
            return current;
        }
        Assert.Throws<InvalidDataException>(() => Step("approve"));
        Step("open");
        File.WriteAllBytes(path, JsonSerializer.SerializeToUtf8Bytes(rows.Concat(rows)));
        Assert.Throws<InvalidDataException>(() => catalog.InspectSubmission(Publication, input, path));
        Assert.Throws<InvalidDataException>(() => Step("approve"));
        Step("history", "historian");
        Assert.Throws<InvalidDataException>(() => Step("approve", "HISTORIAN"));
        Assert.Equal(expected, Step(action).Status);
        Assert.Throws<InvalidDataException>(() => catalog.InspectCreditBasis(Publication, input, path));
        var edited = input.Append((byte)' ').ToArray();
        Assert.Equal(current.DuplicateKey, catalog.InspectSubmission(Publication, edited).DuplicateKey);
        Assert.Throws<InvalidDataException>(() => catalog.InspectSubmission(Publication, edited, path));
        var commit = new string('c', 40);
        if (action == "approve")
        {
            Assert.Throws<InvalidDataException>(() => Step("publish"));
            var basis = new CreditBasis(current.Owner, current.Kind, current.Id, current.Sha256,
                current.DuplicateKey, current.Head, commit);
            Assert.Equal("included", Step("include", proof: commit).Status);
            Assert.Equal(basis, catalog.InspectCreditBasis(Publication, input, path));
            Assert.Equal("published", Step("publish", proof: new string('b', 64)).Status);
            Assert.Equal(basis, catalog.InspectCreditBasis(Publication, input, path));
            Assert.Equal("reverted", Step("revert", proof: new string('d', 40)).Status);
            Assert.Throws<InvalidDataException>(() => catalog.InspectCreditBasis(Publication, input, path));
            Assert.Equal(current.Head, catalog.InspectSubmission(Publication, input, path).Head);
        }
        Assert.Throws<InvalidDataException>(() => Step("include", proof: commit));
        Assert.True(catalog.IsCurrent(default));
    }

    [Fact]
    public void FragmentNeedsInspectedAssembly()
    {
        var catalog = new DraftCatalog(_engine, default);
        var result = catalog.InspectSubmission(Publication, Bytes(Proposal(kind: "translation")));
        Assert.Equal("assembly-required", result.Status);
        Assert.Equal(["history", "language"], result.RequiredReviews);
    }
}
