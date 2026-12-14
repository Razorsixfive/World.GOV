# ADR 042 · Community review

14 December 2026 · Local decision for [Revision 6.10](../specifications/revision-6.0.md#17-revision-610--community-submission-and-editorial-workflow)

## Context

Studio exports include self-reported routing and reconstructed proposals. MCP previews already understand reviewed bases, catalog dependencies and pack locks. GitHub text and downloaded files are mutable. There is no independent trusted Content remote, authenticated approval service or authorized publication change.

## Decision

Use [private, operator-driven review](../community-submissions.md). Share the original Studio format reader through Core with Web type forwarding. Generate the same discovery index in memory from the selected catalog. Recompute the destination and overlay complete additions using DraftCatalog, including external format capability checks. Retain the existing Studio size and availability boundary. Fragments require explicit inspection and assembly. No new public schema, write-capable tool, identity store, browser submission service or workflow trigger.

The custodian supplies a verified publication ID and separately controlled journal. A versioned initial head binds raw SHA-256, owner, scope, publication, snapshot, selection, warnings and required reviews. Each entry binds its predecessor. Typed replay rejects duplicated fields, invalid order, missing specialist review and stale decisions. Journal formatting is immaterial. Proposal formatting changes its identity. The independent duplicate key groups equivalent field maps across presentation changes. Queue custody, sender checks, rate limits, human role verification, actual inclusion and deployment evidence remain external human responsibilities. Offline replay can project a fabricated history from fabricated inputs. No consumer may use that projection as a grant or substitute it for authoritative records.

## Consequences

Keep original evidence and prior heads under restricted versioned custody. A missing, rolled-back or unverifiable journal stops admission. Rebuild on material edits. Use separate reviewed diffs for partial contributions, translations and migration. A recorded inclusion or release describes a prior event against the frozen base. Roll back by suspending intake, retaining evidence and using the normal reviewed revert and recovery process. Older clients and operators can continue manual review. Untrusted data never enters the scheduler, CI permissions, Engineering receipts, production pins or staging paths through this command.
