# Revision 6.5 · Schema migration, backup and recovery

13–14 December 2026 · [Master §12](revision-6.0.md#12-revision-65--schema-migration-backup-and-recovery) · [Intake](revision-6.5-handoff.md) · [ADR 035](../architecture/ADR-035-content-migration.md) · [Operator procedure](../development.md#offline-pack-migration-and-recovery) · [Persistent tracker](revision-6-tracker.md)

## Local candidate R6.5-local-3

Engine main began clean at 12882d3cfc8ee2e09454e08c2cd71460606a8f50, parent ddf454a, cached origin/main c31385d. Recomputed the [6.4 raw checkout fingerprint](revision-6.4-implementation.md) before editing. The same 440 non-docs files and 2,818,189 bytes matched bdada8a8765d4805b67580f3920068904b837b38de2bfe309b95bcabd22e8de5. The uncommitted candidate on that HEAD has 442 non-docs files, 2,834,770 bytes and 03db1ae011c371e38779229a8d78eb56a3b4dab6451be9c9c798e66337b79819.

Content main remains clean at 47db485413cd8be3376a1e21401e7f2906f680c2 with no remote, version 1.0.0, 19 files and raw digest bfcb3ef1b8feb0a3b8d336162f9a3f7b558a6ddb6ded4b7299d1f0f216dc01b6. Reviewed its instructions, contribution, rights and security guidance. The local descriptor makes no Git tree claim. No new grants, distribution rights or editorial approvals. Experiments remains empty without Git identity. No sibling writes or dependencies.

## Scope and reproduction

The real [6.3 descriptor](revision-6.3-pack.json) and [6.4 development plan](revision-6.4-profile.json) exercise the aggregate-to-explicit schema change. Both record and Content versions remain unchanged. See [migration tests](../../tests/World.GOV.Tests/EditorialSelectionTests.Migrations.cs) for the copied fixture, unsupported versions, ambiguity, stale plan, stale lock, contention, cancellation, recovery, guidance corruption and idempotence. The initial focused Windows run passed 59 of 60. The new assertion had included a synthetic LICENSE in the 12-file editorial pin. Corrected the test to check that pin separately and verify all guidance in the backup.

| Input or result | Raw SHA-256 or named inventory digest |
|---|---|
| Editorial inventory | f19b46497ef6797d231ebc701946ad8cabba1bd410a70987a848d87666e384e4 |
| Backup bundle under ADR 035 | dff649c72708e62a422c31d4a10636804c4f2bcece0d9abeaaf764c33b38c115 |
| Original descriptor | 2b9658febbedde0ef20178bbf45d2065c1a00e1d914e15c08d6e399b1a5c4cb0 |
| Proposed descriptor | 117e97c93ed3fb680392041574c45babee10898f5f5bcbfbf5980f71d45ded4c |
| Original plan | 84566d7daef2c842a615ef0a8c52bb7d63ec92a41edd55d9c6ec6ee25df22d67 |
| Proposed plan | e0981537977c3cd5ab85ef6b1b2ba8abd90425dd3d7f6f4610d3eaf5f670f095 |
| Original development lock | 3dbf177b2918e1e878ddfc87d45138e8d1904ffa2da281881bd272225b9f629b |
| Explicitly resolved proposal | 18980ebd34e0d5f9d79f25ddc0bfe582ae774397c11761f593549a1ecaf5c715 |
| Engine production rehearsal | dd930dee3b336255c1ed319f7ac182555afa49ccaddff22a4207e4c3ebbdc912 |

The proposal is 1,175 bytes and differs only in the descriptor pin. Preserve its final LF. Use the same raw checkout for replay. Repeated the production reader on separate copies of the retained LF and autocrlf inputs. Both reproduced the [6.4 locks](revision-6.4-implementation.md#corrections-and-additional-checks), rejected the mixed checkout lock and refused a one-newline standard change. No normalization or pin expansion.

## Verification method

Used SDK 10.0.404. Windows ran the three root AGENTS.md commands. The first sandbox build exited unsuccessfully without diagnostics. The host build succeeded. Debian WSL used separate fresh checkout-byte archives before and after the change, an initially fresh package home, its local cache on the final repeat and only cached feeds with restore audit disabled. Release build with --no-restore, full solution tests with --no-build and full validation preceded adding the independent Content copy. The clean baseline passed 384 application and 16 analyzer tests and all five original modes on each of four pins.

Use the [6.3 recovery inputs](revision-6.3-implementation.md#recovery-inputs) and [6.4 clock, environment and counts](revision-6.4-implementation.md#reproduction-and-recovery). Check canonical archive copies and compare fresh Windows restores byte-for-byte to prior restores. Use matching immutable copies on Debian. For each of 25, 26, 72 and 73 compare local exports with --build-status succeeded and --government-state, fresh destinations and government verify-publication. Compare relative paths and raw bytes independently within each OS. Compare semantic rows and verify each platform’s own API chain before classifying newline differences. Keep the historical build clock out of releases.

## Faults and corrections

R6.5-local-1 (df9eae0b578e44c1181f1b454c8bb3bb1eb1f19deafc0db1673d7c69812c4de9) passed 390 application and 16 analyzer tests per OS. Two Windows profile exports encountered access denied on separate temporary directory renames. No destination or stage remained for either failed attempt. Repeating the upgraded selection in a fresh store and the pending production previews succeeded. This behavior was also seen in 6.4. No replacement writes or automatic permission changes. A Python-generated temporary name with an underscore correctly failed the store policy. Use alphanumeric GUIDs.

On Debian an initial staged guidance corruption failed as expected, but a repeat returned success after the validator captured its snapshot. The final implementation additionally walks the entire staged file set after validation and compares raw bytes just before rename. This narrows the interval for undetected changes. A private quiescent directory is still required. R6.5-local-2 exposed a Windows forward-slash versus native separator difference in the new comparison. The Windows recovery test failed and the process probe reproduced it. An overlapping build hit the testhost file lock. Stopped the obsolete failing Windows test run, resolved staged keys to native absolute paths and rebuilt. The portable keys used for hashing are unchanged. Recreated disposable inputs after WSL temporary storage expired. Retain protected originals outside temporary stores.

### Repeatable process checks

Use a private Linux temp store per check with the example inputs, the pinned old lock and reviewed digest above. Start apply as a child. Wait for backup to appear and pending-*/data/LICENSE in the second stage, with a 45-second bound. For cancellation send SIGINT. For hard termination send SIGKILL and check that another apply refuses the interrupted store. For corruption pause the child after 150 ms using SIGSTOP, replace only the isolated pending LICENSE bytes with ASCII changed, then resume with SIGCONT. Check nonzero exit, absence of view and unchanged source bytes. Only the hard stop should strand a pending directory. Restore the complete backup separately into a new private store after each failure and compare all files. Never perform fault injection on an authored checkout or canonical state.

## Historical, publication and browser comparisons

The Windows standalone, explicit 6.2 selection, installed and enabled 6.3 pack, locked development override and locked engine production rehearsal all matched at each state revision. The engine-only and installation operations used the first candidate. The later fix is confined to private migration output checks. A local profile export hit a transient directory access error in each of the initial upgrade and production series as recorded above. The successful Windows outputs have 353 files at revisions 25 and 26 (1,782,315 and 1,782,441 bytes), and 444 at 72 and 73 (2,089,321 bytes each). This includes graph, compiler, diagnostic, translation and fictional government projections. HistoryClient read the upgraded revision 73 site, publication 1e4d210e6fbd74522b0f0d99a649496093c3003794fc0e96889f3cd30258db60, two countries, 22 non-synthetic rows.

Reused the retained 5.19 shell and Windows upgrade 73 data. The 605 files and 18,979,288 bytes matched the verified site. Two Python engineering tests passed. Chrome for Testing headless shell 158.0.8127.107, Node 22.18.0 and Test-InstitutionalPortal.mjs used loopback, canonical Pages mode and the retained 4.3, 4.5 and 5.15 data sets described in 6.4. The earlier candidate produced the data for browser tests. No browser code changed. Both languages passed 60 route samples at 14 sizes, library, postmortem, museum, visitor and fictional government journeys. Three landing responses, registry map ready at 1,011 ms under load. Keyboard and direct navigation, skip link, focus return and translated menus passed at 16 sizes per language. Menu samples were 9–22 ms English and 10–19 ms Danish. Engineering checks covered 13 disclosures and 14 sizes per language, safe labels, absent manifest and legacy recovery. No spoken or physical device review.

## Final verification · 14 December 2026

R6.5-local-3 matched the recorded checkout fingerprint at closeout. Both Release builds had zero warnings and errors. Each platform passed 390 application tests including MCP process and migration coverage, 16 analyzer tests and full validation of two countries, 22 incidents and 48 registered sources. The final Debian probe returned 1 for cancellation and each of three late LICENSE changes. All three diagnostics identified data/LICENSE. SIGKILL returned −9 and left a detectable stage. Reuse was refused. All five independent restores matched their backups with no exposed failed view or source change. Normal apply and restore also passed on both platforms. Repeat dry runs agreed, the proposed digest matched across platforms and every original data and guidance file survived.

All seven modes matched at all four pins within each platform. For Debian the upgraded and restored previews matched the archived standalone-equivalent development outputs from the clean baseline. The final Debian five-mode run separately matched its standalone exports. Windows upgraded, restored and standalone outputs matched. The API index and page digest checks, incident and compiler identities, dates, source references, original source titles and URLs, evidence and uncertainty checks passed on both platforms. The 18 documented, two disputed, one uncertain and one interpretive cases remain unchanged. No pending DE relationship was admitted. Each cross-platform comparison had 77 identical files and either 274 or 365 newline-only differences. After newline comparison only manifest.json and api-v1/index.json differed, limited to publicationId and apiV1Sha256. Keep raw platform chains separate.

The first Linux HistoryClient call used --no-build after only the solution build. The separate example executable was missing. Restored and built examples/HistoryClient directly against the same candidate using the offline SDK and cached feeds. It read the verified Debian revision 73 export as 6e7e2593654dca503a7e8901ad759db6fd430d01ee2c43296f9f8161058cfc87 with two countries and 22 non-synthetic rows. All 1,594 files across four Debian development previews matched their clean baseline copies byte-for-byte. The final Windows upgrade 73 data matched the complete browser input tree.

### Resource observations

One sequential Windows CLI sample with the same old development inputs, startup included. Sampled process peak working set at 25 ms intervals. These are local observations, independent of the input limits in ADR 035.

| Operation | Elapsed ms | Peak bytes |
|---|---:|---:|
| Locked profile validation | 2,493 | 74,555,392 |
| Migration dry run | 2,353 | 74,010,624 |
| Apply including backup | 4,532 | 85,835,776 |
| Restore to fresh store | 3,449 | 82,522,112 |

The matched 200-country seed 4202 scale fixture used the retained browser and shell. Timeline and search each used two requests and decoded 2,625,035 and 3,291,190 bytes respectively on all three runs.

| Viewport | Timeline ms | Search ms | Renderer peak bytes |
|---|---:|---:|---:|
| Desktop 1440 × 900 | 951 | 1,134 | 361,680,896 |
| Constrained 390 × 844 | 4,996 | 6,120 | 318,668,800 |
| Constrained repeat | 6,953 | 6,192 | 318,341,120 |

Compared with [6.4](revision-6.4-implementation.md#browser-verification), the second constrained timeline was slower despite identical data. Preserve R8 for further matched measurements. No causal inference or new budget follows.

**Verified locally only.** See the [obligation review](revision-6-tracker.md#65-obligation-review--14-december-2026) and [6.6 handoff](revision-6.6-handoff.md). No commits, pushes, merges, tags, remote setup, hosted changes, candidate CI, canonical writes, publication, workflow dispatch or deployment. Stop at planning for 6.6.
