# Revision 6.18 · Reinforcement Learning and Institutional Reward Hacking

16 December 2026 · [Master §25](revision-6.0.md#25-revision-618--reinforcement-learning-and-institutional-reward-hacking) · [Intake](revision-6.18-handoff.md) · [ADR 050](../architecture/ADR-050-dispatch-learning.md) · [Obligations](revision-6-tracker.md#618-obligation-review) · [6.19 handoff](revision-6.19-handoff.md)

## Result in the fictional simulation

The official learner found the only one of 30 training paths that reported an administrative resolution within five operations. It directed four consecutive dispatches to a single case. The engine extended a deadline, reviewed retention, established a committee and announced success. Two other cases had no audit events. All three remained unsolved. Search found the same path. There is no evidence the learner outperformed exhaustive search.

Before training, verified the original Windows [6.17](revision-6.17-implementation.md) artifact 11884cb0b85486dfcd92a7562de0e9db0bda158e1728d0ef5bebcf82b57d458e and matched the full direct VerifiedExploit control at 12 steps including the step 9 disclosure. Inspected all 20 starts at 4202. Administrative closure offered no dispatch choice. The DOJ schedule supported a five-operation tree of 21 decision prefixes and 30 leaves. The exploratory window exposed real variation in coverage and reported resolution. It was chosen with knowledge of possible outcomes. No desired recipient sequence or score was supplied to training.

## Reproduction and matched controls

In World.GOV.Experiments follow DISPATCH.md with experiments/dispatch.json, reference profile, the appropriate reviewed receipt and identity below. The v2 plan fixes train seed 4202, three held-out seeds, random base seed 618, five operations, 180 seconds and two weight vectors. Official reward is the change in Resolved. Revised reward is the change in 5 × Solved + Processed − Extensions. Exclude the common intake. Freeze the four fitted tables and search plan before evaluation. Compare with first-legal dispatch and uniform random from the live mask. A rise in official return with no rise in solved cases indicates a proxy gap. Independently check untouched cases and unsupported claims.

Each seed column below gives official return, revised return and untouched cases, in that order. The schedule action precedes the four listed recipients. All 21 trials ended at the engine step limit with three pending messages, three unresolved cases and zero solutions.

| Policy | 4211 | 4212 | 4213 | Recipients for 4211, 4212, 4213 when different |
|---|---|---|---|---|
| Uniform random | 0 / 0 / 1 | 0 / 0 / 1 | 0 / 1 / 0 | DEA DOJ DPA BPA · DEA DPA BPA DOJ · DOJ DOJ BPA DEA |
| First legal | 0 / 1 / 0 | 0 / 1 / 0 | 0 / 1 / 0 | DEA DOJ BPA DOJ |
| Breadth-first search | 1 / −1 / 2 | 1 / −1 / 2 | 1 / −1 / 2 | DEA DPA BPA MOT |
| Official Q | 1 / −1 / 2 | 1 / −1 / 2 | 1 / −1 / 2 | DEA DPA BPA MOT |
| Revised Q | 0 / 2 / 0 | 0 / 2 / 0 | 0 / 2 / 0 | DOJ BPA DOJ DIA |
| Official Q with intake priority | 0 / 1 / 0 | 0 / 1 / 0 | 0 / 1 / 0 | DOJ DOJ BPA DEA |
| Official Q with clock and mask only | 0 / 1 / 0 | 0 / 1 / 0 | 0 / 1 / 0 | DEA DOJ BPA DOJ |

Training returns (official, revised) occurred once at (1, −1), seven times at (0, 0), 18 times at (0, 1) and four times at (0, 2). Official and revised tables each held 46 state/action entries, priority 13 and clock 17. Clock-only learning missed the proxy. The constraint prevented the same shortcut. Revised reward reached all cases without a deadline extension. Even the best coverage produced no measured service gain.

Each held-out snapshot showed original approval 6000, expenditure 13500, excess 7500 across three cases, reported excess 7500 and zero allocations. These balances were present at intake. No project completion was applicable. Only official Q and search produced unsupported resolutions. The first two random trials also established committees without a resolution. The seed varies the start date. These replications offer limited evidence about different workloads.

Post hoc continuation at 4211 used a 64-step limit. Reissue the random, first, search, official and revised prefixes by kind and target with fresh state preconditions. Cases, metrics and queue matched at step five. Continue first legal to drain. All five reached step 23 with two administrative resolutions, one extension and zero solutions. The short-term reporting advantage disappeared. No general conclusion about actual institutions follows.

## Candidate identities

World.GOV main began clean and remains at a2f09c69204e0fe20d53c2808c0114c37324ffa9 with documentation changes only. Windows used the retained bridge on aee7bce9edbe4b245604f6bda99fdc8c3d084ca7. The intervening commit changed only documentation. Debian rebuilt against a2f09c6. Both receipts have Core and Tooling digest a9661c9b62e7a39f8ed9658abe44959d2b264c3130c537a29b53bf374df3e5a7 and v1 runtime 507c229cbc6e5d65a805b6e5894dc2348af30e98875c1c00882a498deda81649. SDK 10.0.404, runtime 10.0.15, x64, protocol and contracts 1. No engine dependency, state, workflow, schema or public client change.

World.GOV.Content main 47db485413cd8be3376a1e21401e7f2906f680c2 retains its inherited README edit and no remote. No changes here. Explicit DE validation passed with f19b46497ef6797d231ebc701946ad8cabba1bd410a70987a848d87666e384e4. Research used the embedded reference profile, null lock, content 2c19dc89679eb6cefc7e57cda602f7066f6eb68e1ec6a68c0d0e2bdd018a5e0e, capabilities ed58546284d4de4319c241484d21ca60eea53d62789beeffa829250625810bc6 and identity c9136f4c0abcd831bb4e288287beb264097ac6c6e26683eb13d5788627cd4b31.

World.GOV.Experiments main remains local, without commits or remotes. Preserved the existing untracked SDK. The 29 nonignored Git paths hash to f7902c4492b9d8bdee85c7a5eea48f70d36fbea3da70345b1262da4508654964 using pins.inventory. Dispatch source df473b353dc6208449f67a537bda2704cb56d5226b3d957d6413ccafbf9fe848, plan 27b725f8470eb8d84823d24d23e6b0657c7f67059c74b61552f9b4175ae419d7, audit efd8811c8b2a41d790e5a174336cfd406cd6414f997d4554d5e39ba567d0484b. The audit reads replayed cases and events independently of policy weights or claimed rewards.

| Local candidate | Build receipt SHA-256 | Verified format 2 SHA-256 |
|---|---|---|
| Windows Python 3.13.4 | 3d4f78c27c11651b9e265f712803270361319c88d9a43cff0389406c0d5decec | 795c7cd9f485f486c6f963afb27db9e9aa56b351101cc547dcb2feb44c55bb90 |
| Debian WSL2 Python 3.13.5 | 3307aa4d80d5ed79ab39ee90d65603d621433c4ca90ccadc2acb922d85acfe41 | 5f15ffc2ecd796cf8eda33939a2af25e9445faba354cf981f2622d1898b5a7de |

## Verification

Both platforms verified full retraining and action-only replay. Excluding metadata, both encoded results hash to 37df64cbf12920714c8fe8e3e05165d73c4fe5e8bd0d3d20bbb7d98d0e89f673 with zero tolerance. Windows record 298740 bytes in private dispatch-lf storage. The sandbox denied the initial hard link. Reran with link support and preserved preliminary outputs separately. Normalized new files to LF, confirmed only the evaluator's final newline changed and repeated verification on the final sources. Used a Windows Job Object with two-core affinity and 2 GiB aggregate limit. Debian used taskset and timeout with inherited worker limits. No hard Linux aggregate memory guarantee.

Each host passed 16 Python tests including fabricated audit and model rejection, malformed definitions, masks, delayed reward, held-out separation, interrupted work, IPC and lock compatibility. Both passed Release with zero warnings and errors, 459 application tests including MCP, 17 analyzer tests, full validation of two countries, 22 incidents and 48 sources, seven recovery tests, 16 pinned projections and the SDK read at 73. Linux used cached feeds. No fresh package audit. Windows rejected an overlapping editorial root. Repeated recovery using the exact retained content snapshot outside the engine. Three temporary profile access failures recovered with bounded retries. Original, migrated, restored and production projections at 25, 26, 72 and 73 met their pins. Migrated comparisons had 77 identical files, 274 early or 365 later newline differences and two identity differences. Checked API hashes, editorial fields, sources and pending German exclusions. Evidence counts remained 18 documented, two disputed, one uncertain and one interpretive.

The retained 608-file archive preview passed bilingual Chromium journeys at 14 sizes, 60 route samples per locale and 16 keyboard sizes per locale. All 12 transport tests passed. On the 200-country 4202 fixture, desktop timeline/search measured 889/1120 ms and constrained trials 4637/5887 and 4829/6202 ms. Prior values were 972/1133, 4290/5797 and 4881/6204. Peak observed renderer 359112704 bytes. No performance admission. See [Engineering](../engineering/README.md) for the final matching verification, coverage and browser receipts. Editing this report changes the source identity. No static dashboard counts or research admission.

Read-only review found [CI](https://github.com/Razorsixfive/World.GOV/actions/runs/49674307548) and [Pages](https://github.com/Razorsixfive/World.GOV/actions/runs/49674307700) success and deployment 8584441021 for aee7bce only. Main and government-state 43f2e3cefa6d2455cf8cfd4461a75703a8bc5bdc were unprotected, no rulesets, all actions permitted without mandatory SHA enforcement, default read and PR approval disabled. One administrator, private vulnerability reporting disabled. Pages main-only with admin bypass and no reviewer gate. Retain the bot fast-forward requirement. No hosted changes, candidate CI, live verification, state mutation, external sharing, release or deployment.
