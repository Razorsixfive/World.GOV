# Revision 5.2 Historical Knowledge Graph implementation

**Checkpoint** · 11 December 2026. **Scope** · Revision 5 master specification §7. [Master specification](revision-5.0.md) · [Tracker](revision-5-tracker.md) · [Intake handoff](revision-5.2-handoff.md) · [Revision 5.3 handoff](revision-5.3-handoff.md)

## Baseline and implementation

The starting commit was `fe35a1a9f4c696494ba17e4eb7e9ae3d12ff1f52`. The working tree contained the Revision 5.1 documentation and eleven partial Revision 5.2 paths inventoried at handoff. Intake status and the tracked diff are retained in the local evidence directory. Revision 5.2 resumed from those files and used the clean 5.1 export, scale results and copied archive pins as controls. [5.1 verification](revision-5.1-implementation.md#verification)

- Reused the optional sidecar loader, scoped catalog snapshots, central validator, graph index, traversal kernel and CLI. Aligned typed reference grammar, evidence status and period checks. Sourced edges use authored identities. Legacy display keys now remain stable through label edits, and incident records and legacy routes retain their labels and direction.
- Extended the static exporter with a content-derived graph generation, sharded membership and sparse adjacency. Its exact index path is added to the existing version 1 manifest. The WebAssembly relationship route follows the same traversal through a bounded static reader. It includes incoming and outgoing navigation, transitive paths, evidence and cross-country filters, direct pagination, source links and keyboard-readable results in English and Danish.
- The government runtime, scheduler, archive format, receipts, production workflows and existing history and projection contracts use their established paths. No new project, service or package dependency was introduced. The graph reader is available for future MCP use within that adapter's limits. MCP command additions are assigned to a later revision. [Graph decision](../architecture/ADR-014-historical-graph-delivery.md) · [Relationship guide](../historical-relationships.md)

## Historical evidence

The [editorial proposal](../contributing/germany-relationships.proposal.json) preserves the two inherited German relationships and treaty entity byte for byte outside loaded catalogs. Its SHA-256 matches the 5.1 intake hash `5a546a68e481e2fc94b897f41abb19dccfc9cb96cc699fb74fb80623d7cee69d`. The identifiers `DE-REL-BORNHOLMER-BEFORE-UNITY`, `DE-REL-TREATY-UNITY` and `DE-ENTITY-UNIFICATION-TREATY` are reserved in that proposal. Its draft review references require a recorded maintainer decision before admission. The authored catalog currently demonstrates legacy context. The development fixtures carry explicit synthetic relationships for end-to-end checks.

- `SRC-DE-010` supports the barrier opening at Bornholmer Straße on 9 November 1989. `SRC-DE-003` records accession on 3 October 1990. The proposed `Preceded` edge describes the dated sequence. [Hertle account](https://www.chronik-der-mauer.de/material/184406/hans-hermann-hertle-9-november-1989-20-30-24-00-uhr-grenzuebergang-bornholmer-strasse-wir-fluten-jetzt) · [Bundestag account](https://www.bundestag.de/dokumente/textarchiv/deutsche-einheit-202098)
- The Bundestag account describes the treaty's role in regulating accession. Article 9 supports the narrower statement about continued GDR law and Article 1 directly addresses accession and its effective date. Maintainer review can assess the proposed `Enabled` wording and whether to register Article 1 as additional direct evidence. [Bundestag account](https://www.bundestag.de/dokumente/textarchiv/deutsche-einheit-202098) · [Treaty Article 9](https://www.gesetze-im-internet.de/einigvtr/art_9.html) · [Treaty Article 1](https://www.gesetze-im-internet.de/einigvtr/art_1.html)

## Verification

Local evidence is under ignored `.artifacts/revision-5.2/`. Verification used Windows 11 x64, .NET SDK 10.0.404, runtime 10.0.15 and local Chromium. The Windows sandbox required an approved command for the WebAssembly build task host and official NuGet audit.

| Check | Evidence |
| --- | --- |
| `dotnet build World.GOV.sln -c Release` | Passed with zero errors and four occurrences of the inherited `NU1903` warning. Evidence in `final-build.log`. |
| `dotnet test World.GOV.sln -c Release --no-build` | 245 passed, with 229 application tests and 16 analyzer tests. Zero failures or skips. Evidence in `final-test.log`. |
| `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` | Passed for the complete authored catalog of two countries, 22 incidents and 48 registered sources. Evidence in `final-validate.log`. |
| Graph regressions | The suite tests legacy identity, older schema absence, exact references and malformed periods, duplicate and unsupported claims, review snapshots, deterministic fixture output, authoring and publication round-trip, stale generation removal, invalid or oversize advertised data and retry, missing versus empty graphs and pages, cancellation, self and mutual cycles, mixed direction and exact work ceilings. |
| Archive and deterministic export | Restored local copies of `0447661` (revision 26) and `7ff17d2` (revision 25). Complete publication verification passed with 47 cases and 105 reports for each. All 261 government paths and bytes matched the retained baseline per pin, and archive and restored state hashes stayed fixed. The same-time repeat into an existing directory matched every path and byte. Compared with the prior export, 297 existing paths were byte-identical per pin. The manifest and locales changed and 45 graph files were added. Two scheduler dry-run previews of revision 26 at equivalent UTC and UTC+01:00 times matched byte for byte and returned 14 operations. |
| Browser and loopback dev server | The local Pages build passed canonical projection verification with the repository base path and matching fallback shell. Chromium checked 44 routes in each locale at 14 viewport sizes, with zero reported failures. The journeys included graph keyboard navigation, the accessibility tree, unknown coverage, older publication fallback, corrupt-data retry and the existing historical and government flows. The dev-server smoke check served the direct graph link, index and membership assets. Device coverage used emulated viewports. Evidence in `pages-verify.log`, `pages-browser.log` and `devserver.log`. |

## Performance and limits

The synthetic seed 4202 large fixture has 200 countries, 10,000 incidents, 10,545 graph nodes and 10,950 edges, including 950 explicit synthetic edges. The historical projection digest matched 5.1 (`41b440496f83dbefb7b0ee44bb9d6404d15bd7bd8e36a5f1fcbd0163e16fd5ee`). The graph added 10,325 files and 18,334,912 uncompressed bytes, with a largest file of 65,888 bytes. Total export was 63,170,641 bytes. Both passes matched on all 11,504 file paths and bytes. Overview data increased by 100 bytes to 8,322 bytes and the landing route still made three data requests.

Graph index creation took 105.4 ms first and 65.0 ms warm. Overall export took 16.88 s first and 15.46 s warm, compared with 2.45 s and 2.35 s in the retained 5.1 run. The graph adds many small static files. The 5.2 measurement shared the machine with other verification work, so it captures the observed export overhead without isolating filesystem or CPU contention. Peak CLI benchmark working sets were 179 MB first and 186 MB warm. Hardware was the 12-logical-processor Windows host used for the 5.1 baseline.

| Traversal probe | Pages read | Edges inspected | Distinct result edges | Adjacency bytes | First / warm |
| --- | ---: | ---: | ---: | ---: | ---: |
| Normal incident | 1 | 12 | 12 | 6,995 | 8.50 / 0.91 ms |
| Deep legacy traversal, page ceiling and cycles | 24 | 90 | 67 | 58,602 | 9.72 / 13.36 ms |
| Explicit office cycle | 3 | 4 | 3 | 11,101 | 1.39 / 1.95 ms |
| Dense depth four, edge ceiling and cycle | 8 | 256 | 235 | 437,595 | 11.98 / 5.53 ms |
| Second page of high-degree root | 1 | 11 | 11 | 17,344 | 0.68 / 0.61 ms |

Probe times include local file byte-count lookups and exclude full catalog load and validation. Full process CLI and browser measurements are recorded separately. [Reproduction commands](../development.md#generate-inspect-and-benchmark) · [Resource limits](../architecture/ADR-014-historical-graph-delivery.md)

The CLI subprocess checks took about 10–18 s per query on the large fixture, including catalog load and validation. The dense query inspected 256 edges in eight pages, emitted 235 distinct steps and reported the discovered cycle and cutoff. Its JSON output was about 611 KB. The filtered dispute query emitted one edge with both sources, and repeated output matched byte for byte. Unknown nodes, out-of-range depth or page and duplicate flags returned exit code 1.

The browser benchmark used 1440 × 900 desktop and 390 × 844 emulated mobile, with 60 ms latency, 15 Mbps downstream and 2× CPU slowdown on mobile. Counts include the existing manifest refresh. The dense probe follows the high-degree checks, so it reuses the loaded graph index, membership bucket and first root page. Browser measurements are in `verified-scale-desktop.log` and `verified-scale-mobile.log`.

| Browser graph selection | Data requests | Decoded bytes | Desktop / constrained mobile |
| --- | ---: | ---: | ---: |
| Direct synthetic office with evidence | 4 | 19,490 | 251 / 653 ms |
| Disputed relationship filter | 1 | 6,647 | 124 / 131 ms |
| Cross-country outgoing filter | 1 | 6,647 | 19 / 124 ms |
| High-degree root | 3 | 62,841 | 125 / 366 ms |
| Next root page by keyboard | 2 | 23,991 | 125 / 172 ms |
| Dense traversal with cycle and cutoff | 8 | 393,523 | 423 / 1,523 ms |

Cold and warm landing took 1.19 s and 0.87 s on desktop and 7.66 s and 1.46 s on constrained mobile. Peak renderer working sets across the full browser journeys were 321 MB and 300 MB respectively.

## Acceptance evidence

| Revision 5.2 criterion | Evidence |
| --- | --- |
| Trace every substantive edge to evidence | Exact source resolution, evidence and attribution checks passed. The CLI and publication round-trip matched the same structured evidence, provenance, source IDs, preserved titles and URLs. Pending editorial proposals were excluded from the authored graph. |
| Preserve causal and chronological distinctions | The semantic regression rejects an `Enabled` claim submitted with chronological association. The traversal emits original edge steps and adds no causal relationship. |
| Preserve existing historical links | Existing historical records and projections matched their prior bytes and digest. The legacy graph test preserved source, target, type and identity across a label correction. |
| Handle cycles safely | Self and mutual cycle detection, mixed directions, graph deduplication and cancellation passed. The dense stress probe stopped at 256 inspections. |
| Distinguish uncertain, disputed and absent coverage | The sourced round-trip retained dispute status, uncertainty notes and unordered periods. Missing nodes and pages, filtered empty results and nodes with unrecorded relationships have distinct outcomes. |
| Bound and benchmark large traversals | The 10,000-incident profile reached both the 24-page and 256-inspection ceilings in separate probes. Direct pagination returned the remaining 11 edges. Transfer budgets and oversize rejection are covered by the static reader and tests. |
| Integrate CLI, browser publication and future MCP extensions | The CLI and static reader share the Core traversal. The browser has route-specific manifest-scoped loading, localized controls and text navigation. Existing MCP snapshot validation and process tests pass with the optional input, and the reader boundary is documented for future adapters. |

## Security and remaining work

Only reviewed catalog inputs can become historical edges. The browser resolves membership under the manifest-advertised generation, checks type and page consistency, validates HTTPS source links, bounds decoded reads and uses the publication lifetime for cancellation. Production workflow definitions, deployment settings and canonical storage were outside local verification. Same-output publishing uses the existing single-writer release workflow; run local exporters into separate output directories for concurrent checks.

The fresh official NuGet audit reproduced `NU1903` for `Microsoft.Extensions.Validation` 10.0.15 in Web and its tests. The observed World.GOV public host is static. Microsoft lists 10.0.16 as the fixed package and runtime patch. Coordinate servicing and reverify the selected stack through the separate dependency-maintenance workflow before release. [Microsoft advisory](https://github.com/advisories/GHSA-rqwp-67g9-2w53) · [Dependency maintenance](../dependency-maintenance.md)

The German proposals await editorial admission. Existing coverage is selective and continuing editorial work can add reviewed relationships through the versioned schema. Revision 5.3 planning is documented separately. [Revision 5.3 handoff](revision-5.3-handoff.md)
