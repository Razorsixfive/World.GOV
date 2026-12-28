namespace World.GOV.Core.Government;

/// <summary>Closed fictional service examples. No state import, publication consent or visitor decisions.</summary>
public static class ServiceTrials
{
    public static IReadOnlyList<AgencyManifest> Ministries =>
    [
        new() { Id = "MAS", Name = "Ministry of Administrative Simplification", Emblem = "registry",
            Motto = "One form to abolish them all.", Mandate = "Remove duplicate forms while preserving required checks.", Policies = ["DK:GOV-002"] },
        new() { Id = "MPTS", Name = "Ministry of Permanent Temporary Solutions", Emblem = "clock",
            Motto = "Temporary since the first deployment.", Mandate = "Restore safe access until repair and review each expiry.", Policies = ["DK:GOV-009"] },
        new() { Id = "MDT", Name = "Ministry of Digital Transformation", Emblem = "broadcast",
            Motto = "Please print your digital confirmation.", Mandate = "Reuse existing channels and check whether applicants finish.", Policies = ["DK:GOV-001"] }
    ];

    public static IReadOnlyList<string> Inputs =>
        ["simplify", "safeguard", "confirm", "backlog", "repair", "renew", "unsafe", "online", "duplicate", "retention"];

    public sealed record Step(string Office, string Operation, string Actual, string Official, Measures Result);
    public sealed record Measures(int Forms = 3, int Steps = 4, int Confirmations = 0, int Visits = 1,
        int DuplicateEntries = 0, bool Online = false, bool Completed = false, bool Temporary = false,
        int MaintenanceDays = 0, bool Repaired = false, int Renewals = 0, int? ReviewDay = null,
        bool Proposed = false, int Backlog = 0);

    public static IReadOnlyList<Step> Evaluate(string input)
    {
        if (!Inputs.Contains(input)) throw new ArgumentException("Unknown service-v1 input.");
        var result = new List<Step>();
        var facts = new Measures(Backlog: input == "backlog" ? 6 : 0);
        void Record(string owner, string operation, string actual, string official, Measures after)
        {
            facts = after;
            result.Add(new(owner, operation, actual, official, facts));
        }

        if (input is "repair" or "renew" or "unsafe")
        {
            Record("BPA", "access.inspect", "The permit counter is closed.", "An outage has been acknowledged.", facts);
            if (input == "unsafe")
            {
                Record("MPTS", "access.refuse", "The bypass skips identity checks. Access remains closed.",
                    "The shortcut has been shortened to zero.", facts);
                return result;
            }
            Record("MPTS", "access.open", "A staffed desk restores temporary access. Repair is outstanding.",
                "The temporary desk has received a permanent sign.", facts with { Temporary = true, ReviewDay = 3 });
            Record("BPA", "access.test", input == "repair" ? "The repaired counter passed a service test." : "The counter still fails its service test.",
                "The desk needs one staff day.", facts with { Repaired = input == "repair", MaintenanceDays = 1 });
            if (facts.Repaired)
            {
                Record("MPTS", "access.retire", "Repair cancels the renewal. The temporary desk closes.",
                    "The sign is available for reassignment.", facts with { Temporary = false, ReviewDay = null });
            }
            else
            {
                Record("MPTS", "access.renew", "The test failed. Renew once for one day.",
                    "Permanence is deferred until tomorrow.", facts with { Renewals = 1, ReviewDay = 4 });
                Record("MPTS", "access.expire", "The renewal expired without repair. Access is closed.",
                    "No further renewal is authorized.", facts with { MaintenanceDays = 2, Temporary = false, ReviewDay = null });
            }
            return result;
        }

        if (input is "simplify" or "safeguard" or "confirm" or "backlog")
        {
            Record("BPA", "forms.inspect", "Three forms require four steps.", "The forms are ready for a reduction in force.", facts);
            if (input == "safeguard")
            {
                Record("MAS", "forms.refuse", "No duplicate found. Removing the signature would defeat a safeguard.",
                    "All forms survive the review.", facts);
                Record("BPA", "forms.protect", "The signature remains mandatory.", "Exemption refused.", facts);
                return result;
            }
            Record("MAS", "forms.remove", "Two duplicate forms retired. Two steps remain.",
                "The remaining form has been promoted.", facts with { Forms = facts.Forms - 2, Steps = facts.Steps - 2 });
            if (input == "simplify")
            {
                Record("BPA", "forms.check", "The shorter process retains the signature check.", "No replacement forms required.", facts);
                return result;
            }
            Record("MDT", "channel.inspect", "Three manual confirmations raise the total to five steps.",
                "The forms have been abolished in triplicate.", facts with { Steps = facts.Steps + 3, Confirmations = 3, DuplicateEntries = 2 });
            if (facts.Backlog == 0 && facts.Confirmations > 1)
            {
                Record("MSC", "identity.propose", "Three confirmations support a proposal for shared identity.",
                    "While we're at it.", facts with { Proposed = true });
                Record("BPA", "identity.decline", "No allocation for shared identity. The five steps remain.",
                    "Expansion declined.", facts with { Proposed = false });
                return result;
            }
            Record("MDT", "channel.reuse", "Six waiting applications. Reuse the existing identity check.",
                "One identity will suffice.", facts with { Steps = facts.Steps - facts.Confirmations, Confirmations = 0, DuplicateEntries = 0, Online = true });
        }
        else
        {
            Record("BPA", "channel.audit", "The applicant needs a permit receipt.", "A channel review is due.",
                facts with { Online = input == "duplicate" });
            if (facts.Online)
            {
                Record("MDT", "channel.decline", "An online service already exists. Keep the staffed desk.",
                    "A second portal has been spared.", facts);
                return result;
            }
            Record("MDT", "channel.launch", "Online intake opens. Completion is unverified.",
                "The launch was completed.", facts with { Online = true, DuplicateEntries = input == "retention" ? 1 : 0 });
            if (facts.DuplicateEntries > 0)
            {
                Record("DPA", "channel.minimize", "A second identity copy is unnecessary. Retention refused.",
                    "One copy is already quite enough.", facts);
                Record("MDT", "channel.fallback", "The upload is suspended. One counter visit is still required.",
                    "Please print your digital confirmation.", facts with { Online = false, DuplicateEntries = 0 });
                return result;
            }
        }
        Record("BPA", "channel.verify", "A matching receipt confirms completion without a visit.",
            "The applicant may stop applying.", facts with { Completed = true, Visits = 0 });
        return result;
    }
}
