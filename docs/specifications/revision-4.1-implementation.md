# Revision 4.1 implementation tracker

The [revision 4.0 master specification](revision-4.0.md) covers the full roadmap. This increment covers Phase 0 and Phase 1. Baseline source is `1ec1e9b392aee4b5100ae7ff73d69d1ccbd96b57`. The observed canonical branch is `16c600a736583f8087fae84033d30aae449911bf`.

**Status** · Phase 0 and Phase 1 verified on 2 December 2026.

## Architecture map

| Area | How it works today | Decision for this increment |
|---|---|---|
| Authored history | Country manifests list incident files and standards. Sources, precise or uncertain dates, relations and translations use existing v1 JSON contracts. Denmark.NET embeds reviewed country data at build time. Germany exercises the data-only path. | Reuse the schemas and loader. Put synthetic catalogs under ignored artifacts. Represent future periods and transitions with fixture-only data. |
| Core, tooling and CLI | Core contains shared contracts. `ContentCatalog` reads manifests and files, `ContentSchema` applies JSON Schema, and `ContentValidator` checks the resulting reference graph. `WorldGovCommand` already accepts `--root`. | Add explicit CLI commands for development and benchmark work. Keep ordinary validation and export on the full authored catalog. Derive lookup tables from the loaded records. |
| Fictional operations | `GovernmentCatalog` validates agencies, patterns and routes. `GovernmentScheduler` dispatches bounded UTC work through `GovernmentEngine` and `OperationRegistry`. `InstitutionalOperations`, `IntelligenceReview` and `LegislativeReview` supply existing handlers. `GovernmentCommunity` tracks recognized countries and forks. | Exercise those contracts with a marked synthetic scenario. The existing engine and scheduler are the starting point for Phase 2. |
| Persistence and publication | `GovernmentStateStore` validates state v1. `GovernmentArchive` reads and writes checksummed v2 partitions. `GovernmentProjection` filters public data, then `StaticSiteExporter` writes the existing Blazor datasets. | Verify a pinned archive with a local read-only command. Reuse the public projection for isolated benchmarks. Preserve production versions, identifiers, schedules and receipts. |
| Website and locale | The static Blazor portal uses data partitions for government registries and country files for history. English source keys and Danish translations are validated separately from incident content. The browser currently loads all historical partitions on startup. | Measure the existing delivery behavior. Reuse established responsive tests where applicable. A route-specific loading redesign belongs with later scalability work. |
| Workflows and verification | Existing Actions run CI and full content validation, publish Pages and gate canonical writes separately. Unit and browser tests cover the existing download and publication contracts. | Keep CI validating the authored catalog. Make large benchmarks opt-in. |

Discovery also covered the README, contributor and governance guides, changelog, GDD, ADRs, stabilization and institutional reports, and government operations guide. No existing root or directory `AGENTS.md` applied. No additional content database, country extension loader, government engine, event bus or state store is needed.

## Progress

- [x] Save the complete master specification and establish the source baseline.
- [x] Map reusable contracts, entry points and production constraints.
- [x] Add targeted AI-development guidance and document the development profiles.
- [x] Generate representative and scale fixtures and verify isolation.
- [x] Derive country, incident, source, standard, membership and relationship lookups. Verify focused validation and compare complete exports.
- [x] Run all four required scale profiles in the CLI and browser. Verify complete production content, canonical compatibility and regressions on Windows and Debian.

## Continuation point

Revision 4.2 is verified. The [Phase 2 implementation report](revision-4.2-implementation.md) lists the checks and the handoff to Historical Time Travel at section 9.2 of the master specification. The entries below record the verified Phase 0 and Phase 1 baseline.

## What changed

The [development guide](../development.md) documents five ways to work with the catalog. The minimal generator writes ten incidents across two clearly marked synthetic countries. One has a compile-time test module and the other is data-only. The fixture has shared incidents, ancient and modern dates, an uncertain date, a date range, sources, standards, optional translations and cross-country references. Its period and transition sidecar links to existing incident fields for future contract work. The sandboxed intelligence example uses the existing operations and produces an actual bounded exchange between synthetic desks.

`ContentCatalog` derives country, incident, source, standard, membership, source-to-incident and incoming relationship lookups from the loaded records. Its indexes share records with the loader and have no authored copies to maintain. Region and locale coverage are already represented by incident fields and locale catalogs. Additional indexes for browsing by geography or government period can follow concrete readers in later phases. The fixture period sidecar has its own consistency checks. It is generated development data with no production schema.

Focused validation still loads the full reference graph. It validates schemas, global identifiers and the selected country’s incident semantics. Complete validation remains the CI and pre-release check. The exporter reuses the loaded catalog and groups diagnostics by country instead of rescanning all diagnostics for each country. The normal exporter refuses marked fixture roots, and content validation rejects reserved synthetic slugs and tags placed in an authored catalog.

The seven production agencies, forty administrative patterns, historical records, country modules, locales, public data contracts and archive schemas retain their existing formats. The one fixture pattern is local. Phase 1 adds no Government Runtime, historical projection, map, federation protocol, analyzer, package or production locale. It uses the existing toolchain and does not add a hosted service, dependency or workflow. Production writes, publication and deployment still need separate authorization.

## Scale measurements

Seed 45, Windows x64 build 26100, .NET runtime 10.0.14 and SDK 10.0.403. The host exposes an AMD Ryzen 5 5600H and 12 logical processors. Each profile ran in a fresh CLI process, then repeated in the same process. The first pass includes JIT overhead. The operating system's filesystem cache was uncontrolled. Times are milliseconds, shown as first / warm. Artifact and memory figures use decimal MB. Command reports are under the ignored `.artifacts/revision-4.1-final-benchmarks/` folder.

| Profile | Countries | Incidents | Load ms | Schema ms | Index ms | Semantic ms | Export ms | Static data MB | Peak process MB |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Minimal | 2 | 10 | 477 / 66 | 101 / 39 | 14.3 / 0.2 | 28.3 / 0.4 | 226 / 49 | 0.074 | 63.7 |
| Small | 10 | 100 | 877 / 375 | 259 / 174 | 13.2 / 0.7 | 31.3 / 1.5 | 280 / 84 | 0.404 | 70.1 |
| Medium | 50 | 1,000 | 3,596 / 1,393 | 1,097 / 351 | 20.8 / 3.8 | 46.8 / 9.6 | 536 / 299 | 3.656 | 96.3 |
| Large | 200 | 10,000 | 10,823 / 7,658 | 2,671 / 1,722 | 55.8 / 30.8 | 102.1 / 60.1 | 1,358 / 1,195 | 35.895 | 199.1 |

| Warm pass | Resolved links | Reference resolution ms | Timelines ms | Country lookup ms | Category / date scan ms | Fixture archive load ms | Registry partition ms |
|---|---:|---:|---:|---:|---:|---:|---:|
| Minimal | 32 | 0.025 | 0.096 | 0.002 | 0.002 / 0.001 | 91.8 | 1.11 |
| Small | 320 | 0.196 | 0.504 | 0.006 | 0.013 / 0.008 | 75.3 | 3.95 |
| Medium | 3,200 | 1.227 | 1.865 | 0.017 | 0.049 / 0.051 | 63.4 | 1.04 |
| Large | 32,000 | 8.361 | 23.906 | 0.108 | 1.327 / 1.229 | 47.9 | 1.02 |

The loader dominates the large profile. The measured schema stage is only part of that cost. Per-file reads, parsing, materializing records and path checks are all included in load time. The export reuses the resolved graph. The generated benchmark measures one small government case and one case partition, so its government timings should not be extrapolated to a growing canonical archive. The optional 50,000-incident profile and larger government archives are left for explicit later benchmarking.

### Browser measurements

Headless Edge on the same Windows runner, fresh browser profile per catalog, loopback and touch emulation at 390 × 844 CSS px. Landing time includes starting WebAssembly and rendering the historical list. Navigation and filters run after startup. JSON sizes are decoded response bodies. This test does not model a slow or compressed production connection.

| Profile | Landing data requests | Landing JSON MB | Landing ms | Directory ms | Country page ms | ID filter ms | Year filter ms |
|---|---:|---:|---:|---:|---:|---:|---:|
| Minimal | 12 | 0.039 | 2,175 | 83 | 60 | 21 | 15 |
| Small | 36 | 0.368 | 2,084 | 52 | 51 | 32 | 25 |
| Medium | 156 | 3.617 | 3,004 | 121 | 53 | 38 | 21 |
| Large | 606 | 35.844 | 8,438 | 1,541 | 144 | 147 | 57 |

The large catalog gives the landing page more data than it needs. It currently fetches incidents, virtual timelines and diagnostics for every country before displaying five incident links. The country directory also renders all 200 cards. These are measured bottlenecks for route-specific loading and pagination in the later scalability phase. No browser scalability redesign, historical projection or geographic navigation was started here.

The ordinary static build published locally. Its existing regression harness passed 37 route samples in both English and Danish at 14 viewport sizes, along with keyboard, navigation, filtering and failure-state checks. The browser results use Chromium emulation. Physical devices and other engines were outside this pass.

## Production and compatibility

The public Pages manifest reported revision 13, 25 cases and 67 reports on 2 December 2026. A local copy of the exact canonical commit restored all 25 public references, 67 decisions and two publication receipts. The country baseline contains Denmark and Germany. The fork baseline is established with zero observed forks, and the queue was empty. The snapshot referenced four parts totaling 29,100 encoded bytes, with a largest part of 8,660 bytes. The local read-only command loaded and validated it in 423 ms on Windows. The canonical publication verifier accepted the public projection. With `SOURCE_DATE_EPOCH` fixed, all 184 files in that projection matched the pre-change export byte for byte. [Pages manifest](https://razorsixfive.github.io/World.GOV/data/government/manifest.json) · [Pinned canonical index](https://github.com/Razorsixfive/World.GOV/blob/16c600a736583f8087fae84033d30aae449911bf/state.json)

Complete validation accepted the two authored countries, 21 incidents, 44 sources and associated government configuration. The same-seed minimal inputs matched byte for byte between Windows and Debian across 35 files. Its synthetic public export also matched byte for byte across 30 files. The archive and Pages checks were read-only. Focused main-branch Actions metadata requests timed out during this check.

The final Windows and Debian Release builds had zero warnings and zero errors. All 140 regression tests passed on each platform. Five new tests cover explicit fixture selection, the executable module and intelligence exchange, fixture isolation, deterministic input and output, large-catalog references and focused validation of shared references. The 135 existing tests passed as part of the same suite.

Suggested commit message · `feat(tooling): add deterministic content fixtures and scale benchmarks`
