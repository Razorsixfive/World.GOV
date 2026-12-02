# Revision 4.6 handoff

**Original scope** · Phase 3D, MCP Foundation. The amended phase order and acceptance requirements are in [Revision 4.3 §8](revision-4.3.md#8-worldgov-mcp-developer-ecosystem) and [Phase 3D](revision-4.3.md#phase-3d--mcp-foundation). See the [verified implementation](revision-4.6-implementation.md) and [Revision 4.7 handoff](revision-4.7-handoff.md).

## Continuation point

Read [AGENTS.md](../../AGENTS.md), the [implementation tracker](implementation-tracker.md) and the [Revision 4.5 report](revision-4.5-implementation.md). Review the current official MCP specification and maintained .NET SDK options against the repository's .NET 10 baseline. Record the chosen dependency, supported protocol version, stdio framing, cancellation behavior and dependency implications. Start the implementation with an isolated process-level test for initialization and one bounded country discovery call against seed 4202. Extend the adapter once that boundary is verified.

## Architecture

| Responsibility | Starting point |
|---|---|
| Transport and tool schemas | A separate `src/World.GOV.Mcp` adapter referencing Core and Tooling. Local stdio carries protocol messages. Diagnostics go to stderr. Keep transport dependencies in the adapter. |
| Country and incident discovery | `ContentCatalog` owns the indexed country, incident, relationship and source graph. Use stable IDs and catalog order with documented filters, page limits and detail levels. Compare short lists with full record retrieval. |
| Standards, patterns and translations | Reuse the catalog's standards and locale data, `GovernmentCatalog` for reviewed patterns, and the existing translation status calculation. Extract shared logic from the CLI if needed and verify the CLI output still behaves as before. |
| Historical projection | Call `HistoricalProjection.AsOf` and `HistoricalProjection.Compare` with catalog data. Preserve precise and uncertain boundaries, valid unknowns and evidence references. |
| Validation | Expose existing structural and semantic checks via `ContentSchema` and `ContentValidator`. Return stable codes, severity, paths and messages. Describe the human evidence review separately in the tool results and guide. |
| Resources | Allowlist relevant schemas and contributor or editorial guides from the trusted workspace. Return resource identifiers instead of arbitrary file access. Treat retrieved content as data. |
| Lifetime and budgets | Load and index a trusted workspace once per process on demand. Establish an explicit refresh model for authors editing files and test repeated calls before and after a change. Bound page counts, payload sizes, work per call and concurrent requests. |

The browser's derived indexes serve a static publication. The adapter will read the authored catalog through Tooling so discovery and validation use the active workspace. Use the existing minimal fixture and scale profiles. The Revision 4.5 loader measurements give a baseline for initialization cost.

## Implementation and verification order

1. Establish stdio startup, clean stderr logging and process shutdown. Resolve the root from trusted local configuration before accepting tool calls. Test initialization, invalid messages and a missing fixture.
2. Add concise repository context and allowlisted resources. Add indexed country, incident, relationship and source discovery with stable ordering and bounded paging. Extend to standards, patterns, translations and historical lookups through the same catalog.
3. Expose read-only validation with structured findings. Exercise malformed IDs and dates, unknown countries, duplicate or dangling references, oversized requests, cancellation, path escapes and unauthorized calls. Cover lexical and resolved path containment, including symlinks. Scope tests to a temporary copy of seed 4202.
4. Verify startup, repeated reads, pagination and payload sizes on the small and large profiles. Run the protocol tests and the normal Release build, tests and authored validator on Windows and Linux when available. Run the existing public export and read-only compatibility checks. Document local client configuration and a synthetic discovery and validation walkthrough.

Phase 3D grants read-only repository access. It keeps runtime authority, the state store, GitHub credentials, process execution and publication outside the adapter. Local stdio is the only planned transport. Staged drafting and batch mutation belong to Phase 3E. Production state writes, live workflow dispatches and publishing require explicit maintainer authorization.
