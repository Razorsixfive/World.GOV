# Revision 7 implementation tracker

[Master](revision-7.md) · [Baseline](revision-7-baseline.md) · [Government](revision-7-government.md) · [Acceptance IDs and checks](revision-7-acceptance.md) · [Incoming 7.0 handoff](revision-7.0-handoff.md)

**No active phase. Revision 7 ends here. No next eligible revision.** Latest [7.7 verification](revision-7.7-implementation.md). [Final handoff](revision-7-final-handoff.md). No identifier remapping. Each row depends on the preceding verified local exit and outgoing handoff. W is World.GOV, E Experiments and C Content. Include X1–X5 in every row. Pending rows list expected evidence.

**7.7 maintenance correction** · [Counter ministries and reviewed dispatch](revision-7-maintenance.md). The public registration now includes eleven offices. BPA refers monthly work to MSC, MAS, MPTS and MDT by default. Optional one-time intake and research activation remain separate owner decisions. G1–G3 and R0–R7 below remain the original evidence.

| Phase and copy prompt | IDs | Owner | Test anchors | Evidence | Open decision | Status |
|---|---|---|---|---|---|---|
| [7.0](revision-7.0-prompt.md) | R0a–b | W + E | SimulationEnvironmentTests, test_lab, test_dispatch, test_workbench | [CPU profile and decision](revision-7.0-implementation.md) | Recovered originals, action 1 on first/4311 | Locally verified |
| [7.G1](revision-7.G1-prompt.md) | G1a–b | W | GovernmentEngineTests, InstitutionalReviewTests, GovernmentPressTests | [Traces and three ledgers](revision-7.G1-implementation.md) | Private P-17 authority, unchanged v1 records | Locally verified |
| [7.G2](revision-7.G2-prompt.md) | G2a–b | W | SimulationEnvironmentTests, GovernmentPolicyTests, GovernmentPublicationTests, portal | [Roster and disablement matrix](revision-7.G2-implementation.md) | Registry, clock and broadcast. Drain committed work | Locally verified |
| [7.G3](revision-7.G3-prompt.md) | G3a–c | W, E if compatible | GovernmentEventTests, GovernmentPressTests, GovernmentReleaseTests, simulation and portal | [Six comparisons](revision-7.G3-ledger.md) and [two weeks](revision-7.G3-weeks.md) | Private schedule-v1, contextual-v1, inspect-only internal choices | Locally verified |
| [7.1](revision-7.1-prompt.md) | R1a–b | E | test_dispatch, test_lab, test_forks, test_workbench, browser | [Fork controls and replay pairs](revision-7.1-implementation.md) | Verified held-out first only, private first-fork-v1 | Locally verified |
| [7.2](revision-7.2-prompt.md) | R2a–b | E | test_timeline, test_forks, test_workbench, browser | [Timeline fixtures and replay](revision-7.2-implementation.md) | Final case fields only, bisect complete cumulative choice divergence | Locally verified |
| [7.3](revision-7.3-prompt.md) | R3a–b | E | test_dispatch, test_council, test_workbench, browser | [Effective grids and cancellation ledger](revision-7.3-implementation.md) | Horizon and processing weight, 2–4 cells, descriptive seed pairs | Locally verified |
| [7.4](revision-7.4-prompt.md) | R4a–b | E | test_dispatch, test_council, test_turns, test_workbench, browser | [Operator traces and refusals](revision-7.4-implementation.md) | One local operator, up to 60 s within budget, skip override draw, resume frozen policy | Locally verified |
| [7.5](revision-7.5-prompt.md) | R5a–b | W + E | ResearchInventoryTests, ResearchTests, test_research, both browsers | [Import and withdrawal](revision-7.5-implementation.md) | Built-in Dispatch reference, no new admission | Locally verified |
| [7.6](revision-7.6-prompt.md) | R6a–b | W, E compatibility only | InstitutionalChaosTests, GovernmentRedTeamTests, SDK replay | [Matched windows](revision-7.6-implementation.md) | First unheld, return to control service, censor at close | Locally verified |
| [7.7](revision-7.7-prompt.md) | R7a–b | W + E, C read-only | All applicable suites and four exports | [Readiness report](revision-7.7-implementation.md), [demo](../readiness-demo.md) and [final handoff](revision-7-final-handoff.md) | No migration or release. Human and hosted evidence open | Locally verified |

## Execution contract

* MASTER edits planning documents only. IMPLEMENT selects one eligible phase. Mark it active and list unfinished IDs before changes. RESUME checks actual trees and evidence for the active phase, finishes only outstanding work and stops at handoff. With none active report the next eligible phase only. REVIEW is read-only and reports findings by severity with paths, evidence and gaps.
* Read applicable AGENTS, master and linked designs, latest verified report, relevant ADRs, runbooks and incoming `revision-<phase>-handoff.md`. Confirm dependency exits, freeze criteria, preserve unrelated edits, use private synthetic state and offline lab installations. No commits, pushes, merges, publication, admission, live workflows, production changes, remotes or deployment. Never execute submitted code, overwrite trusted evidence, omit failed trials or weaken tests.
* For each implementation append a dated tracker entry and link `revision-<phase>-implementation.md` and `revision-<next>-handoff.md` here. For 7.7 use `revision-7-final-handoff.md`. Preserve earlier evidence. Update affected user documentation. Record each ID, owner, result, tests, evidence, versions, commands, changes by repository, visible effect, failures, recovery, decisions, remaining limits and approval or hosted needs. Keep private artifacts outside Git.
* Use Active, Partially verified, Blocked or Locally verified. Keep unfinished phase identified for RESUME. On blockage record exact missing prerequisite, affected claims, completed checks and safe recovery. Clear active only after local gates and handoff. Keep prior operator obligations and human or hosted observations separate. Never start the next phase automatically.

Deferred GPU and agent work has no implementation slot. R7b carries dependencies, experiments, open questions and admission criteria forward.

## 27 December 2026 · 7.0 locally verified

Activated with R0a–b and X1–X5 outstanding after the [Workbench exit](laboratory-workbench.md). [Report and commands](revision-7.0-implementation.md) · [7.G1 handoff](revision-7.G1-handoff.md).

R0a and R0b passed. First/4311 chose DEA from DEA, DOJ at action 1. Four fresh jobs, four network-isolated regenerations, exact verification, policy-free replay and CLI parity agreed within the new pins. Original Service Gap, closure and both council registrations recovered under their own pins. Offline warm median run 20.5548 s for 255 steps. No new contract.

X1–X3 passed for applicable local checks, including 520 application, 17 analyzer, 35 script, 33 E tests, signed/trusted fixtures and two private browser journeys. Fresh hard-link writes and browser checks ran outside the network-restricted sandbox. Separate isolated regeneration matched the records. Retain the report's failed attempts and scope limits. X4 and X5 introduced no public UI or integration obligation. No hosted observation, release, independent reproduction or G1 implementation.

## 28 December 2026 · 7.G1 locally verified

Activated 27 December with G1a–b and X1–X5 outstanding after verified 7.0. [Report, commands and recovery](revision-7.G1-implementation.md) · [Source traces](revision-7.G1-trace.md) · [7.G2 handoff](revision-7.G2-handoff.md).

G1a passed on six selected triggers and 20 released rows. Two healthy returns concealed closed counters. G1b passed with 4, 5 and 8 decisions. Private permit-v1 adds MSC, BPA verification and separate MFA funding. Seven-office control unchanged. Only W changed.

X1–X3 passed applicable local gates, including 526 application, 17 analyzer and 35 script tests, authored validation, original closure replay, archive recovery and local release rehearsal. X4 had no changed public UI. Bilingual press checks passed. X5 had no changed integration. Retain the report's failed attempts, prior human and hosted obligations and known rollover gap. No admission, deployment or G2 work.

## 28 December 2026 · 7.G2 locally verified

Activated with G2a–b and X1–X5 outstanding after verified 7.G1. [Report, matrix, commands and recovery](revision-7.G2-implementation.md) · [7.G3 handoff](revision-7.G3-handoff.md).

G2a passed on ten private service-v1 trials with 36 decisions, two verified applicant receipts and no public approvals. G2b passed independent MAS, MPTS and MDT pauses, restart, restoration, cancellation and single consumption. The seven-office control and G1 ledgers remain available. Only W changed.

X1–X4 passed applicable local gates. Clean Release, 542 application, 17 analyzer and 35 script tests, authored validation, both committed sibling inventories, original replay, local release rehearsal and trimmed bilingual Edge checks passed. Retain the report's failed attempts, including the initial preview directory move failure. X5 had no changed ecosystem integration. No production or hosted verification, admission, independent reproduction or G3 implementation. Carry rollover, human review and earlier obligations forward.

## 28 December 2026 · 7.G3 locally verified

Activated with G3a–c and X1–X5 outstanding after verified 7.G2. [Report, failures and recovery](revision-7.G3-implementation.md) · [ADR 059](../architecture/ADR-059-schedule-rehearsal.md) · [7.1 handoff](revision-7.1-handoff.md).

G3a passed six 98-day matched pairs across two rosters. Fewer repeated optional decisions and stories, unchanged required throughput and service within roster. G3b passed recorded choice replay, disabled owners, rollover, recovery, saturation and rollback. G3c passed localized press and receipt checks. The pinned Labs recipient action cannot express internal choices. Use the separate first/4311 example.

W only. X1–X4 passed locally, 547 application, 17 analyzer and 35 script tests plus authored validation, direct controls, synthetic release and bilingual Edge. X5 had no changed ecosystem integration. Retain calibration headline failure, corrected quiet-day assertion, callback capacity fix, separate before/after hashes and sandbox failures in the report. Original workflow retains the legacy rollover limitation. No production migration, hosted verification, admission, independent reproduction, reader panel or fork work.

## 28 December 2026 · 7.2 blocked before activation

[Prerequisite inspection](revision-7.2-implementation.md) found no 7.1 local exit or outgoing handoff. R1a–b remain unverified. R2a–b and X1–X5 remain outstanding for 7.2. No active phase. Follow the [7.1 handoff](revision-7.1-handoff.md) under a separate IMPLEMENT 7.1 instruction, then recheck eligibility before starting 7.2.

## 28 December 2026 · 7.1 locally verified

Activated after G3 with R1a–b and X1–X5 outstanding. [Report, failures, recovery and evidence](revision-7.1-implementation.md) · [7.2 handoff](revision-7.2-handoff.md). This exit resolves the earlier prerequisite block.

E added private first-fork-v1, admission and comparison. R1a passed four first/4311 pairs, fresh execution and policy-free replay, unchanged parent and restored-copy replay. R1b passed refusal, active-session isolation and short-path tests. X1–X4 passed locally with 36 E tests, direct closure control, Edge and W validation. X5 had no integration change. C unchanged. Human review, hosted checks, rights and independent reproduction remain separate. No 7.2 work started.

## 29 December 2026 · 7.2 locally verified

Activated after verified 7.1 with R2a–b and X1–X5 outstanding. [Timeline report, commands, failures and recovery](revision-7.2-implementation.md) · [7.3 handoff](revision-7.3-handoff.md).

E added synchronized private inspection. R2a passed four restored pairs and linked keyboard checkout. R2b passed recovering counters, bounded search, missing data and stop fixtures. X1–X4 passed locally with 40 E tests, direct closure, CLI parity, Edge, 551 W application tests, 17 analyzer tests, 38 script tests and both committed inventories. X5 had no integration change. W documentation only, C unchanged. Waits and intermediate case snapshots unavailable in actual pairs. Keep prior human, hosted, rights and independent reproduction obligations open. No 7.3 work started.

## 29 December 2026 · 7.3 locally verified

Activated after verified 7.2 with R3a–b and X1–X5 outstanding. [Study report, grids, failures and recovery](revision-7.3-implementation.md) · [7.4 handoff](revision-7.4-handoff.md).

E added private controlled dispatch studies. R3a passed two and four cells, budget checks, matched distributions and keyboard trace comparison. R3b passed refusal, saturation, active and pending cancellation, partial results, repeat accounting and restart. X1–X4 passed locally with 45 E tests, direct closure, CLI parity, restored forks and archives, Edge, 551 application, 17 analyzer and 38 script tests plus both committed inventories. X5 had no integration change. W documentation only, C unchanged. First-service waits unavailable. Preserve human, hosted, rights and independent reproduction obligations. No 7.4 implementation.

## 29 December 2026 · 7.4 locally verified

Activated after verified 7.3 with R4a–b and X1–X5 outstanding. [Report, failure and recovery](revision-7.4-implementation.md) · [ADR 060](../architecture/ADR-060-operator-turn.md) · [7.5 handoff](revision-7.5-handoff.md).

E added private operator-turn-v1. R4a passed on first, seeded random, official and revised with conditional regeneration and restored offline replay. R4b passed single-use, stale, illegal and failed responses, reconnect, timeout, saturation, cancellation and interruption. Whole-run human execution unsupported.

Applicable X1–X4 passed locally. E 47 tests, direct closure, CLI parity, restored forks and grids, Edge keyboard journeys and 20 repeated HTTP boundary checks after a Windows abort. W 551 application, 17 analyzer and 38 script tests plus authored and committed sibling validation. X5 had no integration change. W documentation only, C unchanged. Carry forward human accessibility, hosted, rights and independent reproduction obligations. No static import work.

## 29 December 2026 · 7.5 locally verified

Activated after verified 7.4 with R5a–b and X1–X5 outstanding. [Report, commands and hashes](revision-7.5-implementation.md) · [7.6 handoff](revision-7.6-handoff.md).

W supplied the bilingual synthetic reference. E reviewed and confirmed the fixed plan privately. C unchanged. R5a passed from both downloads through comparison, restored exact verification and replay. R5b passed strict refusal, isolation, legacy playback and withdrawal. X1–X5 passed locally including 551 application, 17 analyzer, 38 script and 48 E tests, direct control, CLI parity, both archived council replays, Edge and eight fixed-time exports. No new public contract. Carry forward human, hosted, rights and independent reproduction obligations. No resilience work started.

## 29 December 2026 · 7.6 locally verified

Activated after verified 7.5 with R6a–b and X1–X5 outstanding. [Report, failures, recovery and hashes](revision-7.6-implementation.md) · [ADR 047](../architecture/ADR-047-institutional-chaos.md) · [7.7 handoff](revision-7.7-handoff.md).

W added private matched intervention records, recorded-turn replay and recovery windows. R6a passed five restored comparisons including same-day recovery and censored follow-up. R6b passed the supported rules and explicit limits. E protocol 1 cannot express timed holds. E and C unchanged.

X1–X3 passed locally with 554 application, 17 analyzer, 38 script and 48 E tests, authored validation, both committed inventories, direct control, Dispatch and two council archive checks. X4 and X5 had no changed UI or integration. Human, independent and hosted review remain open. No release action or 7.7 implementation.

## 30 December 2026 · 7.7 locally verified

Activated with R7a–b and X1–X5 outstanding after [7.6](revision-7.6-implementation.md). [Incoming handoff](revision-7.7-handoff.md) · [Results, commands, failures and recovery](revision-7.7-implementation.md) · [Demonstration](../readiness-demo.md) · [Final architectural handoff](revision-7-final-handoff.md).

R7a passed the matched CPU control, six held-out pairs, rollover, rollback, restored interventions, private and public browser journeys, archive controls and eight fixed-time exports. Warm run median 20.4738 s, 255 steps. Worker startup dominates. R7b links four questions to receipts and distinguishable trials. X1–X5 passed locally. W added rollback regression and documentation, E checked fork boundaries and updated its guide, C read-only. 555 application, 17 analyzer, 38 script and 48 E tests passed.

No active or pending phase. Preserve earlier operator obligations, independent review, human accessibility, reader and hosted gaps. No release, live change, GPU or agent implementation.

### Local preview follow-up · 30 December 2026

The [launcher](../development.md) now uses the [validated study inventory](../architecture/ADR-058-research.md) for both local Lab choices. With Content 3 and Lab 2, isolated staging listed council-1.0.0 and council-third-seat-1.0.0 at Experiments `25e6c9b`. Both local modes yielded the same index SHA-256 `40fce3c03bf16f62a5924d63d2d2106b63458fef8ad7e8cebbbe9d0f959c14b6` on these checkouts. Edge verified both local lists and the 12 Third Seat trials in both languages across 13 viewport widths. The application and analyzer suites passed 557 and 17 tests respectively before final markup cleanup. The final Release build and all 38 script tests passed. No change to production selection or phase eligibility.
