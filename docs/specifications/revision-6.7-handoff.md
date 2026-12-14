# Revision 6.7 intake · MCP Content Ecosystem Integration

14 December 2026 · Planning only. Separate implementation authorization required. [Master §14](revision-6.0.md#14-revision-67--mcp-content-ecosystem-integration) · [6.6 evidence](revision-6.6-implementation.md) · [Trust boundary](../architecture/ADR-036-release-governance.md) · [Obligations](revision-6-tracker.md#66-obligation-review--14-december-2026)

## Establish the base

Reconcile instructions, worktrees, actual HEADs and raw checkout digests. The 6.6 runner is uncommitted on fc953b4. The example uses that immutable engine and previous 12882d3 with Content 47db485. No released candidate or independent earlier Content commit exists. Repeat standalone validation, old and upgraded profiles, rollback, SDK reads and the four state checks. Preserve the separate raw platform chains and all C1–C3 decisions. Review the [MCP guide](../mcp.md), World.GOV.Mcp transport and tool registration, DraftStorage, DraftTools, DraftCatalog, DraftReview, existing MCP process suites and scale script before choosing contracts.

## Proposed sequence after authorization

1. Keep server, schemas, trust checks and executable dependencies in the engine. Inventory current tools and response shapes, test existing clients without packs, then design additive bounded discovery for registered packs, active profiles, resolved and omitted edges, independent versions, ownership, schema compatibility, supported record kinds, coverage, missing references, research opportunities and development overrides. Derive this from the same verified selection as ContentProfiles and ContentCatalog. Never infer authority from a sibling, lock, text field or preview.
2. Keep read-only startup. Design opt-in drafts with stable pack and record identifiers, explicit owner, base revision, exact pack fingerprint and review version. Retain full-base validation. Bind batch overlay and preview to the resolved profile, validate cross-pack references with ContentValidator, check migration compatibility and return structured diagnostics. Reject ambiguous owners, stale bases and unsupported changes. Restart and revalidate affected drafts before review.
3. Keep the draft store private and separate from all three repositories, state, installations, backups, migrations, rehearsal trees and publications. Test traversal, aliases, links, reparse points, contention, cancellation and partial writes. No caller path targeting or direct edits to a pack. Research text and agent output remain untrusted proposals. Preserve independent human historical, translation, rights and release decisions.
4. Exercise old and current clients and profiles with isolated synthetic fixtures. Measure composition, discovery, snapshot hashing, draft review, cross-repository reads, peak memory, busy failures, cancellation and timeout behavior. Preserve the 45-second deadline, full hashing and existing transport and reader limits. Repeat §§31–33 and retain every inherited action before a 6.8 handoff.

No MCP changes, release authority, credential grants, laboratory integration or hosted operations are part of this handoff.
