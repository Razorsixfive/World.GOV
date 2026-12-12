# ADR 021. Disposable legislative and judicial decisions

**Accepted locally for Revision 5.9, 12 December 2026** · [Authority boundaries](ADR-013-revision-5-data-authority.md) · [Runtime rules](../legislative-runtime.md)

## Context

GovernmentCatalog admits reviewed constitutional scenarios under the existing v1 schema. GovernmentEngine consumes their replayed transitions on the isolated DOJ route. Those receipts have a twelve-step budget and a public summary allowlist. LegislativeReview already demonstrates a permit conflict through operation metrics and links. Altering those receipts to simulate a court would change their replay and publication semantics.

## Decision

Use an explicitly selected, disposable computation. Resolve a checkpoint from the admitted constitutional timeline. Copy its snapshot, including the charter, grants, holders, term and succession facts. Share ConstitutionalRuntime.Holds between the existing command handler and the new docket. Preserve the existing SignLaw register check in the original handler. The new sitting checks proposal, review, ballot and signature against a proposed version in its own register. No generic power execution endpoint is added.

```mermaid
flowchart TD
    Plan["Admitted constitutional timeline"] --> Snapshot["Copied checkpoint"]
    Snapshot --> Authority["Scoped grant check"]
    Docket["Typed fictional docket"] --> Validation["Shape and limits"]
    Validation --> Sitting["Sittings and commencements"]
    Authority --> Sitting
    Authority --> Court["Motions and rulings"]
    Sitting --> Court
    Court --> Result["Private preview with facts and audit"]
```

Docket v1 is a typed in-process contract. CLI selection is limited to one built-in example with an explicit dry run. There is no untrusted file parser, dynamic expression evaluation, source lookup or MCP authority. Local process callers can construct synthetic facts. They cannot use this operation to edit the catalog, change a historical projection, schedule an action or save an archive. All such simulations remain fictional.

## Limits and failure behavior

- At most 128 combined bills and motions per preview. Keys contain 1 to 48 lowercase ASCII letters, digits or hyphens. People require a nonempty `sim-` suffix. Each tally is in 0 through 1,000. Each bill has at most eight distinct dependencies, hence at most 1,024 edges.
- At most four event dates per bill, one per motion and one horizon. The sweep skips calendar gaps. Same-date operations follow [the documented order](../legislative-runtime.md#rules-and-order). No event creates an input or schedules another run.
- A dependency pass consumes at least one remaining law or terminates with the unresolved cycle closure. Each resolution uses at most 128 passes. A new diagnostic is recorded only on entry into a problem. There are at most two graph diagnostics per version per resolution, and at most 513 resolutions including motions. These conservative ceilings are not measurements.
- A precedent cites one accepted earlier interpretation and compares its recorded finding directly. There is no recursive precedent search. Appeals or remands can follow at most four successive challenges, plus a single exemption review. Only accepted decisions become references. Three renewals are permitted per identity.
- Technical admission failures abort before replay. A rejected vote, refused grant, contradiction or invalid ruling is visible in the model audit. The preview has no background workers, external requests or shared session cache. Concurrent invocations consume independent memory and CPU.

## Compatibility and consequences

No additions to state v1, archive v2, the scheduler, constitutional JSON, case identities, the publication manifest or browser data. No migration or backfill is required. Previous scenarios continue to replay from their original plans. To reproduce a preview retain the source version, admitted checkpoint and input facts. The printed audit has no import or production authority. Retiring the CLI entry and typed runtime leaves no stored legislative state to recover.

The model covers exact districts, binary obligations, aggregate ballots and one fixed charter per run. It cannot infer jurisdiction from geography, change the charter mid-docket or arbitrate real legal claims. Any future durable authority requires a separate compatibility decision with bounds, replay and projection tests.
