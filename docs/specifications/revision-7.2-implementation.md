# Revision 7.2 · Inspect two timelines

29 December 2026 · **Locally verified** · [7.3 handoff](revision-7.3-handoff.md) · [Tracker](revision-7-tracker.md) · [Acceptance](revision-7-acceptance.md) · [Incoming handoff](revision-7.2-handoff.md)

## Entry and architecture

The [7.1 exit and SHA-256 table](revision-7.1-implementation.md) supersede the earlier block preserved below. All three main worktrees started clean. Previous implementation notes refer to older bases plus pending work. Here W a88ee6c includes Engineering maintenance, E 2e139f5 includes the verified fork and C 1c27df5 still owns only the editorial package. The [baseline](revision-7-baseline.md) describes the pre-fork system. Follow the tracker for current status.

* E adds workbench/timeline.py at the existing authenticated /pair handler, extends app.js and style.css, README and WORKBENCH, and tests the projection, viewer and response handling. Jobs.pair checks admission, hashes, identities and both trial digests. The projector reopens the two digest-bound records through studies.record for selected event and case fields. This extra bounded read preserves the source inventories of jobs.py, forks.py and studies.py. No extra execution, persistence, browser path input or publication capability. Original /inspect and /history remain available.
* W changes only specification records and the implementation index. C unchanged. ADRs 045 and 049 retain engine and private SDK authority, 051 and 052 retain council semantics, 055, 057 and 058 govern the separate website and trusted selections, 059 keeps rehearsal choices outside dispatch. No incompatible contract or authority change requires another ADR. Technical English only in the private Workbench.
* SimulationEnvironment emits one operation per action. The verified dispatch views expose four post-action counters, queue and next legal set. The next precondition or final observation supplies each result hash. That hash includes action history. The final observation supplies case fields. Matching fields do not imply matching trajectories. Event time comes from the trace, independently of dispatch order. Neither a per-step clock series nor explicit waits nor intermediate case snapshots survive in the admitted envelope. The viewer never treats timestamp differences as waits.

## R1 and R2 evidence in E

Restored the original installation into new private storage, using the [7.0 custody pins](revision-7.0-implementation.md) and 7.1 table. Rechecked Jobs.detail, parent execution and policy-free replay, Jobs.pair, exact generation including fresh replay and separate forks.replay for all four children. Parent SDK SHA-256 daac84ce78d980f86e47d9ef632df5cd80fe42dd8b16b33ab0907d6f1a61a37e. Each regenerated child matched its entire stored envelope. No pin changes. R1a–b regression includes test_forks admission, short paths, active session, refusal, stale data and restored inspection.

**R2a.** First/4311, five operations including intake. All rows stop at step-limit. Index ranges are inclusive. State and counter columns refer to results after the indexed action.

| Override | Different choices | Different states | Different observed counters | Final observations |
|---|---|---|---|---|
| 1 DEA | None | None | None | Separate provenance, same trajectory |
| 1 DOJ | 1–3 | 1–4 | 1–2 | Same cases and scores, different history |
| 2 DPA | 2 | 2–4 | 2–4 | One untouched, revised 0 instead of 1 |
| 4 DOJ | None | None | None | No continuation budget |

For the DOJ alternative the first case is denoted A, second B and third C. Pairs below show Processed and Extensions. Resolved and Solved remain zero.

| Index | Parent | Fork | Event seconds from intake, parent / fork |
|---|---|---|---|
| 0 | DOJ justification.issue A (1,0) | Same | 0 / 0 |
| 1 | DEA deadline.extend A (1,1) | DOJ law.wrap B (2,0) | 1 / 0 |
| 2 | DOJ law.wrap B (2,1) | BPA law.permit B (2,0) | 0 / 1 |
| 3 | BPA law.permit B (2,1) | DEA deadline.extend A (2,1) | 1 / 1 |
| 4 | DOJ justification.issue C (3,1) | Same | 0 / 0 |

Both official 0, revised 1, spent 13,500 including initial conditions. The extension links to intake on both sides. The permit links to the respective law.wrap event. The operator selected a recipient once. Subsequent first-policy choices depend on eligibility and queue order. Neither timing nor a linked event establishes sole causation. DPA changes A agency and status, B agency and C status at stop. The time of each case field change is unavailable.

**R2b.** test_timeline separates first choice, hash and counter differences at 1, 2 and 3 in a synthetic sequence. For false, true, true, false, missing, true, scan yields same 0, different 1–2, same 3, unknown 4, different 5. Missing before the first difference leaves its lower bound uncertain. Short and empty tails remain unknown. Only complete ordered cumulative choice divergence permits bisect. The maximum over a growing Boolean prefix cannot fall once true, even when individual choices later agree. Interval enumeration still scans every observed index. Reject inconsistent step or event alignment and duplicate case IDs. No repair of corrupt evidence.

The browser fixture tests an explicit seven-second wait, gap, unmatched cases, blocked tail and truncation in a detached synthetic view. Actual dispatch pairs have no recorded waits. Both closed council registrations retain 30 trials each, including three deadlocks each. Their final state hash cannot establish intermediate hashes. No fork or invented continuation from archive playback.

## Verification ledger

Windows x64, Python 3.13.4, .NET SDK 10.0.404 and runtime 10.0.15, Node 22.18.0, Edge 159.0.4402.78. Disposable private installations with LAB_ROOT set to the absolute engine checkout, LAB_BUILD 0cc61431500d6a2cf8d436de8adb178ea0e30645701f5d727078c963d3e65adf, LAB_IDENTITY c9136f4c0abcd831bb4e288287beb264097ac6c6e26683eb13d5788627cd4b31. W is LAB_ROOT. EDGE is the installed executable. CLOSURE is the f86ba1f1a98cf71ab36029a77461246df98e9d6b4bcbc35705be6a10e9c8f287 record from test_closure. DEF is the original Service Gap definition.json (efdc7c7a9b641029101fec8aa1644792c41afd71fd1c4c85f1350737b21ed2c5). RECORD is the parent SDK digest above.

E commands run through the retained 7.0 guard.py supervisor. One job at a time, two logical CPUs, 2 GiB job limit, 599 seconds and sampled private storage under 1 GiB. Successful final commands exited 0.

~~~text
python -B -m unittest discover -s tests -v
dotnet build tests/Control.csproj -c Release -p:EngineRoot=W
dotnet tests/bin/Release/net10.0/Control.dll W ddaf03478f327f48070a58171c41403b8e0ba223fc6142ef48d9e8fba546e07c CLOSURE
python -B tests/browser_workbench.py EDGE
python -B -m dispatch_lab train --build LAB_BUILD --root W --identity LAB_IDENTITY --definition DEF --storage parity
python -B -m dispatch_lab verify --build LAB_BUILD --root W --identity LAB_IDENTITY --definition DEF --storage parity --artifact RECORD
python -B -m dispatch_lab replay --build LAB_BUILD --root W --identity LAB_IDENTITY --definition DEF --storage parity --artifact RECORD
~~~

W used the local package cache with NuGet audit disabled. No new advisory check.

W root, existing Release CLI, all exit 0.

~~~text
dotnet build World.GOV.sln -c Release -m:1
dotnet test World.GOV.sln -c Release --no-build
dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate
dotnet run --project src/World.GOV.Cli -c Release --no-build -- research inventory ../World.GOV.Experiments
dotnet run --project src/World.GOV.Cli -c Release --no-build -- ecosystem validate ../World.GOV.Content
python -B -m unittest discover -s scripts
~~~

* **X1.** E 40/40 in 106.925 s, sampled process tree RSS 130,998,272 bytes. Direct build zero warnings and errors. OriginalOverrunDisclosure at step 9 and complete snapshot match at 12. CLI train, verify and replay all returned RECORD under the original pins. W Release build zero warnings and errors, 551 application and 17 analyzer tests with zero skips, 38 script tests. Bundled 2 countries, 22 incidents, 48 sources. Committed C 2.0.0 expanded 2/83/89. Committed E bundle bcc4db7c20d6b78bf599464bbff36a85bb4cb51938e94b3d282c9fd1fe058cc4 and council 1472d267cec92b29002edb3144d5499daa95f0253c06a82fb80803171ad3e785. Inventory excludes working edits.
* **X2.** Private probes python -B control71.py (verify and replay, 43.446 s), python -B check.py (restored pairs, 9.167 s), python -B exact.py (compare forks.execute to each stored envelope, project and replay, 25.737 s) passed in the restricted environment. All 30 JSON files including receipt and job evidence compared byte for byte with the original after recovery. All 18 checked SDK, dispatch, council and Workbench inventory sources matched. Manifest, RESEARCH.md and closed council bytes unchanged. Negative fixtures include mismatched source, version, seed, ordered set, digest, illegal target, duplicate input, interrupted admission, retry and corrupt reads. No new writer.
* **X3.** test_workbench and test_forks cover authentication, malformed requests, history, four outstanding jobs, cancellation, timeout, interruption, stale locks and restart. Exact IPv4 Host with port, matching Origin, JSON and X-Lab required. No extra route or caller-selected input. Browser sees projected fields, never full snapshots, paths or credentials in timeline data. Supervised Windows hard-link writes and headless browser required normal host access. Local checks used no external service. No independent audit of network isolation.
* **X4.** Automated Edge journey on / passed in 60.443 s, sampled process tree RSS 1,237,917,696 bytes. The browser copy matched the final Workbench and test sources. The Python suite copy matched the runtime and Python tests.

| Width | Recorded keyboard and interface checks |
|---|---|
| 375 px | Disconnect, cancellation, closure verify and replay, draft, both archive registrations and last deadlocked frames |
| 1280 × 800 | Reduced motion, Enter on DEA fork and graph point, focused heading, Tab and Enter to aligned row, Enter back, log and slider, linked event back to intake, expandable evidence, labelled controls and no page overflow |
| 320 × 800 | Reduced motion, ArrowDown to DOJ and confirm, graph and table navigation, log and ArrowRight to operator action, textual intervals 1–2 and 3–4, evidence, no page overflow, return and reopen |

* **X5.** No integration, release selection, public data, public UI or persistence change. Four-way export, withdrawal, trimmed public browser and release rehearsal have no new claims. Preserve prior verification, human review, rights, assistive technology, other browser, independent reproduction, production and hosted obligations separately.

## Failures and recovery

The first recovery invocation pointed at a directory containing only the browser helper and discovery ended with an incomplete frame. Used the complete W root under the unchanged receipt and identity. The sandbox W build could not create the WebAssembly task host (MSB4216 and MSB4027). Repeated using the local cache outside that sandbox. A later sandbox script repeat denied two temporary hard links (WinError 5). All 38 passed again outside the sandbox. Checked the Engineering development, verified phase and compatibility report selectors against the updated files. All returned 7.2. The initial Edge run exposed an evidence disclosure before the row jump in Tab order. Moved the jump immediately after the heading. The second passed but a closed tab interrupted a response write (WinError 10053). Handle client disconnects at send time without repeating an operation. The third exposed a harness race because the comparison now has its own slider. Wait for recorded actions and the comparison to close before picking another fork. Preserve failed attempts separately and review disposable storage within seven days. No release or next-phase execution.

# Revision 7.2 · Prerequisite inspection

28 December 2026 · **Historical block before activation** · [Tracker](revision-7-tracker.md) · [Acceptance](revision-7-acceptance.md)

The subsequent [7.1 exit](revision-7.1-implementation.md) and [incoming handoff](revision-7.2-handoff.md) resolved this prerequisite. This dated inspection records the earlier state. No 7.2 implementation or verification is claimed.

The [master](revision-7.md) and tracker require a verified 7.1 exit and incoming handoff. The [latest verified report](revision-7.G3-implementation.md) hands off to [7.1](revision-7.1-handoff.md). Neither revision-7.1-implementation.md nor revision-7.2-handoff.md was present in the workspace or World.GOV's locally referenced Git history.

## Local inspection

* World.GOV main 909606d had pending G3 changes. Preserved them. SimulationEnvironment supports isolated replay. The private schedule journal in ADR 059 cannot supply a dispatch fork. Only this report, tracker and matrix changed for this check.
* World.GOV.Experiments main 1d089f5 was clean. In tests/test_dispatch.py, test_service_gap_first_decision_and_replay checks first/4311 intake, legal recipients DEA and DOJ, then the original DEA action and recorded suffix. In workbench/jobs.py, submit accepts run, verify and replay. A parent links checks to the original artifact. No separate replacement record is admitted. workbench/studies.py projects trial frames and workbench/app.js playback selects a single trial. Aggregate arm comparisons do not establish verified parent and child provenance.
* World.GOV.Content main 1c27df5 was clean. VERSION 2.0.0, Denmark and Germany editorial packages. No role in private execution.

Inspected with git status -sb, git log -1 --oneline, git worktree list, git stash list, local history by report path and targeted source searches. Each repository had one worktree and no stash entries. No remote or hosted checks.

## Outstanding evidence and recovery

| IDs | Status and required evidence |
|---|---|
| R1a, R1b | Unverified prerequisite. Require unchanged and alternative fork replays, distinct child provenance, immutable parent and refusal controls. |
| R2a | Blocked. No verified pair for synchronized action, state and metric differences or keyboard navigation. |
| R2b | Blocked. Interval scan, monotonic search, waits, missing frames, unequal tails and stop fixtures remain untested. |
| X1 | Partial inspection only. No build, test suite, pin validation or direct control run. |
| X2–X5 | Unverified for 7.2. No new persistence, runtime, interface or integration to exercise. Prior passes remain scoped to their reports. |

Use the [7.1 prompt](revision-7.1-prompt.md) and existing handoff in a separately authorized phase. Preserve the pinned installation and original records. After local verification, record the 7.1 report and issue the 7.2 handoff with the verified child format and replay pairs. Recheck those inputs before activating 7.2. No product change, new ADR or 7.3 handoff.
