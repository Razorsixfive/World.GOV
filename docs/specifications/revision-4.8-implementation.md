# Revision 4.8 implementation report

**Increment** · Phase 4, Territorial Registry, on 2 December 2026. [Master specification §10](revision-4.0.md#10-interactive-geographic-navigation) · [Continuation specification §11](revision-4.3.md#11-territorial-registry-and-geographic-navigation) · [Original scope](revision-4.8-handoff.md)

**Source baseline** · `0179c556acd1afd1c77f296e7867036882f12311` on `main`, with a clean working tree at the start. [Revision 4.7 report](revision-4.7-implementation.md)

**Status** · Implemented and locally verified on Windows and Debian.

## Implementation

- The static portal provides a Canvas map and equivalent paginated area list at `/registry`. The current publication contains 177 modern reference features, including two registered modules, 12 mapped proposals and eight disputed or uncertain features. An unmapped registered country stays navigable in the list. Pointer, touch and keyboard use share the selected area with the list. Region, historical date and area are linkable under the Pages base path.
- The authored version 1 geography input uses an explicit feature-to-country mapping and the existing community issue manifest. The registry links to existing country, incident and historical state pages. The reviewed Bonn marker for `DE-1949-001` links to the documented source. Modern reference shapes carry visible attribution and a modern boundary label. Historical arrangements use the published sidecars and the Core as-of projection, including applicable periods and possible coverage gaps. [Geographic provenance and review](../territorial-registry.md)
- The exporter derives an optional bounded registry index and a shape file, advertises both in the existing version 1 manifest, and includes both in the publication ID. The browser reuses the publication cache and cancellation. A missing or unreadable shape file leaves the list available. A prior publication without the registry provides the existing country directory link. [Registry architecture](../architecture/ADR-010-territorial-registry.md)
- The geography input has its own schema. Existing country, incident, source, government state and archive schemas retain their versions. The implementation uses the existing tooling and browser runtime with no new package. The .NET 10 dependency baseline and coordinated .NET 11 migration requirements carry forward. [Dependency maintenance](../dependency-maintenance.md)

## Delivery measurements

Measured the fixed-time canonical exports against Revision 4.7 on Windows x64 build 26100 with SDK 10.0.404, runtime 10.0.15, Node.js 22.18.0 and headless Edge 158.0.4370.45. Gzip sizes use level 9 on individual files. Browser checks use uncompressed loopback assets, a fresh navigation and polling to detect meaningful content. Timings are local observations with uncontrolled filesystem caches and concurrent verification load.

| Asset or request group | Revision 4.7 raw / gzip bytes | Revision 4.8 raw / gzip bytes |
|---|---:|---:|
| Landing data, three requests | 162,970 / 42,613 | 172,363 / 45,035 |
| Core and Web application assemblies | 585,258 / 207,887 | 634,410 / 225,277 |
| Registry index | — | 23,921 / 2,806 |
| Reference geometry | — | 170,431 / 54,663 |
| Canvas module | — | 7,510 / 2,446 |

The landing manifest grows by 88 bytes and the shared locales by 9,305 bytes. The landing summary is byte-identical. Edge observed three landing data responses and no registry files or renderer on that route. Opening the registry makes four data requests including the shared manifest and locales, and one request for the local renderer. A selected registered country may load one additional history sidecar. Direct desktop registry navigation reached map readiness in 1.11 and 1.12 seconds in the two runs.

The geometry stays below the 64 KiB gzip ceiling. An equal-input comparison yielded 31,668 bytes for TopoJSON and 54,553 for preliminary GeoJSON. The accepted format uses the existing JSON stack and Canvas. [Format comparison and budget](../architecture/ADR-010-territorial-registry.md#format-and-request-budget)

In the seed 4202 browser runs, navigation from another portal route to the registry and its BCE location took 318 ms with the minimal catalog at 1440 × 900. With the 200-country catalog at 390 × 844, 60 ms latency, 15 Mbps down and 2× CPU slowdown, the same navigation took 1,152 ms. Both rendered three test shapes, kept lists at 12 rows or fewer per page, and retained access to the unmapped country. The synthetic timing exercises catalog scale and mobile constraints. The 177-feature authored timings exercise the full overview geometry.

## Verification

| Check | Result |
|---|---|
| Windows and Debian | Release restore and build succeeded with zero warnings and errors. All 188 tests passed on Windows and Debian 13.2. Complete authored validation passed for 2 countries, 21 incidents and 46 registered sources. |
| Registry tests | Eight new cases cover seed 4202 map and catalog joins, promotion, disputed and missing geography, marker evidence and BCE filtering, invalid features, duplicate mappings, missing proposals, incorrect sources and older inputs without registry data. |
| Synthetic scale | Seed 4202 minimal (2 countries, 10 incidents) and large (200 countries, 10,000 incidents) validated and exported twice. The fixture data remains synthetic and is served only by the isolated harness. |
| Development server and Pages | The loopback development server verified the Blazor shell, direct country and registry routes and registry assets. The Windows and Debian local Pages builds used the `/World.GOV/` base path and matching 404 shell. The canonical and Windows institutional demonstration data passed complete projection checks. The fixed-time registry datasets had identical SHA-256 hashes on both platforms. |
| Browser, accessibility and compatibility | Edge checked 45 route samples at 14 sizes in each of English and Danish. Interaction checks verified keyboard focus, an announced pressed state in the accessibility tree, touch emulation with reduced motion, list and map synchronization, deep links, reload, date and region filtering, pagination, and recovery from missing or invalid data. The Revision 4.4 and pre-sidecar artifacts retained their established routes. |
| Safeguards | Workflow lint passed. The government inputs, country records, workflow files and Git references retained their earlier contents. |

### Local launcher follow-up · 3 December 2026

The original Windows launcher built the web project before exporting the registry assets. A clean launch reproduced the reported failure. The registry index returned HTTP 200 through the development server's fallback and the geometry returned HTTP 404. The launcher now builds the web project after the export. The smoke test follows that order and checks that both registry paths are in the build-time manifest as well as being served over HTTP.

A clean run of the fixed launcher listed both files in the manifest and served them with HTTP 200. Headless Edge rendered the modern map for `1945-12-12` and rendered the map and Bonn incident link for `1949-05-23`. The updated development-server smoke test passed on Windows and Debian.

## Production compatibility

The public state ref still pointed to `cbc615fef837969012c798f4f61dde2b173bc6dd` at revision 20. Both that archive and revision 19 at `8506cb128890d617297cae25170b7770b11e5f1f` passed read-only archive validation, local restore and complete public projection on Windows and Debian. All 29 files in each archive retained their hashes. Each snapshot contains 38 cases and public references, 85 reports and decisions, four pending events and four receipts.

Each fixed-time export kept 246 of the 248 prior files byte-identical. The manifest adds the dataset paths and publication identity, and the locale catalog adds public strings. Each export adds two files. Government runtime, workflow permissions, activation, UTC schedule keys, deduplication, budgets, receipts and existing routes are covered by the preserved archive and publication paths and the regression suite. Rollback uses an earlier static Pages artifact.

## Limitations and continuation

Historical boundary geometry remains unavailable. The map shows modern, overview-scale reference geography, and the Bonn marker represents an approximate place supported by the incident's source. Arrangement coverage follows the authored history sidecars. Relationships remain linked through the incident records. Cross-catalog government-system filtering is deferred pending comparable reviewed evidence.

Browser verification used Chromium inspection, viewport and touch emulation. Physical devices, non-Chromium engines and live assistive-technology sessions were outside the available checks. Local publication used the installed WebAssembly tooling.

The existing MCP read tools and isolated draft workflow are covered by the complete suite. Federation is at the architectural handoff and analyzer work remains in its later phase. Revision 4.8 is local. Production state writes, live workflow dispatches and publishing require explicit maintainer authorization.

Revision 4.9 starts with an ADR for trusted identity, bilateral consent, message bounds and archive implications, followed by a seed 4202 exchange between two isolated instances. [Revision 4.9 handoff](revision-4.9-handoff.md#exact-continuation-point)

**Suggested commit** · `feat(portal): add evidence-backed territorial registry`
