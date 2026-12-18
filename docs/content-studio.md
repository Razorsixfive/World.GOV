# Content Studio

Open **Community → Content Studio** at `/studio` or follow the link beside an incident. The site language selector switches the guidance between English and Danish. A proposal remains local until you choose to share it.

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
