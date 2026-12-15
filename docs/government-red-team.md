# Government Red Team

Use a trusted local Release host referencing World.GOV.Tooling. Select a registered scenario from [simulation discovery](simulation-environment.md). Record the reviewed engine fingerprint separately using the [candidate procedure](specifications/revision-6.14-implementation.md). Use the same selection for every call, including a verified lock for locked profiles.

```csharp
var capabilities = SimulationEnvironment.Discover(root, selection, token).Capabilities;
var episode = new SimulationEpisode(capabilities.Identity, 4202, 64);
var plan = new InvestigationPlan(sourceSha256, episode, "administrative-closure");
var report = GovernmentRedTeam.Investigate(root, plan, selection, token);
var digest = report.Digest();
```

For a separate trial, check the source fingerprint again and call
`GovernmentRedTeam.Reproduce(root, plan, digest, selection, token)`.
Use the recorded plan unchanged. A build or content mismatch requires a new baseline. Reproduce regenerates the entire report and rejects a different digest. It accepts no results or state as input. For exact controls, inspect Final.Actions through FirstViolation.Step minus one and replay against ControlSha256. Include the next action to check WitnessSha256. The full path ends at Final.Observation.StateSha256. Action indices start at zero. Inspect Final.Trace for case IDs, agencies, causal links and UTC event times. Preserve receipt order.

## Triage

- **Intended fictional rule** covers a single authored reclassification or announcement. Keep a proposed interaction an **unverified hypothesis** until measured.
- **Institutional design weakness** describes an incentive conflict such as counting an unresolved funded closure as progress. An **emergent institutional exploit** requires a reproducible unexpected interaction, such as independent approvals exceeding the shared case budget. Document the control, scope and intent review.
- A **reproducible finding** has independent matching evidence. This status grants no authority. A missing witness means only that the sampled paths did not trigger these specific tests. Blocked and step-limit outcomes have pending work. Drained refers to the queue alone.
- Reject an **invalid simulation** on incompatible input, inconsistent accounting or divergent replay. Cancellation, budget exhaustion and execution failures produce no report. Investigate potential **technical software defects** through engineering. Handle suspected **security vulnerabilities** privately through responsible disclosure. If a private channel is unavailable, request one without disclosing details publicly. Never put either in the fictional tracker.

Only separately authorized fictional findings may enter the public Government Bug Tracker. No historical evidence, credits or production action follows from a trial. [Bounds and interpretation](architecture/ADR-046-government-red-team.md) · [Tests](../tests/World.GOV.Tests/GovernmentRedTeamTests.cs)
