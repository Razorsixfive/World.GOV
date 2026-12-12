using System.Text.Json;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed class LegislativeRuntimeTests
{
    private static readonly DateOnly Day = new(2100, 1, 5);
    private readonly GovernmentCatalog catalog = GovernmentCatalog.Load(ContentCatalog.FindRepositoryRoot());

    private static Bill Law(string id = "a") =>
        new(id, Day, "sim-clerk", "sim-clerk", 3, 2, "sim-heir", "central", id, id, true, Day);

    private static LegalMotion Judge(string id, LegalAction action, string? related = null, bool? finding = null) =>
        new(id, Day, "sim-judge", "central", action, "a", related, Finding: finding);

    private FictionalLegislation Run(Bill[] bills, LegalMotion[]? motions = null, int through = 0) =>
        LegislativeRuntime.Preview(catalog, "constitution-monarchy", "sign-records-act", new(1, Day.AddDays(through), bills, motions ?? []));

    [Fact]
    public void DemonstrationIsReplayableAndDoesNotMutateTheAdmittedTimeline()
    {
        var before = JsonSerializer.Serialize(catalog.ConstitutionalScenarios);
        var first = LegislativeRuntime.Demonstrate(catalog);
        var bytes = JsonSerializer.SerializeToUtf8Bytes(first, GovernmentCatalog.JsonOptions);
        var copy = JsonSerializer.Deserialize<FictionalLegislation>(bytes, GovernmentCatalog.JsonOptions)!;
        var replay = LegislativeRuntime.Preview(catalog, copy.Scenario, copy.Checkpoint, copy.Facts);
        Assert.Equal(bytes, JsonSerializer.SerializeToUtf8Bytes(replay, GovernmentCatalog.JsonOptions));
        Assert.Equal(["permit-two"], first.ControllingVersions);
        Assert.Empty(first.Exemptions);
        Assert.Equal(before, JsonSerializer.Serialize(catalog.ConstitutionalScenarios));
        Assert.Contains(first.Audit, r => r.Outcome == "GOV-LEG-003");
        Assert.Single(first.Audit, r => r.Outcome == "Invalidate");
    }

    [Fact]
    public void DeniedStagesAndTieCannotEnactOrInvalidate()
    {
        var result = Run([Law(), Law("b") with { Sponsor = "sim-judge" }, Law("c") with { Reviewer = "sim-heir" },
            Law("d") with { Signer = "sim-sovereign" }, Law("e") with { No = 3 }, Law("f") with { Scope = "north" }],
            [Judge("wrong", LegalAction.Invalidate) with { Actor = "sim-clerk" }]);
        Assert.Equal(["a"], result.ActiveVersions);
        Assert.Equal(5, result.Audit.Count(r => r.Outcome == "GOV-LEG-005"));
        Assert.Contains(result.Audit, r => r.Entry == "wrong" && r.Required == new ConstitutionalGrant(ConstitutionalPower.Judge, "central"));
        Assert.Contains(result.Audit, r => r.Entry == "e" && r.Outcome == "Rejected");
    }

    [Fact]
    public void TransitionPreservesPriorVersionAndSimultaneousSuccessorsUseOrdinalIds()
    {
        var b = Law() with { Id = "b", Change = LawChange.Amend, Previous = "a", Effective = Day.AddDays(1), TransitionUntil = Day.AddDays(2) };
        var c = b with { Id = "c" };
        var transition = Run([Law(), b], through: 1);
        Assert.Equal(["a"], transition.ActiveVersions);
        Assert.Contains(transition.Audit, r => r.Outcome == "Transition" && r.Related == "a");
        var result = Run([c, b, Law()], through: 2);
        Assert.Equal(["b"], result.ActiveVersions);
        Assert.Equal(Run([Law(), b, c], through: 2).Audit.ToArray(), result.Audit.ToArray());
        Assert.Contains(result.Audit, r => r.Outcome == "GOV-LEG-002" && r.Entry == "c");
        Assert.Contains(result.Audit, r => r.Outcome == "Amend" && r.Version == "a");
    }

    [Fact]
    public void ReplacementThenRepealRetainsBothIdentitiesAndBlocksDependants()
    {
        var result = Run([Law(), Law("b") with { Dependencies = ["a"] },
            Law("c") with { Change = LawChange.Replace, Previous = "a", Effective = Day.AddDays(1) },
            Law("a") with { Id = "d", Effective = Day.AddDays(2) }],
            [Judge("end", LegalAction.Repeal) with { Actor = "sim-clerk", Version = "c", Date = Day.AddDays(2) }], 2);
        Assert.Equal(["b"], result.ActiveVersions);
        Assert.Empty(result.ControllingVersions);
        Assert.Contains(result.Audit, r => r.Outcome == "GOV-LEG-002" && r.Related == "a");
        Assert.Contains(result.Audit, r => r.Outcome == "IdentityReserved");
        Assert.Contains(result.Audit, r => r.Outcome == "Repeal" && r.Version == "c");
    }

    [Fact]
    public void EmergencyPrecedenceEndsAtExclusiveSunsetAndExtensionsAreBounded()
    {
        var urgent = Law("urgent") with { Subject = "a", Require = false, Emergency = true, Sunset = Day.AddDays(2) };
        Assert.Equal(["urgent"], Run([Law(), urgent], through: 1).ControllingVersions);
        var expired = Run([Law(), urgent], through: 2);
        Assert.Equal(["a"], expired.ControllingVersions);
        Assert.Contains(expired.Audit, r => r.Outcome == "GOV-LEG-004");
        var bills = new List<Bill> { urgent };
        for (int i = 1; i <= 4; i++)
            bills.Add(urgent with { Id = $"r{i}", Change = LawChange.Renew, Previous = bills[^1].Id,
                Effective = Day.AddDays(i), Sunset = Day.AddDays(i + 2) });
        var result = Run(bills.ToArray(), through: 4);
        Assert.Equal(["r3"], result.ActiveVersions);
        Assert.Contains(result.Audit, r => r.Outcome == "GOV-LEG-007");
        Assert.Contains(result.Audit, r => r.Outcome == "RenewalLimit");
        Assert.Contains(Run([urgent, bills[1] with { Change = LawChange.Amend }], through: 1).Audit,
            r => r.Outcome == "RenewalRequired");
    }

    [Fact]
    public void ScopeAndContradictionRequireAnAuthorizedResolution()
    {
        Bill[] bills = [Law(), Law("b") with { Subject = "a", Require = false }, Law("c")];
        var failed = Run(bills, [Judge("wrong", LegalAction.Jurisdiction, "c")]);
        Assert.Equal(["c"], failed.ControllingVersions);
        Assert.Contains(failed.Audit, r => r.Outcome == "GOV-LEG-006");
        var settled = Run(bills, [Judge("settle", LegalAction.Jurisdiction, "b")]);
        Assert.Equal(["a", "c"], settled.ControllingVersions);
    }

    [Fact]
    public void CentralGrantsDoNotMergeDistrictsOrAuthorizeForeignDependencies()
    {
        var north = Law("north") with { District = "north", Subject = "a", Require = false };
        var result = Run([Law(), north, Law("link") with { Dependencies = ["north"] }],
            [Judge("keep", LegalAction.Uphold), Judge("move", LegalAction.Jurisdiction, "north")]);
        Assert.Equal(["a", "north"], result.ControllingVersions);
        Assert.Contains(result.Audit, r => r.Outcome == "Uphold");
        Assert.Contains(result.Audit, r => r.Entry == "move" && r.Outcome == "GOV-LEG-006");
        Assert.Contains(result.Audit, r => r.Entry == "link" && r.Outcome == "GOV-LEG-006");
        Assert.DoesNotContain(result.Audit, r => r.Outcome == "GOV-LEG-003");
    }

    [Fact]
    public void InterpretationsBindMatchingPrecedentsAndRemandReopensTheQuestion()
    {
        var result = Run([Law(), Law("b") with { Subject = "a" }],
            [Judge("one", LegalAction.Interpret, finding: false),
             Judge("two", LegalAction.Interpret, "one", false) with { Version = "b" },
             Judge("three", LegalAction.Interpret, finding: true),
             Judge("wrong", LegalAction.Interpret, "one", true) with { Version = "b" },
             Judge("z", LegalAction.Remand, "one")]);
        Assert.Contains(result.Audit, r => r.Outcome == "ConflictingDecision");
        Assert.Contains(result.Audit, r => r.Outcome == "PrecedentConflict");
        Assert.Contains(result.Audit, r => r.Outcome == "Interpret" && r.Related == "one");
        Assert.Empty(result.ControllingVersions);
    }

    [Fact]
    public void AppealsOnlyFollowAcceptedEarlierReceiptsAndCannotLoop()
    {
        var grant = Judge("grant", LegalAction.Exempt) with { Actor = "sim-clerk", Party = "sim-builder" };
        var motions = new List<LegalMotion> { grant, Judge("m0", LegalAction.ReviewExemption, "grant", false) };
        for (int i = 1; i <= 5; i++) motions.Add(Judge($"m{i}", LegalAction.Appeal, $"m{i - 1}", true));
        motions.Add(Judge("self", LegalAction.Appeal, "self", false));
        motions.Add(Judge("twice", LegalAction.Appeal, "m0", false));
        var result = Run([Law()], motions.ToArray());
        Assert.Equal(["grant"], result.Exemptions);
        Assert.Equal(2, result.Audit.Count(r => r.Outcome == "InvalidReference"));
        Assert.Single(result.Audit, r => r.Outcome == "AppealLimit");
    }

    [Fact]
    public void MaximumChainAndCycleTerminateWithinTheDocketBudget()
    {
        var chain = Enumerable.Range(0, LegislativeRuntime.Limit).Select(i => Law($"v{i:D3}") with
        {
            Dependencies = i == LegislativeRuntime.Limit - 1 ? [] : [$"v{i + 1:D3}"]
        }).ToArray();
        Assert.Equal(chain.Length, Run(chain).ControllingVersions.Count);
        chain[^1] = chain[^1] with { Dependencies = ["v000"] };
        var cycle = Run(chain);
        Assert.Empty(cycle.ControllingVersions);
        Assert.Equal(chain.Length, cycle.Audit.Count(r => r.Outcome == "GOV-LEG-001"));
        Assert.Throws<ArgumentException>(() => Run([.. chain, Law()]));
    }

    [Fact]
    public void MalformedRulesFailBeforeModelDiagnostics()
    {
        foreach (var b in new[] { Law() with { Id = "../history" }, Law() with { Emergency = true },
            Law() with { No = -1 }, Law() with { Sunset = Day }, Law() with { Effective = Day.AddDays(-1) },
            Law() with { Dependencies = ["x", "x"] }, Law() with { Change = (LawChange)99 },
            Law() with { Dependencies = Enumerable.Range(0, 9).Select(i => $"v{i}").ToArray() } })
            Assert.Throws<ArgumentException>(() => Run([b]));
        Assert.Throws<ArgumentException>(() => Run([Law()], [Judge("a", LegalAction.Uphold)]));
        Assert.Throws<ArgumentException>(() => Run([Law()], [Judge("b", LegalAction.Interpret)]));
    }
}
