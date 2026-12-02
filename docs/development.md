# Developing with a smaller catalog

Use the stable .NET 10 SDK required by `global.json`. [Dependency maintenance and framework migration](dependency-maintenance.md)

Start with the fixtures for changes to a loader, validator, view or shared contract. The minimal fixture has two invented countries, QAA and QAB. It includes a test implementation of `ICountryModule`, a data-only country, shared events, ancient and modern dates, a range, an uncertain date, sources, standards, pattern links and partial Danish translations. The existing engine generates an intelligence exchange between two fixture offices. The generated `fixture-periods.json` gives the expected period boundaries and incident links. The minimal profile also includes synthetic historical sidecars.

## Profiles

Run these commands from the repository root.

| What you are working on | Command or entry point |
|---|---|
| Minimal architecture fixture | `dotnet run --project src/World.GOV.Cli -- content generate minimal --seed 42` |
| Focused historical edit | `dotnet run --project src/World.GOV.Cli -- content validate-country DE` |
| Complete authored catalog | `dotnet run --project src/World.GOV.Cli -- validate` |
| Generated scale catalog | `dotnet run --project src/World.GOV.Cli -- content generate large --seed 42` |
| Local fictional government | `dotnet run --project src/World.GOV.Cli -- government scenario run intelligence-review --state .artifacts/development/demo.json --dry-run` |
| Local copy of a pinned canonical archive | `dotnet run --project src/World.GOV.Cli -- content check-canonical --archive .artifacts/canonical-copy` |

Focused validation loads the authored graph, validates every input file against its schema and checks global IDs. It runs incident semantics for the chosen country, including shared incidents. Sources and related incidents still resolve across the full graph. Run ordinary `validate` before submitting. That also checks all incident semantics and government references. CI uses ordinary `validate`.

For a quick regression run, use `dotnet test World.GOV.sln --filter "FullyQualifiedName~ContentFixtureTests|FullyQualifiedName~ContentPipelineTests"`. Run the full suite before review.

The canonical profile reads an existing archive and reports its revision, record counts, receipts and baselines. Point it at a local copy with `state.json` and its referenced `objects/` files. It checks hashes and schemas without running the scheduler or writing back to the snapshot. See the [operating guide](government-operations.md) for the existing archive format.

The minimal fixture includes synthetic historical sidecars for QAA and QAB. After generating seed 4202, check `history QAA --at 1400-05-01 --root .artifacts/content-lab/minimal-4202` and compare it with the year `1400`. For authored records and shareable portal links, use the [Historical Time Travel guide](historical-time-travel.md).

The same fixture drives the MCP subprocess walkthrough, including the default read-only mode and the opt-in staging lifecycle. Run `dotnet test World.GOV.sln -c Release --no-build --filter FullyQualifiedName~McpProcessTests` after the Release build for the MCP process checks. [MCP developer guide](mcp.md)

## Generate, inspect and benchmark

```powershell
dotnet build World.GOV.sln -c Release
$cli = 'src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll'
$fixture = dotnet $cli content generate minimal --seed 42
dotnet $cli content validate-fixture --fixture $fixture
dotnet $cli history QAA --root $fixture
dotnet $cli content benchmark --fixture $fixture
```

The generator takes a signed 32-bit seed. Each profile writes to a new directory under `.artifacts/content-lab`. To regenerate the same input, use the same seed in another checkout. The command refuses an existing output directory. Generated countries, incidents and source URLs are visibly synthetic. The regular exporter refuses a marked fixture, and production validation rejects generated country slugs or tags copied into the authored catalog.

| Profile | Countries | Incidents |
|---|---:|---:|
| `minimal` | 2 | 10 |
| `small` | 10 | 100 |
| `medium` | 50 | 1,000 |
| `large` | 200 | 10,000 |
| `extreme` | 200 | 50,000 |

The benchmark runs two passes in one process. The first includes JIT startup at each measured stage. The second benefits from JIT and filesystem caches. OS cache state is uncontrolled. Each pass writes to a fresh `published-*` directory within the fixture and prints stage times, counts and byte sizes. JSON file reads, parsing, schema evaluation and deserialization are measured separately for country manifests, incidents, source registries and historical sidecars. The archive and registry measurements use the small synthetic intelligence scenario. Archive or portal results across larger government-state datasets belong to the later scalability pass.

For browser measurements, publish the normal Blazor app locally and point the existing browser harness at a generated export path. Revision 4.5 uses seed 4202 with the small and large profiles. The harness serves uncompressed JSON on loopback. It reports logical responses, network transfers, transferred and decoded bytes, startup and meaningful content timings, route and filter timings, and the maximum renderer working set. A cold browser profile is followed by a warm reload with the HTTP cache enabled. OS caches are uncontrolled.

```powershell
dotnet publish src/World.GOV.Web -c Release -o .artifacts/scale-web
$env:WORLDGOV_BROWSER_SCALE_DATA = '<published directory from benchmark JSON>'
node scripts/Test-InstitutionalPortal.mjs .artifacts/scale-web/wwwroot '<Edge or Chromium executable>'
$env:WORLDGOV_BROWSER_CONSTRAINED = '1'
node scripts/Test-InstitutionalPortal.mjs .artifacts/scale-web/wwwroot '<Edge or Chromium executable>'
Remove-Item Env:WORLDGOV_BROWSER_SCALE_DATA
Remove-Item Env:WORLDGOV_BROWSER_CONSTRAINED
```

The standard run uses a 1440 × 900 viewport. The constrained run uses 390 × 844, 60 ms network latency, 15 Mbps down, 5 Mbps up and 2× CPU slowdown. Keep prior exports and use the same fixture inputs when comparing revisions. [Revision 4.5 measurements](specifications/revision-4.5-implementation.md#measurements)

The minimal fixture also includes a constitutional simulation linked to its synthetic period records. The [constitutional guide](constitutional-runtime.md) explains the reviewed scenarios and the local CLI.

## Verify the development server

Run the Release build and export before starting the HTTP smoke test. Use PowerShell 7.4 or later on Windows or Linux.

```powershell
dotnet build World.GOV.sln -c Release
dotnet run --project src/World.GOV.Cli -c Release --no-build -- export --output src/World.GOV.Web/wwwroot/data --build-status succeeded
pwsh -NoProfile -File scripts/Test-PortalDevServer.ps1
```

The test uses the launcher’s HTTP profile on a temporary loopback port and stops the server on exit.

The full browser regression suite expects the four institutional cases and their scheduled follow-up events. Use the [four-case demonstration instructions](institutional-dysfunction.md#reproducing-the-demonstration) to generate and publish that local fixture. Set `WORLDGOV_BROWSER_MEASURE=1` for the landing-page check on a canonical export. Use the publication verifier for canonical case and receipt coverage. Set `WORLDGOV_BROWSER_REV44_DATA` to a Revision 4.4 data directory and `WORLDGOV_BROWSER_LEGACY_DATA` to an export that predates the historical sidecars to exercise both compatibility paths. Without an older export the harness simulates an absent sidecar against the current data.

The [implementation tracker](specifications/implementation-tracker.md) records the current phase and links to previous measurements.
