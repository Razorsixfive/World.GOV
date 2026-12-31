using System.Text.Json;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>One reviewed service-v1 input per private store. Pauses affect admission only.</summary>
public sealed class ServiceReview
{
    private readonly ScenarioCase _seed;
    private readonly IReadOnlyList<ServiceTrials.Step> _steps;
    private readonly HashSet<string> _paused;
    private readonly List<string> _prefixes = [];
    private string? _registration;
    private static readonly DateTimeOffset Start = PermitReview.Start;
    internal static readonly Dictionary<string, string> Owners = ServiceTrials.Inputs.SelectMany(ServiceTrials.Evaluate)
        .GroupBy(s => s.Operation).ToDictionary(g => g.Key, g => g.Select(s => s.Office).Distinct().Single());

    internal ServiceReview(string input, string[] paused, string? caseId = null)
    {
        _steps = ServiceTrials.Evaluate(input);
        _seed = new(caseId ?? "SERVICE-V1-" + input.ToUpperInvariant(), "At the permit counter",
            "Obtain a permit receipt.", "BPA", _steps[0].Operation);
        _paused = paused.ToHashSet(StringComparer.Ordinal);
        if (_paused.Count != paused.Length || _paused.Any(id => !ServiceTrials.Ministries.Any(m => m.Id == id)))
            throw new ArgumentException("Pause each of MAS, MPTS or MDT at most once.");
    }

    internal bool Paused(string office) => _paused.Contains(office);

    internal void Register(GovernmentCatalog catalog)
    {
        if (catalog.Scenarios.SelectMany(s => s.Cases).Any(c => c.Id == _seed.Id) ||
            catalog.ConstitutionalScenarios.Any(c => c.CaseId == _seed.Id) ||
            catalog.Agencies.SelectMany(a => a.Subscriptions).Any(r => Owners.ContainsKey(r.EventType)))
            throw new InvalidOperationException("Reserved service case or subscription.");
        var schema = new ContentSchema(Path.Combine(catalog.RepositoryRoot, "schemas", "agency-v1.schema.json"));
        catalog.Agencies.Add(PermitReview.Ministry);
        catalog.Agencies.AddRange(ServiceTrials.Ministries);
        foreach (var group in Owners.GroupBy(pair => pair.Value))
        {
            var index = catalog.Agencies.FindIndex(a => a.Id == group.Key);
            if (index < 0) throw new InvalidOperationException("Missing service owner.");
            var agency = catalog.Agencies[index];
            var routes = group.Select(pair => new AgencyRoute(pair.Key, pair.Key));
            var updated = agency with { Subscriptions = [.. agency.Subscriptions, .. routes] };
            catalog.Agencies[index] = schema.ReadJson<AgencyManifest>(
                JsonSerializer.Serialize(updated, GovernmentCatalog.JsonOptions), GovernmentCatalog.JsonOptions);
        }
    }

    internal string? StepAt(int index) => _steps.ElementAtOrDefault(index)?.Operation;
    internal bool RequiresCallback => _steps.Any(s => s.Operation == "access.open");
    internal ScenarioCase Seed => _seed;
    internal ScenarioCase ScheduledSeed => _seed with { Id = "G3-" + _seed.Id };
    internal OperationOutcome ScheduledOutcome(string operation, OperationContext context) => Apply(operation, context, true);

    private sealed class Operation(ServiceReview review, string type) : IAdministrativeOperation
    {
        public string Id => type;
        public OperationOutcome Execute(OperationContext context) => review.Apply(type, context);
    }

    internal IEnumerable<IAdministrativeOperation> Operations => Owners.Keys.Select(type => new Operation(this, type));

    private OperationOutcome Apply(string type, OperationContext context, bool scheduled = false)
    {
        var item = context.Case;
        var e = context.Event;
        var step = _steps.Single(s => s.Operation == type);
        if (item.Id != (scheduled ? ScheduledSeed.Id : _seed.Id) || e.Type != type || e.Recipient != step.Office || item.ProblemSolved)
            throw new InvalidOperationException("Invalid service authority.");
        var m = step.Result;
        var key = GovernmentEngine.StableId(e.Id, type);
        if (type == "channel.launch" && m.DuplicateEntries > 0)
            item = item with { Documents = [new(key, "MDT", type, e.At, "Proposed duplicate identity field", item.Id.StartsWith("COUNTER-") ? "Counter review." : "Private service trial.", false, e.Id)] };
        if (type == "channel.minimize")
            item = item with { RetentionReviews = [new(key, item.Documents.Single().Id, e.At, 100, step.Actual, e.Id)] };
        if (type == "channel.inspect")
            item = item with { Evidence = [new(key, e.Id, type, e.At, step.Actual, "No threat", "Permit channel walkthrough")] };
        if (type is "identity.propose" or "identity.decline")
        {
            var evidence = item.Evidence.Single();
            var proposal = GovernmentEngine.StableId(item.Id, "shared identity", evidence.Id);
            item = item with { Documents = [.. item.Documents, new(key, step.Office, type, e.At,
                $"{proposal} · MSC to BPA · one staff day requested · {evidence.Id} · {step.Actual}", item.Id.StartsWith("COUNTER-") ? "Counter review." : "Private service trial.", false, e.Id)] };
        }
        var values = new Dictionary<string, decimal>
        {
            ["Forms"] = m.Forms, ["Retired forms"] = 3 - m.Forms, ["Required steps"] = m.Steps,
            ["Manual confirmations"] = m.Confirmations, ["Visits required"] = m.Visits,
            ["Duplicate entries"] = m.DuplicateEntries, ["Online"] = m.Online ? 1 : 0,
            ["Verified completion"] = m.Completed ? 1 : 0, ["Temporary access"] = m.Temporary ? 1 : 0,
            ["Maintenance days"] = m.MaintenanceDays, ["Root repaired"] = m.Repaired ? 1 : 0,
            ["Renewals"] = m.Renewals, ["Pending scope proposal"] = m.Proposed ? 1 : 0, ["Backlog"] = m.Backlog, ["Approved scope revision"] = 1
        };
        var explanation = step.Actual + " " + step.Official;
        if (m.ReviewDay is int due)
            explanation += FormattableString.Invariant($" MPTS review due {item.CreatedAt.AddDays(due):yyyy-MM-dd} UTC.");
        return new(item with { Status = m.Completed ? "Closed" : "Under Review", ProblemSolved = m.Completed },
            explanation, new(step.Actual, step.Official, values, []));
    }

    internal void Schedule(GovernmentState state, AdministrativeEvent message)
    {
        void Queue(string type, int days)
        {
            var owner = Owners[type];
            state.Pending.Add(new(GovernmentEngine.StableId(message.Id, owner, type), type, message.Recipient,
                owner, message.At.AddDays(days), message.CaseId, message.CorrelationId, message.Id, message.Depth + 1)
                { ScheduledForLater = true });
        }
        var next = _steps.ElementAtOrDefault(state.Audit.Count(a => a.Event.CaseId == message.CaseId));
        if (message.Type == "access.test")
        {
            // The original callback survives a failed test with its ID, cause and due time intact.
            if (next?.Operation == "access.renew") return;
            state.Pending.Remove(state.Pending.Single(p => p.CaseId == message.CaseId && p.Type == "access.renew"));
        }
        if (next is not null) Queue(next.Operation, 1);
        if (message.Type == "access.open") Queue("access.renew", 2);
    }

    private static string Registration(GovernmentCatalog catalog) =>
        JsonSerializer.Serialize(new { catalog.Configuration, Offices = catalog.Agencies.Select(a => a with { Enabled = true }) });

    private static string Snapshot(GovernmentState state) => JsonSerializer.Serialize(state with
    {
        Revision = 0, ProcessedEvents = state.ProcessedEvents.Order(StringComparer.Ordinal).ToList()
    });

    // Before the catalog escapes, derive every legal prefix using the real engine and base validation.
    internal void CheckPrefixes(GovernmentCatalog catalog)
    {
        if (catalog.Configuration.Limits.MessageDepth < _steps.Count - 1 ||
            catalog.Configuration.Limits.PendingMessages < (_steps.Any(s => s.Operation == "access.open") ? 2 : 1))
            throw new InvalidOperationException("Insufficient queue or depth for the service review.");
        var engine = new GovernmentEngine(catalog);
        var state = new GovernmentState();
        _prefixes.Add(Snapshot(state));
        for (var i = 0; i < _steps.Count; i++)
        {
            var run = i == 0 ? engine.RunPrivateReview(state, _seed, Start, default)
                : engine.Run(state, null, Start.AddDays(i), demonstration: true);
            if (run.Operations != 1 || run.State.Audit.Last().Operation != _steps[i].Operation)
                throw new InvalidOperationException("Blocked service registration.");
            state = run.State;
            _prefixes.Add(Snapshot(state));
        }
        if (state.Pending.Count != 0) throw new InvalidOperationException("Incomplete service review.");
        _registration = Registration(catalog);
    }

    internal void Validate(GovernmentState state, GovernmentCatalog catalog)
    {
        if (_registration is null) return; // constructing isolated prefixes
        if (_registration != Registration(catalog) || state.Audit.Count >= _prefixes.Count ||
            Snapshot(state) != _prefixes[state.Audit.Count])
            throw new InvalidOperationException("Invalid service-v1 registration, evidence or pending work.");
    }

    public static GovernmentRun Advance(GovernmentCatalog catalog, GovernmentState state, DateTimeOffset at)
    {
        var service = catalog.Service ?? throw new InvalidOperationException("Load service-v1 first.");
        GovernmentStateStore.Validate(state, catalog);
        var engine = new GovernmentEngine(catalog);
        if (state.Cases.Count == 0)
        {
            if (service._steps.Any(s => service.Paused(s.Office))) return new(state, 0, "Intake paused");
            if (at != Start) throw new ArgumentException("Service intake requires the registered epoch.");
            return engine.RunPrivateReview(state, service._seed, Start, default);
        }
        var due = state.Pending.FirstOrDefault();
        return engine.Run(state, null, due is not null && due.At < at ? due.At : at, demonstration: true);
    }

    public static GovernmentState Demonstrate(GovernmentCatalog catalog)
    {
        var state = new GovernmentState();
        var service = catalog.Service ?? throw new InvalidOperationException("Load service-v1 first.");
        for (var i = 0; i < service._steps.Count; i++)
        {
            var run = Advance(catalog, state, Start.AddDays(i));
            state = run.State;
            if (state.Pending.Count == 0) return state;
            if (run.Operations == 0) break;
        }
        throw new InvalidOperationException("Service review blocked.");
    }
}
