# Revision 4.6 implementation report

**Increment** · Phase 3D, MCP Foundation, on 2 December 2026. [Revision 4.3 requirements](revision-4.3.md#phase-3d--mcp-foundation) · [Revision 4.6 scope](revision-4.6-handoff.md)

**Source baseline** · `da8ceee86a8d5d148513e97fb67c5110d7f9ff69` with the locally verified Revision 4.5 changes already in the working tree. [Revision 4.5 report](revision-4.5-implementation.md)

**Status** · Implemented and locally verified on Windows and Debian.

## Implementation

- The standalone `.NET 10` adapter uses the official `ModelContextProtocol.Core` 2.4.0 package. It serves 16 read-only tools and an allowlist of schema and contributor resources over local stdio. The SDK handles discovery, initialization, framing and cancellation. The adapter bounds application input, response size, work, concurrency and total connection input. [Architecture decision](../architecture/ADR-008-local-read-only-mcp.md)
- Discovery reuses the authored indexes and projects compact metadata, summaries or full records. It covers country membership, incidents, explicit relationships, sources and citing incidents, standards, fictional patterns, and English and Danish translation coverage. Historical reads use the existing Core projection and comparison, including exact transitions, uncertain boundaries, valid unknowns and evidence references.
- Validation uses the shared schema and semantic validators. Findings include stable codes and available record IDs, paths and fields. The response distinguishes automated structure, references, duplicates and editorial checks from human source verification and maintainer approval. Pattern validation covers authored pattern structure and duplicate IDs. Complete government configuration validation remains in the CLI and CI. [Developer guide](../mcp.md)
- The catalog and pattern indexes are held for the life of the subprocess. Restart after editing the workspace to see changes. Guide and schema resources are read as requested. Supported input and resource paths are resolved from an explicit local root, with lexical and link containment checks at the read boundary.

## Scale measurements

Three fresh processes per seed 4202 profile ran on Windows x64 with .NET SDK 10.0.404, runtime 10.0.15 and Node.js 22.18.0. These are medians under the observed workstation load. Initialization includes process creation and the legacy handshake. The first call loads and indexes the catalog. Warm calls are medians of 20 sequential stdio round trips per process. Wire bytes include JSON-RPC, compatibility text and the line ending. Peak working set comes from the child process after the measured calls. OS cache state was uncontrolled.

| Metric | Small · 10 countries, 100 incidents | Large · 200 countries, 10,000 incidents |
|---|---:|---:|
| Process launch through initialization | 542 ms | 462 ms |
| First one-row country discovery, including catalog load | 712 ms | 13,270 ms |
| Warm country context | 0.76 ms | 0.87 ms |
| Warm country-filtered incident search, 10 metadata rows | 1.26 ms | 0.80 ms |
| Warm global incident search, 10 metadata rows | 1.43 ms | 7.90 ms |
| Complete country directory | 1 page, 1.39 ms | 8 pages, 6.51 ms |
| First validation after discovery | 65 ms | 123 ms |
| Peak child working set | 60.8 MiB | 112.3 MiB |

The one-row country response used 485 bytes and warm metadata context used 589 bytes for both profiles. Ten country-filtered incident rows used 7,285 and 7,329 bytes. The entire directory traversal used 2,654 and 50,034 bytes. The large cold catalog initialization ranged from 11.0 to 18.6 seconds. Repeated reads and paging reuse the loaded graph. The global search still filters and orders candidates per request. Batch drafting measurements belong to Phase 3E.

## Verification

| Check | Evidence |
|---|---|
| Windows and Debian Release | Build succeeded with zero warnings and errors on each platform. All 175 tests passed on Windows and Debian with .NET SDK 10.0.404. Authored validation accepted 2 countries, 21 incidents and 46 sources on both platforms. |
| MCP protocol | Seven process-level tests launch an actual .NET child process. They cover modern `server/discover` and legacy `initialize`, read-only tool annotations, allowlisted resources, structured and compatibility text results, pagination, evidence and translation fallback, invalid requests, cancellation, busy response, restart after edits and clean EOF. |
| Validation and containment | Synthetic tests exercise malformed JSON, duplicate identifiers, dangling references, lexical traversal, an absolute escape, resource URI escapes, a Windows junction or Linux symlink, an unregistered write tool, oversized input and results, and a missing workspace. The discovery test compares every fixture file hash before and after the protocol session. |
| Authored discovery | The subprocess listed DE and DK, returned editorial guide resources and patterns, projected Denmark at `1849-06-05` and passed the MCP authored validation. The separate CLI check validates the complete authored repository including the government definitions. |
| Synthetic catalog | The seed 4202 minimal, small and large profiles passed the existing fixture validator at 10, 100 and 10,000 incidents. |
| Browser and static artifact | The canonical and institutional Windows Pages artifacts passed complete projection checks. The browser observed three landing datasets. Headless Edge checked 42 route samples at 14 sizes in each of English and Danish and completed the interaction and historical publication compatibility checks. Debian passed the development-server smoke and canonical Pages artifact verification. |
| Dependency audit | NuGet reported no known vulnerabilities in the current adapter package graph, including transitive packages, against nuget.org. |

Browser verification used Chromium viewport emulation. The local artifacts used the installed WebAssembly tooling. Physical mobile devices and non-Chromium browsers were outside this verification run.

## Production compatibility

The observed canonical ref was `cbc615fef837969012c798f4f61dde2b173bc6dd` at revision 20. Both that pinned archive copy and the revision 19 copy at `8506cb128890d617297cae25170b7770b11e5f1f` passed archive and complete public projection verification. Each contained 38 cases and public references, 85 reports and decisions, four pending events and four receipts. Each archive retained its 29 file hashes.

On Windows and Debian, each fixed-time export matched all 248 files from the corresponding Revision 4.5 build byte for byte. Windows and Debian use different line endings for indented JSON, which also affects the manifest’s publication ID. The cross-platform revision 20 comparison matched every record and file after accounting for those two differences.

Six authored and synthetic historical CLI probes and the translation status output matched the Revision 4.5 executable against the same input. Web publishing remained a local artifact check. The adapter adds no hosted component or workload to the public site. The existing scheduling, deduplication, release gates, activation, budgets, permission and archive contracts remain enforced by the production code and workflows.

## Continuation

Revision 4.7 begins with a draft authority and storage decision, followed by one isolated seed 4202 stage-and-preview check. The handoff lists design decisions, implementation order and acceptance checks for that increment. Authorization remains required for commits, pushes, merges, live workflow dispatches, production writes and publishing. [Revision 4.7 handoff](revision-4.7-handoff.md)

**Suggested commit** · `feat(mcp): add local read-only content discovery`
