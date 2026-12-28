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
