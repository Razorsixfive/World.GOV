# ADR 009 · Isolated MCP draft staging

**Status** · Accepted for Revision 4.7 on 2 December 2026.

## Authority and storage

The stdio server starts in read-only mode with `--root`. The local operator can add `--draft-staging` with an absolute path to a dedicated empty directory outside the authored workspace, Git checkouts and Git metadata. The directory can be reopened after the server initializes it. Only launch configuration can construct the staging store. The dispatcher exposes draft tools only with that store, and the store checks its root and generated paths on every operation.

Each draft has a server-generated ID, creation and modification times, an edit version, a record kind and identity, an add or replace intent, and an unreviewed status. Updates retain the identity and intent. Review requests identify exact draft versions. A process takes an exclusive directory lock for inventory and mutations, writes a new temporary file, flushes it, and moves it into place on the same filesystem. A later lock holder removes an interrupted temporary write before a mutation. Discard requires the current version. Draft JSON is transient contributor material.

Staging accepts no caller-supplied paths. Both roots and each staged entry reject links, reparse points and devices. The directory is local, private to the operator, and uses the operator's ordinary filesystem permissions. Directory checks and atomic replacement assume the operator controls directory replacement, hard links and filesystem access outside MCP. Use a local filesystem with exclusive file locking and atomic rename.

## Proposed content

Drafting overlays a bounded set of records onto a separate in-memory version of the authored graph. Existing schemas and validators check structure, IDs and relationships. The adapter verifies its authored input snapshot again before returning validation or preview. Restart after changing authored inputs and revalidate the exact versions against the new base. Deterministic potential matches are review findings.

The preview describes proposed record and reference changes. A maintainer checks sources, uncertainties and any proposed changes to reviewed entries, then uses the existing contribution route. Drafting grants no authority over government state, scheduling, canonical archives, Git, external services or publication.
