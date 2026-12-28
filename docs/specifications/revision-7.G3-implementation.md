# Revision 7.G3 · The duty desk

28 December 2026 · Locally verified · [Tracker](revision-7-tracker.md) · [Acceptance](revision-7-acceptance.md) · [Decision](../architecture/ADR-059-schedule-rehearsal.md) · [Next handoff](revision-7.1-handoff.md)

**All six paired gates passed.** Repeated optional decisions fell from 112/112 to 6/42, 4/43 and 4/41, depending on seed. The contextual desk often filed a receipt without opening a new inquiry. Including routine cases, unchanged coverage also fell in each comparison. No extra service was delivered by changing the ranking. The expanded roster verified five needs in each arm. The original verified none.

[Protocol](revision-7.G3-protocol.md) · [Counts, denominators, deltas, delays, templates, daily load and digests](revision-7.G3-ledger.md) · [Fourteen parallel editions with receipt register](revision-7.G3-weeks.md) · [Operator guide](../government-operations.md#compare-98-fictional-days) · [Reader](../government-press.md)

## Scope and dependencies

W began at 7c56f67 with the G2 implementation in the working tree. HEAD advanced externally to 909606d during inspection. G2 was preserved. Final diff is relative to 909606d on local main. Only W changed for G3. C 1c27df5 remained clean with VERSION 2.0.0, DK/DE and the existing editorial contract. E 1d089f5 remained clean with dispatch v2, recipient-only actions and the single council manifest entry. No remote comparison or production inspection. No commit, release, approval, admission or workflow change.

Read the three instructions, [master](revision-7.md), [baseline](revision-7-baseline.md), [design](revision-7-government.md), trackers, matrix, [G2 evidence](revision-7.G2-implementation.md), [incoming handoff](revision-7.G3-handoff.md), release recovery and ADRs 005, 025, 026, 045, 055, 057 and 058. Repeated original closure, G1 and G2 controls. Before scheduler changes 22/22 focused cases passed including LegacyPeriodTrace, MonthlyOverflowExpiresAcrossBoundary, three permit inputs and the service matrix. The January 31 legacy retry recovers an otherwise missing monthly application. Keep that test and the live workflow behavior until a separately reviewed activation.

## G3a · paired execution

Passed locally. [ScheduleSession](../../src/World.GOV.Tooling/ScheduleSession.cs) and [ScheduleRehearsal](../../src/World.GOV.Tooling/ScheduleRehearsal.cs) use the existing UTC key generator, subscriptions, engine and reviewed G1/G2 handlers. Schedule-v1 binds new, isolated fictional seeds before admission. No private G1/G2 file enters the press. The seven-office control preserves its original operations. Both arms share the durable intake guard. This estimates a routing change under equal continuity, not a naive comparison with the lossy legacy workflow.

[ADR 059](../architecture/ADR-059-schedule-rehearsal.md) records the dated protocol and [metric code](../../scripts/g3_metrics.py) digests before policy implementation. Calibration used seed 17. No ranking, gates or seeds changed after evaluation. Three held-out evidence phases × two rosters × two arms × 98 days give 1,176 simulated days per complete comparison. Exact repeats test agreement only. Shared UTC dates, tasks and code preclude an independence claim. No inferential or real-world conclusion.

The new policy applies to DIA periodic dispositions. Other chains retain their reviewed prerequisites, agency authority, financial checks and dated successors. The engine considers recoveries before initial messages and orders waiting work by due day then stable case identity. Inline optional work has no separate queue. The desk checks new evidence before scoring. A routine receipt has no repeat penalty. Immediate candidate urgency and age are common within a check. No discretionary interoffice referrals exist in this registration, so the referral penalty has no exposed pair. The unchanged fixed paths remain visible. Distinguish dated expiry and a completed administrative chain from verified service.

The final run completed 157/157 or 170/170 due keys per arm. Queue peaks at day end were six, including deferred admissions 12 or 13. Maximum observed wait two days. No ending queue, untouched or overdue file, repeated effect or missing outbox entry. Days 31 and 58 have no original decisions. Expanded work continues under BPA. Disabled MFA on day 33 defers work. The three G1 ledgers, ten G2 dispositions, unfunded shared identity, lack of national mandate, one renewal, cancelled renewal and refused retention remain distinct. The normal monthly finance route approves. A separate matched stress fixture adds funding.requested, verifies the actual zero allocation in both arms and retains outstanding work under one-slot pressure. No claim that every refusal is an MFA rejection.

## G3b · replay and recovery

Passed locally. [Regression coverage](../../tests/World.GOV.Tests/ScheduleTests.cs) · [Engine](../../src/World.GOV.Tooling/GovernmentEngine.cs). Schedule-v1 binds the configuration, scenarios, registrations, protocol, deterministic inputs, policy and seed. Each choice records cause, owner, operation, reason, age, prior reference, history identity, template and report. Audit and pending messages bind actual routes. Choices, arrivals, state and outbox share a checkpoint. The CLI writes only stdout. The internal local checkpoint store requires a trusted digest of the prior bytes, verifies the existing prefix, flushes a new file, then restores and compares the candidate before atomic replacement. No canonical writer. A digest checks integrity under trusted custody. It cannot confer authority.

Each run restores at day 31, retries without advancing, then replays all 98 days without calling Rank. Final state must round-trip through GovernmentArchive and GovernmentProjection. Negative checks cover duplicate and unknown properties, version, digest, drift, changed operation, gaps, cancellation, stale writers, interrupted temporary file, rewinding a prefix and retry after commit. A separate prose run changes reports and retains the complete audit and cases. Full-suite release and GitHub stub tests include ambiguous commits, interrupted writes, marker reconciliation and bounded publication retry. No actual issues.

An additional private LocalShadowAndRollback test in a disposable W copy exited 0 (19 s, source SHA-256 6a57d69b9cd9c7c0f0497835c703ee7116fe46c61ec2aa77a9c84717864e47af). Restore an earlier seven-office administrative closure with stub publication through v2 into a fresh state store. Prior packaged archive hash 0f855672…d171. Start each shadow at the January 1 boundary, seed 101. Save day 32 separately and reopen, compare same-tick digest, run to drain, reconcile all deferred cases, pending event IDs, report markers, solved flags and ordered receipt keys. Compare approved projections. Each row held 11 unadmitted obligations.

| Roster | Policy | Pending | Day 32 checkpoint SHA-256 prefix | Final projection prefix |
|---|---|---|---|---|
| Seven | Legacy | BPA | c0fbf4f3451df98b | 7b16838b214745ab |
| Seven | Contextual | BPA | 07e5c614a65279d1 | 55f942c5fa4c7524 |
| Eleven | Legacy | BPA × 2 | 48360eb6c43d7832 | 1d8874d75490fefd |
| Eleven | Contextual | BPA × 2 | 19f4d3dcae48f0d1 | 4efefabb1d25fd93 |

Resume the original seven in their own store at day 99. Observed 26 operations, all 12 earlier mock receipts retained and the prior archive unchanged. Shadow outputs never enter that store. This tests isolated activation and rollback, not a production state migration. Keep the matching reader until pending routes drain. On drift stop intake, retain the previous digest and restore separately. Never silently replace a later checkpoint or downgrade the writer.

## G3c · reader and Labs

Passed for local behavior. [Press](../../src/World.GOV.Web/Components/Press.razor) groups routine checks by visible UTC date and agency, preserves report and trace links and keeps the Gazette chronological. Localized reasons distinguish a challenged closure, temporary access, funding, a pending check and verified delivery. A legislative correction points to an earlier approved freeze on the same page. Other same-case links show earlier context without asserting cause. The trace and findings retain cross-page detail. The [reader sample](revision-7.G3-weeks.md) shows the whole edition, while actual pages can split issues. The report index, consent, corrections, withdrawals and signed English copies use existing contracts. No ranking data enters the reader. Human responses and humor assessment remain unavailable.

SimulationEnvironment and E dispatch_lab/runner.py expose registered schedule intake followed by recipient dispatch. No choice among internal review operations or access to the private journal. Keep these inspect-only. The supported reference remains the separate [DOJ first/4311 example](revision-7.0-implementation.md). No E change, new public input or fork.

## Cross-cutting verification

Windows x64, SDK 10.0.404, Python 3.13.4, Node 22.18.0, Edge 159.0.4402.78. Fresh file copies from git ls-files --cached --others --exclude-standard, including new implementation files and excluding Git metadata. Compared 442/442 files by bytes under src, tests, scripts, schemas, locales and government in each final test and Pages copy. WORLDGOV_TEST_CONTENT_624 used the retained expanded fixture with 46/46 hashes matching scripts/candidate624/pack.json. WORLDGOV_TEST_RESEARCH used the council preview and WORLDGOV_TEST_RESEARCH_GIT used the E Git root.

~~~text
dotnet test tests/World.GOV.Tests -c Release --no-build --filter "FullyQualifiedName~LegacyPeriodTrace|FullyQualifiedName~MonthlyOverflow|FullyQualifiedName~GovernmentEngineTests.Permit|FullyQualifiedName~GovernmentEngineTests.Service"
dotnet build World.GOV.sln -c Release -m:1
dotnet test tests/World.GOV.Tests -c Release --no-build -m:1 --filter "FullyQualifiedName~GovernmentEngineTests.Schedule"
dotnet test World.GOV.sln -c Release --no-build -m:1 --logger "console;verbosity=normal"
dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate
python -B -m unittest discover -s scripts
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll ecosystem validate ../World.GOV.Content
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll research inventory ../World.GOV.Experiments
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll government permit-v1 INPUT --dry-run
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll government service-v1 INPUT --dry-run
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll government schedule-v1 ROSTER SEED --dry-run > NEW_PRIVATE_PAIR
python -B scripts/g3_metrics.py NEW_PRIVATE_PAIR
dotnet test tests/World.GOV.Tests -c Release -m:1 --filter "FullyQualifiedName~LocalShadowAndRollback"
$env:SOURCE_DATE_EPOCH='1767225600'
./scripts/Test-GovernmentRelease.ps1 -SkipTests
$env:WORLDGOV_BROWSER_CANONICAL_PAGES='1'
$env:WORLDGOV_BROWSER_PRESS='1'
node scripts/Test-InstitutionalPortal.mjs PUBLISHED_WWWROOT EDGE NEW_PRIVATE_SCREENSHOTS
$env:WORLDGOV_BROWSER_PRESS='0'
node scripts/Test-InstitutionalPortal.mjs PUBLISHED_WWWROOT EDGE
~~~

* X1 passed. Final builds clean. 7 focused, 547 application, 17 analyzer and 35 script tests passed with no skips. Both full test logs ended successfully. Authored validation 2 countries, 22 incidents and 48 sources. Committed C inventory 42cf67a2…8abc resolved 83 incidents and 89 sources. E inventory bcc4db7c…8cc4, council only. Commands returned success for positive controls. Every G1 and G2 CLI input ran twice byte-identically against its earlier ledger. Missing dry-run, unknown roster, seed 19 and state argument each exited 1.
* X1 custody passed. Repeated [original recovery](revision-7.0-implementation.md#recovery) with archived LAB_BUILD 3d4f78c2…ecec, mixed LAB_ROOT and LAB_IDENTITY c9136f4c…4b31. The retained closure helper invoked Environment.replay(4202, 64, recorded actions) on 11884cb0…458e and matched 418c7ce5…b848 at drain. Direct Control.dll with receipt 0cc61431…5adf, engine ddaf0347…e07c and f86ba1f1…f287 matched disclosure step 9 and the complete snapshot at 12. Rehashed 81837c53…9f32, 434b2246…8119, 5648a6cf…2ae4, d18114a2…6eb4, preview 1472d267…e785 and evidence dbc29e8a…ae8e. Hash checks only on those six. No independent reproduction.
* X2 passed. See replay and recovery above. Two isolated release rehearsals. Final dormant initialization revision 1 twice, hash 3705994a…2073. Restore 90791ed7…af28 differs only in order of five entries each in processedEvents, audit, reports and outbox. Compared members. Complete five-case, five-report projection verified, government manifest 77a6bf1d…2af7.
* X3 passed locally. No new service, worker, remote request, callback, credentials or browser storage. Calendar bound 98, checkpoint cap 8,000,000 bytes, largest final paired stdout 3,772,163 bytes. Per tick 32 operations and reports, eight new cases, depth 16, 64 queued, 20 seconds plus office caps. Harder saturation exercises include retained backlog, no guarantee of clearing permanent overload. No ambient isolation claim for external build and browser tools. No change to E quotas or loopback.
* X4 passed locally. Trimmed Pages under /World.GOV/ in en-US and da-DK. Press and Gazette direct routes, partial Danish fallback, legacy registry, error states, service examples, keyboard focus, text, non-color status, reduced motion and offline expansion after load. The grouped press fixture uses five in-memory rows. Actual engine projections were checked separately. Both languages passed 60 route samples each at 320, 360, 375, 390, 414, 430, 480, 768, 1024, 1280, 1440, 1920 and landscape 667 and 844 CSS pixels. Inspected the Danish 320 px group and focus outline. No cold offline, assistive technology, physical device, other browser or human panel claim. Browser logs show successful completion. The original command sessions ended before exit codes could be collected for the final full-suite and Pages jobs.
* X5 has no changed ecosystem integration. No change to selected sources, signed decisions, public schema, export authority or workflow. Full suite included the retained signed and trusted inputs. No new four-configuration delivery or withdrawal claim. Preserve [prior obligations](revision-6-tracker.md#inherited-obligations).

## Failures and resolution

1. Sandbox MSBuild could not start ComputeWasmBuildAssets (MSB4216 and MSB4027). Two hard-link fixtures hit WinError 5. External local build and script runs passed. The optional wasm-tools workload was unavailable. Assembly trimming succeeded.
2. Calibration 17 expanded passed mechanics but grouped title repetition rose 1.687 percentage points. Investigation titles obscured different results. GovernmentNarrative now uses outcome-specific headlines. One CLI build reported failure without diagnostics and a subsequent run used the prior binary. Excluded that repeat. Rebuilt successfully before the next calibration. All gates then passed before held-out evaluation.
3. First solution run 545/546 plus 17/17. An incorrect new assertion expected an empty expanded day during DIA shutdown. The pilot and repair were independently due. Require empty original days 31 and 58, a real expanded BPA test on day 58 and a receipt-only day. No changed historical expectation.
4. Review found a one-slot queue could block unrelated work by reserving capacity for every service trial. Reserve callback space at access.open and retain impossible two-message intakes. Added a one-slot regression and reran all checks. The cross-build expanded 101 byte comparison failed as a result. Day 61 admitted eight instead of seven. Timing differed through day 64. Both measured arms received the same correction. No score or gate adjustment. Retained all initial hashes. Final repeats matched every byte. Never resume an earlier build's checkpoint on the strength of the configuration digest alone. Retain the matching binary and replay first.
5. Remaining unknowns are human review, independent reproduction, hosted operation, production compatibility of any future activation and inherited release obligations. No deployment, publication, research admission, GPU, agent or 7.1 work.
