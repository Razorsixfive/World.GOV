using System.Collections.Immutable;
using System.Text.Json;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public sealed partial class SimulationEnvironment
{
    private readonly GovernmentCatalog _catalog;
    public SimulationCapabilities Capabilities { get; }

    /// <summary>Only discovery reads the reviewed workspace. Each call loads its own private catalog.</summary>
    public static SimulationEnvironment Discover(string root, ContentProfiles.Selection? selection = null,
        CancellationToken token = default)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(45));
        var reads = new CatalogReadSnapshot(Path.GetFullPath(root));
        var scope = new CatalogReadScope(root, timeout.Token) { Snapshot = reads };
        var locked = selection is null ? null : ContentProfiles.ResolveSelection(scope.Root, selection, timeout.Token);
        var content = locked?.Catalog ?? ContentCatalog.Load(scope);
        if (ContentValidator.Validate(content, cancellationToken: timeout.Token).Any(i => i.Severity == "ERROR"))
            throw new InvalidDataException("Invalid simulation content.");
        var revision = locked?.Revision ?? reads.HistoricalRevision;
        var catalog = GovernmentCatalog.LoadSimulation(content, scope);
        if (!reads.IsCurrent(timeout.Token)) throw new InvalidDataException("Simulation inputs changed during discovery.");
        var environment = new SimulationEnvironment(catalog, content, revision);
        timeout.Token.ThrowIfCancellationRequested();
        return environment;
    }

    private static ImmutableArray<string> Ordered(IEnumerable<string> values) =>
        [.. values.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private SimulationEnvironment(GovernmentCatalog catalog, ContentCatalog content, string revision)
    {
        _catalog = catalog;
        var config = catalog.Configuration;
        var limits = config.Limits;
        var agencies = catalog.Agencies.OrderBy(a => a.Id, StringComparer.Ordinal).ToArray();
        var plans = catalog.Scenarios.OrderBy(s => s.Id, StringComparer.Ordinal).ToArray();
        var constitutions = catalog.ConstitutionalScenarios.OrderBy(s => s.Id, StringComparer.Ordinal).ToArray();
        if (agencies.Length is 0 or > 128 || plans.Length + constitutions.Length > 256 ||
            agencies.Sum(a => a.Subscriptions.Count + a.Schedules.Count) > 1024 ||
            plans.Any(p => p.Id == "scheduled-review"))
            throw new InvalidDataException("Unsupported simulation registry.");

        var enabled = agencies.Where(a => a.Enabled).Select(a => a.Id).ToHashSet(StringComparer.Ordinal);
        var scenarios = plans.Select(p => new SimulationScenario(p.SchemaVersion, p.Id, "administrative",
            Ordered(p.Cases.Select(c => c.Agency)),
            Ordered(p.Cases.Select(c => c.Procurement?.ProjectId).OfType<string>()),
            Ordered(p.Cases.SelectMany(c => c.HistoricalIncidents)), [],
            p.Cases.Count > 0 && p.Cases.Count <= Math.Min(limits.CasesPerRun, limits.PendingMessages) &&
            p.Cases.All(c => enabled.Contains(c.Agency) && CounterReviews.Admit(catalog, c.Id))));
        var charters = constitutions.Select(p => new SimulationScenario(p.SchemaVersion, p.Id, "constitutional",
            [ConstitutionalRuntime.Agency], [], Ordered(p.HistoricalIncidents),
            [.. p.Commands.Select(c => c.Arrangement).OfType<ConstitutionalArrangement>().Prepend(p.Opening)
                .Select(a => new SimulationCharter(a.Id, Ordered(a.Institutions), Ordered(a.Laws),
                    [.. a.Offices.OrderBy(o => o.Id, StringComparer.Ordinal)
                        .Select(o => new ConstitutionalOfficeInfo(o.Id, o.Institution, o.Role))]))],
            enabled.Contains(ConstitutionalRuntime.Agency) && p.Commands.Count > 0));

        var identity = new SimulationIdentity(1, 1, 1, content.Profile, content.SelectionDigest, revision, "");
        var descriptor = new SimulationCapabilities(identity, limits, MaxSteps, MaxStateBytes, MaxSnapshotBytes,
            config.InterdepartmentalOperations,
            Ordered(content.Countries.Select(c => c.Id)), Ordered(content.SelectedPacks),
            [.. agencies.Select(a => new SimulationAgency(a.SchemaVersion, a.Id, a.Name, a.Parent, a.Enabled,
                Ordered(a.Policies), [.. a.IntelligenceDesks.OrderBy(d => d.Id, StringComparer.Ordinal)],
                [.. a.Subscriptions.OrderBy(r => r.EventType, StringComparer.Ordinal)], [.. a.Schedules]))],
            [.. scenarios.Concat(charters).OrderBy(s => s.Id, StringComparer.Ordinal)],
            Ordered(typeof(SimulationObservation).GetProperties().Select(p => p.Name)),
            ["Approved", "Expenditure", "ReportingBaseline", "Allocated", "Deadline", "Project"],
            ["DrainPending"], ["scenario", "schedule", "dispatch"]);
        // Preserve semantic order inside plans (including scheduler capacity priority and command sequences).
        var bytes = JsonSerializer.SerializeToUtf8Bytes(new { descriptor, agencies, plans, constitutions });
        if (bytes.Length > 4 * 1024 * 1024) throw new InvalidDataException("Simulation registry too large.");
        Capabilities = descriptor with { Identity = identity with { CapabilitySha256 = PackManifest.Hash(bytes) } };
    }
}
