# Revision 4.7 handoff

**Status** · Implemented and verified. This is the original scope for Phase 3E, controlled MCP content drafting. [Implementation report](revision-4.7-implementation.md) · [Phase 3E requirements](revision-4.3.md#phase-3e--mcp-content-drafting)

## Exact continuation point

Read [AGENTS.md](../../AGENTS.md), the [implementation tracker](implementation-tracker.md), the [Revision 4.6 report](revision-4.6-implementation.md) and [the MCP ADR](../architecture/ADR-008-local-read-only-mcp.md). Start with an ADR for draft authority and storage. Use a disposable seed 4202 fixture and a separate temporary staging directory. The first implementation check should launch both server modes, prove the default server exposes only the existing read tools and prove a locally opted-in process can stage and preview one fixture incident without changing any authored or canonical file.

## Architectural starting points

| Area | Work for Phase 3E |
|---|---|
| Capability | Keep Revision 4.6’s local read-only default. Design an explicit launch-time opt-in and dedicated staging root controlled by the local operator. Check authority at dispatch and in storage operations. Client metadata and tool arguments grant no access. Keep the existing discovery and production validation entry points available in both modes. |
| Storage and lifecycle | Define stable draft IDs, an explicit lifecycle, provenance and edit versions. Isolate draft paths from the authored checkout, Git metadata, deployed outputs and canonical state. Design atomic updates, optimistic conflict checks, bounded cleanup, recovery after interruption and a clear discard operation. Apply containment checks to the configured path and resolved file paths. |
| Validation | Extract the smallest shared validation input seam around `ContentSchema`, `ContentValidator` and the indexed catalog. Evaluate a bounded draft batch against a consistent base and evaluate its cross-record references. Keep the authored catalog read snapshot separate from the staged records. Recheck the base before generating a review result. |
| Duplicates and references | Reuse existing ID, period overlap and reference checks. Resolve links within the authored catalog and the same draft batch. Start with deterministic matching for exact IDs, shared events, source URLs and clearly defined candidates. Report potential duplicates as findings for review. |
| Preview | Describe additions, updates, changes in references and unresolved evidence in a bounded structured preview. Preserve historical uncertainty, source titles, identifiers and English Developer fallback. Prepare a maintainer-reviewable summary suitable for the existing contribution route. |
| Safety | Bound record count, input bytes, output bytes, runtime, disk use and concurrency. Keep drafts visibly unreviewed. Historical verification and approval remain explicit human steps. Preserve release gates, state and schedule contracts, receipts, budgets, deployment and contributor workflows. |

## Implementation and verification order

1. Establish the launch-time capability, staging containment and isolated storage contract. Test default read-only behavior, an absent staging flag, oversized inputs, traversal, redirects through links or reparse points and authorization at every mutation boundary.
2. Implement a minimal staged create/read/update/discard lifecycle for a seed 4202 incident. Test duplicate IDs, stale versions, process restart, interrupted writes, simultaneous updates and preservation of reviewed files.
3. Extend the shared validation seam to a small batch with an incident, its source and a translation or standard. Exercise valid and invalid cross-draft links, references into the authored graph, exact duplicate IDs, potential overlap and a changed base. Verify stable diagnostics and distinguish editorial checks from source verification.
4. Add a dry-run preview and maintainer review documentation. Exercise the wire lifecycle without an LLM on Windows and Linux. Measure typical and maximum batch sizes, verification latency and memory. Re-run the normal Release checks and prove that the authored checkout, Git refs, pinned archives and Pages projection retain their behavior.

Phase 3E stops at isolated drafts and review preparation. Live publication, autonomous submission, canonical state writes, remote MCP, source retrieval, federation, geographic navigation and analyzer packaging retain their existing scope and authorization boundaries.
