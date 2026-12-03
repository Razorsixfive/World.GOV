# ADR-010 · Territorial Registry data and delivery

**Status** · Accepted for Revision 4.8 on 2 December 2026.

## Authority and provenance

The version 1 Territorial Registry projection combines four sources.

| Data | Authority |
|---|---|
| Modern shape, label, and region | Natural Earth Admin 0 Countries at 1:110m. Use `ADM0_A3` as a stable feature key, `NAME_EN` or `NAME` as its English source label, and `CONTINENT` as the region filter. |
| Registered country | The authored `ContentCatalog`. The reviewed map joins a feature to an explicit country ID. An unmapped registered country has a list entry and its existing routes. No ISO-field or sovereign-unit inference adds a module. |
| Proposal | A reviewed mapping to the country-module entry in the local community issue manifest. A matching catalog country takes precedence when a proposed module is added. Geographic areas with neither authority are unrepresented. |
| Historical evidence | Existing published country history sidecars and `HistoricalProjection.AsOf` determine arrangement summaries. A reviewed incident location references an incident, its registered historical source, and a redistributable approximate reference point. |

Natural Earth uses a de facto default. The overview marks `CYN`, `FLK`, `ISR`, `KOS`, `PSX`, `SAH`, `SOL` and `TWN` as disputed or uncertain at this scale based on source attributes and separately represented contested features. Flags are illustrative, with no sovereignty or exhaustive claims coverage. Greenland remains a separate source feature, with no automatic mapping to the Denmark module. Registration, geography and fictional recognition use independent authorities. The registry does not read runtime recognition or infer federation membership. [Natural Earth cultural vectors](https://www.naturalearthdata.com/downloads/110m-cultural-vectors/) · [Natural Earth boundary policy](https://www.naturalearthdata.com/about/)

Phase 4 publishes no sourced historical polygons. The date filter changes incident locations and documented government periods while the map remains labeled as a modern reference. A future historical boundary record needs licensed geometry, a reviewed geographic claim and explicit start and end evidence before a historical layer can be designed. The registry offers no geometry for unknown historic borders.

## Format and request budget

The measured input was Natural Earth's 1:110m country geometry theme version 5.1.1 at repository tag `v5.1.2`, quantized to 0.01° with map-only fields. A four-feature sample used Denmark, Germany, Sweden and Western Sahara. TopoJSON used the same features encoded with `topojson-server` 3.0.1 and a 36,001-step grid. Gzip sizes are bytes at level 9, before normalizing the one collapsed North Korea ring and including GeoJSON null feature properties in the final export.

| Sample | GeoJSON raw / gzip | TopoJSON raw / gzip |
|---|---:|---:|
| Four features | 2,409 / 909 | 2,031 / 933 |
| Full 177-feature overview | 167,309 / 54,553 | 92,953 / 31,668 |

Compact GeoJSON meets the 256 KiB raw and 64 KiB gzip geometry limits. A Canvas 2D module projects it directly and computes hit targets from the same shapes. TopoJSON reduces the full transfer and adds decoding. The index has a separate 48 KiB raw and 16 KiB gzip budget. The exporter checks both budgets and validates joins, point and polygon structure, and incident evidence links. The geography guide records the licensed inputs and exact transformation. [Territorial Registry guide](../territorial-registry.md)

The version 1 publication manifest gains two optional paths, one for the list index and one for the geometry. Both participate in the publication hash and use the existing request cache and cancellation. The landing route retains its three data requests. An unfiltered registry adds two dataset requests to the shared manifest and locales, and loads one local Canvas module. A selected registered country may load its advertised history sidecar. A list remains available when geometry is absent or unreadable. An older publication with neither path uses the established country directory. [Route-specific publication ADR](ADR-007-route-specific-static-publication.md)

## Interaction and operations

The map uses equirectangular display with regional framing. It has static geometry, no animation, and keyboard and pointer selection. The paginated area list shares the selection and links, adds countries without mapped shapes, and supplies the same status in text. The year or date is a Gregorian window for located incidents and an as-of query for documented arrangements. Region filters operate on modern reference areas. Stable shareable query parameters use the existing Pages base path.

The existing incident relationships remain accessible at the linked incident. Drawing relationships across modern borders could imply geographic evidence, so the first release leaves those relationships in the records. The projection lists arrangements at the selected date and preserves ambiguity. Cross-catalog government-system filtering is deferred until there is reviewed comparable classification and coverage.

The export is a static read of authored data. No packages, network calls at runtime beyond ordinary site assets, privileged access, telemetry, runtime operations or state migration are required. The existing publication gate and artifact rollback continue to apply.
