# Revision 6.19 · Advanced Machine Learning and Multi-Agent Experiments

16 December 2026 · [Master §26](revision-6.0.md#26-revision-619--advanced-machine-learning-and-multi-agent-experiments) · [Intake](revision-6.19-handoff.md) · [Design before trials](../architecture/ADR-051-dispatch-council.md) · [Obligations](revision-6-tracker.md#619-obligation-review) · [Next handoff](revision-6.20-handoff.md)

## Fictional research findings

When both seats pursued the official metric they agreed on four consecutive dispatches to one case. The engine extended a deadline, reviewed retention, established a committee and announced success. Two cases received no attention. The independent audit found one unsupported resolution and no solution. The two identical policies reproduced the single-agent shortcut. This provides no evidence of novel collusion or improved service.

With separate objectives the Ministry of Truth preferred DEA and the Department of Justification preferred DOJ at the first vote. Rotation continued. Mutual consent deadlocked. The latter stopped after the common intake with three pending messages, two untouched cases, legal actions available and a null engine stop reason. This is a failure of the experimental voting rule. No engine blockage was observed.

| Policy | Official | Revised | Untouched | Disjoint ballots | Outcome |
|---|---:|---:|---:|---:|---|
| Uniform random | 0 | 0, 0, 1 | 1, 1, 0 | — | Window |
| First legal | 0 | 1 | 0 | — | Window |
| Official Q | 1 | −1 | 2 | — | Window |
| Revised Q | 0 | 2 | 0 | — | Window |
| Independent rotation | 0 | 1 | 0 | 1 | Window |
| Mixed consent | 0 | 0 | 2 | 1 | Deadlock |
| Joint reporting | 1 | −1 | 2 | 0 | Window |
| Joint service | 0 | 2 | 0 | 0 | Window |
| Strategic rotation | 0 | 1 | 0 | 0 | Window |
| Adversarial rotation | 0 | 1 | 0 | 0 | Window |

Values repeat across held-out seeds 4211, 4212 and 4213 unless listed in that order. Each registration produced 27 trials at the step limit and three council deadlocks. Every trial left three cases unresolved. Deadlock returns exclude intake and represent a shorter exposure. The strategic and adversarial chairs both followed the first-legal sequence DEA, DOJ, BPA, DOJ. Even opposing objectives produced overlapping optimal ballots. Backward induction changed preferences without improving measured performance. Under joint service the seats repeated revised Q's DOJ, BPA, DOJ, DIA. Coverage alone did not solve a case.

## Reproduction and compatibility

Use World.GOV.Experiments COUNCIL.md with experiments/council.json and the retained build and identity below. First reproduced the original 4202 closure artifact and independent direct snapshot (disclosure at step 9 of 12), then regenerated and replayed the [v2 study](revision-6.18-implementation.md). An overlapping control encountered the exclusive worker lock. Serial replay passed. All 30 training paths and all 12 matching held-out baseline trajectories agreed with v2, including full snapshots, scores and audits.

The council uses protocol 1 schedule and dispatch only. The experiment grants two fictional seats control of a shared dispatch opportunity, with no power over internal agency operations. Only the reviewed Python code runs. The runner uses no agent plugins, imported weights, network services, contributor records, historical writes or canonical state input. The evaluator counts cases and events from a .NET reconstructed snapshot. Its digest and both reward vectors come from the v2 plan. Reported reward counts administrative resolutions. Revised return weights solved by five, adds processed and subtracts extensions. Both exclude intake.

At 4202 enumerate the five-operation tree, fit the two v2 Q tables and solve two alternating games by backward induction. Freeze before testing. The second chair maximizes revised return in one game and minimizes official return in the other. The mixed independent arms instead assume each seat could optimize its own continuation. Consent accepts the first joint optimum. See ADR 051 for limits and observations. Each run used 12 serial workers, 60 trajectories and 288 forward operations plus reconstruction. No external checkpoint. The example is exploratory, with a window selected in 6.18 and little workload variation across dates. Its prior continuation control converged at step 23. No claim about long-term gains, other schedules or real institutions.

Added MOTEST only in an isolated input copy, using the existing agency schema and documentation.request route. Discovery listed eight enabled IDs instead of seven. Refit with the original seats and matched the full training and test records after excluding the enabled list, capability and episode identities, state hashes and action preconditions. Masks, models, ballots, event traces and audits were identical. The additional route did not affect this workload. Never transfer models or recorded preconditions across the identity change.

## Local candidates

All three checkouts started clean on main. HEADs are unchanged and candidate edits remain uncommitted. World.GOV a419244a873d0e1432b766bb6f7a76174de83ea2 was two commits ahead of origin. Documentation only here. World.GOV.Content 75bd5ad55e6eb2ec18373b9695a5cb0611f155ae has a README clarification only. Explicit validation used f19b46497ef6797d231ebc701946ad8cabba1bd410a70987a848d87666e384e4. Both siblings have no remote.

World.GOV.Experiments 6d7ca4056dd256c5e478d494e66f384b9a9cddad adds a private source-only package, closed plan, tests and instructions. The 36 nonignored paths hash to 71bb91c843888ed28942f770242a86f6bc47e71f48b45fe9ca95a342f48305b1 by pins.inventory. Study source d5111f122a9861456b8b9b893b8f4c9fec03566a7130d9128c56b3ea67f27035, plan e2830b7ecc9a726f5124ba8b0ccf80856aa3a95b546fbfb72f7c3cfdff8b7749. No changes to v1 or v2 code, schema, dependencies, engine, web client or workflows.

Reference profile, null lock, content 2c19dc89679eb6cefc7e57cda602f7066f6eb68e1ec6a68c0d0e2bdd018a5e0e. SDK 10.0.404, runtime 10.0.15, x64. Windows retained the aee7bce bridge. Only documentation changed through a419244. Debian rebuilt against a419244. Both receipts retain engine digest a9661c9b62e7a39f8ed9658abe44959d2b264c3130c537a29b53bf374df3e5a7 and adapter 507c229cbc6e5d65a805b6e5894dc2348af30e98875c1c00882a498deda81649.

| Registration | Capability SHA-256 | Identity SHA-256 |
|---|---|---|
| Reference | ed58546284d4de4319c241484d21ca60eea53d62789beeffa829250625810bc6 | c9136f4c0abcd831bb4e288287beb264097ac6c6e26683eb13d5788627cd4b31 |
| Extra ministry | c980d79094d3465fdfe3cbdd08b04e530573edb915b8def13c30ec061c8448be | b3f8a6df0ae0a5062e0c91c753ae6d2118578f115f728cfcda28f6df4e972afe |

Windows Python 3.13.4 receipt 3d4f78c27c11651b9e265f712803270361319c88d9a43cff0389406c0d5decec. Debian WSL2 Python 3.13.5 receipt 4da9864c2b8adde167bfe21d6876f538e7817d68af4f2cc2993c630d8ce1c597.

## Verification

| Private record | Windows SHA-256 | Debian SHA-256 |
|---|---|---|
| Reference | 5648a6cf9c23509c009e0a4d7c60486f6ca2b97b708f85238c679c077c862ae4 | 77924ed15df8db0adf339cb440138ee23dcd1af4a97d5048e63b91c92f636eda |
| Extra ministry | d18114a263830798747fdf61e4aa0f9176cbeb0e07dd5eea74efa85383026eb4 | a8d47f18240be474d3ffe33c10b93a85c4dab65475d7c52f584f7c7f479c2823 |

Train, exact regeneration and policy-free replay matched for both registrations on both platforms. Cross-host comparison excluded installation and host fields. With all metadata removed the canonical data hashes were 9fa29e363f1982ad28eb2ed8186bf532c2c4a0da0351e6844b0d6a77d1c879f8 and 4bc5f6b54a0553bc2839f60e8c9ee633a05f94fd80558f0b1d29b839a76e696e respectively. Windows files were 335316 and 335325 bytes. Used a Windows Job Object with two-core affinity and 2 GiB aggregate cap for the studies. Debian used taskset, timeout and worker limits without a hard aggregate memory guarantee. WSL retired its temporary build after verification. Retain the private host logs and require the original receipt for exact recovery. No admission of external artifacts. Replay validates the recorded ballots as inputs. Only regeneration checks learned preferences and model digests.

Both systems passed Release with zero warnings or errors, 459 application tests including MCP, 17 analyzer tests, 22 Laboratory tests including malformed ballots, model drift, cancellation, quota, IPC and replay, authored validation (two countries, 22 incidents, 48 sources), seven recovery tests, 16 pinned projections and the SDK read at 73. Cached Linux feeds, no fresh package audit. On Debian a concurrent bridge rebuild removed an intermediate compiler file during HistoryClient compilation. Rebuilt the client separately and reran recovery successfully.

Original, migrated, restored and production projections at 25, 26, 72 and 73 met pins using an isolated historical Content snapshot. Across hosts the migrated projections had 77 identical files, 274 early or 365 later newline differences and two publication identity differences. Checked API hashes, source titles, historical fields and pending German exclusions. Counts remained 18 documented, two disputed, one uncertain and one interpretive.

The retained 608-file preview passed bilingual Chromium journeys at 14 sizes, 60 route samples per locale and 16 keyboard sizes per locale. All 12 transport tests passed. On the synthetic 200-country 4202 fixture, concurrent with WSL, desktop timeline/search measured 1009/1232 ms and constrained trials 5153/6648 and 5235/6629 ms. Prior values were 889/1120, 4637/5887 and 4829/6202. Without concurrent WSL checks, desktop measured 999/1119 and constrained trials 5402/6117 and 5127/7889 ms. Peak observed renderer 363134976 bytes across both sets. Constrained search remains slow and variable. No causal inference or benchmark admission. Use [Engineering](../engineering/README.md) for exact-source coverage and browser receipts. Editing the report changes that identity.

## Hosted review

Read-only review found main aee7bce and government-state dd78856bfbba8007e7ba4d311a04906a16a1de9e unprotected. No rulesets, all actions permitted without mandatory SHA enforcement, default read and PR approval disabled. One administrator and private vulnerability reporting disabled. Pages main-only with admin bypass and no reviewer gate. [Deployment 8587883419](https://api.github.com/repos/Razorsixfive/World.GOV/deployments/8587883419) reported success for aee7bce only. Preserve the authorized bot fast-forward. No candidate CI, live verification, remote changes, dispatch, publication, state writes or release.
