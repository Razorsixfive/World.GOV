using System.Text;
using System.Text.Json;
using World.GOV.Core;
using World.GOV.Core.Government;
using Xunit;
using static World.GOV.Core.Government.ConstitutionalOutcome;

namespace World.GOV.Tests;

public sealed class ConstitutionalExperimentTests
{
    [Fact]
    public void EverySupportedPlanHasBoundedOrderedReplay()
    {
        for (int mask = 0; mask < 1024; mask++)
        {
            bool Bit(int index) => (mask & (1 << index)) != 0;
            var plan = new ConstitutionalExperiment(Bit(0), Bit(1), Bit(2), Bit(3), Bit(4),
                Bit(5), Bit(6), Bit(7), Bit(8), Bit(9) ? 1 : 0);
            if (plan.Ranked && !plan.Crown)
            {
                Assert.Throws<InvalidOperationException>(() => plan.Run());
                continue;
            }
            var run = plan.Run();
            Assert.Equal(plan.Crown ? ConstitutionalRules.MaximumSteps : 9, run.Count);
            Assert.Equal(JsonSerializer.Serialize(run), JsonSerializer.Serialize(plan.Run()));
            Assert.True(run.Select(x => x.Command.Effective).SequenceEqual(run.Select(x => x.Command.Effective).Order()));
            Assert.InRange(plan.Export('A').Length, 1, ConstitutionalExperiment.MaxExportBytes);
            var expected = !plan.Oversight ? AuthorityDenied :
                plan.ShiftSeat && plan.Supermajority ? ConfidenceLost : ConfidenceRetained;
            Assert.Equal(expected, run[^1].Outcome);
        }
    }

    [Fact]
    public void GrantsAndRepresentationAffectOnlyTheirOwnBranch()
    {
        var original = new ConstitutionalExperiment().Run();
        var before = JsonSerializer.Serialize(original);
        var changed = new ConstitutionalExperiment(Regional: false, SecondChamber: true, AppealCourt: true,
            ShiftSeat: true, Supermajority: true).Run();
        Assert.Equal([ElectionResolved, CoalitionFormed, Authorized, Authorized, AuthorityDenied,
            Authorized, AuthorityDenied, Authorized, ConfidenceRetained], original.Select(t => t.Outcome));
        Assert.Equal([ElectionResolved, CoalitionFormed, AuthorityDenied, AuthorityDenied, Authorized,
            AuthorityDenied, Authorized, MinoritySupportRequired, ConfidenceLost], changed.Select(t => t.Outcome));
        Assert.DoesNotContain(changed[^1].After.Officeholders, h => h.Office == "cabinet");
        Assert.NotSame(original[0].Before.Arrangement.Offices, changed[0].Before.Arrangement.Offices);
        Assert.Equal(before, JsonSerializer.Serialize(original));
    }

    [Fact]
    public void FailedQuorumCannotAuthorizeWinnerAndCrownCannotHaveTwoSuccessors()
    {
        var plan = new ConstitutionalExperiment(Crown: true, FullQuorum: true, Seed: 1);
        var crisis = plan.Run();
        Assert.Equal([AbdicationRecorded, SuccessionCrisis, RegencyEstablished, ElectionPending],
            crisis.Take(4).Select(t => t.Outcome));
        Assert.Equal(AuthorityDenied, crisis[^2].Outcome);
        var ranked = (plan with { Ranked = true, Seed = 0 }).Run();
        Assert.Equal([AbdicationRecorded, AccessionRecorded, AuthorityDenied, ElectionResolved],
            ranked.Take(4).Select(t => t.Outcome));
        Assert.Equal(Authorized, ranked[^2].Outcome);
    }

    [Fact]
    public void UnknownReferenceRetainsPrecisionAndCannotAdmitUntrustedText()
    {
        var publication = new string('a', 64);
        Assert.True(HistoricalQuery.TryParse("-0600", out var date));
        var input = new HistoricalCompilerInput(1, "DK", null, new() { CountryId = "DK" }, [], [], [], []);
        var snapshot = HistoricalCompiler.Compile(input, date);
        var before = JsonSerializer.Serialize(snapshot);
        var reference = ExperimentReference.Capture(snapshot, publication);
        var plan = new ConstitutionalExperiment();
        plan.Run();
        var text = Encoding.UTF8.GetString(plan.Export('B', reference));
        Assert.StartsWith("WORLD.GOV · COUNTERFACTUAL · SIM-SANDBOX-v1 · B", text);
        Assert.Contains(publication + " · DK · -0600", text);
        Assert.Contains("PossiblePeriodGap=True", text);
        Assert.Equal(before, JsonSerializer.Serialize(snapshot));
        Assert.Throws<InvalidOperationException>(() => ExperimentReference.Capture(snapshot with { At = "0000" }, publication));
        Assert.Throws<InvalidOperationException>(() => ExperimentReference.Capture(snapshot with { CountryId = "DK\n" }, publication));
        Assert.Throws<InvalidOperationException>(() => ExperimentReference.Capture(snapshot, "<script>"));
        Assert.Throws<InvalidOperationException>(() => ExperimentReference.Capture(
            HistoricalCompiler.Compile(HistoricalCompilerInput.Limited("DK"), date), publication));
        Assert.Throws<ArgumentOutOfRangeException>(() => plan.Export('C'));
        Assert.Throws<InvalidOperationException>(() => (plan with { Seed = -1 }).Run());
    }

    [Fact]
    public void SharedReplayRejectsExtraCommandsAndUnknownActions()
    {
        var audit = new ConstitutionalExperiment(Crown: true).Run();
        var opening = audit[0].Before;
        var commands = audit.Select(t => t.Command).ToArray();
        var scenario = new ConstitutionalScenario(1, audit[0].Scenario, "Test", opening.Effective,
            opening.Arrangement, opening.Officeholders, [], [], commands);
        Assert.Equal(12, ConstitutionalRules.Replay(scenario).Count);
        Assert.Throws<InvalidOperationException>(() => ConstitutionalRules.Replay(scenario with
        {
            Commands = [.. commands, commands[^1] with { Id = "extra" }]
        }));
        Assert.Throws<InvalidOperationException>(() => ConstitutionalRules.Replay(scenario with
        {
            Commands = [commands[0] with { Action = (ConstitutionalAction)999 }]
        }));
    }
}
