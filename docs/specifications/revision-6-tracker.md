# World.GOV Revision 6 implementation tracker

13 December 2026 · [Master](revision-6.0.md) · [Baseline and checks](revision-6.1-implementation.md) · [Decision](../architecture/ADR-030-repository-boundaries.md) · [Next intake](revision-6.2-handoff.md)

Only 6.0 and 6.1 are authorized. Both belong to World.GOV on main, starting and current HEAD `c31385d15b44e7d102a3188a8d24c8589e3b61d5`. The initial clean 5.18 inspection is retained as history. Candidate R6.1-docs-1 consists of the five new documents linked here (including this tracker) and the [tracker entry](implementation-tracker.md). Uncommitted documentation only. R6.1-docs-2 supersedes the initial assessment. It inherits the local 5.19 changes and earlier discovery files. See the [source fingerprint and verification](revision-6.1-implementation.md#post-519-verification) for the exact scope. This pass updates the report, both central tracking entries and the 6.2 handoff. No new contract changes or sibling writes. Content and Experiments have no Git identity yet.

Track implementation and verification independently. Use Planned, In progress, Implemented, Verified locally, Verified in CI, Verified in production, Blocked, Deferred and Awaiting maintainer approval. CI and production observations below attach only to the baseline. For each authorized phase append a dated report naming every participating repository, starting and ending pins, inherited edits, candidate identity, contracts, compatibility, security, reproducible checks, failures and handoff. Keep prior decisions and evidence.

| Revision | Scope | Status |
|---|---|---|
| 6.0 | Master Specification | Implemented · Verified locally by byte comparison |
| 6.1 | Architecture Discovery and Inherited Verification | Implemented · Verified locally on post-5.19 candidate · 346 tests per OS and full validation · no candidate CI or deployment |
| 6.2 | Content Architecture and Repository Separation | Planned · Awaiting maintainer approval |
| 6.3 | Content Pack Manager | Planned |
| 6.4 | Content Profiles and Dependency Resolution | Planned |
| 6.5 | Schema Migration, Backup and Recovery | Planned |
| 6.6 | Cross-Repository CI/CD and Release Governance | Planned |
| 6.7 | MCP Content Ecosystem Integration | Planned |
| 6.8 | Historical, Satirical and Developer Content Separation | Planned |
| 6.9 | World.GOV Content Studio | Planned |
| 6.10 | Community Submission and Editorial Workflow | Planned |
| 6.11 | Contributor Identity and GOV Credits | Planned |
| 6.12 | Community Profiles, Achievements and Rewards | Planned |
| 6.13 | Simulation Environment and Capability Discovery | Planned |
| 6.14 | Government Red Team and Institutional Exploit Discovery | Planned |
| 6.15 | Institutional Chaos Engineering | Planned |
| 6.16 | Government Bug Bounty and Deterministic Exploit Replay | Planned |
| 6.17 | World.GOV Laboratory and Machine Learning SDK | Planned |
| 6.18 | Reinforcement Learning and Institutional Reward Hacking | Planned |
| 6.19 | Advanced Machine Learning and Multi-Agent Experiments | Planned |
| 6.20 | Research Publication and Experiment Explorer | Planned |
| 6.21 | Ecosystem Integration and Portal Consolidation | Planned |
| 6.22 | Security, Scalability and Final Release | Planned |

## Inherited obligations

Rows originate in [5.18](revision-5.18-implementation.md) unless qualified. B1, H7, H12 and H13 arise from 6.0 discovery. B2, W4, P3, R8 and R9 follow the [5.19 handoff](revision-5.19-handoff.md). Evidence comes from the [13 December inspection](revision-6.1-implementation.md). Open decisions have no recorded acceptance. Append dated evidence before closing a row.

| ID | Owner and risk | Status, evidence and remaining action |
|---|---|---|
| B1 | Maintainer · missing 5.19 baseline requested by 6.0 | Verified locally. Earlier inspection lacked 5.19. [Report](revision-5.19-implementation.md), [handoff](revision-5.19-handoff.md), ADR-031 and fingerprinted source now agree. See B2 for release. |
| B2 | Maintainer · 5.19 source selection | Awaiting approval. Hosted main still lacks the local delta. Review tracked and untracked files against R6.1-docs-2, select an immutable pin and repeat clean CI before release. |
| H1 | Repository admin · unchecked main changes | Open. Unprotected, no rulesets. Require review and successful CI build, restrict deletion and force pushes, test with a disposable PR before enforcement. |
| H2 | State operator · lost history or stopped scheduler | Open. government-state unprotected. Restrict writers and force/delete operations. Rehearse the permitted bot fast-forward and rejection of stale or unrelated writers in isolation before enabling restrictions. A universal PR gate could stop scheduled writes. |
| H3 | Actions admin · supply chain | Open. All actions allowed, SHA enforcement off. Current external uses pinned. Inventory local reusable workflows, allow required publishers and enforce immutable external actions after a rehearsal. |
| H4 | Workflow owner · token escalation | Partial. Read default, PR approval disabled. Keep these. Review every contents, issues, Pages and OIDC write job against event, actor and ref checks. Confirm bot identity and deny untrusted PR writes before any policy change. |
| H5 | Deployment owner · unauthorized publication or stalled updates | Open. github-pages allows main, admin bypass available, no reviewer rule seen. Decide reviewers and bypass explicitly. Rehearse unattended government-triggered deployment and recovery with proposed gates. |
| H6 | Owner · excess access or single administrator dependency | Open. One admin returned. Review owner recovery, collaborator roles, installed apps, keys and bot grants privately. Record a least-privilege access review. |
| H7 | Future repository owners · cross-repository compromise (6.0) | Deferred until repositories exist. Inventory credentials before integration. Prefer read-only pinned inputs and narrowly scoped short-lived grants. Establish owner, review, branch, environment and action policies independently. No inherited write trust. |
| W1 | Web QA · Chromium behavior | Verified locally. Edge 159 passed 60 samples per language at 14 sizes and 5.19 navigation at 16 sizes. Earlier Chrome checks cover 5.18. Repeat on each UI change. |
| W2 | Web QA · independent engine differences | Blocked. Firefox unavailable. Run bilingual direct routes, keyboard, focus, layout, downloads and storage checks. Record version and traces. |
| W3 | Web QA · WebKit compatibility | Blocked. No WebKit runner found. Repeat W2 on WebKit and retain separate results. |
| W4 | Accessibility reviewer · 5.19 spoken navigation | Blocked pending independent review. Edge focus checks do not establish spoken output. Test nested landmarks, translated links, zoom and keyboard return from the scroll area with a screen reader. |
| D1 | Device QA · Android | Blocked by lack of physical hardware. Perform device protocol below. |
| D2 | Device QA · iOS | Blocked by lack of physical hardware. Perform device protocol below. |
| E1 | Historical editor · unsupported causation | Awaiting maintainer approval. [German proposal](../contributing/germany-relationships.proposal.json) remains outside admission. Record source passages and treaty evidence per edge, chronology, causal wording, uncertainty, reviewer and dated decision. Exclude from migrations. |
| P1 | Release owner · wrong active build | Verified in CI and observed in production for c31385d only. Deployment 8503946138, live build report, state 73, API chain and sampled shell checks agree. Preserve these pins. |
| P2 | Release owner · incomplete recovery or broken links | Partial. Two pins restored locally. Check rendered production deep links, public receipts, disclosures, complete asset inventory and rollback authorization under the [runbook](../government-release.md). No live rollback tested. |
| R1 | Export maintainer · small-file overhead | Open. 444 raw files per current pin, 12,006 in the earlier large profile. Re-run matched seed 4202 before changing partitioning. Compare paths, bytes, cold and warm times. |
| R2 | Web maintainer · search and timeline costs | Open. Current index sizes in report. Measure decoded bytes, memory and interaction on constrained large fixtures before increasing corpus. |
| R3 | MCP owner · filesystem contention | Open. 5.18 observed deadline failures. Keep 45 seconds and full hash checks. Stop competing jobs, retry fresh base and measure busy, cancellation and timeout outcomes. |
| R4 | SDK owner · oversize or mixed publications | Ongoing. Local reader passed raw data. Preserve limits in report. Test legacy absence, corrupt hashes and exact boundaries before changes. |
| R5 | Build owner · cross-platform byte drift | Ongoing. Revision 73 had 77 identical files, 365 newline differences and two identity-bearing files. Both chains verified. Retain raw digests and semantic rows separately. Preserve writer line endings and renew draft bases after byte changes. |
| R6 | Engineering editor · stale metrics (5.17) | Deferred. Archived snapshot retained. Refresh only from a named clean verified commit with rerunnable metrics, date and reviewed translations. |
| R7 | Phase owner · resource exhaustion | Ongoing. Apply [existing and trial budgets](../architecture/ADR-030-repository-boundaries.md#resource-policy-for-future-experiments). Record peak usage, cutoff and cleanup before expanding scope. |

### Additional decisions and follow-up

| ID | Owner and risk | Status, evidence and remaining action |
|---|---|---|
| H8 | Admin · ruleset coverage | Open. Zero repository rulesets and zero effective rules on each branch. Check inherited and bypass rules separately for H1 and H2 before enforcing either. |
| H9 | Automation owner · unauthorized state writer | Open. Local workflow gates and serialization reviewed. Confirm actual token principal, permitted refs, reconciliation of stale tips and human recovery access with a disposable rehearsal. Keep initialization separately gated. |
| H10 | Deployment owner · reviewer policy | Awaiting approval. Only branch policy returned. Decide required reviewers, self-review and bypass handling. Document how scheduled deployments proceed or wait. |
| H11 | Build owner · mutable action references | Verified locally for 19 external uses pinned by SHA. Recheck upstream identities and transitive action references before integration. Keep H3 open for enforcement. |
| H12 | Security owner · private disclosure | Open. No standalone SECURITY.md found. Confirm a private reporting channel and triage owner before public onboarding. Keep reports out of the fictional register. |
| H13 | Future admins · inherited grants | Deferred. Both siblings empty. Before onboarding each, define separate ownership, reviewers, collaborator permissions, branch and environment rules and restricted Actions defaults. Review credentials separately under H7. |
| E2 | Editor · DE-REL-BORNHOLMER-BEFORE-UNITY | Pending E1. Confirm dated passages for both events. Review whether wording implies causation beyond chronology. |
| E3 | Editor · DE-ENTITY-UNIFICATION-TREATY | Pending E1. Supply direct treaty text, title, provenance and relevant dates before entity admission. |
| E4 | Editor · DE-REL-TREATY-UNITY | Pending E3 and E1. Assess operative provisions and qualify causal language. Both proposed edges remain outside published data. |
| E5 | Locale and history reviewers · incomplete passage coverage | Open. 5.18 reviewed samples. Check remaining claims and translations against passages, retain uncertainty and log corrections by stable ID. |
| P3 | Release owner · 5.19 candidate | Awaiting approval. No candidate deployment. At a reviewed pin rerun dependency and servicing checks, SDK and analyzer package probes, CI and current/previous archive rehearsal. Retain site hashes, inputs and successful run IDs. |
| P4 | Operator · rollback or state loss | Deferred to authorized recovery. Preserve last working site. Follow [recovery](../government-release.md) for containment, in-flight jobs, compatible rebuild or forward repair with both pins, events and receipts. No force reset, resends or reactivation. |
| P5 | Package owner · external distribution | Awaiting explicit authorization. Local reader checks convey no publication approval. Review license and package contents before release. |
| P6 | Federation owner · external participation | Deferred. Local simulation only. Require separate consent, transport review and authorization before onboarding or sending. |
| R8 | Web QA · 5.19 constrained timings | Open. Matched mobile search rose from 5,729 to 6,049 ms, quiet repeat 5,507 ms. Repeat timeline and search on the same fixture and browser without competing jobs before attributing cost. |
| R9 | MCP reviewer · stale draft | Ongoing. 5.19 changed both UI catalogs. Recompute the review base, restart and revalidate affected drafts before any review decision. |

For D1 and D2 record model, OS, browser, build and test date. Exercise touch menus, back and deep links in both orientations and languages, download and reopen a file, check storage after reload and clearing, try text enlargement and TalkBack or VoiceOver, and measure startup and navigation on a small screen. Attach failures and retest evidence. Desktop viewport coverage cannot close these rows.
