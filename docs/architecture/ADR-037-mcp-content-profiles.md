# ADR 037 · Locked content profiles in local MCP

14 December 2026 · [Revision 6.7](../specifications/revision-6.0.md#14-revision-67--mcp-content-ecosystem-integration) · [Operator guide](../mcp.md#open-a-locked-content-profile)

## Decision

Keep the engine's stdio server and original launch contract. The operator may add one explicit offline selection at startup. The profile forms a closed registry of reachable nodes. Uninstalled siblings, caches and remote registries never participate. Use ContentProfiles.Build for both the CLI lock comparison and the MCP projection. The resolved plan and catalog come from the same pass. Only the engine supplies schemas, tools, guidance resources and executable dependencies. No laboratory runtime is required.

The server opens one DraftCatalog for a selected profile even in read-only mode. This makes its review base available during discovery. Existing research, validation and record tools share the selected catalog. The normal no-profile launch remains lazy. Discovery pages separate nodes, dependencies and incident references so the maximum graph need never fit a single response. Use the existing coverage and task filters for research. Missing required dependencies, malformed manifests and incompatible schema maps stop startup. Only unresolved optional dependencies appear as omitted.

## Identity and trust

The lock pins the engine catalog snapshot and canonical selection, including the descriptor digest for an override. Hash the raw plan and lock separately and include every bounded external snapshot file by name and raw SHA-256, including guidance. Use the existing ordinal, NUL-delimited snapshot digest. The pack fingerprint combines this resolution digest with its pack ID. It deliberately changes with a dependency or profile change. It is distinct from the descriptor and inventory hashes. The base combines the resolution with the additional inputs used for review, including the engine constraint manifest, government references and schemas. These digests detect drift. Independent human review establishes authority.

The server binds the immutable target to pack ID, explicit country owner, fingerprint and base. It checks the binding on create, update and batch review. Each create and update rechecks the full base before storage. Batch evaluation overlays exact versions in memory, runs shared validation including cross-country references, and rechecks the complete base before returning results. Rebuild the selection for that check because the engine snapshot alone cannot revalidate external bytes. Fail closed on drift. A stale proposal can be inspected or discarded. Require deliberate restaging and human reassessment after migration. Keep the compatible v1 reader. No migration tool or automatic rebasing.

Keep a separate marker binding for profile stores to prevent a legacy client from stripping targeting information. Continue generating storage names on the server. Reserve the source root, known repository and artifact markers, and all operator-declared protected roots. Reject links and reparse points, Windows path aliases and multiply linked draft payloads on Windows and Linux. Private directories and stable operator-controlled ancestors remain necessary. File checks cannot defend against a hostile administrator racing directory replacement.

## Costs and limits

Keep the [profile limits](ADR-034-content-profiles.md), including 2–16 packs, 48 edges, 128 incident references and depth eight. Keep the 32 KiB plan and lock limits, 16 KiB descriptor, 128 external entries, 256 KiB per external file and 2 MiB total. Each catalog scope retains 65,536 operations, 1 MiB per file and 64 MiB total. Recomposition uses separate bounded scopes. The 45-second cooperative deadline applies to profile opening and each operation. Filesystem calls can delay cancellation. Keep one active operation, 25 rows, 24 KiB structured output and the existing [staging limits](../mcp.md#enable-draft-staging). No persistent catalog cache. Discard disposable drafts and remove private test stores offline when no longer needed.

All research text, record payloads and model output stay untrusted. Validation cannot certify sources, interpretation, translation, rights or release. No state writer, repository edit, workflow or distribution capability follows from profile access.
