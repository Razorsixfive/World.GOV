# Revision 6.8 · Historical, Satirical and Developer Content Separation

14 December 2026 · [Master §15](revision-6.0.md#15-revision-68--historical-satirical-and-developer-content-separation) · [Intake](revision-6.8-handoff.md) · [ADR 038](../architecture/ADR-038-independent-incidents.md) · [Obligations](revision-6-tracker.md#68-obligation-review--14-december-2026) · [6.9 planning](revision-6.9-handoff.md)

## Verified subject

Engine main began clean at 3f8934182e078e2122f6c6d667d5764a890257a1, parent 7daa405f4dcd13d0493f542c2d3cd45f09a5ccea. Cached origin/main remains c31385d15b44e7d102a3188a8d24c8589e3b61d5. The 450 non-docs files, 2,871,943 bytes and SHA-256 e4ee30b18c0648f6766c4eed517993e0ed091d69a63ff5b0f09eafd2c0a6edcb matched [6.7](revision-6.7-implementation.md). R6.8-local remains uncommitted on that HEAD. The [6.4 raw-byte procedure](revision-6.4-implementation.md#local-candidate-r64-local-2) yielded 452 non-docs files, 2,901,465 bytes and 73fd07ed6ea4c8106b615d560ea9be67a0267018d96733c359773a6ec94321c0 before Debian testing and again at closeout.

One worktree per repository. Content main remains clean at 47db485413cd8be3376a1e21401e7f2906f680c2, version 1.0.0, one commit, no remote or earlier independent revision. The same 19 files, 39,813 bytes and bfcb3ef1b8feb0a3b8d336162f9a3f7b558a6ddb6ded4b7299d1f0f216dc01b6 passed before and after. Experiments remains empty without Git identity. No sibling, authored event, source, locale, dependency, workflow, release policy, production pin, government state or archive format changes.

## Admission and review

Reviewed the editorial policy, combined schema and contracts, loader, validator, draft overlay, resolver, schema map, migration, research, compiler, graph, reports, register, Library, exporter, API reader and public views. Traced DE-1940-001 from its country manifest through sources SRC-DE-001 and SRC-DE-002, DK perspective and historical date span. The combined path still supplies its original fictional memo, commit and diagnostic. The [independent schema](../../schemas/incident-v2.schema.json) retains the historical fields and requires contribution provenance. Dates, periods, institutions, citations, uncertainty, graph edges and corrections use the existing evidence and review mechanisms.

The [new tests](../../tests/World.GOV.Tests/IndependentIncidentTests.cs) cover independent history, four interpretations, two locales, missing fiction, rejected owner, mismatched target, duplicate IDs, forged evidence, fixture citations, wrong translation scope, excess entries, schema-map mismatch and an exact-version MCP process. A history replacement retains separately owned entries. Supplying them inside a history draft fails. Each replacement or addition can be reviewed alone, or in one overlay against a corrected account. Preview preserves authored bytes. Decisions remain with the designated reviewers under the [editorial policy](../editorial-policy.md#independent-incidents).

[Pack selection](../development.md#independent-incident-packs) requires explicit format 2, incident 2 and the two capabilities for mixed German content. The path inventory, dependency closure and read limits remain fixed. Old v1 packs, locks and combined record schema remain available. No automatic split. An old consumer expecting mandatory satire in raw country JSON needs a v2-aware reader for mixed files. API v1 retains its historical shape. Existing combined examples with diagnostic or reciprocal pattern dependencies require deliberate link review before manual conversion.

## Verification

SDK 10.0.404. Windows ran `dotnet build World.GOV.sln -c Release`, `dotnet test World.GOV.sln -c Release --no-build` and `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate`. Debian WSL used the same checkout bytes in a fresh directory, a private package cache, offline feeds and audit disabled at restore, Release build with --no-restore and the same test and validate commands before unpacking Content. Initial sandbox build failed without diagnostics and WSL denied access. Host runs succeeded. Updated nullable assertions in legacy tests after eight initial warnings. Final builds both had zero warnings and errors. Each passed 408 application and 16 analyzer tests, none skipped, including 15 new cases, MCP, malformed input, resource limits, reader compatibility, historical projections, deterministic replay, security and previous archive coverage. Each validated two countries, 22 incidents and 48 registered sources. Python passed seven rehearsal checks on both platforms plus two Windows engineering checks.

## Independent publication exercise

On Windows used two disjoint temporary DE copies versioned 1.0.1 for the exercise alone. Preserved historical fields, removed combined fiction and the translated evidence label, supplied provenance, then added two memo and two commit interpretations only in the second copy. Recomputed all file hashes, the descriptor pin, plan and development lock for each. Lock SHA-256 values were dd2c4c68b3efab28754471ec5197cb187430281a9c8c263e132c4d621617a752 and 1f086631fc3e75fb6083fa49ffd0887887a203062e264b23f5038b6f4402caa1. The local probe initially needed UTF-8 conversion. Both exports and HistoryClient reads passed with 22 events in two countries. Compared the API page, DE compiler, search, shared and DE timelines, shared and DE diagnostics byte-for-byte across the two previews. All seven files matched. Each dry run needed zero migration steps. Restored each selection in a fresh private store using its backup digest, compared every restored byte and revalidated its lock.

A focused loopback Chromium probe exercised the two previews on the original detail and Museum URLs in English at 1440 pixels and Danish at 390. It checked the two citations, factual summary, absence of fictional panels and view controls for history alone, initially hidden Museum fiction, separate memo and English developer displays, fallback, no generated diagnostic box, horizontal fit and JavaScript errors. All eight journeys passed.

## Four-pin recovery

Reused [the existing expectations](../../scripts/rehearsal/proposal.json) with the working CLI and isolated checkout copies. Applied the locked format 1 to 2 descriptor migration, restored the original backup to a second store and compared its complete inventory. At revisions 25, 26, 72 and 73 restored fresh archives, exported engine production, original development, upgraded development and restored development, checked each full output, verified the government projection and compared unchanged state bytes with platform pins. All 16 trees per OS matched. Seven Windows stage promotion access denials recovered under the existing bounded retry condition with no destination. No production write or bypass.

At each pin the upgraded trees shared 77 identical files, 274 newline-only differences at 25 and 26 or 365 at 72 and 73, and two files differing after newline normalization only in publicationId or apiV1Sha256. Verified API index and page checksums, identities, country membership, dates, titles, evidence labels, uncertainty and citation IDs against all incidents, compiler evidence against the authored accounts and titles and URLs against all 48 sources. Eighteen documented, two disputed, one uncertain and one interpretive. No pending DE edge entered publication. HistoryClient read the 73 snapshots with 22 incidents and two countries. Windows publication 1e4d210e6fbd74522b0f0d99a649496093c3003794fc0e96889f3cd30258db60 and Debian 6e7e2593654dca503a7e8901ad759db6fd430d01ee2c43296f9f8161058cfc87.

## Limits and performance

[ADR 038](../architecture/ADR-038-independent-incidents.md) records the budgets. Windows measurements during concurrent verification used the Release MCP server, an explicitly staged disposable standard, selected profile discovery, dependency and DE research pages, three exact-version previews and overlapping preview and validation. Each pair gave one valid result and one workspace_busy. Times in ms, peak working set in bytes.

| Selection | Startup | Packs / edges / tasks | Stage | Previews | Busy | Peak |
|---|---:|---|---:|---|---:|---:|
| Production | 2164 | 47 / 7 / 22 | 1049 | 1218, 1849, 1455 | 6.5 | 106,713,088 |
| Development format 1 | 3558 | 75 / 8 / 30 | 1466 | 1503, 1688, 1348 | 3.7 | 108,351,488 |
| Development format 2 | 3437 | 68 / 9 / 25 | 1377 | 1512, 1271, 1334 | 4.3 | 108,650,496 |

[Test-McpScale](../../scripts/Test-McpScale.mjs) seed 4202, three small processes, first review 666–694 ms and peak 80,867,328 bytes. Same-length edit with timestamp restored triggered stale-base rejection and restart. One large 200-country and 10,000-incident sample with outer count reduced to one took 14.832 s for cold discovery and 16.637 s for first review. Twelve typical and maximum checks took 6.199–10.149 s, peak 264,888,320 bytes. Record 17 failed and concurrency returned one busy rejection. These are legacy synthetic fixtures. On Debian a competing request returned busy, cancellation freed the slot and the second pair again returned busy. Suspending only the test child for 46 seconds produced work_limit at 46.452 s and the following query returned one row. Retain the cooperative 45-second deadline, full hashing and R3. No worst-case latency claim.

## Browser and accessibility

Built the Release Blazor shell locally and applied the Pages base and 404 copy. The initial local setup nested the restored tree under bundled empty data and failed to find a case. Corrected the preview root. The 605-file site used data identical to the newly verified Windows upgraded 73 tree. The first complete [Chromium sweep](../../scripts/Test-InstitutionalPortal.mjs) flagged a geography response during legacy registry fallback under contention. The unmodified suite passed on repeat. The cause remains unconfirmed. Keep the check active.

Both locales passed 60 route samples at 14 sizes, bilingual Library, postmortems, Museum, visitor and fictional government journeys. Three landing responses, registry map ready at 1,140 ms. Direct navigation, skip, keyboard and focus return passed at 16 sizes per language. Menu observations 13–26 ms English and 9–18 ms Danish. Engineering passed 13 disclosures at 14 sizes per language, safe labels, legacy fallback and missing-manifest recovery. Physical devices, spoken output, Firefox and WebKit remain outstanding.

The same 200-country browser fixture gave these local times in ms. Both routes used two requests each. Timeline decoded 2,625,035 bytes and search 3,291,190. The first run overlapped local inventory comparison. Constrained search exceeded the prior 6.7 samples while timeline times decreased. Retain R1, R2 and R8. These samples do not establish cause.

| Viewport | Cold / warm landing | Timeline | Search | Renderer peak bytes |
|---|---|---:|---:|---:|
| 1440 × 900 | 1735 / 727 | 887 | 1125 | 357,060,608 |
| Constrained 390 × 844 | 8272 / 1608 | 4869 | 6367 | 323,383,296 |
| Constrained repeat | 7868 / 1753 | 4578 | 6330 | 327,467,008 |

**Verified locally only.** No commit, push, merge, tag, remote creation, hosted inspection or settings change, workflow dispatch, external publication, deployment or Studio implementation. See [retained actions](revision-6-tracker.md#68-obligation-review--14-december-2026) and [6.9 intake](revision-6.9-handoff.md).
