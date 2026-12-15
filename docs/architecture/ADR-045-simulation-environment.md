# ADR 045 · Private government episodes

15 December 2026 · Accepted for local simulation under [Revision 6.13](../specifications/revision-6.0.md#20-revision-613--simulation-environment-and-capability-discovery) · [Protocol](../simulation-environment.md) · [Repository boundaries](ADR-030-repository-boundaries.md)

## Decision

Keep the typed [v1 records](../../src/World.GOV.Core/SimulationContracts.cs) in Core and [discovery](../../src/World.GOV.Tooling/SimulationDiscovery.cs) and [execution](../../src/World.GOV.Tooling/SimulationEnvironment.cs) in Tooling. Load the reviewed engine workspace once per instance. Use the existing scoped catalog and profile admission paths. Supply only the built-in operation registry. Existing manifests identify ministries as agencies. A separate list or parsing names for institutional type would create a second source of authority.

Use the engine's existing one-operation configuration to expose decision points. Preserve its queue, validation, delayed routes, stable IDs, constitutional timelines and protected history. Share route eligibility with GovernmentEngine. The scheduler temporarily registers a scenario, so each environment owns a separate catalog and serializes access, including replay. Allow one agency-filtered preview period per start. Disable observations, scheduled production, publication and writes in the private configuration. Engine-generated reports and pending envelopes remain unreachable inside the frame. Only immutable projections leave the boundary. Replay starts empty and checks the full trajectory digest. No state-file importer, state writer or exchange endpoint is needed.

## Integration map

| Existing entry point | Inputs, time and state | v1 decision |
|---|---|---|
| GovernmentCatalog, GovernmentEngine.Run | Schema-checked registrations, explicit UTC and detached GovernmentState. Stopwatch controls duration. | Run demonstrations against empty private state. Reject timeouts without committing partial work. |
| GovernmentScheduler.Run | Period derived from UTC, case deduplication, optional repository observations and temporary scenario registration | Preview with one registered agency. No community intake or bootstrap injection. |
| ConstitutionalRuntime.Replay | Reviewed dated commands and opening charter. Catalog caches validated transitions. | Use the engine's local constitutional route. Discover declared charters and expose actual transition outcomes. No arbitrary amendments. |
| LegislativeRuntime.Preview | Explicit constitutional checkpoint and caller-supplied dated docket on a disposable branch | No docket registry or writeback into government cases. Needs reviewed scenario bindings and an action schema. |
| EconomicRuntime.Preview | Ordered single-project plan with private accounting and reconciliation | Keep the government procurement and budget records separate from this ledger. A project ID alone cannot establish compatible finances. |
| CitizenSession | Local application state, deadline, balance and bounded receipts | Browser sessions stay separate. A government scenario about a citizen never imports a session. |
| FederationUniverse | Independent peers, explicit grants, clocks, transfers and receipts | No peers, exchange or grant mapping. A future adapter needs private paired environments and explicit trust inputs. |
| OperationsWindow.Measure and administrative audit | Bounded case summaries and stable causal event IDs | Measure private cases directly and project decisions in execution order. Public case trace and publication readers retain their original admission rules. |

## Consequences

The step granularity and optional recipient selection can yield a different interleaving from an unrestricted batch run. Compare against identical engine limits and inputs. Scenario reports are fictional, and a closed record can still describe an unsolved problem. Raw spending and the reporting baseline remain separately observable. No learned policy, reward, credit, profile, ranking or contributor role enters dispatch. No historical or publication contract changes. The host remains responsible for protecting its own process and allocating independent instances.
