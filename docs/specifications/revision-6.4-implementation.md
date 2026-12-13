# Revision 6.4 · Content profiles and dependency resolution

13 December 2026 · [Master §11](revision-6.0.md#11-revision-64--content-profiles-and-dependency-resolution) · [Intake](revision-6.4-handoff.md) · [Decision](../architecture/ADR-034-content-profiles.md) · [Commands](../development.md#locked-content-profiles) · [Obligations](revision-6-tracker.md) · [6.5 intake](revision-6.5-handoff.md)

## Local candidate R6.4-local-2

World.GOV main began clean at ddf454a05c287af79ddc72c423c52ea5ba786a1a, parent 053be97e8c7a1217ce7e753170a081c570712ec1. Cached origin/main remains c31385d15b44e7d102a3188a8d24c8589e3b61d5. The 438-file, 2,796,088-byte non-docs digest 1da57090a9f5e237514e20c2722bd173c9a674b2a3fa14890ed1f8fbae99db0f matched [6.3](revision-6.3-implementation.md). HEAD unchanged. Final uncommitted candidate has 440 such files, 2,818,189 bytes, SHA-256 bdada8a8765d4805b67580f3920068904b837b38de2bfe309b95bcabd22e8de5. As in 6.3, sort tracked and nonignored untracked paths, exclude docs, hash raw files, then hash UTF-8 rows of lowercase digest, two spaces, path and LF. The [production plan](revision-6.4-production.json) and [development plan](revision-6.4-profile.json) are separately pinned by their resolved locks below.

World.GOV.Content main now has local commit 47db485413cd8be3376a1e21401e7f2906f680c2, clean at entry and exit, no remote. Same 19 checkout files, 39,813 bytes and bfcb3ef1b8feb0a3b8d336162f9a3f7b558a6ddb6ded4b7299d1f0f216dc01b6. The 12-file editorial inventory matches f19b46497ef6797d231ebc701946ad8cabba1bd410a70987a848d87666e384e4. [Descriptor](revision-6.3-pack.json) 2b9658febbedde0ef20178bbf45d2065c1a00e1d914e15c08d6e399b1a5c4cb0 still declares local version 1.0.0. Reviewed local contribution, rights and security guidance. No new grants or distribution approval. World.GOV.Experiments remains empty without Git identity. Neither sibling was edited.

## Acceptance and compatibility

[ContentProfiles](../../src/World.GOV.Tooling/ContentProfiles.cs) resolves a closed graph of both country owners and optional inline reference collections. A single DE override reuses the 6.3 reader, editorial capture, Git proof and validators. Read observations use CatalogReadSnapshot. Strict profile format 1 is separate from unchanged pack format 1 and record v1. One candidate per ID, exact or compatible caret requirements, dependency-first order and bounded shared-subgraph traversal. Reference membership checks actual manifest ownership. Collections add no historical records. [CLI](../../src/World.GOV.Cli/ContentCommand.cs) operations are explicit. No lock discovery, implicit writes, active slot inference, package changes, hosted integration, production workflow changes, migration, MCP tools, browser code or laboratory dependencies.

[Regression coverage](../../tests/World.GOV.Tests/EditorialSelectionTests.Profiles.cs) exercises permuted input, optional absence and presence, ranges, exact pins, missing dependencies, cycles, incompatible schemas and engines, conflicting owners, ambiguity, unreachable references, bounds, duplicate JSON, cancellation, stale inputs, profile separation and lock tampering. All previews require revalidation. Production refuses external and unpinned catalogs. The existing synthetic markers, validator, fixture runner, exporter and government boundary stay in place. No persistence change. The lock covers authored inputs. Match executable, government configuration, build environment and state separately.

| Lock over retained checkout bytes | Bytes | SHA-256 on Windows and Debian |
|---|---:|---|
| Development override | 1,175 | 3dbf177b2918e1e878ddfc87d45138e8d1904ffa2da281881bd272225b9f629b |
| Production rehearsal | 630 | dd930dee3b336255c1ed319f7ac182555afa49ccaddff22a4207e4c3ebbdc912 |

The main comparison uses the 6.3 local descriptor deliberately. Separately, extracted all 19 committed blobs via Git into a private copy and supplied the raw commit body and exact revision to a temporary descriptor. An initial nested source was rejected as required. With disjoint engine and source directories, the LF engine archive and committed Content produced a valid development lock 3e26840054be538cf08bbb6558a3d22ba1245ea59bb0d88b29841c893b4af90f. Replaying that proof on the clean worktree failed because guidance files differ in line endings. Commit identity never substitutes for raw data or review.

## Reproduction and recovery

Windows used SDK 10.0.404 and the three root commands in AGENTS.md. The sandbox build failed without diagnostics. The host SDK succeeded. Debian WSL used the same SDK with a fresh checkout-byte tar, new package directory, local cached feeds, audit disabled on restore, Release build --no-restore, then the same test and validate arguments. Added a Content copy only after standalone validation. First reproduced the retained 6.3 baseline on Debian, 382 tests, explicit 6.2 validation, installed pack and standalone exports with and without selection across all four pins. Rechecked offline inspect, install, enable, selection and disable with disposable slots. No dependency on installed selection in profile resolution.

Use [the retained state pins and clock](revision-6.3-implementation.md#recovery-inputs). Windows checked canonical archives and restored into fresh isolated files matching previous restores. Debian used identical copies. Set SOURCE_DATE_EPOCH=1796299200, GITHUB_REF_NAME=main and GITHUB_REPOSITORY=Razorsixfive/World.GOV. Run standalone export and both locked profiles with --build-status succeeded, --government-state and new outputs. Verify each with government verify-publication. The historical comparison clock is unsuitable for release.

| Revision | Cases / reports / decisions | References / receipts / pending | Windows files / bytes |
|---|---|---|---|
| 25 | 47 / 105 / 105 | 47 / 5 / 4 | 353 / 1,782,315 |
| 26 | 47 / 105 / 105 | 47 / 6 / 4 | 353 / 1,782,441 |
| 72 | 66 / 137 / 137 | 66 / 44 / 0 | 444 / 2,089,321 |
| 73 | 66 / 137 / 137 | 66 / 44 / 0 | 444 / 2,089,321 |

All 24 projections passed within-platform path and byte comparisons including graph, compiler, diagnostics, translations and fictional government projections. Across platforms each pin had 77 exact matches and either 274 or 365 newline-only differences. After newline comparison only manifest.json and api-v1/index.json differed in publicationId or apiV1Sha256. Each original API hash chain verified separately. Never combine raw outputs across platforms. HistoryClient read Windows 73 publication 1e4d210e6fbd74522b0f0d99a649496093c3003794fc0e96889f3cd30258db60 with two countries and 22 non-synthetic rows. Matched incident IDs, dates, titles, countries, source references, evidence and uncertainty against authored records and compiler summaries. Preserved 18 documented, two disputed, one uncertain and one interpretive case. All 48 source titles and URLs matched. No DE-REL proposal appeared. Passage review remains separate.

## Corrections and additional checks

The first candidate f145151ef3628089042cd6f694a51b57b81f12712f8f1e41e126774eb0679733 passed 383 application and 16 analyzer tests per OS. A clean Windows Git conversion yielded a third raw read set. Added that pin and a positive optional-collection test with a 0.x range conflict. Repeated the gates. The first LF archive probe omitted docs/community and failed validation. Using complete tracked inputs from ddf454a, core.autocrlf=false and true produced valid production locks 900d6ff7736d20061feee0b1a41fec20a59708589fff24be51dfdcbaeb5ab758 and 937ec4ae4edd4f0ea73152c584432dc36c9803afa324a72c3ee5e7d656eb0e38 respectively. Both refused the retained mixed checkout lock and rejected an extra newline in a copied standard at resolution. One final Windows production preview hit access denied on a stage under the sandbox. No partial output remained. All four passed again on the host. The transitive NuGet check could not resolve the feed in the sandbox. The host audit reported no known vulnerable packages across nine projects. Two Python engineering tests passed.

A Debian process probe sent SIGINT after observing a new profile export stage. Exit 1, no new stage or destination remained, and the same production lock validated on retry. With seed 64, five shuffles of a 16-node graph with 48 edges and a 32,768-byte plan produced identical 4,689-byte locks. An extra input byte failed. These probes used the first candidate with identical resolution and staging logic. Trial ceilings and cleanup assumptions are recorded in ADR 034.

## Browser verification

Used the retained 5.19 shell with the new Windows development preview at revision 73. All 605 files and 18,979,288 bytes matched the verified site. Edge 159.0.4402.55 exited before the private pipe checks, including retries with native and versioned paths. Used the retained Google Chrome for Testing headless shell 158.0.8127.107, Node 22.18.0, loopback and the unchanged Test-InstitutionalPortal.mjs. Canonical Pages mode with retained 4.3 and 4.5 data passed 60 route samples per language at 14 sizes, library, postmortem, museum, history and fictional government journeys. Three landing responses, registry ready in 1,685 ms under load. Keyboard navigation, direct entry, skip link, focus return and translated menus passed at 16 sizes per language. Menu samples were 10–29 ms English and 12–24 ms Danish. Engineering mode passed 14 sizes per language, safe labels, absent manifest recovery and retained 5.15 data. No independent Firefox or WebKit runner found. Spoken output and physical Android and iOS checks remain outstanding.

## Final gates and resource measurements

| Platform | Release warnings / errors | Application including MCP processes | Analyzers | Failed / skipped |
|---|---|---|---|---|
| Windows | 0 / 0 | 384 | 16 | 0 / 0 |
| Debian WSL | 0 / 0 | 384 | 16 | 0 / 0 |

Both platforms passed complete authored validation of two countries, 22 incidents and 48 registered sources. Suite coverage includes historical and schema compatibility, optional manifests, malformed inputs, locale fallback, deterministic replay, scheduler, archive recovery and staging. Final Windows locked runs reproduced the first candidate exports. Debian repeated all three modes. Local evidence only. No migration or IPC change calls for a migration or laboratory runtime test.

Sequential Windows revision 73 exports with process startup, matching state, identical data and no concurrent suites measured as follows. Peak working sets were sampled every 25 ms. Locked paths perform selection and validation before the existing exporter checks.

| Mode | Milliseconds | Peak bytes |
|---|---:|---:|
| Standalone | 2,133 | 77,348,864 |
| Development override | 3,028 | 87,588,864 |
| Production rehearsal | 3,114 | 89,202,688 |
| Standalone recovery | 2,577 | 80,740,352 |

The first scale invocation inherited engineering mode and timed out expecting a Danish engineering heading on the older synthetic data. Discarded that mixed run. Ran [the isolated seed 4202 comparison](../development.md#measure-browser-data-delivery) in a fresh process with the retained large fixture of 200 countries and 10,000 incidents. The fixture never entered an authored profile.

| Chromium viewport | Timeline ms | Search ms | Peak renderer bytes |
|---|---:|---:|---:|
| Desktop 1440 × 900 | 879 | 1,111 | 350,040,064 |
| Constrained 390 × 844 | 5,035 | 6,258 | 327,012,352 |
| Constrained repeat | 4,474 | 5,682 | 323,665,920 |

Timeline and search used two requests each, respectively 2,625,035 and 3,291,190 decoded bytes on the first desktop and constrained runs. Browser versions differ from the 6.3 Edge series. Retain R8 without attributing timing differences to content resolution.

**Verified locally only.** The [persistent review](revision-6-tracker.md#64-obligation-review--13-december-2026) retains the outstanding maintainer actions. No candidate CI, production state writes, commits, pushes, merges, tags, remote setup, hosted changes, publication, workflow dispatch or deployment. Stop at the [6.5 architectural and implementation handoff](revision-6.5-handoff.md).
