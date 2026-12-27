# Revision 7 implementation tracker

[Master](revision-7.md) · [Baseline](revision-7-baseline.md) · [Government](revision-7-government.md) · [Acceptance IDs and checks](revision-7-acceptance.md) · [Incoming 7.0 handoff](revision-7.0-handoff.md)

MASTER planning recorded. **Active phase none. Next eligible 7.0, awaiting IMPLEMENT.** No implementation reports or Phase 7 passes yet. Latest prior report [Laboratory Workbench](laboratory-workbench.md). No identifier remapping. Each row depends on the preceding verified local exit and outgoing handoff. W is World.GOV, E Experiments and C Content. Include X1–X5 in every row. Evidence column names expected outputs only.

| Phase and copy prompt | IDs | Owner | Test anchors | Evidence | Open decision | Status |
|---|---|---|---|---|---|---|
| [7.0](revision-7.0-prompt.md) | R0a–b | W + E | SimulationEnvironmentTests, test_lab, test_dispatch, test_workbench | CPU profile and verified decision | Confirm recoverable pins and first forkable step | Eligible |
| [7.G1](revision-7.G1-prompt.md) | G1a–b | W | GovernmentEngineTests, InstitutionalReviewTests, GovernmentPressTests | Legacy traces and three scope paths | Review service authority and storage delta | Waiting |
| [7.G2](revision-7.G2-prompt.md) | G2a–b | W | SimulationEnvironmentTests, GovernmentPolicyTests, GovernmentPublicationTests, portal | Roster and disablement matrix | Choose approved emblems and drain behavior | Waiting |
| [7.G3](revision-7.G3-prompt.md) | G3a–c | W, E if compatible | GovernmentEventTests, GovernmentPressTests, GovernmentReleaseTests, simulation and portal | Frozen comparisons and two weeks | Calibrate memory, gates, seeds and policy version before tuning | Waiting |
| [7.1](revision-7.1-prompt.md) | R1a–b | E | test_dispatch, test_lab, test_workbench, browser | Fork controls and replay pairs | Confirm parent eligibility and child encoding | Waiting |
| [7.2](revision-7.2-prompt.md) | R2a–b | E | test_workbench, browser | Timeline fixtures | Confirm frame coverage and monotonic predicates | Waiting |
| [7.3](revision-7.3-prompt.md) | R3a–b | E | test_dispatch, test_council, test_workbench, browser | Effective grid and cancellation ledger | Freeze factors, quotas and independent units | Waiting |
| [7.4](revision-7.4-prompt.md) | R4a–b | E | test_dispatch, test_council, test_workbench, browser | Takeover and refusal traces | Choose expiry and RNG consumption rules | Waiting |
| [7.5](revision-7.5-prompt.md) | R5a–b | W + E | ResearchInventoryTests, ResearchTests, test_research, both browsers | Import and withdrawal journey | Decide recipe eligibility and need for public ADR | Waiting |
| [7.6](revision-7.6-prompt.md) | R6a–b | W + E where supported | InstitutionalChaosTests, GovernmentRedTeamTests, SDK replay | Matched intervention records | Freeze recovery predicate and supported event rules | Waiting |
| [7.7](revision-7.7-prompt.md) | R7a–b | W + E, C read-only | All applicable suites and four exports | Demo and readiness report | Assess performance, human review and hosted gaps | Waiting |

## Execution contract

* MASTER edits planning documents only. IMPLEMENT selects one eligible phase. Mark it active and list unfinished IDs before changes. RESUME checks actual trees and evidence for the active phase, finishes only outstanding work and stops at handoff. With none active report the next eligible phase only. REVIEW is read-only and reports findings by severity with paths, evidence and gaps.
* Read applicable AGENTS, master and linked designs, latest verified report, relevant ADRs, runbooks and incoming `revision-<phase>-handoff.md`. Confirm dependency exits, freeze criteria, preserve unrelated edits, use private synthetic state and offline lab installations. No commits, pushes, merges, publication, admission, live workflows, production changes, remotes or deployment. Never execute submitted code, overwrite trusted evidence, omit failed trials or weaken tests.
* For each implementation append a dated tracker entry and link `revision-<phase>-implementation.md` and `revision-<next>-handoff.md` here. For 7.7 use `revision-7-final-handoff.md`. Preserve earlier evidence. Update affected user documentation. Record each ID, owner, result, tests, evidence, versions, commands, changes by repository, visible effect, failures, recovery, decisions, remaining limits and approval or hosted needs. Keep private artifacts outside Git.
* Use Active, Partially verified, Blocked or Locally verified. Keep unfinished phase identified for RESUME. On blockage record exact missing prerequisite, affected claims, completed checks and safe recovery. Clear active only after local gates and handoff. Keep prior operator obligations and human or hosted observations separate. Never start the next phase automatically.

Deferred GPU and agent work has no implementation slot. R7b carries dependencies, experiments, open questions and admission criteria forward.
