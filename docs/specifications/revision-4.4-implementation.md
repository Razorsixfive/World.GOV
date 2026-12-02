# Revision 4.4 implementation report

**Increment** · Phase 3B, Historical Time Travel, on 2 December 2026. [Revision 4.0 §9](revision-4.0.md#9-historical-time-travel) · [Revision 4.3 §6](revision-4.3.md#6-historical-time-travel)

**Source baseline** · `f52f705056b09b7702f6575333916f43876961c9`, with the verified Revision 4.3 workspace changes already present. [Revision 4.3 report](revision-4.3-implementation.md)

**Status** · Implemented and locally verified.

## Implementation

- One projection in Core resolves as-of selections and comparisons for the CLI and portal. It reuses `HistoricalDate`, `HistoricalContext`, country and incident contracts, catalog indexes and source IDs. Exact days, year windows, ranges, uncertain and unsupported bounds, BCE, overlaps, missing leadership, incident cutoffs and adjacent transitions have explicit outcomes.
- The optional `historical-periods-v1.schema.json` validates country sidecars. `ContentCatalog` and `ContentValidator` check evidence, IDs, date shape and linked records. `StaticSiteExporter` adds per-country files to the existing publication manifest. Older authored catalogs and published manifests remain readable. [Projection ADR](../architecture/ADR-006-evidence-backed-historical-projection.md)
- The CLI adds `history COUNTRY --at`, `historical compare` and `historical checkout`. The latter runs the same pure historical read path as the former. It takes no state path. The original `history --year` still renders the fictional `SIM-` timeline.
- The portal adds a localized date selector, constitutional timeline, transition links, comparison, source links, explicit uncertainty and English Developer output. `/history/state?country=DK&at=1849-06-05&compare=1850` preserves the selection. Only this view reads a history sidecar and only for the selected country. The broader startup architecture remains Phase 3C.
- Denmark contributes two selected periods around the June Constitution and their transition. Germany contributes two selected periods for the Federal Republic and the 1949 and 1990 transitions. These use existing incident IDs and sources. Two additional source registrations support Frederik VII's continued reign and clarify the Basic Law's effective date. The German projection begins on 24 May 1949 following promulgation the previous day. Editorial coverage cutoffs are stated in the records. [Folketinget](https://www.ft.dk/da/folkestyret/grundloven-og-folkestyret/grundlovens-og-folkestyrets-udvikling) · [Kongerækken](https://www.kongehuset.dk/monarkiet-i-danmark/kongerakken) · [Bundestag on the Basic Law](https://www.bundestag.de/parlament/grundgesetz/aktueller-begriff-grundgesetz-643586) · [Article 145](https://www.gesetze-im-internet.de/gg/art_145.html) · [Bundestag on reunification](https://www.bundestag.de/dokumente/textarchiv/deutsche-einheit-202098)

## Verification

Windows x64 and Debian x64 under WSL2 used SDK 10.0.404 and runtime 10.0.15. Windows browser checks use Edge 158.0.4370.45 and Node.js 22.18.0. Local static publishing uses the standard WebAssembly runtime without the optional native workload.

| Check | Result |
|---|---|
| Restore, Release build and test | Windows and Debian restored and built with zero warnings and errors. All 164 tests passed on each platform. |
| Authored catalog and fixture | Both platforms validated 2 authored countries, 21 incidents and 46 sources. The isolated seed 4202 fixture validated 2 synthetic countries, 10 incidents and 10 sources. All 41 fixture inputs matched across Windows and Debian. |
| Regression additions | 14 tests cover date parsing and precision, BCE and the absence of year zero, same-day ties, overlaps, exact transition and incident cutoffs, unknowns, linked evidence, malformed sidecars and additive publication. |
| Development server and local publication | DevServer smoke and WebAssembly publish passed on both platforms. On Windows, the final Pages artifact passed the full public projection verifier with the `/World.GOV/` base, identical `index.html` and `404.html`, framework output and no DevServer binary. The four-case institutional artifact also passed its projection verifier. |
| Read-only checkout | Checkout output matched byte for byte on repeat. Comparison, BCE unknown coverage, the original `--year` query, invalid dates and countries, duplicate options, state argument rejection and fixture lookup passed. The working tree, index, refs and pinned archive hashes matched before and after the CLI checks. |
| Browser | Headless Edge passed 42 route samples at 14 viewport sizes in each of English and Danish. Checks covered base-path deep links, source and incident links, comparison, keyboard submission and validation, locale switching, English Developer text, reload and browser history, a Revision 4.3 published export and malformed advertised data. Existing institutional filtering, pagination and keyboard checks also passed. |

### Measurements

The Windows seed 4202 minimal fixture grew from 75,350 to 80,424 exported bytes. Its existing landing-related datasets grew from 38,833 to 38,881 bytes. In single runs, warm catalog load was about 31 ms and 83 ms, peak tooling memory about 65.3 MiB and 66.3 MiB, and warm export about 52 ms and 165 ms. Load conditions varied during the checks. Treat these small-fixture timings as observations. The repeated baseline and workload controls for delivery performance are part of the next increment.

The canonical Pages artifact started in Edge with 12 landing data responses, matching the Revision 4.3 request count. The local run took 476 ms to receive response headers.

## Production compatibility

The observed public `government-state` ref was `cbc615fef837969012c798f4f61dde2b173bc6dd`. That archive and the earlier `8506cb128890d617297cae25170b7770b11e5f1f` restored and passed the full verifier for revisions 20 and 19. Each held 38 cases and public references, 85 reports and decisions, four receipts and four pending events. All 29 files in each archive copy matched their pre-check SHA-256 hashes.

The fixed-time revision 20 export grew from 239 to 241 files. SHA-256 comparison matched all 236 preexisting files outside the manifest, locale catalog and source index. The two added datasets are the Denmark and Germany history sidecars.

The projection operates on catalog data. Runtime authority, UTC schedule keys, deduplication, archives, receipts, budgets, operation limits, activation switches and publication permissions use the existing paths. The only new production data surface is the optional static history dataset. No infrastructure, deployment job, hosted service, recurring execution or credentials were added. There is no state migration. Roll back with a prior static artifact or source revision. [Government operations](../government-operations.md)

## Documentation and follow-on work

The README, changelog, contributor and development guides link to the [Historical Time Travel guide](../historical-time-travel.md). The ADR defines date semantics and backward compatibility. The [tracker](implementation-tracker.md) links the reports and the [Revision 4.5 handoff](revision-4.5-handoff.md).

Dependency versions and framework policy follow Revision 4.3. PR #23's DevServer 11.0.0 remains gated on a coordinated SDK, target-framework, WebAssembly and launcher migration with CI coverage. Revision 4.4 uses the verified .NET 10 alignment. [Dependency maintenance](../dependency-maintenance.md)

Phase 3C is prepared. It starts by reproducing the current route-loading baseline on the small and large synthetic catalogs. MCP tools and drafting, geographic navigation, federation and the Roslyn analyzer remain later phases. The historical examples cover selected periods. Unsupported calendar conversion and additional authored evidence remain beyond this increment.

Browser verification used desktop Chromium emulation. No physical device or non-Chromium engine was available for this run. Hosted CI and deployment were outside the local verification.

Maintainer authorization is required for commit, push, merge, publishing, live workflows or canonical state writes. Verification used local artifacts and read-only public ref observation.

**Suggested commit** · `feat(history): add evidence-backed historical time travel`
