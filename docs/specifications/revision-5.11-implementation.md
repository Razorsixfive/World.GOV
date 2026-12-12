# Revision 5.11. Interactive Citizen Portal

**Implemented and verified locally, 12 December 2026** · [Master section 16](revision-5.0.md#16-revision-511---interactive-citizen-portal) · [Intake](revision-5.11-handoff.md) · [Tracker](revision-5-tracker.md)

## Scope and compatibility

Started at bb175cec7432c72366425473eade8a78225533c9 with a clean worktree, SDK 10.0.404 and 307 tests recorded by [5.10](revision-5.10-implementation.md). The [service guide](../citizen-portal.md) describes the building permit, complaint and appeal. [ADR 023](../architecture/ADR-023-citizen-portal.md) records isolation and limits.

The [new route](../../src/World.GOV.Web/Pages/CitizenPortal.razor) uses GovernmentNavigation, the existing manifest and locale loader and page-local [Core transitions](../../src/World.GOV.Core/CitizenSession.cs). [InstitutionalOperations](../../src/World.GOV.Tooling/InstitutionalOperations.cs) and the visitor share [APP-001 rules](../../src/World.GOV.Core/CitizenApplication.cs). The autonomous scenario retains its closed counter and official service return. Only the visitor can obtain the provisional certificate and complete this permit. There are no changes to historical inputs, schemas, archive formats, agency definitions, public case URLs, scheduler keys, approvals, workflows or packages.

## Acceptance evidence

| Requirement | Verification |
| --- | --- |
| Complete a real process in the fictional model | [Four Core tests](../../tests/World.GOV.Tests/CitizenSessionTests.cs) enumerate all three paths. Early referral takes six actions, referral after extension takes eight and exhaustion followed by complaint and appeal takes eleven. All end in approval. Edge completed the longest path in both languages. |
| Use shared behavior | The reciprocal certificates block filing progress. Two failures close intake. The existing institutional review test checks each fee, original findings, complaint counts and service return. New tests reject premature submission, verify the one-year extension, compare ordered replay and end at 84.01. |
| Isolate sessions and avoid personal data | Two concurrent tabs progressed independently. No input fields, network requests or changes to local or session storage were observed during the journey. Reset removed the downloads. Reload and back navigation returned to filing. The 120 input files hashed under the authored roots matched before and after. |
| Bound repeated work | Tests reject invalid actions, stale revisions, duplicate payments and commands after completion. Edge double-click simulation produced one charge and one receipt. No case exceeds eleven receipts. A synthetic oversized translation suppressed the download with an accessible alert. |
| Identify fictional documents | Edge saved both text files in a temporary profile and compared their bytes to the rendered links. Each starts with WORLD.GOV · FICTION · SIM-APP-001. The permit only appears after approval. The case contains eleven numbered entries on the longest path. |

## Local verification

Windows x64, .NET 10.0.15. Logs are in ignored `.artifacts/revision-5.11`. Used the retained Revision 5.6 in-process WebAssembly and linker task overrides, disabled shared compilation and automatic restore auditing locally, and ran the advisory check separately. Repository build settings remain unchanged.

- `dotnet build World.GOV.sln -c Release -m:1` passed with zero warnings and errors (build.log).
- `dotnet test tests/World.GOV.Tests -c Release --no-build --filter FullyQualifiedName~CitizenSessionTests` passed all four (target.log). `dotnet test World.GOV.sln -c Release --no-build -m:1` passed 295 application tests including MCP and 16 analyzer tests with zero skips. VSTest used its private temporary directory fallback (test.log).
- `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` passed for two countries, 22 incidents and 48 registered sources (validate.log).
- `dotnet list World.GOV.sln package --vulnerable --include-transitive --no-restore` found no known vulnerable packages across nine projects after retrying outside the sandbox when NuGet DNS failed (audit.log).

### Browser and resources

Built an isolated Release Pages copy with revision 26 data, the /World.GOV/ base, compressed shell variants and matching 404 fallback. Used headless Edge 158.0.4370.61 on loopback outside the sandbox after a browser startup timeout. [Browser harness](../../scripts/Test-InstitutionalPortal.mjs) with WORLDGOV_BROWSER_CANONICAL_PAGES=1 passed 60 route samples per language at 14 sizes, including existing case navigation and failure fixtures (regression.log). For the focused run set WORLDGOV_BROWSER_CITIZEN=1 as well. Keyboard activation, visible focus, status focus, 14 layouts including 320 pixels and landscape, direct routing and partial Danish fallback passed (browser.log).

| Language | Startup including locale selection | Eleven interactions | Case bytes | Permit bytes |
| --- | ---: | ---: | ---: | ---: |
| English | 1,307 ms | 302 ms | 2,130 | 173 |
| Danish | 632 ms | 264 ms | 2,088 | 160 |

Single samples include harness overhead. Danish followed English in the same profile. No physical device, screen reader, other browser engine or live deployment was tested. The reference repeats across sessions. There is no resume, real payment, remote case lookup or cross-tab resource manager.

### Archive and export compatibility

Copied pins passed `content check-canonical`, restore, complete publication verification and two identical fixed-time exports per pin at 2026-12-03T12:00:00Z (archives.log, integrity.log). Each restored 47 cases and 105 reports. Against the 5.8 control, 349 of 351 files matched per pin including all 261 government files. Only locales/index.json and manifest.json changed. The revision 26 locale payload grew from 198,274 to 206,399 bytes. Both source copies and restored states retained their hashes. Revision 26 tick dry runs at noon UTC and 13:00 +01:00 matched each other and the retained 5.3 control.

| Pin | Revision | Receipts | Restored SHA-256 |
| --- | ---: | ---: | --- |
| 7ff17d2 | 25 | 5 | fd49dae11a460c757c650ae00fd762dcae785d63de000d2a3e2954c08219218d |
| 0447661 | 26 | 6 | b1a72850856ebbd3ccacdf0834bac09a81e89cdc52cd0919db7fb351a7cfb888 |

### Scale and limitations

The first two benchmark selections resolved to an older root fixture (68,475,941 bytes) and failed comparison with the 5.8 control. Merely changing the working directory still selected the repository root. Used the explicit matched fixture for the actual comparison.

```powershell
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll content benchmark --root .artifacts/revision-5.5/scale-source --fixture .artifacts/content-lab/large-4202
```

With 200 countries and 10,000 incidents, both passes matched the retained 5.8 SHA-256 values across all 11,905 files, 73,701,249 bytes, the historical projection and compiler comparison (scale.json, scale.log). Export took 16.99 and 12.98 seconds during concurrent checks. A repeat took 13.69 and 14.10 seconds (repeat.json). These were slower than the 9.84 and 9.91 seconds reported in 5.10.

To check that timing difference, built the original CLI, Core and Tooling from a local git archive of bb175cec in an isolated directory. The baseline exported the same fixture in 11.70 and 11.84 seconds. The current build took 12.14 and 11.66 seconds (control-benchmark.json, paired.json). The first pass was slower and the second faster. Byte totals and both historical hashes matched. These short runs show no consistent slowdown attributable to the portal. Machine load and filesystem caches were uncontrolled.

Local documentation links, JSON parsing, script syntax and whitespace checks passed. The proposed German relationships remain pending editorial review. No production writes, workflow dispatch, deployment or hosted changes. The [Revision 5.12 architectural and implementation handoff](revision-5.12-handoff.md) is planning only.
