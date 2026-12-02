# Revision 4.7 implementation report

**Increment** · Phase 3E, MCP Content Drafting, on 2 December 2026. [Phase 3E requirements](revision-4.3.md#phase-3e--mcp-content-drafting) · [Revision 4.7 scope](revision-4.7-handoff.md)

**Source baseline** · `da8ceee86a8d5d148513e97fb67c5110d7f9ff69` with the locally verified Revision 4.5 and 4.6 work already in the working tree. [Revision 4.6 report](revision-4.6-implementation.md)

**Status** · Implemented and locally verified on Windows and Debian.

## Implementation

- The local stdio adapter exposes its 16 authored read tools by default. Launching with `--draft-staging` adds 12 draft tools for six record kinds, versioned updates and discard, bounded retrieval, batch validation and dry-run preview. The operator supplies a separate dedicated directory. Each staged payload has a server-generated ID, fixed target and add or replace intent, UTC timestamps and an unreviewed status. [Draft architecture](../architecture/ADR-009-isolated-mcp-draft-staging.md)
- The store checks staging paths on every operation. It serializes cooperating processes with an exclusive file lock. It writes and flushes a temporary file before replacing a version, and recovers abandoned temporary writes on the next mutation. The disk budget is 128 active drafts with up to 8 KiB per record. Review selects up to 16 exact versions and 48 KiB total. Existing frame, response, time and workspace concurrency limits apply.
- A separate in-memory overlay reuses `ContentCatalog`, `ContentSchema`, `ContentValidator`, the shared standard parser and pattern link checks from `GovernmentCatalog`. It validates source, standard, related incident, period, pattern and English translation links in the combined graph. It verifies authored paths and file hashes before returning a result. An optional base revision pins the validation and preview to the same inputs.
- Previews identify manifest additions, changed fields and added or removed references. Findings include exact ID conflicts and deterministic potential matches from shared event IDs, comparable date overlap, source URLs, standard titles, pattern names or aliases, and overlapping periods. English fallback and numbered formatting slots follow the existing locale policy. Drafts preserve submitted evidence fields and remain unreviewed even after successful automated checks. The contributor guide uses seed 4202 to demonstrate the move from a staged incident to maintainer review. [MCP guide](../mcp.md)

## Release and protocol verification

| Check | Result |
|---|---|
| Windows and Debian | Release restore and build succeeded with zero warnings and errors. All 180 tests passed on each platform with SDK 10.0.404. Complete authored validation passed for 2 countries, 21 incidents and 46 sources. |
| MCP discovery and lifecycle | Twelve subprocess tests exercise the supported handshake versions and structured and compatibility responses. They cover default denial even when metadata requests draft access, isolated staging, the seed incident preview, restart, exact versions, two-process update contention, pending-write recovery, discard, authored discovery, rejection of Git metadata paths and redirects, and request limits. |
| Draft review | Tests select all six record kinds in a batch, exercise authored and staged references, missing English and incorrect formatting slots, duplicate IDs and potential matches, structural errors, explicit replacement deltas, and base invalidation after a same-size edit with its timestamp restored. Authored fixture hashes match before and after draft operations. |
| Authored MCP and fixtures | A separate authored subprocess returned DE and DK, allowlisted resources, patterns and Denmark’s exact-date historical state. Authored MCP validation passed. Seed 4202 fixture validation passed at 10, 100 and 10,000 incidents. |
| Dependencies | The MCP dependency graph retained its existing package versions. The NuGet audit against nuget.org reported no known vulnerabilities in the adapter’s direct or transitive packages. |

## Draft scale measurements

The seed 4202 stdio benchmark used Windows x64, an AMD Ryzen 5 5600H, .NET SDK 10.0.404, runtime 10.0.15 and Node.js 22.18.0. Each profile started three fresh subprocesses with isolated staging. The typical batch combined an incident, a source and a standard in 1,346 bytes. The maximum batch used 16 standards and 48 KiB of record JSON. The first review includes loading and verifying the authored inputs. Warm rows report medians across the subprocesses, each measured over five round trips on the small profile and three on the large profile. Filesystem caches and workstation load varied.

| Metric | Small · 10 countries, 100 incidents | Large · 200 countries, 10,000 incidents |
|---|---:|---:|
| Launch and initialization | 394 ms | 347 ms |
| First draft validation | 754 ms | 20.18 s |
| Warm typical validation | 126 ms | 7.00 s |
| Warm maximum batch validation | 155 ms | 6.99 s |
| Warm typical preview | 156 ms | 7.01 s |
| Warm maximum batch preview | 157 ms | 7.10 s |
| Peak child working set | 74.4 MiB | 182.4 MiB |

Validation returned 2,168 and 3,600 wire bytes for the typical and maximum cases respectively. Preview returned 5,726 and 21,924 wire bytes, including JSON-RPC framing, the LF line ending and compatibility text. Payload size was the same on both profiles. Warm reviews reuse the authored graph and compiled schemas. Each review rereads and hashes its authored inputs to detect edits, so catalog size has more effect than batch size in these runs.

The final build with the Git metadata guard repeated both batch sizes on both profiles. In this confirmation under concurrent Release test load, the large profile’s first validation took 30.6 seconds and its warm maximum preview took 11.0 seconds.

## Portal verification

The Windows canonical and institutional Pages builds and the Debian canonical Pages build passed complete public projection checks. Both platforms passed the development-server smoke check. Headless Edge checked 42 routes at 14 sizes in each of English and Danish. Interaction checks covered direct historical URLs, keyboard navigation, filters, pagination, English Developer fallback, retry after failed loads and older publication formats. The landing route requested three datasets. The local builds used the installed WebAssembly tooling. Browser verification used Chromium viewport emulation. Physical devices and other browser engines were outside this run.

## Production compatibility

The read-only remote check observed `cbc615fef837969012c798f4f61dde2b173bc6dd` at revision 20. The pinned revision 20 and revision 19 archive at `8506cb128890d617297cae25170b7770b11e5f1f` both passed archive, restore and complete public projection checks. Both contain 38 cases and public references, 85 reports and decisions, four pending events and four receipts. Each pinned archive retained all 29 file hashes. Each fixed-time export matched all 248 files from Revision 4.6 byte for byte on the corresponding platform.

Six historical CLI probes and the translation status output matched the previously verified executable. The probes cover exact, ancient, year-only and synthetic dates, comparison and read-only virtual checkout. Authored content, locale and schema files, workflow files and Git branch, tracking and tag references retained their hashes during Windows verification.

Drafting uses the existing version 1 authored contracts and a private staging format. The runtime, scheduler, public projection, authored content, admin patterns, locale catalogs, GitHub Actions and archive formats use their existing entry points. The local adapter has no hosted component and adds no map, federation or analyzer package. Source verification, maintainer review and CI remain required for drafted contributions. Production state writes, live workflow dispatches and publishing require explicit authorization.

## Continuation

Revision 4.8 begins with a geography data and delivery decision, then a small seed 4202 fixture and an accessible list. The handoff documents data authority, licensing, historical boundary evidence, route-specific delivery, compatibility and acceptance checks. [Revision 4.8 handoff](revision-4.8-handoff.md)

**Suggested commit** · `feat(mcp): add isolated content draft staging`
