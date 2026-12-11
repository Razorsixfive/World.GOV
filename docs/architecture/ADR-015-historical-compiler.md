# ADR-015 · Historical compiler and Virtual Git

**Status** · Accepted for Revision 5.3, 11 December 2026.

## Decision

Core owns the pure version 1 compiler and virtual read models. Tooling prepares bounded country inputs from the validated catalog, the existing relationship index and validated incident places. The CLI writes structured JSON. The static exporter advertises `history/compiler-v1` once in the existing manifest and writes one compact `{CountryId}.json` input per listed country. Blazor loads the chosen country and, when needed, one comparison country through the existing publication-scoped cache and bounded response reader. The landing route retains its three data requests. An older publication without the compiler capability reports unavailable and can still serve the historical state and graph routes.

The compiler reuses `HistoricalProjection.AsOf` for constitutional periods and transitions and shares its incident cutoff logic. Evidence stays inside its owning record. Periods and transitions retain their authored IDs and a shared sidecar origin. Institution and leadership claims retain their parent period identity, name and evidence. Relationship IDs, typed endpoints, basis, attribution, source references and review provenance come from the admitted edge. Period claims have no separate stable IDs in v1. The compiler does not equate undated graph entity descriptions with dated institutional facts.

A country relationship input covers directly recorded sourced edges for which either endpoint includes that country. It excludes legacy links and makes no transitive derivations. The open graph view retains legacy links, direction and existing traversal limits. Location entries are source-backed incident references from the Territorial Registry. Registry feature IDs identify reference-map features. Historical geometry and dated territorial jurisdictions are unknown.

The output includes the normalized selection text and a schema version. Records have deterministic order by date and ordinal ID, or by ordinal ID for relationships. Locations sort by incident and geography IDs. Source excerpts sort by ID and preserve source titles and URLs. Comparison includes complete selected snapshots and sorted presence and timing changes by section. A diff cannot establish historical causality, or compare changes between authored catalog versions. No timestamps, real commit metadata, fictional diagnoses, government state or credentials enter the compiler input.

## Virtual relationship annotations

An optional `virtualOperation` string can annotate the version 1 relationship schema. It belongs to the underlying edge's existing editorial review. The allowable pairs are `Fork` with `Inherited`, `Merge` with `Succeeded`, `Revert` with `Replaced` and `CherryPick` with `Inherited`. The catalog checks relationship semantics and requires documented or attributed interpretive evidence. Type compatibility alone does not establish support. A reviewer must verify that the evidence supports the specific metaphor, including what was inherited, joined, restored or selectively adopted. The compiler never supplies a default annotation.

Virtual operation IDs have the form `VIRTUAL-{Operation}-{RelationshipId}`. These views cannot modify history or run Git. The stable incident simulation ID remains unchanged and is reused across country perspectives. Real Git commands, GitHub fork observation receipts, and future counterfactual branches occupy separate domains. [Data authority](ADR-013-revision-5-data-authority.md) · [Virtual history decision](ADR-002-virtual-history-is-not-git.md)

## Limits and failure states

Each input permits up to 2 MiB of compact UTF-8 JSON, 1,024 incidents, 2,048 sourced relationships, 256 periods, 512 transitions and 256 incident locations. Crossing a cap replaces the entire country input with an explicit resource-limit record. This avoids treating an arbitrary prefix as the earliest observation, a full snapshot or a record loss in a diff. Readers reject invalid versions, mismatched country IDs, malformed records and advertised files above the byte cap. An advertised missing or invalid file remains retryable. Browser reads are tied to the publication lifetime, and the shared request cache limits retained entries. Results render at most 20 entries per section page. The graph reader retains its independent page and traversal budgets.

The compiler has no persisted state. Rollback uses an older static artifact or source revision. To expand beyond these limits, retain explicit coverage and evaluate versioned partitioning with measured browser workloads. [Route-specific publication](ADR-007-route-specific-static-publication.md) · [Graph delivery](ADR-014-historical-graph-delivery.md)
