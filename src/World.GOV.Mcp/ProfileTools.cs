using World.GOV.Tooling;

namespace World.GOV.Mcp;

internal sealed partial class Workspace
{
    private ContentProfiles.Resolution? Profile => _draftCatalog?.Profile;

    private static string[] DraftKinds(ContentProfiles.Node pack) => pack.Owner switch
    {
        "DK" => ["incident", "source", "standard", "constitutional-period", "postmortem", "relationship"],
        "DE" => ["incident", "source", "standard", "constitutional-period", "postmortem"],
        _ => []
    };

    private ToolDefinition ProfileTool() => Define("get_content_profile",
        "Page through the verified process snapshot. Use owner as country in research_history coverage and tasks.",
        (args, token) =>
        {
            var profile = Profile!;
            var plan = profile.Plan;
            var packs = plan.Packs;
            var section = args.Text("section") ?? "packs";
            var page = section switch
            {
                "dependencies" => Page(packs.SelectMany(pack => pack.Dependencies.Select(edge =>
                {
                    var target = packs.SingleOrDefault(p => p.Id == edge.Id);
                    return new { packId = pack.Id, edge.Id, edge.Range, edge.Optional, version = target?.Version,
                        status = target is null ? "omitted" : "resolved" };
                })), args, row => row),
                "references" => Page(packs.SelectMany(pack => pack.Incidents.Select(id =>
                    new { packId = pack.Id, incidentId = id })), args, row => row),
                _ => Page(packs, args, pack => new
                {
                    packId = pack.Id, pack.Owner, pack.Version, packFingerprint = profile.Fingerprint(pack),
                    developmentOverride = pack.Id == profile.Manifest?.Id, draftKinds = DraftKinds(pack),
                    incidentReferences = pack.Incidents.Length, dependencies = pack.Dependencies.Length
                })
            };
            token.ThrowIfCancellationRequested();
            return new
            {
                schemaVersion = 1, plan.Profile, plan.Root, plan.Origin, plan.Engine, plan.Schema,
                profile.LockSha256, plan.DescriptorSha256, descriptorFormat = profile.Manifest?.Format,
                recordSchemas = profile.Manifest?.RecordSchemas, contentRevision = profile.Manifest?.Revision,
                compatible = true, releaseAuthorized = false, _draftCatalog!.BaseRevision, section, page,
                review = "Untrusted proposals only. Restart after any change. Independent human review required."
            };
        }, [new("section", "Defaults to packs.", Choices: ["packs", "dependencies", "references"])], paged: true);

    private void CheckBinding(DraftTarget target)
    {
        if (Profile is null && target.Binding is null) return;
        if (target.Binding is not { } binding || Profile is null || binding.BaseRevision != _draftCatalog!.BaseRevision)
            throw ChangedBase();
        var pack = Profile.Plan.Packs.SingleOrDefault(p => p.Id == binding.PackId);
        if (pack?.Owner is null || pack.Owner != binding.Owner || pack.Owner != target.Country)
            throw new ToolInputException("invalid_owner", "Select the exact owning pack and country from get_content_profile.");
        if (binding.PackFingerprint != Profile.Fingerprint(pack)) throw ChangedBase();
        if (!DraftKinds(pack).Contains(target.Kind))
            throw new ToolInputException("unsupported_kind", "This pack does not support that draft kind.");
    }

    private void CheckProfile(CancellationToken token)
    {
        if (Profile is not null && !_draftCatalog!.IsCurrent(token)) throw ChangedBase();
    }

    private static ToolInputException ChangedBase() => new("base_changed",
        "The profile or review base differs. Restart, inspect the current selection and restage affected proposals.");
}
