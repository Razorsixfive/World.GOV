# ADR 054 · Portal composition and release evidence

> Supersession for 6.23 — [ADR 055](ADR-055-ecosystem-release.md) replaces the temporary shell catalogs and adds a separately signed release path. The historical decisions and private preview restrictions below remain the baseline.

## Context

The historical catalog includes the website translations in its locked inputs. A rehearsal with additional UI phrases in those files correctly rejected the selection. Changing the editorial lock to ship navigation would also invalidate reviewed inputs.

## Decision

Keep the existing declarative section resolver, responsive header and breadcrumb. Add independent Community and Laboratory sections. A single destination can be linked directly. Keep authored labels and reviewed historical data untouched. The shell carries paired Portal catalogs alongside the feature resources. Test both catalogs and fallback. Shared CSS grids and ProgressSteps use native links, radio groups, details, progress and lists. No new framework, scripts from data or mandatory external dependencies.

Studio computes an advisory identifier from bounded fields. Incidents scan 001 through 999 within country and year. Other new IDs use a 12-digit hexadecimal SHA-256 prefix of an ordered JSON array and a bounded collision suffix. This is a label, never authentication. Corrections, translations, existing achievements and periods retain their targets. Imported drafts keep their fields. The validator and editors retain authority. Catalog visibility cannot eliminate races.

The Laboratory aggregates repeated trials within one registration and seed before filtering. The recorded audit remains authoritative for each row. Engineering observations retain their own source, channel, publication and runtime. A preview or a green local check cannot be promoted to production evidence.

## Consequences

The website can evolve without modifying history. Rehearse old and new clients, selected and empty states, consent expiry, archive restore and a fresh export after deselection. Keep the whole site together for rollback. See the [release review](../specifications/revision-6.22-implementation.md).
