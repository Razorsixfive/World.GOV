using System.Text.Json;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests
{
    [Fact]
    public async Task OperationsAndTraceReconcileToTheAdmittedCaseAfterReopening()
    {
        var state = Run().State;
        var portal = await Portal(state);
        var snapshot = await portal.ReadOperationsManifestAsync(default);
        var agencies = await portal.ReadWorkloadAsync(default);
        Assert.Equal(state.Audit.Count, agencies.Sum(a => a.Decisions));
        Assert.Equal(state.Reports.Count, snapshot.Reports);
        Assert.Equal(state.Cases.SelectMany(c => c.Funding).Sum(f => f.Allocated), agencies.Sum(a => a.Allocated));
        var (rows, pages) = await portal.ReadOperationsWindowAsync(1, snapshot.Cases, default);
        Assert.Equal(1, pages);
        var window = OperationsWindow.Measure(rows);
        Assert.Equal(new OperationsWindow(1, 1, 0, 0, 0, 1), window);
        Assert.Equal(2, window.Debt);
        var detail = await portal.ReadTraceAsync(rows.Single().Id, default);
        var before = JsonSerializer.Serialize(detail);
        var trace = AdministrativeTrace.Create(detail);
        Assert.Equal(state.Audit.Select(d => d.Id), trace.Steps.Select(s => s.Decision.Id));
        Assert.Contains(trace.Steps, s => s.Decision.Status == "Closed");
        Assert.Contains(trace.Steps, s => s.Decision.Status == "Reopened");
        Assert.Equal(state.Cases.Single().Committees.Count, trace.Steps.Count(s => s.Committee != null));
        Assert.Equal(state.Cases.Single().Funding.Count, trace.Steps.Count(s => s.Funding != null));
        Assert.All(trace.Steps, s => Assert.Equal(GovernmentEngine.StableId(s.Decision.Id, "report"), s.Report?.Id));
        Assert.Equal(JsonSerializer.Serialize(trace), JsonSerializer.Serialize(AdministrativeTrace.Create(detail)));
        Assert.Equal(before, JsonSerializer.Serialize(detail));
        await Assert.ThrowsAsync<InvalidDataException>(() => portal.ReadOperationsWindowAsync(2, 1, default));
        await Assert.ThrowsAsync<InvalidDataException>(() => portal.ReadOperationsWindowAsync(1, 2, default));
        await Assert.ThrowsAsync<InvalidDataException>(() => portal.ReadTraceAsync("../state", default));
    }

    [Fact]
    public void MissingDisclosureNeverCreatesAShortcut()
    {
        var catalog = Catalog();
        var state = CompleteReview("intelligence-review", catalog);
        var hidden = state.Audit.Single(d => d.Operation == "signal.review");
        var report = GovernmentEngine.StableId(hidden.Id, "report");
        var index = state.Reports.FindIndex(r => r.Id == report);
        state.Reports[index] = state.Reports[index] with { ApprovedForPublicRelease = false };
        state.Outbox.RemoveAll(e => e.ReportId == report);
        var files = GovernmentProjection.Create(catalog, state, Epoch);
        var detail = Assert.IsType<PublicCase>(files["cases/INT-001.json"]);
        var trace = AdministrativeTrace.Create(detail);
        Assert.Equal(state.Audit.Count - 1, trace.Steps.Count);
        Assert.DoesNotContain(trace.Steps, s => s.Decision.Id == hidden.Id || s.Report?.Id == report);
        Assert.Null(trace.Steps.Single(s => s.Decision.Event.CausationId == hidden.Id).Parent);
        var first = detail.Timeline.First(d => d.Finding is not null);
        var forged = first with { Finding = first.Finding! with
            { Links = [new(GovernmentEngine.StableId(first.Id, "report"), report, "cites report")] } };
        Assert.Throws<InvalidDataException>(() => AdministrativeTrace.Create(detail with { Timeline = [forged] }));
        Assert.Throws<InvalidDataException>(() => AdministrativeTrace.Create(detail with { Reports = state.Reports }));
        Assert.Throws<InvalidDataException>(() => AdministrativeTrace.Create(detail with
            { Record = detail.Record with { ApprovedForPublicRelease = false } }));
    }

    private static AdministrativeDecision EventStep(int id, int depth, int? cause = null) =>
        new($"EV-{id}", new($"EV-{id}", "test", "AA", "BB", Epoch, "CASE", "CASE",
            cause.HasValue ? $"EV-{cause}" : null, depth), "funding.reject", "test", "Registered", "Funding Rejected", []);

    private static AdministrativeTrace SyntheticTrace(params AdministrativeDecision[] steps) =>
        AdministrativeTrace.Create(new(new() { Id = "CASE", ApprovedForPublicRelease = true }, steps, []));

    [Fact]
    public void CausalDirectionIsIndependentOfAuditOrderAndTimestamps()
    {
        var root = EventStep(1, 0);
        var child = EventStep(2, 1, 1);
        var first = child with { Event = child.Event with { ScheduledForLater = true } };
        var trace = SyntheticTrace(first, root, EventStep(3, 1, 99));
        Assert.Equal(1, trace.Steps[0].Parent);
        Assert.Equal(0, Assert.Single(trace.Steps[1].Children));
        Assert.True(trace.Steps[1].Repeated);
        Assert.True(trace.Steps[0].Rejected);
        Assert.True(trace.Steps[0].Decision.Event.ScheduledForLater);
        Assert.Null(trace.Steps[2].Parent);
        Assert.Throws<InvalidDataException>(() => SyntheticTrace(root, root));
        Assert.Throws<InvalidDataException>(() => SyntheticTrace(EventStep(1, 0, 2), child));
        Assert.Throws<InvalidDataException>(() => SyntheticTrace(EventStep(1, 0, 1)));
        Assert.Throws<InvalidDataException>(() => SyntheticTrace(root, EventStep(2, 2, 1)));
        Assert.Throws<InvalidDataException>(() => SyntheticTrace(root with { Event = root.Event with { CorrelationId = "OTHER" } }));
        Assert.Throws<InvalidDataException>(() => SyntheticTrace(child with { Event = child.Event with { CausationId = "../private" } }));
    }

    [Fact]
    public void TraceAndDebtLimitsAreInclusive()
    {
        var chain = Enumerable.Range(0, 66).Select(i => EventStep(i, i, i == 0 ? null : i - 1)).ToArray();
        Assert.Equal(65, SyntheticTrace(chain[..65]).Steps.Count);
        Assert.Throws<InvalidDataException>(() => SyntheticTrace(chain));
        var fan = Enumerable.Range(0, 34).Select(i => i == 0 ? EventStep(0, 0) : EventStep(i, 1, 0)).ToArray();
        Assert.Equal(32, SyntheticTrace(fan[..33]).Steps[0].Children.Count);
        Assert.Throws<InvalidDataException>(() => SyntheticTrace(fan));
        var roots = Enumerable.Range(0, 257).Select(i => EventStep(i, 0)).ToArray();
        Assert.Equal(256, SyntheticTrace(roots[..256]).Steps.Count);
        Assert.Throws<InvalidDataException>(() => SyntheticTrace(roots));
        var rows = Enumerable.Range(0, 101).Select(i => new PublicCaseSummary($"C-{i}", "Case", "Closed", "AA",
            "Public", "Simulation", Epoch, true)).ToArray();
        Assert.Null(OperationsWindow.Measure(rows[..100]).Debt);
        Assert.Throws<InvalidDataException>(() => OperationsWindow.Measure(rows));
        Assert.Throws<InvalidDataException>(() => OperationsWindow.Measure([rows[0], rows[0]]));
    }
}
