# Revision 4.8 Territorial Registry handoff

**Status** · Delivered in Revision 4.8. Phase 4 defines geographic navigation for registered countries, historical incidents and documented arrangements. [Implementation report](revision-4.8-implementation.md) · [Master specification §10](revision-4.0.md#10-interactive-geographic-navigation) · [Continuation specification §11](revision-4.3.md#11-territorial-registry-and-geographic-navigation)

## Exact continuation point

Read [AGENTS.md](../../AGENTS.md), the [implementation tracker](implementation-tracker.md), the [Revision 4.7 report](revision-4.7-implementation.md), the [historical projection ADR](../architecture/ADR-006-evidence-backed-historical-projection.md) and the [route-specific publication ADR](../architecture/ADR-007-route-specific-static-publication.md). Record the geography data, attribution and delivery decision in an ADR. Evaluate one lightweight vector format and a suitable licensed local dataset. Measure a representative payload before choosing a renderer. Start with a synthetic seed 4202 fixture and a small geometry sample. Demonstrate registered, proposed and missing geography states in the equivalent list before integrating a map.

## Architectural starting points

| Area | Work for Phase 4 |
|---|---|
| Country identity | Use `ContentCatalog` and its country identifiers for implemented modules. Resolve geographic feature identifiers through a reviewed mapping and retain stable IDs. Derive proposed entries from existing community contribution data. Give unsupported areas and fictional recognition distinct states. |
| Evidence and dates | Reuse `HistoricalProjection.AsOf` and the published history sidecars. Keep the modern reference view clearly labeled. Show historical boundaries or incident coordinates only when a source supports the feature for the selected date and the license permits redistribution. Display uncertainty, disputed geography and unavailable boundaries explicitly. |
| Assets | Compare simplified GeoJSON and TopoJSON for the initial overview. Record source, version, license, attribution, transformation and geometry assumptions. Evaluate projection, mobile rendering and compressed size. Host the selected files with the static site. |
| Delivery | Use `StaticSiteExporter`, the existing publication manifest and `PortalDataService` for an additive, route-specific dataset. Retain the current landing request budget and handle older exports with geography unavailable. Keep existing country, incident and historical state URLs under the Pages base path. |
| Access and interaction | Provide an equivalent keyboard- and screen-reader-accessible list with country selection and links. Keep map and list selection synchronized. Support touch, narrow viewports, visible focus, meaningful selected states, reduced motion and English and Danish labels. |
| Boundaries | Geography remains a static read operation. Existing evidence review, CI, operations, archives, schedules, receipts, budgets, activation controls and publication authorization govern any contribution or release. Server-based mapping, visitor tracking and location collection fall outside Phase 4. |

## Implementation and verification order

1. Agree on the documented data authority, feature-to-country mapping and size budget. Test the mapping with synthetic registered, proposed, unknown and disputed cases. Demonstrate where historical location and boundary evidence is recorded and how missing evidence is shown.
2. Add the smallest optional publication dataset and equivalent accessible list. Exercise country selection, category distinctions, date filtering, direct URLs, missing data, older manifests and failed loads. Measure which datasets the landing page and the registry request.
3. Integrate the local interactive view after the list and dataset pass. Evaluate country highlighting, evidence-backed incident and arrangement links, relevant region and date filters, touch and keyboard use. Verify English and Danish, mobile and desktop, and keyboard focus with the established browser suite. Record browser and assistive-technology limitations.
4. Run Release restore, build, tests and authored validation on Windows and Linux when available. Run the existing smoke, local Pages and pinned archive checks. Report compressed geometry size, first-load impact, route requests and rendering behavior at representative sizes.

## Acceptance criteria

- The registry provides a usable map and an equivalent list. Both communicate the difference between registered countries and proposed or unsupported areas and link to existing country, incident and historical state content.
- Every published geographic asset has verified licensing and attribution. Historical features carry appropriate evidence and time scope. A modern reference map remains explicitly labeled when historical data is unavailable.
- The view works with touch, keyboard and reduced motion. English and Danish layouts, links and empty states work at representative mobile and desktop widths.
- The landing route retains its data request budget. Older publications still serve the established routes. The production safeguard and archive compatibility checks pass before Phase 4 closes.
