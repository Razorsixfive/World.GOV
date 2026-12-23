# ADR 057 · Trusted editorial main

Accepted 21 December 2026. Supersedes routine editorial signatures in [ADR 055](ADR-055-ecosystem-release.md) and fixed inventory counts in [ADR 056](ADR-056-history.md).

The maintainer controls Content main. The engine allowlists that repository and branch and fetches into a fresh bare repository. It reads regular Git blobs by object ID from one commit. No sibling checkout or command participates in production. Recovery pins must belong to main history. The engine rejects unexpected paths, executable modes, changed license notices, incompatible versions and changes to the mirrored German base.

The generated descriptor binds the origin commit and file hashes. The existing DK and DE resolver closes dependencies, creates and rechecks the lock and validates the combined catalog. The manifest distinguishes repository discovery from a signed decision. Neither a private profile nor a pull request grants deployment authority. New country ownership still needs engine integration. Research admission, canonical state and historical evidence are unchanged.

Polling trades up to a scheduled interval of latency for credential-free discovery. A read-only engine build repeats validation and checks canonical freshness. Serialized Pages deployment follows verification. Maintainer review covers claims, translations and rights. Technical checks cannot establish those facts. See [operations and withdrawal](../ecosystem-release.md).
