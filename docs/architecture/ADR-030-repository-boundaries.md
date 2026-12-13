# ADR 030 · Content and research boundaries

Proposed on 13 December 2026 for [Revision 6.1](../specifications/revision-6.1-implementation.md). This decision guides later authorized work. The current loader still uses one tree. Extend [ADR 013](ADR-013-revision-5-data-authority.md), [draft isolation](ADR-009-isolated-mcp-draft-staging.md) and [API v1](ADR-028-static-history-api.md).

## Decision and dependency direction

World.GOV builds, tests and runs offline with cached dependencies and reviewed examples. It has no project or installation dependency on either sibling. Content validates against a pinned engine contract. Experiments may consume a pinned engine, resolved inputs and versioned simulation interfaces. Neither upstream repository executes downstream code. A release assembler can select reviewed data by immutable revision and digest. Production never resolves sibling heads, user overrides or unreviewed output. The browser only consumes static projections from one verified build.

| Data or executable | Authority today | Proposed owner and review |
|---|---|---|
| Core, Tooling, schemas, CLI, SDK, MCP, Web, analyzer, workflows and reference code | World.GOV | Engine maintainers retain all code, tests, templates, UI catalogs and fallback logic. Retain Denmark.NET and complete reviewed DK and data-only DE examples initially. |
| Country JSON, sources, periods, relationships, postmortems, descriptive standards and translated incidents | World.GOV countries and locale files | Content editors may own separately versioned data after reconciliation. Markdown standards describe incidents. Preserve country-qualified keys. Partition mixed locale files by responsibility before any transfer. |
| Library, satire and developer interpretations | Engine tree with distinct claim types | Content may supply reviewed descriptive entries. Preserve source title, uncertainty, IDs and explicit links. Diagnostics and fictional interpretations cannot supply evidence. Pending German proposals stay in contributor docs. |
| Geography, register, agencies, patterns, constitution and scenarios | Engine tree | Keep trusted mappings, geometry validation, government inputs and any rule affecting execution in World.GOV. Separate descriptive text only after tracing consumers. |
| Events, receipts, deduplication, objects and snapshots | Dedicated government-state branch | Authorized engine automation alone advances canonical state. The release consumes a verified pin read-only. |
| Drafts, personal sessions and previews | Local user | Keep isolated and disposable. Submission requires an explicit reviewed copy. |
| Models, traces, experiment definitions and adapters | No laboratory lifecycle established | Experiments owns optional research. Only reviewed bounded summaries may cross a future publication gate. No model or executable in the static data path. |

## Trust boundaries

| Crossing | Check before admission | Failure behavior |
|---|---|---|
| Local root or archive → loader | Explicit selection, canonical paths, bounded regular files, deny traversal, links, junctions, reparse points, aliases and case collisions. Resolve schemas from trusted engine only. | Reject ambiguous or incomplete inputs before indexing. Never fall back silently on an explicit invalid selection. |
| Editorial data → catalog | Schema then semantic and cross-reference validation, unique IDs, reviewed licenses, provenance and separate historical approval. | Report both origins on collisions. No last-writer wins, package installation, code execution or changes to workflow authority. |
| Untrusted PR or draft → review | Read-only checks without secrets, bounded output and escaped rendering. Protect every source, content, experiment, publication, state and cache root from staging overlap in either direction. Recheck hashes and paths at use. | Reject stale bases and unsafe destinations. No automatic application, rewards or publication. |
| Simulation → canonical runtime | Only existing authorized scheduler and verified archive protocol may persist. Keep UTC keys and idempotent retries. | Discard preview state. Stop on missing objects or stale tip. Never replay a demo into production. |
| Build → browser or SDK | Verify manifests, compatible schema, publication identity, page hashes and limits. Bind to a trusted release separately. | Reject mixed snapshots. Preserve legacy optional-feature absence. A matching digest alone cannot authenticate a publisher. |
| Research → engine | Explicit versioned data, deterministic seed and replay metadata, independent moderation. | Reject incompatible results. No credentials, writable production mount or runtime callback. |

## Composition and rollback

Retain current discovery and single-root behavior by default. Evaluate an explicit local content root alongside the engine root at the existing ContentCatalog loading boundary. Resolve relative paths against a documented base once. Record logical origin, version and exact byte hashes separately from public IDs. Never embed workstation paths. Use a disposable validated input view if needed to preserve existing readers. Reuse ContentValidator, graph, compiler, GovernmentCatalog and StaticSiteExporter over one selection. The SDK reads the resulting API. An independent pack parser or a second historical catalog would split admission rules.

Require deterministic ordering and explicit selection of one owner per reference country. Reject simultaneous overlapping inputs even if bytes match. Compare authored bytes separately from normalized semantic output across operating systems. Preserve existing routes, schemas, locale slots, archive readers, receipt references and optional dataset behavior. Revert by deselecting the external source and rebuilding from retained originals with the same trusted state pin. Keep prior releases until comparison and recovery pass.

## Resource policy for future experiments

These are proposed stop-and-review thresholds for isolated trials. Existing stricter limits always apply. Measure before raising a threshold. No new enforcement ships in 6.1.

| Area | Initial trial budget |
|---|---|
| External input | One data-only root, one pack, zero transitive dependencies, 16 MiB expanded, 1 MiB per file, 1,000 files, 10,000 filesystem operations, depth 32 JSON, 1,000 records. One materialization, 64 MiB total scratch and cache. |
| Delivery | Review above 500 raw files or 3 MiB raw data for the current two-country profile, 25 MiB assembled site, 256 KiB per search or timeline index, 512 MiB renderer working set or 1 MiB new local storage. Retain 32-edge directional pages. Limit trial traversal to two hops and 24 nodes. |
| Contributions | One concurrent review, 16 records and 48 KiB per batch, 45 seconds. Reconcile every credit by immutable event ID. Review at 10,000 ledger entries or 10 MiB. Never evict authoritative history to meet a budget. |
| Optional research | One offline worker, two CPU cores, 2 GiB RAM, zero GPU, 10 minutes, 10 episodes of 1,000 steps, 64 KiB per IPC message, 10 MiB traces and 100 MiB checkpoints per run. Cap retained scratch at 1 GiB and seven days. |

On cancellation or excess, stop intake, terminate the isolated worker after a five-second grace period, reject partial results and clean only run-owned temporary files. Preserve diagnostics, trusted inputs and prior outputs. Scale profiles require separate measurements and explicit budgets.
