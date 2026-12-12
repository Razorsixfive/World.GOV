using World.GOV.Core.Government;
using Xunit;
using static World.GOV.Core.Government.CitizenAction;

namespace World.GOV.Tests;

public sealed class CitizenSessionTests
{
    private static CitizenSession Run(params CitizenAction[] actions)
    {
        var session = new CitizenSession();
        foreach (var action in actions)
        {
            var revision = session.Receipts.Count;
            Assert.True(session.TryApply(revision, action));
            Assert.False(session.TryApply(revision, action));
        }
        return session;
    }

    [Fact]
    public void MissingFormsAndPrematureOrUnknownCommandsCannotBypassReview()
    {
        var session = Run(CitizenAction.File);
        Assert.Equal(CitizenStage.Missing, session.Stage);
        foreach (var invalid in new[] { CitizenAction.File, Review, Pay, Submit, Appeal, AttachA, (CitizenAction)999 })
            Assert.False(session.TryApply(1, invalid));
        Assert.False(session.TryApply(0, Refer));
        Assert.Single(session.Receipts);
        Assert.Equal(100.25m, session.Balance);
    }

    [Fact]
    public void ReferralChargesOnceAndIssuesFormsInOrder()
    {
        var session = Run(CitizenAction.File, Refer, Pay);
        Assert.Equal(84.01m, session.Balance);
        Assert.False(session.TryApply(3, Pay));
        Assert.True(session.TryApply(3, Review));
        Assert.Equal(CitizenStage.FormB, session.Stage);
        Assert.False(session.TryApply(4, Submit));
        Assert.True(session.TryApply(4, AttachA));
        Assert.True(session.TryApply(5, Submit));
        Assert.Equal(CitizenStage.Approved, session.Stage);
    }

    [Fact]
    public void ClosureStillAllowsOneComplaintAndAppealWithDeterministicReceipts()
    {
        var actions = new[] { CitizenAction.File, Retry, Extend, RetryAgain, Refer, Pay, Review, Complain, Appeal, AttachA, Submit };
        var session = Run(actions);
        Assert.Equal(CitizenSession.MaxActions, session.Receipts.Count);
        Assert.Equal(2, session.Failures);
        Assert.Equal(new DateOnly(2027, 1, 1), session.Receipts[1].Deadline);
        Assert.Equal(new DateOnly(2028, 1, 1), session.Receipts[2].Deadline);
        Assert.Equal(CitizenStage.Exhausted, session.Receipts[3].Result);
        Assert.Equal(CitizenStage.Refused, session.Receipts[6].Result);
        Assert.Equal(CitizenStage.Approved, session.Stage);
        Assert.Equal(Run(actions).Receipts.ToArray(), session.Receipts.ToArray());
        Assert.Empty(session.Choices);
        Assert.All(actions, a => Assert.False(session.TryApply(actions.Length, a)));
    }

    [Fact]
    public void AllPathsTerminateWithinBudgetAndCannotChangeAnotherDesk()
    {
        var independent = Run(CitizenAction.File, Retry);
        var lengths = new List<int>();
        void Explore(CitizenAction[] prefix)
        {
            Assert.True(prefix.Length <= CitizenSession.MaxActions);
            var desk = Run(prefix);
            if (desk.Choices.Count == 0)
            {
                Assert.Equal(CitizenStage.Approved, desk.Stage);
                Assert.Equal(84.01m, desk.Balance);
                lengths.Add(prefix.Length);
            }
            foreach (var choice in desk.Choices) Explore([.. prefix, choice]);
        }
        Explore([]);
        Assert.Equal(new[] { 6, 8, 11 }, lengths.Order());
        Assert.Equal(CitizenStage.Deferred, independent.Stage);
        Assert.Equal(100.25m, independent.Balance);
    }
}
