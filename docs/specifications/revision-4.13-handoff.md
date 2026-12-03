# Revision 4.13 Controlled Content Expansion handoff

**Status** · Prepared for Phase 9. Start from [AGENTS.md](../../AGENTS.md), the [implementation tracker](implementation-tracker.md), the [Revision 4.12 report](revision-4.12-implementation.md) and the [Phase 9 specification](revision-4.3.md#phase-9--controlled-content-expansion).

## Exact continuation point

In the authorized Phase 9 session, record the source and worktree inventory. Choose one small, source-backed contribution batch from the existing community opportunities or the Denmark and Germany catalogs. Begin by inspecting the applicable country manifest, its source registry, any overlapping incident IDs or shared events, and the supporting passages. Record the proposed topic and its evidence status, including what the sources leave uncertain. If the evidence is insufficient, select a better-supported scope or defer the entry.

## Architecture and implementation order

1. Use the [country guide](../contributing/country-module.md) and [editorial policy](../editorial-policy.md). Use one incident as the minimum useful batch. Add a typed link to an existing incident, a period reference or a reviewed Danish translation when the contribution supports it. A community country proposal remains an issue until its first reviewed records are ready.
2. Use the version 1 country, incident and source records. Preserve existing identifiers, original source titles, date precision and uncertainty. Keep factual prose and fictional memos in their own fields. Use Germany as the data-only example and Denmark.NET as the reviewed executable reference. A data-only contribution needs no executable module or new runtime capability.
3. Start with manual authoring or the optional [local MCP workflow](../mcp.md). For MCP, rehearse discovery and preview with seed 4202 before using isolated staging for an authored draft. Review source passages and every staged addition or replacement. Apply approved files through the normal contributor workflow.
4. Run scoped validation while editing, then Release restore, build, tests and complete authored validation. Export to ignored local storage using a fixed `SOURCE_DATE_EPOCH`. Verify country, incident, source and timeline links in English and Danish, including English fallback when a translation is absent. Exercise historical projection or geographic navigation if the batch changes their inputs.
5. Compare the candidate publication with the Phase 8 baseline. Expected changes include counts, affected route indexes, relevant country partitions and the publication ID. Check that unrelated government projections and public case references survive a fresh read-only pin rehearsal. Re-observe the canonical ref before selecting the pins, and use the same fixed time when comparing projections.

## Acceptance and release boundary

- The batch demonstrates a meaningful, human-reviewed historical contribution and passes ordinary repository validation with the existing architecture and editorial process.
- The report identifies the changed records, source support, open uncertainties, browser evidence and review decision. Any staged draft and synthetic fixture stay in isolated local storage.
- Preserve existing production safeguards, archive contracts, schedule keys, approvals and receipts. Large-scale authored expansion and all external publication actions retain their separate authorization requirements.
