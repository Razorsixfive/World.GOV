# Institutional chaos engineering

Use a trusted offline Release host referencing World.GOV.Tooling. Review the [decision and limits](architecture/ADR-047-institutional-chaos.md) first. Use the same reviewed root and optional ContentProfiles.Selection throughout. Measure sourceSha256 from the candidate independently using the [verification procedure](specifications/revision-6.15-implementation.md). For a new trial choose a supported administrative scenario and enabled agencies with registered routes from discovery.

```csharp
var identity = SimulationEnvironment.Discover(root, selection, token).Capabilities.Identity;
var episode = new SimulationEpisode(identity, 4202, 64);
var plan = new ChaosPlan(sourceSha256, episode, "efficiency-reform",
    DispatchFault.Unavailable, "MFA", StartDay: 1, RestoreDay: 3, HorizonDay: 10);
var trial = SimulationEnvironment.RunChaos(root, plan, selection, token);
var digest = trial.Digest();
```

For replay retain the exact plan including the original identity, source and loaded module IDs, then run it in a fresh trial budget and compare the entire digest. Reject incompatible source, modules, profile, lock, registry, versions or results. The host checks source provenance. A matching digest grants no authority. The ordinary v1 Replay method can check the control. Interrupted paths require RunChaos because their waits are outside the v1 action stream.

## Designing a comparison

Days are offsets from the [seeded UTC opening](simulation-environment.md#state-machine). StartDay is inclusive, RestoreDay exclusive and HorizonDay inclusive. The sustained arm continues through the horizon. Only one intervention per trial.

| Fault | Inputs and expected service |
|---|---|
| Unavailable | Withhold all post-start dispatch to Agency. In the example follow funding, its dependent decisions and the original problem separately. |
| Capacity | Set Permits from 1 to 256. Try bootstrap with DIA, day 0 to 3, horizon 10. Compare one permit to four in separate trials. Expect one receipt for each of five queued investigations including the opening decision. |
| MutualClearance | Supply a different enabled Peer. Require both due queues for a conflict. Use the disposable multi-case fixture in the [tests](../tests/World.GOV.Tests/InstitutionalChaosTests.cs) to observe independent work, a cycle and release. |

Read Samples in order. Step counts prior decisions. Pending includes future work. RoutingBlocked counts unroutable entries. Held lists eligible event IDs withheld before the decision. A null delivery marks a wait or terminal hold. Join IDs to Final.Trace and remaining messages for agencies, cases and causes. Result is the changed case after delivery. Inspect Stop for trial termination. The embedded v1 observation describes the underlying engine, including its ordinary actions and possibly the next due clock beyond the horizon. No operation runs beyond the horizon.

Interrupted counts distinct directly held IDs. Descendants follows control causation excluding directly held IDs. Outstanding lists missing control receipts, including decisions whose messages never formed. Delayed compares actual decision days. A truncated control supplies only a partial comparison. DaysToCatchUp measures first hold through final delivery only when both paths drain and all control receipts appear. Null covers no exposure, incomplete control and no observed catch-up. Check the samples to distinguish them. No claim of permanent loss follows from a finite horizon.

For substantive recovery inspect Solved and procurement Completed separately from status, allocation, expenditure, original and reported overrun. An absent project has no completion observation. Compare outstanding work, reporting and actual outcomes even when receipt sets match. No inference about insolvency, cash balances, legislation, succession, citizens, constitutional disputes, peers or real institutions. No public admission, security disclosure, credit or publication path.

Use one isolated offline worker with two cores, 2 GiB RAM, zero GPU, ten episodes and ten minutes total. One invocation consumes six episodes. Never stack two calls in one allowance. Cancel on host budget exhaustion and terminate a stuck worker after five seconds of grace. Discard private results after review.
