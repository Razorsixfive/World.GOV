using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core;
using World.GOV.Core.Government;
using World.GOV.Tooling;
using World.GOV.Web.Components;
using World.GOV.Web.Services;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class GovernmentEngineTests
{
    [Fact]
    public async Task InvalidAgencyTotalsFailBeforeRenderingAndAllowRetry()
    {
        var portal = await Portal(Run().State);
        var path = Path.Combine(_root, "published", "government", "agencies.json");
        var original = File.ReadAllBytes(path);
        var rows = JsonNode.Parse(original)!.AsArray();
        foreach (var amount in new[] { -1m, decimal.MaxValue })
        {
            rows[0]!["allocated"] = amount;
            rows[1]!["allocated"] = 1m;
            File.WriteAllText(path, rows.ToJsonString());
            await Assert.ThrowsAsync<JsonException>(() => portal.ReadWorkloadAsync(default));
        }
        File.WriteAllBytes(path, original);
        Assert.Equal(portal.Agencies.Count, (await portal.ReadWorkloadAsync(default)).Length);
    }

    [Fact]
    public async Task PressUsesOnlyReleasedReportsAndMatchingDecisions()
    {
        var state = Run().State;
        var hidden = state.Reports[0];
        state.Reports[0] = hidden with { ApprovedForPublicRelease = false };
        state.Outbox.RemoveAll(x => x.ReportId == hidden.Id);
        var portal = await Portal(state);
        var snapshot = await portal.ReadOperationsManifestAsync(default);
        var (rows, pages) = await portal.ReadPressAsync(1, snapshot.Reports, default);
        Assert.Equal(1, pages);
        Assert.Equal(state.Reports.Count - 1, rows.Length);
        Assert.DoesNotContain(rows, r => r.Id == hidden.Id);
        Assert.Contains(rows, r => r.Section == "Announcements");
        foreach (var row in rows)
        {
            var decision = state.Audit.Single(d => GovernmentEngine.StableId(d.Id, "report") == row.Id);
            Assert.Equal((decision.Operation, decision.PreviousStatus, decision.Status),
                (row.Operation, row.PreviousStatus, row.Status));
        }
        Assert.Equal("Failed", (await portal.ReadStatusAsync(default)).BuildStatus);
        await Assert.ThrowsAsync<InvalidDataException>(() => portal.ReadPressAsync(2, rows.Length, default));
        await Assert.ThrowsAsync<InvalidDataException>(() => portal.ReadPressAsync(1, rows.Length + 1, default));
    }

    [Fact]
    public void RebuildAndCorrectionKeepEditionAndIdentityWhileWithdrawalRemovesIt()
    {
        var state = Run().State;
        var catalog = Catalog();
        const string page = "reports/pages/000001.json";
        string Registry(DateTimeOffset at) => JsonSerializer.Serialize(GovernmentProjection.Create(catalog, state, at)[page]);
        var first = Registry(Epoch);
        Assert.Equal(first, Registry(Epoch.AddDays(1)));
        var original = state.Reports[0];
        state.Reports[0] = original with { Title = "Corrected headline" };
        var corrected = JsonSerializer.Deserialize<PublicReportIndex[]>(Registry(Epoch))!;
        var item = Assert.Single(corrected, x => x.Id == original.Id);
        Assert.Equal("Corrected headline", item.Title);
        Assert.Equal(item.Edition, (item with { At = item.At.ToOffset(TimeSpan.FromHours(-10)) }).Edition);
        Assert.Equal("Official corrections", (item with { Operation = "law.revise" }).Section);
        state.Cases[0] = state.Cases[0] with { ApprovedForPublicRelease = false };
        Assert.DoesNotContain(page, GovernmentProjection.Create(catalog, state, Epoch).Keys);
    }

    [Fact]
    public void LegacyReportPagesMustStillMatchEveryApprovedColumn()
    {
        Store().Save(Run().State, 0);
        var path = Path.Combine(_root, "state.json");
        var output = StaticSiteExporter.Export(ContentCatalog.Load(_root), "published", "succeeded", path);
        var file = Path.Combine(output, "government", "reports", "pages", "000001.json");
        var rows = JsonNode.Parse(File.ReadAllText(file))!.AsArray();
        void Verify() => GovernmentPublicationVerifier.Verify(output, Catalog(), Store().Load(), false);
        Verify();
        rows[0]!["operation"] = "law.revise";
        File.WriteAllText(file, rows.ToJsonString());
        Assert.Throws<InvalidDataException>(Verify);
        foreach (var row in rows)
            foreach (var key in new[] { "operation", "previousStatus", "status" })
                row!.AsObject().Remove(key);
        File.WriteAllText(file, rows.ToJsonString());
        Verify();
        rows[0]!["title"] = "unapproved";
        File.WriteAllText(file, rows.ToJsonString());
        Assert.Throws<InvalidDataException>(Verify);
    }

    [Fact]
    public void AnniversaryRequiresExactGregorianDay()
    {
        var day = new DateOnly(2026, 6, 5);
        var date = new HistoricalDate { StartYear = 1849, Month = 6, Day = 5, Calendar = "gregorian", Precision = "day", DisplayText = "5 June 1849" };
        Assert.True(HistoryDesk.Anniversary(date, day));
        Assert.False(HistoryDesk.Anniversary(date with { Circa = true }, day));
        Assert.False(HistoryDesk.Anniversary(date with { Precision = "approximate" }, day));
        Assert.False(HistoryDesk.Anniversary(date with { Calendar = "julian" }, day));
        Assert.False(HistoryDesk.Anniversary(date with { EndYear = 1850 }, day));
        Assert.False(HistoryDesk.Anniversary(date, day.AddDays(1)));
    }
}
