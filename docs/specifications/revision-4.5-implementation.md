# Revision 4.5 implementation report

**Increment** · Phase 3C, Historical Delivery Scalability, on 2 December 2026. [Revision 4.3 §7](revision-4.3.md#7-historical-delivery-scalability) · [Revision 4.5 scope and acceptance](revision-4.5-handoff.md)

**Source baseline** · `da8ceee86a8d5d148513e97fb67c5110d7f9ff69`. [Revision 4.4 report](revision-4.4-implementation.md)

**Status** · Implemented and locally verified on Windows and Debian.

## Implementation

- The overview reads the version 1 manifest, locale catalog and a summary with five recent incidents. Country metadata, incident search, the timeline, source excerpts and diagnostics have compact derived datasets. Country and incident routes fetch the relevant country partitions. The historical-state route reads the selected country's incidents, evidence and advertised historical sidecar. [Publication ADR](../architecture/ADR-007-route-specific-static-publication.md)
- The country directory, country incident lists, historical-state incident lists and timeline show up to 24 rows or event groups per page. The incident explorer keeps eight results per page. Full-catalog search still matches IDs, English and localized titles and factual summaries. The timeline keeps its stable order, shared events and country perspectives. Developer simulation output stays in English.
- The manifest adds an optional publication ID and incident locale list. A session checks the manifest on navigation, coalesces concurrent dataset loads and reuses up to 32 successful results for that publication. Navigation cancellation and failed reads release their requests. Switching publication invalidates cached data even with the same timestamp. The portal uses optional dataset fallbacks with older manifests and displays an actionable error for failed advertised data.
- The exporter derives the indexes from the validated `ContentCatalog`. It retains the existing JSON Schema files, legacy publication datasets and full authored validation at the export entry point. The catalog benchmark times per-file reads, parsing, schema evaluation and deserialization separately. The Core projection and CLI remain the same for date precision, uncertainty, source references and comparison. Historical texts and identifiers are preserved.

## Measurements

The small (10 countries, 100 incidents) and large (200 countries, 10,000 incidents) runs used the same seed 4202 inputs before and after. The test host ran Windows x64 build 26100, .NET SDK 10.0.404, runtime 10.0.15, Node.js 22.18.0 and headless Edge 158.0.4370.45 on a Ryzen 5 5600H with 12 logical processors. Standard runs used a desktop viewport of 1440 × 900. Constrained runs used 390 × 844, 60 ms latency, 15 Mbps down, 5 Mbps up and 2× CPU slowdown.

The harness served uncompressed loopback assets. Transferred bytes include response metadata. Cold starts use a fresh browser profile. Warm navigations reload the app in the same profile with cacheable versioned requests and an uncached manifest. Startup is the time until the first manifest request. Route and filter timings include browser work and polling. The working set is the highest peak among renderer processes during the tested route sequence. Tooling timings are first and warm passes in one CLI process. OS filesystem caches were uncontrolled.

### Browser overview

| Profile | Data responses | Decoded bytes | Cold transferred bytes | Warm transferred bytes |
|---|---:|---:|---:|---:|
| Small | 36 → 3 | 367,938 → 2,318 | 378,738 → 3,218 | 771 → 1,071 |
| Large | 606 → 3 | 35,844,557 → 4,536 | 36,026,357 → 5,436 | 2,861 → 3,161 |

Both versions used one network fetch for warm overview data. Revision 4.5 fetched the manifest and read two cached datasets. The earlier overview still decoded all 36 or 606 cached responses. Revision 4.5's larger manifest carries the version and locale metadata. Its size also reflects the country IDs and advertised paths.

| Profile | Startup cold / warm, ms | Meaningful content cold / warm, ms | Renderer peak, MB |
|---|---:|---:|---:|
| Small desktop | 899 / 513 → 897 / 411 | 2,050 / 1,340 → 1,392 / 883 | 232 → 237 |
| Small constrained | 6,429 / 816 → 6,919 / 1,250 | 8,081 / 2,077 → 8,228 / 2,435 | 230 → 213 |
| Large desktop | 661 / 314 → 748 / 524 | 6,213 / 5,002 → 1,588 / 1,045 | 984 → 248 |
| Large constrained | 6,260 / 738 → 6,942 / 925 | 40,693 / 11,742 → 8,020 / 1,715 | 964 → 250 |

The large catalog required 4.5 KB of decoded overview data and reached meaningful content about five times faster on the constrained run. The small constrained run was slower on the final sample. Its extra time occurred before the first manifest request, during browser and WebAssembly startup. The table shows single-run observations on the benchmark host.

### Browser route and filter latency

After the warm overview reload, the harness visited the directory, country detail, incident detail, historical state, incident explorer and timeline. Times are milliseconds. Small and large historical-state fixture measurements use the existing unknown-arrangement projection. The authored browser suite also exercised actual sidecars.

| Profile | Directory | Country | Incident | Historical state | Explorer | Timeline | ID filter | Year filter |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Small desktop | 71 → 171 | 48 → 268 | 43 → 157 | 80 → 76 | 35 → 165 | 89 → 155 | 20 → 12 | 23 → 11 |
| Small constrained | 98 → 326 | 80 → 603 | 68 → 402 | 124 → 265 | 61 → 362 | 194 → 483 | 31 → 30 | 37 → 25 |
| Large desktop | 627 → 173 | 96 → 276 | 42 → 191 | 71 → 109 | 52 → 1,447 | 20,036 → 1,127 | 101 → 46 | 49 → 11 |
| Large constrained | 1,720 → 448 | 161 → 545 | 91 → 426 | 162 → 222 | 129 → 6,179 | 50,370 → 4,825 | 236 → 86 | 97 → 20 |

The initial explorer visit now pays for its search index, and detail routes pay for their first country and evidence requests. The earlier portal paid much of that cost at startup. Pagination and the compact index cut large timeline rendering time. Once the explorer loaded, ID and year filtering improved in all four samples.

### Tooling and artifact size

| Profile | First / warm load, ms | First / warm export, ms | Exported bytes | Warm tooling peak, MB |
|---|---:|---:|---:|---:|
| Small | 321 / 133 → 330 / 140 | 123 / 48 → 213 / 71 | 404,000 → 504,826 | 71.0 → 70.9 |
| Large | 7,036 / 5,928 → 6,488 / 5,159 | 1,104 / 778 → 1,189 / 1,019 | 35,894,869 → 44,424,447 | 220.8 → 237.3 |

The large warm load spent 2,875 ms reading country, incident and source JSON, 1,171 ms on schema evaluation, 70 ms parsing and 158 ms deserializing. The loader already evaluates the schema and deserializes against one parsed document. At these sizes the dominant cost is reading individual files. Revision 4.5 retains the existing complete validation and path checks.

The large country index is 54,214 bytes. The earlier country dataset, which includes authored input paths, is 468,015 bytes. The compact incident and timeline indexes are 3.28 MB and 2.62 MB respectively. Country evidence excerpts total about 2.34 MB across the catalog, and the build diagnostic summaries add 233 KB. This space is added to the retained version 1 files. A country or incident visitor receives the partitions needed by that route. Cross-country filters load their whole compact index on first use, then reuse it in the current publication.

## Verification

| Check | Result |
|---|---|
| Windows Release and publication | Restore and build passed with zero warnings and errors. All 168 tests and authored validation passed. The development server smoke and the canonical and institutional Pages builds passed. The artifacts used the `/World.GOV/` base, identical `index.html` and `404.html`, and the WebAssembly framework output. The publication verifier accepted the full canonical and demonstration projections. |
| Debian Release and publication | Restore, build, all 168 tests and authored validation passed under WSL. The build had zero warnings and errors. The development server smoke and canonical Pages artifact passed the base path, fallback-file and framework checks. The complete publication verifier accepted revision 20. |
| Regression coverage | Four targeted request tests cover concurrent reads, cancellation with another waiter, abandonment and retry, malformed or failed data, and cache invalidation with a fixed timestamp. Existing tests cover localized content, historical order, shared events, source links, release approval and government behavior. |
| Authored content and fixtures | Authored validation accepted 2 countries, 21 incidents and 46 sources. Seed 4202 minimal, small and large fixture validation passed. SHA-256 comparison matched all 41 minimal inputs and all 40 minimal exported files between Windows and Debian. |
| Historical CLI | Six authored and synthetic probes matched Revision 4.4 output byte for byte. They include an exact transition, a BCE unknown, a comparison, virtual checkout and the original `--year` query. The read-only CLI comparison preserved the working tree and Git refs. |
| Browser | Edge passed 42 route samples at 14 viewport sizes in each of English and Danish. Additional checks exercised direct Pages paths, date and source links, keyboard controls, filter and pager behavior, Developer output, refresh and browser history, failed dataset recovery and in-session publication invalidation. It read actual Revision 4.4 and pre-sidecar Revision 4.3 exports. |
| Requests by route | Edge observed three overview datasets. A direct country detail read the compact country index and its own incident partition with the manifest and locales. Historical state read the expected six datasets including only Denmark's sidecar and evidence. The test also covers restoring a saved locale while a historical load is in progress. |

Headless Edge used desktop emulation for mobile viewports. Physical-device and non-Chromium coverage were unavailable. Verification exercised the local Pages artifacts and the installed .NET 10 WebAssembly runtime without the optional native workload.

## Production compatibility

The public `government-state` ref observed during the work was `cbc615fef837969012c798f4f61dde2b173bc6dd`. The current pinned copy (revision 20) and earlier `8506cb128890d617297cae25170b7770b11e5f1f` copy (revision 19) passed archive validation and the full public projection verifier. Each held 38 cases and public references, 85 reports and decisions, four receipts and four pending events. All 29 files in each archive copy kept their SHA-256 hashes.

Each fixed-time export grew from 241 to 248 files. The new `catalog/` files supplement the original datasets. Of the 241 existing files, 239 match Revision 4.4 byte for byte. The manifest advertises the new data and the locale catalog adds retry and pagination labels. The existing government projection, receipts, historical sidecars and full source index are covered by that comparison. Prior Pages artifacts provide a rollback path.

Verification used local executables, isolated fixtures and read-only public archive copies. The existing publication controls cover UTC schedule keys, deduplication, operation limits, state and archive contracts, budgets, activation and permissions. Infrastructure impact is confined to the derived files in the existing static Pages artifact.

## Documentation and follow-on work

The README, changelog, contributor and development guides document route-specific loading and the benchmark. The publication ADR covers the new contracts, cache and compatibility semantics. The [tracker](implementation-tracker.md) links the [Revision 4.6 handoff](revision-4.6-handoff.md).

Dependency versions follow Revision 4.4. The proposed DevServer 11.0.0 update in PR #23 still depends on an aligned .NET 11 SDK, target-framework, WebAssembly and launcher migration with CI coverage. [Dependency maintenance](../dependency-maintenance.md)

Phase 3D begins with a protocol and SDK decision for the local read-only MCP adapter, followed by a seed 4202 process-level initialization and bounded country discovery test. The adapter and its tools, staging and drafting, geographic navigation, federation and the Roslyn analyzer remain deferred. [Revision 4.6 continuation point](revision-4.6-handoff.md#continuation-point)

Maintainer authorization is required for commit, push, merge, publishing, live workflows or canonical state writes.

**Suggested commit** · `perf(portal): load historical catalog data by route`
