# Revision 6.3 · Offline content pack manager

13 December 2026 · [Master §10](revision-6.0.md#10-revision-63--content-pack-manager) · [Intake](revision-6.3-handoff.md) · [ADR 033](../architecture/ADR-033-content-packs.md) · [Commands](../development.md#local-content-packs) · [Obligations](revision-6-tracker.md) · [6.4 intake](revision-6.4-handoff.md)

## Candidate R6.3-local-1

World.GOV main began clean at 053be97e8c7a1217ce7e753170a081c570712ec1, the committed 6.2 candidate. Parent 8bc98e8f74fb6c8d588cc58b27562b0c5f4204b8 and cached origin/main c31385d15b44e7d102a3188a8d24c8589e3b61d5. HEAD unchanged. The starting non-docs digest 18d116025325c6d5add187b4d40bcc14b0c46add9abd0b9b5f49b3d63147323e matched the [prior report](revision-6.2-implementation.md). Final uncommitted engine candidate has 438 non-docs files, 2,796,088 bytes and checkout digest 1da57090a9f5e237514e20c2722bd173c9a674b2a3fa14890ed1f8fbae99db0f. Use the 6.1 algorithm over sorted tracked and nonignored untracked paths, excluding docs, with raw lowercase SHA-256, two spaces, path and LF per row. Hash the concatenated UTF-8 rows. The [detached descriptor](revision-6.3-pack.json) is separately pinned at 2b9658febbedde0ef20178bbf45d2065c1a00e1d914e15c08d6e399b1a5c4cb0 (1,921 bytes, LF).

World.GOV.Content main remains unborn, no remote, same 19 untracked files, 39,813 bytes and bfcb3ef1b8feb0a3b8d336162f9a3f7b558a6ddb6ded4b7299d1f0f216dc01b6. The [inventory](revision-6.2-inputs.txt) matched f19b46497ef6797d231ebc701946ad8cabba1bd410a70987a848d87666e384e4. Local version 1.0.0 only. Retained MIT notice, contribution and security instructions reviewed. Third-party rights, attribution, independent review and any redistribution remain with C1. Used the existing private comparison copy without asserting a rights-cleared release. World.GOV.Experiments remains empty without Git identity. No sibling edits or dependencies.

## Implementation boundary

The engine owns the descriptor reader, one-slot manager, CLI, staging protection, tests and guidance. Existing EditorialSelection captures the only accepted inventory, ContentCatalog shares its validated load, and the unchanged exporter consumes the result. No new dependency, schema replacement, implicit activation, browser code, historical changes, government authority, persisted state format or workflow changes. No archive ingestion, remote acquisition, multi-owner composition, migration or profile resolution. See ADR 033 for limits and recovery.

[Pack tests](../../tests/World.GOV.Tests/EditorialSelectionTests.Packs.cs) exercise a changed synthetic standard, detached inventory, Git object proof, tampered checkout with recomputed inventory, unknown or duplicate members, malformed metadata, unsupported owners, dependencies and versions, paths, integrity, budgets, lock contention, partial stores, stale selection, offline reuse, failed activation and rollback. The Git test uses an in-memory synthetic commit body and independently calculated LF reference tree 97d691150833421d0d43b78332d577825ff503ac. No repository commit was created. [Shared intake tests](../../tests/World.GOV.Tests/EditorialSelectionTests.cs) cover linked roots and hard links, hidden fixtures, extensions, case variants, schema and state injection. [MCP process tests](../../tests/World.GOV.Tests/McpProcessTests.Drafts.cs) exercise staging in both directions, reserved empty stores and linked directories. No new MCP tools.

## Recovery inputs

Use the retained local 5.19 archive copies with content check-canonical and government state restore to fresh isolated state files. Windows restored bytes matched the saved restores. Debian received copies. With SOURCE_DATE_EPOCH=1796299200, GITHUB_REPOSITORY=Razorsixfive/World.GOV and GITHUB_REF_NAME=main run export with --build-status succeeded, --government-state and new --output, then government verify-publication with that data and state. Repeat per pin for engine, explicit pack and engine recovery. The comparison clock predates recent government runs and is unsuitable for release.

| Revision and retained state pin | Cases / reports / decisions | References / receipts / pending | Windows files / bytes |
|---|---|---|---|
| 25 · 7ff17d26bbc3a7acffb14e6df60df345eb6e106e | 47 / 105 / 105 | 47 / 5 / 4 | 353 / 1,782,315 |
| 26 · 04476619a978812b408ec2f3172a5ba6fae2c34c | 47 / 105 / 105 | 47 / 6 / 4 | 353 / 1,782,441 |
| 72 · 58a8b567f0082be202cea98e58829fdd9b3eb046 | 66 / 137 / 137 | 66 / 44 / 0 | 444 / 2,089,321 |
| 73 · 46396381a3fe442f7bbff202406fc24c903c3733 | 66 / 137 / 137 | 66 / 44 / 0 | 444 / 2,089,321 |

Windows reproduced the retained SHA-256 inventories, including government projections, diagnostics, translations, graph and compiler. Its 73 publication ID was 1e4d210e6fbd74522b0f0d99a649496093c3003794fc0e96889f3cd30258db60. HistoryClient read two countries and 22 non-synthetic rows. The incident page SHA-256 was 323c5f19f2aab1e5dc9583b30e0e147b3f002c06cd71f0bb6193ddb7466999e9. Compared identifiers, titles, countries, source references, dates, uncertainty, evidence status and compiler historical summaries with authored inputs. All 48 source titles and URLs matched. Preserved 18 documented, two disputed, one uncertain and one interpretive case. No proposed DE-REL edge appeared. This checks preservation only.

## Resource probes

The local DE cache contains twelve data files totaling 35,175 bytes and the 1,921-byte descriptor. Debian exercised SIGINT after observing a pending installation in a disposable store with an exactly 2 MiB synthetic payload padded with JSON whitespace. Exit 1 left only the empty lock. Retry succeeded at 2,098,950 installed bytes including its compact descriptor. One more payload byte returned exit 1. Descriptor tests accept 16,384 bytes and reject 16,385. Tests also reject excess JSON values, objects, file size and depth. Measured Windows four-pin CLI export times including startup were 1.913–2.074 s engine, 2.482–2.737 s selected and 1.908–2.052 s after disable. Selection rehashes and validates before existing export checks.

## Portal

Reused the retained Windows shell with the new pack export for revision 73. All 605 files and 18,979,288 bytes matched the verified 5.19 site. Incident and timeline indexes measured 25,375 and 7,552 bytes. The local Edge 159.0.4402.55 harness with Node 22.18.0, canonical Pages mode and retained 4.3 and 4.5 data passed 60 route samples per locale at 14 sizes, library, postmortem, museum, historical and fictional government journeys, including legacy fallbacks. Landing made three data requests. Registry readiness measured 1,059 ms. Navigation mode checked direct entry, keyboard focus and return, skip link and translated menus at 16 sizes per language. Menu samples were 13–67 ms English and 11–41 ms Danish. Engineering mode passed both locales at 14 sizes including missing manifest recovery, safe labels and retained 5.15 data. No independent Firefox or WebKit runner found. Spoken output and physical Android and iOS protocols remain outstanding.

## Verification method and corrections

SDK 10.0.404. Windows used the root commands in [AGENTS.md](../../AGENTS.md). Debian WSL used a temporary checkout-byte tar of tracked and nonignored new files, fresh package directory and local feeds with restore audit off, Release build --no-restore and the same test and validate arguments. Loaded the sibling tar only after standalone validation. A separate retained 6.2 snapshot first passed engine-only, selected and fallback validation without relying on sibling discovery. Two Python engineering tests passed on Windows.

The first WSL invocation was denied in the sandbox and inline shell quoting failed on retry. A separate local script succeeded. The sandbox Windows build exited without diagnostics and the host SDK succeeded. The first test compile used spread syntax outside collection expressions. After correction a focused run failed 15 of 35 because the temp-name filter rejected system-generated dots and the aggregate test padded Unicode characters instead of bytes. Fixed both, reran 35 successfully and added the synthetic Git case. Final argument guards reject null pins on mutation or use and empty descriptor names. Repeated all four selected Windows export comparisons after those guards. No release or workflow changes.

## Final local gates

| Platform | Release warnings / errors | Application including MCP processes | Analyzers | Failed / skipped |
|---|---|---|---|---|
| Windows | 0 / 0 | 366 | 16 | 0 / 0 |
| Debian WSL | 0 / 0 | 366 | 16 | 0 / 0 |

Both platforms passed full validation of two countries, 22 incidents and 48 registered sources with standalone, 6.2 and pack inputs. Solution coverage includes existing schema, fallback, malformed data, historical compatibility, old optional manifests, scheduler, deterministic replay, archive recovery and staging checks. Windows transitive NuGet audit reported no known vulnerable packages across nine projects. No new persistence or migration path.

All 24 engine, pack and recovery projections verified, with identical relative paths and raw bytes within each platform. Debian also exercised engine-only export while a slot was enabled, then validated after disable. Cross-platform comparison of each selected pin yielded 77 exact matches and either 274 (25 and 26) or 365 (72 and 73) newline-only differences. After in-memory newline comparison only manifest.json and api-v1/index.json differed in publicationId or apiV1Sha256. Each original API chain verified separately. Never combine raw artifacts across platforms.

A quiet Windows 73 sequence measured engine, pack, pack and engine at 2.194, 2.994, 2.863 and 2.283 seconds. Peak process working sets sampled every 25 ms were 80,060,416, 86,216,704, 85,876,736 and 78,872,576 bytes. All four inventories matched. Local logs and disposable comparison scripts are under ignored .artifacts/r63. Reproduce with the commands and named inputs above.

## Matched browser scale and exit

Sequential Edge runs after the other suites used the retained large seed 4202 fixture, 200 countries and 10,000 incidents, graph 145b3a28c8 and the [existing constrained profile](../development.md#measure-browser-data-delivery). Times are milliseconds and renderer peaks are bytes.

| Viewport | Timeline | Search | Peak |
|---|---:|---:|---:|
| Desktop 1440 × 900 | 913 | 1,160 | 317,313,024 |
| Constrained 390 × 844 | 4,920 | 5,797 | 303,112,192 |
| Constrained repeat | 4,586 | 6,130 | 307,228,672 |

The [6.2 repeat](revision-6.2-implementation.md#seed-4202-comparison) measured 5,100 and 6,201 ms. Keep R8 open given sample variation and the unchanged shell. The large fixture is outside the trial pack budget and remains isolated from historical output.

**Verified locally only.** [The tracker](revision-6-tracker.md) retains all prior owners and outstanding actions. No candidate CI, production verification, live state writes, commits, pushes, merges, tags, remote creation, hosted changes, publication, workflow dispatch or deployment. Stop at the [6.4 architecture and implementation handoff](revision-6.4-handoff.md).
