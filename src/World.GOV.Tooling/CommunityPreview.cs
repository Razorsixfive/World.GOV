using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Core;

namespace World.GOV.Tooling;

public static class CommunityPreview
{
    public static string Read(string path)
    {
        path = Path.GetFullPath(path);
        var scope = new CatalogReadScope(Path.GetDirectoryName(path)!);
        scope.RequirePrivateFile(path);
        return scope.ReadText(path);
    }

    public static WebsiteLocale ValidateLocale(string root, string text)
    {
        var scope = new CatalogReadScope(root);
        var schema = new ContentSchema(Path.Combine(scope.Root, "schemas", "website-locale-v1.schema.json"), scope: scope);
        var draft = schema.ReadJson<WebsiteLocale>(text, CountryDraft.Options);
        var english = ContentCatalog.Load(scope).WebsiteLocales.Single(l => l.Locale == WebsiteTranslations.EnglishLocale);
        var error = WebsiteTranslations.Validate([english, draft]).FirstOrDefault(i => i.Severity == "ERROR");
        if (error != null) throw new InvalidDataException(error.Message);
        return draft;
    }

    public static RecordTranslation ValidateRecord(ContentCatalog catalog, string publicationId, string text)
    {
        var proposal = JsonSerializer.Deserialize<RecordTranslation>(text, CountryDraft.Options);
        if (proposal?.Valid() != true || proposal.PublicationId != publicationId)
            throw new InvalidDataException("Invalid translation or mismatched publication ID.");
        var country = proposal.Country;
        var id = proposal.Id;
        var source = proposal.Kind switch
        {
            "country" when country == id => catalog.FindCountry(id)?.DisplayName,
            "incident" when catalog.FindById(id) is { } incident && catalog.IncidentManifestOwner(incident) == country => incident.Title,
            "standard" => catalog.Standards.SingleOrDefault(s => s.Country == country && s.Id == id)?.Title,
            "postmortem" => catalog.PostmortemDatasets.Where(d => d.CountryId == country)
                .SelectMany(d => d.Reports).SingleOrDefault(r => r.Id == id)?.Title,
            _ => null
        };
        if (source != proposal.Source) throw new InvalidDataException("Record missing or source wording changed.");
        return proposal;
    }

    public static ContentCatalog Discover(string root, IEnumerable<string> paths) =>
        ValidatePackages(root, paths.SelectMany(Inputs));

    private static IEnumerable<string> Inputs(string path)
    {
        if (!Directory.Exists(path))
        {
            yield return Read(path);
            yield break;
        }
        var scope = new CatalogReadScope(path);
        var entries = Directory.EnumerateFileSystemEntries(scope.Root).Take(17).ToArray();
        if (entries.Length is 0 or > 16)
            throw new InvalidDataException("A private draft directory must contain one to sixteen country packages.");
        foreach (var file in entries.Order(StringComparer.Ordinal))
        {
            if (!file.EndsWith(".country.json", StringComparison.Ordinal))
                throw new InvalidDataException("Only .country.json files are accepted in a private draft directory.");
            scope.RequirePrivateFile(file);
            yield return scope.ReadText(file);
        }
    }

    public static ContentCatalog ValidatePackages(string root, IEnumerable<string> documents, CancellationToken token = default)
    {
        var packages = new SortedDictionary<string,CountryDraft>(StringComparer.Ordinal);
        var files = new Dictionary<string,string>(StringComparer.Ordinal);
        var baseline = ContentCatalog.Load(new CatalogReadScope(root, token));
        var ids = baseline.Countries.Select(c => c.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var slugs = baseline.Countries.Select(c => c.Slug).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var owners = new HashSet<string>(StringComparer.Ordinal);
        var scope = new CatalogReadScope(root);
        foreach (var document in documents)
        {
            if (packages.Count >= 16) throw new InvalidDataException("At most sixteen packages per preview.");
            token.ThrowIfCancellationRequested();
            if (Encoding.UTF8.GetByteCount(document) > 1048576) throw new InvalidDataException("Draft exceeds 1 MiB.");
            var draft = CountryDraft.Parse(document);
            draft.Check();
            if (!packages.TryAdd(draft.Package, draft) || !owners.Add(draft.Id) ||
                !draft.Extension && (!ids.Add(draft.Id) || !slugs.Add(draft.Slug)))
                throw new InvalidDataException("Conflicting package or country ownership.");
            var directory = Path.Combine(baseline.RepositoryRoot, "countries", draft.Slug);
            var manifestPath = Path.Combine(directory, "country.json");
            var manifest = JsonNode.Parse(draft.Manifest())!;
            if (draft.Extension)
            {
                if (baseline.FindCountry(draft.Id)?.Slug != draft.Slug)
                    throw new InvalidDataException("Expected the existing country ID and directory.");
                manifest = JsonNode.Parse(scope.ReadText(manifestPath))!;
            }
            foreach (var (name, value) in draft.Files)
            {
                var full = Path.GetFullPath(name, directory);
                if (name.EndsWith(".md", StringComparison.Ordinal) &&
                    ContentCatalog.ParseStandard(draft.Id, name, value)?.Id != Path.GetFileNameWithoutExtension(name))
                    throw new InvalidDataException("Standard heading must match its file name.");
                if (draft.Extension && name == "sources.json")
                {
                    var extra = JsonNode.Parse(value)!;
                    if (extra.AsObject().Count != 2 || extra["schemaVersion"]?.ToJsonString() != "1")
                        throw new InvalidDataException("Expected a v1 source registry.");
                    var original = JsonNode.Parse(scope.ReadText(full))!;
                    foreach (var row in extra["sources"]!.AsArray()) original["sources"]!.AsArray().Add(row!.DeepClone());
                    files.Add(full, original.ToJsonString());
                    continue;
                }
                if (draft.Extension)
                {
                    if (scope.FileExists(full)) throw new InvalidDataException("Cannot replace an existing record.");
                    manifest[name.StartsWith("incidents/", StringComparison.Ordinal) ? "incidentFiles" : "standardFiles"]!.AsArray().Add(name);
                }
                files.Add(full, value);
            }
            files.Add(manifestPath, manifest.ToJsonString());
        }
        if (packages.Count == 0) throw new InvalidDataException("Supply at least one country package.");
        var resolved = ContentProfiles.ResolveDrafts(packages.Values);
        var catalog = ContentCatalog.Load(new CatalogReadScope(root, token)
        {
            DraftCountries = packages.Values.Where(p => !p.Extension).Select(p => p.Slug).ToArray(), SelectedFiles = files
        });
        var error = ContentValidator.Validate(catalog, cancellationToken: token).Concat(ContentValidator.ValidateGeography(catalog))
            .FirstOrDefault(i => i.Severity == "ERROR");
        if (error != null) throw new InvalidDataException($"{error.Code} {error.Message}");
        catalog.Profile = "development";
        catalog.SelectedPacks = resolved.Select(p => p.Id + "@" + p.Version).Order(StringComparer.Ordinal).ToArray();
        catalog.SelectionDigest = Convert.ToHexStringLower(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(packages, CountryDraft.Options)));
        return catalog;
    }
}
