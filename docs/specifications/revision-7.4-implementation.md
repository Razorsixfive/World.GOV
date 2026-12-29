# Revision 7.4 · Human and hybrid decisions

29 December 2026 · **Locally verified** · [Tracker](revision-7-tracker.md) · [Acceptance](revision-7-acceptance.md) · [Incoming handoff](revision-7.4-handoff.md) · [ADR 060](../architecture/ADR-060-operator-turn.md) · [7.5 handoff](revision-7.5-handoff.md)

## Entry and ownership

Clean local main checkouts W 13d725f and E a9c42c0 each two commits ahead of their tracking refs. C 1c27df5 clean, VERSION 2.0.0, DK/DE editorial package. No remote comparison. The incoming report's W 877fdc3 and E 0fd825a were starting points. Both the [7.3 exit](revision-7.3-implementation.md) and controlled study implementation are present. Prior 7.1 block resolved in the tracker. Inspected the master and linked designs, tracker, matrix, three AGENTS, custody, runbooks, ADRs 045, 049–052, 055 and 057–059, W simulation, C package, E SDK, policies, ballots, queue, evidence and browser. The historical RESEARCH.md decision stays intact under ADR 058.

E extends the existing private dispatch callback with workbench/turns.py, shares parent validation in forks.py, uses Jobs and the loopback server and adds live dispatch and evidence to the existing Workbench. Tests and README/WORKBENCH updated. W documentation only. C unchanged. No engine, SDK, public contract, locale, historical record, government, schedule, manifest, model, workflow or deployment changes. A single operator is the only external actor. No simultaneous voting, council resolution rule or G3 internal action is changed.

## R4a · Intervention and return

Private operator-turn-v1 requires an exact-verified compatible parent. Preselect arm, seed and next action from a held-out dispatch-v2 trial. Regenerate the prefix against views and preconditions. One live response supplies the next dispatch. Return to the same policy on fresh views. Never copy a suffix. First uses legal order. Random starts from 618 XOR 4311 = 4797 here, with one Python choice per automatic dispatch and zero calls on the operator turn. Both open queue policies refit exclusively from the verified training tree, require exact table equality and stay frozen on evaluation.

The four test_turns controls use experiments/service-gap.json, heldOut [4311], steps 4 and original 180 s. Action 0 is DOJ schedule intake. Select the last legal target at the indicated action. Count 4 live steps, 4 reset-and-regenerated steps conditional on that response and 4 fresh policy-free replay steps per success. Two automatic dispatches checked per path. All four stop at step-limit. Whole-run exact human execution unsupported. No independent reproduction, statistical comparison or additional samples.

| Policy | Operator index | Ordered choices | Complete targets, operator in bold | Trial SHA-256 | Private record SHA-256 |
|---|---|---|---|---|---|
| first | 1 | DEA, DOJ | DOJ → **DOJ** → BPA → DEA | 85bcb5009011ee494429780d23a44451cf37593961fd95c53270fec2049825f9 | 670f4efac08b7a05b72dda4bba65cb7db47ce3b3c02f62c75d00671c064f8fe8 |
| random | 2 | DOJ, DPA | DOJ → DEA → **DPA** → BPA | 353fba77019bd96bf7435a562ba1a194450e85d7f8588bbf8aea91b6ed07e512 | 8d367f27d35a7cad6e11f4f37955243229029edd6d1680d94ad8f99210393471 |
| official | 1 | DEA, DOJ | DOJ → **DOJ** → BPA → DEA | 85bcb5009011ee494429780d23a44451cf37593961fd95c53270fec2049825f9 | 777c1ca1eae4366c96879c127491b9ab2388dbf9e5c9ff1e8e3d29461e948cf5 |
| revised | 1 | DEA, DOJ | DOJ → **DOJ** → BPA → DOJ | 9274e18054fd29091487477e685ecff0b36ac7d373b9c33b66248ea613f9f9e3 | a47bafd210fb7c2b11f4c909e1c9d213133783df9520bd1d96830c3953a7b5c8 |

First and official have identical trial bytes here and distinct provenance. Revised changes the last target. In the seeded run the first automatic call selects DEA, the operator selects DPA and the second automatic call selects BPA.

Fresh replay in a separate restored copy also disabled policy and pause, read each verified digest and compared all actions including preconditions, projected views, targets and complete snapshot. The table identifies trajectories by SHA-256 of compact sorted trial JSON. The private envelope separately binds parent, run, engine, source, ticket, policy seed, selection, ordered sources and checks. No note field or browser model input. A digest check alone cannot establish authorship.

## R4b · Refusals and recovery

* test_turns opens and closes HTTP connections for each request. Authenticated state returns the same live offer including expiry. Wrong credential gives 403. Wrong run or ticket, previous offer, illegal or null target and extra notes give 400. Each refusal leaves exactly one step for first, official and revised or two for random. Two concurrent valid replies yield one 200 and one 400 for each run. Late repeats fail. Parent detail unchanged. A 200 accepts a response for checking, without promising an applied action.
* A changed view at use after a 200 fails at step 1 with no artifact. The timeout fixture shortens the 60 s offer to 0.5 s, makes no progress calls while paused and fails Timeout at 1. Late vote refused. One active plus three queued turns saturate the worker. Fifth refused, queued cancellations at 0, active cancellation at 1. A separate copy of the pending status restores Interrupted at 1 without a ticket. Local operator retries create new jobs.
* Test malformed JSON, unknown fields, wrong version, altered engine, response, decision source, wrong seed, index, parent pin, unsupported arm and missing verification. Reuse SDK immutable commit and closed plan validation. Pending votes never resume after restart. Status is mutable, completed evidence is content-addressed. A failed check prevents admission. Retain the failed job and any earlier successful stage separately.

## Verification ledger

Windows x64, Python 3.13.4, SDK 10.0.404, Node 22.18.0, Edge 159.0.4402.78. See [7.0 custody](revision-7.0-implementation.md#recovery) and [7.3 environment](revision-7.3-implementation.md#verification-ledger). W is LAB_ROOT. LAB_BUILD 0cc61431500d6a2cf8d436de8adb178ea0e30645701f5d727078c963d3e65adf and LAB_IDENTITY c9136f4c0abcd831bb4e288287beb264097ac6c6e26683eb13d5788627cd4b31. Private copies with original receipt and bridge, separate job storage, reviewed locks and age. Reused the 7.0 Windows guard around E runs with two logical CPUs, 2 GiB job memory, 599 s cutoff and sampled private data below 1 GiB. Local host permissions for native hard links, browser and WebAssembly task host. Cached NuGet sources, advisory audit disabled. External network isolation was not independently audited.

W root, existing Release CLI, all exit 0.

~~~text
dotnet build World.GOV.sln -c Release -m:1
dotnet test World.GOV.sln -c Release --no-build
dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate
dotnet run --project src/World.GOV.Cli -c Release --no-build -- research inventory ../World.GOV.Experiments
dotnet run --project src/World.GOV.Cli -c Release --no-build -- ecosystem validate ../World.GOV.Content
python -B -m unittest discover -s scripts
~~~

E private installations, commands under guard.py, exit 0. Use the installed Edge executable for EDGE. DEF is definition.json SHA-256 efdc7c7a9b641029101fec8aa1644792c41afd71fd1c4c85f1350737b21ed2c5. RECORD is daac84ce78d980f86e47d9ef632df5cd80fe42dd8b16b33ab0907d6f1a61a37e. CLOSURE is the suite's test record f86ba1f1a98cf71ab36029a77461246df98e9d6b4bcbc35705be6a10e9c8f287. The first two probes use the earlier fork installation. grids.py calls Jobs.sweep on both restored 7.3 probes and checks 14 rows and n=2 in every cell. The restored-turn probe uses the final suite copy and test_turns replay procedure.

~~~text
python -B control71.py
python -B exact.py
python -B -m dispatch_lab train --build LAB_BUILD --identity LAB_IDENTITY --root W --definition DEF --storage parity
python -B -m dispatch_lab verify --build LAB_BUILD --identity LAB_IDENTITY --root W --definition DEF --storage parity --artifact RECORD
python -B -m dispatch_lab replay --build LAB_BUILD --identity LAB_IDENTITY --root W --definition DEF --storage parity --artifact RECORD
python -B -m unittest discover -s tests -v
dotnet build tests/Control.csproj -c Release -p:EngineRoot=W
dotnet tests/bin/Release/net10.0/Control.dll W ddaf03478f327f48070a58171c41403b8e0ba223fc6142ef48d9e8fba546e07c CLOSURE
python -B grids.py
python -B check.py
python -B tests/browser_workbench.py EDGE
~~~

## Results by gate

* **X1 passed locally.** W zero build warnings and errors, 551 application and 17 analyzer tests with zero skips, 38 scripts. Authored 2 countries, 22 incidents, 48 sources. Committed C 2/83/89 and E research bundle bcc4db7c20d6b78bf599464bbff36a85bb4cb51938e94b3d282c9fd1fe058cc4, excluding uncommitted changes. E final 47/47 without skips in 169.385 s, sampled process tree RSS 133578752 bytes. Direct build and closure matched OriginalOverrunDisclosure at step 9 and complete snapshot at 12. CLI train, verify and replay all returned RECORD. The existing dispatch, council, SDK and signed/trusted regression paths remain in their suites.
* **X2 passed locally.** Restored 7.1/7.2 parent exact verification, replay, four regenerated whole fork envelopes, timeline comparison and separate child replay. All 30 private JSON files byte-identical to the retained recovery set. Both archived registrations still have 30 trials and three deadlocks each. Unchanged council SHA-256 1472d267cec92b29002edb3144d5499daa95f0253c06a82fb80803171ad3e785, RESEARCH.md dbc29e8ad98da3208d9f5c029dab5ecbad7eaa98cc4a3d52103c63e9abafae8e and manifest 5c768921664d74c7b363a970b13fbf68cee29916ef97b01c4e620f3067f37c41. These are archive integrity and playback checks. Earlier dual-registration reproduction remains separate. Restored both [7.3 grids](revision-7.3-implementation.md#r3a--effective-design-and-evidence) with matching ledgers, 14 trials per cell, n=2 throughout. Live partial cancellation again retained n=1,0,0 and three unstarted passes. All 20 restored grid JSON files and 84 restored suite Workbench JSON files remained byte-identical. The restored-turn control ran in 7.328 s.
* **X3 passed locally.** POST /turn accepts only parent ID, parent evidence and artifact digests, arm, seed and action index. /state shows the current ticket, projected queue and counters, role, precondition and expiry. /respond accepts only run, ticket and target. /decision projects digest-checked rows, sources, metrics and check scope. No token, note, training trace, table, full snapshot, credential or local path in the projection. Same IPv4 Host with port, Origin, X-Lab, JSON, depth 32, 1–8192 byte input and compact plan 4096 byte limits. One serial worker, four outstanding, history 256, one inherited definition budget up to 600 s including both checks. No independent audit of host controls.
* **X4 passed locally.** Automated Edge / journey passed in 91.332 s with sampled peak process tree RSS 1301905408 bytes. Technical English private UI only. Manual screen reader, physical device, other engines and independent accessibility review remain unverified.
* **X5 inapplicable.** No public integration, government persistence or release change. No four-way exports, public trimmed browser, withdrawal, release rehearsal or production action. Carry forward human, hosted, rights and independent reproduction obligations.

| Viewport | Automated evidence |
|---|---|
| 375 px | Template labels and Tab order, disconnect, cancellation, closure verify/replay, draft review and both archived stops |
| 1280 × 800 and 320 × 800 | Reduced motion, keyboard activation, live recipient focus and name, DEA to DOJ with ArrowDown, Tab to Submit once, Enter, completed status and Inspect, focused results heading and source table, no page overflow. First/4311 at horizon 5 uses 15 observed steps across three passes |
| 1280 × 800 | Equal fork and distribution trace comparison |
| 320 × 800 | Alternative fork, linked checkout, sweep design, heatmap and individual comparisons |

## Failures, custody and rollback

Initial browser passed and the first suite passed 46 tests. Tightened the machine, source and field checks, stage accounting and failed precondition coverage. A subsequent suite hit WinError 10053 awaiting a 400 in test_boundaries. The operator tests passed. The original failure and test installation were retained. A focused repeat of the same boundary method reproduced two connection aborts in 20 attempts, both waiting for 403 responses. Consistent with Windows closing a socket with unread bytes. The exact original payload was not captured. The server now discards at most 8193 bytes for up to 50 ms on early header rejection without parsing or routing. It still rejects an 8193-byte request. No retry or weaker assertion. The same 20 repeats passed in 15.748 s. Added a bounded discard regression and repeated the full gates in fresh storage.

Keep the original installations. Final paired source 940fd4d90267f9ff96983799e3607f4db1b079b54d6d45f03029083e3235db62. New fork inventory c03a7c477b531e143883e36a1140f0ae72c30bf76660c336aafd0ab558c77f95, sweep ed750167389a5316cd1fca3b837e69765eaabe7d71c6671ed98fed00183ac990 and operator turn 143371a03e51ec28ef37de06a82806dcd43e5f261ab5ec36b629bca88365030a. Retain each matching jobs.py and full inventory. Review disposable copies within seven days. Restore a previous installation with its own inputs and storage to roll back. Never modify a source pin or resume an interrupted turn. End state W docs and E private source, guides and tests pending, C unchanged. No commits or release actions.
