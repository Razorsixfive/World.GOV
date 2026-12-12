using System.Text.Json;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Disposable branch of a reviewed constitutional timeline. No state store or scheduler.</summary>
public static class LegislativeRuntime
{
    public const int Limit = 128;
    public const int DependencyLimit = 8;
    public const int AppealLimit = 4;
    public const int RenewalLimit = 3;

    public static FictionalLegislation Demonstrate(GovernmentCatalog catalog)
    {
        var day = new DateOnly(2100, 1, 5);
        Bill Permit(string id, string law, bool require) =>
            new(id, day, "sim-clerk", "sim-clerk", 7, 3, "sim-heir", "central", law, "site-permit", require, day);
        return Preview(catalog, "constitution-monarchy", "sign-records-act", new(1, day.AddDays(3),
            [Permit("permit-one", "permit", true), Permit("freeze-one", "freeze", false),
             Permit("permit-two", "permit", true) with { Change = LawChange.Amend, Previous = "permit-one",
                 Effective = day.AddDays(1), TransitionUntil = day.AddDays(2) }],
            [new("review", day, "sim-judge", "central", LegalAction.Invalidate, "freeze-one"),
             new("exception", day.AddDays(2), "sim-clerk", "central", LegalAction.Exempt, "permit-two", Party: "sim-builder"),
             new("appeal", day.AddDays(3), "sim-judge", "central", LegalAction.ReviewExemption, "permit-two", "exception", Finding: false)]));
    }

    public static FictionalLegislation Preview(GovernmentCatalog catalog, string scenario, string checkpoint,
        LegislativeDocket docket)
    {
        catalog.ThrowIfInvalid();
        var plan = catalog.ConstitutionalScenarios.Single(x => x.Id == scenario);
        var charter = catalog.ConstitutionalTimelines[plan.CaseId].Single(x => x.Command.Id == checkpoint).After;
        Validate(docket, charter.Effective);
        var facts = docket with
        {
            Bills = docket.Bills.Select(b => b with { Dependencies = b.Dependencies.ToArray() }).ToArray(),
            Motions = docket.Motions.ToArray()
        };
        var snapshot = JsonSerializer.Deserialize<ConstitutionalSnapshot>(
            JsonSerializer.SerializeToUtf8Bytes(charter, GovernmentCatalog.JsonOptions), GovernmentCatalog.JsonOptions)!;
        return new Session(snapshot, facts).Run(scenario, checkpoint);
    }

    private static void Validate(LegislativeDocket docket, DateOnly start)
    {
        static bool Key(string? key) => key is { Length: > 0 and <= 48 } &&
            key.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '-');
        static bool Actor(string? actor) => Key(actor) && actor!.Length > 4 && actor.StartsWith("sim-", StringComparison.Ordinal);
        if (docket is not { SchemaVersion: 1, Bills: not null, Motions: not null } || docket.Through < start ||
            docket.Bills.Count > Limit || docket.Motions.Count > Limit - docket.Bills.Count)
            throw new ArgumentException("Invalid legislative docket version, horizon or capacity.");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var b in docket.Bills)
            if (b is null || !Key(b.Id) || !ids.Add(b.Id) || !Key(b.Law) || !Key(b.Subject) || !Key(b.Scope) || !Key(b.District) ||
                !Actor(b.Sponsor) || !Actor(b.Reviewer) || !Actor(b.Signer) || b.Yes is < 0 or > 1000 || b.No is < 0 or > 1000 ||
                !Enum.IsDefined(b.Change) || (b.Change == LawChange.Enact ? b.Previous != null : !Key(b.Previous)) ||
                b.Sitting < start || b.Sitting > docket.Through || b.Effective < b.Sitting ||
                b.Sunset <= b.Effective || b.Emergency && b.Sunset == null ||
                b.TransitionUntil is { } end && (b.Change is not (LawChange.Amend or LawChange.Replace) ||
                    end <= b.Effective || end >= b.Sunset) ||
                b.Dependencies is not { Count: <= DependencyLimit } || !b.Dependencies.All(Key) ||
                b.Dependencies.Distinct().Count() != b.Dependencies.Count)
                throw new ArgumentException("Malformed legislative proposal.");
        foreach (var m in docket.Motions)
            if (m is null || !Key(m.Id) || !ids.Add(m.Id) || !Key(m.Version) || !Key(m.Scope) || !Actor(m.Actor) ||
                m.Date < start || m.Date > docket.Through || !Enum.IsDefined(m.Action) ||
                (m.Action == LegalAction.Exempt ? !Actor(m.Party) : m.Party != null) ||
                (m.Action is LegalAction.Interpret or LegalAction.ReviewExemption or LegalAction.Appeal) != m.Finding.HasValue ||
                m.Related != null && !Key(m.Related) ||
                m.Action is LegalAction.ReviewExemption or LegalAction.Appeal or LegalAction.Remand or LegalAction.Jurisdiction && m.Related == null ||
                m.Action is not (LegalAction.Interpret or LegalAction.ReviewExemption or LegalAction.Appeal or LegalAction.Remand or LegalAction.Jurisdiction) && m.Related != null)
                throw new ArgumentException("Malformed legislative motion.");
    }

    private sealed class Session(ConstitutionalSnapshot charter, LegislativeDocket docket)
    {
        private readonly List<LegalReceipt> audit = [];
        private readonly Dictionary<string, Bill> active = new();
        private readonly HashSet<string> identities = [];
        private readonly HashSet<string> approved = [];
        private readonly Dictionary<string, int> renewals = new();
        private readonly Dictionary<string, LegalMotion> decisions = new();
        private readonly Dictionary<string, bool> interpretations = new();
        private readonly HashSet<string> exemptions = [];
        private readonly HashSet<string> closed = [];
        private readonly Dictionary<string, int> depth = new();
        private readonly HashSet<string> controlling = [];
        private DateOnly date;

        public FictionalLegislation Run(string scenario, string checkpoint)
        {
            var days = docket.Bills.SelectMany(b => new DateOnly?[] { b.Sitting, b.Effective, b.Sunset, b.TransitionUntil })
                .OfType<DateOnly>().Concat(docket.Motions.Select(m => m.Date)).Append(docket.Through)
                .Where(d => d <= docket.Through).Distinct().Order();
            foreach (var day in days)
            {
                date = day;
                foreach (var b in active.Values.Where(b => b.Sunset == day).OrderBy(b => b.Id, StringComparer.Ordinal).ToArray())
                    End(b, b.Id, b.Emergency ? "GOV-LEG-004" : "Expired");
                foreach (var b in docket.Bills.Where(b => b.Sitting == day).OrderBy(b => b.Id, StringComparer.Ordinal))
                    Sit(b);
                foreach (var b in docket.Bills.Where(b => b.Effective == day && b.TransitionUntil != null && approved.Contains(b.Id))
                    .OrderBy(b => b.Id, StringComparer.Ordinal))
                    audit.Add(new(day, b.Id, "Transition", b.Id, Related: b.Previous));
                foreach (var b in docket.Bills.Where(b => (b.TransitionUntil ?? b.Effective) == day && approved.Contains(b.Id))
                    .OrderBy(b => b.Id, StringComparer.Ordinal))
                    Commence(b);
                Resolve();
                foreach (var m in docket.Motions.Where(m => m.Date == day).OrderBy(m => m.Id, StringComparer.Ordinal))
                {
                    Decide(m);
                    Resolve();
                }
            }
            return new(scenario, checkpoint, charter, docket, audit.ToArray(), active.Keys.Order(StringComparer.Ordinal).ToArray(),
                controlling.Order(StringComparer.Ordinal).ToArray(), exemptions.Order(StringComparer.Ordinal).ToArray());
        }

        private bool Authorized(string id, string version, string actor, ConstitutionalPower power, string scope, string outcome)
        {
            var grant = new ConstitutionalGrant(power, scope);
            var allowed = ConstitutionalRuntime.Holds(charter, actor, grant, date);
            audit.Add(new(date, id, allowed ? outcome : "GOV-LEG-005", version, actor, grant));
            return allowed;
        }

        private void Sit(Bill b)
        {
            if (!Authorized(b.Id, b.Id, b.Sponsor, ConstitutionalPower.Legislate, b.Scope, "Proposed") ||
                !Authorized(b.Id, b.Id, b.Reviewer, ConstitutionalPower.Legislate, b.Scope, "Reviewed")) return;
            audit.Add(new(date, b.Id, b.Yes > b.No ? "Passed" : "Rejected", b.Id, b.Reviewer));
            if (b.Yes > b.No && Authorized(b.Id, b.Id, b.Signer, ConstitutionalPower.SignLaw, b.Scope, "Approved"))
                approved.Add(b.Id);
        }

        private void End(Bill b, string entry, string outcome)
        {
            active.Remove(b.Id);
            exemptions.RemoveWhere(id => decisions[id].Version == b.Id);
            audit.Add(new(date, entry, outcome, b.Id));
        }

        private void Commence(Bill b)
        {
            void Refuse(string reason) => audit.Add(new(date, b.Id, reason, b.Id, Related: b.Previous));
            if (b.Change is LawChange.Enact or LawChange.Replace && identities.Contains(b.Law))
            {
                Refuse("IdentityReserved");
                return;
            }
            if (b.Previous is { } previous)
            {
                if (!active.TryGetValue(previous, out var old)) { Refuse("GOV-LEG-002"); return; }
                if (old.Scope != b.Scope || old.District != b.District || (b.Change != LawChange.Replace && b.Law != old.Law))
                {
                    Refuse("GOV-LEG-006");
                    return;
                }
                if (b.Change == LawChange.Amend && old.Sunset != null && (b.Sunset == null || b.Sunset > old.Sunset))
                {
                    Refuse("RenewalRequired");
                    return;
                }
                if (b.Change == LawChange.Renew)
                {
                    if (old.Sunset == null || b.Sunset == null || b.Sunset <= old.Sunset || old.Subject != b.Subject ||
                        old.Require != b.Require || old.Emergency != b.Emergency || !old.Dependencies.SequenceEqual(b.Dependencies))
                    {
                        Refuse("InvalidRenewal");
                        return;
                    }
                    int count = renewals.GetValueOrDefault(b.Law) + 1;
                    if (count > 1) audit.Add(new(date, b.Id, "GOV-LEG-007", b.Id, Related: previous));
                    if (count > RenewalLimit) { Refuse("RenewalLimit"); return; }
                    renewals[b.Law] = count;
                }
                End(old, b.Id, b.Change.ToString());
            }
            identities.Add(b.Law);
            active.Add(b.Id, b);
            audit.Add(new(date, b.Id, "Commenced", b.Id));
        }

        private void Decide(LegalMotion m)
        {
            void Record(string outcome) => audit.Add(new(date, m.Id, outcome, m.Version, m.Actor, Related: m.Related));
            var power = m.Action is LegalAction.Repeal or LegalAction.Exempt ? ConstitutionalPower.Legislate : ConstitutionalPower.Judge;
            if (!Authorized(m.Id, m.Version, m.Actor, power, m.Scope, "Authorized")) return;
            if (!active.TryGetValue(m.Version, out var law)) { Record("GOV-LEG-002"); return; }
            if (law.Scope != m.Scope) { Record("GOV-LEG-006"); return; }
            var prior = m.Related is { } key ? decisions.GetValueOrDefault(key) : null;
            switch (m.Action)
            {
                case LegalAction.Uphold:
                    // Constitutional approval leaves the current text and any ordinary conflicts intact.
                    break;
                case LegalAction.Repeal:
                case LegalAction.Invalidate:
                    End(law, m.Id, m.Action.ToString());
                    return;
                case LegalAction.Exempt:
                    if (exemptions.Any(id => decisions[id].Version == m.Version && decisions[id].Party == m.Party))
                    {
                        Record("DuplicateExemption");
                        return;
                    }
                    exemptions.Add(m.Id);
                    break;
                case LegalAction.Jurisdiction:
                    if (!active.TryGetValue(m.Related!, out var other) || other.Scope != m.Scope ||
                        other.District != law.District || other.Subject != law.Subject || Requires(law) == Requires(other))
                    {
                        Record("GOV-LEG-006");
                        return;
                    }
                    End(other, m.Id, "Displaced");
                    break;
                case LegalAction.Interpret:
                    if (m.Related != null && (prior?.Action != LegalAction.Interpret || prior.Scope != m.Scope ||
                        !active.TryGetValue(prior.Version, out var source) || source.District != law.District || source.Subject != law.Subject ||
                        closed.Contains(prior.Id) || prior.Finding != m.Finding))
                    {
                        Record("PrecedentConflict");
                        return;
                    }
                    if (interpretations.TryGetValue(m.Version, out var finding) && finding != m.Finding)
                    {
                        Record("ConflictingDecision");
                        return;
                    }
                    if (interpretations.ContainsKey(m.Version)) { Record("AlreadyInterpreted"); return; }
                    interpretations[m.Version] = m.Finding!.Value;
                    break;
                case LegalAction.ReviewExemption:
                    if (prior?.Action != LegalAction.Exempt || prior.Version != m.Version || !exemptions.Contains(prior.Id) ||
                        !closed.Add(prior.Id))
                    {
                        Record("InvalidReference");
                        return;
                    }
                    if (m.Finding == false) exemptions.Remove(prior.Id);
                    break;
                case LegalAction.Appeal:
                case LegalAction.Remand:
                    if (prior == null || prior.Version != m.Version || closed.Contains(prior.Id) ||
                        prior.Action is not (LegalAction.Exempt or LegalAction.ReviewExemption or LegalAction.Appeal or LegalAction.Interpret))
                    {
                        Record("InvalidReference");
                        return;
                    }
                    var level = depth.GetValueOrDefault(prior.Id) + 1;
                    if (level > AppealLimit) { Record("AppealLimit"); return; }
                    var root = prior;
                    while (root.Action is LegalAction.Appeal or LegalAction.ReviewExemption)
                        root = decisions[root.Related!];
                    if (root.Action == LegalAction.Exempt)
                    {
                        if (m.Finding == true && exemptions.Any(id => id != root.Id && decisions[id].Version == root.Version &&
                            decisions[id].Party == root.Party))
                        {
                            Record("DuplicateExemption");
                            return;
                        }
                        if (m.Finding == true) exemptions.Add(root.Id);
                        else exemptions.Remove(root.Id);
                    }
                    else if (m.Finding is bool interpretation) interpretations[m.Version] = interpretation;
                    else interpretations.Remove(m.Version);
                    depth[m.Id] = level;
                    closed.Add(prior.Id);
                    break;
            }
            decisions.Add(m.Id, m);
            Record(m.Action.ToString());
        }

        private bool Requires(Bill b) => interpretations.GetValueOrDefault(b.Id, b.Require);

        // Only a law whose entire dependency closure is available can control a subject.
        private HashSet<LegalReceipt> problems = [];
        private void Resolve()
        {
            var current = new HashSet<LegalReceipt>();
            void Diagnose(LegalReceipt row)
            {
                var key = row with { Date = default };
                if (current.Add(key) && !problems.Contains(key)) audit.Add(row);
            }
            controlling.Clear();
            var laws = active.Values.ToDictionary(b => b.Law, StringComparer.Ordinal);
            var blocked = new HashSet<string>();
            foreach (var group in laws.Values.GroupBy(b => (b.Scope, b.District, b.Subject)))
            {
                bool emergency = group.Any(x => x.Emergency);
                var highest = group.Where(b => b.Emergency == emergency).ToArray();
                var conflict = highest.Select(Requires).Distinct().Count() > 1;
                foreach (var b in group)
                {
                    if (!conflict && b.Emergency == emergency) continue;
                    blocked.Add(b.Law);
                    Diagnose(new(date, b.Id, conflict ? "GOV-LEG-003" : "Subordinate", b.Id));
                }
            }
            foreach (var b in laws.Values)
            {
                var missing = b.Dependencies.FirstOrDefault(id => !laws.ContainsKey(id));
                if (missing == null)
                {
                    var foreign = b.Dependencies.FirstOrDefault(id => laws[id].District != b.District || laws[id].Scope != b.Scope);
                    if (foreign != null)
                    {
                        blocked.Add(b.Law);
                        Diagnose(new(date, b.Id, "GOV-LEG-006", b.Id, Related: foreign));
                    }
                    continue;
                }
                blocked.Add(b.Law);
                Diagnose(new(date, b.Id, identities.Contains(missing) ? "GOV-LEG-002" : "MissingDependency", b.Id, Related: missing));
            }
            var pending = laws.Values.ToList();
            while (pending.Count > 0)
            {
                var consumed = pending.RemoveAll(b =>
                {
                    if (blocked.Contains(b.Law)) return true;
                    if (b.Dependencies.Any(blocked.Contains))
                    {
                        blocked.Add(b.Law);
                        Diagnose(new(date, b.Id, "DependencyBlocked", b.Id));
                    }
                    else if (b.Dependencies.All(id => controlling.Contains(laws[id].Id))) controlling.Add(b.Id);
                    else return false;
                    return true;
                });
                if (consumed > 0) continue;
                foreach (var b in pending) Diagnose(new(date, b.Id, "GOV-LEG-001", b.Id));
                break;
            }
            problems = current;
        }
    }
}
