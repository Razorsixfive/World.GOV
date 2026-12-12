using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Fictional authority and deterministic transitions for reviewed local scenarios.</summary>
internal static class ConstitutionalRuntime
{
    public const string Agency = "DOJ";
    public const string Operation = "constitution.review";
    public const string Origin = "Fictional constitutional simulation";
    public const int MaximumSteps = 12;

    public static ConstitutionalSnapshot Open(ConstitutionalScenario scenario) =>
        new(scenario.Opening, scenario.Effective, scenario.Officeholders,
            scenario.Opening.Institutions, scenario.Opening.Laws)
        {
            TermEnds = scenario.Opening.Election is { } election && Holder(scenario.Officeholders, election.Office) is not null
                ? scenario.Effective.AddDays(election.TermDays) : null
        };

    internal static bool Holds(ConstitutionalSnapshot state, string actor, ConstitutionalGrant grant, DateOnly effective) =>
        state.Arrangement.Offices.Any(office => office.Grants.Contains(grant) &&
            Holder(state.Officeholders, office.Id) == actor &&
            (office.Id != state.Arrangement.Election?.Office || state.TermEnds is { } ends && effective < ends)) ||
        state.Arrangement.Succession is { } succession && state.Regent == actor && succession.RegentGrants.Contains(grant);

    public static ConstitutionalTransition Apply(ConstitutionalScenario scenario, ConstitutionalSnapshot state,
        ConstitutionalCommand command, IReadOnlyList<ConstitutionalTransition> history)
    {
        var arrangement = state.Arrangement;
        var succession = arrangement.Succession;
        var election = arrangement.Election;
        var coalition = arrangement.Coalition;
        var effective = command.Effective;
        if (effective < state.Effective) throw new InvalidOperationException("Constitutional steps are out of chronological order.");
        var next = state with { Effective = effective };
        ConstitutionalTransition Result(ConstitutionalOutcome outcome, params string[] details) =>
            new(scenario.Id, command, outcome, state, next, details);
        bool Allows(ConstitutionalPower power, string scope = "central") =>
            Holds(state, command.Actor, new(power, scope), effective);
        bool HasConfidence(IEnumerable<string> parties) => coalition is not null &&
            coalition.Parties.Where(x => parties.Contains(x.Id, StringComparer.Ordinal)).Sum(x => x.Seats) >= coalition.ConfidenceThreshold;
        ConstitutionalTransition Denied() => Result(ConstitutionalOutcome.AuthorityDenied);

        switch (command.Action)
        {
            case ConstitutionalAction.UsePower:
                var grant = command.Grant!;
                if (!Allows(grant.Power, grant.Scope)) return Denied();
                if (grant.Power == ConstitutionalPower.SignLaw && !state.LawRegister.Contains(command.Subject!, StringComparer.Ordinal))
                    return Denied();
                if (command.Support.Count > 0 && (grant.Power != ConstitutionalPower.Executive || grant.Scope != "central" || coalition is null ||
                    !command.Support.All(id => coalition.Parties.Any(p => p.Id == id)))) return Denied();
                if (grant.Power == ConstitutionalPower.Executive && grant.Scope == "central" && coalition is not null &&
                    (state.Coalition is null || !HasConfidence(state.Coalition.Parties.Concat(command.Support))))
                    return Result(ConstitutionalOutcome.MinoritySupportRequired);
                return Result(ConstitutionalOutcome.Authorized);

            case ConstitutionalAction.Abdicate:
                if (succession is null || Holder(state.Officeholders, succession.Office) != command.Actor) return Denied();
                next = next with { Officeholders = Replace(next.Officeholders, succession.Office, null), Regent = null };
                return Result(ConstitutionalOutcome.AbdicationRecorded, command.Actor);

            case ConstitutionalAction.Accession:
                if (succession is null || !Allows(ConstitutionalPower.Succession) ||
                    Holder(state.Officeholders, succession.Office) is not null) return Denied();
                var eligible = succession.Claims.Where(x => x.Eligible).OrderBy(x => x.Priority).ThenBy(x => x.Person, StringComparer.Ordinal).ToArray();
                if (succession.Order == SuccessionOrder.Ranked && eligible.Length > 0)
                    eligible = eligible.Where(x => x.Priority == eligible[0].Priority).ToArray();
                if (eligible.Length != 1) return Result(ConstitutionalOutcome.SuccessionCrisis, eligible.Select(x => x.Person).ToArray());
                next = next with { Officeholders = Replace(next.Officeholders, succession.Office, eligible[0].Person), Regent = null };
                ValidateHolders(next.Arrangement, next.Officeholders);
                return Result(ConstitutionalOutcome.AccessionRecorded, eligible[0].Person);

            case ConstitutionalAction.Regency:
                if (succession is null || !Allows(ConstitutionalPower.Succession) ||
                    Holder(state.Officeholders, succession.Office) is not null || !succession.Regents.Contains(command.Subject!, StringComparer.Ordinal))
                    return Denied();
                next = next with { Regent = command.Subject };
                return Result(ConstitutionalOutcome.RegencyEstablished, command.Subject!);

            case ConstitutionalAction.Election:
                if (election is null || !Allows(ConstitutionalPower.Election) ||
                    Holder(state.Officeholders, election.Office) is not null && effective < state.TermEnds) return Denied();
                var tally = command.Ballots.GroupBy(x => x.Candidate).OrderByDescending(x => x.Count())
                    .ThenBy(x => x.Key, StringComparer.Ordinal).ToArray();
                if (command.Ballots.Any(x => !election.Electors.Contains(x.Elector) || !election.Candidates.Contains(x.Candidate)) ||
                    tally.Length == 0 || command.Ballots.Count < election.Quorum ||
                    tally.Length > 1 && tally[0].Count() == tally[1].Count() ||
                    election.RequireMajority && tally[0].Count() <= command.Ballots.Count / 2)
                    return Result(ConstitutionalOutcome.ElectionPending);
                next = next with { Officeholders = Replace(next.Officeholders, election.Office, tally[0].Key),
                    TermEnds = effective.AddDays(election.TermDays), Coalition = null };
                ValidateHolders(next.Arrangement, next.Officeholders);
                return Result(ConstitutionalOutcome.ElectionResolved, tally[0].Key);

            case ConstitutionalAction.FormCoalition:
                if (coalition is null || !Allows(ConstitutionalPower.Coalition) || state.Coalition is not null ||
                    HeadOfGovernment(state) is null) return Denied();
                var agreement = command.Agreement!;
                if (!agreement.Parties.All(id => coalition.Parties.Any(p => p.Id == id))) return Denied();
                var conflicts = coalition.Parties.Where(x => agreement.Parties.Contains(x.Id)).SelectMany(x => x.Requirements)
                    .GroupBy(x => x.Key, StringComparer.Ordinal).Where(x => x.Select(y => y.Value).Distinct().Count() > 1)
                    .Select(x => x.Key).Order(StringComparer.Ordinal).ToArray();
                if (!agreement.Parties.Order(StringComparer.Ordinal).SequenceEqual(agreement.Approvals.Order(StringComparer.Ordinal)) ||
                    !conflicts.SequenceEqual(agreement.Compromises.Keys.Order(StringComparer.Ordinal)))
                    return Result(ConstitutionalOutcome.CoalitionConflict, conflicts);
                next = next with { Coalition = agreement };
                return Result(ConstitutionalOutcome.CoalitionFormed, conflicts);

            case ConstitutionalAction.EndCoalition:
                if (!Allows(ConstitutionalPower.Coalition) || state.Coalition is null) return Denied();
                next = next with { Coalition = null };
                return Result(ConstitutionalOutcome.CoalitionEnded);

            case ConstitutionalAction.Confidence:
                if (coalition is null || !Allows(ConstitutionalPower.Confidence) || HeadOfGovernment(state) is not { } government ||
                    !command.Support.All(id => coalition.Parties.Any(p => p.Id == id))) return Denied();
                if (HasConfidence(command.Support)) return Result(ConstitutionalOutcome.ConfidenceRetained);
                next = next with { Coalition = null, Officeholders = Replace(next.Officeholders, government.Office, null), TermEnds = null };
                return Result(ConstitutionalOutcome.ConfidenceLost, government.Person);

            case ConstitutionalAction.Migrate:
            case ConstitutionalAction.Revolution:
            case ConstitutionalAction.Rollback:
                if (!Allows(ConstitutionalPower.Amend)) return Denied();
                var proposed = command.Arrangement!;
                var prior = history.Select(x => x.Before.Arrangement).Append(arrangement).ToArray();
                if (prior.Any(x => x.Id == proposed.Id)) throw new InvalidOperationException("Constitutional version identifiers must be unique.");
                if (command.Action == ConstitutionalAction.Rollback &&
                    !prior.Any(x => x.Id == command.Subject && x.Id != arrangement.Id &&
                        x.Systems.Order().SequenceEqual(proposed.Systems.Order()) && SameAuthority(x, proposed)))
                    return Denied();
                var retained = arrangement.RequiredCeremonies.Except(proposed.RequiredCeremonies, StringComparer.Ordinal)
                    .Order(StringComparer.Ordinal).ToArray();
                if (retained.Length != 0 && command.Action != ConstitutionalAction.Revolution)
                    return Result(ConstitutionalOutcome.CeremonyRetained, retained);
                var holders = state.Officeholders.Where(x => proposed.Offices.Any(office => office.Id == x.Office &&
                    arrangement.Offices.Any(previous => previous.Id == office.Id && previous.Institution == office.Institution && previous.Role == office.Role))).ToArray();
                ValidateHolders(proposed, holders);
                next = next with
                {
                    Arrangement = proposed,
                    Officeholders = holders,
                    InstitutionalRegister = Merge(state.InstitutionalRegister, proposed.Institutions),
                    LawRegister = Merge(state.LawRegister, proposed.Laws),
                    TermEnds = proposed.Election is { } newElection && Holder(holders, newElection.Office) is not null
                        ? election?.Office == newElection.Office ? state.TermEnds : effective.AddDays(newElection.TermDays) : null,
                    Coalition = null,
                    Regent = null
                };
                var changedAuthority = arrangement.Offices.SelectMany(x => x.Grants.Select(grant => $"{x.Id}/{grant.Power}/{grant.Scope}"))
                    .Except(proposed.Offices.SelectMany(x => x.Grants.Select(grant => $"{x.Id}/{grant.Power}/{grant.Scope}")), StringComparer.Ordinal)
                    .Order(StringComparer.Ordinal).ToArray();
                return command.Action switch
                {
                    ConstitutionalAction.Revolution => Result(ConstitutionalOutcome.InstitutionalFork, changedAuthority),
                    ConstitutionalAction.Rollback => Result(ConstitutionalOutcome.ConstitutionRolledBack, changedAuthority),
                    _ => Result(ConstitutionalOutcome.ConstitutionMigrated, changedAuthority)
                };
            default:
                throw new InvalidOperationException("Unrecognized constitutional action.");
        }
    }

    public static IReadOnlyList<ConstitutionalTransition> Replay(ConstitutionalScenario scenario)
    {
        ValidateScenario(scenario);
        var current = Open(scenario);
        var history = new List<ConstitutionalTransition>();
        foreach (var command in scenario.Commands)
        {
            var result = Apply(scenario, current, command, history);
            history.Add(result);
            current = result.After;
        }
        return history;
    }

    private static void ValidateScenario(ConstitutionalScenario scenario)
    {
        Require(scenario.SchemaVersion == 1 && scenario.Id.StartsWith("constitution-", StringComparison.Ordinal) &&
            scenario.Commands.Count is >= 1 and <= MaximumSteps &&
            Unique(scenario.Commands.Select(x => x.Id)), "invalid scenario version, budget or step identifiers");
        ValidateArrangement(scenario.Opening);
        ValidateHolders(scenario.Opening, scenario.Officeholders);
        foreach (var action in scenario.Commands)
        {
            Require(Synthetic(action.Actor) && action.Effective.Year <= 9900, "invalid actor or effective date");
            Require((action.Grant is not null) == (action.Action == ConstitutionalAction.UsePower) &&
                (action.Agreement is not null) == (action.Action == ConstitutionalAction.FormCoalition) &&
                (action.Arrangement is not null) == (action.Action is ConstitutionalAction.Migrate or ConstitutionalAction.Revolution or ConstitutionalAction.Rollback) &&
                (action.Subject is not null) == (action.Action is ConstitutionalAction.Regency or ConstitutionalAction.Rollback ||
                    action.Grant?.Power == ConstitutionalPower.SignLaw) &&
                (action.Ballots.Count == 0 || action.Action == ConstitutionalAction.Election) &&
                (action.Support.Count == 0 || action.Action is ConstitutionalAction.Confidence or ConstitutionalAction.UsePower), "unexpected command arguments");
            Require((action.Grant is null || ValidGrant(action.Grant)) &&
                Unique(action.Ballots.Select(x => x.Elector)) && action.Ballots.All(x => Synthetic(x.Elector) && Synthetic(x.Candidate)) &&
                Unique(action.Support) && action.Support.All(Synthetic), "invalid grants, ballots or support");
            if (action.Agreement is { } agreement)
                Require(agreement.Parties.Count > 0 && Unique(agreement.Parties) && Unique(agreement.Approvals) &&
                    agreement.Parties.Concat(agreement.Approvals).All(Synthetic), "invalid coalition agreement");
            if (action.Arrangement is { } arrangement) ValidateArrangement(arrangement);
        }
    }

    private static void ValidateArrangement(ConstitutionalArrangement arrangement)
    {
        var systems = arrangement.Systems;
        bool Has(GovernmentSystem system) => systems.Contains(system);
        var absolute = Has(GovernmentSystem.AbsoluteMonarchy);
        var limited = Has(GovernmentSystem.ConstitutionalMonarchy);
        var democracy = Has(GovernmentSystem.RepresentativeDemocracy);
        var dictatorship = Has(GovernmentSystem.Dictatorship);
        var anarchy = Has(GovernmentSystem.Anarchy);
        Require(systems.Count > 0 && systems.Distinct().Count() == systems.Count && systems.All(Enum.IsDefined) &&
            !(absolute && (limited || democracy || dictatorship)) && !(dictatorship && (limited || democracy)) &&
            (!anarchy || systems.Count == 1), "incompatible systems");
        Require(Unique(arrangement.Institutions) && Unique(arrangement.Laws) && Unique(arrangement.RequiredCeremonies) &&
            Unique(arrangement.Offices.Select(x => x.Id)), "duplicate institutions, laws, ceremonies or offices");
        Require(arrangement.Offices.All(office => Enum.IsDefined(office.Role) && arrangement.Institutions.Contains(office.Institution) &&
            office.Grants.All(ValidGrant) && office.Grants.Distinct().Count() == office.Grants.Count &&
            (office.Role switch
            {
                ConstitutionalRole.RegionalExecutive => Has(GovernmentSystem.Federal) && office.Grants.Count > 0 &&
                    office.Grants.All(g => g.Power == ConstitutionalPower.Executive && g.Scope != "central"),
                ConstitutionalRole.Peer => anarchy && office.Grants.All(g => g.Power == ConstitutionalPower.Ceremony &&
                    g.Scope == office.Id && g.Scope != "central"),
                _ => office.Grants.All(g => g.Scope == "central")
            })), "invalid office or authority scope");
        var headOfState = arrangement.Offices.Where(x => x.Role == ConstitutionalRole.HeadOfState).ToArray();
        var headOfGovernment = arrangement.Offices.Where(x => x.Role == ConstitutionalRole.HeadOfGovernment).ToArray();
        Require(headOfState.Length <= 1 && headOfGovernment.Length <= 1, "duplicate leadership offices");
        Require(!anarchy || arrangement.Offices.All(x => x.Role == ConstitutionalRole.Peer), "peers cannot claim central authority");
        Require(Has(GovernmentSystem.Federal) == arrangement.Offices.Any(x => x.Role == ConstitutionalRole.RegionalExecutive), "federal system requires regional authority");
        Require((absolute || limited) == (arrangement.Succession is not null), "monarchy requires a succession policy");
        Require(democracy == (arrangement.Election is not null), "representative democracy requires an election policy");
        Require(Has(GovernmentSystem.Coalition) == (arrangement.Coalition is not null), "coalition system requires coalition rules");
        if (absolute || dictatorship)
            Require(arrangement.Offices.Count(x => x.Grants.Contains(new(ConstitutionalPower.Executive, "central"))) == 1 &&
                (absolute ? headOfState : headOfGovernment).Any(x => x.Grants.Contains(new(ConstitutionalPower.Executive, "central"))), "centralized executive requires a single office");
        if (limited)
            Require(headOfState.Length == 1 && headOfState[0].Grants.All(g => g.Power is ConstitutionalPower.Ceremony or ConstitutionalPower.SignLaw) &&
                headOfGovernment.Any(x => x.Grants.Contains(new(ConstitutionalPower.Executive, "central"))), "constitutional monarch requires separated executive authority");
        if (democracy || limited)
            Require(arrangement.Offices.Any(x => x.Role == ConstitutionalRole.Legislature && x.Grants.Contains(new(ConstitutionalPower.Legislate, "central"))) &&
                arrangement.Offices.Any(x => x.Role == ConstitutionalRole.Judiciary && x.Grants.Contains(new(ConstitutionalPower.Judge, "central"))) &&
                arrangement.Offices.All(x => x.Grants.All(g => g.Power switch
                {
                    ConstitutionalPower.Judge => x.Role == ConstitutionalRole.Judiciary,
                    ConstitutionalPower.Legislate => x.Role == ConstitutionalRole.Legislature,
                    ConstitutionalPower.Executive => x.Role is ConstitutionalRole.HeadOfGovernment or ConstitutionalRole.RegionalExecutive,
                    _ => true
                })), "executive, legislative and judicial powers must be separated");
        if (arrangement.Succession is { } succession)
            Require(Enum.IsDefined(succession.Order) && headOfState.Any(x => x.Id == succession.Office) && Unique(succession.Claims.Select(x => x.Person)) &&
                succession.Claims.All(x => Synthetic(x.Person) && Synthetic(x.House) && x.Priority >= 0) &&
                Unique(succession.Regents) && succession.Regents.All(Synthetic) &&
                succession.RegentGrants.Distinct().Count() == succession.RegentGrants.Count &&
                succession.RegentGrants.All(g => headOfState[0].Grants.Contains(g) && g.Power is ConstitutionalPower.Ceremony or ConstitutionalPower.SignLaw),
                "invalid succession and regency policy");
        if (arrangement.Election is { } election)
            Require(headOfGovernment.Any(x => x.Id == election.Office && x.Grants.Contains(new(ConstitutionalPower.Executive, "central"))) &&
                election.TermDays is >= 1 and <= 3650 && election.Quorum >= 1 && election.Quorum <= election.Electors.Count &&
                election.Candidates.Count > 0 && Unique(election.Electors) && Unique(election.Candidates) &&
                election.Electors.Concat(election.Candidates).All(Synthetic), "invalid election policy");
        if (arrangement.Coalition is { } coalition)
            Require(headOfGovernment.Length == 1 && coalition.Parties.Count >= 2 && Unique(coalition.Parties.Select(x => x.Id)) &&
                coalition.Parties.All(x => Synthetic(x.Id) && x.Seats is >= 1 and <= 1000) &&
                coalition.ConfidenceThreshold >= 1 && coalition.ConfidenceThreshold <= coalition.Parties.Sum(x => x.Seats), "invalid confidence threshold or parties");
    }

    private static void ValidateHolders(ConstitutionalArrangement arrangement, IReadOnlyList<Officeholder> holders)
    {
        Require(Unique(holders.Select(x => x.Office)) &&
            holders.All(x => Synthetic(x.Person) && arrangement.Offices.Any(o => o.Id == x.Office)), "invalid officeholder");
        if (arrangement.Systems.Contains(GovernmentSystem.ConstitutionalMonarchy) ||
            arrangement.Systems.Contains(GovernmentSystem.RepresentativeDemocracy))
            Require(Unique(holders.Where(x => arrangement.Offices.Single(o => o.Id == x.Office).Role != ConstitutionalRole.Peer)
                .Select(x => x.Person)), "separated offices require different officeholders");
    }

    private static Officeholder? HeadOfGovernment(ConstitutionalSnapshot state) =>
        state.Officeholders.SingleOrDefault(x => state.Arrangement.Offices.Any(o => o.Id == x.Office && o.Role == ConstitutionalRole.HeadOfGovernment));
    private static bool SameAuthority(ConstitutionalArrangement previous, ConstitutionalArrangement proposed) =>
        previous.Offices.Count(x => x.Grants.Count > 0) == proposed.Offices.Count(x => x.Grants.Count > 0) &&
        previous.Offices.Where(x => x.Grants.Count > 0).All(x => proposed.Offices.Any(office => office.Id == x.Id &&
            office.Institution == x.Institution && office.Role == x.Role && office.Grants.Count == x.Grants.Count && office.Grants.All(x.Grants.Contains)));
    private static string? Holder(IEnumerable<Officeholder> holders, string office) => holders.SingleOrDefault(x => x.Office == office)?.Person;
    private static Officeholder[] Replace(IEnumerable<Officeholder> holders, string office, string? person) =>
        holders.Where(x => x.Office != office).Concat(person is null ? [] : [new Officeholder(office, person)])
            .OrderBy(x => x.Office, StringComparer.Ordinal).ToArray();
    private static string[] Merge(IEnumerable<string> existing, IEnumerable<string> additions) =>
        existing.Union(additions, StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
    private static bool ValidGrant(ConstitutionalGrant grant) => Enum.IsDefined(grant.Power) && !string.IsNullOrWhiteSpace(grant.Scope);
    private static bool Synthetic(string id) => id.StartsWith("sim-", StringComparison.Ordinal) && id.Length > 4;
    private static bool Unique(IEnumerable<string> ids) => ids.Distinct(StringComparer.Ordinal).Count() == ids.Count();
    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException($"Invalid constitutional runtime: {message}.");
    }
}
