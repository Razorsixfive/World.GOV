# Revision 5.8 · Historical Intelligence Agency and MCP Expansion

**Implemented and verified locally, 12 December 2026** · [Master §13](revision-5.0.md#13-revision-58---historical-intelligence-agency-and-mcp-expansion) · [Intake](revision-5.8-handoff.md) · [Tracker](revision-5-tracker.md)

## Scope and baseline

Started at `d5c7d15963aca2dac8369bf1d7c1f3f679ce2a0c` with 21 modified and 34 untracked paths, including 5.5–5.7 and the two MCP link fixtures. Preserved that work and the 286-test baseline. The [local workflow](../historical-research.md) covers the seven research roles. [ADR 020](../architecture/ADR-020-historical-research.md) records authority, cost and compatibility. No hosted dependency, model execution, new persistence format, historical edits, simulation changes, workflow dispatch or release.

## Acceptance evidence

| Criterion | Implementation and checks |
| --- | --- |
| Read-only default | 17 discovery tools, all annotated read-only. An instruction embedded in a synthetic source title remained text. An attempted draft call without staging returned invalid parameters. |
| Explicit and isolated writes | 33 tools with the existing launch option. DraftStorage, generated IDs, optimistic versions, scoped paths and the restartable private store remain in force. Authored hashes matched before and after accepted structural checks and rejected batches. Discovery never showed the staged achievement. |
| Equivalent admission | Four item types use the authored array schemas and shared validator. A QAA edge, replacement QAB report, achievement and constructive pattern resolved together. Omitting the edge, using an unregistered citation or including a fictional merge field failed validation. An old edit version conflicted. Creating the previously absent library invalidated the base after restart. |
| Human review | The preview includes target paths, fields and reference changes. Both approval and historical verification remain human steps. No apply, acceptance, network fetch, federation or publication operation exists. |
| Evidence quality | Paged disputed accounts retained distinct attribution and source IDs without the fictional response. Controlled missing citations, unresolved endpoints, normalized URL duplicates and evidence gaps produced tasks. Findings carry no truth score. |
| Compatibility | Existing 4.7 calls, resources and store format remain available. Research advertises an additive version 1 contract. Older workspaces without a library schema can continue reviewing their existing types. |
| Limits | The shared process tests exercise cancellation, concurrency, pagination, links, transport and batch bounds. The new cases exercise malformed items, caller paths, excess payloads and shared-file review. See measurements below. |

## Local verification

Windows x64, SDK 10.0.404, runtime 10.0.15. Logs under ignored `.artifacts/revision-5.8/`. Reused the 5.6 local in-process WebAssembly and linker task workaround, single-node builds and disabled shared compilation. No repository build settings changed. Restore auditing was disabled for the build. A separate `dotnet list World.GOV.sln package --vulnerable --include-transitive --no-restore` against the retained 12 December advisory cache reported no known vulnerabilities across nine projects. This cannot identify later advisories.

- `dotnet build World.GOV.sln -c Release -m:1` passed with zero warnings and errors. A concurrent rebuild hit the Windows file lock on the running MCP scale process. An isolated output build passed, then the normal build passed after the harness released the DLL. `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` passed for two countries, 22 incidents and 48 registered sources (build.log, validate.log).
- `dotnet test World.GOV.sln -c Release --no-build -m:1` passed 273 application tests and 16 analyzer tests with zero failures or skips in both normal and isolated Release outputs. All 15 MCP process tests passed independently, including both link fixtures. VSTest used its private temporary directory fallback (test.log, isolated-test.log, final-target.log).
- `node scripts/Test-McpScale.mjs <Release MCP DLL> <fixture>` completed three large subprocess samples on the initial 5.8 build. All 36 timed warm reviews and previews passed, including maximum 16-record, 48 KiB batches. Each 17th record returned `batch_limit` and each concurrent pair produced one `workspace_busy`. First review took 28.06 to 38.70 seconds, warm reviews 12.19 to 21.00 seconds, peak working set 276 to 278 MiB. Cold review approached the 45-second deadline under concurrent verification. No limits changed. The final build preserves replacement positions and skips unrelated scans for citation and dispute filters.
- On the final build, the same harness passed three small and three medium samples against newly generated seed 4202 roots under `.artifacts/revision-5.8/scale-source/.artifacts/content-lab/`. A same-length edit with its timestamp restored returned `base_changed` in the small copy and refreshed on restart. The final normal Release binary also validated a new relationship and replacement report together on the retained large fixture in 35.43 seconds, previewed both in 13.16 seconds and rejected the report alone in 13.80 seconds (linked.log). This fixture predates the library schema. The minimal four-record test uses the updated fixture generator.
- Copied archives 0447661 and 7ff17d2 passed canonical checks, restore and publication verification at revisions 26 and 25. Each had 47 cases and 105 reports. All 351 fixed-time files per pin, including 261 government files, matched 5.7 and repeat export. Archive and restored state hashes stayed unchanged. Equivalent UTC dry runs matched the prior scheduler control (archives.log).
- The first benchmark invocation lacked an explicit root and was refused. Running `content benchmark --root .artifacts/revision-5.5/scale-source --fixture <absolute fixture>` used its retained `.artifacts/content-lab/large-4202` child with 200 countries, 10,000 incidents and 200 reports. Exports took 9.54 and 9.28 seconds. All 11,905 files (73,701,249 bytes) and both projection and compiler comparison hashes matched 5.7 (benchmark.json, compare.log).
- The unchanged 5.7 local Pages shell and WebSocket harness served the new synthetic export over loopback. Desktop and constrained-mobile Edge passed the route and paging checks. Both landed with three requests and 8,379 decoded bytes (browser-0.log, browser-1.log). No public UI, localization or site delivery changes. No physical device or live deployment test.
- Final isolated stdio checks read the authored DK achievement, pattern, incident provenance and both postmortems. An initial probe expected an authored explicit edge. The directory correctly returned none. German relationship proposals still await review. The same probe on the large fixture loaded the final coverage page in 20.15 seconds cold. Warm claims at offset 9,990 returned ten rows in 11.8 ms. Report 200 took 6.7 ms. Missing-source and unresolved-link scans took 17.5 and 59.9 ms and found none. Five competing-account tasks took 10.7 ms (smoke.log). These are local observations with concurrent work and uncontrolled caches.

## Limits and next step

Local documentation targets, changed-file UTF-8 decoding and `git diff --check` passed.

No automated reading of external passages or inference of undocumented disagreements. Duplicate candidates need editorial judgment. Narrow large result sets by owner or ID. Individual reports over 8 KiB require ordinary file contribution. Existing fictional review text remains outside staged library items. No new authority over canonical state, schedules or releases.

[Revision 5.9 handoff](revision-5.9-handoff.md) is documentation only.
