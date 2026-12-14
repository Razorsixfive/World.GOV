using System.Text.Json;
using System.Text.RegularExpressions;
using World.GOV.Tooling;

namespace World.GOV.Mcp;

internal sealed partial class Workspace
{
    private const string DraftCountry = "^[A-Z]{2,3}$";
    private static readonly ToolParameter DraftId = new("draftId", "Server-generated draft ID.", true, DraftStorage.IdPattern);
    private static readonly ToolParameter DraftVersion = new("version", "Exact version returned by the draft store.", true,
        Minimum: 1, Maximum: int.MaxValue);
    private static readonly ToolParameter DraftRecord = new("record", "Proposed content object, up to 8 KiB of JSON.", true, Shape: JsonValueKind.Object);
    private static readonly ToolParameter DraftBatch = new("drafts", "Select exact versions of 1–16 distinct drafts, up to 48 KiB total.",
        true, Shape: JsonValueKind.Array);
    private static readonly ToolParameter BaseRevision = new("baseRevision", "Optional authored baseRevision returned by a previous review.",
        Pattern: "^[0-9a-f]{64}$");
    private DraftCatalog? _draftCatalog;
    private DraftStorage Staging => _draftStorage ??
        throw new ToolInputException("staging_disabled", "Draft tools require explicit local launch configuration.");

    private IEnumerable<ToolDefinition> DescribeDraftTools()
    {
        yield return Stage("draft_relationship", "relationship", "one historical relationship", "^[A-Z]{2,3}-REL-[A-Z0-9-]+$", country: true);
        yield return Stage("draft_postmortem", "postmortem", "one historical report", "^[A-Z]{2,3}-PM-[A-Z0-9-]+$", country: true);
        if (Profile is null)
        {
            yield return Stage("draft_achievement", "achievement", "one historical achievement", "^ACH-[A-Z0-9-]+$");
            yield return Stage("draft_constructive_pattern", "constructive-pattern", "one constructive pattern", "^CDP-[A-Z0-9-]+$");
            yield return Stage("draft_translation", "translation", "one website translation as {value}", locale: true);
            yield return Stage("draft_administrative_pattern", "administrative-pattern", "a fictional administrative pattern v1 JSON object",
                "^[A-Z][A-Z0-9-]{1,79}$");
        }
        yield return Stage("draft_incident", "incident", "one combined v1 incident, independent v2 history or separate SAT/DEV interpretation", "^(?:[A-Z]{2,3}-[0-9]{4}-[0-9]{3,}|(?:SAT|DEV)-[A-Z]{2,3}-[A-Z0-9-]{1,60})$", country: true);
        yield return Stage("draft_standard", "standard", "a Markdown standard as {markdown}", "^GOV-[A-Za-z0-9-]+$", country: true);
        yield return Stage("draft_source", "source", "one source registry entry", "^SRC-[A-Z]{2,3}-[A-Za-z0-9-]+$", country: true);
        yield return Stage("draft_constitutional_period", "constitutional-period", "one historical period sidecar entry",
            "^[A-Z]{2,3}-HIST-[A-Z0-9]+(?:-[A-Z0-9]+)*$", country: true);
        yield return Define("get_draft", "Read the current unreviewed staged record, edit version and provenance.", (args, token) =>
        {
            var draft = Staging.Get(args.Text("draftId")!, token);
            return new { draft = draft.Summary, draft.Record };
        }, [DraftId]);
        yield return Define("list_drafts", "Page through unreviewed draft identities, edit versions and provenance.", (args, token) =>
        {
            var drafts = Staging.List(args.Offset, args.Limit + 1, token);
            return new
            {
                items = drafts.Take(args.Limit).Select(draft => draft.Summary).ToArray(),
                offset = args.Offset, limit = args.Limit, nextOffset = drafts.Length > args.Limit ? (int?)(args.Offset + args.Limit) : null
            };
        }, paged: true);
        yield return Define("update_draft", "Replace a staged payload and increment its version. The identity and intent stay fixed.", (args, token) =>
        {
            CheckProfile(token);
            return Staging.Update(Version(args), args.Value("record"), CheckBinding, token).Summary;
        }, [DraftId, DraftVersion, DraftRecord], writes: true, destructive: true);
        yield return Define("discard_draft", "Delete the selected version of one staged draft.", (args, token) =>
        {
            var version = Version(args);
            Staging.Discard(version, token);
            return new { version.DraftId, version.Version, status = "discarded" };
        }, [DraftId, DraftVersion], writes: true, destructive: true);
        yield return Define("validate_draft_batch", "Run shared automated checks against the authored catalog and these exact staged versions. Reads only.",
            (args, token) => Review(args, token, preview: false), [DraftBatch, BaseRevision], paged: true);
        yield return Define("preview_draft_batch", "Dry-run a maintainer review summary with proposed changes or paged findings. Reads only.",
            (args, token) => Review(args, token, preview: true), [DraftBatch, BaseRevision,
                new("section", "Page through changes (default) or findings.", Choices: ["changes", "findings"])], paged: true);
    }

    private ToolDefinition Stage(string name, string kind, string description, string? pattern = null, bool country = false, bool locale = false)
    {
        var parameters = new List<ToolParameter>
        {
            new("recordId", locale ? "Exact English source string." : "Stable record ID.", true, Pattern: pattern, MaxLength: locale ? 320 : 128),
            new("intent", "Propose adding a record (default) or explicitly replacing a reviewed record.", Choices: ["add", "replace"]),
            DraftRecord
        };
        if (country) parameters.Add(new("country", "Exact owning country ID.", true, Pattern: DraftCountry));
        if (locale) parameters.Add(new("locale", "Existing website locale.", true, Pattern: LocaleId));
        if (Profile is not null)
        {
            parameters.Add(new("packId", "Exact owner pack ID from get_content_profile.", true, MaxLength: 64));
            parameters.Add(BaseRevision with { Required = true, Description = "Exact get_content_profile review base." });
            parameters.Add(BaseRevision with { Required = true, Name = "packFingerprint", Description = "Exact selected pack fingerprint." });
        }
        return Define(name, $"Stage {description} in local draft storage. Validation and human review follow.", (args, token) =>
        {
            var target = new DraftTarget(kind, args.Text("recordId")!, args.Text("country"), args.Text("locale"), args.Text("intent") ?? "add");
            if (Profile is not null)
            {
                target = target with { Binding = new(args.Text("packId")!, target.Country!, args.Text("packFingerprint")!, args.Text("baseRevision")!) };
                CheckBinding(target);
                CheckProfile(token);
            }
            return Staging.Create(target, args.Value("record"), token).Summary;
        }, [.. parameters], writes: true);
    }

    private object Review(ToolArguments args, CancellationToken token, bool preview)
    {
        var drafts = Staging.Batch(ReadVersions(args.Value("drafts")), token);
        var catalog = _draftCatalog ??= new DraftCatalog(_root, token);
        foreach (var draft in drafts) CheckBinding(draft.Target);
        if (args.Text("baseRevision") is { } expected && expected != catalog.BaseRevision)
            throw new ToolInputException("base_changed", "The selected base revision differs. Revalidate the exact draft versions against the current authored inputs.");
        var result = catalog.Evaluate(drafts.Select(draft => new DraftContent(draft.DraftId, draft.Version, draft.Target, draft.Record)).ToArray(), token);
        if (!catalog.IsCurrent(token))
            throw new ToolInputException("base_changed", "Authored inputs changed. Restart the server and revalidate the selected draft versions.");

        var errors = result.Findings.Count(row => row.Severity == "ERROR");
        var section = preview ? args.Text("section") ?? "changes" : "findings";
        var page = section == "changes"
            ? Page(result.Changes, args, change => change with
            {
                Title = change.Title is null ? null : Excerpt(change.Title, 120),
                AuthoredPath = change.AuthoredPath is null ? null : Excerpt(change.AuthoredPath, 180),
                AddedReferences = change.AddedReferences.Select(reference => Excerpt(reference, 90)).ToArray(),
                RemovedReferences = change.RemovedReferences.Select(reference => Excerpt(reference, 90)).ToArray()
            })
            : Page(result.Findings, args, row => new
            {
                row.Severity, row.Code, row.RecordId, path = row.FilePath is null ? null : Excerpt(row.FilePath, 180),
                field = row.Field is null ? null : Excerpt(row.Field, 120), check = Check(row), message = Excerpt(row.Message, 260)
            });
        return new
        {
            result.BaseRevision,
            status = "unreviewed",
            valid = errors == 0,
            errors,
            warnings = result.Findings.Count - errors,
            draftCount = drafts.Length,
            versions = drafts.Select(draft => new { draft.DraftId, draft.Version }).ToArray(),
            historicalSourceVerification = "requiresHumanReview",
            maintainerApproval = "requiresHumanReview",
            contributionGuide = "CONTRIBUTING.md",
            section,
            page
        };
    }

    private static DraftVersion Version(ToolArguments args) => new(args.Text("draftId")!, args.Number("version", 0));

    private static DraftVersion[] ReadVersions(JsonElement selected)
    {
        if (selected.GetArrayLength() is < 1 or > DraftStorage.MaxBatchRecords)
            throw new ToolInputException("batch_limit", "Select from 1 to 16 distinct draft versions.");
        var drafts = new List<DraftVersion>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in selected.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object || item.EnumerateObject().Count() != 2 ||
                !item.TryGetProperty("draftId", out var id) || id.ValueKind != JsonValueKind.String ||
                id.GetString() is not { Length: 36 } value || !Regex.IsMatch(value, DraftStorage.IdPattern, RegexOptions.CultureInvariant) ||
                !item.TryGetProperty("version", out var version) || version.ValueKind != JsonValueKind.Number ||
                !version.TryGetInt32(out var number) || number < 1 || !seen.Add(value))
                throw new ToolInputException("invalid_argument", "Pass a distinct server-generated draftId and a positive version in each batch entry.");
            drafts.Add(new(value, number));
        }
        return [.. drafts];
    }
}
