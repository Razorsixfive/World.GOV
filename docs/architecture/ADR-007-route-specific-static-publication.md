# ADR-007 · Route-specific static publication

Accepted for Revision 4.5.

## Context

The version 1 portal loaded historical incidents, virtual commits and diagnostics for every country before displaying the overview. The seed 4202 large catalog triggered 606 requests for 35.8 MB of JSON. A static export already provided country incident files and optional constitutional history. The overview, directory and cross-country views needed smaller read models.

## Decision

`StaticSiteExporter` derives the catalog datasets during full content validation and export. The version 1 manifest advertises each optional dataset. Existing version 1 paths and the history sidecar schema remain readable.

| Route | Data after the manifest and locale catalog |
|---|---|
| Overview | `catalog/landing.json` holds the build status, counts and five recent incident cards. |
| Country directory | `catalog/countries.json` supplies identity, coverage, supported locales and incident counts including shared memberships. |
| Country detail and tour | `incidents/{CountryId}.json` supplies the selected country's records. The tour selects Denmark. |
| Incident detail | The stable ID prefix identifies the country partition. Evidence comes from `catalog/evidence/{CountryId}.json`. A related incident in another country loads the relevant country partition for its localized title. |
| Incident explorer | `catalog/incidents.json` supplies the date, country membership, filters, titles and searchable factual summaries. Filter results are computed once for each change and shown eight per page. |
| Historical timeline | `catalog/timeline.json` supplies dated event membership, regions, localized titles and English simulation output. Shared events retain their linked perspectives and the timeline renders up to 24 event groups per page. |
| Historical state | The selected country's incidents, evidence and advertised history sidecar supply the existing Core projection. A country list without a selection reads metadata only. |
| Historical Museum | The landing reads the country directory. A dated view or comparison uses up to two bounded compiler files with local section changes and pagination. [Museum ADR](ADR-016-historical-museum.md) |
| Build and standards | The build console reads the build result, module metadata and the diagnostic preview with counts. The standards route reads its index and the selected document. |
| Territorial Registry | The registry reads its optional area index and modern geometry. A selected country can read its advertised history sidecar. The map module loads from the registry page. [Territorial Registry ADR](ADR-010-territorial-registry.md) |

The manifest includes the available incident locales and a SHA-256 publication ID derived from the manifest metadata and the paths and byte digests of the exported files. Identical exports produce the same ID. Changing a published record invalidates the cache even when a fixed timestamp is reused. The browser rechecks the manifest on navigation and includes the identity in dataset requests. Older manifests use the full timestamp.

A session reuses up to 32 successful dataset reads and coalesces in-flight requests. Cancellation detaches a caller and aborts the HTTP request when the last caller leaves. Failed or malformed reads are removed so the retry control can request them again. A new publication cancels the previous historical load and discards its cache. Each missing optional dataset uses its legacy route-specific fallback. An advertised dataset that fails displays an error. When an older publication has no historical sidecar, the projection can still report incidents and unknown arrangements.

## Consequences

Landing traffic is three requests across the benchmark profiles. The version 1 manifest retains the country IDs and advertised paths, so its metadata grows with the number of countries and sidecars. Search and timeline each read one compact catalog index because their filters and ordering span the full catalog. Pagination bounds rendering while the indexes remain in memory. The static export grows by the size of the derived datasets. Measurements and remaining limits are in the [Revision 4.5 report](../specifications/revision-4.5-implementation.md).

The publication ID is a cache key. Archive checksums and the government publication verifier establish the integrity and approval of the government projection. The existing Pages artifact is the deployment unit. Its entry point and fallback have the same bytes and base path. The browser rehearsal serves the fallback with HTTP 404 on deep links, as Pages does. For a source rollback, prefer rebuilding the prior compatible source against the current verified archive so published references and receipts stay current. [Recovery runbook](../government-release.md#6-existing-installations-and-rollback)

Revision 4.13 shows how the publication updates when one existing country gains a sourced incident. The exporter derives the Germany partition, evidence, discovery indexes and publication ID from the same authored files. The query-date incident list includes the record using its structured date. Historical arrangements continue to use their evidence-backed sidecar. [Final implementation report](../specifications/revision-4.13-implementation.md)
