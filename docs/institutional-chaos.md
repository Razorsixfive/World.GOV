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

## Did service recover?

Use the [7.6 comparison](specifications/revision-7.6-implementation.md) for a private administrative trial. With the reviewed identity and source above, let DIA handle only one more investigation after intake. Run capture and verification in separate host jobs with their own allowances.

~~~csharp
var intervention = new InterventionPlan(new ChaosPlan(sourceSha256, episode, "bootstrap",
    DispatchFault.Capacity, "DIA", StartDay: 0, RestoreDay: 3, HorizonDay: 10, Permits: 1));
var capture = SimulationEnvironment.RunResilience(root, intervention, selection, token);
var bytes = capture.Encode();
var expected = capture.Digest();
~~~

Keep the exact compact bytes and retain the digest separately. In a fresh private installation check the reviewed source, binaries, identity, selection, plan and digest independently. Supply the original plan, restored copy and trusted digest.

~~~csharp
var verified = SimulationEnvironment.VerifyResilience(root, intervention, bytes, expected, selection, token);
var window = verified.Restored;
var delayed = verified.Paths.RestoredImpact.Delayed;
~~~

No state importer. Each job runs three paths and consumes the recorded actions and waits in three fresh reconstructions. Verification also requires the entire regenerated record to match byte for byte. Preserve failed attempts separately. On drift stop, recover the original installation into new storage and rerun there. Never repair a pin. No evidence from a cancelled or over-budget job.

Use the Clock array in order. Day zero begins at the seeded UTC opening. Start applies after intake and before dispatch on its day. The allowance spans the intervention and never renews. Restore precedes same-day dispatch. Close follows the last eligible turn. Planned boundaries can outlast actual work. Sample is a zero-based index into that arm’s Samples. A scheduled-wait follows a receipt. A hold with no dispatch ends at the next wake or the observation boundary. UntilDay gives that endpoint. Inspect Held even when another office dispatches. FirstDifferenceSample compares day, step, queue counts, held IDs, receipt and changed case against control, including a missing tail.

Compare final Resolved (current administrative status), Solved (actual problem flag), Gap (resolved minus solved), Pending (including future work) and Expenditure (fictional units including initial costs). Check individual receipts for success claims later superseded. Match delayed IDs to delivery days. Outstanding control receipts can exceed the current queue. A zero gap can coexist with no service.

| Restored.Recovery | Interpretation |
|---|---|
| recovered | After a hold, both paths drained, all control receipts arrived and every case matches control on solution and procurement completion including absence. DaysToRecovery runs from restoration to the later last delivery. Zero means same day. |
| censored | Exposed but recovery unobserved by close. CensoredAfterDays is the follow-up length, possibly zero. No permanent failure inferred. |
| unexposed | No dispatch was held in the observed window. |
| unavailable | Step limit or blocked routing in either comparison path prevents assessment. |

Control and sustained have no restoration clock. Return to baseline can leave every problem unsolved. For example, restore MFA on day 3 in efficiency-reform and compare closing that day with closing on day 10. The extra observation reveals a day 4 return to baseline. The ministry reports success. The problem remains open.

Only first-unheld-v1 is supported. MutualClearance models a temporary queue dependency. No reward input, memory erasure, policy handover or arbitrary events. The pinned Laboratory cannot replay timed holds. Use this Tooling host only.
