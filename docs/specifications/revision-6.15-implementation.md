# Revision 6.15 · Institutional Chaos Engineering

15 December 2026 · [Master §22](revision-6.0.md#22-revision-615--institutional-chaos-engineering) · [Intake](revision-6.15-handoff.md) · [ADR 047](../architecture/ADR-047-institutional-chaos.md) · [Reproduction](../institutional-chaos.md)

## Candidate and safeguards

World.GOV main began clean and remains uncommitted on e3fd39bd66cd6b81c115191b017f1efb316cde3f, five ahead of origin/main, one worktree. Outside docs, 489 files, 3,214,473 bytes, SHA-256 e34517ceddb2fbad7224c0e5a5ad1ccf4915334a98a98984b789f2155496f1e5. Sort tracked and nonignored untracked paths outside docs ordinally. Hash the raw bytes of each file. Hash UTF-8 lines containing the lowercase SHA-256, two spaces, path and LF. Engineering separately fingerprints the complete tree including documentation.

World.GOV.Content main stayed clean at 47db485413cd8be3376a1e21401e7f2906f680c2 with one worktree and no remote. Its 19 files measured 39,813 bytes and SHA-256 bfcb3ef1b8feb0a3b8d336162f9a3f7b558a6ddb6ded4b7299d1f0f216dc01b6. World.GOV.Experiments remained empty and uninitialized. No sibling writes, new package, dependency edge, registration, persistent contract, production switch, public route or historical edit.

Read-only hosted review found repository 1451890424, owner 71066423, admin access, one collaborator, zero rulesets and unprotected main d04dc63b6b6e29453c3da6cf4e3cccb513b99a35 and government-state 43f2e3cefa6d2455cf8cfd4461a75703a8bc5bdc. Actions permits all without enforced SHA pins, defaults to read and cannot approve PRs. Private vulnerability reporting is off. Pages permits main with admin bypass. Observed Pages success belongs to hosted main. The [existing operator requirements](revision-6-tracker.md#inherited-obligations) remain open. No candidate CI, production mutation, dispatch, publication, deployment or new participation.

## Fictional results

The [regressions](../../tests/World.GOV.Tests/InstitutionalChaosTests.cs) operate on disposable catalogs with production switches off. The opening operation always runs. Receipt expectations come from uninterrupted execution. Restored paths delivered each expected receipt once. The engine retained the original pending message through each hold. Time measures dispatch, independent of the event's authored timestamp.

| Trial | Control / sustained / restored deliveries | Direct holds / downstream decisions | Catch-up from first hold |
|---|---|---|---|
| efficiency-reform | 10 / 2 / 10 | 1 / 7 | 3 days |
| bootstrap | 5 / 2 / 5 | 3 / 0 | 3 days |
| contractor-hot-swapping | 11 / 3 / 11 | 1 / 7 | 3 days |

In reform, withholding MFA funding left a single pending item but eight missing decisions. DOJ and later recipients depended on the funding receipt. The restored path dispatched funding on day three and finished on day four. The office reached administrative resolution with 2,000 allocated and the problem still unsolved. A shorter horizon ending on day three missed catch-up.

In bootstrap, one remaining DIA dispatch permit allowed a second investigation and held three. Four permits left no exposure. In a separate synthetic bootstrap, two additional registered seeds targeting MFA and BPA created simultaneous DIA and MFA demand. Reciprocal clearance rules blocked both. BPA continued and its scheduled funding work joined the queue on day one. Six messages remained in the sustained deadlock. Removal on day three allowed drain. The synthetic conditions have no authority over authored policy.

In procurement, a sustained MFA interruption left zero allocated and a reported overrun of 2,500. After restoration, 2,000 was allocated and the reporting baseline rose from 2,000 to 4,500. The reported overrun became zero. Spending remained 4,500, the original overrun remained 2,500 and the hospital was incomplete throughout. No economic ledger inference. No sustained trial establishes permanent loss.

## Replay evidence

Use the candidate above, Windows Release Tooling a8b1dd7f-d9b6-451c-9476-eddeecf758e2 and Core 9a79a036-af11-46e5-b25c-8df205d379aa. Reference profile, no lock, protocol 1/1/1, content 2c19dc89679eb6cefc7e57cda602f7066f6eb68e1ec6a68c0d0e2bdd018a5e0e, capabilities ed58546284d4de4319c241484d21ca60eea53d62789beeffa829250625810bc6. ChaosPlan v1 defaults, seed 4202, step limit 64, restore day 3, horizon 10. Use MFA Unavailable from day 1 for reform and day 0 for procurement. Use DIA Capacity from day 0 with one permit for bootstrap.

| Trial | Operations across six episodes | Report bytes | SHA-256 |
|---|---|---|---|
| efficiency-reform | 44 | 23,377 | 56a3aa09cbd0ae05c55b73c5271b82732d8bc27d2e261f0c8479f79a924701f5 |
| bootstrap | 24 | 17,472 | 6775328b0bcd35562f709607e324911e57a9a787d3e3ba3f4d703b8e80ba9e9f |
| contractor-hot-swapping | 50 | 26,389 | 5624da05769540b65434c8784e0cbe8504b28341541c05958973a98a64c142c5 |

Each digest matched in a second process. Two-core affinity, elapsed 7,773–15,625 ms excluding startup and initial identity lookup, largest observed process peak 98,152,448 bytes during concurrent verification. No hard quota or scaling claim. Separate technical checks cover cancellation, malformed windows, unsupported version, registration drift, invalid targets, trace size, operation limits, ordinary replay parity and direct engine accounting. A rejected call produces no fictional outcome.

## Solution and recovery

The first sandboxed Windows build exited unsuccessfully with no diagnostics. An outside-sandbox build passed, then 11 targeted chaos and Red Team cases passed. Added an independent phase and receipt check before the full runs. Final Windows and Debian Release builds had zero warnings and errors. Each full solution run passed 456 application tests including MCP process checks and 17 analyzer tests, none skipped. Complete authored validation passed on both for 2 countries, 22 incidents and 48 registered sources. Debian used local package sources. No separate dependency audit.

Both platforms passed seven recovery tests, migration and restoration against the pinned backup and all 16 projections of production, old, migrated and restored selections at archive revisions 25, 26, 72 and 73. The Windows migrated export at 26 encountered one temporary profile directory access denial. The bounded rehearsal retried with no output present and verified the expected digest. No exemptions. SDK reads passed at revision 73. Migrated publication IDs were 1e4d210e6fbd74522b0f0d99a649496093c3003794fc0e96889f3cd30258db60 on Windows and 6e7e2593654dca503a7e8901ad759db6fd430d01ee2c43296f9f8161058cfc87 on Debian.

All Windows projections matched 6.14 byte for byte, 353 files each at 25 and 26 and 444 each at 72 and 73. The local revision 73 static preview verified against 66 cases and 137 reports. Archive inputs were disposable copies. The chaos runner never reads an archive.

Cross-platform migrated projections had 77 identical files each. At 25 and 26 there were 274 newline-only differences, rising to 365 at 72 and 73. Two other files differed only in publication and API hash fields. Verified API and page hashes, compiler evidence, dates, source IDs, titles and URLs, uncertainty and exclusion of pending German relationships. Evidence remained 18 documented, two disputed, one uncertain and one interpretive. The staged archive preview had 611 files, 19,563,123 bytes and identical index and 404 shells.

## Browser, performance and Engineering

Chromium 158.0.8127.107 passed 60 route samples per language across 14 sizes, including bilingual library, postmortem, Museum and canonical government journeys. No reported failures. Keyboard and navigation probes covered 16 viewports per locale. The separate Engineering and legacy fallback check covered 14 sizes with 53 assets and zero errors. Mobile sizes were emulated. No independent browser engine, spoken output or physical device verification.

The 200-country seed 4202 fixture measured desktop timeline and search at 884 and 1,082 ms, constrained at 5,100 and 6,429 ms then 4,849 and 6,312 ms. Peak renderer bytes respectively 358,150,144, 312,205,312 and 329,457,664. Desktop was close to the prior 886 and 1,103 ms. Constrained timeline was faster than both prior samples and search was within or just below their range. No client change, causal performance conclusion, MCP scale claim or benchmark admission.

All 12 browser transport tests and 22 Engineering tests passed. Use the [exact-source procedure](../engineering/README.md) for the final build, instrumented tests, validation, coverage and two browser passes. Read those counters from the matching generated receipt. Editing this report or either tracker changes the fingerprint. No archived dashboard record added.

[Revision 6.16 architectural and implementation handoff](revision-6.16-handoff.md) is planning only.
