# ADR 020 · Local historical research and proposal review

**Accepted for Revision 5.8, 12 December 2026**

## Decision

Keep the seven [research roles](../historical-research.md) as contributor workflows. The local adapter already has a scoped catalog, versioned draft store and human review boundary. A hosted orchestrator, background queue and remote fetcher would add credentials and write authority without helping the operator inspect an individual claim.

Add one read-only tool with a version 1 response and expose three existing schema resources plus the research guide when present. Keep the 4.7 context revision for prior clients and advertise additive content contracts. Discovery reflects one process snapshot. Research uses the same catalog as legacy reads. Never combine that snapshot with staged edits. A load issue count signals incomplete input. Run the existing validator for structural diagnostics. Findings indicate work for a person and confer no approval.

The historical graph supplies typed node identities without traversal. Claims come from incident history, periods, institutions, leadership, transitions, entities, explicit edges and attributed report sections. Legacy links can indicate missing targets but cannot supply relationship evidence. The compiler and Museum already consume these records. Their projections remain unchanged. No fictional response, register, pull request or administrative pattern supplies historical evidence. Library patterns can refer to fictional contrasts by ID.

## Draft admission

Use [ADR 009](ADR-009-isolated-mcp-draft-staging.md) unchanged. Extend the logical record kinds with relationship, postmortem, achievement and constructive-pattern. Derive each item schema from its authored array and retain local definitions. A missing optional schema prevents admission of that kind in older fixtures. A proposal cannot select a filename. Country and record identity determine the sidecar. Library records share a single root. Merge by ID in memory, retaining array positions for replacements and preserving untouched entities and fictional reviews. Additions follow batch order.

Apply file limits to the merged model, then run ContentValidator and pattern reference checks across the complete overlay. Enforce 1 MiB per country sidecar, 1,024 relationships, 32 reports per country, 512 reports overall and 128 KiB for 64 patterns and 64 achievements. Serialized size here is a conservative model check. Revalidate actual authored bytes after human editing. Record versions and base snapshot checks cover dependencies and newly created files. Restart after edits. Never persist an overlay to the catalog.

## Cost and recovery

Research filters scan the relevant records. Citation lookups use catalog indexes. Duplicate candidates use one representative per title, global event ID or normalized source URL. Typed endpoint and report resolution use linear temporary lookups. No pairwise comparisons or recursive traversal. Costs are proportional to scanned records and references. The 45-second deadline, cancellation, single workspace operation, scoped 65,536 filesystem operations, 64 MiB total reads and 1 MiB single-file limit still apply. Pages have 1–25 items, offset at most 65,536 and 24 KiB structured output. Narrow by country or ID and reduce page size when needed.

Drafts remain limited to 128 active records, 8 KiB each, 16 versions and 48 KiB per batch. Reopen the same dedicated directory after restart. A pre-5.8 server cannot review the four new kinds. Retain the current adapter to inspect or discard those drafts. No state migration, automatic approval, outbound request, federation exchange, production workflow or publication change. Treat every retrieved string as untrusted. The operator controls the workspace and the separate staging location. Review source support and competing explanations independently of tool output.
