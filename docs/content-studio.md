# Content Studio

Open **Community → Content Studio** at `/studio` or follow the link beside an incident. The site language selector switches the guidance between English and Danish. A proposal remains local until you choose to share it.

## Country Creator

In a current local portal open **Country Creator**. Supply an unused two or three letter uppercase ID, a lowercase directory slug, English and native names, languages and coverage. Use the ISO code where applicable. Name a package such as `history.xx`, supply its version, owner, evidence origin and license, and list dependencies one per line as `history.other@1.0.0`. Keep XX for isolated examples. Never test with real participant information.

Register the source first. Quote the original title and give the supporting passage. Add the source to the draft, then create an incident using that source. The short form records year precision. Edit the resulting JSON for more precise dates using the [incident schema](../schemas/incident-v2.schema.json). Use **Translate an incident title** to put a title inside its record. For a standard, enter `standards/GOV-XX-001.md`, add the file and complete its first heading and fictional text. A new country may also include [periods](../schemas/historical-periods-v1.schema.json), [relationships](../schemas/historical-relationships-v1.schema.json) and [postmortems](../schemas/historical-postmortems-v1.schema.json) as history.json, relationships.json and postmortems.json. The file editor expects complete JSON documents.

For a bundled country tick the extension option, supply its exact ID and slug, and add only new sources, incidents and standards. Existing records stay in the reference catalog. For a claim correction or a proposed relationship to published records, use the individual proposal forms below.

Finish each record before saving. Save locally keeps one country draft and one website translation draft separately. Unfinished record form fields are outside the saved package. Download the completed review file. Import the same format to continue editing. The format 1 envelope contains country metadata and a sorted map of relative file names to text. The trusted reader creates a v1 manifest in memory and never installs a module.

## Translation Studio

Select a target catalog or start with a new language code, native and English names and reading direction. Search for the English key. An optional source language assists comparison. Preserve numbered slots, including repeated slots. Empty entries fall back to English. Review obsolete keys before deleting them. A restored local draft warns when the publication changes. An imported file has no trusted source revision. Compare existing catalog entries before submitting any replacement. A complete count says nothing about linguistic review.

Website catalogs use the [locale contract](../schemas/website-locale-v1.schema.json). Use the supported BCP 47 subset, for example fr-FR, ar or zh-Hant-TW. Only reviewed files in the engine locales directory enter the static export. The selector requires a nonblank translation of at least one current English key. Drafts on a device and incident-only translations cannot add an option. Historical translations stay with their records in Content.

### Historical translations

Use **Historical translations** for a country display name, an incident title, a standard title or a postmortem title. Choose the record type, load the published records, then narrow the list by ID or title. Compare the English source with the proposed wording and enter the target language code. Save or download before switching records. The local review slot holds one proposal, separate from website translations.

Download `record-translation.json` for World.GOV.Content. For reference data use the following command, replacing PUBLICATION_ID with the independently obtained Studio publication identifier.

~~~sh
dotnet run --project src/World.GOV.Cli -c Release --no-build -- community record PUBLICATION_ID record-translation.json
~~~

This checks the supplied publication identifier, ID, country, exact wording and formatting against the local reference. Confirm the publication identity independently. A title proposal cannot change an existing translation, technical standard or public schema. For external records compare against the original selected catalog before review. Submit proposals separately from the active pack.

## Independent review

Build the [trusted engine](development.md) first. Use a fresh preview name. Run these examples from its root, substituting your own download paths.

~~~sh
dotnet run --project src/World.GOV.Cli -c Release --no-build -- community preview review-country XX.country.json
dotnet run --project src/World.GOV.Cli -c Release --no-build -- community locale fr-FR.json
~~~

Supply dependent country files together after the preview name, or pass one or more flat directories containing only `.country.json` files. Explicit roots are local inputs and do not enroll a repository. The first command checks the combined reference and drafts, then writes private static data under `.artifacts/review-country`. A package is limited to 128 files and 1 MiB. The profile graph accepts up to sixteen explicitly supplied packages. The second command validates a single language against English without installing it. Recheck the whole catalog with `validate` after a reviewed merge in an isolated checkout.

For a pull request, fork the appropriate repository, create a branch, and include only the proposed data. Send country review files to [Content](https://github.com/Razorsixfive/World.GOV.Content) outside the pinned countries inventory. For portal changes propose a diff to `locales/<code>.json` in [World.GOV](https://github.com/Razorsixfive/World.GOV). Include the publication ID, affected IDs, sources and passages, rights, validation results and review or assistance status. Never submit the preview tree. Reviewers independently check the inputs and select releases separately.

## Your first draft

1. Choose **Register a source**, choose its country and create a draft. The Studio derives a provisional ID while you type. Open **Provisional identifier** to adjust it. Saving or downloading fixes the suggestion. Restoring a draft preserves its ID. A simultaneous proposal may still use the same ID. Recheck availability at intake. Copy the work's original title and public HTTPS address. Add the publisher and exact page or supporting passage if known. Check existing titles before proposing another entry.
2. Select **Check and preview**. Use the error links to reach incomplete fields. Compare the preview against the work. Browser checks can catch a duplicate ID but cannot establish support for a claim or verify a link.
3. Download the proposal or copy it. Give the JSON to the appropriate maintainer for independent review. The file is never automatically uploaded. For a small engine-owned correction you can also expand the GitHub option, review the disclosure and explicitly open the public form. Inspect its fields before submitting. URL parameters may remain in history. If prefill is unavailable, use the downloaded file.
4. To work on an incident, follow its Studio link. Read the original in another tab, then choose the contribution type. For example, a title translation changes only the proposed Danish title. A historical correction needs the exact claim, a supporting passage and the registered source. Explain disputed, uncertain or interpretive evidence. Register missing sources separately and wait for admission before citing them. Fiction and technical analogies never substantiate a claim.

**Save in this browser** replaces the single unencrypted draft for this origin. There is no autosave, account, synchronization, retention guarantee or undo. Anyone with access to the browser profile or same-origin scripts could read it. Leave out personal details, secrets, private paths and security reports. Download a draft before leaving, switching devices or clearing browser data. Discarding edits leaves the saved copy intact. Clear it from the start screen. If storage is unavailable, use a download. If a file is damaged or stale, keep the original, start a fresh draft and compare against the current publication. Clearing browser storage does not erase downloads or clipboard contents.

## Studio format 1

The [reader and writer](../src/World.GOV.Core/StudioDraft.cs) define a closed UTF-8 envelope, maximum 32 KiB and JSON depth 10. Only Studio files can be reopened. Every export includes format, status (`draft` or `proposal`), kind, country, owner, publicationId, profile, selectionDigest, externalVersion, schemaVersion, id, fields and record. The reference profile can have null digest and external version. Field names and choices depend on the kind. Fields are plain strings up to 256 UTF-16 units by default, up to 2,048 for longer prose. Drafts can be incomplete and have a null record. The reader rejects duplicate properties and reconstructs the envelope and proposed record against the current selection. A match establishes consistency only. The schema version names the target editorial contract. It does not imply a complete replacement record.

| Kind | Contract and scope |
| --- | --- |
| source | One [source registry v1](../schemas/source-registry-v1.schema.json) item. Dates and language remain unset. |
| incident | One [incident v2](../schemas/incident-v2.schema.json), one country, positive year precision, one registered citation and a limited subject list. |
| satire, developer | One v2 interpretation item with a SAT memo or DEV metaphor. A combined [v1](../schemas/incident-v1.schema.json) target requires separate migration review. Never silently split it. |
| translation, correction | An incident title for da-DK or a quoted historical claim and proposed evidence. Identify the exact incident version. Compare existing translations and preserve all other fields. These are review fragments. |
| relationship | Two incident endpoints, year, evidence and one of five [relationship types](../schemas/historical-relationships-v1.schema.json). Editors must determine basis and review reference. |
| institution | One institution claim targeting an existing [period](../schemas/historical-periods-v1.schema.json). No interval or constitutional replacement. |
| postmortem | One attributed section claim for a proposed [report](../schemas/historical-postmortems-v1.schema.json). Context, timeline, remaining sections and review require assembly. |
| achievement, pattern | [Library v1](../schemas/civilizational-library-v1.schema.json) report nomination or evidence for an existing achievement, and a pattern sketch with tradeoffs. Check coverage, dependencies, contrasts and review before admission. Library ownership stays with the engine. |

No arbitrary patching, bulk input, new packs, website-string editing, graph entities, complete reports, BCE dates, media, code execution or editorial approvals. For partial proposals the fields carry evidence, origin and limitations beyond the record fragment. The technical preview is optional.

## Maintainer validation

Follow the [private intake and decision procedure](community-submissions.md) before processing any submission. Studio preparation ends at export or handoff to a public form.

Keep inputs in isolated, bounded staging. Review untrusted text, links and licensing offline. Resolve ownership afresh. For a reference selection compare publication and profile, then acquire the current trusted review base. For external DE check the exact independently pinned version and pack binding. A profile digest is not a review base. Reject drift and restage against the new base after review.

For a complete source, stage just `record` as a source addition. For a historical incident or one interpretation use an incident addition, with the exact ID and manifest country. Use the existing [draft overlay regression](../tests/World.GOV.Tests/StudioTests.cs) and [independent review procedure](editorial-policy.md#independent-incidents). Check findings, duplicate URLs and exact versions. Never paste the envelope into a registry. For fragments a reviewer first constructs the smallest supported record from the trusted original. Compare by ID and field, validate the complete overlay and assembled catalog, then request separate historical, language or interpretation review. Only an authorized maintainer may admit and publish. See [ADR 040](architecture/ADR-040-content-studio.md) and [verification](specifications/revision-6.9-implementation.md).

## Website translation proposals

On a current export open Website translations before choosing a historical intent. Pick an existing language and the exact English source. The draft starts with the published translation when available. Change the text, preserve formatting slots and use Download for human review. Keep a copy before switching keys or leaving. This fragment is separate from the historical draft slot and issue links. Editors check publicationId, locale and the single strings entry against the matching export before proposing a catalog change. Follow the [translation guide](contributing/translations.md). No public submission or automatic application is enabled.
