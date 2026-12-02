using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests
{
    [Fact]
    public void CrownLosesExecutivePrivilegesWhileLawAndInstitutionalHistorySurvive()
    {
        var input = Run().State;
        var result = Run(input, "constitution-monarchy");
        var transitions = Transitions(result.State);
        Assert.Equal(12, result.Operations);
        Assert.Equal([
            ConstitutionalOutcome.Authorized, ConstitutionalOutcome.AbdicationRecorded, ConstitutionalOutcome.AccessionRecorded,
            ConstitutionalOutcome.CeremonyRetained, ConstitutionalOutcome.ConstitutionMigrated, ConstitutionalOutcome.AuthorityDenied,
            ConstitutionalOutcome.AuthorityDenied, ConstitutionalOutcome.Authorized, ConstitutionalOutcome.ConstitutionRolledBack,
            ConstitutionalOutcome.InstitutionalFork, ConstitutionalOutcome.Authorized, ConstitutionalOutcome.AuthorityDenied
        ], transitions.Select(x => x.Outcome));
        Assert.Equal("sim-heir", Assert.Single(transitions[2].Details));
        Assert.Equal(["annual-seal"], transitions[3].Details);
        Assert.Equal([GovernmentSystem.ConstitutionalMonarchy, GovernmentSystem.RepresentativeDemocracy], transitions[4].After.Arrangement.Systems);
        Assert.Contains("crown/Executive/central", transitions[4].Details);
        Assert.Equal("charter-one", transitions[8].Command.Subject);
        Assert.Equal("charter-three", transitions[8].After.Arrangement.Id);
        Assert.Equal([GovernmentSystem.Dictatorship], transitions[9].After.Arrangement.Systems);
        Assert.DoesNotContain(transitions[9].After.Officeholders, x => x.Office == "crown");
        Assert.Contains("archive", transitions[^1].After.InstitutionalRegister);
        Assert.Equal(["continuity-act", "emergency-act", "records-act"], transitions[^1].After.LawRegister);
        Assert.Equal(Json(input.Cases[0]), Json(result.State.Cases[0]));
        Assert.Equal(Json(input.Audit), Json(result.State.Audit.Take(input.Audit.Count)));
        Assert.Equal(Json(input.Reports), Json(result.State.Reports.Take(input.Reports.Count)));
        Assert.Equal(input.Outbox, result.State.Outbox);
        Assert.Empty(result.State.Revolutions);
        Assert.Equal(Json(transitions), Json(Transitions(Run(input, "constitution-monarchy").State)));
        Assert.Equal(0, Run(result.State, "constitution-monarchy").Operations);
    }

    [Theory]
    [InlineData("constitution-royal-crisis", 2)]
    [InlineData("constitution-vacant-crown", 0)]
    public void NoAutomaticAccessionWhenClaimsAreMissingOrDisputed(string scenario, int claims)
    {
        var transitions = Transitions(Run(scenario: scenario).State);
        var crisis = transitions[1];
        Assert.Equal(ConstitutionalOutcome.SuccessionCrisis, crisis.Outcome);
        Assert.Equal(claims, crisis.Details.Count);
        Assert.DoesNotContain(crisis.After.Officeholders, x => x.Office == "crown");
        Assert.Equal(ConstitutionalOutcome.AuthorityDenied, transitions[2].Outcome);
        Assert.Null(transitions[2].After.Regent);
        Assert.Equal("sim-regent", transitions[3].After.Regent);
        Assert.Equal(ConstitutionalOutcome.Authorized, transitions[4].Outcome);
        Assert.Equal(ConstitutionalOutcome.AuthorityDenied, transitions[5].Outcome);
    }

    [Fact]
    public void ElectionCoalitionAndConfidenceOperateWithinTheirConstitutionalScopes()
    {
        var steps = Transitions(Run(scenario: "constitution-federal-coalition").State).ToDictionary(x => x.Command.Id);
        Assert.Equal(ConstitutionalOutcome.ElectionPending, steps["tied-election"].Outcome);
        Assert.Equal(new DateOnly(2100, 1, 5), steps["certified-election"].Before.TermEnds);
        Assert.Equal("sim-second", Assert.Single(steps["certified-election"].Details));
        Assert.Equal(new DateOnly(2100, 1, 9), steps["certified-election"].After.TermEnds);
        Assert.Equal(ConstitutionalOutcome.AuthorityDenied, steps["cross-region-denied"].Outcome);
        Assert.Equal(ConstitutionalOutcome.Authorized, steps["within-region-authorized"].Outcome);
        Assert.Equal(ConstitutionalOutcome.CoalitionConflict, steps["coalition-conflict"].Outcome);
        Assert.Equal(["retention"], steps["coalition-conflict"].Details);
        Assert.Equal("renewable", steps["coalition-compromise"].After.Coalition!.Compromises["retention"]);
        Assert.Equal(ConstitutionalOutcome.ConfidenceRetained, steps["confidence-retained"].Outcome);
        Assert.Null(steps["coalition-ends"].After.Coalition);
        Assert.Equal(ConstitutionalOutcome.MinoritySupportRequired, steps["minority-blocked"].Outcome);
        Assert.Equal(ConstitutionalOutcome.Authorized, steps["minority-supported"].Outcome);
        Assert.Equal(ConstitutionalOutcome.ConfidenceLost, steps["confidence-lost"].Outcome);
        Assert.Null(steps["confidence-lost"].After.TermEnds);
        Assert.Null(steps["confidence-lost"].After.Coalition);
        Assert.DoesNotContain(steps["confidence-lost"].After.Officeholders, x => x.Office == "cabinet");
        Assert.Equal(["sim-second"], steps["confidence-lost"].Details);
    }

    [Fact]
    public void ElectionsRejectUnregisteredCandidatesAndCannotStartBeforeTermExpires()
    {
        var path = "government/constitution/simulations/constitution-federal-coalition.json";
        Change(path, json =>
        {
            json["commands"]![0]!["effective"] = "2100-01-02";
            json["commands"]![1]!["ballots"]![0]!["candidate"] = "sim-unregistered";
        });
        var history = Transitions(Run(scenario: "constitution-federal-coalition").State);
        Assert.Equal(ConstitutionalOutcome.AuthorityDenied, history[0].Outcome);
        Assert.Equal(ConstitutionalOutcome.ElectionPending, history[1].Outcome);
        Assert.Equal("sim-first", history[1].After.Officeholders.Single(x => x.Office == "cabinet").Person);
    }

    [Fact]
    public void IndependentPeersHaveNoSharedExecutiveAuthorization()
    {
        var transitions = Transitions(Run(scenario: "constitution-peers").State);
        Assert.Equal([GovernmentSystem.Anarchy], transitions[0].Before.Arrangement.Systems);
        Assert.Equal(ConstitutionalOutcome.AuthorityDenied, transitions[0].Outcome);
        Assert.Equal(ConstitutionalOutcome.Authorized, transitions[1].Outcome);
    }

    [Fact]
    public void ConstitutionalReviewSharesBudgetsAndResumesFromVerifiedArchive()
    {
        Change("government/government.json", json => json["limits"]!["operationsPerRun"] = 2);
        var catalog = Catalog();
        var engine = new GovernmentEngine(catalog);
        var result = engine.Run(new(), "constitution-monarchy", Epoch, demonstration: true);
        Assert.Equal(2, result.Operations);
        Assert.Single(result.State.Pending);
        Assert.Empty(result.State.Outbox);
        var store = Store();
        var saved = store.Save(result.State, 0);
        Assert.Equal(Json(saved), Json(store.Load()));
        var archive = GovernmentArchive.Pack(saved, catalog);
        var restored = GovernmentArchive.Unpack(archive.Index, path => archive.Files[path], catalog,
            Path.Combine(_root, "schemas", "government-state-v1.schema.json"));
        Assert.Equal(Json(Transitions(saved)), Json(Transitions(restored)));
        Assert.Equal(saved.Pending, restored.Pending);
        Assert.Equal(0, engine.Run(restored, null, Epoch, demonstration: true).Operations);

        var passes = 1;
        while (restored.Pending.Count > 0 && passes < 8)
        {
            result = engine.Run(restored, "constitution-monarchy", Epoch, demonstration: true);
            Assert.Equal(2, result.Operations);
            restored = result.State;
            passes++;
        }
        Assert.Equal(6, passes);
        Assert.Empty(restored.Pending);
        Assert.Equal(12, Transitions(restored).Length);
        Assert.Empty(restored.Outbox);
        Assert.DoesNotContain(GovernmentProjection.Create(catalog, restored, Epoch).Keys, x => x.Contains("SIM-CONSTITUTION", StringComparison.Ordinal));
        Assert.Throws<InvalidOperationException>(() => GovernmentStateStore.Validate(restored with { CanonicalRepository = catalog.Configuration.Repository }, catalog));
        restored.Audit[0] = restored.Audit[0] with { ConstitutionalTransition = null };
        Assert.Throws<InvalidOperationException>(() => GovernmentStateStore.Validate(restored, catalog));
    }

    [Fact]
    public void LowerDepthLimitsDeferConstitutionalStepsWithoutInvalidatingTheCatalog()
    {
        Change("government/government.json", json => json["limits"]!["messageDepth"] = 1);
        var partial = Run(scenario: "constitution-monarchy");
        Assert.Equal(2, partial.Operations);
        Assert.Equal(2, Assert.Single(partial.State.Pending).Depth);
        Assert.Equal(0, Run(partial.State, "constitution-monarchy").Operations);
        Change("government/government.json", json => json["limits"]!["messageDepth"] = 16);
        var completed = Run(partial.State, "constitution-monarchy");
        Assert.Equal(10, completed.Operations);
        Assert.Empty(completed.State.Pending);
    }

    [Fact]
    public void ConstitutionalRouteRequiresAnExplicitLocalRunAndKeepsExistingGates()
    {
        var catalog = Catalog();
        var state = GovernmentInitialization.Create(catalog, Epoch);
        Assert.Throws<InvalidOperationException>(() => new GovernmentEngine(catalog).Run(state, "constitution-peers", Epoch, demonstration: true));
        Assert.DoesNotContain(state.Audit, x => x.ConstitutionalTransition is not null);
        Change("government/agencies/doj/agency.json", json => json["enabled"] = false);
        Assert.Equal(0, Run(scenario: "constitution-peers").Operations);
    }

    [Fact]
    public void ConstitutionalInputSchemaAndPolicyValidationRejectInvalidPlans()
    {
        var path = "government/constitution/simulations/constitution-federal-coalition.json";
        Change(path, json => json["commands"]![0]!["action"] = "Unknown");
        Assert.Contains(Catalog().Errors, e => e.Contains("Schema validation failed", StringComparison.Ordinal));
        Change(path, json =>
        {
            json["commands"]![0]!["action"] = "Election";
            json["commands"]![0]!["ballots"]![1]!["elector"] = "sim-ink";
        });
        Assert.Contains(Catalog().Errors, e => e.Contains("invalid grants, ballots or support", StringComparison.Ordinal));
        Change("government/agencies/doj/agency.json", json =>
        {
            var schedules = json["schedules"]!.AsArray();
            schedules[0] = new JsonObject { ["cadence"] = "daily", ["eventType"] = "constitution.review" };
        });
        Assert.Contains(Catalog().Errors, e => e.Contains("constitutional simulations cannot be scheduled", StringComparison.Ordinal));
    }

    private static ConstitutionalTransition[] Transitions(GovernmentState state) => state.Audit.OrderBy(x => x.Event.Depth)
        .Select(x => x.ConstitutionalTransition).OfType<ConstitutionalTransition>().ToArray();

    private static string Json<T>(T value) => JsonSerializer.Serialize(value, GovernmentCatalog.JsonOptions);
}
