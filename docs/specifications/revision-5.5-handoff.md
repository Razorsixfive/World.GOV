# Revision 5.5 Historical Postmortems and Root Cause Analysis handoff

**Status** · Planned. Implementation requires a separate authorized phase. [Master specification §10](revision-5.0.md#10-revision-55--historical-postmortems-and-root-cause-analysis) · [Revision 5 tracker](revision-5-tracker.md) · [Revision 5.4 evidence](revision-5.4-implementation.md)

## Starting point

Capture the actual commit, working tree and SDK state. Use the Revision 5.4 Release, authored validation, Pages, scale and copied-archive checks as controls. Start with one failure and one successful change from the reviewed catalog, or use synthetic records where the available sources cannot support the analysis. Keep the German relationship proposals under separate editorial review.

| Reuse | Application to postmortems |
| --- | --- |
| [Evidence and authored validation](../../src/World.GOV.Tooling/HistoricalContentValidation.cs) | Preserve source IDs, original titles, evidence status and uncertainty. Require attribution for substantive analytical claims, and cite the competing evidence separately. |
| [Historical graph](../historical-relationships.md) | Use existing typed references for incidents, institutions and reviewed dependencies. Preserve relationship semantics and provenance when a report cites an edge. A path through the graph supplies context and requires its own evidence to support a contributing-factor claim. |
| [Projection and compiler](../historical-compiler.md) | Reuse dated records and their precision for timelines and period comparisons. Carry unknown and disputed cases through the analysis. |
| [Museum and incident routes](../historical-museum.md) | Connect reviewed postmortems from existing records and keep teaching material historical-first. Preserve the established incident URLs and older publication support. |
| [Government and pattern boundaries](../architecture/ADR-013-revision-5-data-authority.md) | Keep the separately labeled fictional response independent of historical analysis. Link existing patterns through their typed identities and preserve their authority labels. Revision 5.6 and 5.7 own new vulnerability and achievement catalogs. |

## Implementation sequence

1. Inspect the incident, graph, compiler, pattern and fictional report contracts. Map all thirteen fields from §10 to the smallest versioned postmortem contract and decide how to publish and compare two analyses while preserving their individual date, place, sources and uncertainty. Confirm which links can resolve against current contracts and which belong to later revisions.
2. Prototype optional authored records, reusing existing catalogs and validators. Verify stable identity, valid references, evidence-backed timeline steps and provision for multiple contributing factors and competing interpretations. Define explicit coverage for missing impact measurements, outcomes and recurrence evidence. Keep editorial admission independent of shape and reference validation.
3. Use a bounded route-specific static reader with visible attribution and contextual comparison. Exercise historical-only, disputed and separately fictional sections. Preserve prior published records and older manifests. Choose integration points in the existing incident or museum routes once the authoring and comparison contracts are verified.
4. Verify each §10 criterion with targeted tests, including disagreement, no usable measurement, cross-context comparison, legacy incident data, deterministic export, bilingual mobile and keyboard navigation, and unchanged copied canonical archive projections. Record routine and large-data request and byte counts in the phase report.

Open decisions include the owning authored file or optional sidecar, source references at the claim versus section level, the comparison presentation and which reviewed cases can supply enough evidence without extending beyond the admitted catalog. Drafts remain outside historical publication until editorial review. Preserve all existing release, Git and fictional state protections.
