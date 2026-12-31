using System.Text.Json;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Private P-17 service trials. Registration fixes the evidence before intake.</summary>
public sealed class PermitReview
{
    public static readonly DateTimeOffset Start = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
    private const string Before = "P-17 issued by the Bureau of Procedurl Affairs";
    private const string Master = "P-17 issued by the Bureau of Procedural Affairs";
    private const string Need = "Correct the issuing office on BPA permit P-17.";
    private readonly ScenarioCase _seed;
    private readonly bool _registerRequested;
    private readonly bool _unfunded;
    private readonly string[] _records;
    private const int PilotDays = 2;
    private const int AvailableDays = 2;
    private const int MaximumSteps = 8;

    // Both alternatives at each fork share the same recipient and next-day gate.
    internal static readonly Dictionary<string, (string Owner, string? Next, string? Alternative)> Routes = new(StringComparer.Ordinal)
    {
        ["permit.inspect"] = ("BPA", "scope.defend", "scope.propose"),
        ["scope.defend"] = ("MSC", "permit.correct", null),
        ["scope.propose"] = ("MSC", "scope.reject", "scope.narrow"),
        ["scope.reject"] = ("BPA", "permit.correct", null),
        ["scope.narrow"] = ("BPA", "scope.allocate", null),
        ["scope.allocate"] = ("MFA", "scope.accept", null),
        ["scope.accept"] = ("BPA", "scope.review", null),
        ["scope.review"] = ("BPA", "permit.correct", null),
        ["permit.correct"] = ("BPA", "permit.verify", null),
        ["permit.verify"] = ("BPA", null, null)
    };

    internal PermitReview(string request, string? caseId = null)
    {
        _records = request switch
        {
            "brief" or "register" => ["P17-01"],
            "unfunded" when caseId is not null => ["P17-01", "P17-02", "P17-03"],
            "recurring" => ["P17-01", "P17-02", "P17-03"],
            _ => throw new ArgumentException("Expected brief, register or recurring.")
        };
        _unfunded = request == "unfunded";
        _registerRequested = request != "brief";
        _seed = new(caseId ?? "P17-V1-" + request.ToUpperInvariant(), "One missing letter", Need, "BPA", "permit.inspect");
    }

    internal ScenarioCase Seed => _seed;
    internal ScenarioCase ScheduledSeed => _seed with { Id = "G3-" + _seed.Id };
    internal OperationOutcome ScheduledOutcome(string operation, OperationContext context) => Apply(operation, context, true);

    private sealed class Operation(PermitReview review, string id) : IAdministrativeOperation
    {
        public string Id => id;
        public OperationOutcome Execute(OperationContext context) => review.Apply(Id, context);
    }

    internal IEnumerable<IAdministrativeOperation> Operations => Routes.Keys.Select(type => new Operation(this, type));

    internal static AgencyRoute Route(string type)
    {
        var (_, next, alternative) = Routes[type];
        if (next is null) return new(type, type);
        var owner = Routes[next].Owner;
        Require(alternative is null || Routes[alternative].Owner == owner);
        return new(type, type, owner, next, NextDay: true);
    }

    internal static string? Successor(string operation, OperationOutcome outcome) => Successor(operation, outcome.Finding!);

    internal static string? Successor(string operation, InstitutionalFinding finding)
    {
        var (_, next, alternative) = Routes[operation];
        var facts = finding.Measures;
        return operation switch
        {
            "permit.inspect" when facts["Register requested"] == 1 => alternative,
            "scope.propose" when facts["Confirmed records"] > 1 && facts["Available staff days"] >= PilotDays => alternative,
            "scope.allocate" when facts.TryGetValue("Pilot allocation", out var amount) && amount == 0 => "scope.reject",
            _ => next
        };
    }

    internal static AgencyManifest Ministry => new()
        {
            Id = "MSC", Name = "Ministry of Scope Creep", Motto = "While we're at it.",
            Mandate = "Defend the brief or refer one related addition to the service owner.", Emblem = "registry"
        };

    internal void Register(GovernmentCatalog catalog, bool includeMinistry = true)
    {
        if (includeMinistry) catalog.Agencies.Add(Ministry);
        foreach (var office in Routes.Values.Select(s => s.Owner).Distinct())
        {
            var index = catalog.Agencies.FindIndex(a => a.Id == office);
            Require(index >= 0);
            var agency = catalog.Agencies[index];
            var routes = Routes.Keys.Where(type => Routes[type].Owner == office).Select(Route);
            catalog.Agencies[index] = agency with
            {
                Mandate = agency.Mandate + (office == "BPA" ? " Correct and verify its own P-17 against the master." : ""),
                Subscriptions = [.. agency.Subscriptions, .. routes]
            };
        }
    }

    public static GovernmentState Demonstrate(GovernmentCatalog catalog)
    {
        var state = new GovernmentState();
        for (var day = 0; day < MaximumSteps; day++)
        {
            var run = Advance(catalog, state, Start.AddDays(day));
            if (run.Operations != 1) throw new InvalidOperationException("Permit review is blocked by agency or routing limits.");
            state = run.State;
            if (state.Pending.Count == 0) return state;
        }
        throw new InvalidOperationException("Permit review exceeded its registered bound.");
    }

    public static GovernmentRun Advance(GovernmentCatalog catalog, GovernmentState state, DateTimeOffset at)
    {
        var review = catalog.Permit ?? throw new InvalidOperationException("Load permit-v1 first.");
        GovernmentStateStore.Validate(state, catalog);
        var engine = new GovernmentEngine(catalog);
        if (state.Cases.Count == 0)
        {
            Require(at == Start);
            return engine.RunPrivateReview(state, review._seed, Start, default);
        }
        // A late invocation processes the recorded due instant, never changes the reviewed calendar.
        var clock = state.Pending.SingleOrDefault() is { } next && next.At < at ? next.At : at;
        return engine.Run(state, null, clock, demonstration: true);
    }

    private static void Require(bool condition)
    {
        if (!condition) throw new InvalidOperationException("Invalid permit-v1 registration, evidence or transition.");
    }

    private OperationOutcome Apply(string operation, OperationContext context, bool scheduled = false)
    {
        var item = context.Case;
        var e = context.Event;
        var history = context.History;
        Require(item.Id == (scheduled ? ScheduledSeed.Id : _seed.Id) && item.OriginalProblem == Need && !item.ProblemSolved &&
            history.Count < MaximumSteps && e.Recipient == Routes[operation].Owner && e.Type == operation);
        var key = GovernmentEngine.StableId(e.Id, operation);
        var recurring = _records.Length > 1;
        var prior = history.LastOrDefault()?.Finding?.Measures;
        var revision = (int)(prior?["Approved scope revision"] ?? 1);
        var expenditure = (int)(prior?["Pilot spend"] ?? 0);
        var proposal = GovernmentEngine.StableId(item.Id, "national terminology register",
            string.Join(",", _records));
        OperationOutcome Record(string actual, string official, string status = "Under Review",
            int? scope = null, int? spent = null, int delivered = 0)
        {
            var measures = new Dictionary<string, decimal>
            {
                ["Register requested"] = _registerRequested ? 1 : 0, ["Confirmed records"] = _records.Length,
                ["Available staff days"] = AvailableDays - (spent ?? expenditure),
                ["Approved scope revision"] = scope ?? revision, ["Pilot spend"] = spent ?? expenditure,
                ["Verified corrections"] = delivered, ["Clerical slots approved"] = 1
            };
            if (item.Id.StartsWith("COUNTER-", StringComparison.Ordinal))
            {
                measures["Pilot ceiling"] = _unfunded ? 0 : PilotDays;
                measures["Pilot allocation"] = item.Funding.Sum(f => f.Allocated);
            }
            return new(item with { Status = status }, actual + " " + official, new(actual, official, measures, []));
        }
        AdministrativeDocument Copy(string text) => new(key, "BPA", operation, e.At, text, text, false, e.Id);
        switch (operation)
        {
            case "permit.inspect":
                var source = recurring ? "P17-01, P17-02 and P17-03 share the defect." : "P17-01 only.";
                item = item with
                {
                    Documents = [Copy(Before)],
                    Evidence = [new(key, e.Id, operation, e.At, source, "Clerical defect", Master)]
                };
                return Record(source, "BPA authorizes one in-house correction at no additional cost.");
            case "scope.defend":
                return Record("One confirmed typo.", "MSC has resisted the opportunity to appoint a national alphabet.");
            case "scope.propose":
                Require(!history.Any(d => d.Operation == operation));
                return Record($"MSC proposes {proposal} to BPA against {item.Evidence.Single().Id}.",
                    "National terminology register requested. Ten staff days. Nothing approved.");
            case "scope.reject":
                if (recurring)
                {
                    Require(history.Last().Operation == "scope.allocate" && item.Funding is [{ Agency: "MFA", Allocated: 0 }]);
                    return Record($"BPA withdraws {proposal} after refusal. No pilot work started.", "The original correction proceeds.");
                }
                Require(!recurring);
                return Record($"BPA rejects {proposal}. No national mandate.", "The original correction remains authorized.");
            case "scope.narrow":
                Require(recurring && history.Last().Finding!.Measures["Available staff days"] >= PilotDays);
                return Record($"BPA narrows {proposal} to a two-day P-17 pilot for three recurring defects.",
                    "Local capacity is two days. Endorsement awaits MFA funding.", "Pending Authorization");
            case "scope.allocate":
                Require(e.Sender == "BPA" && history.Last().Operation == "scope.narrow" && item.Funding.Count == 0 &&
                    history.Last().Finding!.Measures["Available staff days"] >= PilotDays);
                if (history.Last().Finding!.Measures.TryGetValue("Pilot ceiling", out var ceiling) && ceiling < PilotDays)
                {
                    item = item with { Funding = [new(key, "MFA", "BPA", e.At, PilotDays, 0, "Insufficient pilot capacity", e.Id)] };
                    return Record("MFA refused two staff days. No pilot allocation is available.", "Expansion deferred pending withdrawal.");
                }
                item = item with { Funding = [new(key, "MFA", "BPA", e.At, PilotDays, PilotDays, "Two staff days allocated", e.Id)] };
                return Record("MFA authorized and allocated two staff days.", "BPA may now commit the pilot.");
            case "scope.accept":
                Require(item.Funding is [{ Agency: "MFA", RequestedBy: "BPA", Allocated: PilotDays }]);
                if (item.Id.StartsWith("COUNTER-", StringComparison.Ordinal))
                {
                    var revised = item.CurrentDeadline.AddDays(PilotDays);
                    item = item with { CurrentDeadline = revised, DeadlineRevisions =
                        [new(e.At, item.CurrentDeadline, revised, "Two staff days for the funded P-17 pilot.")] };
                }
                return Record(FormattableString.Invariant($"BPA accepts the narrowed pilot {proposal}. Owner review due {e.At.AddDays(1):yyyy-MM-dd} UTC."),
                    "The pilot has been approved. The typo remains in service.", scope: 2);
            case "scope.review":
                Require(history.Last().Operation == "scope.accept" && e.At == history.Last().Event.At.AddDays(1) &&
                    item.Funding.Single().Allocated == PilotDays);
                return Record("BPA checked the three records and spent two staff days. The source form still needs correction.",
                    "The pilot ends here. No renewal authorized.", spent: PilotDays);
            case "permit.correct":
                Require(item.Documents is [{ Agency: "BPA", Body: Before }] && item.Evidence.Single().Provenance == Master &&
                    history.Last().Finding!.Measures["Clerical slots approved"] == 1);
                var corrected = Before.Replace("Procedurl", "Procedural", StringComparison.Ordinal);
                item = item with { Documents = [.. item.Documents, Copy(corrected)] };
                return Record($"BPA changed “{Before}” to “{corrected}”.", "Verification pending.");
            case "permit.verify":
                Require(item.Documents is [{ Body: Before }, { Agency: "BPA", Body: Master }] &&
                    item.Documents[1].Body == item.Evidence.Single().Provenance);
                item = item with { ProblemSolved = true };
                return Record("BPA matched the corrected P-17 to the confirmed master.", "One letter delivered.",
                    "Closed", delivered: 1);
            default: throw new InvalidOperationException("Unsupported permit operation.");
        }
    }

    // Reconstruct the entire bounded prefix from the registered facts, including the only legal next message.
    internal void Validate(GovernmentState state, GovernmentCatalog catalog)
    {
        Require(state.CanonicalRepository is null && state.Outbox.Count == 0 && state.Cases.Count <= 1 &&
            state.Observations.Count == 0 && state.Revolutions.Count == 0 && state.CommunityRegistry is null &&
            state.PublicationCases.Count == 0 && state.LastPublicationAt is null &&
            state.Audit.Count <= MaximumSteps && state.Reports.Count == state.Audit.Count);
        if (state.Cases.Count == 0)
        {
            Require(state.Audit.Count == 0 && state.Pending.Count == 0);
            return;
        }
        var expected = new AdministrativeCase
        {
            Id = _seed.Id, Title = _seed.Title, OriginalProblem = Need, AssignedAgency = "BPA",
            PublicReference = "GOV-2026-000001", CreatedAt = Start, OriginalDeadline = Start.AddYears(1),
            CurrentDeadline = Start.AddYears(1), ApprovedForPublicRelease = false
        };
        static bool Same<T>(T a, T b) => JsonSerializer.Serialize(a) == JsonSerializer.Serialize(b);
        string? parent = null;
        // Archive v2 stores deduplication keys in ordinal order. Causation belongs to the audit.
        Require(state.ProcessedEvents.ToHashSet(StringComparer.Ordinal).SetEquals(state.Audit.Select(d => d.Id)));
        string? type = _seed.EventType;
        var sender = "EXECUTIVE";
        for (var i = 0; i <= state.Audit.Count; i++)
        {
            if (type is null)
            {
                Require(i == state.Audit.Count && state.Pending.Count == 0);
                break;
            }
            var office = Routes[type].Owner;
            var agency = catalog.Agencies.Single(a => a.Id == office);
            Require(agency.Subscriptions.Single(r => r.EventType == type) == Route(type));
            var id = parent is null ? GovernmentEngine.StableId(_seed.Id, "initial") : GovernmentEngine.StableId(parent, office, type);
            var message = new AdministrativeEvent(id, type, sender,
                office, Start.AddDays(i), _seed.Id, _seed.Id, parent, i) { ScheduledForLater = i > 0 };
            if (i == state.Audit.Count)
            {
                Require(state.Pending.Count == 1 && state.Pending[0] == message);
                break;
            }
            var outcome = Apply(type, new(expected, message) { History = state.Audit.Take(i).ToArray() });
            var decision = new AdministrativeDecision(id, message, type, outcome.Explanation, expected.Status,
                outcome.Case.Status, agency.Policies) { Finding = outcome.Finding };
            var report = new GovernmentReport(GovernmentEngine.StableId(id, "report"), _seed.Id, office, message.At,
                $"{office} — {_seed.Title}", GovernmentNarrative.Report(agency, type, message, expected, outcome),
                expected.Classification, expected.Origin, false);
            Require(Same(state.Audit[i], decision) && state.Reports[i] == report);
            expected = outcome.Case with
            {
                AssignedAgency = office,
                ParticipatingAgencies = expected.ParticipatingAgencies.Append(office).Distinct().Order(StringComparer.Ordinal).ToArray(),
                Policies = expected.Policies.Concat(agency.Policies).Distinct().Order(StringComparer.Ordinal).ToArray()
            };
            parent = id;
            sender = office;
            type = Successor(type, outcome);
        }
        Require(Same(state.Cases.Single(), expected));
    }
}
