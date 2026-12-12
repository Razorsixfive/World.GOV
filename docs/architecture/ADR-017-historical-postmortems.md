# ADR-017 · Historical postmortems

**Status** · Accepted for Revision 5.5.

## Decision

Historical postmortems use optional, country-owned version 1 sidecars. `ContentCatalog` reads them through the existing schema and snapshot pipeline. `ContentValidator` verifies country ownership, stable unique IDs, incident dates and precision, exact registered sources, typed graph references, and evidence coverage across the report. This keeps previous country and incident contracts readable and preserves their URLs and publication bytes. [Revision 5 data authority](ADR-013-revision-5-data-authority.md)

Reuse `HistoricalContext` for evidence status, uncertainty and sources. Attach attribution per claim and retain the editorial review reference on the report. The timeline reuses `HistoricalDate` and the existing ordering, preserving authored order within ties. The report retains its own place, period and scope. Impact, outcomes and recurrence can carry qualitative claims or an explicit evidence gap. Competing alternatives include separately attributed accounts and their source IDs. Neither the order of events nor graph traversal asserts causality.

Typed node links resolve through the existing historical graph. An explicit relationship link copies the existing edge's period, semantics, attribution and evidence into the report's publication. Legislation and achievements can use existing typed graph entities when available. The fiction field holds an optional authored response and references to existing incident-linked administrative patterns. No government engine operation consumes, produces or updates a postmortem.

## Static delivery and limits

`StaticSiteExporter` advertises `postmortems/index.json` only when records are available. The directory is ordered by ordinal ID. Each detail contains its report, linked authored relationships, and the exact source excerpts required by its claims and edges. The portal uses versioned, bounded reads through its existing publication cache. The older-manifest state and missing selection are distinct from an advertised file that fails validation or download. Comparison loads at most two details and preserves their contexts. Incident and museum entry points require no additional data on their own routes.

| Boundary | Limit |
| --- | --- |
| Authored sidecar | 1 MiB and 32 reports per country |
| Published directory | 512 reports and 256 KiB |
| Published detail | 256 KiB for each report, with up to 20 timeline steps, 8 claims per analysis section, 12 typed nodes, and 8 explicit relationships |
| Browser data requests | 1 directory and 1 detail per selected report, in addition to the shared manifest and locale |

Over-budget details fail before export writes the postmortem files. Stable filenames are versioned in the browser by publication identity. Successful in-place exports remove withdrawn postmortem details from the dedicated output directory. Checked files and directories exclude reparse points. Local verification uses isolated fixtures and retained archive copies. [Authoring guide](../historical-postmortems.md)

## Later phases

Revision 5.6 owns the fictional issue and vulnerability catalogs and any links from those catalogs to historical postmortems. Revision 5.7 owns a broader achievement catalog and governance-pattern coverage. Both can reuse stable postmortem IDs and source-backed context through their own authority boundaries. [Revision 5.6 handoff](../specifications/revision-5.6-handoff.md)
