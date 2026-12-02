# Revision 4.5 handoff

This handoff records the original Phase 3C scope. [Implementation and verification report](revision-4.5-implementation.md)

**Prepared** · Phase 3C, Historical Delivery Scalability. Start with [Revision 4.3 §7.1](revision-4.3.md#71-existing-measurements) and [Phase 3C](revision-4.3.md#phase-3c--historical-delivery-scalability). Phase 3B supplies the evidence-backed projection and its version 1 country sidecars. [Projection ADR](../architecture/ADR-006-evidence-backed-historical-projection.md)

## Starting architecture

| Area | Revision 4.4 baseline |
|---|---|
| Authored content | `ContentCatalog` loads and indexes existing country, incident and source records. An optional country `history.json` describes periods and transitions and retains existing source and incident references. `ContentValidator` validates the full catalog before export. |
| Static publication | `StaticSiteExporter` owns the version 1 manifest, locale and source indexes, and per-country incidents, timelines, diagnostics and constitutional sidecars. Government registries already publish paged indexes and detail records. |
| Browser | `PortalDataService.EnsureLoadedAsync` memoizes a single load. After the manifest, it reads global data and then incidents, timelines and diagnostics for every country. `HistoricalStatePage` additionally loads the advertised sidecar for one selected country. Old manifests without that sidecar continue to provide incidents and an unknown arrangement. |
| Semantics | `World.GOV.Core.HistoricalProjection` is the shared reference for date precision, overlaps, provenance, incident cutoffs, transition navigation and comparison. Existing CLI operations and link formats are inputs to compatibility tests. |
| Existing measurements | The previous seed 4202 large profile used 200 countries and 10,000 incidents. The landing page requested 606 data responses and decoded about 35.8 MB. Tooling warm load was about 10.5 seconds and warm export about 1.42 seconds. Reproduce the baseline with the new manifest before optimizing. [Prior measurements](revision-4.1-implementation.md#browser-measurements) · [Load and export measurements](revision-4.2-implementation.md) |

## Implementation sequence

1. Reproduce the baseline first. Use the existing benchmark and browser harness with seed 4202 small and large fixtures. Capture the route, viewport, cold or warm conditions, request count, transferred and decoded bytes, time to meaningful content, navigation and filter latency, memory, export size and cache behavior. Keep the fixture artifacts so comparisons use identical input.
2. Inventory the data needed by landing, country directory, country detail, incident detail, timeline, search and historical state. Start with landing and layout initialization. Define an additive manifest and the smallest derived landing summary needed for current content, then move route-specific data reads away from the global bootstrap. Use the existing static exporter and version-aware paths.
3. Keep stable country and incident links. Load country history and referenced sources for a selected route, then evaluate indexes and bounded paging for cross-country incident search, relationship lookup and timeline views. Preserve projection outcomes before and after the delivery changes. Reuse an existing registry paging pattern where it fits.
4. Define publication identity and request lifetime. Cover concurrent duplicate requests, cached success, cancelled navigation, retry after failed loads, absent data in older manifests and invalidation on a newer publication. Measure each added partition or index before committing to it.
5. Profile schema evaluation and per-file reads separately from export and browser changes. Try parse reuse or bounded processing only if measurements identify a bottleneck. Retain complete authored validation at the export entry point.

## Acceptance and safeguards

- Landing traffic depends on visible content rather than total catalog size. Show before-and-after request, byte and timing measurements for the same fixtures, including narrow viewports and constrained network or CPU where available. Record cold and warm cache conditions.
- Country, incident, timeline, search and historical-state routes remain usable under the Pages base path, including direct loads, keyboard navigation, localization, Developer output, pagination and failed-data recovery. Verify compatibility against a Revision 4.4 artifact and one that predates the historical sidecars.
- Keep static hosting and derived publication datasets. Preserve existing incident, source, government and constitution identifiers and the public export's authorization and schema boundaries. Exercise a pinned read-only canonical archive and verify the full publication. Keep the MCP adapter and other later phases outside this increment.
