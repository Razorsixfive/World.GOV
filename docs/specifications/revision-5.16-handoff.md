# Revision 5.16. Public API, SDK and Developer Ecosystem

**Planning only. Await explicit authorization.** [Master section 21](revision-5.0.md#21-revision-516--public-api-sdk-and-developer-ecosystem) · [Tracker](revision-5-tracker.md) · [5.15 evidence](revision-5.15-implementation.md)

## Intake and architecture

Record HEAD, worktree edits, SDK, current gates and actual test totals. Start with AGENTS.md, [data authority](../architecture/ADR-013-revision-5-data-authority.md), [static publication](../architecture/ADR-007-route-specific-static-publication.md), [press admission](../architecture/ADR-026-government-press.md) and [local federation](../architecture/ADR-027-federation-universes.md). Inspect the 5.2–5.15 reports and relevant contracts, schemas, consumers and tests before selecting public datasets. Preserve existing routes, readers, version semantics and unknowns.

Trace PublishManifest, StaticSiteExporter, GovernmentProjection, GovernmentPublicationVerifier and the browser readers. Inventory public paths, ownership, schema versions, ordering, partition limits, optional fields, linkage, discovery and the publication hash inputs. Distinguish the existing publication identity from independent content checksums. Compare the retained 5.14 Pages data with the 5.15 fixed-time controls. The 5.14 final-verified locale indexes predate five keys per language.

## Implementation decisions for the authorized phase

1. Choose a supported static JSON subset and document its stability commitments. Consider countries, evidence, relationships, projections, institutions, achievements, patterns, fictional registers, released cases and reports and approved simulation examples. Specify version negotiation, checksums over defined bytes, partition traversal, missing or uncertain evidence, error handling, additions, deprecation and legacy fallback. Avoid recursive hash dependencies. Keep reviewed history distinct from fiction.
2. Apply an explicit allowlist at export and verify it independently. Exclude queues, receipts, internal audit, private bodies, credentials, draft staging, counterfactual sessions and all federation transfers, local policies and snapshots. A public CLI command does not make its output a public dataset. Include revocation, stale partition, malformed manifest, path escape, duplicate identity and mixed publication tests.
3. Evaluate reuse of Core contracts, Tooling, the existing analyzer, CLI, content fixtures, MCP configuration and test helpers before proposing packages. Specify the smallest consumer surface that can read a local export safely with bounded IO and no privileged access. Test a clean consumer against generated and older data, including absent optional datasets. Keep package publication separately gated.
4. Review templates/NO_COUNTRY, NO_COUNTRY.NET and NO_AGENCY and the contribution guides. Plan tested country, agency, simulation and government examples with scoped validation. Include an incident-only data path for contributors without a compiler. Document prerequisites, quick start, local fixtures, contract references, compatibility, extension points and read-only MCP examples. Exercise generated examples from a clean directory without credentials or network dependencies.

## Evidence required

Record Release build, full tests including MCP and analyzer, authored validation, schema and consumer examples, template generation, repeat fixed-time exports, checksum and backward-compatibility checks, negative disclosure tests, bounded scale measurements, bilingual Pages regression and prior archive recovery with UTC controls. Preserve the seed 4202 federation demo, private review and withdrawal behavior. Document security findings, limitations and actual evidence in the tracker and report. Prepare 5.17 only after verification. No package upload, live dispatch, external federation, deployment or publication. No 5.16 implementation is included in 5.15.
