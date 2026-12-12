# ADR 028. An optional history index for static publications

Accepted locally for Revision 5.16, 12 December 2026. [Data authority](ADR-013-revision-5-data-authority.md) · [Route-specific data](ADR-007-route-specific-static-publication.md) · [Consumer contract](../public-api.md)

## Decision

Keep stable wire records in Core, a synchronous local SDK in Tooling and the consumer in a non-packable example. The SDK needs filesystem access and uses the existing fixture path checks. The Blazor app only shares Core. It has no new fetch or assembly dependency. The existing analyzer, minimal fixture, MCP server and template folders remain the extension points. The project reference brings Tooling's existing schema dependency. There is no package feed, REST service or runtime plugin discovery.

| Existing publication | Owner and use in v1 |
| --- | --- |
| `manifest.json`, `countries.json`, `incidents/{country}.json`, `sources/index.json` | StaticSiteExporter publishes the v1 site manifest and existing source data. The API projects IDs and selected historical fields from the same validated ContentCatalog. Original incident files combine history with separately authored satire and shared records can appear in several files. |
| `catalog/countries.json`, `catalog/incidents.json`, `catalog/timeline.json`, evidence, diagnostics and locales | Browser read models include search, translated text, chronological ordering and technical details. Their layout can continue to evolve independently. |
| History, compiler inputs, graph generation, postmortems, library and territorial registry | Existing optional or specialized readers retain their generation, partition and missing-data rules. No flattening disputed relationships or elevating pending proposals. |
| Fictional register and `government/manifest.json` | GovernmentProjection admits approved cases and reports. GovernmentPublicationVerifier independently compares those files to the projection. No fictional register, government projection, outbox, audit, receipt, session, draft or federation output enters the API. |

V1 is an explicit field projection. Never discover datasets by enumerating the site tree. The exporter passes a content catalog and a completed publication ID to the writer. It serializes only the country and incident contract fields. A separate read pass rejects unknown fields, wrong page sets, invalid links to countries, count or order errors and checksum mismatches. Closed JSON schemas and tests check the shape independently. Authored source references are resolved by ContentValidator before export. Consumers cannot infer the truth of a claim from a valid hash.

## Identity and compatibility

The legacy digest includes the serialized preliminary manifest and path, NUL and SHA-256 contributions of files written through the export hash helper. The graph generation is identified through its manifest path. Leave that algorithm intact. The optional `apiV1Sha256` is assigned after finalizing the legacy identity, alongside `publicationId`. It covers the raw index including that identity and the ordered page digests. The index never hashes the final root. Use both identities for cache invalidation. An identical incident page can be reused across publications after verification.

The [reader limits](../public-api.md#contract-and-traversal) bound directory entries, bytes, nesting and total rows. Only the fixed index and ordinal page names are accepted. Re-export clears obsolete recognized API files and refuses foreign entries and links. Work in a trusted, isolated staging directory with a single writer. Export as a whole is not transactional. Discard failed output. Never serve a directory while regenerating it. A trusted root and transport remain necessary against deliberate replacement. A privileged concurrent filesystem attacker is outside the local reader model.

Rollback restores a complete previous static artifact. Missing discovery means unavailable, including for a stale directory left over from a newer build. No migration of history, UTC keys, state, receipts or archives. Adding fictional data would require a separately reviewed admission contract with revocation checks. Package publication, production writes, workflow dispatch and deployment remain separately authorized.
