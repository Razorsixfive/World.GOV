# ADR-006 · Evidence-backed historical projection

Accepted for Revision 4.4.

## Context

Incident dates describe events and may be imprecise. Country coverage describes contributed records. The fictional constitutional runtime has its own scenarios, effective dates and receipts. An as-of query requires separately reviewed periods and explicit rules for interpreting their boundaries.

## Decision

Each country can author a version 1 `history.json` beside its existing manifest. The schema requires stable country-scoped IDs, evidence and registered source references. It supports optional institution and leadership claims with their own evidence, links to existing incidents and transitions between named periods. The catalog loads the sidecar only when it exists. Semantic validation checks links, country ownership, date precision and the accompanying evidence. It permits overlapping period records.

One pure projection in `World.GOV.Core` serves the CLI and the WebAssembly portal. It compares exact Gregorian days and closed Gregorian date windows. Day queries select one civil day and year queries select a calendar year. Period starts are inclusive and ends exclusive. Where the boundary windows overlap or leave gaps, the result reports what can apply and where coverage is uncertain. An unbounded approximate date or an unsupported calendar leaves order indeterminate. The signed-year and leap-day conventions match existing historical validation. Stable IDs break presentation ties while adjacent transition links retain all possible nearest records.

The static exporter advertises each optional `history/{CountryId}.json` file in the existing version 1 manifest. The historical-state route reads only the selected advertised sidecar. Prior manifests remain valid and produce ordinary unknown arrangement results with their available incidents. An advertised file that fails to load produces a separate error. Existing incident, chronological timeline and country datasets keep their contracts and routes.

## Consequences

Historical lookup, comparison and checkout use the same read-only projection of authored records. The history path has no dependency on the fictional government, scheduler, archive store or Git. A correction can update evidence or coverage while retaining stable incident, source and period identifiers. Rollback uses an earlier static artifact or source revision. The history sidecar requires no archive migration.

Historical projections use the selected country's published incidents, scoped source excerpt and locale catalog. The site advertises these datasets additively and reads older publications through the same projection. [Route-specific static publication](ADR-007-route-specific-static-publication.md)
