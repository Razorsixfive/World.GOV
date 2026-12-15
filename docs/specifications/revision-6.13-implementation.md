# Revision 6.13 · Simulation Environment and Capability Discovery

15 December 2026 · [Master §20](revision-6.0.md#20-revision-613--simulation-environment-and-capability-discovery) · [Intake](revision-6.13-handoff.md) · [ADR 045](../architecture/ADR-045-simulation-environment.md) · [Protocol and example](../simulation-environment.md)

## Candidate

World.GOV main started clean on e85bd1bb6dc54ed7fbbd0bd1ae1a5e9e5161e07a, three local commits ahead of origin/main. One worktree. Changes remain uncommitted on that base. Candidate without docs measured 485 files, 3,177,753 bytes and SHA-256 eee6b10346cb6a2972d4a016b8a54cbd4bbd46e051baf0d8ffa3f7f2210d996f. The digest covers sorted Git tracked and nonignored untracked paths outside docs, each line containing lowercase raw SHA-256, two spaces, path and LF. Engineering uses its own full checkout fingerprint including reports and trackers.

World.GOV.Content main 47db485413cd8be3376a1e21401e7f2906f680c2 remained clean with one worktree and no remote. Its 19 files measured 39,813 bytes and SHA-256 bfcb3ef1b8feb0a3b8d336162f9a3f7b558a6ddb6ded4b7299d1f0f216dc01b6. World.GOV.Experiments remained empty and uninitialized. No sibling changes, trust grants, new packages or ML dependency.

Read-only hosted inspection confirmed repository 1451890424, owner 71066423, admin access, one collaborator, zero rulesets and unprotected main d04dc63b6b6e29453c3da6cf4e3cccb513b99a35 and government-state 485efa428ee2b4ef6e990a81d3c23962b93b4689. Actions allows all without enforced SHA pins. Default permissions are read with PR approval disabled. Private vulnerability reporting is off. The observed successful CI and Pages runs belong to hosted main only. No live state, federation traffic, workflow changes or candidate release. Participation remains blocked under G1 and G2.

## Acceptance evidence

[Six simulation tests](../../tests/World.GOV.Tests/SimulationEnvironmentTests.cs) use disposable catalog copies and the existing locked profile. Run the application test project with the filter FullyQualifiedName~GovernmentEngineTests.Simulation.

| Criterion | Evidence |
|---|---|
| Discovery | Seven agencies, twelve registered plans and seven schedule starts on the reference checkout. The synthetic MOTEST ministry dispatched through its registered route without a code change. Relocating an agency directory preserved descriptor bytes. Unknown handler and schema version rejected. |
| Compatibility | Verified production selection with two packs and the exact resolver lock. A changed reference manifest byte, another profile, lock, environment version, observation version or action version prevented reuse. |
| Execution | Parallel instances independently completed matching trajectories for every registered plan. Compared initial decisions with direct engine calls, complete event IDs and budget totals for drained direct batches and UTC schedule IDs for all schedule starts. Tested blocked and step-limited queues, prior snapshot stability, cancellation, stale actions, reset and overlong or divergent replay. |
| Isolation | No state input or export API. The private loaded ministry still executed after invalidating the source file. Replay left the current frame unchanged. The Web client has no environment instance or storage key. No cross-session transport exists. |
| Integrity | Engine accounting, case references, chronological audit, constitutional receipts and historical references remain under existing validation. The only shared engine refactor extracts the original route eligibility predicate. The scoped loader and one-operation configuration are opt-in. No new historical assertion or simulation credit. |

## Resource observations

Two separate Windows Release processes discovered the authored reference catalog in 2,029 and 1,836 ms with other verification running. Seed 4202, step budget 256, administrative-closure then first available dispatch drained after 12 operations in 181 and 160 ms. Both emitted the same 5,362-byte compact snapshot with SHA-256 8945cd54c1e6c9483f0e329b91856ac62374bba93e4b2d54483b35ff7571397b. Each repeated replay five times with exact byte comparison. Warm observations ranged from 18.58 to 35.75 ms and peak observed working set reached 75,931,648 bytes. Reference revision 2c19dc89679eb6cefc7e57cda602f7066f6eb68e1ec6a68c0d0e2bdd018a5e0e and capability digest ed58546284d4de4319c241484d21ca60eea53d62789beeffa829250625810bc6 apply to these inputs.

A separate synthetic catalog used a long repeated problem placeholder to exceed 4 MiB. Step zero survived and a constitutional action then succeeded. Peak observed during rejection was 114,835,456 bytes. A first 129-agency fixture copied incompatible scheduled scenario references and failed catalog validation. Removing those schedules from the synthetic copies reached the registry bound and failed closed. No thresholds changed. In-process byte budgets govern accepted data. Wall time is cooperative and the host controls total resource use across instances.

## Validation and compatibility

The initial sandbox build stopped without compiler diagnostics. The host SDK build succeeded. The first Windows suite passed 445 application and 17 analyzer tests. The first Debian suite passed 444 application and 17 analyzer tests and exposed one new test using uppercase BPA for a lowercase directory. Corrected the test path to bpa. The only non-documentation difference from that first candidate (68338bc8c8b6170d20d2108ecb2ebdfc02a7f840a066bd40bdb02a665a46708f) is this fixture correction. Windows browser, timing and migration rehearsals used the same runtime sources.

Windows passed seven recovery and twelve BrowserPipe tests. Rehearsed the existing profile migration and restore against disposable copies of local archive pins 25, 26, 72 and 73. Production, original, migrated and restored profile projections passed publication verification and state digest checks. All sixteen Windows output directories matched the 6.12 baseline byte for byte, 353 files per selection at the first two pins and 444 at the later two. The SDK read migrated 73 with publication 1e4d210e6fbd74522b0f0d99a649496093c3003794fc0e96889f3cd30258db60. The separate restored preview verified 66 cases and 137 reports.

After the path correction, Windows and Debian WSL SDK 10.0.404 Release builds each finished with zero warnings and errors. Each passed 445 application tests including MCP process checks and 17 analyzer tests with zero skips. Both validated 2 countries, 22 incidents and 48 registered sources. Debian used local package sources and passed seven recovery tests. No independent new dependency audit.

Chromium 158.0.8127.107 passed 60 route samples per language at 14 sizes, including bilingual library, postmortem, Museum and canonical government journeys. Navigation passed at 16 viewports per language. The separate Engineering and legacy fallback run passed 14 sizes with 53 assets and zero errors. Mobile sizes are emulations. No Firefox, WebKit, spoken output or physical device claim.

Debian passed all sixteen independent projections and the SDK read at 73 with publication 6e7e2593654dca503a7e8901ad759db6fd430d01ee2c43296f9f8161058cfc87. Each migrated comparison found 77 identical files, 274 newline-only differences at 25 and 26 or 365 at 72 and 73, plus two files with publication and API hash fields. Verified page hashes, compiler evidence, dates, source IDs, titles and URLs, uncertainty and exclusion of pending German relationships.

The 200-country seed 4202 desktop timeline and search took 908 and 1,109 ms. Constrained runs took 5,744 and 6,270 ms, then 5,257 and 7,003 ms. Renderer peaks were 355,430,400, 319,279,104 and 333,029,376 bytes respectively. Search varied on either side of the prior constrained 6,339 and 6,351 ms. Timeline and search decoded 2,625,035 and 3,291,190 bytes on desktop. Retain the existing budgets and repeat before scaling. No new MCP scale result or benchmark admission.

## Engineering and continuation

Use the [Engineering procedure](../engineering/README.md) for the exact checkout including these reports and both trackers. Read the generated attempt, suite and coverage counters and final two-stage browser evidence. Later edits require fresh receipts. Keep release verification separate on a selected clean commit. [Revision 6.14 handoff](revision-6.14-handoff.md) is planning only.
