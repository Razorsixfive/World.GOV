# Revision 5.14. Government Newspaper and Living Universe

**Implemented and verified locally, 12 December 2026** · [Master section 19](revision-5.0.md#19-revision-514---government-newspaper-and-living-universe) · [Intake](revision-5.14-handoff.md) · [Tracker](revision-5-tracker.md)

Started 12 December 2026 at `619bb74363cd1c81a8a96da7f22656fab8c5da4e` with a clean worktree, Windows x64, SDK 10.0.404 and runtime 10.0.15. [5.13](revision-5.13-implementation.md) closed with 321 tests. Scope covers the newspaper, Gazette, separate reviewed history, status, fictional services, verification and the 5.15 plan.

## Decisions and acceptance

[ADR 026](../architecture/ADR-026-government-press.md) describes the contract, limits, trust model and rollback. The [visitor guide](../government-press.md) describes every route and the meaning of its counts.

| Criterion | Implementation and evidence |
| --- | --- |
| Approved newspaper and Gazette | Followed GovernmentCatalog subscriptions through OperationRegistry, GovernmentEngine, GovernmentStateStore, [GovernmentProjection](../../src/World.GOV.Tooling/GovernmentProjection.cs), StaticSiteExporter and [verification](../../src/World.GOV.Tooling/GovernmentPublicationVerifier.cs). Each copied pin joined 105 approved reports to 105 decisions across 47 cases. Checked every issuer, case, instant, operation and transition. Eight announcements, five legislative operations and 92 other changes. The 100-decision feed would have missed five records. |
| Disclosure | Only the optional operation, previousStatus and status fields augment existing report pages. [Tests](../../tests/World.GOV.Tests/GovernmentPressTests.cs) cover withheld reports, case withdrawal, changed titles and forged values. Both prior publications passed the new verifier. Legacy columns still undergo exact comparison. Existing document filtering and public body tests remain in force. |
| Separate history | [HistoryDesk](../../src/World.GOV.Web/Components/HistoryDesk.razor) uses reviewed compiler evidence, the Civilizational Library and museum selections. The anniversary test excludes uncertain precision, ranges, circa and Julian dates. Both browser locales reached DK-1849 through 5 June. No fictional headline entered the historical section. No research publication times exist in these indexes. |
| Living universe | [Press](../../src/World.GOV.Web/Components/Press.razor) links agency profiles, the executive roster, report statements, press conference and traces. Eight closure events support achievements and ceremonial holidays. Eight reopenings illustrate why closures cannot imply solutions. The Gazette doubles as changelog and political release notes. The registry has no dated appointments. [LocalOffice](../../src/World.GOV.Web/Components/LocalOffice.razor) uses enabled mandates and mottos. Transparency masks an approved document on demand. |
| Static and isolated | No database, package, service, external generator, outgoing action, credentials or new persistence. Local previews generated zero requests in the browser test. The status panel retained a genuine failed build and rejected a stale build fixture. The two pins each showed 6,000 fictional allocation units and 105 agency reports against 105 registry entries. |
| Repeatability | Both pins produced four UTC issue keys. November 30 had 38 items split 33 and five across the partition boundary. December 1, 2 and 3 had 29, 18 and 20. Both browser feeds matched the ordered IDs with no repeats. The synthetic rebuild test changed export time without changing the report page. |

## Local verification

Ignored evidence directory `.artifacts/revision-5.14`. Reused the 5.6 local in-process WebAssembly and linker overrides with shared compilation and automatic NuGet audit off. Repository settings unchanged.

- `dotnet build World.GOV.sln -c Release -m:1` passed with zero warnings and errors. The four targeted tests passed. The full command was `dotnet test World.GOV.sln -c Release --no-build -m:1`. The final run passed all 309 application tests including MCP and 16 analyzer tests, with zero failures or skips (final-build.log, final-test.log, validate.log). VSTest reported its private temporary directory fallback.
- `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` passed two countries, 22 incidents and 48 registered sources.
- `dotnet list World.GOV.sln package --vulnerable --include-transitive --no-restore` reported no known vulnerable packages across nine projects after a network-enabled retry for sandbox DNS failure. No dependency changes.
- SHA-256 controls matched 150 files including the country and government inputs, schemas, five workflows and six retained publication controls. Denmark.NET matched HEAD after line-ending normalization. Government automation still requires the enabled flag and default branch. The separate GitHub write and website publication gates, job permissions and concurrency controls are unchanged.

### Recovery and compatibility

Used isolated copies of the 5.2 retained archives. Ran content check-canonical, government state restore, export with build-status succeeded for the local fixture and government verify-publication against both new and 5.13 data. At 2026-12-03T12:00:00Z both exports per pin matched across all 351 files. Compared with 5.13, 347 files were byte-identical including both compiler datasets. Only two report partitions, locales/index.json and manifest.json changed. Removing the three optional fields recovered the original report rows. Archive and restored state hashes stayed constant. Revision 26 dry runs at noon UTC and 13:00 +01:00 matched each other and the retained 5.3 control. See release.log, reconcile.log and integrity.log.

| Pin | Revision | Receipts | Restored SHA-256 |
| --- | ---: | ---: | --- |
| 7ff17d2 | 25 | 5 | fd49dae11a460c757c650ae00fd762dcae785d63de000d2a3e2954c08219218d |
| 0447661 | 26 | 6 | b1a72850856ebbd3ccacdf0834bac09a81e89cdc52cd0919db7fb351a7cfb888 |

### Browser and performance

Built an isolated trimmed Release Pages copy with /World.GOV/ base, 404 fallback, compressed variants and revision 26 data. All original data files matched the verified export. Used [Test-InstitutionalPortal.mjs](../../scripts/Test-InstitutionalPortal.mjs) with headless Edge on loopback and WORLDGOV_BROWSER_CANONICAL_PAGES=1. The first run exposed stale navigation from Status to Jobs. Distinct route components now mount the shared press view. The repeat passed. The full harness passed 60 route samples per locale at 14 sizes, the historical and fictional journeys and registry checks with no failures (final-regression.log).

WORLDGOV_BROWSER_PRESS=1 checked English and Danish at 14 sizes including 320 pixels and landscape, keyboard expansion and focus, two report pages, local email and souvenir generation, document masking, missing government, partial translation fallback, legacy fields, duplicate and oversized rows, mismatched snapshots and build failure. From the government route to the newspaper and history controls took 872 and 856 ms with seven data requests each (final-press.log). Both catalogs gained 61 entries and retained all prior values. The copied report partitions grew from 31,240 to 43,036 bytes combined and the locale catalog from 220,158 to 231,482 bytes. Operations, citizen and sandbox modes passed both locales including 47 trace comparisons, offline navigation, isolation and recovery.

`dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll content benchmark --root .artifacts/revision-5.5/scale-source --fixture .artifacts/content-lab/large-4202`

The matched 200-country, 10,000-incident fixture produced 11,905 files and 73,701,588 bytes on each pass. The first comparison expected the old bytes everywhere and detected the additive change. A path-by-path SHA-256 comparison confirmed identical repeats. Against the 5.8 control only the manifest and one report partition changed. Previous columns and historical projection and compiler comparison hashes matched. Growth was 339 bytes. Export times were 15.41 and 14.38 seconds versus 12.63 and 12.95 in 5.13. Peak working set was 245,719,040 bytes on both passes. Concurrent tests and file caching were uncontrolled. See benchmark.json and scale.log.

## Boundaries

The host remains trusted. Issue fragments, filters, leads and closure counts cover one page. No independent archive of old headlines is maintained. Reviewed research dates and appointment events require future authoritative data. Proposed German relationships still await maintainer review. No production state access, dispatch, commit, push or release. [5.15 architectural and implementation handoff](revision-5.15-handoff.md) is planning only.
