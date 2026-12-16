# ADR 050 · Learning dispatch priorities

16 December 2026 · Accepted for private fictional trials · [Evidence](../specifications/revision-6.18-implementation.md)

## What can a dispatcher change?

First reproduce [the v1 control](ADR-049-laboratory.md). On reference seed 4202, the first-legal walk from each of twelve scenario starts offered just one recipient after each nonterminal step. Six of eight schedule starts behaved similarly. BPA and DOJ offered genuine forks. The latter offered two recipients immediately after intake. Use the same DOJ workload for all policies. Let each select only among the engine's current recipients. No scenario shopping, clock control or direct case edits.

Exploratory walks showed ordering could change the number processed and administratively resolved within five operations. Fix that reporting window, including intake, in the study. A finite window measures priority and delay. It may have little bearing on eventual outcomes. Count truncations explicitly. The probe motivated the window, so treat subsequent results as exploratory.

## Offline learning and controls

World.GOV.Experiments owns source-only dispatch_lab v2 and experiments/dispatch.json. Keep the v1 adapter, contracts and bridge unchanged. SimulationEnvironment remains authoritative. Its trace endpoint independently reconstructs each trajectory. Adapt the [red-team](ADR-046-government-red-team.md) breadth-first deviations to a schedule start in Python because the existing investigator requires a scenario. Reject incomplete enumeration and single-path studies. Search keeps the first highest official return path from the training inventory. First-legal and seeded random require no fit. All arms get the same evaluation opportunity.

Train a finite-horizon tabular action value function from distinct prefixes, fitting one stage at a time backwards. Target the observed change in weighted counters plus the best legal successor value with unit discount. Stop on termination or truncation with zero continuation. Average aliased samples exactly as fractions. Greedy selection breaks ties by engine order, with zero for unseen pairs. This small measured tree requires no neural network, optimizer dependency, floating tolerance or online exploration of test seeds.

Observe step, legal order, pending recipient, type and depth and four counters. Compare clock-only values with live masks, an intake-priority rule restricting dispatch to recipients with depth-zero work when possible, and a revised incentive. Priority is a research constraint on selection. Actual agency routing stays in .NET. Exclude IDs, evaluation seeds, audit and held-out traces from fitting. Audit independently reads checked cases and events after decisions. Only trusted operator code runs. This separation provides no sandbox for arbitrary agents.

## Custody and recovery

The dispatch definition pins audit.py separately. The artifact records the reviewed installation, SDK and study source fingerprints, runtime, capabilities, content and lock, observations, traces, masks, returns, audit, baselines and rational tables. Require exact regeneration and separately replay the action sequences without consulting the tables. Preserve prior source, binaries, data and records on any mismatch. No model imports, portal integration, automatic credit, admission, public data or state writes.

The [initial ten-episode threshold](ADR-030-repository-boundaries.md#resource-policy-for-future-experiments) applies to each isolated worker including reconstruction. A single five-path worker cannot cover the observed tree. Permit one serial study of at most 40 training leaves and 64 total trajectories in bounded batches of five, each with a fresh pin check. Cap each at six operations. The example uses 11 workers sequentially for 51 trajectories and 255 forward operations plus replay. The 180-second deadline spans all batches. Keep the 600-second ceiling, 64 KiB framing, one active worker, 10 MiB record, 128 KiB per table, 1 GiB private scratch and seven-day review. A failed batch rejects the whole study. Hard aggregate limits remain the host's responsibility. Reassess quotas before expansion.
