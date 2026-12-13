# ADR 034 · Offline content profiles and locked dependencies

13 December 2026 · Accepted for local use · [Scope](../specifications/revision-6.0.md#11-revision-64--content-profiles-and-dependency-resolution) · [Examples](../development.md#locked-content-profiles) · [Evidence](../specifications/revision-6.4-implementation.md)

## Authority and compatibility

Keep [6.2 selection](ADR-032-editorial-selection.md), [6.3 installations](ADR-033-content-packs.md), ordinary validated builds and production workflows unchanged. An explicit profile operation is a local check or preview. Nothing searches siblings, the network, Git configuration, installed slots or a default lock. Input directories must be private, plain, stable and local. Use a separately trusted engine. Review changes in that engine independently.

| Profile | Admissible input and output |
|---|---|
| reference | Both engine references. Allows local reference collections. Worktree provenance, no release authorization. |
| development | Same, or one explicit detached DE override. Raw inventory and descriptor required even for temporary edits. |
| production | Engine DK and DE only, pinned to the existing catalog read sets from ddf454a. No external source, collection or fallback after failure. The command can rehearse a production composition locally. Release authority remains separate. |
| minimal, scale, extreme | Keep ContentFixture minimal, small through large and extreme with explicit seeds, marker and isolated benchmark writer. Rejected by the authored resolver. |
| experimental, laboratory | Reserved and rejected. No import, runtime, proposal or publication capability. |

The engine pair each expose version 1.0.0 of the built-in contract. A selected DE instead uses its independent VERSION. Preserve en-US and da-DK, manifests, extension restrictions and existing validation for cross-country, historical, locale, geography and government references. No merge, correction or patch operator. Local changes can be previewed, never promoted through this command. Historical corrections require separate editorial review with stable IDs, passages, provenance and explicit uncertainty. Keep proposals outside the input.

## Profile format 1

The strict [reader](../../src/World.GOV.Tooling/ContentProfiles.cs) and [example](../specifications/revision-6.4-profile.json) define an additive contract. All members required, including nullable members. Exact casing, no duplicate or extra properties. UTF-8 JSON. The caller must independently name the profile. Require format 1, engine editorial-v1, schema 1, origin engine with null descriptorSha256 or override with lowercase SHA-256. The underlying format 1 DE descriptor still requires empty dependencies. Profile edges are explicit composition requirements, independent of that descriptor.

Supply root ID and a closed packs array. Each node has a unique id, canonical three-part version, owner, incidents and dependencies. IDs start with a lowercase ASCII letter and use up to 64 lowercase ASCII letters, digits, dots or hyphens. Only worldgov.dk and worldgov.de own data, respectively DK and DE. Inline collection.* nodes with null owner group existing incident IDs for review. They contribute reference checks only. They neither filter the catalog nor add records. Each reference must resolve through its own manifest owner or a transitive dependency. Both country nodes must be reachable. Names and membership are explicit, with no executable hooks.

Each dependency has an id, range and optional Boolean. Use an exact version or caret with three components. Caret accepts versions at least the minimum, holding major fixed, also minor for major zero and patch for 0.0.x. Select exactly one supplied candidate per ID. Reject competing candidates even when one satisfies all constraints. Omit only absent optional targets. Validate present optional edges like required edges. Reject duplicates, cycles, unsatisfied constraints and unreachable inputs. Ordinal depth-first postorder with sorted edges and references makes input ordering immaterial. Memoized subtree heights count shared paths against the depth cap.

## Identity and recovery

Resolve writes compact UTF-8 JSON plus LF to stdout only. The lock includes the complete canonical plan in dependency order. Each edge joins to the single selected version by ID. Absent optional IDs have no node. catalogSha256 uses CatalogReadSnapshot over relative paths, existence, enumerations and raw engine reads. For an override, inventorySha256 covers the selected data separately and descriptorSha256 binds its exact inventory, provenance, rights and any Git proof. The actual engine executable, government configuration, state, build environment and clock remain separately trusted and must be matched for export comparisons. The lock is neither a signature nor a pin for an entire deployment.

Production accepts three measured input hashes for the retained checkout and Git archives with core.autocrlf false and true. Changing line endings still changes the lock. Other checkouts fail closed until an independently reviewed baseline update. Reference and development treat all worktrees as potentially dirty. A local descriptor makes no Git assertion even inside a clean repository. A supplied commit must pass the existing full-tree proof. It grants no review status. Keep the approved plan, lock digest, original snapshots and matching engine outside mutable preview storage. No automatic rewriting. Recompute from inputs and compare every lock byte before use. Restore the complete prior set or return to ordinary standalone commands. Never refresh a lock merely to clear an integrity failure.

## Limits and failure model

Per invocation allow 32 KiB each for plan and lock, depth eight JSON, 16 nodes, 48 declared edges, 128 reference entries and eight nodes per path. This extends [ADR 030](ADR-030-repository-boundaries.md#resource-policy-for-future-experiments) only for inline metadata. The graph requires no per-edge I/O. Two bounded single-link reads supplement at most one external payload and one descriptor under unchanged ADR 033 limits. The existing engine scope retains 65,536 operations, 1 MiB per file and 64 MiB total. Keep combined temporary stores below 64 MiB. No new browser data, cache, persistent activation, state writer or laboratory process.

Use fresh captures for stdout. A shell can truncate a redirection target before the program runs. Export uses a random sibling stage beneath engine .artifacts and a no-replacement directory rename. On ordinary failure or cancellation discard only that stage. Cancellation is cooperative during intake and checked after the synchronous exporter before rename. A hard stop may strand a stage. Inspect it offline and retain the prior output. No hostile concurrent directory substitution, network filesystem or crash durability guarantee. Keep draft staging separate and reserve roots as in ADR 033.
