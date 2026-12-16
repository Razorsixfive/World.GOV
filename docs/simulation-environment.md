# Simulation environment v1

[ADR 051](architecture/ADR-051-dispatch-council.md) describes the optional fictional council in World.GOV.Experiments. A failed vote leaves the last checked observation live. Only a legal dispatch advances the engine. See the [matched results](specifications/revision-6.19-implementation.md).

For optional Python research see the [laboratory decision](architecture/ADR-049-laboratory.md) and [verified CPU example](specifications/revision-6.17-implementation.md). The separate World.GOV.Experiments checkout owns its adapter, local build and recovery instructions.

For private administrative comparisons, use the [Government Red Team](government-red-team.md) to explore legal dispatch choices or [Institutional Chaos Engineering](institutional-chaos.md) to test temporary loss of service. The latter records waits separately and requires its own trial plan for replay.

Use the [Core types](../src/World.GOV.Core/SimulationContracts.cs) and [Tooling runtime](../src/World.GOV.Tooling/SimulationEnvironment.cs) from a trusted local .NET host. The following example drains one synthetic case using the current reference catalog. An existing consumer must compare its saved identity before starting. The example creates a new experiment.

```csharp
using World.GOV.Core.Government;
using World.GOV.Tooling;

var root = ContentCatalog.FindRepositoryRoot();
var env = SimulationEnvironment.Discover(root);
var episode = new SimulationEpisode(env.Capabilities.Identity, Seed: 4202, StepLimit: 64);
var first = env.Reset(episode);
var view = env.Step(first.AvailableActions.Single(a =>
    a.Kind == "scenario" && a.Target == "administrative-closure"));
while (!view.AvailableActions.IsEmpty)
    view = env.Step(view.AvailableActions[0]);

var snapshot = env.Snapshot();
var replay = SimulationEnvironment.Discover(root)
    .Replay(episode, snapshot.Actions, view.StateSha256);
```

## Discovery and compatibility

[Discover](../src/World.GOV.Tooling/SimulationDiscovery.cs) accepts the reviewed engine root and an optional ContentProfiles.Selection. Use the existing plan, exact lock and explicit development override pair when applicable. Locked selections pass the original resolver, pack checks and country constraints. Reference discovery has a null lock and uses the scoped catalog read revision. Locked discovery uses the resolver revision over plan, lock and selected pack bytes. The lock binds the catalog digest. Keep inputs stationary and use an ordinary, reviewed local workspace. Reopen to select changes. No steps reread disk.

Compatibility requires equality of all three version numbers, profile, lock, content revision and capability SHA-256. Require exact identity on reset and replay. Version 1 is a typed in-process API. There is no general JSON importer. Store the reviewed engine source identity alongside local results. Bump the relevant versions for changed semantics, shape or ordering. Never substitute the newest identity into old actions. A digest detects drift and grants no trust.

The fingerprint hashes compact System.Text.Json UTF-8 bytes for the v1 descriptor with empty capability digest followed by registered agencies, administrative plans and constitutional plans in the declared wrapper order. Registrations and set-like exposed IDs sort ordinally. Preserve authored priority within definitions, including schedule, case and command sequences. File placement within a registration directory does not grant priority. Reordering source lists or changing content line endings can conservatively invalidate compatibility. This protocol promises replay on matching inputs and runtime semantics. It makes no language-independent JSON canonicalization guarantee.

An agency manifest supplies its version, parent, policies, desks, scoped countries, event routes, operations and schedules. A ministry uses that same contract. Register a matching scenario seed or schedule to make an entry point available. Unknown operations, unsupported schemas, missing policy references and broken recipient routes fail catalog validation. Agencies without a start can receive routed events. Disabled entries remain visible. Inspect Supported and the current action mask. Constitutional plans expose declared institutions, laws and office roles by charter, including proposed changes. Only the transition trace establishes what happened. Historical references provide context only.

## State machine

- Reset takes a uint seed and a step budget. The UTC opening is midnight on 1 January 2100 plus seed modulo 36,525 days. Different seeds may select the same day. The full seed participates in identity. There is no ambient random stream. Constitutional effective dates remain those of the reviewed plan.
- Select an exact offered action. Its BeforeSha256 covers the episode, clock, private state, ordered prior actions and stop reason. A scenario starts all its eligible cases. A schedule previews one agency at the opening period under existing scheduler capacity and deduplication rules. Subsequent dispatch chooses a ready recipient. The engine executes its first eligible message in queue order. No caller-supplied event, handler, clock, case, observation or snapshot can replace engine state.
- One successful step commits one operation. The decision clock advances to the earliest runnable future period only when immediate work is exhausted. Ordinary event timestamps remain engine timestamps. A drained queue terminates, even on the last allowed operation. Step exhaustion with pending work or a queue blocked by routing rules truncates. Both return empty masks. Exceptions and cancellation reject work and preserve the previous frame. Reusing an identical reset and action deliberately reproduces the same transition.
- Snapshot returns the latest immutable observation, decisions with causal IDs and ordered actions. Cases include actual and reported budget measures. OperationsWindow distinguishes closure from solution. The objective is to drain pending work. There is no scalar reward. Replay reconstructs an independent prefix and requires the expected final digest. Compare the returned projection for any externally claimed metrics. A caller's trace is never evidence by itself.

## Bounds and ownership

Allocate one instance per agent or session. Each instance serializes calls. Reset discards its previous frame, replay uses temporary frames, and releasing references frees in-memory data. The host owns copies it retains. No browser registration, persistent cache, scratch, model, IPC or worker is installed. No session key is a credential. Do not share an instance between principals.

Discovery uses scoped reads (1 MiB per file, 64 MiB total and 65,536 operations per scope), existing profile limits and a cooperative 45-second timeout. At most 128 agencies, 256 registered plans, 1,024 routes plus schedules and 4 MiB serialized registration. There are at most 384 initial choices and 128 dispatch recipients. Government limits continue to apply with one operation per call. Allow 1–256 decisions and trace entries. Cap compact state including actions at 4 MiB and the entire checkpoint including trace at 1 MiB. Size checks precede commit. They bound retained representations, not peak allocator usage.

Each step checks the configured duration and cancellation before commit. Replay also has a two-minute cooperative deadline. Time waiting for the instance lock is outside operation timing. The trusted host must enforce [trial limits](architecture/ADR-030-repository-boundaries.md#resource-policy-for-future-experiments) across instances, including one offline worker, two cores, 2 GiB RAM, zero GPU, ten episodes and ten minutes per run. Use a cancellation token and terminate a stuck isolated worker after five seconds of grace. No process-wide quotas or hard real-time guarantees are implied.

[Integration limits](architecture/ADR-045-simulation-environment.md) · [Regression tests](../tests/World.GOV.Tests/SimulationEnvironmentTests.cs) · [Verification](specifications/revision-6.13-implementation.md)
