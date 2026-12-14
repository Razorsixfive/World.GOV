# ADR 038 · Independent historical incidents and interpretations

14 December 2026 · Local implementation · [Scope](../specifications/revision-6.0.md#15-revision-68--historical-satirical-and-developer-content-separation) · [Evidence](../specifications/revision-6.8-implementation.md)

## Decision

Keep the combined v1 schema and its required satire object unchanged. Read v2 only on an explicit version. The v2 historical account owns the existing incident identity and historical fields. The optional interpretation collection contains separate closed records with stable SAT and DEV identities, exact incident references, provenance and distinct form and translation rules. Review and replace each record separately. Adoption of a new format requires editorial migration review outside the draft replacement path.

Separate files would require new trusted paths, external inventory rules, dependency semantics and recovery handling. Instead, use the existing manifest file as the unit of transport. An interpretation depends only on its enclosing history. It cannot reach across owners. Keep multiple interpretations in ordinal ID order at read time. Reject duplicate IDs, wrong country prefixes, missing, ambiguous or mismatched targets and duplicate JSON properties. Preserve history-only records without empty fictional objects. Independent review does not imply independent file locks. Disjoint edits still require fresh review after any byte change.

## Authority and projections

The schema and validator constrain structure. Human reviewers check claims, translations, provenance, references and rights. No reviewer identity or approval can be asserted by payload. Corrections retain the existing issue, decision, dated changelog and version history. Historical periods with institutional claims, citation registry, relationships, postmortems and Library retain their own validation. Existing reciprocal pattern and fictional register links still require their matching combined record. Resolve those dependencies before any manual conversion.

The API, graph, compiler evidence and search projections consume historical fields. Compiler observation IDs retain the deterministic SIM namespace for compatibility. A virtual observation ID supplies no evidence. History-only timeline entries carry the event date and null commit fields. Only combined v1 entries generate simulated commits, diagnostics and acknowledgement checks. New interpretations remain labelled text on the detail page and in the developer CLI output. Developer text stays English. Satire may have Danish text with visible English fallback. The old v1 API remains the interoperable historical reader. A legacy raw incident consumer requiring satire must upgrade before consuming mixed country files.

## Limits and operations

No new directories, resolver edges, dependencies, storage authorities or network calls. Up to 16 interpretations per event, 2,048 characters per body or Danish translation, 256 per provenance label and 60 per ID suffix. MCP keeps 8 KiB per draft, 16 records and 48 KiB per batch, 24 KiB responses, single workspace access and cooperative 45-second deadline. Text budgets still apply after JSON encoding. External reads retain the fixed 12 editorial files, 256 KiB per file, 2 MiB total, depth 32, 1,000 objects and 10,000 values. Profiles retain 16 nodes, 48 edges and 128 incident references. No new state, schedule, replay, production pin, authorization or release path.

The engine reads the v2 schema only for v2 catalog data, preserving historical v1 locks. Draft review also fingerprints the new schema when available. Keep private stores and full rechecks from [ADR 037](ADR-037-mcp-content-profiles.md). See [operator procedure](../development.md#independent-incident-packs).
