namespace World.GOV.Web.Services;

public static class PortalNavigation
{
    public sealed record Link(string Path, string Label, bool English = false)
    {
        public bool Available(PortalDataService data) => Path switch
        {
            "history/graph" => data.HasHistoricalGraph,
            "history/compiler" => data.HasHistoricalCompiler,
            "history/postmortems" => data.HasHistoricalPostmortems,
            "history/library" => data.HasLibrary,
            "registry" => data.HasTerritorialRegistry,
            "government/bugs" => data.HasFictionalRegister,
            "government/operations" => data.HasOperations,
            _ => true
        };
    }

    public sealed record Group(string? Label, params Link[] Links);
    public sealed record Section(string Id, string Label, string Landing, params Group[] Groups);
    public sealed record Location(Section Section, Group Group, Link Link, string? Detail);

    public static readonly Section[] Sections =
    [
        new("history", "History", "history",
            new("Historical records", new Link("incidents", "Incidents"), new("countries", "Countries"),
                new("registry", "Territorial Registry"), new("history", "Historical timeline"),
                new("start", "Start exploring")),
            new("Explore history", new Link("museum", "Historical Museum"), new("history/state", "Historical government"),
                new("history/graph", "Historical relationships"), new("history/compiler", "Historical compiler"),
                new("history/postmortems", "Historical postmortems"), new("history/library", "Civilizational Library"))),
        new("government", "Government", "government",
            new("Fictional government", new Link("government", "Government"), new("government/status", "Government status"),
                new("government/executive", "Executive office"), new("government/agencies", "Agencies")),
            new("Operations", new Link("government/operations", "Operations Center"), new("government/cases", "Cases"),
                new("government/activity", "Activity"), new("government/investigations", "Investigations"),
                new("government/deadlines", "Deadline registry"), new("government/bugs", "Government bug tracker")),
            new("Governance", new Link("government/constitutions", "Constitutional simulations"),
                new("government/sandbox", "Constitutional sandbox"), new("history/what-if", "World.GOV: What If?"),
                new("government/revolutions", "Revolutions"), new("government/patterns", "Administrative patterns")),
            new("Government services", new Link("government/citizen", "Citizen portal"),
                new("government/jobs", "Government jobs"), new("government/community", "Community expansion")),
            new("Economy and accountability", new Link("government/budgets", "Financial reporting"),
                new("government/reports", "Reports"), new("government/transparency", "Transparency")),
            new("Public affairs", new Link("government/press", "The Daily Bureaucrat"),
                new("government/gazette", "Government Gazette"), new("government/news", "Official news"))),
        new("community", "Community", "community",
            new Group("Community", new Link("community", "Community Hub"), new("studio", "Content Studio"))),
        new("developer", "Developer", "engineering",
            new Group(null, new Link("engineering", "Engineering"), new("standards", "Standards", true),
                new("build", "Build console", true))),
        new("laboratory", "Laboratory", "laboratory",
            new Group("Laboratory", new Link("laboratory", "Laboratory")))
    ];

    public static Location? Resolve(string relative)
    {
        var path = relative.Split('?', '#')[0].Trim('/').ToLowerInvariant();
        // Only classify detail paths. Never display arbitrary URL segments as labels.
        (string parent, string? detail) = path.Split('/') switch
        {
            ["country", _] => ("countries", "Country"),
            ["incident", _] => ("incidents", "Incident"),
            ["laboratory", _, _, _] => ("laboratory", "Recorded trial"),
            ["government", "agencies", _] => ("government/agencies", "Agency"),
            ["government", "cases", _] => ("government/cases", "Case details"),
            ["government", "reports", _] => ("government/reports", "Report details"),
            ["government", "documents", _] => ("government/transparency", "Document details"),
            ["government", "trace", _] => ("government/operations", "Case trace"),
            _ => (path, null)
        };
        foreach (var section in Sections)
            foreach (var group in section.Groups)
                foreach (var link in group.Links)
                    if (link.Path == parent) return new(section, group, link, detail);
        return null;
    }
}
