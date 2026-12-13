# Revision 6.3 intake · Content Pack Manager

**Planned, awaiting separate authorization.** [Master §10](revision-6.0.md) · [6.2 implementation](revision-6.2-implementation.md) · [ADR 032](../architecture/ADR-032-editorial-selection.md) · [Open obligations](revision-6-tracker.md)

## Entry

1. Reconcile both working trees against the report fingerprints, [selection inventory](revision-6.2-inputs.txt), actual pins, instructions, grants and any intervening edits. Content has an unborn local main, no remote and no release. Keep Experiments optional and untouched. Recheck independent rights and approval. A valid local digest cannot authorize distribution.
2. Repeat engine-only validation with no sibling, then explicit trial validation and rollback. Preserve both reviewed references, all historical and fictional boundaries, protected staging and the old command surface. Review ContentCommand, WorldGovCommand, ContentFixture, CatalogReadScope, EditorialSelection, ContentCatalog, validator, draft storage and StaticSiteExporter before changing contracts.
3. Keep the 6.2 selection usable. It pins a single DE replacement with an engine-owned manifest and no dependencies. It has no install state or general pack manifest. Do not silently reinterpret its digest as a pack ID. Keep CLI flags out of state writers, posting and production.

## Design and first implementation sequence

- Specify a bounded, versioned data-only descriptor with stable identity, independent version, schema and engine compatibility, ownership and record kinds, language coverage, dependencies, paths, hashes, provenance and license metadata. Retain the engine schema registry. Define explicit override policy and logical origins before accepting any second owner.
- Inspect existing CLI conventions and propose local list, inspect, validate, install or materialize, enable, disable and status operations. Distinguish authored checkouts, installed copies, active selections, caches, temporary staging, fixture roots and proposals. Start offline with an isolated synthetic example, then a rights-reviewed candidate. Support local development and explicitly pinned reviewed Git revisions without executing repository code or following moving refs. No package service required.
- Separate integrity from authentication and editorial approval. Validate an entire candidate before activation, recheck bytes at use, serialize updates and preserve the last working selection on failure. Disable by changing the active selection only. Reject staging overlap in either direction with engine, Content, experiments, state, caches, installed copies and public output. Do not rely solely on marker discovery. Address concurrent writers and native filesystem support before expanding beyond private snapshots.
- Carry forward [ADR 030 budgets](../architecture/ADR-030-repository-boundaries.md#resource-policy-for-future-experiments) and documented stricter limits. Test counts, bytes, reads, depth, cache, cancellation and cleanup at boundaries. Keep dependencies bounded and reject unsupported resolution. Full profiles and resolution belong to 6.4, migration to 6.5, hosted integration to 6.6 and MCP commands to 6.7.

## Exit evidence

Show representative local inspection and loading through the same validated catalog. Reject malformed or incompatible descriptors, duplicate or case-variant identities, stale pins, forbidden overrides, traversal, rooted paths, symlinks, junctions, hard links, executable or state inputs, unsafe archives if supported and resource excess. Test failed activation, interrupted materialization, disable without deletion, re-enable, offline operation with cached dependencies and clean rollback. Recheck historical claims, translations, diagnostics, old manifests, public API checksums, graph and compiler outputs, and deterministic government projections at matched pins.

Repeat the applicable §31 gates on both platforms, including process and browser coverage. Record exact inputs, measurements, limitations, independent repository statuses and every inherited action. Prepare a 6.4 handoff. No hosted mutation, release, state write or later phase is implied.
