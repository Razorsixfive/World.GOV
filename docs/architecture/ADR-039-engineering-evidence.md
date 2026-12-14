# ADR 039. Publish engineering evidence after verification

Accepted locally on 14 December 2026 for Revision 6.8.1. Supersedes the delivery and refresh decision in [ADR 029](ADR-029-engineering-portal.md). Retain its review boundary, architecture walkthroughs and archived local measurements.

## Decision

Keep the historical catalog, government projection and build console independent. The exporter can emit a small opt-in summary of its validated selection. The trusted build job measures its own checkout and finalizes a single bounded engineering response after verification. Only the Engineering route requests it. No client rebuild is necessary to update observations on a static host. Regenerate any compressed variants whenever bytes change.

The [contract and procedure](../engineering/README.md) separate checkout identity, verification attempt, retained success, reviewed observations and catalog publication. A dirty source has a base and a fingerprint. Deployment requires independent confirmation and remains unknown. Review of a report link alone cannot supply results.

Keep the generator optional for engine builds. Use the existing offline Python workflow for Git, VSTest and review admission. Keep pack resolution, graph measurement and incident ownership in .NET. Reuse the MCP workspace definitions without calling a tool or opening draft storage. Do not mount sibling directories or execute external metadata.

## Consequences

The optional projection is outside the publication hash. Unrelated receipts, API hashes, archives, fixtures and production locks keep their previous meaning. A visitor depends on the static publisher for authenticity. Mismatched, absent and unsupported datasets leave the architecture and build links available. Roll back by removing both engineering files or deploying an older compatible client through the usual authorized procedure. Older clients ignore both files. No scheduled work, state migration, release approval or deployment is introduced.
