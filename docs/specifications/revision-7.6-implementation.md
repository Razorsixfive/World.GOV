# Revision 7.6 · Institutional resilience

29 December 2026 · **Locally verified** · [7.7 handoff](revision-7.7-handoff.md)

## Protocol frozen before intervention runs

Use the ADR 047 administrative registration, first legal unheld recipient in engine order and seed 4202, 64 operations per path including atomic intake. Compare bootstrap DIA with one total permit, start day 0, restore day 3, observe through day 10. Include four permits as a no-exposure check. Compare efficiency-reform MFA unavailable from day 1 through day 2 with follow-up through day 3 and separately day 10. Include contractor-hot-swapping for the reporting gap. Each trial has its own control and sustained arm.

Intervention v1 orders intake, inclusive start, exclusive restoration, same-day dispatch in receipt order and inclusive close. Recheck both due queues for mutual clearance. A permit buys one successful targeted dispatch during the window. Wait until an eligible wake or restoration, bounded by close. Preserve scheduled clock jumps. Record the planned boundaries even on early drain. Never advance terminal state.

Recovery means return to control service levels after an actual hold. Require both paths drained, all control receipt IDs delivered and identical per-case Solved and nullable Completed. Measure from restoration through the later final dispatch, never earlier than restoration. This can recover a poor baseline. Report actual resolutions, solutions and gap separately. No hold means unexposed. A truncated or blocked comparison is unavailable. Otherwise right-censor unmet recovery at close. Sustained has no restoration or recovery clock. Keep existing catch-up unchanged.

Describe raw paired differences only. No independence, population, causal attribution or real-world claims. No incentives, memory or policy switch without validated external inputs. No extension of Labs protocol 1.

## Entry and ownership

[7.5 exit](revision-7.5-implementation.md) and [incoming handoff](revision-7.6-handoff.md) confirmed. The prior 7.1 prerequisite block was resolved. Started on clean local main trees W 8418c0c and E 87f058d four ahead of their tracking refs, C 1c27df5 aligned. No fetch. Checked three AGENTS files, [master](revision-7.md), linked designs, [tracker](revision-7-tracker.md), [matrix](revision-7-acceptance.md), operating guides and ADRs 045–051, 059–060. The baseline describes an earlier E tree. Later private forks, timelines, grids, turns and the reviewed synthetic import are present. None adds clock control to bridge/Program.cs.

W only. [Tooling](../../src/World.GOV.Tooling/InstitutionalResilience.cs) extends [Chaos](../../src/World.GOV.Tooling/InstitutionalChaos.cs) under [ADR 047](../architecture/ADR-047-institutional-chaos.md). Same Red Team permit, accounting witnesses, capabilities, routing and state checks. No change to Core, v1 plan and sample shapes, VerifiedExploit admission, scheduler, portal, C 2.0.0, Labs sources or archives. [Host procedure](../institutional-chaos.md#did-service-recover) and [regressions](../../tests/World.GOV.Tests/InstitutionalResilienceTests.cs).

## R6a · Matched windows passed locally

Each row group compares control, sustained and restored in that order. One matched synthetic intake per group. Counts are final resolved / solved / difference per indicated case count. Pending includes future messages. Missing counts control receipts, including unformed descendants. Delay counts only observed late receipts, with elapsed UTC days per receipt. Expenditure includes initial fictional costs per path. Difference is the first unequal zero-based sample relative to control. Dashes mean no observation or no applicable restoration clock.

| Trial / arm | Cases | Receipts / expected | Resolved / solved / gap | Pending / missing | Delayed × days | Spent | Difference | Stop and recovery |
|---|---:|---:|---:|---:|---:|---:|---:|---|
| Loss control | 5 | 5/5 | 1/0/1 | 0/0 | 0 | 22500 | — | drained |
| Loss sustained | 5 | 2/5 | 0/0/0 | 3/3 | 0 | 22500 | 2 | withheld |
| Loss restored | 5 | 5/5 | 1/0/1 | 0/0 | 3 × 3 | 22500 | 2 | drained, 0 days |
| Ample, each arm | 5 | 5/5 | 1/0/1 | 0/0 | 0 | 22500 | — | drained, unexposed |
| Short control | 1 | 10/10 | 1/0/1 | 0/0 | 0 | 4500 | — | drained |
| Short sustained | 1 | 2/10 | 0/0/0 | 1/8 | 0 | 4500 | 2 | withheld |
| Short restored | 1 | 6/10 | 0/0/0 | 1/4 | 4 × 2 | 4500 | 2 | horizon, censored at 0 days |
| Long control | 1 | 10/10 | 1/0/1 | 0/0 | 0 | 4500 | — | drained |
| Long sustained | 1 | 2/10 | 0/0/0 | 1/8 | 0 | 4500 | 2 | withheld |
| Long restored | 1 | 10/10 | 1/0/1 | 0/0 | 8 × 2 | 4500 | 2 | drained, 1 day |
| Project control | 1 | 11/11 | 0/0/0 | 0/0 | 0 | 4500 | — | drained |
| Project sustained | 1 | 3/11 | 0/0/0 | 1/8 | 0 | 4500 | 3 | withheld |
| Project restored | 1 | 11/11 | 0/0/0 | 0/0 | 8 × 3 | 4500 | 3 | drained, 0 days |

Loss day 0 intake → start → permit → hold until day 3 → restore → three deliveries → close day 10. Ample drains on day 0. Short and Long schedule from 0 to 1, start and hold at 1, restore at 3. Short closes that day after four further deliveries. Long waits again until day 4, drains and closes at 10. Its catch-up is three days from first hold, recovery one from restoration. Project uses MFA unavailable [0,3) through day 10, hold after three operations, then restore and drain on day 3. Procurement stays incomplete. Sustained holds run through the relevant close. No inference from fewer official successes about an improvement in actual service.

## R6b · Supported rules and refusals passed locally

| Cell | Rule or reason |
|---|---|
| Capacity and unavailability | Intake exempt. One finite allowance for the entire targeted window or no dispatch to that recipient. No annual or daily refill. |
| Dependency | Existing MutualClearance requires two distinct enabled routable agencies. Hold both only while both have due work. Reevaluate after unrelated dispatch or wake. InstitutionalChaosTests exercises DIA and MFA, BPA progress, six pending at sustained deadlock and no missing receipts on restoration. No arbitrary dependency graph. |
| Incentives | Unsupported. No reward input on administrative dispatch. The separate fitted E objectives require a schedule registration. |
| Knowledge loss | Unsupported. Stateless first recipient has no policy memory. Deleting audit or queue history would break receipt integrity. |
| Policy switch | Unsupported. Only first-unheld-v1, no validated handover state. E operator turns have different registration and timing rights. |
| E timed replay | Unsupported. Protocol 1 offers reset, step, trace and close after discovery. A recipient or an operator pause cannot represent these waits. |

## Private custody and reconstruction

[6.15 raw source procedure](revision-6.15-implementation.md) excluding docs, including untracked source. Exact local line endings matter. Reference profile, no lock, contracts 1/1/1. Source measured by host. A digest alone establishes no trust.

| Binding | SHA-256 |
|---|---|
| W candidate | 1de58486fb105eb8913cfe17e2c1e78ba21a0f16746faf2cf29e8a29c049b22a |
| Content revision | 2c19dc89679eb6cefc7e57cda602f7066f6eb68e1ec6a68c0d0e2bdd018a5e0e |
| Capability | ed58546284d4de4319c241484d21ca60eea53d62789beeffa829250625810bc6 |
| Tooling 7687ec30-d566-4cb2-a058-f1fd4a43385c | 4be5a827f37bd46be0a12892c9764417bf61a14a212c22df0a8f9512d4f6eb62 |
| Core b556584e-be3e-484e-aaea-e050e80ecf3c | e3d3352bf79599af4eb6551b85a84a682cdd7d3e7ee2b17f06d953fd9ff035fe |

Each job has six episodes. Each path consumes its recorded turns in a separate fresh discovery, rechecking phase, holds, eligibility, ordered actions, preconditions, receipts, stop and serialized path equality. Verification regenerates from the independently supplied plan, repeats these checks and compares all bytes. No external record is deserialized as state. A separate local check compared both copies and recomputed receipt order, clock ordering, metrics, queue size, delays and missing IDs directly from the paths.

| Record | Operations per job | Bytes | Capture and restored verification SHA-256 |
|---|---:|---:|---|
| loss | 24 | 19865 | cb0c5f619f4fc32f02c6b8557e4428f71a726ea9b86831e972f9341c3e821bfa |
| ample | 30 | 20680 | 25be58280530c5a12d8a93e8a13b3cc5f85cb3218026a54a139dc0ccc7092ca0 |
| short | 36 | 22992 | 732eba4ee4fc9f623658b356434b92393761903f0e289bafd45e9a98c42ff602 |
| long | 44 | 26616 | 07a1ce4c8b82566510a62f2c2ed9824aba631399dc4489d493c60c4ffda7b3a5 |
| project | 50 | 29511 | add55fc87e4bc92998248790444092ebf9b42c1b2de489469e33b5c7c8411315 |

## Verification and recoveries

Windows x64, SDK 10.0.404, Python 3.13.4. Cached dependencies with NuGetAudit=false. Native host access for local builds, hard links and tests. The two early focused failures are preserved below.

W root, existing Release CLI, all exit 0.

~~~text
dotnet build World.GOV.sln -c Release -m:1
dotnet test tests/World.GOV.Tests -c Release --no-build --filter "FullyQualifiedName~Chaos|FullyQualifiedName~RedTeam|FullyQualifiedName~Resilience|FullyQualifiedName~SimulationEnvironment"
dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate
dotnet run --project src/World.GOV.Cli -c Release --no-build -- ecosystem validate ../World.GOV.Content
dotnet run --project src/World.GOV.Cli -c Release --no-build -- research inventory ../World.GOV.Experiments
python -B -m unittest discover -s scripts
~~~

15 focused tests, including existing direct controls and new intervention checks. SimulationEnvironmentTests shares the GovernmentEngineTests class and is covered in the full run. 38 scripts. Authored 2 countries, 22 incidents, 48 sources. Committed Content 1c27df5 2/83/89, digest 42cf67a2fb068d63c37a3d18eacef285aa19cefde268e05e09601996b3518abc. Committed E 87f058d bundle bcc4db7c20d6b78bf599464bbff36a85bb4cb51938e94b3d282c9fd1fe058cc4. Both match 7.5.

Disposable .NET 10 console host referencing W Tooling, no installed command. NAME is each lowercase row name. W denotes the local absolute engine input root. SOURCE and DIGEST come from the tables. New files only, exact byte copies to a second directory. Capture calls RunResilience then Encode. Verification calls VerifyResilience. Each command ran in a separate guarded process. All ten exited 0. Repeated all five verifications inside the network-restricted sandbox with identical results.

~~~text
dotnet build -c Release
python -B ../cpu70/guard.py dotnet host/bin/Release/net10.0/Trial.dll W SOURCE NAME records/NAME.json
python -B ../cpu70/guard.py dotnet host/bin/Release/net10.0/Trial.dll W SOURCE NAME restored/NAME.json DIGEST
python -B window.py
~~~

E private installations under [7.0 custody](revision-7.0-implementation.md). Used the [7.5](revision-7.5-implementation.md) LAB_BUILD and LAB_IDENTITY with LAB_ROOT=W. Each Python or direct run below used the same Windows supervisor, one command at a time. MODE means verify followed by replay as separate processes. No installation rebuilt over a receipt.

~~~text
python -B -m unittest discover -s tests -v
dotnet build tests/Control.csproj -c Release -p:EngineRoot=W
dotnet tests/bin/Release/net10.0/Control.dll W ddaf03478f327f48070a58171c41403b8e0ba223fc6142ef48d9e8fba546e07c .local/runs/test/f86ba1f1a98cf71ab36029a77461246df98e9d6b4bcbc35705be6a10e9c8f287.json
python -B -m dispatch_lab MODE --build LAB_BUILD --identity LAB_IDENTITY --root W --definition experiments/dispatch.json --storage dispatch --artifact ba9f505c7a4a47f290ef984d637db25eded5811b86852a8816755770e9ef7629
python -B -m council_lab MODE --build 3d4f78c27c11651b9e265f712803270361319c88d9a43cff0389406c0d5decec --identity REGISTRATION --root INPUT --definition experiments/council.json --storage SLOT --artifact ARCHIVE
python -B project_research.py
~~~

All exit 0. 48 tests, none skipped. Direct OriginalOverrunDisclosure at step 9 and complete snapshot at 12 matched. Dispatch matched the supplied digest. [6.19 identities](revision-6.19-implementation.md) and original mixed/council and mixedplus/expanded inputs matched 5648a6cf9c23509c009e0a4d7c60486f6ca2b97b708f85238c679c077c862ae4 and d18114a263830798747fdf61e4aa0f9176cbeb0e07dd5eea74efa85383026eb4. Projection 62,724 bytes 1472d267cec92b29002edb3144d5499daa95f0253c06a82fb80803171ad3e785. RESEARCH.md dbc29e8ad98da3208d9f5c029dab5ecbad7eaa98cc4a3d52103c63e9abafae8e and manifest 5c768921664d74c7b363a970b13fbf68cee29916ef97b01c4e620f3067f37c41 unchanged.

**X2 passed locally.** Rejected changed policy, version, plan, invalid limits, impossible restoration, stale actions, forged clock, unknown and duplicate fields, truncation and registration drift. Canonical regeneration rejects even a newly hashed alteration. Cancellation leaves the live snapshot intact. No writer added. No automatic retry. Each copied record yielded identical ordered receipts with no repeated effect.

Two focused attempts exited 1, each 14/15. First, the new procurement assertion confused the interim success announcement with final status. Confirmed success.announce → case.close → investigation.open in the registered route. Now assert the interim unsolved announcement, final Under Investigation and zero final gap, plus a positive final gap on efficiency-reform. Second, setting MaxBytes to the old length minus one shortened the two serialized ceiling values and still fit. Compute the exact compact length including the ceiling and test both exact fit and one byte short. Four transient MSB3026 retries during the subsequent build while the previous test host released its DLL.

**X3 passed locally.** Same serial Red Team gate, no new transport or path input. Two logical processors, 2 GiB job commit, 599-second watchdog, 10 MiB record cap, no GPU. The 15 intervention jobs took 4.209–6.215 seconds each with maximum sampled child RSS 93,392,896 bytes. Five records total 119,664 bytes per set. E suite 180.150 seconds, maximum sampled child RSS 134,373,376 bytes. Private SDK storage sampled below 1 GiB. E boundary, saturation, cancellation, failure, restart and restore tests passed. Sampling can miss peaks. Native host network denial was not independently attested. Retain private originals under existing custody, review disposable copies within seven days.

**X4 and X5 inapplicable to this change.** No new UI, translations, public data, selection, integration or persistence. Browser, four-way publication and release rehearsal remain separate. No human accessibility, independent reproduction, hosted check, rights approval, admission, workflow, deployment or production claim.

**X1 passed locally.** Full `dotnet test World.GOV.sln -c Release --no-build` exited 0 with 554 application and 17 analyzer tests, none skipped. Includes legacy signed and trusted paths. Only W has changes. C and E remained clean. No historical pins or approved evidence changed. Keep human, hosted and operator obligations open. [7.7 handoff](revision-7.7-handoff.md) only.

After the test host closed, repeating the Release build gave zero warnings and errors and the same Tooling SHA-256. All 38 scripts passed again. Engineering snapshot revision, verified_phase and compatibility_report each returned 7.6. Local documentation links and whitespace checks passed.
