using System.Globalization;
using System.Text.Json;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

// Bind reviewed evidence to a case at intake. No event or research payload supplies a handler.
internal static class CounterReviews
{
    private static readonly Dictionary<string, string> MonthlyInputs = [];
    private static readonly Dictionary<string, PermitReview> Permits = [];
    private static readonly Dictionary<string, ServiceReview> Services = [];
    private static readonly Dictionary<string, string[]> Participants = [];
    private static readonly List<GovernmentScenario> Plans = [];
    private static readonly string[] Ministries = [PermitReview.Ministry.Id, .. ServiceTrials.Ministries.Select(m => m.Id)];

    static CounterReviews()
    {
        foreach (var input in ServiceTrials.Inputs.Concat(["brief", "register", "recurring", "unfunded"]))
            Plan(input, [input]);

        // Each portfolio offers independent referrals concurrently to the dispatch policy.
        string[] inputs = ["brief", "simplify", "repair", "online"];
        for (int mask = 1; mask < 1 << inputs.Length; mask++)
        {
            var indices = Enumerable.Range(0, inputs.Length).Where(i => (mask & 1 << i) != 0).ToArray();
            Plan(string.Join("-", indices.Select(i => Ministries[i].ToLowerInvariant())), indices.Select(i => inputs[i]));
        }

        static void Plan(string name, IEnumerable<string> inputs)
        {
            List<ScenarioCase> cases = [];
            foreach (var input in inputs)
            {
                var id = $"COUNTER-{name}-{input}".ToUpperInvariant();
                if (Ministries.Contains(name.ToUpperInvariant())) MonthlyInputs.Add(id, input);
                if (ServiceTrials.Inputs.Contains(input))
                {
                    var review = new ServiceReview(input, [], id);
                    Services.Add(id, review);
                    Participants.Add(id, ServiceTrials.Evaluate(input).Select(s => s.Office).Distinct().ToArray());
                    cases.Add(review.Seed);
                }
                else
                {
                    var review = new PermitReview(input, id);
                    Permits.Add(id, review);
                    Participants.Add(id, input is "recurring" or "unfunded" ? ["BPA", "MSC", "MFA"] : ["BPA", "MSC"]);
                    cases.Add(review.Seed);
                }
            }
            Plans.Add(new(1, "counter-" + name, "Permit counter review · " + name, cases.AsReadOnly()));
        }
    }

    private static bool Handles(string type) => ServiceReview.Owners.ContainsKey(type) || PermitReview.Routes.ContainsKey(type);

    internal static void Register(GovernmentCatalog catalog)
    {
        if (!catalog.Agencies.Any(a => Ministries.Contains(a.Id) || a.Subscriptions.Any(r => Handles(r.Operation)))) return;
        catalog.CounterEnabled = true;
        foreach (var (type, owner) in ServiceReview.Owners.Select(p => (p.Key, p.Value))
            .Concat(PermitReview.Routes.Select(p => (p.Key, p.Value.Owner))))
        {
            var expected = PermitReview.Routes.ContainsKey(type) ? PermitReview.Route(type) : new AgencyRoute(type, type);
            var subscriptions = catalog.Agencies.SelectMany(a => a.Subscriptions
                .Where(r => r.Operation == type || r.EventType == type).Select(r => (a.Id, Route: r))).ToArray();
            if (subscriptions.Length != 1 || subscriptions[0] != (owner, expected))
                catalog.Errors.Add($"Invalid counter authority for {type}.");
        }
        if (catalog.Scenarios.SelectMany(p => p.Cases).Any(c => Handles(c.EventType)) ||
            catalog.Agencies.Any(a => a.Schedules.Any(s => Handles(s.EventType)) ||
                a.Subscriptions.Any(r => !Handles(r.Operation) && r.NextEvent != null && Handles(r.NextEvent))))
            catalog.Errors.Add("Counter events require registered evidence.");
        catalog.Scenarios.AddRange(Plans);
    }

    internal static void RestoreLegacyRegistration(GovernmentCatalog catalog)
    {
        catalog.CounterEnabled = false;
        catalog.Scenarios.RemoveAll(Plans.Contains);
        catalog.Agencies.RemoveAll(a => Ministries.Contains(a.Id));
        for (int i = 0; i < catalog.Agencies.Count; i++)
        {
            var a = catalog.Agencies[i];
            catalog.Agencies[i] = a with { Subscriptions = a.Subscriptions.Where(r => !Handles(r.Operation)).ToArray() };
        }
    }

    // Resolve only the four registered single-office seeds. Never retain a global cache of dated cases.
    private static string Template(string id)
    {
        if (id.Length > 15 && id.StartsWith("COUNTER-", StringComparison.Ordinal) && id[14] == '-' &&
            DateTime.TryParseExact(id.AsSpan(8, 6), "yyyyMM", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            var template = id.Remove(8, 7);
            if (MonthlyInputs.ContainsKey(template)) return template;
        }
        return id;
    }

    private static string Dated(string template, DateTime utc) =>
        template.Insert(8, utc.ToString("yyyyMM", CultureInfo.InvariantCulture) + "-");

    internal static IEnumerable<ScenarioCase> Monthly(GovernmentCatalog catalog, DateTime utc, bool preview)
    {
        foreach (var template in MonthlyInputs.Keys.Where(id => Admit(catalog, id)))
        {
            var seed = Services.GetValueOrDefault(template)?.Seed ?? Permits[template].Seed;
            yield return seed with { Id = Dated(template, utc), Origin = preview ? "Seeded demonstration" : "Fictional simulation" };
        }
    }

    internal static bool IsPermit(string id) => Permits.ContainsKey(Template(id));

    internal static ServiceReview? Service(string id)
    {
        var template = Template(id);
        if (!Services.TryGetValue(template, out var service)) return null;
        return template == id ? service : new ServiceReview(MonthlyInputs[template], [], id);
    }

    private static PermitReview Permit(string id) => Permits.TryGetValue(id, out var permit)
        ? permit : new PermitReview(MonthlyInputs[Template(id)], id);

    internal static bool Admit(GovernmentCatalog catalog, string id) =>
        !Participants.TryGetValue(Template(id), out var offices) || catalog.Configuration.InterdepartmentalOperations &&
        offices.All(owner => catalog.Agencies.Any(a => a.Id == owner && a.Enabled));

    internal static bool IsCase(string id) => Participants.ContainsKey(Template(id));

    internal static bool Supports(string id, string operation) =>
        Service(id) is { } service ? service.StepAt(1) == operation :
        IsPermit(id) && operation == (id.EndsWith("-BRIEF", StringComparison.Ordinal) ? "scope.defend" : "scope.propose");

    internal static bool Blocked(AdministrativeEvent e, IEnumerable<AdministrativeEvent> deferred,
        IEnumerable<AdministrativeEvent> pending) => e.Type == "access.renew" &&
        deferred.Concat(pending).Any(p => p.CaseId == e.CaseId && p.Type == "access.test");

    internal static IEnumerable<IAdministrativeOperation> Operations =>
        ServiceReview.Owners.Keys.Concat(PermitReview.Routes.Keys).Select(type => new Operation(type));

    private sealed class Operation(string type) : IAdministrativeOperation
    {
        public string Id => type;
        public OperationOutcome Execute(OperationContext context)
        {
            var id = context.Case.Id;
            if (Expected(id, context.History) != type) throw new InvalidOperationException("Invalid counter transition.");
            var handlers = Service(id) is { } service ? service.Operations : Permit(id).Operations;
            return handlers.Single(o => o.Id == type).Execute(context);
        }
    }

    private static string? Expected(string id, IReadOnlyList<AdministrativeDecision> history)
    {
        if (Service(id) is { } service) return service.StepAt(history.Count);
        if (!IsPermit(id)) throw new InvalidOperationException("Unregistered counter case.");
        return history.LastOrDefault() is { } prior ? PermitReview.Successor(prior.Operation, prior.Finding!) : "permit.inspect";
    }

    internal static void Validate(GovernmentState state)
    {
        foreach (var e in state.Pending.Concat(state.Audit.Select(d => d.Event)))
            if (Handles(e.Type) != IsCase(e.CaseId))
                throw new InvalidOperationException("Foreign counter event.");
        foreach (var item in state.Cases.Where(c => IsCase(c.Id)))
        {
            var history = state.Audit.Where(d => d.Event.CaseId == item.Id).OrderBy(d => d.Event.Depth).ToArray();
            var pending = state.Pending.Where(e => e.CaseId == item.Id).ToArray();
            ValidatePrefix(item, history, pending);
        }
    }

    // Reconstruct retained facts and outstanding edges from the registered seed. Approval changes
    // must not force a historical decision to be re-ranked or a caption to be regenerated.
    private static void ValidatePrefix(AdministrativeCase item, AdministrativeDecision[] history, AdministrativeEvent[] pending)
    {
        static void Require(bool valid)
        {
            if (!valid) throw new InvalidOperationException("Invalid counter evidence or obligation.");
        }
        var template = Template(item.Id);
        Require(template == item.Id || item.Id == Dated(template, item.CreatedAt.UtcDateTime));
        var service = Service(item.Id);
        var seed = service?.Seed ?? Permit(item.Id).Seed;
        var state = new GovernmentState();
        var expected = new AdministrativeCase
        {
            Id = seed.Id, Title = seed.Title, OriginalProblem = seed.Problem, AssignedAgency = seed.Agency,
            Origin = item.Origin, CreatedAt = item.CreatedAt, OriginalDeadline = item.CreatedAt.AddYears(1),
            CurrentDeadline = item.CreatedAt.AddYears(1), PublicReference = item.PublicReference,
            ApprovedForPublicRelease = item.ApprovedForPublicRelease
        };
        state.Pending.Add(new(GovernmentEngine.StableId(seed.Id, "initial"), seed.EventType, "EXECUTIVE",
            seed.Agency, item.CreatedAt, seed.Id, seed.Id, null, 0));
        Require(history.Length <= 8);
        foreach (var decision in history)
        {
            var e = decision.Event;
            Require(state.Pending.Remove(e) && decision.Operation == e.Type && decision.PreviousStatus == expected.Status);
            var outcome = new Operation(e.Type).Execute(new(expected, e) { History = state.Audit });
            Require(decision.Status == outcome.Case.Status && decision.Explanation.StartsWith(outcome.Explanation, StringComparison.Ordinal) &&
                JsonSerializer.Serialize(decision.Finding) == JsonSerializer.Serialize(outcome.Finding));
            expected = outcome.Case with
            {
                AssignedAgency = e.Recipient,
                ParticipatingAgencies = expected.ParticipatingAgencies.Append(e.Recipient).Distinct().Order(StringComparer.Ordinal).ToArray(),
                Policies = expected.Policies.Concat(decision.Policies).Distinct().Order(StringComparer.Ordinal).ToArray()
            };
            state.Audit.Add(decision);
            if (service != null) service.Schedule(state, e);
            else if (PermitReview.Successor(e.Type, outcome) is { } next)
            {
                var owner = PermitReview.Routes[next].Owner;
                state.Pending.Add(new(GovernmentEngine.StableId(e.Id, owner, next), next, e.Recipient, owner,
                    e.At.AddDays(1), item.Id, item.Id, e.Id, e.Depth + 1) { ScheduledForLater = true });
            }
        }
        Require(state.Pending.Count == pending.Length && state.Pending.All(pending.Contains) &&
            JsonSerializer.Serialize(expected) == JsonSerializer.Serialize(item));
    }
}
