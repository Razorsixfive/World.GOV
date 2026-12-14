using ModelContextProtocol.Protocol;
using World.GOV.Tooling;

namespace World.GOV.Mcp;

internal static class WorkspaceResources
{
    private sealed record Entry(string Name, string Uri, string Path, string MediaType)
    {
        public Resource Describe() => new() { Uri = Uri, Name = Name, MimeType = MediaType };
    }

    private static Entry Schema(string name, string file) =>
        new(name, $"worldgov://schema/{name}", $"schemas/{file}.schema.json", "application/schema+json");

    private static Entry Guide(string name, string file) =>
        new(name, $"worldgov://guide/{name}", file, "text/markdown");

    private static readonly Entry[] Entries =
    [
        Schema("historical-relationships", "historical-relationships-v1"),
        Schema("historical-postmortems", "historical-postmortems-v1"),
        Schema("civilizational-library", "civilizational-library-v1"),
        Guide("research", "docs/historical-research.md"),
        Schema("country", "country-v1"),
        Schema("incident", "incident-v1"),
        Schema("incident-v2", "incident-v2"),
        Schema("source-registry", "source-registry-v1"),
        Schema("historical-periods", "historical-periods-v1"),
        Schema("website-locale", "website-locale-v1"),
        Schema("administrative-pattern", "administrative-pattern-v1"),
        Guide("editorial", "docs/editorial-policy.md"),
        Guide("contributing", "CONTRIBUTING.md"),
        Guide("country-module", "docs/contributing/country-module.md"),
        Guide("translations", "docs/contributing/translations.md"),
        Guide("administrative-pattern", "docs/contributing/administrative-pattern.md")
    ];

    public static Resource[] List(CatalogReadScope scope) => Entries
        .Where(entry => scope.FileExists(Path.Combine(scope.Root, entry.Path)))
        .Select(entry => entry.Describe()).ToArray();

    public static ReadResourceResult Read(CatalogReadScope scope, string? uri)
    {
        var entry = Entries.FirstOrDefault(entry => entry.Uri == uri);
        if (entry is null || !scope.FileExists(Path.Combine(scope.Root, entry.Path)))
            throw new CatalogReadException("The resource is unavailable.");
        var text = scope.ReadText(Path.Combine(scope.Root, entry.Path));
        if (System.Text.Encoding.UTF8.GetByteCount(text) > Workspace.MaxResultBytes)
            throw new CatalogReadException("The resource exceeds the response budget.");
        return new ReadResourceResult
        {
            Contents = [new TextResourceContents { Uri = entry.Uri, MimeType = entry.MediaType, Text = text }]
        };
    }
}
