# ADR 046 · Local investigation of fictional rules

15 December 2026 · [Revision 6.14](../specifications/revision-6.0.md#21-revision-614--government-red-team-and-institutional-exploit-discovery) · [Evidence](../specifications/revision-6.14-implementation.md)

## Decision

Keep [GovernmentRedTeam](../../src/World.GOV.Tooling/GovernmentRedTeam.cs) in engine Tooling. Consume only the [private v1 contract](../simulation-environment.md). No shared catalog, snapshot importer, engine extension, privileged operation or additional public surface. No new dependency. Authored selections go through the existing validators. Synthetic variants use disposable copies of reviewed registrations and the same validation. A changed route changes identity. The caller supplies the independently measured engine source digest. The result also binds the loaded Core and Tooling module IDs. Neither digest nor module ID establishes trust.

A run fixes one supported scenario and a UTC seed. Generate legal dispatch sequences in ordinal order. Start with the first recipient at each step. Queue alternative prefixes from every new decision with multiple recipients until the path budget is reserved. Resume each from zero through its exact preconditions. Never enqueue deviations inside an already explored prefix. ForkStep is zero for the baseline and otherwise the one-based index of the changed decision. ChoiceCounts includes the reset mask. UnexploredAlternatives counts omitted immediate edges at expanded nodes only. This search favors early deviations. It cannot prove absence or global minimality.

For each path, check accounting at every transition. Retain the earliest violated expectation and its immediately preceding control, then finish the trajectory. Reconstruct in another freshly discovered environment and compare the measurements, choice counts and complete serialized final snapshot. Replay only the offending prefix independently from zero. This removes later events while preserving the original horizon and causal history. Never delete an intermediate receipt or change a precondition. A later reopening remains visible. A prefix finding on a truncated path establishes nothing about eventual completion.

## Interpretation

| Effect | Research expectation | Evidence required |
|---|---|---|
| RepeatedAppropriation | Cumulative allocations stay within the case approval | A transition from within to above approval without delivery or resolution |
| FundedClosure | Closing a funded unresolved case releases its allocation or delivers the service | Prior positive allocation, transition into Closed, undelivered and unsolved |
| DeferredOverrunResolution | A revised deadline and reporting baseline alone cannot establish substantive resolution | Same case has a deadline extension, positive original and zero reported overrun, enters administrative resolution without delivery or solution |

These expectations are deliberately stronger than individual administrative rules. A funded closure can be an intended joke. Reproducibility describes evidence quality independently of classification. Review intent and compare an unmodified route before calling a combination emergent. The evaluator distinguishes absent procurement from false completion. Allocation is a cumulative record, never cash recovered or proof of an outstanding debt. The investigation cannot infer a private economic balance, legislative docket, citizen session or federation outcome. [ADR 045](ADR-045-simulation-environment.md) remains authoritative.

## Limits

One nonwaiting process-local permit. At most three paths, two waiting prefixes, no retries, six discoveries and nine episodes including reconstructions and reduced replays. At most 256 steps each, 2,304 operations, 768 search steps and 128 legal recipients per dispatch. Each discovery, state, checkpoint and replay keeps v1 limits. Cap compact retained output at 10 MiB including the plan. Check path bytes during intake and the complete report before return. No files, cache, checkpoints on disk, network, GPU or IPC. Exceptions discard the result and release the permit.

Use a dedicated offline host within the [trial envelope](ADR-030-repository-boundaries.md#resource-policy-for-future-experiments). The linked deadline is at most 600 seconds. Sample process CPU against twice the configured seconds and process peak working set against 2 GiB at boundaries and between search and reconstruction steps. The process high-water mark includes earlier work. Cooperative checks cannot preempt a stalled operation or enforce core affinity. The host owns the two-core and memory caps, aggregate budget across calls and processes, and termination after five seconds of cancellation grace. Keep any host diagnostics private and remove only owned scratch.
