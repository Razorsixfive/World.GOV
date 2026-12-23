using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using World.GOV.Core;

namespace World.GOV.Tooling;

/// <summary>One pinned editorial replacement. The trusted manifest fixes the entire file inventory.</summary>
internal static class EditorialSelection
{
    private const string Prefix = "countries/germany/";
    private static readonly UTF8Encoding Utf8 = new(false, true);

    internal static CatalogReadScope Open(string engineRoot, string contentRoot, string digest, CancellationToken token,
        Dictionary<string, byte[]>? snapshot = null, bool installed = false, CatalogReadSnapshot? reads = null, Action<string>? selectedVersion = null)
    {
        var engine = new CatalogReadScope(engineRoot, token);
        var source = new CatalogReadScope(contentRoot, token);
        if (Contains(engine.Root, source.Root) || Contains(source.Root, engine.Root))
            throw new InvalidDataException("Engine and editorial roots must be disjoint.");
        if (digest.Length != 64 || !digest.All(char.IsAsciiHexDigit))
            throw new InvalidDataException("Expected a SHA-256 content pin.");

        var directory = Path.GetFullPath(Prefix.TrimEnd('/'), engine.Root);
        using var reference = JsonDocument.Parse(engine.ReadText(Path.Combine(directory, "country.json")));
        var manifest = reference.RootElement;
        if (manifest.GetProperty("id").GetString() != "DE" || manifest.GetProperty("slug").GetString() != "germany" ||
            manifest.TryGetProperty("extensionAssembly", out var assembly) && assembly.ValueKind != JsonValueKind.Null)
            throw new InvalidDataException("The selected reference must be data-only Germany.");

        var expected = new HashSet<string>(StringComparer.Ordinal)
        {
            "VERSION", Prefix + "country.json", Prefix + "sources.json", Prefix + "history.json", Prefix + "postmortems.json"
        };
        foreach (var field in new[] { "incidentFiles", "standardFiles" })
            foreach (var entry in manifest.GetProperty(field).EnumerateArray())
                if (!expected.Add(Prefix + entry.GetString()))
                    throw new InvalidDataException("Duplicate reference path.");

        var files = new Dictionary<string, string>(StringComparer.Ordinal);
        var rows = new List<string>();
        var objects = 0;
        var elements = 0;
        var entries = 0;
        long total = 0;
        var additions = new List<string>();
        string? selected = null;
        Visit("");
        if (expected.Count != 0) throw new InvalidDataException($"Missing editorial file: {expected.Order().First()}");
        var hash = SHA256.HashData(Utf8.GetBytes(string.Concat(rows.Order(StringComparer.Ordinal))));
        if (!Convert.ToHexString(hash).Equals(digest, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Editorial bytes differ from the selected review pin.");

        var danishSources = 0;
        var combined = ReviewedPack.IsCombinedEditorialVersion(selected);
        if (additions.Count > 0)
        {
            if (!combined || additions.Count < 34) throw new InvalidDataException("Unexpected editorial extension version.");
            // Preserve the original German overlay and all engine-owned DK inputs,
            // including the executable registration. Only append pinned records.
            // Validate the mirror against the engine, but only the selected DE bytes
            // contribute to the overlay. Counting both copies changes historical locks.
            foreach (var (path, text) in files)
                if (Contains(directory, path) && !additions.Contains(Path.GetRelativePath(engine.Root, path).Replace('\\', '/')) &&
                    text.ReplaceLineEndings("\n") != engine.ReadText(path).ReplaceLineEndings("\n"))
                    throw new InvalidDataException($"Changed bundled German record: {path}");
            var baseline = new CatalogReadScope(engineRoot, token) { Snapshot = reads };
            foreach (var (slug, id) in new[] { ("denmark", "DK"), ("germany", "DE") })
            {
                var prefix = $"countries/{slug}/";
                string PathAt(string relative) => Path.GetFullPath(prefix + relative, engine.Root);
                JsonNode Original(string relative) => JsonNode.Parse(files.TryGetValue(PathAt(relative), out var text)
                    ? text : baseline.ReadText(PathAt(relative)))!;
                var country = Original("country.json");
                foreach (var (kind, field) in new[] { ("incidents", "incidentFiles"), ("standards", "standardFiles") })
                {
                    var paths = country[field]!.AsArray();
                    var names = paths.Select(p => p!.GetValue<string>()).ToHashSet(StringComparer.OrdinalIgnoreCase);
                    var added = additions.Where(n => n.StartsWith(prefix + kind + "/", StringComparison.Ordinal)).ToArray();
                    if (added.Length < (kind == "incidents" ? 10 : 5))
                        throw new InvalidDataException("Incomplete country extension.");
                    foreach (var name in added.Order(StringComparer.Ordinal))
                    {
                        var relative = name[prefix.Length..];
                        var stem = Path.GetFileNameWithoutExtension(relative);
                        var content = files[PathAt(relative)];
                        if (!names.Add(relative) || (kind == "incidents"
                            ? !stem.StartsWith(id + "-", StringComparison.Ordinal) || JsonNode.Parse(content)?["id"]?.ToString() != stem
                            : !stem.StartsWith("GOV-" + id + "-", StringComparison.Ordinal) ||
                              ContentCatalog.ParseStandard(id, name, content)?.Id != stem))
                            throw new InvalidDataException("Conflicting or misnamed editorial addition.");
                        paths.Add(relative);
                    }
                }
                files[PathAt("country.json")] = country.ToJsonString();
                foreach (var (name, field) in new[] { ("sources", "sources"), ("postmortems", "reports") })
                {
                    if (!files.Remove(PathAt(name + "-add.json"), out var extra))
                        throw new InvalidDataException("Missing editorial additions.");
                    var original = Original(name + ".json");
                    if (JsonNode.Parse(extra) is not JsonArray { Count: > 0 } rowsToAdd)
                        throw new InvalidDataException("Expected a nonempty editorial array.");
                    if (id == "DK" && field == "sources") danishSources = rowsToAdd.Count;
                    foreach (var item in rowsToAdd) original[field]!.AsArray().Add(item?.DeepClone());
                    files[PathAt(name + ".json")] = original.ToJsonString();
                }
            }
        }
        else if (combined) throw new InvalidDataException("Missing editorial extensions.");
        return new CatalogReadScope(engine.Root, token) { Snapshot = reads, SelectedDirectory = directory, SelectedFiles = files, AddedDanishSources = danishSources };

        void Visit(string parent)
        {
            var folder = Path.GetFullPath(parent.Length == 0 ? "." : parent, source.Root);
            if (!source.DirectoryExists(folder)) throw new InvalidDataException("Missing editorial directory.");
            foreach (var path in Directory.EnumerateFileSystemEntries(folder))
            {
                token.ThrowIfCancellationRequested();
                if (++entries > 128) throw new InvalidDataException("Too many editorial entries.");
                var name = parent + Path.GetFileName(path);
                if (source.DirectoryExists(path))
                {
                    if (!installed && name is ".git" or ".github") continue; // Checkout metadata is never part of a pack.
                    if (name is not ("countries" or "countries/germany" or "countries/germany/incidents" or "countries/germany/standards" or
                        "countries/denmark" or "countries/denmark/incidents" or "countries/denmark/standards"))
                        throw new InvalidDataException($"Unexpected editorial directory: {name}");
                    Visit(name + "/");
                    continue;
                }
                if (!source.FileExists(path)) throw new InvalidDataException("Missing editorial input.");
                var guidance = name is "README.md" or "LICENSE" or "CONTRIBUTING.md" or "AGENTS.md" or "SECURITY.md" or ".gitignore" or ".gitattributes";
                if (guidance && snapshot is null) continue;
                if (!guidance && !expected.Remove(name))
                {
                    if (!Regex.IsMatch(name, @"\Acountries/(?:denmark|germany)/(?:(?:sources|postmortems)-add\.json|incidents/(?:DK|DE)-[0-9]{4}-[0-9]{3}\.json|standards/GOV-(?:DK|DE)-[0-9]{3}\.md)\z"))
                        throw new InvalidDataException($"Unexpected editorial file: {name}");
                    additions.Add(name);
                }
                RequireSingleFile(path);
                if (new FileInfo(path).Length > 256 * 1024)
                    throw new InvalidDataException("Editorial file exceeds 256 KiB.");
                var bytes = source.ReadBytes(path);
                total += bytes.Length;
                if (bytes.Length == 0 || bytes.Length > 256 * 1024 || total > 2 * 1024 * 1024)
                    throw new InvalidDataException("Editorial input outside byte limits.");
                snapshot?.Add(name, bytes);
                if (guidance) continue;
                rows.Add($"{name} {Convert.ToHexStringLower(SHA256.HashData(bytes))}\n");
                var text = Utf8.GetString(bytes);
                if (name == "VERSION")
                {
                    if (!Version.TryParse(text.Trim(), out var version) || version.Build < 0 || version.Revision >= 0 ||
                        version.ToString() != text.Trim())
                        throw new InvalidDataException("Expected a three-part editorial version.");
                    selected = version.ToString();
                    selectedVersion?.Invoke(selected);
                    continue;
                }
                if (name.EndsWith(".json", StringComparison.Ordinal))
                {
                    using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 32, AllowDuplicateProperties = false });
                    Count(document.RootElement);
                    if (additions.Contains(name) && name.Contains("/incidents/", StringComparison.Ordinal) &&
                        (!document.RootElement.TryGetProperty("schemaVersion", out var schema) || schema.GetInt32() != 2))
                        throw new InvalidDataException("Additions require independent incidents.");
                    if (name == Prefix + "country.json" && !JsonElement.DeepEquals(document.RootElement, manifest))
                        throw new InvalidDataException("External DE must preserve the engine reference manifest.");
                }
                files.Add(Path.GetFullPath(name, engine.Root), text);
            }
        }

        void Count(JsonElement value)
        {
            if (++elements > 10000) throw new InvalidDataException("Too many editorial JSON values.");
            if (value.ValueKind == JsonValueKind.Array)
                foreach (var child in value.EnumerateArray()) Count(child);
            if (value.ValueKind != JsonValueKind.Object) return;
            if (++objects > 1000) throw new InvalidDataException("Too many editorial objects.");
            foreach (var property in value.EnumerateObject()) Count(property.Value);
        }
    }

    internal static bool Contains(string root, string path) =>
        path.Equals(root, StringComparison.OrdinalIgnoreCase) ||
        path.StartsWith(Path.EndsInDirectorySeparator(root) ? root : root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);

    // Reparse points are already denied by CatalogReadScope. Hard links have ordinary attributes.
    internal static void RequireSingleFile(string path)
    {
        if (OperatingSystem.IsWindows())
        {
            using var handle = File.OpenHandle(path);
            if (GetFileInformationByHandle(handle, out var info) && info.Links == 1) return;
        }
        else if (OperatingSystem.IsLinux() && statx(-100, path, 0x100, 5, out var stat) == 0 &&
            (stat.Mask & 5) == 5 && stat.Links == 1 && (stat.Mode & 0xf000) == 0x8000) return;
        throw new InvalidDataException("Editorial input requires a regular file with one link on Windows or Linux.");
    }

    [StructLayout(LayoutKind.Explicit, Size = 52)]
    private struct FileInfoWindows { [FieldOffset(40)] public uint Links; }

    [StructLayout(LayoutKind.Explicit, Size = 256)]
    private struct FileInfoLinux
    {
        [FieldOffset(0)] public uint Mask;
        [FieldOffset(16)] public uint Links;
        [FieldOffset(28)] public ushort Mode;
    }

    [DllImport("kernel32.dll")]
    private static extern bool GetFileInformationByHandle(Microsoft.Win32.SafeHandles.SafeFileHandle handle, out FileInfoWindows info);

    [DllImport("libc")]
    private static extern int statx(int directory, string path, int flags, uint mask, out FileInfoLinux stat);
}
