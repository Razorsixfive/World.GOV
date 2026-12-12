# Fictional legislation and court review

Run the permit dispute from the repository root after a Release build.

```powershell
dotnet run --project src/World.GOV.Cli -c Release --no-build -- government constitution legislation --dry-run
```

The assembly requires a permit and freezes it on the same day. Look for two GOV-LEG-003 receipts. The court invalidates the freeze. The original rule survives a transition, then the amended rule takes over. A builder receives an exemption that the court subsequently withdraws. The final controlling version is `permit-two` and the exemption list is empty.

This is a fictional local exercise with invented dates. It provides no legal advice. Only the exact preview command is available. It cannot load or save government state, run on a schedule or enter a publication. The existing [constitutional scenarios](constitutional-runtime.md) and their archives continue to work separately.

## Read and reproduce a decision

The [version 1 records](../src/World.GOV.Core/Legislation.cs) are typed C# inputs. Use [LegislativeRuntime.Preview](../src/World.GOV.Tooling/LegislativeRuntime.cs) with an admitted GovernmentCatalog, a scenario ID, a command checkpoint and a LegislativeDocket. See the [examples in tests](../tests/World.GOV.Tests/LegislativeRuntimeTests.cs). The CLI exposes the built-in example only. New examples require normal code review.

- The simulation takes the snapshot **after** the named constitutional command. The demo branches from `constitution-monarchy` at `sign-records-act`. Later constitutional commands stay on the original timeline. Grants and officeholders are fixed for the branch. Term deadlines continue to apply on each decision date.
- Read `charter` for the powers, institutions and people, `facts` for the complete docket and `audit` for decisions in execution order. Join an entry ID to its bill or motion. A bill ID doubles as an immutable version key within this docket. Law IDs survive amendments and remain reserved after repeal. The opening charter's law register is context only. Docket identities have a separate namespace.
- Replay against the same reviewed catalog and checkpoint with the same facts, including array order for byte comparisons. The inclusive Through date selects the final snapshot. To examine an earlier date, exclude later sittings and motions and retain earlier approvals with future start dates.
- Active versions have commenced and have yet to end. Controlling versions also pass precedence and dependency checks. Exemption IDs refer to grants for a single synthetic party and version. Apply a grant only to its controlling version. Ending the version clears its exemptions.

## Rules and order

Only event dates are visited. Each date processes exclusive sunsets, sittings, transition notices, commencements and then motions. Each group uses ordinal entry ID order. A sitting records proposal, review and aggregate ballot under scoped Legislate grants. Strictly more yes than no votes allows signature by a SignLaw holder. A failed authority check stops the action. Approval is prospective. The signature concerns the reviewed bill in this docket and grants no power to sign an unregistered law in the existing constitutional command route.

An amendment retains the law ID. A replacement reserves a fresh one. Both require the exact active predecessor when taking over. During a transition the predecessor remains subject to ordinary expiry and court action until the handover date. A stale change fails. A renewal must preserve the text, emergency status and dependencies and extend a live sunset. The second and subsequent extensions raise a warning. A fourth fails. An amendment cannot silently extend or remove a sunset.

The current charter admits central legislative and judicial grants. A district is the exact area covered by a rule, defaulting to `capital`. It confers no powers. Rules compete only within the same scope, district and subject. Emergency rules need a sunset and outrank ordinary rules. Opposite highest-ranking findings suspend control until resolved. Missing, foreign or blocked dependencies prevent control. A blocked emergency rule cannot implicitly revive a subordinate rule. Dependencies refer to stable law IDs and follow amendments. There is no automatic redirect after replacement.

| Motion | Effect |
| --- | --- |
| Repeal, Exempt | Legislate ends the named version or grants a party exception. |
| Uphold, Invalidate | Judge confirms the version as written or ends it. Confirmation leaves ordinary conflicts open. |
| Jurisdiction | Judge selects the named version over an opposing related version in the same jurisdiction and subject. The displaced version ends. |
| Interpret | Judge sets the requirement to the recorded finding. An optional earlier interpretation must be open, compatible, on an active version and in the same district, scope and subject. A competing interpretation cannot silently override it. |
| ReviewExemption | Judge retains or withdraws an earlier grant according to the finding. |
| Appeal, Remand | Judge revises the finding on a grant, review, interpretation or appeal, or vacates it for fresh consideration. Each accepted challenge closes its target. A remand queues no automatic work. |

## Model diagnostics

| Code | Meaning |
| --- | --- |
| GOV-LEG-001 | Dependency cycle or unresolved dependency on a cycle |
| GOV-LEG-002 | Unavailable version or dependency on a retired law |
| GOV-LEG-003 | Contradictory obligations |
| GOV-LEG-004 | Emergency authority expired at sunset |
| GOV-LEG-005 | Actor lacks the required current grant |
| GOV-LEG-006 | Jurisdiction or predecessor mismatch |
| GOV-LEG-007 | Repeated temporary extension |

A new conflict emits a receipt at detection. A continuing conflict is suppressed until it clears and recurs. Unknown dependencies, closed references, conflicting precedent and limit refusals have named outcomes. Invalid shapes, unsafe IDs, invalid dates and excess input fail before execution. See [ADR 021](architecture/ADR-021-legislative-runtime.md) for limits and compatibility.
