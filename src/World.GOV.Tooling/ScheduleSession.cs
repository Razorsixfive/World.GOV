using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

public sealed record ScheduleArrival(string Id, int Day, string Kind, string Cadence, ScenarioCase Seed);
public sealed record ScheduleChoice(string EventId, string? Cause, string Owner, string Operation, string Reason,
    string Priority, int Age, string History, string? Prior, string Template, string ReportId);
public sealed record ScheduleDay(int Day, ScheduleArrival[] Arrivals, int Admitted, int Pending, int Deferred,
    string Status, ScheduleChoice[] Choices);
public sealed record ScheduleJournal(string Version, string Inputs, string Policy, int Seed, bool Expanded,
    ScheduleDay[] Days, GovernmentState State);

/// <summary>Single local trajectory. Reconstruct the ledger from the UTC origin on every restore.</summary>
internal sealed class ScheduleSession
{
    private const string Periodic = "intelligence.periodic";
    private const string Policy = "contextual-v1";
    private readonly Dictionary<string, PermitReview> _permits = [];
    private readonly Dictionary<string, ServiceReview> _services = [];
    private readonly Dictionary<int, ScenarioCase> _extras = [];
    private readonly Dictionary<string, ScheduleArrival> _due = [];
    private readonly List<ScheduleChoice> _choices = [];
    private readonly GovernmentEngine _engine;
    private readonly int _prose;
    private ScheduleDay? _recorded;
    private int _day;
    private string _reason = "";
    private string _history = "";
    private string? _prior;
    internal GovernmentCatalog Catalog { get; }
    internal ScheduleJournal Journal { get; private set; }
    internal OperationRegistry Operations { get; } = new();
    internal ScenarioCase[] Intake { get; private set; } = [];
    internal ExecutionLimits Limits { get; private set; } = new();

    internal ScheduleSession(string root, bool expanded, int seed, bool contextual, int prose = 0)
    {
        if (seed is not (17 or 101 or 202 or 303)) throw new ArgumentException("Unsupported schedule seed.");
        _prose = prose;
        if (expanded)
        {
            foreach (var (day, input) in new[] { (8, "brief"), (17, "register"), (26, "recurring") })
            {
                var review = new PermitReview(input);
                _permits.Add(review.ScheduledSeed.Id, review);
                _extras.Add(day, review.ScheduledSeed);
            }
            int next = 36;
            foreach (var input in ServiceTrials.Inputs)
            {
                var review = new ServiceReview(input, []);
                _services.Add(review.ScheduledSeed.Id, review);
                _extras.Add(next, review.ScheduledSeed);
                next += 5;
            }
        }
        Catalog = GovernmentCatalog.ScheduleCatalog(root, this);
        _engine = new(Catalog, Operations);
        Journal = new("schedule-v1", Identity(), contextual ? Policy : "legacy", seed, expanded, [], new());
    }

    private string Identity() => GovernmentArchive.Hash(JsonSerializer.Serialize(new
    {
        Catalog.Configuration, Catalog.Agencies, Catalog.Scenarios, Calendar = _extras, Prose = _prose,
        Protocol = "957d1cb306e08a193ca27318db149ce5c6920009c2081d8f9e7f903fbf15fb6d"
    }));

    private sealed class Operation(string id, Func<OperationContext, OperationOutcome> apply) : IAdministrativeOperation
    {
        public string Id => id;
        public OperationOutcome Execute(OperationContext context) => apply(context);
    }

    internal void Register(GovernmentCatalog catalog)
    {
        if (_extras.Count > 0)
        {
            var service = _services.Values.First();
            var permit = _permits.Values.First();
            service.Register(catalog);
            permit.Register(catalog, false);
            foreach (var op in service.Operations)
                Operations.Register(new Operation(op.Id, c => _services[c.Case.Id].ScheduledOutcome(op.Id, c)));
            foreach (var op in permit.Operations)
                Operations.Register(new Operation(op.Id, c => _permits[c.Case.Id].ScheduledOutcome(op.Id, c)));
        }
        int index = catalog.Agencies.FindIndex(a => a.Id == "DIA");
        var dia = catalog.Agencies[index];
        if (dia.Subscriptions.Single(r => r.EventType == Periodic) != new AgencyRoute(Periodic, "investigation.open"))
            throw new InvalidOperationException("Unexpected periodic authority.");
        string[] types = ["review.receipt", "review.compare", "review.tally", "review.investigate"];
        foreach (var type in types)
            Operations.Register(new Operation(type, c => Review(type, c)));
        catalog.Agencies[index] = dia with
        {
            Subscriptions = [.. dia.Subscriptions, .. types.Select(t => new AgencyRoute(t, t))],
            ReportVariants = [.. dia.ReportVariants, .. types.SelectMany(t => new[]
            {
                new AgencyReportVariant(t + ".1", t, "DUTY LOG\n{decision}\nFiled by {agency} under {case}."),
                new AgencyReportVariant(t + ".2", t, "OFFICE OF SECOND THOUGHTS\n{decision}\nThe file has been informed. {case}"),
                new AgencyReportVariant(t + ".3", t, "RETURN TO THE WATCH DESK\n{decision}\nOne copy for the record. One record for the copy. {case}")
            })]
        };
        if (_prose != 0)
        {
            var registered = catalog.Agencies[index];
            catalog.Agencies[index] = registered with
            {
                ReportVariants = registered.ReportVariants.Select(v => v with { Body = "Desk copy. " + v.Body }).ToArray()
            };
        }
    }

    private OperationOutcome Review(string type, OperationContext context)
    {
        if (context.Event.Type != Periodic || context.Event.Recipient != "DIA")
            throw new InvalidOperationException("Invalid periodic check.");
        var (status, explanation) = type switch
        {
            "review.receipt" => ("Closed", "No new discrepancy. The duty desk acknowledges the continued attendance of nothing."),
            "review.compare" => ("Under Review", "The earlier check was compared with the current return. No additional discrepancy was found."),
            "review.tally" => ("Under Review", "The counter totals disagree. A second count confirms that the first two counts disagree."),
            "review.investigate" => ("Under Investigation", "The counter totals disagree. DIA opened an inquiry into the missing entry."),
            _ => throw new InvalidOperationException()
        };
        return new(context.Case with { Status = status }, explanation);
    }

    internal bool Permit(AdministrativeEvent e) => _permits.ContainsKey(e.CaseId);
    internal ServiceReview? Service(AdministrativeEvent e) => _services.GetValueOrDefault(e.CaseId);
    private bool Disabled(string owner) => owner == "DIA" && _day is 31 or 58 || owner == "MFA" && _day == 33;
    internal bool Blocked(AdministrativeEvent e, List<AdministrativeEvent> deferred, int queued) =>
        Disabled(e.Recipient) || e.Type == "access.open" && queued + deferred.Count + 2 > Limits.PendingMessages ||
        e.Type == "access.renew" && deferred.Any(p => p.CaseId == e.CaseId && p.Type == "access.test");

    private int Due(AdministrativeEvent e) => e.Depth == 0 ? _due[e.CaseId].Day : (e.At - PermitReview.Start).Days + 1;
    internal void Order(List<AdministrativeEvent> pending)
    {
        var sorted = pending.OrderBy(e => e.Depth == 0).ThenBy(Due).ThenBy(e => e.CaseId, StringComparer.Ordinal)
            .ThenBy(e => e.At).ThenBy(e => e.Id, StringComparer.Ordinal).ToArray();
        pending.Clear();
        pending.AddRange(sorted);
    }

    internal void Tick(int day, CancellationToken token = default, ScheduleDay? replay = null)
    {
        token.ThrowIfCancellationRequested();
        if (Identity() != Journal.Inputs) throw new InvalidDataException("Schedule input drift.");
        if (day == Journal.Days.Length && day > 0) return;
        if (day != Journal.Days.Length + 1 || day > 98) throw new ArgumentException("Expected next UTC day.");
        _day = day;
        _recorded = replay;
        _choices.Clear();
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var at = PermitReview.Start.AddDays(day - 1);
        var arrivals = new List<ScheduleArrival>();
        void Add(ScenarioCase seed, string cadence)
        {
            var arrival = new ScheduleArrival(seed.Id, day, seed.Agency + "/" + seed.EventType, cadence, seed);
            if (_due.TryAdd(seed.Id, arrival)) arrivals.Add(arrival);
        }
        foreach (var (_, schedule, seed) in GovernmentScheduler.Period(Catalog, at.UtcDateTime, true))
            Add(seed, schedule.Cadence);
        if (_extras.TryGetValue(day, out var extra)) Add(extra, "once");
        try
        {
            var state = Journal.State;
            var known = state.Cases.Select(c => c.Id).ToHashSet(StringComparer.Ordinal);
            var limits = Catalog.Configuration.Limits;
            Limits = day is 32 or 60 ? limits with
            {
                CasesPerRun = Math.Min(2, limits.CasesPerRun), OperationsPerRun = Math.Min(2, limits.OperationsPerRun)
            } : limits;
            // Reserve callback space only for the two-message MPTS edge. With a one-slot
            // queue, keep those intakes on the ledger and let unrelated work through.
            int reserved = state.Pending.Count(p => p.Type == "access.open");
            int capacity = Math.Min(Limits.CasesPerRun, Limits.PendingMessages - state.Pending.Count - reserved);
            Intake = _due.Values.Where(a => !known.Contains(a.Id) && !Disabled(a.Seed.Agency) &&
                    (Limits.PendingMessages >= 2 || _services.GetValueOrDefault(a.Id)?.RequiresCallback != true) &&
                    Catalog.Agencies.Single(x => x.Id == a.Seed.Agency).Enabled)
                .OrderBy(a => a.Day).ThenBy(a => a.Id, StringComparer.Ordinal).Take(capacity).Select(a => a.Seed).ToArray();
            var next = _engine.Tick(state, at, this, token).State with { Revision = day };
            int deferred = _due.Count - next.Cases.Count;
            if (next.Pending.Count > Limits.PendingMessages) throw new InvalidOperationException("Schedule queue overflow.");
            var entry = new ScheduleDay(day, [.. arrivals], Intake.Length, next.Pending.Count, deferred,
                deferred > 0 ? "Capacity or owner unavailable" : _choices.Count == 0 ? "Quiet" : "Checked", [.. _choices]);
            if (replay is not null && JsonSerializer.Serialize(entry) != JsonSerializer.Serialize(replay))
                throw new InvalidDataException("Schedule replay diverged.");
            token.ThrowIfCancellationRequested();
            if (clock.Elapsed.TotalSeconds >= Limits.DurationSeconds) throw new TimeoutException("Schedule tick rolled back.");
            Journal = Journal with { Days = [.. Journal.Days, entry], State = next };
        }
        catch
        {
            foreach (var arrival in arrivals) _due.Remove(arrival.Id);
            throw;
        }
    }

    internal AgencyRoute Resolve(GovernmentState state, AdministrativeEvent e, AgencyRoute route)
    {
        _prior = e.CausationId;
        _history = GovernmentArchive.Hash(e.CausationId ?? e.Id);
        _reason = e.Depth == 0 ? "due" : "dependency";
        if (e.Type != Periodic || Journal.Policy != Policy) return route;
        var history = state.Audit.Where(d => d.Event.Type == Periodic && d.Event.At <= e.At &&
                e.At - d.Event.At <= TimeSpan.FromDays(14))
            .OrderBy(d => d.Event.At).ThenBy(d => d.Id, StringComparer.Ordinal).TakeLast(16).ToArray();
        _history = GovernmentArchive.Hash(JsonSerializer.Serialize(history.Select(d => new { d.Id, d.Operation, d.Status })));
        _prior = history.LastOrDefault()?.Id;
        bool fresh = (Due(e) + Journal.Seed) % 3 == 0 && !history.Any(d => Due(d.Event) == Due(e));
        _reason = fresh ? "counter-discrepancy" : "no-new-discrepancy";
        string[] legal = fresh ? ["review.investigate", "review.tally"] :
            history.Length == 0 ? ["review.receipt"] : ["review.compare", "review.receipt"];
        // Recorded actions bypass ranking entirely, including the tie breaker.
        string selected = _recorded is null ? Rank(e, history, legal, fresh) :
            _recorded.Choices.Single(c => c.EventId == e.Id).Operation;
        if (!legal.Contains(selected)) throw new InvalidDataException("Illegal recorded choice.");
        return Catalog.Agencies.Single(a => a.Id == e.Recipient).Subscriptions.Single(r => r.EventType == selected);
    }

    private string Rank(AdministrativeEvent e, AdministrativeDecision[] history, string[] legal, bool fresh)
    {
        int Score(string op)
        {
            int score = 8 + 4 * (_day - Due(e)) + (fresh ? 6 : 0) + (op is "review.compare" or "review.tally" ? 2 : 0);
            if (op == "review.receipt") return score;
            foreach (var previous in history)
            {
                int penalty = previous.Operation == op ? 6 : 0;
                if (previous.Event.Recipient == e.Recipient && previous.Operation == op) penalty += 2;
                if (e.Depth > 0 && previous.Event.Sender == e.Sender && previous.Event.Recipient == e.Recipient) penalty += 3;
                score -= e.At - previous.Event.At > TimeSpan.FromDays(7) ? penalty / 2 : penalty;
            }
            return score;
        }
        int max = legal.Max(Score);
        string Key(string op) => string.Join("/", e.CaseId, op, e.Recipient, e.Id);
        return legal.Where(op => Score(op) >= max - 2).OrderBy(op => Tie(Policy,
            Journal.Seed.ToString(CultureInfo.InvariantCulture), PermitReview.Start.AddDays(Due(e) - 1)
                .ToString("yyyyMMdd", CultureInfo.InvariantCulture), e.Id, Key(op)), StringComparer.Ordinal)
            .ThenBy(Key, StringComparer.Ordinal).First();
    }

    internal static string Tie(params string[] fields)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> length = stackalloc byte[4];
        foreach (var field in fields)
        {
            var bytes = Encoding.UTF8.GetBytes(field);
            BinaryPrimitives.WriteInt32BigEndian(length, bytes.Length);
            hash.AppendData(length);
            hash.AppendData(bytes);
        }
        return Convert.ToHexString(hash.GetHashAndReset());
    }

    internal void Record(AgencyManifest agency, AdministrativeDecision decision, GovernmentReport report)
    {
        var e = decision.Event;
        var variants = agency.ReportVariants.Where(v => v.Operation == decision.Operation).OrderBy(v => v.Id, StringComparer.Ordinal).ToArray();
        string template = variants.Length == 0 ? "default" : variants[GovernmentNarrative.Variant(e.Id, variants.Length)].Id;
        _choices.Add(new(e.Id, e.CausationId, agency.Id, decision.Operation, _reason, e.Depth == 0 ? "due" : "recovery",
            _day - Due(e), _history, _prior, template, report.Id));
    }
}
