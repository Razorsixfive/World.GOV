# Constitutional simulations

The portal's Constitutional simulations page at `government/constitutions` shows five reviewed examples with invented officeholders, ballots, parties and dates. The Crown and the Cabinet links to the existing Danish constitution incident. A Majority on Paper links to the German Basic Law incident. Those links lead to the historical accounts and their sources. The simulation dates belong to the examples.

For interactive experiments, open the [Constitutional sandbox or World.GOV: What If?](constitutional-sandbox.md). The browser runs separate fictional plans through the same authority rules.

## Run a simulation

```powershell
dotnet run --project src/World.GOV.Cli -- government constitution list
dotnet run --project src/World.GOV.Cli -- government constitution run constitution-monarchy
dotnet run --project src/World.GOV.Cli -- government constitution run constitution-monarchy --state .artifacts/crown.json
```

By default the command previews the run. Give it a new local `--state` path to retain the audit. Use the same path and scenario ID to resume a run that reached a budget limit. `--dry-run` previews against a saved state file. The result contains each command, its outcome and the constitutional snapshots on either side of the decision.

One transition consumes an ordinary operation and report in the Department of Justification. The route runs when its case is selected explicitly. The simulation records stay in the local archive and all generated reports are private. The public registry reads summaries derived from the reviewed examples.

## Add a reviewed example

Use the [scenario schema](../schemas/constitutional-runtime-v1.schema.json) and the [existing examples](../government/constitution/simulations). Choose a unique `constitution-*` ID, identify the opening charter and list up to twelve commands in effective-date order. Give every new charter a stable ID within the example. Actor, party and royal-house IDs start with `sim-`. Use the fixture generator to exercise the runtime with synthetic country content.

Build a charter from the features it needs. The reference federal example combines representative elections with regional executive grants and a coalition. Each office belongs to an institution and holds a list of power-and-scope grants. A scoped grant applies to that scope. A constitutional crown can sign a law in the register and can seal documents through ceremonial powers. A regent receives the powers explicitly delegated by the succession policy.

Ranked succession selects a single eligible claimant at the best rank. The other policy requires exactly one eligible claimant across the whole list. In a crisis the crown remains vacant and a qualified authority can appoint a listed regent. An election uses synthetic ballots, the charter's quorum, a plurality or majority rule and a term in days. An expired term suspends the elected officeholder's authority. Coalition parties file requirements and approve each recorded compromise. A minority cabinet needs enough outside seats for an executive action. A failed confidence motion vacates the cabinet.

An amendment creates a new charter and records the powers it withdrew. Migrations retain mandatory ceremonies. A fictional revolution creates an institutional fork within the simulation, with the old charter in its decision history. A partial rollback writes a new charter with the prior grant distribution. Active laws and institutions carry forward in a register, and each archived decision keeps its own charter and officeholder snapshot. Powers belong to the active charter. The institutional fork and the existing registry of observed GitHub forks use separate records.

Run `dotnet run --project src/World.GOV.Cli -- validate` after editing an example. Persistent runs replay against the reviewed plan from the catalog. Keep a plan's ID and inputs stable after use and add a new example ID when revising it. Use the same version of the repository to inspect a local archive created against an earlier plan. The optional constitutional receipt in state v1 uses the existing archive v2 partitions. Readers from before Revision 4.2 can continue reading legacy state and need an update to open a local archive containing constitutional receipts.

The constitutional register tracks listed laws, institutional IDs and authority changes. The separate [legislative and judicial preview](legislative-runtime.md) uses a reviewed charter checkpoint for fictional amendments, repeal and court review. Its audit stays outside saved constitutional runs. Election deadlines and confidence motions in the original scenarios still follow the reviewed command sequence. For sourced constitutional periods, see [Historical Time Travel](historical-time-travel.md).
