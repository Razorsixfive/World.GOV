# ADR 035 · Migrate the detached pack, preserve the records

Accepted locally for Revision 6.5 · 13 December 2026 · [Procedure](../development.md#offline-pack-migration-and-recovery) · [Verification](../specifications/revision-6.5-implementation.md)

## Compatibility window

| Contract | Reader and writer boundary |
|---|---|
| Country, source registry, historical periods, historical postmortems, incident | ContentCatalog and ContentSchema read the five Draft 2020-12 contracts at record version 1. ContentValidator checks references and geography. Keep authored v1 bytes, inline locale slots, standards and VERSION unchanged. |
| Independent Content | The reviewed example is 1.0.0. An override must match VERSION, descriptor, exact DE node and all required edges under [ADR 034](ADR-034-content-profiles.md). A new content version requires independent review. Exact and caret edge constraints do not relax schema checks. |
| Pack | 6.2 supports the raw editorial pin. 6.3 and 6.4 read detached format 1. 6.5 reads 1–2 under editorial-v1 and aggregate schema 1. Installation preserves the supplied format. Migration emits only 2. |
| Plan and lock | 6.4 and 6.5 read and resolve format 1. Migration consumes only the locked development DE override. Production remains the pinned engine pair. |
| Runtime and publication | Existing government state v1, archive index v2, API v1, compiler and graph v1 retain their own readers and writers. Migration has no state, archive, exporter or scheduling input. |

There is no scheduled retirement or automatic upgrade. Require a reviewed reader window, tested recovery and announced transition before retiring a format. Reject unknown versions, implicit coercion and reverse transforms. Retain the last working engine and its inputs before changing either side. An older engine can reselect its original format 1 backup. Never relabel a format 2 pack to downgrade it.

## Decision

[ContentMigrations](../../src/World.GOV.Tooling/ContentMigrations.cs) owns the sole forward edge. Discovery returns explicit-record-schemas for 1 → 2. A locked 2 is current and returns no changes. The five required integers under recordSchemas are country, sourceRegistry, historicalPeriods, historicalPostmortems and incident, all exactly 1. Format 1 omits the map. PackManifest keeps unknown and duplicate members invalid. The new map makes the old aggregate contract explicit. No arbitrary steps, extensions, schema fetching or Git commands are supplied by content.

Reuse the bounded profile capture and lock comparison, including the original pack evidence, both owners and dependency checks. Dry run serializes and checks the new descriptor, updates only the plan pin and reports SHA-256 identities. The changed file list covers metadata. Zero historical records are transformed. Unresolved is empty because no new historical value is required. Existing unknowns, disputes and interpretations remain verbatim. Missing required data fails validation. Historical corrections, proposal admission and translation review need separate editorial decisions.

Hash compact UTF-8 System.Text.Json of an ordinal sorted map from pack.json, plan.json, content.lock.json and every captured data/ path to lowercase raw SHA-256. This backup digest additionally binds guidance omitted from the local editorial pin. Never include .git. Compare to the independently retained dry-run value before writing. Like archive restore, use an exclusive lease, immutable outputs and integrity checks. Keep pack recovery separate from government recovery.

## Failure and storage model

Use one empty private worldgov-packs-NAME directly under local temporary storage, separate from engine and inputs. Plain paths, single-link input files, trusted engine, quiescent sources and no hostile concurrent filesystem changes are prerequisites. The pack.lock lease covers both sibling renames. Flush new files and reopen each stage through the original readers, checking its raw inventory and lock. After validation, re-enumerate the exact directory and file set and compare each byte to the captured buffer immediately before rename. This adds at most one bounded raw read of each staged file per destination. First expose backup with old lock. Then expose view only if its recomputed lock equals the original with just the descriptor digest replaced. This comparison never persists or approves a fresh lock. Restore checks the supplied bundle independently and exposes restored with the old lock. Each directory rename is same-volume and non-replacing. No active pointer changes.

On cancellation or ordinary failure remove only the current private stage. An already completed backup remains. After termination preserve the whole store, reject reuse and ignore pending directories. Recover from the verified backup or retained originals into a fresh store. If the view exists, revalidate before use. After independent recovery and retention checks the owner can discard the abandoned private copy. No network volume, atomic multi-directory transaction or power-loss durability guarantee.

Per capture keep [ADR 033](ADR-033-content-packs.md) and ADR 034 limits, including 128 source entries, 256 KiB per file, 2 MiB aggregate, descriptor 16 KiB, plan and lock each 32 KiB. At most three full profile validations per apply, two per restore, one per dry run. Each engine scope retains 65,536 operations, 1 MiB per file and 64 MiB total. Up to 22 files per bundle and one lease. Budget 2 MiB + 80 KiB per copy, under 8.32 MiB logical for original, backup, view and recovery together. A stage becomes its destination. Allow filesystem overhead and stay below the combined 64 MiB local store policy. Check cancellation during intake and file writes and before activation. No background retention service, browser storage or laboratory requirement.
