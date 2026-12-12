# Revision 5.12. Constitutional Sandbox and Alternative History

**Implemented and verified locally, 12 December 2026** · [Master section 17](revision-5.0.md#17-revision-512---constitutional-sandbox-and-alternative-history) · [Intake](revision-5.12-handoff.md) · [Tracker](revision-5-tracker.md)

Started at 3f9c51a18c390c9b9d740e9d18ec639df7e6a550, clean worktree, SDK 10.0.404. [Revision 5.11](revision-5.11-implementation.md) recorded 311 passing tests. Scope covers the two browser experiences, shared pure rules, tests, bilingual text, documentation and planning for 5.13.

## Implementation and compatibility

[ADR 024](../architecture/ADR-024-constitutional-sandbox.md) explains the authority boundary and limits. [Visitor guide](../constitutional-sandbox.md) defines every assumption, ballot and seat count. The [sandbox](../../src/World.GOV.Web/Pages/ConstitutionalSandbox.razor) and [What If?](../../src/World.GOV.Web/Pages/WhatIf.razor) reuse [one branch component](../../src/World.GOV.Web/Components/ExperimentBranch.razor), GovernmentNavigation, the locale loader and constitutional outcome labels. What If? uses PublicationPage, HistoricalQuery, the bounded compiler loader and HistoricalCompilationResult including historical relationship evidence. A selected date identifies the reference. It never sets invented powers.

The original ConstitutionalRuntime retains DOJ integration in Tooling. Compared the extracted rules from MaximumSteps onward with HEAD after normalizing visibility and line endings. The logic matched. The five existing plans, legislative authority checks, historical inputs, schemas, archive formats, approvals, schedule keys, deduplication, public URLs and workflows remain unchanged. No new package, server or persisted simulation format.

## Acceptance evidence

| Requirement | Local evidence |
| --- | --- |
| Protect history | Run takes no historical object. The reference copies only validated selection metadata. Before and after hashes matched for 49 country files, 71 government files, 19 schemas, five workflows and six retained publication files. Denmark.NET matched HEAD after line-ending normalization. Browser evidence text remained unchanged through both runs. |
| Isolate branches | Different A and B confidence outcomes coexisted. Resetting B preserved A. The second tab began empty, ran a different B and left the first intact. Date and publication changes removed old results. No requests or browser storage changes during branch execution. |
| Replay and authority | [Five new tests](../../tests/World.GOV.Tests/ConstitutionalExperimentTests.cs) compared serialized replay for all 768 valid settings including both seeds. The other 256 bit combinations were rejected. Tested regional, legislative and judicial grants, seat shifts, succession conflict, failed quorum, expired authority, invalid seed and unknown command. |
| Bound execution and exports | Nine or twelve decisions per branch. Command thirteen, a third slot, malformed metadata and a limited snapshot were rejected. Both locales saved a 452-byte B configuration matching the rendered bytes with a counterfactual marker, version, slot, publication ID, country, exact date and settings. Maximum 2,048 bytes. |
| Preserve uncertainty | Exact-date DK reference opened with sources. BCE selection -0600 displayed the coverage notice. Unit test retained precision and possible gap in the export. Year zero blocked experiments. The compiler continues to display evidence status, uncertainty, source titles and disputed interpretations where recorded. |
| Distinguish history and fiction | Historical reference has its own column. Both fictional configurations, status summaries, every decision and downloads identify counterfactuals. English and Danish browser tests inspected every audit label and the opposite outcomes. No governance score or prediction. |

## Verification

Windows x64, .NET 10.0.15. Logs under ignored `.artifacts/revision-5.12`. Reused the 5.6 local in-process WebAssembly and linker task overrides, disabled shared compilation and automatic NuGet auditing locally, and checked advisories separately. Repository settings unchanged.

- `dotnet build World.GOV.sln -c Release -m:1` passed with zero warnings and errors (build.log). An intermediate rebuild overlapped an active test host and encountered locked DLLs. Repeated sequentially after it exited.
- `dotnet test tests/World.GOV.Tests -c Release --no-build --filter FullyQualifiedName~ConstitutionalExperimentTests` passed five tests (target.log). `dotnet test World.GOV.sln -c Release --no-build -m:1` passed 300 application tests including MCP and 16 analyzer tests, zero skips on both full runs (first-test.log and test.log). VSTest reported its private temporary directory fallback.
- `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` passed two countries, 22 incidents and 48 registered sources (validate.log).
- `dotnet list World.GOV.sln package --vulnerable --include-transitive --no-restore` reported no known vulnerable packages in nine projects after a network-enabled retry for sandbox DNS failure (audit.log).

### Browser and performance

Built a local Release Pages copy with revision 26 data, /World.GOV/ base, 404 fallback and matching compressed variants. Used Node zlib for the shell after the Python environment lacked Brotli. Ran [the harness](../../scripts/Test-InstitutionalPortal.mjs) on loopback with headless Edge 158.0.4370.61, WORLDGOV_BROWSER_CANONICAL_PAGES=1 and WORLDGOV_BROWSER_SANDBOX=1 for focused checks (browser.log). Verified Enter activation, visible focus, result focus, 14 layouts including 320 pixels and landscape, direct routes, partial Danish fallback, missing dataset, failed compiler request and retry. A replacement manifest removed the old audit. Replayed a second B with all remaining switches including failed quorum and ranked succession.

| Locale | Navigate from sandbox, select date and open comparison | Run A and configure and run B |
| --- | ---: | ---: |
| English | 556 ms | 149 ms |
| Danish | 489 ms | 102 ms |

The standard canonical Pages run passed 60 route samples per locale at 14 sizes, including history, museum and government journeys (regression.log). WORLDGOV_BROWSER_CITIZEN=1 also passed both eleven-step permit journeys, tab isolation and downloads (citizen.log). All 50 directly identified interface keys were present in both catalogs.

Single samples include automation overhead. The active Brotli Core and Web assemblies together grew from 267,898 to 284,265 bytes. The revision 26 locale payload grew from 206,399 to 214,819 bytes. No physical device, screen reader or second engine was exercised.

### Recovery and deterministic publication

Copied pins passed canonical checks, restore, verification of all 47 cases and 105 reports, and two byte-identical exports each at 2026-12-03T12:00:00Z (verify.log). Relative to 5.11 only locales/index.json and manifest.json changed among 351 files per pin. All 261 government files matched. Archive copies and restored states retained their hashes. Revision 26 tick previews at noon UTC and 13:00 +01:00 matched each other and the retained 5.3 control.

| Pin | Revision | Receipts | Restored SHA-256 |
| --- | ---: | ---: | --- |
| 7ff17d2 | 25 | 5 | fd49dae11a460c757c650ae00fd762dcae785d63de000d2a3e2954c08219218d |
| 0447661 | 26 | 6 | b1a72850856ebbd3ccacdf0834bac09a81e89cdc52cd0919db7fb351a7cfb888 |

Revision 26 historical compiler SHA-256 values matched the original DK `720ef9b70675233a577b2eacd8aaf2d41e15c647e88d12e3368e2eb88826dc3f` and DE `0d0bb7c83b4e56fbe86d29c83f3f4c068bc2dde8efcec3316d5ea86bbede43cb` (baseline.json and integrity.log).

### Scale

```powershell
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll content benchmark --root .artifacts/revision-5.5/scale-source --fixture .artifacts/content-lab/large-4202
```

The matched seed 4202 fixture contains 200 countries and 10,000 incidents. Both passes matched the 5.8 control across 11,905 files by SHA-256, 73,701,249 bytes, historical projection and compiler comparison hashes (scale.log). Exports took 14.40 and 13.51 seconds, with peak working sets of 251,428,864 and 258,826,240 bytes (benchmark.json). The prior repeat took 13.69 and 14.10 seconds. Concurrent verification and filesystem caches were uncontrolled. The benchmark measures synthetic publication separately from the browser workload.

## Remaining boundaries

The visitor cannot import a charter or resume a session. The text export uses fixed English technical keys. Tabs have independent resource limits. Reference metadata relies on the existing static publication trust model. The proposed German relationships remain pending editorial review. No production writes, workflow dispatch, deployment or hosted changes. [Revision 5.13 handoff](revision-5.13-handoff.md) is planning only.
