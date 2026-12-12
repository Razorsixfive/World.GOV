# Revision 5.13. Government Observability and Distributed Tracing

**Implemented and verified locally, 12 December 2026** · [Master section 18](revision-5.0.md#18-revision-513---government-observability-and-distributed-tracing) · [Intake](revision-5.13-handoff.md) · [Tracker](revision-5-tracker.md)

Started at `e3bff3e096439c269e87b173011c94978bf5de53` with a clean worktree and SDK 10.0.404. [Revision 5.12](revision-5.12-implementation.md) recorded 316 passing tests. Scope covers the Operations Center, case trace, Administrative Debt Index, bilingual UI, tests, documentation and planning for 5.14.

## Implementation and compatibility

[ADR 025](../architecture/ADR-025-government-observability.md) records the authority and resource decisions. The [visitor guide](../government-observability.md) defines units, window, arithmetic, examples and limitations. The [Operations Center](../../src/World.GOV.Web/Pages/Operations.razor) and [trace](../../src/World.GOV.Web/Components/CaseTrace.razor) use GovernmentNavigation, PublicationPage, [bounded reads](../../src/World.GOV.Web/Services/OperationsData.cs), existing locale fallback and [pure Core calculations](../../src/World.GOV.Core/GovernmentObservability.cs). Case files link to the trace using the canonical ID, including when visitors enter through a public reference.

Followed the scenario and subscription checks in GovernmentCatalog through OperationRegistry, GovernmentEngine, scheduler and GovernmentStateStore. The engine retains the deferred queue privately. Only executed messages can contribute audit decisions. GovernmentProjection filters cases, reports, findings and report citations. The recent activity endpoint contains at most 100 decisions. Using it as the population would omit five decisions on each copied pin. PublicCase retains the full approved case audit. The manifest's administrative closure metric uses operation counts. This view counts current statuses separately.

The existing GovernmentEngine.StableId signature delegates to the same SHA-256 calculation moved to Core for report lookup. No new public dataset, package, persistence contract, migration, workflow, publication authority or scheduling change. Existing historical, legislative, judicial, economic, citizen and sandbox contexts remain separate.

## Acceptance evidence

| Criterion | Local result |
| --- | --- |
| Reconcile metrics | Both restored pins matched the public case IDs, every timeline's event set and every derived report ID. Each had 47 processed cases, 105 decisions, 105 reports, 6,000 fictional units allocated, eight closures, eight reopenings, two referrals and four executed messages marked for later scheduling. Zero currently closed, three administratively resolved, zero underlying problems solved. All 47 cases fit one page. Six extensions produced 47 + 6 = 53 points. |
| Bound and navigate dependencies | [Four regression tests](../../tests/World.GOV.Tests/GovernmentObservabilityTests.cs) exercise a 12-decision scenario, replay, revoked findings, missing parents, forged citations, mismatched correlation, repeats, rejection, deferral, cycles, duplicate events and cases, reversed display order, unknown debt and inclusive limits of 64 depth, 32 children, 256 nodes and 100 cases. The browser followed cause and child controls offline and compared all 47 trace lengths with the published files. |
| Separate technical and fictional measures | Snapshot generation and revision identify the export. Event dates are explicitly simulated. Actual local timings below come from the browser harness and benchmark. No visitor telemetry, uptime estimate, queue inference or external dependency. |
| Protect history | Before and after SHA-256 checks matched 49 country files, 71 government files, 19 schemas, five workflows and six retained publication files. Denmark.NET matched HEAD after line-ending normalization. The compiler datasets for DK and DE remained byte-identical on both pins. |
| Preserve autonomous runtime | Rehydration, publication verification, fixed-time repeat exports, archive and state hash comparisons and offset-equivalent scheduler previews passed. No production state access, remote dispatch or deployment. |

## Verification environment and commands

Windows x64, .NET 10.0.15. Evidence under ignored `.artifacts/revision-5.13`. Reused the 5.6 local in-process WebAssembly and linker task overrides with shared compilation and automatic NuGet auditing off for the local build. Audited dependencies separately. Repository settings unchanged.

- `dotnet build World.GOV.sln -c Release -m:1` passed with zero warnings and errors (build.log).
- The filtered Release run passed all four new tests (final-target.log). The first full run passed before additional citation guards. A subsequent fixture assumed the first intelligence event had a finding and failed before testing the forged link. Selecting an actual finding corrected the test. An isolated test output also needed its project dependencies copied. The normal Release test output requires no extra setup.
- `dotnet test World.GOV.sln -c Release --no-build -m:1` passed 304 application tests including MCP and 16 analyzer tests on the final run, zero failures or skips. VSTest reported its private temporary directory fallback (test.log).
- `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` passed two countries, 22 incidents and 48 registered sources (validate.log).
- `dotnet list World.GOV.sln package --vulnerable --include-transitive --no-restore` reported no known vulnerable packages across nine projects after a network-enabled retry for sandbox DNS failure (audit.log).

### Browser and performance

Built a local Release Pages copy with revision 26 data, /World.GOV/ base, 404 fallback and matching compressed variants. Used [the browser harness](../../scripts/Test-InstitutionalPortal.mjs) on loopback with headless Edge 158.0.4370.61 after a sandbox startup timeout. WORLDGOV_BROWSER_CANONICAL_PAGES=1 passed 60 route samples per locale at 14 sizes, including government and historical journeys (final-regression.log). Added WORLDGOV_BROWSER_OPERATIONS=1 for the focused run against the copied snapshot (expanded.log).

English and Danish passed dashboard and trace checks at 14 sizes including 320 pixels and landscape, visible keyboard focus, Enter, event focus, offline navigation with zero new requests, case detail links and return navigation. Checked two synthetic partitions, a replacement publication without government data, partial Danish fallback, mismatched generation time, unsupported version, oversized manifest and successful retry. Both locale catalogs contained all 56 identified interface keys.

The existing WORLDGOV_BROWSER_CITIZEN and WORLDGOV_BROWSER_SANDBOX modes also passed both locales on the final Pages copy, including tab isolation, navigation, downloads, fallback and resource checks (citizen.log and sandbox.log).

| Locale | Government to dashboard | Dashboard to trace |
| --- | ---: | ---: |
| English | 161 ms | 229 ms |
| Danish | 194 ms | 195 ms |

Single samples include automation overhead. The four dashboard JSON files total 61,105 bytes before compression. The largest case file was 17,092 bytes. The two Brotli Web and Core assemblies total 295,182 bytes against 284,265 previously. Locales grew from 214,819 to 220,158 bytes. No physical device, screen reader or second browser engine was exercised.

An isolated Release x64 harness built a 256-node tree with 255 edges, maximum fan-out 32 and one 100-case window. After 20 warmups, 1,000 checked iterations took 615.51 ms with approximately 166,983 allocated bytes per iteration on the calling thread (measure.log). This excludes HTTP, deserialization and rendering.

### Recovery and deterministic publication

Copied archives passed canonical checks, restore and verification of 47 cases and 105 reports each. Two exports per pin at 2026-12-03T12:00:00Z matched across all 351 files. Compared with 5.12, only locales/index.json and manifest.json changed. All 261 government files matched. Archive and restored state hashes remained unchanged. Revision 26 dry runs at noon UTC and 13:00 +01:00 matched each other and the retained 5.3 control (final-verify.log, reconcile.log and integrity.log).

| Pin | Revision | Receipts | Restored SHA-256 |
| --- | ---: | ---: | --- |
| 7ff17d2 | 25 | 5 | fd49dae11a460c757c650ae00fd762dcae785d63de000d2a3e2954c08219218d |
| 0447661 | 26 | 6 | b1a72850856ebbd3ccacdf0834bac09a81e89cdc52cd0919db7fb351a7cfb888 |

### Scale

`dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll content benchmark --root .artifacts/revision-5.5/scale-source --fixture .artifacts/content-lab/large-4202`

The matched 200-country, 10,000-incident fixture produced 11,905 files and 73,701,249 bytes on both passes. SHA-256 comparisons with the 5.8 control, projection hash and compiler comparison hash passed (scale.log). Exports took 12.63 and 12.95 seconds with peak working sets of 248,610,816 and 261,439,488 bytes (benchmark.json). The prior repeat took 14.40 and 13.51 seconds. This measures the unchanged synthetic publication path. Filesystem caches and concurrent work were uncontrolled.

## Local portal follow-up

The Windows launcher encountered access denial on a staged graph. The local manifest still advertised a missing generation. A 250 ms open handle on the staged index reproduced a sharing failure in an isolated export. The exact process behind the original denial is unknown. [StaticSiteExporter](../../src/World.GOV.Tooling/StaticSiteExporter.cs) now compares the complete staged graph against an existing generation and keeps identical files in place. Windows move and cleanup operations retry transient access and sharing errors up to six times with 3.15 seconds of total backoff. Persistent failures still propagate.

The open-handle reproduction passed after the fix. The [regression test](../../tests/World.GOV.Tests/HistoricalGraphTests.cs) verifies reuse under an open reader and repair of same-length corruption. Release build passed, followed by 305 application and 16 analyzer tests with zero skips, complete validation and repeat exports from both copied pins. All 45 restored local graph files matched a clean export. The development server served the graph and membership bucket. After the test host released its DLLs, Start World.GOV.cmd with a temporary port and -NoBrowser built and exported successfully, served the advertised index and Operations Center shell, then the harness stopped it. Logs are under ignored `.artifacts/revision-5.13/portal-fix`.

## Remaining boundaries

The score is local to the selected page. Public records can omit actions, court proceedings and deferred work. No new disclosure is authorized. The v1 static host remains trusted. Proposed German relationships still await maintainer review. [Revision 5.14 handoff](revision-5.14-handoff.md) is planning only.
