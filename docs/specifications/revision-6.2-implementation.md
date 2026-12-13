# Revision 6.2 · Content architecture and repository separation

**Implemented and verified locally on 13 December 2026.** [Master §9](revision-6.0.md) · [Intake](revision-6.2-handoff.md) · [ADR 032](../architecture/ADR-032-editorial-selection.md) · [Tracker](revision-6-tracker.md) · [6.3 handoff](revision-6.3-handoff.md)

## Candidate R6.2-local-1

World.GOV main began clean and ends with uncommitted changes at 8bc98e8f74fb6c8d588cc58b27562b0c5f4204b8. Its parent and cached origin/main were c31385d15b44e7d102a3188a8d24c8589e3b61d5. Origin remains Razorsixfive/World.GOV. The starting non-docs digest matched [R6.1-docs-2](revision-6.1-implementation.md#post-519-verification) exactly. No inherited worktree edits. Both prepared siblings were empty including hidden entries, without instructions, Git identity or remotes. The first sandbox Git initialization was denied and automatic review rejected the combined retry. The maintainer explicitly approved local initialization only. A separate local git init -b main succeeded. No permission policy changes.

| Tree | Current identity using the 6.1 checkout algorithm | Scope |
|---|---|---|
| World.GOV | 434 non-docs files, 2,767,836 bytes, 18d116025325c6d5add187b4d40bcc14b0c46add9abd0b9b5f49b3d63147323e | CLI, scoped catalog selection, tests and central documentation |
| World.GOV.Content | 19 untracked files, 39,813 bytes, bfcb3ef1b8feb0a3b8d336162f9a3f7b558a6ddb6ded4b7299d1f0f216dc01b6 | Unborn main, no remote. Data, VERSION, attributes, ignores, MIT notice, rights, contribution, security and recovery guidance |
| World.GOV.Experiments | Empty, no Git identity | Reserved and unchanged |

The [reviewed row inventory](revision-6.2-inputs.txt) covers 35,175 bytes including VERSION 1.0.0. Its LF row stream hashes to f19b46497ef6797d231ebc701946ad8cabba1bd410a70987a848d87666e384e4. All eleven editorial files matched the engine bytes. Root guidance and Git metadata are outside that selection. No deletion, automatic discovery, permanent override, production migration or independent pack runtime. See [ownership, limits, trust assumptions and recovery](../architecture/ADR-032-editorial-selection.md).

## Verification

The standalone build initially failed without diagnostics inside the sandbox. The host SDK retry succeeded. A first test compile used a hard-link API absent in the target reference assemblies. Replaced that test call with fsutil on Windows and ln on Debian. Fifteen focused cases passed before adding the linked-root case and final output checks. Final runs used SDK 10.0.404.

| Environment | Release warnings / errors | Application + analyzer tests | Failed / skipped | Engine and selected validation |
|---|---|---|---|---|
| Windows | 0 / 0 | 346 + 16 | 0 / 0 | 2 countries, 22 incidents, 48 sources |
| Debian WSL | 0 / 0 | 346 + 16 | 0 / 0 | Same |

Run the three root commands in [AGENTS.md](../../AGENTS.md), then the [selection commands](../development.md#local-editorial-selection). Windows transitive NuGet audit reported no known vulnerable packages across nine projects. Two Python engineering tests passed. Debian used an isolated checkout-byte tar of tracked and nonignored new files, a fresh package directory, local SDK and cached feeds only with restore audit off. Build used --no-restore. The sibling data was unpacked after the standalone suite. Debian comparisons ran from outside the engine. Windows comparisons used explicit relative roots from an ignored working directory.

[Selection tests](../../tests/World.GOV.Tests/EditorialSelectionTests.cs) use disposable inputs, prove a synthetic Markdown change actually reaches the catalog, and compare the entire serialized original, selected and recovered catalog. They cover stale pins, partial or repeated flags, operational use, missing and overlapping roots, linked roots, hard links, hidden fixtures, extra countries and records, schema substitution, government inputs, executable declarations, traversal, duplicate and case-variant identities, byte and JSON depth limits. MCP process coverage includes rejection of staging in an independent editorial tree. Existing schema, fallback, old optional manifests, malformed input, archive, scheduler, deterministic replay, browser navigation and analyzer suites stayed green. No changes to public contracts, state schemas, schedules, deduplication, historical projections, executable references, workflows or dependencies.

## Four-pin recovery and equivalence

Used ignored .artifacts/r62 and an isolated WSL temporary tree. On Windows ran content check-canonical and government state restore against retained [5.19](revision-5.19-implementation.md) archive copies to new state files. All four restored files matched the saved restores. Debian used private copies of those inputs. For each pin export with --government-state, --build-status succeeded and a fresh --output directory, then government verify-publication with the same state and output. Repeat with the selected pair of flags, then omit both for rollback. SOURCE_DATE_EPOCH=1796299200, GITHUB_REPOSITORY=Razorsixfive/World.GOV and GITHUB_REF_NAME=main. This comparison clock predates recent government runs and is unsuitable for release.

| Revision and state commit | Cases / reports / decisions | References / receipts / pending | Windows files / bytes | Cross-OS exact / newline / identity |
|---|---|---|---|---|
| 25 · 7ff17d26bbc3a7acffb14e6df60df345eb6e106e | 47 / 105 / 105 | 47 / 5 / 4 | 353 / 1,782,315 | 77 / 274 / 2 |
| 26 · 04476619a978812b408ec2f3172a5ba6fae2c34c | 47 / 105 / 105 | 47 / 6 / 4 | 353 / 1,782,441 | 77 / 274 / 2 |
| 72 · 58a8b567f0082be202cea98e58829fdd9b3eb046 | 66 / 137 / 137 | 66 / 44 / 0 | 444 / 2,089,321 | 77 / 365 / 2 |
| 73 · 46396381a3fe442f7bbff202406fc24c903c3733 | 66 / 137 / 137 | 66 / 44 / 0 | 444 / 2,089,321 | 77 / 365 / 2 |

All 24 complete projections passed. Within each OS every relative path and byte matched across engine-only, external and rollback. Windows SHA-256 inventories also matched the retained pre-change exports. This includes graph order, routes, compiler data, diagnostics, translations and government projections. Across platforms only publicationId and the root apiV1Sha256 differed after in-memory newline comparison in manifest.json and api-v1/index.json. Each original chain verified independently. The 73 Windows publication ID was 1e4d210e6fbd74522b0f0d99a649496093c3003794fc0e96889f3cd30258db60. HistoryClient read it as two countries and 22 non-synthetic rows.

Rechecked every API row and compiler incident against authored identifiers, titles, dates, source lists, evidence labels and uncertainty, including compiler summaries. All 48 source titles and URLs matched. Counts remain 18 documented, two disputed, one uncertain and one interpretive. The sole API page digest was 323c5f19f2aab1e5dc9583b30e0e147b3f002c06cd71f0bb6193ddb7466999e9. No pending DE-REL proposal entered output. This verifies preservation, without extending historical approval.

## Portal and resource evidence

Reused the unchanged 5.19 Web shell with freshly selected 73 data. All 605 files and 18,979,288 bytes matched. Incident and timeline indexes measured 25,375 and 7,552 bytes. The local selection creates no persistent cache or extra browser requests. Windows pre-change exports took 2.03–2.18 s. Selected exports took 4.10–5.85 s and rollback 3.16–5.34 s under competing work. These are elapsed times including startup. Selection adds full validation before existing exporter checks.

Edge 159.0.4402.55 with Node 22.18.0 on loopback passed Test-InstitutionalPortal with canonical Pages, 60 route samples per locale at 14 sizes, 16 navigation sizes per locale, direct entry, keyboard focus, skip and return, translated menus, disclosure, history and fictional government journeys. No reported failures. The full harness used retained 4.3 and 4.5 data for older routes. Engineering mode passed both locales with 5.15 data, missing manifest recovery and safe labels. Navigation samples were 16–43 ms English and 15–30 ms Danish. Landing used three responses and registry readiness was 950 ms.

A separate quiet 73 run interleaved engine, selected, selected and engine exports at 2.097, 2.708, 2.723 and 2.193 seconds respectively. All hashes matched. Windows also validated both modes from the system temporary directory with absolute roots. A stale digest returned exit 1 and created no output.

### Seed 4202 comparison

Sequential Edge runs after all suites finished used the retained large synthetic fixture (200 countries, 10,000 incidents, graph 145b3a28c8, manifest 6,789 bytes) and the [existing throttling profile](../development.md#measure-browser-data-delivery). Times are milliseconds. Renderer peaks are bytes.

| Site and viewport | Timeline | Search | Peak |
|---|---:|---:|---:|
| 6.2 desktop 1440 × 900 | 921 | 1,058 | 323,878,912 |
| 6.2 constrained 390 × 844 | 6,270 | 7,978 | 310,824,960 |
| 6.2 constrained repeat | 5,100 | 6,201 | 307,167,232 |
| Retained 5.19 constrained control, same session | 4,903 | 6,837 | 311,988,224 |

The earlier [5.19](revision-5.19-implementation.md#matched-scale-sample) constrained result was 5,052 / 6,049 and its quiet repeat 4,452 / 5,507. The current first run was slower. The repeat and identical-site control vary in both directions. Search and timeline still made two requests each with 3,291,190 and 2,625,035 decoded bytes respectively. Keep R8 open. The browser has no selection code and this sample cannot establish a causal change.

## Exit

The [obligation register](revision-6-tracker.md) retains prior owners and actions. No Firefox or WebKit runner was found. Physical Android, iOS and spoken accessibility checks remain outstanding. Historical passage and licensing decisions, release approval, hosted controls and live recovery remain separate. No candidate CI or deployment evidence. No state branch mutation, commits, pushes, tags, merges, hosted configuration, workflow dispatch or publication. Stop at the [6.3 design and implementation handoff](revision-6.3-handoff.md).
