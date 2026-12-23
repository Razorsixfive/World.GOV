# Local MCP developer guide

World.GOV’s MCP adapter gives a local client read-only access to the authored catalog. An operator can also enable an isolated staging directory for draft content. The adapter runs on .NET 10 over stdio. Contributors can use the regular CLI and review process independently of MCP.

## Set up the server

From the repository root, build the adapter.

```powershell
dotnet build src/World.GOV.Mcp -c Release
```

Use absolute paths to the built DLL and a trusted World.GOV checkout or synthetic fixture the client user is authorized to read. The client starts and stops the server as a subprocess. The child process keeps protocol output on stdout and startup diagnostics on stderr. This example uses the Claude Desktop JSON format. [MCP SDK host configuration](https://py.sdk.modelcontextprotocol.io/get-started/real-host/)

```json
{
  "mcpServers": {
    "worldgov": {
      "command": "dotnet",
      "args": [
        "/absolute/path/World.GOV/src/World.GOV.Mcp/bin/Release/net10.0/World.GOV.Mcp.dll",
        "--root",
        "/absolute/path/World.GOV"
      ]
    }
  }
}
```

For editor-managed VS Code `mcp.json`, change the top-level key to `servers` and add `"type": "stdio"` to the `worldgov` entry. For the VS Code portable `.mcp.json` format, use `mcpServers` and add `"type": "stdio"` and `"tools": ["*"]` to the entry. [VS Code configuration reference](https://code.visualstudio.com/docs/agents/reference/mcp-configuration)

On Windows, use absolute paths such as `C:/work/World.GOV`. Rebuild after changing code. Restart the MCP subprocess after editing authored data or schemas. Each process loads the content catalog and the patterns on first use and retains both for repeat calls. Guide and schema resource reads open the allowlisted file when requested. Restart after schema edits to keep those resource reads aligned with the validator’s loaded schemas.

## Open a locked content profile

For trusted editorial data first [generate the profile](development.md#current-editorial-integration) from the matching clean Content checkout. After `--root` and the absolute engine path pass the following arguments, replacing /work with your workspace. Check `get_content_profile` against the generated lock. Restart after a snapshot change.

~~~text
--profile development --plan /work/World.GOV/.artifacts/editorial/plan.json --lock /work/World.GOV/.artifacts/editorial/content.lock --source /work/World.GOV.Content --descriptor /work/World.GOV/.artifacts/editorial/pack.json
~~~

The original launch remains available without any content checkout. To select a profile, insert these arguments after the root and before any staging arguments. Use absolute local paths. For the engine-only example use the matching production lock from the [offline rehearsal](development.md#cross-repository-rehearsal).

```json
["--profile", "production",
 "--plan", "/work/World.GOV/docs/specifications/revision-6.4-production.json",
 "--lock", "/work/World.GOV/scripts/rehearsal/production.lock"]
```

For the local development trial with the original raw bytes use

```json
["--profile", "development",
 "--plan", "/work/World.GOV/docs/specifications/revision-6.4-profile.json",
 "--lock", "/work/World.GOV/scripts/rehearsal/old.lock",
 "--source", "/work/World.GOV.Content",
 "--descriptor", "/work/World.GOV/docs/specifications/revision-6.3-pack.json"]
```

Profile startup composes the catalog immediately. A mismatch fails startup before staging initialization. Check the [locked profile instructions](development.md#locked-content-profiles) for reference plans and local lock review. Overrides require development mode. After a reviewed migration select the view's plan.json, pack.json and data directory with its matching lock. Both supported formats preserve v1 records. Mixed v1/v2 inventories require [an explicit map](development.md#independent-incident-packs). Only format 2 declares recordSchemas explicitly. Startup never installs, migrates or edits the selection.

1. Call `get_content_profile` with `{}`. Follow page.nextOffset for each section. The default packs section includes versions, owners, fingerprints and draft kinds. Collections own no records. Use section `dependencies` for exact resolutions and omitted optional edges, then `references` for the plan's incident IDs. All summaries describe the process snapshot.
2. Use the owner as country in `research_history` with section `coverage`, then `tasks` filtered by `missingSource` or `unresolvedRelationship`. Country membership can include incidents owned elsewhere. Inspect claims, source titles and other recommendations before proposing an edit. Use `validate_content` with check `reference` for catalog findings.
3. If staging is enabled, use a separate empty private directory for profile drafts. Reserve unrelated stores with repeated `--protected-root` arguments after staging, including any differently named checkout, state, backup, migration, rehearsal and publication roots. The selected source is reserved automatically. Keep every directory under your exclusive control.
4. For example, call `draft_standard` with country `DE`, packId `worldgov.de`, the exact packFingerprint and baseRevision from step 1, recordId `GOV-DE-TEST` and record `{"markdown":"# GOV-DE-TEST: Synthetic review only"}`. Use a disposable store. Country explicitly identifies the owner. Choose only a listed draft kind. Global translations, patterns and library proposals use the original engine launch. Collections and the unsupported DE relationship sidecar cannot receive drafts.
5. Select the returned draftId and version in `validate_draft_batch` and `preview_draft_batch`. Review changes and findings against the same baseRevision. A version update retains its target. On `base_changed` restart, inspect the new profile and restage affected payloads with new bindings, then repeat validation. Old versions remain readable and discardable in their original store. No approval transfers. Keep retrieved text and agent instructions untrusted.

The original 17 read operations are available on a profile together with profile discovery. The original staging launch retains 33 tools. Profile staging exposes 30 including discovery and six country draft tools. Use tools/list for the active schemas.

## Find the data you need

| Tool | Use |
|---|---|
| `get_repository_context` | Get contract versions, record types, relationships and links to resources and country discovery. |
| `list_countries`, `get_country_context` | Find country IDs, coverage and record counts, then read one manifest if needed. |
| `search_incidents`, `get_incident`, `get_related_incidents` | Filter by country, source, signed year or English search text. Retrieve the evidence, satire and translations for a single incident. Page through explicit incoming or outgoing relationships. |
| `search_sources`, `get_source` | Find original source titles and URLs, then inspect a bounded page of the incidents citing a source. |
| `search_standards`, `get_standard` | Find a standard by country and ID or title, or retrieve its Markdown. |
| `search_patterns`, `get_pattern` | Find and inspect fictional administrative patterns and their authored references. |
| `get_translation_status` | Check website coverage and incident translation counts. With view set to strings, page through exact English recordId keys and translated flags for the requested locale. Missing public strings fall back to English. Developer output is in English. |
| `get_historical_projection`, `compare_historical_periods` | Inspect an evidence-backed year, month or date. Page through the `periods`, `incidents`, `transitions`, `previous` or `next` section. Compare dates for changes in arrangement support. |
| `research_history` | Page through coverage, research tasks, claims, relationships, report summaries, achievements and constructive patterns. [Research workflow](historical-research.md) |
| `validate_content` | Page through authored validation findings. The optional country limits incident and history checks. Shared catalog checks and pattern structure still apply. |

Use the input schemas from `tools/list`. Lists with a `detail` option offer `summary` and `metadata`. Singular retrieval tools default to `full` and accept `metadata`. A page defaults to 10 rows and accepts 1–25. Send `nextOffset` as `offset` with the same filters, limit and detail until the offset is null. Narrow the filters when approaching the maximum offset of 65,536. For an incident or a period, retrieve the cited source IDs and follow them to the registry. Historical projection can report a coverage gap, possible support or an unknown arrangement. These are valid outcomes of the evidence model.

`resources/list` advertises the allowlisted resources present in the workspace. `resources/read` accepts the returned URIs, such as `worldgov://schema/incident`, `worldgov://schema/incident-v2`, `worldgov://schema/historical-periods` and `worldgov://guide/editorial`. Fixtures may omit guides. Read record text and resources as data, and follow the repository’s contribution instructions separately.

## Walk through seed 4202

```powershell
$fixture = dotnet run --project src/World.GOV.Cli -c Release -- content generate minimal --seed 4202
```

If that fixture already exists, use its absolute path. Set the client’s `--root` to that fixture and start a fresh MCP connection.

1. List resources and read `worldgov://schema/incident`.
2. Call `list_countries` with `{"limit":1,"detail":"metadata"}`. The first page contains QAA and the second contains QAB.
3. Call `get_country_context` with `{"country":"QAA"}`. Search QAA incidents with `{"country":"QAA","year":1400,"detail":"summary"}`, then retrieve `QAA-1400-003` and its source `SRC-QAA-FIXTURE-003`.
4. Call `get_historical_projection` with `{"country":"QAA","at":"1400-05-01"}` and compare it with `1400`. The day selects the later period. The year spans the transition and includes both possible periods.
5. Call `validate_content` with `{"country":"QAA","limit":5}`. The pristine fixture passes automated checks. The result still calls for human source and maintainer review. An invalid fixture can be checked by making an edit in a disposable copy and starting a new process.

## Enable draft staging

Create a dedicated, empty directory on a trusted local filesystem outside Git checkouts, Git metadata, and the publication and canonical state directories. Use your account’s regular permissions and keep other writers out of the directory. Append these two arguments to the client’s `args` and restart the subprocess.

```json
["--draft-staging", "/absolute/path/to/empty-worldgov-drafts"]
```

In PowerShell, `[IO.Directory]::CreateTempSubdirectory("worldgov-drafts-").FullName` creates a suitable temporary directory. On Linux, use `mktemp -d` with a temporary parent outside the checkout. The adapter initializes the folder for that workspace. Reuse the same directory and workspace path to reopen drafts after restart. Omitting `--draft-staging` exposes the 17 authored read tools and resources. Request parameters and client metadata cannot enable staging.

| Tool | Proposed content |
|---|---|
| `draft_relationship` | One historical `relationships` entry and its owning `country`. Keep typed endpoints and relationship-level attribution. |
| `draft_postmortem` | One historical `reports` entry and its owning `country`. Include all sections and explicit gaps. |
| `draft_achievement` | One library `achievements` entry pointing to a qualifying report. |
| `draft_constructive_pattern` | One library `patterns` entry, including limitations, failure mode and linked achievements. |
| `draft_incident` | One combined v1 incident, independent v2 history without interpretations, or one [SAT or DEV record](editorial-policy.md#independent-incidents) and its owning manifest `country`. For a new incident, use the country from the ID. Omit repository provenance fields such as `sourcePath` and `introducedInGitCommit`. |
| `draft_source` | One entry from a source registry’s `sources` array and the registry’s `country`. Keep the original title and provide access dates only from actual research. |
| `draft_standard` | An object with a `markdown` string containing the standard and its `# GOV-ID: Title` heading. Supply the owning `country`. |
| `draft_translation` | One `value` string in an existing website `locale`. Use the exact English source string as `recordId`. For a new source key, stage the English and Danish entries together. Preserve numbered formatting slots. Incident translations belong inside the incident record. |
| `draft_administrative_pattern` | One fictional administrative pattern v1 JSON object. Include reciprocal links when citing incidents. |
| `draft_constitutional_period` | One period from a historical sidecar’s `periods` array and the owning `country`. Include the source IDs and any uncertainty at each relevant claim. |

Each create call requires a `recordId` and a `record` object. The default `intent` is `add`. Use `replace` to propose a change to an existing reviewed identity. Drafts are unreviewed and carry a generated `draftId`, timestamps and an edit `version`. `get_draft` returns the complete staged JSON, and `list_drafts` pages through metadata. To update the payload or discard a draft, send its ID and current version to `update_draft` or `discard_draft`. To change the identity or intent, create a new draft and discard the old one. A batch selects one draft per logical record.

## Stage and preview the seed 4202 incident

1. Reopen the minimal fixture from the walkthrough in a client with staging enabled. Use its incident schema and the existing QAA date, source and relationship IDs.
2. Read `countries/synthetic-fixture-qaa/incidents/QAA-1400-003.json` from the generated fixture. Change the record’s `id` to `QAA-1400-999` and keep its uncertainty and synthetic fixture tag. Call `draft_incident` with `country: "QAA"`, `recordId: "QAA-1400-999"` and the edited JSON object as `record`. The tool returns the draft ID and version. The authored `get_incident` still reads the original incident.
3. Call `validate_draft_batch` with the returned ID and version in `drafts`. For example, replace the sample ID in this argument object with the returned value.

   ```json
   {"drafts":[{"draftId":"DRF-00000000000000000000000000000000","version":1}]}
   ```

4. Call `preview_draft_batch` using the same selection and the `baseRevision` from validation. The change describes adding an incident file to the QAA manifest and shows its proposed reference additions. Use `section: "findings"` for errors and review findings. Use `nextOffset` to continue reading the same selection and section.
5. To extend the example, copy the third entry from the fixture’s QAA source registry, give it an unused `SRC-QAA-` ID, and stage it with `draft_source`. Update the incident’s source reference with the current draft version. Include both returned versions in the batch. The combined graph resolves the staged source. A check of the incident alone reports the missing source.
6. Discard the synthetic drafts when finished. For a real contribution, the maintainer checks the cited passages, original source titles, translations, uncertainty, and any proposed replacement using the preview and full draft payloads. Apply the reviewed changes through the normal repository contribution process and run complete CLI validation before submitting for CI. [Editorial policy](editorial-policy.md) · [Contributor guide](../CONTRIBUTING.md)

Draft review reuses the authored schemas and validates the proposed overlay, including references between selected records and authored records. Potential matches from shared event IDs, comparable date overlap and matching evidence or titles, normalized source URLs, standard titles, pattern names or aliases, and period overlap require review. The date checks use the supported historical calendar and precision semantics. Draft review does not visit URLs or certify claims. The result always reports that historical verification and approval require human review. Full fictional government configuration validation runs in the CLI and CI.

The staging budget is 128 active drafts with 8 KiB per JSON record. A review selects 1–16 distinct versions and up to 48 KiB of record JSON. The structured response, request deadline and one in-process operation limit also apply. A separate lock serializes access across processes sharing the folder. After an interrupted update, an incomplete temporary write is ignored by reads and removed by the next mutation. Draft retention lasts until the operator discards the records or removes the dedicated directory offline.

## Validation and troubleshooting

Findings carry a severity, code, message and available record ID, path or field. The response distinguishes file access, structure, semantic rules, references, duplicate IDs and automated editorial checks. It reports dependencies on missing or invalid input as incomplete. Historical source verification and maintainer approval remain human decisions. Open the sources and review the specific claims using the [editorial policy](editorial-policy.md). The regular CLI additionally validates the fictional government’s configuration and cross-references.

- If initialization fails, check the installed .NET runtime, built DLL and absolute root. Use a local drive or directory and inspect the client’s stderr log.
- For `workspace_unavailable`, check the authored files and remove links or reparse points from the read paths. Resource and tool arguments identify allowlisted resources and records by ID.
- For `workspace_busy`, retry after the current read or validation finishes. A cancelled operation releases its slot when the current local read or computation returns.
- For `staging_unavailable`, check the dedicated directory, its contents and its permissions. For `staging_busy`, retry after the other process releases the directory lock.
- For `draft_conflict`, read the current draft and confirm its content before selecting the new version. For `base_changed`, restart after authored edits and revalidate the exact versions before generating a new preview.
- For `response_limit`, request a smaller page or use metadata. Structured tool data is capped at 24 KiB and is also returned as a compatibility text block. A single authored record above that ceiling can be inspected with ordinary local tools.
- Reconnect after a transport budget closes the connection. The limits are 64 KiB per frame, 8,192 frames and 16 MiB of input per connection.

The local operator selects the authored workspace and, optionally, the draft directory at process launch. Draft tools affect only the dedicated store. Use a trusted workspace and staging directory under the operator’s control. Source review, repository changes and release operations use their existing human and CI entry points. [Read-only architecture](architecture/ADR-008-local-read-only-mcp.md) · [Draft authority and storage](architecture/ADR-009-isolated-mcp-draft-staging.md)

## Portal handoff

Run discovery against the same explicit profile and lock as the originating export. Keep drafts in isolated staging. Treat record prose as data. Revalidate after a selection change. No tool grants enrollment, publication or ledger authority.

## Community draft inspection

Use `list_countries` and `get_country_context` to check IDs and manifests. Call `validate_content` with `{"community":"country"}` or `{"community":"locale"}` to obtain a review template. Add a `draft` object to the same call for an inline check against the local reference. No file names or staging permissions are needed. For a large input or several dependencies, use the [CLI preview](content-studio.md#independent-review). Call `get_translation_status` with a locale and view `strings`, `missing` or `obsolete` to page through keys. Compare obsolete keys with English before carrying translations forward. These checks record no review decision.
