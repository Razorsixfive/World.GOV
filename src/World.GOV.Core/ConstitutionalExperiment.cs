using System.Text;
using static World.GOV.Core.Government.ConstitutionalPower;

namespace World.GOV.Core.Government;

/// <summary>Disposable v1 assumptions. No caller-supplied commands, grants or historical claims.</summary>
public sealed record ConstitutionalExperiment(
    bool Crown = false, bool Ranked = false, bool Regional = true, bool FullQuorum = false,
    bool ShiftSeat = false, bool Supermajority = false, bool Oversight = true,
    bool SecondChamber = false, bool AppealCourt = false, int Seed = 0)
{
    public const int MaxExportBytes = 2048;

    public byte[] Export(char slot, ExperimentReference? reference = null)
    {
        if (slot is not ('A' or 'B')) throw new ArgumentOutOfRangeException(nameof(slot));
        Validate();
        var text = string.Join("\n",
            $"WORLD.GOV · COUNTERFACTUAL · SIM-SANDBOX-v1 · {slot}",
            reference?.Description ?? "No historical reference",
            "All institutional inputs are invented. No prediction or evidence.",
            $"Crown={Crown} Ranked={Ranked} Regional={Regional} FullQuorum={FullQuorum}",
            $"ShiftSeat={ShiftSeat} Supermajority={Supermajority} Oversight={Oversight}",
            $"SecondChamber={SecondChamber} AppealCourt={AppealCourt} Seed={(Seed == 0 ? "0" : "1")}");
        if (Encoding.UTF8.GetByteCount(text) > MaxExportBytes) throw new InvalidOperationException();
        return Encoding.UTF8.GetBytes(text);
    }

    private void Validate()
    {
        if (Seed is not (0 or 1) || Ranked && !Crown)
            throw new InvalidOperationException("Unsupported experiment.");
    }

    public IReadOnlyList<ConstitutionalTransition> Run()
    {
        Validate();

        var systems = new List<GovernmentSystem> { GovernmentSystem.RepresentativeDemocracy, GovernmentSystem.Coalition };
        var offices = new List<ConstitutionalOffice>();
        var holders = new List<Officeholder>();
        void Seat(string id, ConstitutionalRole role, params ConstitutionalPower[] powers)
        {
            offices.Add(new(id, role, id, powers.Select(power => new ConstitutionalGrant(power,
                role == ConstitutionalRole.RegionalExecutive ? id : "central")).ToArray()));
            holders.Add(new(id, $"sim-{id}"));
        }

        Seat("assembly", ConstitutionalRole.Legislature, Oversight ? [Election, Coalition, Confidence] : [Election, Coalition]);
        Seat("senate", ConstitutionalRole.Legislature);
        Seat("court", ConstitutionalRole.Judiciary);
        Seat("appeals", ConstitutionalRole.Judiciary);
        Seat("cabinet", ConstitutionalRole.HeadOfGovernment, Executive);
        void Grant(string id, ConstitutionalPower power)
        {
            var index = offices.FindIndex(o => o.Id == id);
            var office = offices[index];
            offices[index] = office with { Grants = [.. office.Grants, new(power, "central")] };
        }
        Grant(SecondChamber ? "senate" : "assembly", Legislate);
        var judge = AppealCourt ? "appeals" : "court";
        Grant(judge, Judge);
        if (Regional)
        {
            systems.Add(GovernmentSystem.Federal);
            Seat("north", ConstitutionalRole.RegionalExecutive, Executive);
        }

        var start = new DateOnly(2100, 1, 1);
        var vote = start.AddDays(4);
        var commands = new List<ConstitutionalCommand>();
        SuccessionPolicy? succession = null;
        if (Crown)
        {
            systems.Add(GovernmentSystem.ConstitutionalMonarchy);
            Seat("crown", ConstitutionalRole.HeadOfState, Ceremony);
            Grant(judge, Succession);
            succession = new("crown", Ranked ? SuccessionOrder.Ranked : SuccessionOrder.UniqueEligible,
                [new("sim-elder", "sim-house", true, 1), new("sim-younger", "sim-house", true, 2)],
                ["sim-regent"], [new(Ceremony, "central")]);
            commands.Add(new("abdicate", start, ConstitutionalAction.Abdicate, "sim-crown"));
            commands.Add(new("claims", start.AddDays(1), ConstitutionalAction.Accession, $"sim-{judge}"));
            commands.Add(new("regency", start.AddDays(2), ConstitutionalAction.Regency, $"sim-{judge}") { Subject = "sim-regent" });
        }

        var charter = new ConstitutionalArrangement("charter-v1", systems, offices.Select(o => o.Id).ToArray(), [], [], offices)
        {
            Succession = succession,
            Election = new("cabinet", 4, FullQuorum ? 3 : 2, true,
                ["sim-ink", "sim-seal", "sim-paper"], ["sim-cabinet", "sim-winner"]),
            Coalition = new(Supermajority ? 7 : 6,
                [Party("sim-archive", ShiftSeat ? 3 : 4), Party("sim-renewal", 3), Party("sim-records", ShiftSeat ? 4 : 3)])
        };
        static ConstitutionalParty Party(string id, int seats) => new(id, seats, new Dictionary<string, string>());

        void Probe(string actor, ConstitutionalPower power, string scope = "central") =>
            commands.Add(new($"{actor}-{power}", vote, ConstitutionalAction.UsePower, $"sim-{actor}") { Grant = new(power, scope) });

        var ballots = new List<SyntheticBallot> { new("sim-ink", "sim-winner"), new("sim-seal", "sim-winner") };
        if (Seed == 0) ballots.Add(new("sim-paper", "sim-cabinet"));
        commands.Add(new("ballot", vote, ConstitutionalAction.Election, "sim-assembly") { Ballots = ballots });
        string[] partners = ["sim-archive", "sim-renewal"];
        commands.Add(new("agreement", vote, ConstitutionalAction.FormCoalition, "sim-assembly")
        {
            Agreement = new(partners, new Dictionary<string, string>(), partners)
        });
        Probe("north", Executive, "north");
        Probe("assembly", Legislate);
        Probe("senate", Legislate);
        Probe("court", Judge);
        Probe("appeals", Judge);
        Probe("winner", Executive);
        commands.Add(new("motion", vote.AddDays(1), ConstitutionalAction.Confidence, "sim-assembly") { Support = partners });

        return ConstitutionalRules.Replay(new(1, Crown ? "constitution-sandbox-crown-v1" : "constitution-sandbox-cabinet-v1",
            "Counterfactual", start, charter, holders, [], [], commands));
    }
}

/// <summary>Copy only the selection identity and coverage flag across the evidence boundary.</summary>
public sealed class ExperimentReference
{
    private ExperimentReference(string selection, string description) => (Selection, Description) = (selection, description);
    public string Selection { get; }
    public string Description { get; }

    public static ExperimentReference Capture(HistoricalCompilation snapshot, string publication)
    {
        if (snapshot.SchemaVersion != HistoricalCompilerInput.Version || snapshot.Coverage.ResourceLimit ||
            snapshot.CountryId.Length is < 2 or > 3 || !snapshot.CountryId.All(char.IsAsciiLetterUpper) ||
            !HistoricalQuery.TryParse(snapshot.At, out var query) || query.ToString() != snapshot.At ||
            publication.Length != 64 || !publication.All(char.IsAsciiHexDigitLower))
            throw new InvalidOperationException("Unsupported reference.");
        return new($"{snapshot.CountryId} · {query}", $"Reference only · compiler-v1 · {publication} · {snapshot.CountryId} · {query}\n" +
            $"PossiblePeriodGap={snapshot.Coverage.PossiblePeriodGap} · See original for sources and uncertainty.");
    }
}
