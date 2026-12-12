# Revision 5.16. Public API, SDK and Developer Ecosystem

**Implemented and verified locally, 12 December 2026. All 333 solution tests passed.**

[Master section 21](revision-5.0.md#21-revision-516--public-api-sdk-and-developer-ecosystem) · [Intake](revision-5.16-handoff.md) · [Tracker](revision-5-tracker.md)

Started 12 December 2026 at `eb3646d43de5d37be1015c131dbd048ffbc8a6ff` with a clean worktree. Windows x64, 12 logical processors, .NET SDK 10.0.404, runtime 10.0.15. [5.15](revision-5.15-implementation.md) closed with 330 tests. Local evidence below is under ignored `.artifacts/revision-5.16`. No production action was authorized.

## Acceptance evidence

[ADR 028](../architecture/ADR-028-static-history-api.md) records the publication inventory, trust model and rollback. Reviewed the upstream historical, simulation and federation boundaries, ContentCatalog, ContentValidator, PublishManifest, StaticSiteExporter, GovernmentProjection, GovernmentPublicationVerifier, browser readers, templates and workflow gates. Kept the API independent of optional graph, library, register and government datasets.

| Criterion | Implemented and checked |
| --- | --- |
| Versioned public contracts | [Guide](../public-api.md), [Core records](../../src/World.GOV.Core/HistoryApi.cs), [index](../../schemas/history-api-index-v1.schema.json) and [incident page](../../schemas/history-api-page-v1.schema.json). Optional discovery with an independent digest, ordered country identities, ordinal pages of 100, source IDs, evidence status and uncertainty. Existing publication IDs preserved. |
| Private state exclusion | The writer receives a validated content catalog and a publication ID. The [reader](../../src/World.GOV.Tooling/HistoryApi.cs) independently checks the closed contract. The revocation regression removed prior government details and a stale API page while keeping historical page bytes identical. Independent comparison against every original incident on each restored pin found exactly the seven selected fields and values for all 22 rows. No queues, private bodies, receipts, drafts, counterfactual sessions, policies or federation transfers. See integrity.log. |
| Representative templates | Reused the marked minimal generator as one linked set of templates. QAB is data-only. The assessment and review offices, synthetic government and constitutional example validate together. Empty demonstration states returned three intelligence decisions and one constitutional decision. The existing NO_AGENCY integration test rendered ARC. A clean local copy of NO_COUNTRY.NET compiled and loaded five generated QAB records. See module.log and fixture.log. |
| Tested examples | [Non-packable client](../../examples/HistoryClient/Program.cs) and [offline check](../../scripts/Test-HistoryClient.ps1). Seed 516 built in a new directory with all package sources cleared and cached dependencies. Legacy fallback, 2 synthetic countries and 10 incidents passed. Separate reads covered an ordinary export, both restored pins, actual 5.15 legacy data and the 10,000-incident fixture. See offline-final.log, example-final.log and consumers.log. |
| Contributor access | Browser-only single incident checklist, scoped `content validate-country DE`, marked fixture validation, full validation and read-only MCP launch documented. No government state, client credentials, service or package feed needed for development after restore. The existing MCP process suite exercised read and draft isolation. |
| Controlled distribution | No new production project, package dependency, install hook or workflow. [Local analyzer package test](../../scripts/Test-AnalyzerPackage.ps1) passed default, warning, disabled and removed-package cases with the expected configured GOV9001 warning. No package upload or external registration. |

## Validation and security

- `dotnet build World.GOV.sln -c Release -m:1` passed with zero warnings and errors. Used the ignored 5.6 in-process WebAssembly task overrides, automatic NuGet audit and shared compilation disabled. A parallel clean sample build returned failure without diagnostics. Single-node builds passed. See build2.log.
- `dotnet test World.GOV.sln -c Release --no-build -m:1` passed 317 application and 16 analyzer tests, zero skips or failures. VSTest reported its private temporary-directory fallback. Focused API, revocation and MCP run passed 19 tests. See test.log and target.log. The separate sample project was rebuilt and retested after adding concise read errors.
- `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` passed 2 countries, 22 incidents and 48 registered sources. See validate.log and country.log. `dotnet list World.GOV.sln package --vulnerable --include-transitive --no-restore` reported no known vulnerable packages across nine projects after a network-enabled retry for sandbox DNS failure. See audit-retry.log.
- [Reader tests](../../tests/World.GOV.Tests/HistoryApiTests.cs) checked both schemas, legacy absence, duplicate keys and identities, extra fields, injected paths, mixed generations, stale, oversized, missing and corrupt pages. A separate local client probe rehashed altered payloads. Twelve invalid variants including unsupported versions, unknown country and evidence, nested input, invalid ID and missing source IDs returned exit 1. The valid control returned 0. See invalid-final.log.
- Seed 4202 `federation demo` and `federation multiverse` matched the 5.15 old.json and multi1.json controls byte for byte, 17,526 and 84,340 bytes respectively. The retained demo.json was empty. Verified 152 tracked inputs against HEAD including country data, Denmark.NET, government, existing schemas, locales and workflows. No activation, permission, scheduling or publication gate changes.

## Archive and deterministic publication

Copied the two 5.2 archives, checked canonical structure, restored to isolated state, exported twice at `2026-12-03T12:00:00Z` and verified both prior and current government publications. The retained 5.15 final-verified directory lacked revision 25. Used 5.15 final for both pins and checked locale bytes against 5.14 Pages. Each pin preserved 47 cases, 105 reports, 105 decisions and four pending events. Restored state and archive hashes remained unchanged. Revision 26 dry runs at noon UTC and 13:00 +01:00 matched each other and the 5.3 scheduler control. See check.log.

| Pin | Revision | Receipts | API index SHA-256 |
| --- | --- | --- | --- |
| 7ff17d2 | 25 | 5 | ae1f9d6f43c1e9a695e136edd2b5aed58596880b755b26059b15ef1174e6986a |
| 0447661 | 26 | 6 | f948eb84bf3dbbe0f705dc097a38d1e98cffdd375c2a33a212823bb3ba5cc756 |

All 353 files matched across repeats per pin. All 350 pre-existing files outside the root manifest matched 5.15, including all 261 government files. Removing the optional digest restored the previous manifest values. The new index was 307 bytes. The 7,108-byte incident page was identical across both pins, SHA-256 `323c5f19f2aab1e5dc9583b30e0e147b3f002c06cd71f0bb6193ddb7466999e9`.

## Scale and repeatability

Ran `content benchmark --root .artifacts/revision-5.5/scale-source --fixture .artifacts/content-lab/large-4202` to match the prior workload. The default content lab also has an older fixture with that seed. Its exploratory results were excluded from the matched comparison.

Both 200-country, 10,000-incident passes matched across all 12,006 files, 75,639,243 bytes each. All 11,904 old files outside the manifest matched the 5.15 hashes. Publication identity, historical projection and compiler comparison digests stayed unchanged. Verified each checksum, 10,000 unique ordered IDs and exact row keys independently. The 101 API files totaled 1,937,570 bytes, largest 19,189 bytes. The SDK read all 100 pages. See benchmark.json, compare.log and consumers.log.

Concurrent exports took 23.45 and 17.08 seconds, peak working sets 243,822,592 and 266,309,632 bytes. A lighter-load repeat with matching manifest hashes took 13.69 and 13.55 seconds with peaks of 246,927,360 and 258,048,000 bytes. Prior 5.15 timings were 11.88 and 13.03 seconds. Export now writes and verifies the API. Workload contention and caching prevent attributing the full timing difference to that change. See recheck.json.

## Browser checks and limits

Ran [Test-InstitutionalPortal.mjs](../../scripts/Test-InstitutionalPortal.mjs) on loopback with headless Edge and WORLDGOV_BROWSER_CANONICAL_PAGES=1. Both the retained trimmed 5.14 Pages client and current Release build consumed new revision 26 data. Each passed 60 route samples per language at 14 sizes, English and Danish historical and fictional journeys, and the registry with zero failures. Landing still fetched three responses. PRESS checked seven requests per language, fallback, old registry, limits and missing government. OPERATIONS checked 47 traces, offline navigation and recovery. See pages.log, final-browser.log, press.log and operations.log.

The sandbox timed out creating a tab. Retried outside it. The manually assembled current build first lacked the SDK import map, then requested a fingerprinted map module while the harness expected the Pages URL. Used the generated build shell, Pages base and fallback and mapped the renderer to the same original JS at its Pages URL in the isolated copy. Browser harness and repository Web assets stayed unchanged. This tests static compatibility locally. No new deployed or trimmed release was produced.

The SDK assumes a stable trusted directory of ordinary files. It checks integrity within a generation and does not authenticate a publisher. The API intentionally omits government, optional specialist graphs and source bodies. Use existing readers for those supported site views. No decisions on future datasets, package distribution or retirement. German relationship proposals remain pending. No production writes, changes to historical records, live workflow dispatch, external federation, commit, push, merge, package publication or deployment.

[Revision 5.17 handoff](revision-5.17-handoff.md) is planning only.
