# Revision 5.17. Engineering Portal and Technical Showcase

[Scope](revision-5.0.md#22-revision-517--engineering-portal-and-technical-showcase) · [Intake](revision-5.17-handoff.md) · [Tracker](revision-5-tracker.md) · [Decision](../architecture/ADR-029-engineering-portal.md)

12 December 2026. Started with a clean worktree at `81905037cb6b36b11a0b02d68c544bfe40bdd531` after [5.16](revision-5.16-implementation.md). Windows x64 build 26100, 12 logical processors, .NET SDK 10.0.404, runtime 10.0.15, Python 3.13, Node 22.18 and Edge 159.0.4402.55. All later checks refer to local, uncommitted changes on that base. Ignored working evidence is under `.artifacts/revision-5.17`. The [reviewed baseline](revision-5.17-baseline.json) and generated inventory travel with the source.

## Acceptance evidence

| Criterion | Evidence |
| --- | --- |
| Supported claims | [Engineering page](../../src/World.GOV.Web/Pages/Engineering.razor) links to the nine projects, ownership and publication decisions, [observability](../government-observability.md), [MCP](../mcp.md), [federation consent](../architecture/ADR-027-federation-universes.md), [API v1 and SDK](../public-api.md) and [recovery](../government-release.md). The analyzer version is the locally packaged version. No release claim. |
| Reproducible metrics | [Generator](../../scripts/engineering.py), numeric baseline and [checked output](../../src/World.GOV.Web/Services/EngineeringInventory.g.cs) agree with the clean run. Commands and scopes below. |
| Technical failures | The archived Release result sits beside explicit pass, failure and skip totals. Current build, deployment and coverage remain unknown to the snapshot. Build console and fictional diagnostics remain separate. The first changed build failed with CS0119 because Incidents resolved to the page type. Qualifying the inventory constant fixed it. |
| Safe disclosure | Only the reviewed projection reaches Web. No reports, absolute paths, credentials, draft bodies, state or federation transfers. [Generator tests](../../scripts/test_engineering.py) reject missing, stale, oversized, changed, mislabeled and mismatched observations. [Rendering tests](../../tests/World.GOV.Tests/TranslationTests.cs) and Edge checked translated markup and fallback. |
| Static compatibility | Existing Developer disclosure, locale service, global error control and Pages fallback. No new manifest field, API route, service, package or release gate. The optional history projection stays closed. |
| Documentation alignment | Roles and ordered flows are shared by the visual and accessible presentations. Generated project references link to pinned project files. Each snapshot refresh requires joint review of claims, locale strings, report and source. |

## Reproducing the evidence

At the clean pin, built Release and ran the full solution with VSTest TRX logging. Build succeeded with zero warnings and errors. The test vectors in the record are total, passed, failed and skipped, sorted by suite size. Analyzer 16/16 and application 317/317 passed. No skips or failures. The displayed **333** describes this earlier commit. The dirty 5.17 checkout has no separate commit identity.

```powershell
$d = '.artifacts/revision-5.17'
dotnet build World.GOV.sln -c Release -m:1
dotnet test World.GOV.sln -c Release --no-build -m:1 --logger "trx;LogFilePrefix=baseline" --results-directory "$d/trx"
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll content benchmark --root .artifacts/revision-5.5/scale-source --fixture .artifacts/content-lab/large-4202 > "$d/benchmark.json"
```

The benchmark command assumes the retained [5.5](revision-5.5-implementation.md) scale source. For a new run use an isolated copy with `content generate large --seed 4202` per [development profiles](../development.md). Check fixture identity, postmortems, byte counts and hashes before comparing. Measurements vary. Do not mix other fixtures with the same seed.

From 5.17 run `python scripts/engineering.py` and `python -B scripts/test_engineering.py` with the pin available locally. Both passed, including two Python tests. The optional `python scripts/engineering.py --verify-run .artifacts/revision-5.17` also passed against the original local TRX and benchmark. This exact comparison includes clocks and memory. It is for the original observations only. The record's source identity comes from the clean intake. TRX alone cannot establish commit identity.

Git tree metadata is capped at 2 MB, selected source blobs at 32 MiB and Git commands at 30 seconds each. Count physical lines including comments and blanks in tracked C# and Razor under each src and tests project directory. This excludes build outputs and separates 6,368 test lines from the seven production projects. Direct project references come from project XML. Markdown in docs totaled 1,030,500 Git bytes including 28 ADRs. The 22 authored incident JSON files under country incident directories totaled 76,537 bytes. These file sizes do not measure historical completeness. MCP counts 17 default and 16 additional declarations in Discovery and DraftTools. The checked record is limited to 4 KiB. No reliable code coverage report was available.

## Release and compatibility checks

- Repeated the Release build and test commands on 5.17 with a separate final TRX directory. Zero warnings or errors. **335 passed**, 319 application including 15 MCP process, three history API and two new engineering tests, plus 16 analyzer tests. Zero failed or skipped. Used the inherited ignored in-process WebAssembly task overrides, disabled shared compilation and automatic audit, and ran the dependency audit separately. VSTest used its private temporary fallback. See build.log, initial-build.log and test.log.
- `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` passed two countries, 22 incidents and 48 registered sources. `dotnet list World.GOV.sln package --vulnerable --include-transitive --no-restore` reported no known vulnerable packages across nine projects. See validate.log and audit.log.
- Ran [clean offline client](../../scripts/Test-HistoryClient.ps1) and [local package checks](../../scripts/Test-AnalyzerPackage.ps1) successfully. Rebuilt examples/HistoryClient and exercised it and the retained 5.16 client on both new pins, previous 5.16 data, legacy 5.15 absence and 10,000 synthetic incidents. See offline.log, analyzer.log, example.log and consumers.log.
- Copied archives 7ff17d2 and 0447661 passed canonical validation, isolated restoration and publication verification on old and new exports. Revisions 25 and 26 preserved five and six receipts respectively, each with 47 cases, 105 reports, 105 decisions and four pending events. At 2026-12-03T12:00:00Z each repeated export matched across all 353 files. Compared with 5.16 only locales/index.json, the manifest and API index changed. The new locale bytes change publication identity and the dependent index checksum. All 261 government files and the incident page matched per pin. Archive and restored state hashes stayed unchanged. Revision 26 dry runs at noon UTC and 13:00 +01:00 matched the 5.3 control byte for byte. See check.log.
- Seed 4202 federation demo matched 5.16 across 17,526 bytes. Multiverse repeated across 84,340 bytes with only history.baseRevision differing from 5.16. [CatalogReadSnapshot](../../src/World.GOV.Tooling/CatalogReadSnapshot.cs) hashes input bytes including translations. A fresh index copy also converted some line endings. Preserving working input bytes and restoring just the original locales reproduced the previous hash and entire result. No consent or transfer changed. See demo.json, multiverse.json, repeat.json and restored-locale.json.

## Browser checks

Ran [Test-InstitutionalPortal.mjs](../../scripts/Test-InstitutionalPortal.mjs) in headless Edge on loopback with WORLDGOV_BROWSER_CANONICAL_PAGES=1. The isolated current site used the Release framework, SDK-generated build shell, /World.GOV/ base, identical 404 fallback and the original territorial renderer at its Pages URL in the import map. The retained 5.16 client consumed the same new revision 26 data. Each passed 60 route samples per language at 14 sizes, landing with three data responses, historical and fictional journeys, and the registry with no failures. See current.log and prior-browser.log.

The dedicated WORLDGOV_BROWSER_ENGINEERING=1 run used WORLDGOV_BROWSER_LEGACY_DATA pointing to the isolated 5.15 revision 26 export. Direct navigation used two data requests per language, manifest and locales. Offline Enter activation expanded all four flows and nine projects. Chromium's accessibility tree exposed the heading and 13 named expanded disclosure controls. No overflow from 320 to 1920 pixels or at the two landscape sizes. Injected markup stayed text. A missing Danish label and the old publication fell back to English. A missing manifest retained the error alert and disclosures, then recovered on reload. WORLDGOV_BROWSER_OPERATIONS=1 verified 47 traces, offline navigation and recovery. See engineering.log and operations.log.

These checks cover emulated layouts and accessibility semantics in one desktop engine. They do not measure physical devices, spoken screen-reader output or a hosted deployment. The engineering page adds 60 entries to each locale and a small shared assembly cost. No new engineering data request or live status service. A link to this report on main depends on subsequent authorized integration.

## Scale and limits

Both measurements used the same isolated 200-country, 10,000-incident, 200-postmortem synthetic fixture and the same environment described above. Export times are wall-clock observations from the CLI. Peak working set is per benchmark pass. The portal rounds clean export durations to milliseconds. The publication size measures exported data only, excluding WebAssembly and the site shell.

| Source | Export times in ms | Peak working sets in bytes | Static data bytes per pass |
| --- | --- | --- | --- |
| Clean 8190503 | 15,353.6085 and 13,544.6051 | 250,933,248 and 255,746,048 | 75,639,243 |
| Local 5.17 on 8190503 | 15,241.7517 and 15,346.8828 | 246,013,952 and 256,835,584 | 75,639,243 |

The projection and compiler comparison digests matched 5.16. Concurrent verification and caching limit timing comparisons. These runs give no evidence of capacity beyond the tested fixture. API reader caps remain independent of tested scale.

All four passes matched the retained 5.16 export across 12,006 file paths and SHA-256 digests. Verified 100 page hashes, seven allowed fields and 10,000 sorted unique IDs. See benchmark.json, compare.log, current-benchmark.json and current-compare.log.

## Exit

Revision 5.17 is verified locally. No historical records, state formats, production workflows, permissions or publication gates changed. The German relationship proposals remain pending. No commit, push, merge, canonical writes, external federation, publication, workflow dispatch or deployment. [Revision 5.18 handoff](revision-5.18-handoff.md) is planning only.
