# Revision 7.3 · Controlled studies

29 December 2026 · **Locally verified** · [7.4 handoff](revision-7.4-handoff.md) · [Tracker](revision-7-tracker.md) · [Acceptance](revision-7-acceptance.md) · [Entry](revision-7.3-handoff.md)

## Boundary and decisions

All three main trees started clean. W 877fdc3 and E 0fd825a include the [7.2 viewer and local exit](revision-7.2-implementation.md) described as pending on earlier bases in the handoff. The older prerequisite block is historical. C 1c27df5 remains the 2.0.0 editorial package. Checked the master, baseline, government design, tracker, matrix, AGENTS, runbooks, simulation authority, SDK and ballots, paired execution, forks, timeline and archived projections. The baseline describes the earlier system. W changes only tracking and specifications. C unchanged.

E adds a private sweep-v1 wrapper in workbench/sweeps.py, serial accounting in jobs.py, authenticated preview, submit and results in __main__.py, Workbench design, comparison and checkout, tests and guides. Technical English. Reuses dispatch v2, paired-v1, immutable SDK commit, audit, comparison and playback. No changes to the SDK, paired plan, fork format, council, release or simulation contracts. ADRs 045, 049, 050 and 051 keep legality and replay authority in place. ADRs 052, 055, 057 and 058 separate static admission. ADR 059 keeps internal operations outside recipient choice. No incompatible authority or persistence decision requiring a new ADR.

## R3a · Effective design and evidence

Reconstruct both requests from E experiments/service-gap.json. Set question to “Does policy change service at shorter horizons and different processing incentives?” and hypothesis to “Solved counts can hide differences in coverage.” Set metric solved, candidates in order random, official, revised, definition.seconds 70 and heldOut [4311,4312]. Leave first, train 4202, policy RNG 618, DOJ and remaining fields unchanged. Wrap as format sweep-v1, paired equal to that plan, horizons [5,4]. A uses repeats 2 and weights [1]. B uses repeats 1 and weights [1,-1]. The first axis includes intake. The second varies only revised Processed. The method is exploratory. The Service Gap example was already known. No independent holdout claim.

Within each cell freeze registration, visible queue and metrics, ordered legal recipients from the engine, policy versions, masks, randomness and horizon. Random selects using 618 XOR seed. Refit the dispatch tree on training only each execution. Compare whole policies within held-out seed and task. No override or registration treatment. Use the fixed solved ruler. Never compare revised reward points across changed weights. Keep distinct action histories even if the primary measure agrees.

| Grid | Cells × seeds × actual arms × passes | Preview evaluation / training bound | Observed evaluation / training including checks | Wall limit / elapsed | SDK capacity / actual bytes |
|---|---|---|---|---|---|
| A | 2 × 2 × 7 × 3 | 84 / 240 | 84 / 129 | 420 / 97.308 s | 20 MiB / 401703 |
| B | 4 × 2 × 7 × 2 | 112 / 320 | 112 / 172 | 560 / 115.059 s | 40 MiB / 803535 |

A used 984 steps and B 1312. Each cell ran once and replayed all recorded actions without policy. A additionally regenerated exact bytes including fitted tables. B has no dedicated verify pass. Shared definitions produced identical records. No missing cells. All 28 and 56 respective held-out trials exhausted the horizon. Two seed pairs per contrast, zero extra pairs for checks. Repeated calendar mechanics and shared training preclude treating these as independent samples. No confidence intervals or causal inference.

| Cell | Horizon / weight | Training paths per pass | A run / verify / replay seconds | B run / replay seconds | SDK SHA-256 |
|---|---|---|---|---|---|
| A1 B1 | 5 / 1 | 30 | 28.133 / 18.439 / 15.724 | 18.679 / 18.068 | a22e8626a8282ad97f8ec059bf7901e89fb3419c158274b4f929ce674c84408a |
| B2 | 5 / −1 | 30 | — | 15.534 / 15.663 | fcb6317a18eaee3eed23d0f34653d22219c21abc86350fda35467e8baf3e38f2 |
| A2 B3 | 4 / 1 | 13 | 10.350 / 12.045 / 12.293 | 11.625 / 14.521 | ddaed18f30669dc058ff6b84f6e7c859ca369972654f1369dfe22b89f68c39ab |
| B4 | 4 / −1 | 13 | — | 11.630 / 9.156 | bfbe6934d579563b518a2f93a42ed4b5ec11ac4126e5a5462d0e512c778246aa |

Both seeds in A1 have 0/3 solved for first and official. At 4311 each starts DOJ, DEA. Action 2 differs, DOJ vs DPA. First leaves 0/3 untouched by trace and 0/3 administratively resolved. Unsupported among reports is unavailable (0/0). Official leaves 2/3 untouched, reports 1/3 and has 1/1 unsupported. Spending is 13500 fictional units each including initial costs. Random minus first untouched is [0,1]. Revised minus first untouched in B1–B4 respectively is [0,0], [2,2], [−1,−1], [1,1]. Solved contrasts remain zero. No reliable first-service time or unresolved censoring clock. No waiting time inferred from out-of-order events.

Effective grid SHA-256 A f7549188232ad849a3906462f0fe04f98cf4511201cce26a1414bd18e842e6a8 and B 90f15a82f4806d5b6cf1ffb75a103af0c8b9293089acccd1732ac3163b82f501. Terminal ledgers A d95f81236358080338a4b20da5e9da94bf53c89f15669ee0c2717b8d49efcef2 and B 7e6bed17ac18ea3941e496229aae42220f387ea69f01faeb20336807873e849b. Preserve the probe installation with sweep inventory de134b664c1affc3a2687e217643ed8fd580921ac8e83004e1d4372906da20e7. Later Windows status rename handling changes that inventory to ecb1a070253c3c00eb82d31a1eeb09b19f1b4890422d831f39ce7ce736ba8dd4 and fork inventory to e595c520bffe9346876d97f6d05053bd0802c1365696fa3081c350e9b801f9b3. Paired source stays 940fd4d90267f9ff96983799e3607f4db1b079b54d6d45f03029083e3235db62.

## R3b · Failure and recovery policy

A sweep occupies one queue slot. Freeze each cell ID and each pass before work. Flush Running before dispatch and preserve completed evidence before advancing. Distinguish cancellation, failure, interruption and work never started. Include only cells with all prescribed passes. Keep unstarted and incomplete rows with reason and zero matched pairs. No automatic retry. Corruption or incompatible definitions prevent inspection. Recheck hashes in a fresh trusted installation. No staging, fork or verification endpoint accepts a sweep as an ordinary parent.

The authenticated queue fixture in test_workbench submits one blocked active and three pending sweeps and refuses a fifth. One pending cancellation makes no SDK call. Active cancellation calls env.cancel once. Two subsequent timeouts each stop at the first pass. Three total calls, zero matches, retained failures on restart. A simulated crash in a running pass restores Interrupted. Mutating a ledger refuses inspection. Design fixtures reject leakage, changed registration, council input, unsupported metric contrast, bad versions, duplicate axes, Boolean weights, range and size violations. The boundary fixture admits exactly 600 seconds with 252 evaluation episodes and 480 training paths at most. Full paired-v1 and SDK validation still applies per cell.

Live cancellation after the first real step of c2 in a 2, 5, 4 horizon sweep retained c1 run and replay, cancelled c2 run, and left three passes unstarted. Matched n by cell was 1, 0, 0. A separate exact-repeat and replay test at horizons 3 and 2 preserved n=1 per contrast across restart. Metadata mismatch refused without changing the original. R3a and R3b passed locally.

## Verification ledger

Windows x64, Python 3.13.4, SDK 10.0.404, Node 22.18.0, Edge 159.0.4402.78. Separate private copies and the [7.2 environment and pins](revision-7.2-implementation.md#verification-ledger). LAB_ROOT = W, LAB_BUILD 0cc61431500d6a2cf8d436de8adb178ea0e30645701f5d727078c963d3e65adf, LAB_IDENTITY c9136f4c0abcd831bb4e288287beb264097ac6c6e26683eb13d5788627cd4b31. Kept the original receipt, bridge, CLI definition, closure and Service Gap digest. E runtime jobs under the retained 7.0 guard with two logical CPUs, 2 GiB job cap, 599 seconds and sampled private data below 1 GiB. Separate CLI parity and study supervisors briefly overlapped in different copies. Each installation used one serial worker. Treat elapsed values as observations only. No external service required. Host runs have no independent network isolation audit.

W root, existing Release CLI, all exit 0.

~~~text
dotnet build World.GOV.sln -c Release -m:1
dotnet test World.GOV.sln -c Release --no-build
dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate
dotnet run --project src/World.GOV.Cli -c Release --no-build -- research inventory ../World.GOV.Experiments
dotnet run --project src/World.GOV.Cli -c Release --no-build -- ecosystem validate ../World.GOV.Content
python -B -m unittest discover -s scripts
~~~

E root under guard.py. EDGE is the installed executable. CLOSURE, DEF and RECORD use the [unchanged reference digests](revision-7.2-implementation.md#verification-ledger). The three private probes call the original parent checks, four fork regenerations and Jobs.submit for A and B as specified above. No probe or private job records in Git.

~~~text
python -B control71.py
python -B exact.py
python -B -m dispatch_lab train --build LAB_BUILD --root W --identity LAB_IDENTITY --definition DEF --storage parity
python -B -m dispatch_lab verify --build LAB_BUILD --root W --identity LAB_IDENTITY --definition DEF --storage parity --artifact RECORD
python -B -m dispatch_lab replay --build LAB_BUILD --root W --identity LAB_IDENTITY --definition DEF --storage parity --artifact RECORD
python -B probe.py
python -B -m unittest discover -s tests -v
dotnet build tests/Control.csproj -c Release -p:EngineRoot=W
dotnet tests/bin/Release/net10.0/Control.dll W ddaf03478f327f48070a58171c41403b8e0ba223fc6142ef48d9e8fba546e07c CLOSURE
python -B tests/browser_workbench.py EDGE
~~~

* **X1.** E initial 43 tests passed. Final E 45/45, no skips, supervised 128.847 s and sampled RSS 132124672 bytes. Includes Windows rename contention, live cancellation, dispatch, council, fork and timeline controls. W zero build warnings or errors. 551 application and 17 analyzer tests, zero skips. 38 script tests. Authored 2 countries, 22 incidents, 48 sources. Committed Content 2/83/89. Committed research bundle bcc4db7c20d6b78bf599464bbff36a85bb4cb51938e94b3d282c9fd1fe058cc4 excludes working edits. E direct build clean, OriginalOverrunDisclosure at step 9 and complete snapshot matched at 12. CLI train, verify and replay all returned daac84ce78d980f86e47d9ef632df5cd80fe42dd8b16b33ab0907d6f1a61a37e.
* **X2.** R1/R2 restored on the retained installation. Parent exact and recorded replay, four regenerated whole envelopes, timeline projection and separate child replay passed. All 30 private JSON files byte-identical after recovery. Equal-score DOJ counters differed at 1–2 and recovered. DPA counters differed at 2–4. Archived council 1472d267cec92b29002edb3144d5499daa95f0253c06a82fb80803171ad3e785, RESEARCH.md dbc29e8ad98da3208d9f5c029dab5ecbad7eaa98cc4a3d52103c63e9abafae8e and manifest unchanged. Both archived registrations retain 30 trials with three deadlocks each.
* **X3.** New POST routes /preview, /sweep and /results share exact IPv4 Host with port, matching Origin, JSON and X-Lab. Tested header and body rejections, immutable evidence, stale locks, four outstanding, 256 history entries, cancellation and restart. No browser path, full snapshot, model table, training trace, token or executable input in the sweep projection. The two-grid probe took 217.912 s with sampled peak RSS 111816704 bytes and private storage 1237902 bytes.
* **X4.** Automated Edge on / passed in 83.628 s, sampled RSS 1276149760 bytes. The retry build read both earlier grids through Jobs.sweep with byte-identical result projections. Browser and final suite copies match the tested Workbench sources. Manual assistive technology, other browsers and physical devices remain unverified.
* **X5.** No public integration, release, localization, production state or scheduling change. No four-way export, withdrawal, trimmed public browser or government release rehearsal triggered. Carry prior human accessibility, rights, hosted and independent reproduction obligations separately.

| Width | Keyboard and interface evidence on the final browser run |
|---|---|
| 375 px | Template Tab order, labels, disconnected job, cancellation, closure verify and replay, draft review, both archive stops |
| 1280 × 800 | Reduced motion, original DEA fork and linked evidence, Enter on revised 4311 in the paired distribution, focused comparison heading and both operation sliders at 2 |
| 320 × 800 | DOJ fork and read-only timeline navigation, keyboard sweep design and focus, review of 28 evaluation episodes at horizons 4 and 3, start and inspect, six numeric heatmap cells and six individual bars, same action 1 difference and labelled controls with no page overflow |

## Failures and recovery

The restricted build failed to launch the WebAssembly task host (MSB4216 and MSB4027). Repeated with local package cache outside the sandbox, NuGet audit disabled, no new advisory claim. Sandbox CLI train failed at immutable hard linking (WinError 5). Repeated all three commands in fresh storage with native link permissions. The first Edge run found closure replay evidence but the status file still said Running with flushed Completed and Failed temporary files. Consistent with Windows replacement contention during observation. The precise locking process is unknown. Retry only a permission-denied status rename on Windows, at most four retries over 185 ms, never an SDK operation. Preserve failed attempts separately and review disposable storage within seven days.
