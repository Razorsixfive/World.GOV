# ADR 041. Separate Engineering observations by source and stage

14 December 2026 · Revision 6.8.2 maintenance on the 6.9 line. Extends [ADR 039](ADR-039-engineering-evidence.md).

## Decision

Keep one bounded Engineering response. Read old v1 data with the new client and validate additions against the embedded schema. The Release job measures build and test runtimes in their processes, reduces fresh coverage, then tests the staged site twice. The second probe checks the response produced by the first. Never include a self-hash or a claim about a future deployment.

The Pages candidate knows which job produced it. Link that job, then record the action outcome after it runs. The trusted job summary is a separate observation. A subsequent checkout can carry an explicitly reviewed archive. Retain existing permissions and independent government verification. No visitor API, deployment loop, CI history download or new schedule.

Reconstruct source-only history offline from explicitly selected commits. Review dated aggregates with their original identities and digests. Keep local worktree fingerprints separate from commits. Require a deliberate separate run for synthetic benchmarking. See [methods and limits](../engineering/README.md).

## Consequences

The live dashboard cannot reflect later failed attempts without a new authorized publication. A run link can require GitHub access. A source change invalidates freshness even when it only changes the report. Coverage describes the loaded test-host scope. Browser checks establish one scripted journey. A failed stage blocks the hosted candidate. Roll back client and projection together, retaining historical inputs, selection locks and existing recovery procedures.
