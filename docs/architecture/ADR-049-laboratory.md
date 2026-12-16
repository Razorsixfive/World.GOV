# ADR 049 · Private CPU laboratory

16 December 2026 · Revision 6.17 · Local only

## Dependency and authority

World.GOV.Experiments owns both ends of a private protocol. Its .NET 10 console project references the selected World.GOV.Tooling project. No additions to the engine solution, CLI, content, web client or workflows. [Discovery](ADR-045-simulation-environment.md) validates registrations and selection. SimulationEnvironment computes legal actions, steps, metrics, stop reasons and trace. The [institutional search](ADR-046-government-red-team.md) supplies a separate control through [VerifiedExploit](ADR-048-exploit-replay.md). A lab run has no approval or posting authority.

A local process adds startup cost but permits cancellation of a stuck worker, private streams and different dependency lifecycles. Keep a single .NET instance per session. A direct .NET test compares the full reference result without IPC. In-process Python hosting would combine runtimes, reduce fault isolation and require extra bindings. Standard-library Python suffices for structured observations and variable legal sets. Gymnasium's reward and space conventions would require choices about encoding, masking and incentives. NumPy, PyTorch and accelerators have no computation to perform in this phase. Revisit only with a measured learning task.

## Compatibility and failure

Select a reviewed checkout and full Git base when building. Always record the local candidate including raw runtime sources and binaries. Independently supply the receipt digest, complete simulation root, profile, optional plan and lock, optional data override and storage name. A reference selection without a lock records null. Locked discovery uses ContentProfiles unchanged. Review the complete simulation identity before selecting its hash for a study. Retain the original bytes. Never refresh a supplied pin.

Protocol 1 uses ordered requests over private streams. Cap each frame at 64 KiB, reassembly at 4 MiB and checked engine snapshots at 1 MiB. The lab README and PROTOCOL.md specify framing, limits and recovery. No arbitrary dispatch, uploaded state, file paths or commands in study data. Publish a local result to ignored storage only after a successful replay and clean close. Verify by fresh execution, comparing all record bytes. Separately replay action lists without policy execution. A private trace cannot express a [chaos wait](ADR-047-institutional-chaos.md).

The host owns toolchain trust, process quotas, offline isolation, stationary private storage and retention. A kill deadline, processor affinity and working-set sampling reduce exposure. They cannot sandbox hostile code or guarantee a hard process-tree memory limit. Reject changes or failures before admitting evidence. Recreate a private workspace from reviewed inputs to recover. Removing the lab leaves ordinary engine development and static delivery unchanged.

[Verification](../specifications/revision-6.17-implementation.md) · [Next handoff](../specifications/revision-6.18-handoff.md)
