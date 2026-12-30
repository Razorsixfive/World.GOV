# Revision 7.7 · Local readiness

30 December 2026 · [Tracker](revision-7-tracker.md) · [Acceptance](revision-7-acceptance.md) · [Incoming brief](revision-7.7-handoff.md) · [Final handoff](revision-7-final-handoff.md)

**Locally verified** · R7a, R7b and X1–X5 passed for the local scope below. No release.

## Entry and scope

Clean local main checkouts before edits. W 9e9c72c7f354c921cace5551423b37146db93b1b five ahead, E 87f058d2b0e5860afe741ac31d489b324bc9a4b9 four ahead, C 1c27df578e3580ae220f2a635e8374c369ccaa6d aligned. No fetch. Confirmed all prior exits through [7.6](revision-7.6-implementation.md), including the resolution of the earlier missing 7.1 prerequisite. Read the three instructions, master, linked baseline and government design, tracker, matrix, operator guides and ADRs 045, 047, 049–052, 055 and 057–060. The baseline predates the implemented journal, forks, comparison, grids, operator turns, synthetic import and resilience windows. Use the actual versioned contracts.

W promotes the disposable [G3 rollback exercise](revision-7.G3-implementation.md#g3b--replay-and-recovery) into [ScheduleTests](../../tests/World.GOV.Tests/ScheduleTests.cs) and provides the demo and final records. E extends tests/browser.mjs and WORKBENCH.md to check the earliest difference against both choices. C 2.0.0 read-only. No runtime, locale, policy, evidence, selection, authorization or persistence change. No new ADR.

## R7a · CPU comparison

Same Windows 11 x64 build 26100, Ryzen 5 5600H, Python 3.13.4, SDK 10.0.404, runtime 10.0.15, Git 2.56.1.windows.2, Node 22.18.0, Edge 159.0.4402.78. Cached dependencies with NuGetAudit=false. Reused the [7.0 network-restricted series](revision-7.0-implementation.md#r0b--cpu-measurements) and its private supervisor and offline driver unchanged. Fresh installation copy, cold first process then three warm processes in separate restored job directories. Ambient caches, no flush. No concurrent suite or build in this series. Windows Job Object, affinity 0–1, 2 GiB aggregate commit, kill on close, 599 seconds, filtered environment. Sampled child working sets and store every 50 ms plus enumeration. Shared pages or unsampled peaks can skew RSS.

Reference build receipt 0cc61431500d6a2cf8d436de8adb178ea0e30645701f5d727078c963d3e65adf, identity c9136f4c0abcd831bb4e288287beb264097ac6c6e26683eb13d5788627cd4b31, [plan and source inventories](revision-7.0-implementation.md#intake-and-custody). Service Gap training 4202, evaluation 4311–4313, 30 training paths and 21 evaluation trials per pass. Each process runs discovery, detached Jobs.perform run, verify and policy-free replay, then checks detail. Run includes fitting and existing-file comparison. No queue polling, fresh admission or browser time. Each mode 51 paths and 255 steps. Cumulative trace 30 and 51 below are run observations. All times seconds.

| Sample | Discover | Trace 30 / 51 | Run | Verify | Replay | Detail | Process | RSS bytes | Steps/s |
|---|---:|---|---:|---:|---:|---:|---:|---:|---:|
| Cold | 3.0181 | 15.757 / 28.515 | 28.7087 | 29.1794 | 20.6719 | .0330 | 83.937 | 115159040 | 8.8823 |
| Warm 1 | 1.6617 | 11.384 / 20.177 | 20.3098 | 20.0901 | 20.7562 | .0201 | 63.703 | 115888128 | 12.5555 |
| Warm 2 | 1.6651 | 11.095 / 20.357 | 20.4738 | 20.6766 | 21.8380 | .0224 | 65.426 | 115683328 | 12.4549 |
| Warm 3 | 1.8305 | 11.756 / 20.960 | 21.0823 | 20.4414 | 20.8511 | .0277 | 65.006 | 116834304 | 12.0955 |
| Warm median | 1.6651 | 11.384 / 20.357 | 20.4738 | 20.4414 | 20.8511 | .0224 | 65.006 | 115888128 | 12.4549 |
| 7.0 warm median | 1.6753 | 10.913 / 20.439 | 20.5548 | 20.0141 | 19.8127 | .0178 | 62.971 | 115060736 | 12.4059 |
| Change | | | −0.39% | +2.13% | +5.24% | | +3.23% | +0.72% | +0.40% |

No warm threshold crossed 20%. Median 2.4910 trajectories/s. Cold run and verify were slower than 7.0 cold by 39% and 49%. Discovery was also slower and the excess had largely disappeared by replay. Startup dominates the component probe below. The measurements do not identify a cause of the cold variation. No pin changes or sample exclusions. Peak sampled store 1,257,036 bytes. Compared all 54 local files after shutdown. All four 298,781-byte records matched daac84ce78d980f86e47d9ef632df5cd80fe42dd8b16b33ab0907d6f1a61a37e. Zero differing discrete actions, trajectories or bytes under these pins. Replay guarded experiment against invocation.

### Where time went

One extra private process wrapped method calls with perf_counter_ns outside source inventories. Same driver and equality checks. First run 21.3534 s, 4.3% over the uninstrumented median, including ordinary variability. Verification and replay overlapped other build activity and are excluded from the matched timing series. Ranked inclusive run measurements follow. Dispatch serialization excludes wire handling inside SDK calls. The residual includes validation, observer, storage and other Python work.

| Boundary | Calls | Total ms |
|---|---:|---:|
| Worker start including installation check and discovery | 11 | 17983.45 |
| Step round trip | 255 | 1456.02 |
| Reset | 51 | 1075.00 |
| Trace | 51 | 247.74 |
| Finish and stop | 11 each | 153.40 |
| Dispatch encode and decode | 67 + 2 | 25.83 |
| Fitted Q training | 4 | 3.30 |
| Choice callback including exploration | 204 | 1.33 |

Worker start accounts for 84.2%. Ten five-path batches and a final one-path batch. Exploration including workers took 11.1453 s for 30 paths. The rest of experiment took 9.7919 s including fit, held-out work and audit. These intervals overlap the table. CPU stepping includes transport and observation work. This does not isolate native transition cost or predict GPU benefit.

## R7a · Government, press and recovery

Confirmed ADR 059 protocol and metric code digests with its newline convention. Ran calibration 17 and evaluation 101, 202, 303 for each roster with both arms, unchanged continuity guard and no tuning. All eight failed-gate lists empty. Each of the six evaluation stdout hashes equals the **final** column of the [held-out ledger](revision-7.G3-ledger.md). That ledger supplies raw daily counts, headline and body reuse, referral denominators, missingness and prior failed calibration. Evaluation covers 1,176 simulated days, repeats add no observations. Optional repetition fell from 112/112 to 6/42, 4/43 and 4/41 in seed order on each roster. Neither normalized rate worsened. Original 157/157 required, 357 reports, 0/157 solved. Expanded 170/170, 410 reports, 5/170 solved. Oldest wait two days, zero ending backlog, untouched, overdue or wasted referrals. No within-roster service gain or independent population inference.

The [two press weeks](revision-7.G3-weeks.md) still correspond to expanded 101. January 31 has a BPA review while DIA is disabled. A quiet receipt can be the only report. The later P-17 verification is distinct from the lead announcement. The regular regression now restores a mock-published archive, starts both policies in each roster, reopens day 32 with 11 deferred admissions and one or two pending BPA messages, checks same-tick digest and single consumption, compares ordered report IDs and case results, then resumes the seven-office store at day 99. All 12 earlier receipts retained, 26 operations, unchanged archive. Suite coverage includes disabled owners, UTC rollover, saturation, journal recovery, cancellation, stale writers, interruptions, report markers and bounded retries. The live scheduler retains its current-period limitation.

In a fresh source copy the dormant synthetic state initialized twice at revision 1. SHA-256 553d348d3f1a0be3b05bab8f08dadc3e3045051ee1434a935532bcb34061bcf5. Backup and restore to a fresh name gave e2701e0d8a83c953e65e3c11b38c82b1f8c2c37bf023a207fb64b7396c34bf88. Compared all keys and members. Only ordering changed in processedEvents, audit, reports and outbox, five each. Projection verified five cases and five reports. This separately timestamped state is distinct from the static matrix.

[7.6 custody](revision-7.6-implementation.md#private-custody-and-reconstruction) supplied the retained trial host, exact input source binding and independent expected digests. Checked each copied record before VerifyResilience. Five separate six-episode jobs, 24/30/36/44/50 operations for loss, ample, short, long and project. All five matched the published hashes, 119,664 private bytes per set. Checked clock order, receipts, pending and delays from the paths. Loss recovered on restoration with three deliveries three days late, ample unexposed, short censored with four missing, long recovered one day later, project recovered to an incomplete baseline. Zero solved in all five restored arms. These clocks cannot be inferred by E.

## X1 · Suites and commands

W root, existing Release CLI, all exit 0.

~~~text
dotnet build World.GOV.sln -c Release -m:1
dotnet test tests/World.GOV.Tests -c Release --no-build --filter FullyQualifiedName~ScheduleShadows
dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate
dotnet run --project src/World.GOV.Cli -c Release --no-build -- ecosystem validate ../World.GOV.Content
dotnet run --project src/World.GOV.Cli -c Release --no-build -- research inventory ../World.GOV.Experiments
dotnet run --project src/World.GOV.Cli -c Release --no-build -- research preview ../World.GOV.Experiments/research/council-1.0.0.json legacy77
dotnet test World.GOV.sln -c Release --no-build
python -B -m unittest discover -s scripts
~~~

Clean build, one focused pass, 555 application and 17 analyzer passes, zero skips. 38 scripts passed. WORLDGOV_TEST_CONTENT_624 selected the retained 46/46 matching candidate624 pack. WORLDGOV_TEST_RESEARCH and WORLDGOV_TEST_RESEARCH_GIT selected the pinned council JSON and local E Git root respectively. Covered signed and trusted paths. Authored 2 countries, 22 incidents, 48 sources. Committed Content 2/83/89. Research inventory council 1.0.0 only.

All three [permit inputs](revision-7.G1-implementation.md) and ten [service inputs](revision-7.G2-implementation.md) ran twice. Within each input, stdout matched byte for byte and agreed with the respective ledger digest or prefix.

Additional local commands. CLI denotes src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll. PAIR is exact stdout. Use the roster and seed cross product above. Run release rehearsal in a fresh source copy with SOURCE_DATE_EPOCH=1767225600. The output is local only.

~~~text
dotnet CLI government permit-v1 INPUT --dry-run
dotnet CLI government service-v1 INPUT --dry-run
dotnet CLI government schedule-v1 ROSTER SEED --dry-run > PAIR
python -B scripts/g3_metrics.py PAIR
./scripts/Test-GovernmentRelease.ps1 -SkipTests
node scripts/Test-InstitutionalPortal.mjs PAGES_COPY EDGE
python -B scripts/engineering.py --data .artifacts/COPY
python -B scripts/engineering.py --data .artifacts/COMBINED_COPY --check-selection
~~~

E private installations. Use LAB_ROOT=W absolute input root and the reference LAB_BUILD and LAB_IDENTITY above. Prefix each command with the [7.0 supervisor](revision-7.0-implementation.md#r0b--cpu-measurements). Private drivers are retained outside Git. offline.py takes each index 0 through 3. components.py wraps the same driver for index 0. Trial.dll takes the [7.6 table](revision-7.6-implementation.md) source, lowercase name, copied input and digest. CLOSURE is the test storage f86ba1f1…f287 file. FILE is each saved 128-byte reference. RECORD is ba9f505c7a4a47f290ef984d637db25eded5811b86852a8816755770e9ef7629. For the two original council slots use the [6.19 Windows receipt, registrations and records](revision-6.19-implementation.md) with the matching mixed and mixedplus input trees. MODE is verify then replay separately.

~~~text
python -B offline.py INDEX
python -B components.py 0
dotnet Trial.dll W SOURCE NAME COPY DIGEST
python -B -m unittest discover -s tests -v
dotnet build tests/Control.csproj -c Release -p:EngineRoot=W
dotnet tests/bin/Release/net10.0/Control.dll W ddaf03478f327f48070a58171c41403b8e0ba223fc6142ef48d9e8fba546e07c CLOSURE
python -B closure.py test
python -B tests/browser_workbench.py EDGE
python -B tests/browser_workbench.py EDGE FILE
python -B -m dispatch_lab train --build LAB_BUILD --identity LAB_IDENTITY --root W --definition experiments/dispatch.json --storage dispatch
python -B -m dispatch_lab MODE --build LAB_BUILD --identity LAB_IDENTITY --root W --definition experiments/dispatch.json --storage dispatch --artifact RECORD
python -B -m council_lab MODE --build ORIGINAL --identity REGISTRATION --root INPUT --definition experiments/council.json --storage SLOT --artifact ARCHIVE
python -B project_research.py
python -B -m worldgov_lab verify --build ORIGINAL --root MIXED --profile reference --identity LAB_IDENTITY --definition experiments/closure.json --storage reference --artifact 11884cb0b85486dfcd92a7562de0e9db0bda158e1728d0ef5bebcf82b57d458e
python -B closure.py reference
python -B bench.py recover
python -B offline.py 0
~~~

Original and reference closures matched the same 7,303-byte record length and snapshot 418c7ce5df8960cdd1bf5f2192fee3ca972ee538495b3e162486388023f7b848, drained at 12. Both archived councils verified and replayed against the [original digests](revision-6.19-implementation.md), 5648a6cf…2ae4 and d18114a2…6eb4. Projection 62,724 bytes, 1472d267cec92b29002edb3144d5499daa95f0253c06a82fb80803171ad3e785. Sixty trials, six deadlocks and zero solved cases. Original Service Gap used its own [7.0 recovery inputs](revision-7.0-implementation.md), build a6ed6992…607b. The 434b2246…8119 and daac84ce…a37e records differ only in metadata.buildPin and metadata.engine. Commands exited 0 except the initial attempts below.

## X2 and X3 · Private controls

48 E tests passed, zero skips, 329.761 s, sampled peak child RSS 131,997,696 bytes. Direct OriginalOverrunDisclosure at step 9 and complete snapshot at 12 matched. Dispatch train, exact verification and replay agreed. Suite includes illegal and stale actions, incompatible versions, malformed and duplicate fields, mutation, interruption, cancellation, pending and active saturation, restart, single-use operator responses and partial grids. Host and port, Origin, X-Lab, framing, unique keys, depth 32, body 8192 bytes and compact plan 4096 bytes remain enforced. One serial worker, four outstanding, 256 history entries, 600-second plan ceiling, stricter SDK limits. Private jobs retained separately. No secrets, launch links or raw private inputs in the public output. Native hard links, Edge and some build checks required host permissions. Network denial is not independently attested for native runs. No new egress or public bridge.

## X4 · Browser evidence

Trimmed local WebAssembly with /World.GOV/ base, identical 404 shell and no stale compressed entry points. Optional wasm-tools optimization absent. WORLDGOV_BROWSER_CANONICAL_PAGES=1. Edge machine checks only.

| Surface | Coverage |
|---|---|
| Laboratory, WORLDGOV_BROWSER_RESEARCH=1 | W, WC empty. WE, WCE indexed. Legacy preview playback without offer. English and Danish, partial fallback, 320 through 2560 CSS px on populated views, keyboard, reduced motion, focus, named table, text outcomes, deep links expanded/4213/official and council/4211/consent, offline after load, drift and missing-data refusal |
| Press and Gazette, WORLDGOV_BROWSER_PRESS=1 | Restored rehearsal, both locales, 15 viewports including 320 and landscape, review links, three service offices, schedule grouping, partial fallback, failure, limits, legacy registry, keyboard and offline checks |
| Private reference | Separate en-US and da-DK downloads selected in technical English Workbench. Wrong file refused, review at 320 and 1280, keyboard confirmation, result focus, seven rows and 21 trials. 46.458 and 37.417 s. No automatic execution |
| Private Workbench | 375 px reconnect, cancellation, closure, drafts and council history. At 1280 and 320 px checked keyboard focus, reduced motion, labels, graph, table, first/4311 fork and operator turn, then a two-cell 4/3-step grid with replay and trace navigation. DEA control showed no differences. DOJ showed action, state and counter divergence at 1. Whole human execution remains unsupported. |

The browser exercised a single held-out seed for the fork. The full three-seed timing run is separate. A disposable probe in the same journey invoked the read-only timeline input handler over 0–4 four times, forcing layout with offsetHeight. Milliseconds below include synchronous DOM work and layout, exclude network and asynchronous paint. Different paths and widths, no speed comparison. Browser journey 94.456 s including jobs and checks. Largest successful private browser sample across three runs 1,232,171,008 bytes RSS.

| View | Median ms | Raw samples in order |
|---|---:|---|
| 1280 DEA | 2.20 | 3.3, 3, 3.8, 3.5, 3.5, 3, 3.6, 2.5, 2.5, 1.9, 1.4, 1.8, 1.5, 1.4, 1.4, 1.7, 1.4, 1.2, 1.4, 3.4 |
| 320 DOJ | 1.75 | 2, 1.2, 1.5, 1.4, 1.2, 1.2, 1.3, 1.6, 1.7, 2.7, 2.6, 1.8, 1.6, 2, 1.9, 1.8, 2.1, 1.7, 2, 2 |

## X5 · Identical inputs and rollback

Reused the [7.5 matrix host and receipt definition](revision-7.5-implementation.md#x5--withdrawal-and-recovery-passed-locally). SOURCE_DATE_EPOCH=1796299200, TrustedEditorial.Resolve and TrustedResearch.Resolve with explicit committed local roots. ResearchInventory.Read refused the flipped bundle byte. StaticSiteExporter.ExportReviewed used null state and build status everywhere. W → WC → WE → WCE → WC → WCE → WE → W. Compared every path and SHA-256 before and after adding Engineering to separate copies. Repeated inventories identical. Withdrawal retained the other selection and restoration matched. Government e14b1f79321de57e660ff667fdb4f44ee14ad8b1fe8a71faab1c8bf14bd32c22 throughout. Editorial 42cf67a2fb068d63c37a3d18eacef285aa19cefde268e05e09601996b3518abc and research bcc4db7c20d6b78bf599464bbff36a85bb4cb51938e94b3d282c9fd1fe058cc4 where selected.

W and WC match 7.5 exactly. E HEAD advanced from 1865026 to 87f058d. WE and WCE therefore differ from 7.5 in manifest research provenance, publication ID, API index digest and the publication ID in Engineering content, Studio and API index. Remaining raw files match. Local receipt below includes Engineering from before tracker close (7.6). Files and tree refer to the raw export.

| Slots | Files | Manifest SHA-256 | Tree SHA-256 | Engineering SHA-256 | Comparison receipt SHA-256 |
|---|---:|---|---|---|---|
| W | 104 | 18016ea6ac79f8d867a312c93f70c687b877e613e306029f8a6546fe93a50e03 | 12d0ed75d92f5760a9999ce88632c6a418ab60632716dd4646f0a94e9beb8e2e | 696120b60c9ab388ecd69ad57d365b6b9e647908fc21287236dbed2616092425 | c66bafacdfa419bb9608e0ad2ee54123414117d429bdb2f1548f99aad1bf8801 |
| WC | 217 | 855947a9dfb9a20d60813a5bc485868700ea53e4c4a3bd75663912bcf96c6c7c | fd965c89e5ca10819c668b8e225382796dd6fa6bb548bacc4a1b5173edc2b5fc | 486c25830bef92abdb3bf46f7419ed654b0db706458bfd38c84c1cee66b062d8 | b21f5e0b715a9d2f07bdabbae35ce03f97555ed2b11438ac842007c293839522 |
| WE | 105 | 2b3fcad6cb503c0ece1678114782767b9afa8b0b9d9b17a1690174a99ded2dba | 4f0f05b0ad095913c986f28cccde5dc6f075bd697c119b05a5fc5ac684050849 | 4da3c7a60c6b1aba1e42c0cdd28e85a3ccb976205e1ebdec01efdc9e9c5e14ab | d976ab16aa335c608185f7e44aa2849599460a1053731afcfda2f3f1a2e2d7e1 |
| WCE | 218 | b37fc47ffb2912672222db90c80bd83eee035256245ee080011f699891b0a663 | a6b30c5eec1735e86d0a46508b99bcee9a45170415ca12236ed68a1952b8f8a6 | 234767961f6f12248bc191158dd449ee366e991a7f9040ddb2dce6c1a7aa1397 | 965aa1aa79c9833b5d4a1905efcd1ff885be0c8cdc4013e1d5c26b59d1880af3 |

## Attempts and recovery

* The disposable matrix host build failed in the sandbox without compiler diagnostics. The native build succeeded. Windows then denied the fourth staging directory move. Preserved that attempt. Repeated the same host to eight fresh names with the same configuration. Exit 0, including drift refusal. No fallback to a partial export.
* All five intervention jobs exited 0 and the path comparison passed. A trailing log display used a doubled working directory and exited 1. Read the correct log and reran the comparison.
* The first private browser run exited 1. My new test assumed action, state and counter groups in display order. The serialized timeline presents resulting state first. Check all three by accessible name, with the same expected boundaries. Preserved this installation and used a clean copy. No product change.
* The old Service Gap one-shot recovery helper exited 1 after choosing the newest job, a check rather than a run. The Workbench correctly refused its detail as parent. Used the original offline driver against a separate fresh restore, selecting run index 0 by mode. Regeneration 18.8380 s, verify 18.3367 s and replay 19.2660 s, 51 paths and 255 steps each, all exit 0. No evidence rewrite.

## R7b · Demonstration and disposition

[Four questions](../readiness-demo.md) links the approval, expenditure, correction and verification receipts to the expanded-101 register. Checked each ID in the regenerated pair. The separate first/4311 example changes action 1 from DEA deadline.extend to DOJ law.wrap. The original full Service Gap run also illustrates a different comparison. Against first, official changed action 2, reported 1/3, solved 0/3 and left 2/3 untouched. First reported 0/3, solved 0/3 and left 0/3 untouched. No policy-effect inference from an override or calendar repeats. The downloaded Dispatch example used separate 4211–4213 trials. Both files matched 20751d895bd7298b4794b9e059e002747f048a539ee6519f31699c5d3da5b146 and both runs produced the 298,740-byte CLI record, zero solved across 21 trials per run.

Engineering on a fresh WCE copy with --check-selection reported source revision, implemented and compatibilityReport 7.7. WORLDGOV_BROWSER_ENGINEERING=1 passed both locales at 15 viewports with zero errors. The link audit found two retired launcher names. Corrected README and [preview instructions](../development.md#local-laboratory-preview) to match the tracked v2 wrapper and script. Offline omits research. Local selections retain fixed council playback. Inspected launcher arguments and branches without starting a remote selection.

The [final handoff](revision-7-final-handoff.md) preserves dependencies, operational risks, recovery, human and hosted obligations and both deferred designs. Review private copies within seven days under existing custody. No independent reproduction, reader panel, manual assistive technology or physical device review, rights certification, hosted observation, release, publication or production action. No successor assigned.
