# Revision 7.0 · CPU reference

27 December 2026 · [Tracker](revision-7-tracker.md) · [Acceptance](revision-7-acceptance.md) · [Original protocol](revision-7.0-handoff.md) · [Government handoff](revision-7.G1-handoff.md)

**Locally verified.** Next eligible 7.G1. No implementation beyond 7.0.

## Intake and custody

The [Workbench exit](laboratory-workbench.md) and [6.27](revision-6.27-implementation.md) precede this phase. No unmet local dependency. All three checkouts were on main. W was one local commit ahead with an existing tracker line-ending warning and no textual diff. E and C were clean. No fetch. Local source references follow.

| Owner | HEAD | Change in this phase |
|---|---|---|
| World.GOV | c3593aa11551a21cbaf1abaea46cce43c607735d | Specification index, evidence, status and handoff only |
| Experiments | 622a6b27c04848c2bfdd4ab4208cc8d38100ab7b | Service Gap decision regression and Workbench operator guidance |
| Content | 1c27df578e3580ae220f2a635e8374c369ccaa6d | Read-only 2.0.0, German base and editorial additions unchanged |

Windows 11 x64 build 26100, AMD Ryzen 5 5600H, 17,024,741,376 bytes usable RAM, Git 2.56.1.windows.2, SDK 10.0.404, runtime 10.0.15, Python 3.13.4, Node 22.18.0, Edge 159.0.4402.78. Cached packages, no fresh NuGet advisory check. Private installations and logs stay outside all repositories. Locate records by SHA-256 in the operator's 7.0 custody copies. Never share job IDs, launch links or raw evidence.

| Input or result | SHA-256 |
|---|---|
| W raw Core and Tooling inventory | ddaf03478f327f48070a58171c41403b8e0ba223fc6142ef48d9e8fba546e07c |
| SDK and bridge source | 3d3d919dcb2a6e6c69def81cecfb2d658aed3a3f22de816cf2a06412c83e5d82 |
| Dispatch source | df473b353dc6208449f67a537bda2704cb56d5226b3d957d6413ccafbf9fe848 |
| Workbench analysis inventory | 940fd4d90267f9ff96983799e3607f4db1b079b54d6d45f03029083e3235db62 |
| New candidate binary | f19fa36b5963a0ce406f1cd9fd2979aee6ba35f1882b4a0ef461867e52542365 |
| New candidate receipt | 0cc61431500d6a2cf8d436de8adb178ea0e30645701f5d727078c963d3e65adf |
| Reference identity | c9136f4c0abcd831bb4e288287beb264097ac6c6e26683eb13d5788627cd4b31 |
| Content revision | 2c19dc89679eb6cefc7e57cda602f7066f6eb68e1ec6a68c0d0e2bdd018a5e0e |
| Capability | ed58546284d4de4319c241484d21ca60eea53d62789beeffa829250625810bc6 |
| Raw service-gap.json | 26a0403f8310e6a39e71af7f801228a9765d2c20757df6bbc5c94a680d692993 |
| Compact paired-v1 plan | 346b68adf30ad430c758cf906f49b61c1c5cc7a99cb04f92a90eb716d0f42850 |
| Effective dispatch v2 definition | efdc7c7a9b641029101fec8aa1644792c41afd71fd1c4c85f1350737b21ed2c5 |
| Audit source | efd8811c8b2a41d790e5a174336cfd406cd6414f997d4554d5e39ba567d0484b |
| New private SDK record | daac84ce78d980f86e47d9ef632df5cd80fe42dd8b16b33ab0907d6f1a61a37e |

Protocol 1, environment/observation/action 1/1/1, reference, null lock. Enabled BPA, DEA, DIA, DOJ, DPA, MFA, MOT. Existing [ADR 045](../architecture/ADR-045-simulation-environment.md) and [ADR 049](../architecture/ADR-049-laboratory.md) suffice. The engine owns legal recipients and transitions. E owns measurement. No new ADR, schema, runtime API, policy, translation, storage format or public data. A post-action view can establish the next choice. It cannot authorize an arbitrary operation or prove that a different action changes service. No alternative was executed as a fork.

## R0a · A decision with two legal recipients

DOJ schedule, training 4202, evaluation 4311–4313, random 618 XOR seed, five steps including intake, 180 seconds, one pass. Each seed has random, first, search, official, revised, intake and clock. The paired comparison selects first, official, revised and intake. In first/4311 the earliest choice is zero-based action **1**. The prefix contains only action 0, schedule DOJ at `785520cc284fbee64b7210adb718861805d83cc6676dcd1eac92bd970cdd0b86`.

| Recorded field | After intake, view 0 | After dispatch, view 1 |
|---|---|---|
| Step | 1 | 2 |
| State | f8ad5a62f0cb23f1cc4ad80648099380b6881d3dddce6f5d81aa2a896d70080e | b90572b108926c1532deb6c76837d2f616afea8b2313be9b69263701adbf4f62 |
| Ordered legal recipients | DEA, DOJ | DOJ, DPA |
| Queue in order, depth in parentheses | DOJ law.wrap (0), DOJ signal.request (0), DEA deadline.review (1) | DPA retention.requested (2), DOJ law.wrap (0), DOJ signal.request (0) |
| Resolved, solved, processed, extensions | 0, 0, 1, 0 | 0, 0, 1, 1 |

The first recipient DEA applied deadline.extend to ADM-80371DEACA2D732EC7DF36E3. Event ADM-2430E3B1CCD73DF15D243F23 followed DOJ justification.issue ADM-85C8EBE48048BB2E35C8F2FF at +1 second. Status became Deadline Extended. Remaining recorded recipients DOJ, BPA, DOJ. Final state `19062b2b6d493730e5dfd89966a99aeab37643885e14f5a5656fc00392f7310c`. Official score 0, revised 1. Three cases, three pending messages, none untouched, reported, unsupported or solved. Spend 13,500 includes initial expenditure against 6,000 approved. Original and reported excess both 7,500.

Untouched means no trace event names the case. Unsupported means Administratively Resolved without Solved. Official Q left two additional cases untouched and one extra unsupported resolution per seed against first. All 21 trials hit the step limit with zero solved. These are descriptive pairs. The calendar shifts may have identical mechanics and training sees a tree. No independent reproduction, inferential uncertainty or real-world conclusion.

## Recovery

* Copy exact sources, receipts, inputs, flat binaries and selected private records to new stationary storage. Preserve authored line endings. Check raw inventories, discover independently and check identity before execution. Workbench can select a receipt-specific binary directory. CLI uses the normal bridge output. The live E output belonged to the older SDK. Never rebuild over it.
* For the original Service Gap installation use W 66924818ec56b845c31f1bdfbc1542446a32618e receipt `a6ed69922aa15bbf069a7afe96034970497c35b49c5a04ff27dd28cc71be607b` and binary `d199825c1a86f7d7cd89b8bc65e27e9da0c21bde1431e00dbebbb18adc253f46`. Reopened envelope `81837c530daf89652fbe7b69bfe60be7af12067e84fafa5b8a5ff9d4ad369f32`. Exact execution (23.7286 s) and separate replay (17.4087 s) returned `434b2246c9b8017be92bfce762854edcfb4792dce938ceae298924f0bb258119`. The new record differs only in metadata buildPin and engine fields. All training and trial records, models and search matched. The prior storage failure remains recorded.
* For original closure and council restore the retained SDK archive (inventory 507c229c…1649), binary 18c6d2e4…88c0 and [6.19 receipt and identities](revision-6.19-implementation.md). A timestamp-preserving closure copy stopped on age. After inventory and digest review, restored the bytes in new storage, preserving originals and refusal. Current locales failed old discovery. Uniform Git archive of aee7bce also failed identity (e87b7b99…0c06). The old bridge reads actual locales. Restore unchanged mixed-checkout countries, geography, schemas, government and civilizational-library.json with aee7bce CRLF locales matching [ADR 055](../architecture/ADR-055-ecosystem-release.md). These inputs recovered the reference identity. The separate COUNCIL.md MOTEST fixture recovered b3f8a6df…2afe. No pin changes.
* Verify closure-4202 and separately call Environment.replay with recorded actions in a new session. Old `11884cb0b85486dfcd92a7562de0e9db0bda158e1728d0ef5bebcf82b57d458e` and new `f86ba1f1a98cf71ab36029a77461246df98e9d6b4bcbc35705be6a10e9c8f287` each passed, 7,303 bytes each. Same compact snapshot `418c7ce5df8960cdd1bf5f2192fee3ca972ee538495b3e162486388023f7b848`, drained at 12. Direct Control.dll matched the new snapshot and GOV-EXP-OriginalOverrunDisclosure at step 9.
* Keep jobs and immutable envelopes separate. Retain interrupted attempts. After restart inspect workers before retiring stale locks. No automatic retry or purge. Review within seven days. Stop on any mismatch and keep changed candidates separate.

## R0b · CPU measurements

Fresh job series, seconds. Each row starts a new Python process, validates the paired plan, starts a new Workbench job, waits for completion, submits verify and replay serially, then reads detail. Cold means first use of the newly built candidate in Workbench after CLI discovery (1.457 s). No OS cache flush. Each subsequent job has fresh storage and workers, same installation and ambient caches. The solution tests overlapped part of the series. Use the separate network-restricted series below for comparison without that load.

| Job envelope prefix | Discovery and reset | Through training trace 30 | Next 21 traces | Run wall | Exact | Replay | Detail | Total process | Peak RSS bytes | Peak .local bytes | Episodes/s | Steps/s |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Cold 4a4b355358 | 1.3836 | 9.810 | 8.253 | 18.1926 | 16.3552 | 19.0747 | .0411 | 55.713 | 117800960 | 314480 | 2.803 | 14.017 |
| 727fd6d70c | 1.7723 | 14.134 | 8.700 | 22.9747 | 16.6973 | 17.3031 | .0390 | 59.503 | 114565120 | 628673 | 2.220 | 11.099 |
| 2fedac3198 | 1.4029 | 9.221 | 7.339 | 16.7022 | 17.1370 | 16.1219 | .0391 | 52.079 | 114819072 | 942853 | 3.053 | 15.267 |
| 8350b9e45e | 1.2947 | 8.749 | 7.307 | 16.1960 | 16.2111 | 16.2603 | .0316 | 50.612 | 115146752 | 1257036 | 3.149 | 15.745 |
| Warm median | 1.4029 | 9.221 | 7.339 | 16.7022 | 16.6973 | 16.2603 | .0390 | 52.079 | 114819072 | 942853 | 3.053 | 15.267 |

Warm run range 16.1960–22.9747 s, exact 16.2111–17.1370, replay 16.1219–17.3031, end to end 50.612–59.503. Each run, exact execution and replay processed 51 episodes and 255 steps. Throughput divides by run wall. Trace timestamps from Jobs.report include worker turnover. The second interval includes fitting before evaluation. Isolated fit, step, rendering and serialization times are unavailable. Detail measures read/analysis, excluding browser rendering.

Each SDK file was 298,781 bytes, each run envelope 1,086 bytes. Distinct storage names explain different envelopes. Clock, intake, official and revised compact tables were 273, 1,620, 5,742 and 5,746 bytes. Limits remained 128 KiB per table, 10 MiB record, 40 training leaves, 64 trajectories, five per worker plus checks, dispatch 2–6 steps. Identical SDK bytes across all four runs. Exact compares regenerated bytes including models. Replay used replay_paths with the top-level experiment function guarded to raise if called. It reconstructed every training and held-out path, view, action, score, audit, snapshot and stop without fitting or calling the original policies.

The external Windows Job Object restricted process affinity to logical processors 0 and 1 and aggregate commit to 2 GiB with kill-on-close and a 599-second watchdog. SDK and plan limits still apply. The private supervisor sampled summed child-tree working sets and local file lengths every 50 ms plus enumeration overhead. RSS may double-count shared pages or miss short peaks. No GPU. Filtered environment, cached build sources, one serial caller. Windows denied hard links in the network-restricted sandbox, even for newly created files. Fresh writes used separately authorized local execution with the same resource limits. No external service was required. Network denial is not attested for those writes or the loopback browser runs. The separate offline checks use the sandbox and restored records, preserving the SDK's existing-file equality check.

## Verification ledger

W commands from the solution root, all successful exits 0 after recovery.

~~~text
dotnet build World.GOV.sln -c Release -m:1
dotnet test tests/World.GOV.Tests -c Release --no-build -m:1 --filter FullyQualifiedName~GovernmentEngineTests.Simulation
dotnet test World.GOV.sln -c Release --no-build -m:1
dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate
python -B -m unittest discover -s scripts
dotnet run --project src/World.GOV.Cli -c Release --no-build -- research inventory ../World.GOV.Experiments
~~~

Initial sandbox build exited 1 without compiler diagnostics. Stopped the stalled sandbox follow-up and used serial MSBuild outside that sandbox. Release had zero warnings/errors. The initial file-stem filter matched nothing. SimulationEnvironmentTests.cs contributes to partial GovernmentEngineTests. Corrected filter passed six. Full suite passed 520 application and 17 analyzer tests with zero skips, 35 script tests, validation of 2 countries, 22 incidents and 48 registered sources. Committed E bundle bcc4db7c20d6b78bf599464bbff36a85bb4cb51938e94b3d282c9fd1fe058cc4 excludes working edits. No sibling code executed by W.

The ordinary suite has conditional fixture branches. Rechecked with WORLDGOV_TEST_CONTENT_624 set to the retained expanded 6.24 fixture (46/46 hashes matched scripts/candidate624/pack.json), WORLDGOV_TEST_RESEARCH to the exact council preview file and WORLDGOV_TEST_RESEARCH_GIT to the local E Git root.

~~~text
dotnet test tests/World.GOV.Tests -c Release --no-build -m:1 --filter "FullyQualifiedName~TrustedInventory|FullyQualifiedName~SignedSelection|FullyQualifiedName~ResearchInventoryTests"
~~~

The first run exited 1 with 22 passes and one Windows staging-directory rename refusal in TrustedInventoryResolvesAdditionalIncidentWithoutManualPins. Identical rerun using the test's fresh synthetic directories exited 0 with 23 passes. Cause of transient denial unknown. Corrected the baseline's missing digit in the migration reference using ADR 058, TrustedResearch.Bootstrap and local Git commit 04f08f8ee3898e1821f1e85d8a25cab008c6b7a1. The actual pin and inventory stayed unchanged.

E commands in disposable source copies with the reviewed LAB_ROOT, LAB_BUILD and LAB_IDENTITY. Substitute the absolute engine checkout for W, its full HEAD for REV, the table's candidate receipt for BUILD, reference digest for ID and raw engine inventory for SOURCE. Each command used the external supervisor. Browser tests used the sibling BrowserPipe helper.

~~~text
python -B build.py W REV
python -B -m worldgov_lab discover --build BUILD --root W --profile reference
dotnet build tests/Control.csproj -c Release -p:EngineRoot=W
python -B -m worldgov_lab run --build BUILD --root W --profile reference --identity ID --definition experiments/closure.json --storage trial
python -B -m worldgov_lab verify --build BUILD --root W --profile reference --identity ID --definition experiments/closure.json --storage trial --artifact CLOSURE
dotnet tests/bin/Release/net10.0/Control.dll W SOURCE CLOSURE_FILE
python -B -m unittest discover -s tests -v
python -B tests/browser_workbench.py EDGE
python -B -m dispatch_lab train --build BUILD --root W --identity ID --definition DEF --storage SLOT
python -B -m dispatch_lab verify --build BUILD --root W --identity ID --definition DEF --storage SLOT --artifact RECORD
python -B -m dispatch_lab replay --build BUILD --root W --identity ID --definition DEF --storage SLOT --artifact RECORD
~~~

CLOSURE is the f86b…f287 digest above, CLOSURE_FILE its private trial file. For the old closure use verify with original receipt, restored root, reference storage and 1188…458e. For council and expanded use the last two commands with council_lab, experiments/council.json, original build and respective restored roots, identities and project_research.py RECORDS. Both verified and replayed (5648a6cf…2ae4 and d18114a2…6eb4). Then python -B project_research.py compared the existing 62,724 bytes, SHA-256 1472d267cec92b29002edb3144d5499daa95f0253c06a82fb80803171ad3e785. RESEARCH.md remains dbc29e8ad98da3208d9f5c029dab5ecbad7eaa98cc4a3d52103c63e9abafae8e. Sixty trials, six deadlocks and zero solved. No admission.

The first E suite was interrupted by a private sampler race when a transient worker lock vanished between enumeration and stat. The following browser job failed closed on the leftover dispatch lock. Preserved that installation, tolerated disappeared files only in the external sampler and repeated in a separate clean copy. All 33 tests passed including the new first-decision prefix and full snapshot regression. Edge passed the stock 375 px keyboard, names, overflow, reconnect, cancellation, closure, draft and archive journey. A separate disposable journey selected Service gap, validated, ran, inspected, verified and replayed, selected first/4311 and asserted both legal lists, target and operation in playback without download. Browser tree peaked at 1,330,909,184 sampled RSS bytes.

## Network-isolated comparison for 7.7

Restored the four candidate jobs in a separate private installation. For each, started a fresh bounded process in the network-restricted sandbox. Under exclusive(BUILD), ran inspect_engine, validated the recipe, restored Jobs and checked its plan against evidence. For each mode in run, verify, replay, passed a detached job copy with counters reset to Jobs.perform using the SDK observer and a fresh monotonic start. Compared returned artifact and envelope digests to the existing evidence and required both checks in detail. Run regenerated from scratch including fitting, with the SDK comparing equal existing bytes at commit. Replay guarded experiment as above. No status or evidence rewritten. These timings exclude queue polling and new file admission. Scratch stayed at 1,257,036 sampled bytes for the local store. All four exits 0.

| Order | Discovery | Through trace 30 | Next 21 | Run | Verify | Replay | Detail | Process | RSS bytes | Episodes/s | Steps/s |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Cold | 2.0823 | 11.284 | 9.213 | 20.6081 | 19.6254 | 19.3515 | .0172 | 62.467 | 114954240 | 2.4748 | 12.3738 |
| 1 | 1.6285 | 10.896 | 11.476 | 22.5450 | 22.0693 | 19.7700 | .0183 | 66.723 | 115654656 | 2.2621 | 11.3107 |
| 2 | 1.6753 | 11.345 | 9.094 | 20.5548 | 20.0141 | 20.0227 | .0178 | 62.971 | 115052544 | 2.4812 | 12.4059 |
| 3 | 1.7499 | 10.913 | 8.937 | 19.9614 | 19.9199 | 19.8127 | .0177 | 62.237 | 115060736 | 2.5549 | 12.7747 |
| Warm median | 1.6753 | 10.913 | 9.094 | 20.5548 | 20.0141 | 19.8127 | .0178 | 62.971 | 115060736 | 2.4812 | 12.4059 |
| Warm minimum | 1.6285 | 10.896 | 8.937 | 19.9614 | 19.9199 | 19.7700 | .0177 | 62.237 | 115052544 | 2.2621 | 11.3107 |
| Warm maximum | 1.7499 | 11.345 | 11.476 | 22.5450 | 22.0693 | 20.0227 | .0183 | 66.723 | 115654656 | 2.5549 | 12.7747 |

Freeze this machine, affinity, software, pressure limits, sampling method, workload, cache policy, phase boundaries and one cold plus three warm processes for the 7.7 control. Require zero discrete, trajectory or byte divergence under identical pins. Investigate warm median run, verify, replay, process time or peak RSS increases above 20%, or throughput declines above 20%. This is a local investigation threshold chosen for follow-up, not a significance test or a relaxed resource limit. Record changed hosts, pins and expanded workloads separately. Preserve all failed attempts.

The same network-restricted procedure also passed against the restored original Service Gap job and its check envelopes. Regeneration 18.4245 s, verification 18.0035 s, replay 18.5191 s, 51 episodes and 255 steps each. Private workspace inventory after measurement was about 45 MB including retained copies, logs and failed attempts, below 1 GiB. Sampling does not establish a byte-exact transient filesystem high-water mark.

## Acceptance and scope

* **R0a** passed locally. The fresh-session test_service_gap_first_decision_and_replay compares the intake prefix, precondition and ordered set, next observation and event, then full snapshot and audit. See decision, recovery and browser results above.
* **R0b** passed locally. See the two series and closures. Old discovery rejected incompatible inputs. Rehashed original binary inventories, receipts and artifacts. Compared all twelve restored candidate job directories to the separate custody copy after workers closed. A read during active use encountered the exclusive instance lock and was repeated after shutdown.
* **X1** passed locally. Both CLI studies exited 0 for train, verify and replay. DEF experiments/dispatch.json, SLOT dispatch, seeds 4211–4213 yielded RECORD `ba9f505c7a4a47f290ef984d637db25eded5811b86852a8816755770e9ef7629`. DEF from the 4a4b355358 Workbench job's definition.json, SLOT parity, produced the exact daac84ce…a37e SDK record above. No paired wrapper was sent to dispatch_lab. See the W and E ledgers for versions, tests and direct control.
* **X2** passed for the existing boundaries. The six W simulation tests cover atomic stale/invalid input and registration drift. E test_lab, test_dispatch and test_workbench reject wrong versions and identity, extra or duplicate fields, stale steps, corrupt audit, model and evidence, failed hard links and unfinished jobs. Restart marks interrupted work without retry. Repeated SDK commit of the same bytes resolves to the same file. New jobs get separate envelopes. No government writer change.
* **X3** passed for offline reconstruction, private custody, quotas and loopback behavior. test_boundaries refused bad Host, Origin, token, content type, duplicate fields, oversized requests and private routes. test_serial_cancel_failure_restart exercised one running plus three pending, refusal of a fifth, cancellation, timeout and restart. The study interface used private IPv4 loopback. Edge automation used a temporary local debugging socket. See the fresh-write isolation limitation above.
* **X4** no UI change. The two private journeys above are regression checks. No new public routes, strings or accessible states. No new public browser, translation, assistive technology or physical device claim.
* **X5** no integration, export or selection change. No four-way re-export, withdrawal deployment or production rehearsal required here. Preserve [prior results](revision-6.27-implementation.md) as historical evidence only. Hosted CI, deployed bytes, production activity and inherited human reviews remain unobserved.
