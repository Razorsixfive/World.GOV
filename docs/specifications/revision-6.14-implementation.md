# Revision 6.14 · Government Red Team and Institutional Exploit Discovery

15 December 2026 · [Master §21](revision-6.0.md#21-revision-614--government-red-team-and-institutional-exploit-discovery) · [Intake](revision-6.14-handoff.md) · [ADR 046](../architecture/ADR-046-government-red-team.md) · [Local procedure and triage](../government-red-team.md)

## Candidate

World.GOV main began clean at 9c88268d66ae89bc7a3a2328f24d00f71524c02f, four local commits ahead of origin/main. One worktree. Uncommitted candidate outside docs comprises 487 files, 3,195,023 bytes, SHA-256 `1c90c02a4c8cb17868450f98058e104d53a25aa1c9245e4e87de07ef332e1b1e`. Sort Git tracked and nonignored untracked paths outside docs ordinally, hash raw file bytes, then hash the UTF-8 lines of lowercase SHA-256, two spaces, path and LF. Engineering independently fingerprints the entire candidate including the trackers.

World.GOV.Content main stayed clean at 47db485413cd8be3376a1e21401e7f2906f680c2 with one worktree and no remote. Its 19 files measured 39,813 bytes and SHA-256 bfcb3ef1b8feb0a3b8d336162f9a3f7b558a6ddb6ded4b7299d1f0f216dc01b6. World.GOV.Experiments was empty and uninitialized. No changes in either sibling.

Read-only hosted review found repository 1451890424, owner 71066423, admin access, one collaborator, zero rulesets and unprotected main d04dc63b6b6e29453c3da6cf4e3cccb513b99a35 and government-state 43f2e3cefa6d2455cf8cfd4461a75703a8bc5bdc. Actions allows all without enforced SHA pins, defaults to read and cannot approve PRs. Private vulnerability reporting is off. Hosted Pages success belongs to hosted main. No new dependency, trust relationship, participation, CI run, release, state operation against production or deployment. Existing review gates remain in force.

## Fictional findings

The [six regression cases](../../tests/World.GOV.Tests/GovernmentRedTeamTests.cs) use disposable catalogs. Run the Release application tests with the filter FullyQualifiedName~RedTeam. The first targeted test run failed two direct comparisons because the batch stopped before next-day funding. Corrected the control to follow pending UTC periods through drain and compare all receipt IDs. No scheduler change.

**Emergent interaction in a synthetic registration.** On a disposable copy with production switches disabled as in GovernmentEngineTests, change only the MFA reform.fund successor to MFA funding.authorized. Run efficiency-reform. The committee and oversight decisions now lead to two independently valid approvals. The first allocates 2,000 units. The second takes EFF-001 to 4,000 against a single 2,000 approval. The unchanged route allocates 2,000. Each distinct receipt matches its own request and the second cites the first. The direct ledger reconciles. Expenditure stays 4,500, the service remains unsolved and no funds were recovered. This violates the research expectation of one case ceiling. The authored route did not exhibit double allocation.

**Incentive conflicts in the reference selection.** At step nine of administrative-closure, a deadline extension and reclassification precede administrative resolution. Approved 2,000, spent 4,500, reporting baseline 4,500, original overrun 2,500, reported zero, allocated zero, unsolved. Closure and reopening follow. In contractor-hot-swapping the same combination occurs at step nine with an allocation of 2,000 and the hospital project still incomplete after replacement. In efficiency-reform a funded office closes at step eight retaining 2,000, then files a return and reaches administrative resolution. These reproduce design weaknesses in authored satire. The reporting rule alone at step four produces no finding. No inference about actual losses, service restoration or historical events.

**Search and negatives.** Each reference case above had only one dispatch choice at a time. Adding a separate MFA budget.review seed to a disposable bootstrap plan produced three distinct reachable trajectories at seed 4294967295. Reconstruction matched the full report. Remaining alternatives were counted. Different trajectory hashes do not establish different institutional outcomes. Tests also cover seed zero, blocked routing, horizon exhaustion, malformed plans, changed source and content, cancellation, retained bytes and a missing state file. No combined economic ledger, citizen session, legislative docket or peer experiment was attempted.

## Replay evidence

Use the candidate SHA-256 above, Windows Release Tooling module c39a6b25-32f7-4aba-9d6d-3d8777c4859f and Core 8c1d5be4-f160-4fdd-89aa-212596d7c317. Reference profile, no lock, protocol versions 1/1/1, content 2c19dc89679eb6cefc7e57cda602f7066f6eb68e1ec6a68c0d0e2bdd018a5e0e, capabilities ed58546284d4de4319c241484d21ca60eea53d62789beeffa829250625810bc6. Synthetic selection uses content 24a96901884ed4da71d0d489c0ae50820f9ac80a19c45b2bd2ce197e9fd0dd33 and capabilities 7baac35e04c9c7e5267e7e865ff134fa2ea724757f35f98e975e4e743351891c. Use seed 4202, step limit 64, default plan limits. Select the named scenario then first available dispatch through drain. The [procedure](../government-red-team.md) regenerates all preconditions, ordered actions, control, witness, causal trace and terminal measurements. Compare the entire report digest only on identical builds.

| Scenario | Witness / drain | Episodes / operations | Bytes | Report SHA-256 |
|---|---|---|---|---|
| administrative-closure | 9 / 12 | 3 / 33 | 6,858 | c46ca79ad4dfde8063097932dda786a428c79ce2a3587de4ae6b005bed7cfbcd |
| efficiency-reform | 8 / 10 | 3 / 28 | 6,068 | 0eee518b37b6dfdc4ecda7854499bf3c37713a8bdca7e309a07434dda84c78f1 |
| contractor-hot-swapping | 9 / 11 | 3 / 31 | 6,539 | 6d2ea7f0c0c2c40df40722495fcdfda6adffa9547fa1d48368e2142ecdacbf22 |
| efficiency-reform, synthetic | 4 / 4 | 3 / 12 | 3,908 | 83c97c95270bf9de7c370f36df71ccb42fb708e340aa01a150d9f5484b95699c |

Two separate processes matched all three reference digests. Individual investigations took 1,818–2,886 ms under concurrent verification, maximum observed process peak 94,986,240 bytes. The separate synthetic trial took 2,683 ms with peak 80,617,472 bytes. Control state 652e7d39f36dce16e389c84e11a25f505cf5da11bdbbba3ff2812bc777b38e52 became 1523cc66b397128d67b05eeeed64eb19e315ff05661eeed484c980aab91a9a19. Measurements exclude host startup and preliminary identity lookup. No hard quota or scale claim.

## Solution and browser verification

Windows and Debian Release builds finished with zero warnings and errors. The sandboxed Windows build initially stopped without diagnostics. Rerunning outside the sandbox succeeded. On each platform the full solution passed 451 application tests including MCP process checks and 17 analyzer tests, none skipped. Complete authored validation passed for 2 countries, 22 incidents and 48 registered sources. Debian used local package sources. No independent new dependency audit.

The local static assembly used a disposable revision 73 archive projection verified against 66 cases and 137 reports. Chromium 158.0.8127.107 passed 60 route samples per language at 14 sizes, including bilingual library, postmortem, Museum and canonical government journeys. No reported failures. Keyboard and navigation probes covered 16 viewports per locale. The separate Engineering and legacy fallback check covered 14 sizes with 53 assets and zero errors. Mobile viewports are emulations. No Firefox, WebKit, spoken output or physical device verification.

Read-only environment review confirmed the main branch Pages rule with admin bypass. Hosted [CI](https://github.com/Razorsixfive/World.GOV/actions/runs/49360613726) and [Pages](https://github.com/Razorsixfive/World.GOV/actions/runs/49360613831) passed on d04dc63 only.

## Migration, history and performance

Two Windows rehearsal setup attempts were rejected. Git metadata exceeded the inventory cap and an in-tree snapshot violated the disjoint-root rule. Retried with a fresh external temporary copy of the exact 19 authored files. No exemptions. Windows and Debian each passed seven recovery tests, verified migration and restoration against the pinned backup and checked all 16 combinations of production, old, migrated and restored selections at archive revisions 25, 26, 72 and 73. Both SDK reads passed at 73. Migrated publication IDs were 1e4d210e6fbd74522b0f0d99a649496093c3003794fc0e96889f3cd30258db60 on Windows and 6e7e2593654dca503a7e8901ad759db6fd430d01ee2c43296f9f8161058cfc87 on Debian.

All Windows projections matched 6.13 byte for byte. Across platforms each migrated projection had 77 identical files, 274 newline-only differences at 25 and 26 or 365 at 72 and 73, plus two files differing in publication and API hash fields. Verified API and page hashes, compiler evidence, dates, source IDs, titles and URLs, uncertainty and exclusion of pending German relationships. Evidence categories remained 18 documented, two disputed, one uncertain and one interpretive. The staged archive site had 611 files, 19,563,090 bytes and identical index and 404 shells.

The same 200-country seed 4202 fixture measured desktop timeline and search at 886 and 1,103 ms, constrained at 5,793 and 6,363 ms, then 6,213 and 6,454 ms. Peak renderer bytes respectively 359,403,520, 330,780,672 and 328,572,928. Desktop was close to the prior 908 and 1,109 ms. Constrained timeline exceeded both 6.13 samples, while search fell between them. No client code change. Keep the existing budgets and repeat before drawing conclusions. No MCP scale claim or benchmark admission.

## Engineering and continuation

All 12 browser transport tests passed. The sandbox denied the hard-link fixture in one Engineering test. All 22 passed outside it. Use [the exact-source Engineering procedure](../engineering/README.md) for build, test, validation, measured coverage and both browser stages. Read counters from the matching generated receipt. Editing this document or either tracker changes its fingerprint. No archived dashboard observation added.

[6.15 architectural and implementation handoff](revision-6.15-handoff.md) is planning only.
