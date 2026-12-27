# Revision 7.0 · incoming architectural handoff

[Master](revision-7.md) · [Tracker](revision-7-tracker.md) · [Baseline](revision-7-baseline.md) · [Acceptance](revision-7-acceptance.md) · [Last local verification](laboratory-workbench.md)

Original entry conditions for [7.0 implementation](revision-7.0-implementation.md). Establish the smallest reproducible CPU decision. Leave ministries, policy changes, fork controls, new public contracts and rollout for later.

## Intake

1. Re-read applicable AGENTS, current trees, latest report, ADRs 045, 049–052, 055, 057 and 058 and both release runbooks. Record all three full revisions, status, relevant edits, OS, CPU, RAM, Git, SDK/runtime, Python and browser versions. Separate raw source, binary, simulation identity, study and projection digests. Check availability of retained installations without touching canonical data. Preserve historical failures.
2. Start a fresh private stationary installation with hard-link storage, reviewed Git and cached packages, .NET 10 SDK and Python 3.11+ on supported Windows/Linux x64. No pip step. Enforce offline isolation, two cores, 2 GiB and ten minutes externally. Keep scratch below 1 GiB. One worker, 10 MiB record, 128 KiB per table, 40 training leaves, 64 trajectories total, five per worker plus checks, dispatch 2–6 steps. Respect shorter plan limits. Record missing prerequisites precisely.
3. Run W checks from the [matrix](revision-7-acceptance.md). In E read README, SECURITY, CONTRIBUTING, PROTOCOL, DISPATCH, COUNCIL, RESEARCH, SERVICE-GAP and WORKBENCH. Use commands below with reviewed substitutions. ENGINE is an absolute checkout, REV its reviewed full Git base, ROOT the complete reviewed simulation root. Review the build inventory before selecting BUILD, then review discovery before selecting IDENTITY. Never pipe output into an existing selection.

~~~text
python -B build.py ENGINE REV
python -B -m worldgov_lab discover --build BUILD --root ROOT --profile reference
~~~

## Reference and controls

Use E `experiments/service-gap.json` unchanged via Workbench. paired-v1 wraps dispatch v2. DOJ schedule, training 4202, evaluation 4311–4313, random 618 XOR evaluation seed, five steps including intake, 180 seconds, one pass. Keep all seven arms. The working audit.py hash matches the definition at inspection. Choose first on 4311 for the reference. Capture the earliest pre-dispatch observation with at least two distinct legal recipients. Record action index, ordered set, before hash, prefix, selected target, resulting observation, event and audit. Confirm the precondition in a fresh replay. If absent, document the search across other evaluation seeds and use a separate reviewed synthetic registration if necessary. Do not edit the study or infer alternatives from aggregate differences.

First-run selection uses explicit arguments or LAB_ROOT, LAB_BUILD and LAB_IDENTITY. After setup `Start-Workbench.cmd` or `python -B -m workbench` uses the prepared local selection when available. Open the private printed link, keep the terminal running, choose Service gap, validate, start and inspect. Run Verify execution and Replay actions separately. Confirm complete record equality for the former and reconstructed snapshots without fitting or chooser calls for the latter. Inspect without download. Preserve the effective plan and verified evidence privately. Ctrl+C cancels and stops.

CLI control below uses the **raw** v2 dispatch-window fixture (4211–4213), a separate study. For CLI parity with Service Gap use the exact validated private definition.json produced for that Workbench job in all three commands with fresh storage. Never pass the paired wrapper to dispatch_lab. Replace DIGEST with that run's reviewed artifact identity.

~~~text
python -B -m dispatch_lab train --build BUILD --root ROOT --identity IDENTITY --definition experiments/dispatch.json --storage dispatch
python -B -m dispatch_lab verify --build BUILD --root ROOT --identity IDENTITY --definition experiments/dispatch.json --storage dispatch --artifact DIGEST
python -B -m dispatch_lab replay --build BUILD --root ROOT --identity IDENTITY --definition experiments/dispatch.json --storage dispatch --artifact DIGEST
~~~

Record cold startup/discovery, training, evaluation, verification, replay and inspection wall times separately where observable. Use one cold and three matched fresh measured runs with explicit cache conditions, raw values, median and range, process-tree peak working set and sampling interval, record/envelope bytes and peak scratch. Report episodes, steps and throughput. Keep repeats separate from sample count. Record unavailable subdivisions. Freeze hardware, workload, collection method and tolerances for 7.7. Prior 14.883 s is context only.

## Recovery and transfer

Validation may use temporary files. Jobs persist under `.local/workbench/wUUID` with mutable job.json separate from hashed evidence. SDK records persist under `.local/workbench/.local/runs/wUUID/DIGEST.json`, CLI under `.local/runs`. Closing a tab does not erase them. Seven-day age checks can block further work, with operator review and archival, no automatic purge. Export is deliberate. Do not share links, secrets, private paths or raw evidence.

Restore exact approved bytes and installation to a new private location, rehash, reopen and rerun checks. Restart marks unfinished jobs Interrupted without automatic retry. Preserve partial evidence, check for surviving workers before retiring stale locks under E guidance. Fail closed on mismatch. Keep a rebuilt candidate separately identified. Show whether existing protocol 1 and identity 1/1/1 suffice and list only demonstrated gaps.

Deliver `revision-7.0-implementation.md` with acceptance IDs, redacted results, private custody references and minimal contract delta. Pass original registration, recovery recipe, reference decision, audit definitions, ceilings and remaining gaps to `revision-7.G1-handoff.md`. Stop there.
