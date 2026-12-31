# Developing with a smaller catalog

For the combined DK and DE 2.0.0 candidate use the [Revision 6.24 rehearsal](ecosystem-release.md#revision-624-activation-queue). The 1.0.0 examples below require the original German snapshot. Never point an archived lock at the expanded checkout.

The Museum links to `history/library` when the export advertises `civilizational-library.json`. Check `?id=ACH-DK-SUFFRAGE` and `?id=CDP-FIRST-USE`. [Contract and resource limits](architecture/ADR-019-civilizational-library.md)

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
| Local fictional federation | `dotnet run --project src/World.GOV.Cli -- federation demo --seed 4202` |
| Local copy of a pinned canonical archive | `dotnet run --project src/World.GOV.Cli -- content check-canonical --archive .artifacts/canonical-copy` |

Focused validation loads the authored graph, validates every input file against its schema and checks global IDs. It runs incident semantics for the chosen country, including shared incidents. Sources and related incidents still resolve across the full graph. Run ordinary `validate` before submitting. That also checks all incident semantics and government references. CI uses ordinary `validate`.

For a quick regression run, use `dotnet test World.GOV.sln --filter "FullyQualifiedName~ContentFixtureTests|FullyQualifiedName~ContentPipelineTests"`. Run the full suite before review.

The canonical profile reads an existing archive and reports its revision, record counts, receipts and baselines. Point it at a local copy with `state.json` and its referenced `objects/` files. It checks hashes and schemas without running the scheduler or writing back to the snapshot. See the [operating guide](government-operations.md) for the existing archive format.

The minimal fixture includes synthetic historical sidecars for QAA and QAB. After generating seed 4202, check `history QAA --at 1400-05-01 --root .artifacts/content-lab/minimal-4202` and compare it with the year `1400`. For authored records and shareable portal links, use the [Historical Time Travel guide](historical-time-travel.md).

The same fixture drives the MCP subprocess walkthrough, including the default read-only mode and the opt-in staging lifecycle. Run `dotnet test World.GOV.sln -c Release --no-build --filter FullyQualifiedName~McpProcessTests` after the Release build for the MCP process checks. [MCP developer guide](mcp.md)

Generated fixtures include synthetic historical relationships. Query `graph Institution:QAA-ENTITY-FIXTURE-OFFICE --depth 2 --reviewed-only --root <fixture>` to inspect evidence and a cycle. The large and extreme profiles add a dense 44-node component with multiple root pages. The existing `content benchmark` includes graph index time, partition counts and bytes, and bounded direct, deep and dense probes. The scale browser harness measures the graph route and exercises pagination and filters when these datasets are present. [Historical relationships](historical-relationships.md)

Run `compile QAA --at 1400-05-01 --root <fixture>` and `diff QAA@0900 QAA@1400-05-01 --root <fixture>` to inspect the compiler contract. The fixture benchmark reports compiler partition bytes, read time, comparison time, a digest across all selections and the densest country dependency query. The scale browser run checks that a same-country comparison loads one compiler input and that paging the relationship section makes no additional data requests. [Historical Compiler guide](historical-compiler.md)

The seed 4202 federation command constructs two independent synthetic inventories and reviews in memory. Its output records consent, message outcomes and detached government audits. [Federation walkthrough](federation.md)

Run `dotnet test tests/World.GOV.Analyzers.Tests -c Release` for the optional compiler diagnostic. After restoring the solution, run `pwsh -NoProfile -File scripts/Test-AnalyzerPackage.ps1` to pack the analyzer and build the packaged sample from a local-only feed. The script retains the package and compiler logs under `.artifacts/analyzer-package`. [Analyzer guide](../src/World.GOV.Analyzers/README.md)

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

The benchmark runs two passes in one process. The first includes JIT startup at each measured stage. The second benefits from JIT and filesystem caches. Each pass writes to a fresh `published-*` directory within the fixture and prints stage times, counts and byte sizes. JSON file reads, parsing, schema evaluation and deserialization are measured separately for country manifests, incidents, source registries and historical sidecars. The benchmark also exercises duplicate detection through the real validator and runs as-of queries against countries with and without sidecars. Regenerate in a fresh source copy for the current fixture distribution. Keep older fixture directories for matched comparisons.

## Measure government archives, federation and MCP

Use a fresh seed 4202 minimal fixture for independent government workloads. The commands reuse the real state schema, archive codec, scheduler and publication verifier. The `boundary` run checks fail-closed behavior against a previous backup below the fixture directory. Each separately invoked workload starts a new process. [Measurements and verification](specifications/revision-4.11-implementation.md)

```powershell
$cli = 'src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll'
$fixture = dotnet $cli content generate minimal --seed 4202
foreach ($workload in 'minimal','cases','reports','audit','pending','agencies','receipts','large','boundary') {
    dotnet $cli content benchmark-government $workload --fixture $fixture
}
dotnet $cli content benchmark-constitutions
dotnet $cli federation benchmark --seed 4202
node scripts/Test-McpScale.mjs src/World.GOV.Mcp/bin/Release/net10.0/World.GOV.Mcp.dll .artifacts/content-lab/large-4202
```

The [research workflow](historical-research.md) uses the same process tests. The scale harness also checks deep claim pagination, the last coverage page, missing citations and report discovery. Research timings are written to stderr.

The MCP harness uses three fresh stdio child processes per selected profile. It reports startup, discovery, shallow and deep search, review and preview timings, wire bytes, peak child memory and rejection codes. Run it against each generated small, medium and large fixture. The small profile also checks an edit and restart in a temporary copy. Large local runs benefit from testing one workload at a time.

## Measure browser data delivery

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

The standard run uses a 1440 × 900 viewport. The constrained run uses 390 × 844, 60 ms network latency, 15 Mbps down, 5 Mbps up and 2× CPU slowdown. Keep prior exports and use the same fixture inputs when comparing revisions. The harness asserts route dependencies and records the manifest freshness request on navigation. Point it at a large government benchmark export to check that Cases and Reports fetch the next 100-record page on demand. [Revision 4.11 measurements](specifications/revision-4.11-implementation.md#browser-and-geography)

For the Historical Museum, the scale harness measures the landing, a dated institutional diagram, the timeline, the geography list and a cross-country comparison. It checks that section changes reuse the selected compiler inputs and that the sourced geography list can be read without loading a map. [Museum measurements](specifications/revision-5.4-implementation.md#performance)

For the [fictional register](fictional-register.md), run `dotnet test tests/World.GOV.Tests -c Release --filter FullyQualifiedName~FictionalRegister`. The authored browser journey checks both languages, keyboard navigation, legacy absence and retry. The large fixture measures the optional feature absent.

The fixture profiles include one synthetic historical postmortem per country. Use the same browser harness to measure the directory, a report, the added comparison, and opening the fictional response. The QAA report exercises a disputed relationship, competing accounts, a missing impact measurement and a fictional pattern link. [Postmortem measurements](specifications/revision-5.5-implementation.md#performance)

The minimal fixture also includes a constitutional simulation linked to its synthetic period records. The [constitutional guide](constitutional-runtime.md) explains the reviewed scenarios and the local CLI.

## Verify the development server

Run the Release build and export before starting the HTTP smoke test. Use PowerShell 7.4 or later on Windows or Linux.

```powershell
dotnet build World.GOV.sln -c Release
dotnet run --project src/World.GOV.Cli -c Release --no-build -- export --output src/World.GOV.Web/wwwroot/data --build-status succeeded
pwsh -NoProfile -File scripts/Test-PortalDevServer.ps1
```

The test uses the launcher's HTTP profile on a temporary loopback port and stops the server on exit. Both the test and launcher run the web build after the export so the development server's static asset manifest includes the generated datasets.

For Revision 4.8 exports it also checks the direct registry link, the optional registry index, the shape file and the local renderer. The Release validator checks the geography inputs and payload limits. For the seed 4202 fixture, generate a fresh copy under a separate checkout root to include the synthetic shapes and registry mappings. [Territorial Registry guide](territorial-registry.md)

The [implementation tracker](specifications/implementation-tracker.md) records the current phase and links to previous measurements.

## Rehearse a Pages release

Use a fresh source copy and the [production recovery guide](government-release.md#6-existing-installations-and-rollback). Restore, build and test in Release, then run complete authored validation. In an isolated copy, `scripts/Publish-Release.ps1` packages a historical-only site for a root-path static host. `scripts/Test-GovernmentRelease.ps1` separately rehearses dormant initialization, portable backup, restore and Pages publication.

For the canonical rehearsal, read the current and previous trusted archive pins into separate local directories, each with its complete `state.json` and `objects/` tree. Use `content check-canonical --archive` and `government state restore --archive ... --state ...` with a fresh destination for each. Set `SOURCE_DATE_EPOCH` to the same fixed UTC second for both passes. Export with `export --government-state ... --output src/World.GOV.Web/wwwroot/data --build-status succeeded` after the Release gates pass. Publish the web project with `dotnet publish src/World.GOV.Web -c Release --no-restore -o .artifacts/web`. Set the entry point's base href to `/World.GOV/` and copy it to `404.html` in the published `wwwroot`. Run `government verify-publication --state ... --data .artifacts/web/wwwroot/data` against the same restored state.

To match GitHub's source links, set `GITHUB_REPOSITORY` and `GITHUB_REF_NAME` to the intended public repository and branch for the export. When rewriting the base href, remove the SDK's generated `index.html.br` and `index.html.gz` from the published directory so the rewritten entry point is used for every request.

Set `WORLDGOV_BROWSER_CANONICAL_PAGES=1` for `node scripts/Test-InstitutionalPortal.mjs .artifacts/web/wwwroot '<Edge or Chromium executable>'`. The harness serves the published fallback on deep links, resolves case links from the canonical export, and follows the historical and fictional government paths in both locales. Clear that variable for the separately prepared four-case demonstration described in the [institutional examples](institutional-dysfunction.md#reproducing-the-demonstration). Use the prior export directories with `WORLDGOV_BROWSER_REV44_DATA` and `WORLDGOV_BROWSER_LEGACY_DATA` for compatibility checks.

The Revision 4.13 canonical journey checks the Bornholmer Straße incident from Germany's country page, the incident search and the German timeline. It covers its source links, related incident, optional translation fallback and appearance on the documented date in the historical comparison. The same cutoff can be inspected with `historical compare DE --from 1989-11-08 --to 1989-11-09`. [Final verification report](specifications/revision-4.13-implementation.md)

## Portal navigation

Historical records also owns `studio` and `community`. The [Community Hub](community-recognition.md) always has contribution guidance and the constitutional position. Numerical profiles require a separate reviewed preview. The fictional government service stays at `government/community`.

[ADR-031](architecture/ADR-031-portal-navigation.md) describes the shared menu and breadcrumb decision. Edit [PortalNavigation.cs](../src/World.GOV.Web/Services/PortalNavigation.cs) and [MainLayout.razor](../src/World.GOV.Web/Layout/MainLayout.razor) together when changing hierarchy. Keep relative paths without a leading slash for Pages. Each menu destination has one owner. Add both source and Danish labels, keep technical English explicit, and use the existing capability checks for optional data. Keep view-specific filters, paging and return links in the page.

| Header area | Public routes and context |
| --- | --- |
| Overview and About | Root and `about`. The tour at `start` is also in Historical records. Unmatched URLs use the existing not-found view. |
| Historical records | Incidents and incident detail, countries and country detail, territorial registry, timeline, museum, historical state, graph, compiler, postmortems and library. Keep evidence, uncertainty and fictional responses separate. |
| Government | Dashboard, status, executive and agencies. Operations includes cases, trace, activity, investigations, deadlines and the bug tracker. Governance includes constitutional scenarios, sandbox, What If, revolutions and patterns. Services includes citizen, jobs and community. Economy covers budgets, reports and transparency. Public affairs includes press, Gazette and news. Agency, case, report and document detail link to their collections. |
| Developer | Engineering, standards and build. Engineering links to architecture, API, SDK and administrative patterns. About contains contribution and correction guidance. Preserve the recorded measurement pin and date. |

Keep navigation in source order. The primary panel switches at 820 px. Tab and Shift+Tab move among native controls, Enter or Space toggles a disclosure and Escape returns focus to its button. A second Escape closes the mobile navigation. Selecting a route closes the menus. The skip link and route focus target main content.

After the Pages rehearsal above, run the standard browser harness, then repeat with the focused navigation mode. Use the same published directory, canonical setting and Chromium executable. The focused run expects the complete authored publication. Remove the mode before other journeys.

~~~powershell
$env:WORLDGOV_BROWSER_NAVIGATION = '1'
node scripts/Test-InstitutionalPortal.mjs .artifacts/web/wwwroot '<Chromium executable>'
Remove-Item Env:WORLDGOV_BROWSER_NAVIGATION
~~~

Check both languages, narrow and landscape widths, focus return, back/forward navigation, missing datasets and URL privacy. Extend NavigationTests and the dedicated journey when adding destinations or changing the authored link count. [5.19 evidence](specifications/revision-5.19-implementation.md)

## Local editorial selection

By default validate and export use the complete engine references without any sibling checkout. For the [6.2 trial](architecture/ADR-032-editorial-selection.md), build Release and run from World.GOV with the independently verified 1.0.0 bytes.

```sh
dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate --root . --content-root ../World.GOV.Content --content-sha256 f19b46497ef6797d231ebc701946ad8cabba1bd410a70987a848d87666e384e4
dotnet run --project src/World.GOV.Cli -c Release --no-build -- export --root . --content-root ../World.GOV.Content --content-sha256 f19b46497ef6797d231ebc701946ad8cabba1bd410a70987a848d87666e384e4 --output .artifacts/editorial-trial
```

Both roots resolve from the calling directory. Absolute paths work. Output resolves under the engine and must be new for a selection. Use an isolated restored state file for a populated local comparison. Do not select external data in production jobs. Drop both content options and choose a fresh output directory to recover the offline baseline. A changed version or byte requires new independent review and a fresh digest.

## Local content packs

Build Release as above. The [format and trust decision](architecture/ADR-033-content-packs.md) covers the single DE slot. This local trial uses a detached [descriptor](specifications/revision-6.3-pack.json). Keep the independently reviewed raw descriptor SHA-256 separate from the 6.2 inventory digest. Here is a PowerShell 7 session from the engine directory.

```powershell
$cli = 'src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll'
$source = @('--source', '../World.GOV.Content', '--descriptor', 'docs/specifications/revision-6.3-pack.json')
$pin = '2b9658febbedde0ef20178bbf45d2065c1a00e1d914e15c08d6e399b1a5c4cb0'
$store = [IO.Directory]::CreateTempSubdirectory('worldgov-packs-').FullName
$selection = @('--pack-store', $store, '--pack-sha256', $pin)
dotnet $cli content packs inspect @source
dotnet $cli content packs validate @source --pack-sha256 $pin
dotnet $cli content packs install @source @selection
dotnet $cli content packs list --pack-store $store
dotnet $cli content packs enable @selection
dotnet $cli content packs status --pack-store $store
dotnet $cli validate @selection
dotnet $cli export @selection --output .artifacts/pack-trial
dotnet $cli content packs disable @selection
dotnet $cli validate
```

On Linux use a private directory from `mktemp -d "${TMPDIR:-/tmp}/worldgov-packs-XXXXXXXX"` and the same CLI arguments. Stop on any nonzero exit. Source, descriptor and store resolve from the calling directory. Add `--root PATH` for a separate engine. Export requires a fresh destination below that engine. Re-enable with the same pair even after disconnecting the source. Store paths are disposable and may be cleared by the OS. Preserve independent reviewed bytes and pins outside temporary storage. Reinstall into a fresh slot after loss, damage or interruption.

For development copy the descriptor outside the source, update VERSION and version together, recompute each raw file hash and record provenance and license. Use revision `local` and commit `null`. Inspect reports the resulting descriptor digest. Obtain independent review before treating it as a trusted pin. No data pack is implicitly enabled. Omit both options to recover the offline references. Do not mix with 6.2 selection or use these options in production.

For MCP draft staging supply repeated `--protected-root ABSOLUTE_DIRECTORY` after `--draft-staging PATH` for each separate Content, experiment, archive, state, cache and output root, including empty locations with custom names. Up to 16 existing plain directories are supported. Reserve those roots before launch and restart when changing the layout. No pack commands are exposed over MCP.

## Locked content profiles

Read [ADR 034](architecture/ADR-034-content-profiles.md) for graph rules, budgets and recovery. The [development example](specifications/revision-6.4-profile.json) selects the local Content 1.0.0 review copy. Its collection checks two incident references across a transitive dependency. Use a private, quiescent workspace. Start in the engine after a Release build. Use a byte-preserving shell such as PowerShell 7.4 or newer and a new filename on every resolution.

```powershell
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$cli = 'src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll'
$selection = @('--profile', 'development', '--plan', 'docs/specifications/revision-6.4-profile.json',
    '--source', '../World.GOV.Content', '--descriptor', 'docs/specifications/revision-6.3-pack.json')
$id = [guid]::NewGuid().ToString('N')
$lock = ".artifacts/$id.content.lock.json"
New-Item -ItemType Directory -Force .artifacts | Out-Null
dotnet $cli content profiles resolve @selection > $lock
Get-FileHash $lock
dotnet $cli content profiles validate @selection --lock $lock
dotnet $cli content profiles export @selection --lock $lock --output ".artifacts/preview-$id"
```

Use the [production rehearsal](specifications/revision-6.4-production.json) by replacing the selection with @('--profile', 'production', '--plan', 'docs/specifications/revision-6.4-production.json') and starting with a fresh ID. To check a local reference composition, copy that plan, set profile to reference and pass the same name on the command line. To try uncommitted DE edits, follow the detached descriptor steps above, update descriptorSha256, version and dependency constraints in your own development plan, then capture a new lock. Keep all prior inputs. Inspect the complete diff before accepting a new pin.

Resolve emits bytes only. Keep the final LF and use binary storage or Git eol=lf. Never redirect over a working lock. Validate and export always need the plan, separate profile name, exact lock and any override inputs. Paths are caller-relative except output, a fresh direct child of the engine .artifacts directory with ASCII letters, digits, hyphens or underscores. Export also accepts --government-state for an isolated restored copy and --build-status for local comparisons. Use the same engine, government configuration, build metadata, clock and state across runs. Keep state, government operations and publication outside profile resolution. A failed check leaves earlier selections and exports usable.

## Offline pack migration and recovery

Use a private local checkout and the reviewed development inputs from [locked content profiles](#locked-content-profiles). Keep the previous engine build, configuration, source tree, descriptor, plan, exact lock and report together in independent protected storage. Temporary directories can disappear. See [ADR 035](architecture/ADR-035-content-migration.md) for limits and interrupted writes.

```powershell
$old = @('--source', '../World.GOV.Content', '--descriptor', 'docs/specifications/revision-6.3-pack.json',
    '--plan', 'docs/specifications/revision-6.4-profile.json', '--lock', $lock)
dotnet $cli content migrations list
$review = dotnet $cli content migrations dry-run @old | ConvertFrom-Json
$review | ConvertTo-Json -Depth 8
```

Check the version, original lock, inventory and expected changes against independent pins. Stop for unexpected changes. Save the reviewed backup digest separately. An empty change list needs no apply. For the reviewed 1 → 2 path run the following in the same shell.

```powershell
$store = [IO.Directory]::CreateTempSubdirectory('worldgov-packs-').FullName
dotnet $cli content migrations apply @old --pack-store $store --backup-sha256 $review.backupSha256
$view = @('--profile', 'development', '--source', "$store/view/data",
    '--descriptor', "$store/view/pack.json", '--plan', "$store/view/plan.json")
$proposal = Join-Path $store 'proposed.lock'
dotnet $cli content profiles resolve @view > $proposal
Get-FileHash $proposal
dotnet $cli content profiles validate @view --lock $proposal
```

Compare the two locks. Only selection.descriptorSha256 may change. Review the new schema map, verify unchanged source bytes, then compare local exports using the same build and state pins. Keep the proposal separate from any approved lock. The old selection remains usable throughout.

To recover, stop other writers. Use the complete backup and its independently saved digest, even if the view is missing. Restore into a fresh private directory. Use the previous compatible engine and original lock for subsequent reads. For a 6.4 rollback run the restore command with 6.5 first.

```powershell
$b = Join-Path $store 'backup'
$recovery = [IO.Directory]::CreateTempSubdirectory('worldgov-packs-').FullName
dotnet $cli content migrations restore --source "$b/data" --descriptor "$b/pack.json" --plan "$b/plan.json" --lock "$b/content.lock.json" --pack-store $recovery --backup-sha256 $review.backupSha256
$r = Join-Path $recovery 'restored'
dotnet $cli content profiles validate --profile development --source "$r/data" --descriptor "$r/pack.json" --plan "$r/plan.json" --lock "$r/content.lock.json"
```

If any check fails, retain all evidence, return to the original reviewed inputs or omit selection entirely for the engine pair. Never repair a mismatch by regenerating the old lock. Never pass a migration directory as an installation slot.

## Cross-repository rehearsal

Use [ADR 036](architecture/ADR-036-release-governance.md) and the [pinned example](../scripts/rehearsal/proposal.json). Run Python 3.11+ in isolated mode from a trusted copy of this engine's tooling on Windows or Linux with SDK 10.0.404. Use an offline local NuGet feed containing the pinned CLI dependencies. Keep the runner and feed outside all contributed trees. Use a disposable account without secrets, trusted working directory and PATH, no network and private local scratch. This is a local procedure. There is no workflow dispatch.

1. Recover independently retained source snapshots as plain files, without .git, ignored files or build outputs. Verify immutable Git revisions at acquisition and retain those attestations. Preserve checkout bytes including mixed line endings. A fresh clone or Git archive may differ. The exact candidate engine snapshot predates this runner. Keep its docs, plan and descriptor. The earlier engine uses its own snapshot. Keep the previous Content snapshot even though both versions here use the same Content commit.
2. Obtain the active proposal digest separately from the review owner. The example below is frozen for local reproduction only. Never read a current approval or a ref from submitted data. Check revocations before every run. When changing a pin, preserve the old bundle, inspect the complete data and rights diff, resolve into a fresh lock with the commands above, then independently review the proposal, expected output hashes and trusted runner pin. Never update hashes to bypass a failing comparison.
3. Use a fresh direct child of a private scratch directory for each job. The archive parent contains 25, 26, 72 and 73, each with its own archive directory copied from the retained recovery fixtures. Validation needs neither archives nor a sibling repository after materialization.

```powershell
# Replace the example paths with the retained private copies.
$base = 'C:/review'
$engine = 'fc953b43d9c913e06b32c27cfaca3b26dcb6b084'
$previous = '12882d3cfc8ee2e09454e08c2cd71460606a8f50'
$common = @('--active','0e29806eff6ca9c4a9bcbf490c8d3aec7fd674fef13546d9f54f40f6981039a1',
    '--content','47db485413cd8be3376a1e21401e7f2906f680c2',
    '--data',"$base/content",'--feed',"$base/feed")
$current = @('--engine',$engine,'--source',"$base/source")
$runner = 'scripts/rehearse_content.py'
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true  # PowerShell 7.4+
python -I $runner validate @common @current --work "$base/check"
foreach ($job in 'first','second') {
    python -I $runner candidate @common @current --archives "$base/pins" --work "$base/$job"
}
python -I $runner rollback @common --engine $previous --source "$base/previous" --archives "$base/pins" --work "$base/recovery"
python -B -m unittest discover -s scripts
```

Require exit zero, a complete preview.json with releaseAuthorized false and identical repeat results. Each job builds the CLI from the exact source copy. Inspect engine/.artifacts under the job root for complete data trees. Compare the retained working shell plus candidate73 or original73 data to the full retained site, including every asset. Build examples/HistoryClient separately and read each data directory. Keep both platform chains. Retain the logs, previous inputs, deployment and recovery evidence separately. A failure leaves scratch for inspection. Discard every partial result and start again in a new directory. Remove only your own disposable trees and logged temporary migration stores after preserving the backup.

No job authorizes publication. See [release and recovery](government-release.md) for the separate production decisions.

## Independent incident packs

Use the [v2 authoring guide](editorial-policy.md#independent-incidents) and [ADR 038](architecture/ADR-038-independent-incidents.md). Keep the engine's exact manifest paths. For an isolated German replacement containing at least one independent incident, use descriptor format 2 with engine editorial-v1 and aggregate schema 1. Declare the following fields in the detached descriptor, keeping the other reviewed fields and recomputing every affected file pin.

```json
{
  "recordSchemas": {
    "country": 1, "sourceRegistry": 1, "historicalPeriods": 1,
    "historicalPostmortems": 1, "incident": 2
  },
  "kinds": ["country", "sources", "history", "postmortems", "incidents", "standards", "satire", "developer"]
}
```

Here incident 2 selects the mixed reader. Both capabilities are declared even for history alone. A v1-only inventory keeps its existing map. The original descriptor migration only makes v1 schemas explicit. There is no automatic conversion of editorial records. Retain the old pack, descriptor, plan, exact lock and independent backup. Select a separately versioned replacement, update VERSION, the descriptor and plan pins and dependency ranges, inspect the lock diff and validate in development. Restore the complete previous selection for rollback. Never promote an override to production.

Use `draft_incident` for each separately versioned record. Pass the exact recordId, owning country, intent and record, with the selected packId, packFingerprint and baseRevision for profile launches. Validate and preview the history alone, then each interpretation against its exact target or together with the proposed history. A combined v1 draft cannot switch formats. Preview confers no authority to alter a pack. Restart and restage on drift, even for an unrelated schema edit. Retain human decisions separately for each ID. See [MCP](mcp.md).

## Local Laboratory preview

On Windows, [Start World.GOV_v2.cmd](../Start%20World.GOV_v2.cmd) invokes [Start-Portal.ps1](../scripts/Start-Portal.ps1) with `-ContentExport`. It uses Git, .NET 10 and Python 3. Stop any previous server first. For committed local main checkouts use the following command.

~~~powershell
& ".\Start World.GOV_v2.cmd" -ContentSource LocalCommit -LabSource LocalCommit
~~~

Choose each source separately. For local Content edits and committed studies, choose Content **3** and Lab **2**. Lab **2** reads every reviewed entry in `research/manifest.json` from local World.GOV.Experiments main, ignoring uncommitted changes. Lab **3** reads the working tree, including edits to the manifest and files it references. Both validate the inventory and pack digests before replacing preview data. Restart the launcher after changing studies. Check the printed study IDs, then use the Laboratory study selector to switch between Council and Council · The Third Seat when both are listed.

Lab **1** with local Content uses the fixed council compatibility preview. Only TrustedRemote for both sources requests the production inventory over the network. The indexed council study can offer a [synthetic plan reference](readiness-demo.md). Use `-LabSource None` to skip research. After restoring dependencies, `-Offline` bypasses both selections and uses bundled history without a pack. See [research discovery and recovery](ecosystem-release.md#publish-or-withdraw-research).

The launcher stages a complete dataset, swaps local web data and preserves the previous directory under .artifacts. Check the printed sources and counts, [Engineering](http://localhost:5255/engineering#research) and [Laboratory](http://localhost:5255/laboratory). Stop with Ctrl+C. Use `-Port 5257` to change the port or `-NoBrowser` to suppress automatic opening. This preview grants no deployment authority.

Use the trusted Release CLI with one independently obtained, reviewed copy of the exact World.GOV.Experiments candidate. No Python installation or connection to a sibling is needed by the reader. A file at any local path works on Windows or Linux x64. Keep it separate from historical inputs and private records. Verify [ADR 052](architecture/ADR-052-research-preview.md), the decision and the receipt pins independently before running.

~~~sh
dotnet build World.GOV.sln -c Release
dotnet run --project src/World.GOV.Cli -c Release --no-build -- research validate ../World.GOV.Experiments/research/council-1.0.0.json
dotnet run --project src/World.GOV.Cli -c Release --no-build -- research preview ../World.GOV.Experiments/research/council-1.0.0.json check1
~~~

The last command assembles the reference data and fictional research in a fresh .artifacts/research-check1 directory. Use a new name for each run. To assemble the entire static preview including the Blazor shell in one step, use PowerShell 7 from the engine root.

~~~powershell
pwsh -File scripts/Preview-Research.ps1 -Pack ../World.GOV.Experiments/research/council-1.0.0.json
~~~

Serve only the printed preview directory on loopback with a static server using index.html as the route fallback and application/wasm for WebAssembly. Open /laboratory or /laboratory/council/4211/consent. Choose a registration and test seed before comparing policies. Follow a row to inspect actual transitions. The slider follows post-action observations. For Pages-style rehearsal change the base to /World.GOV/ in a disposable copy, refresh the 404 shell and omit stale compressed HTML. Use WORLDGOV_BROWSER_RESEARCH=1 with the existing Test-InstitutionalPortal.mjs Chromium harness and this Pages copy to exercise both languages, playback and damaged data.

To deselect, assemble a fresh ordinary site using the existing export command. The reader skips the dataset on older manifests. On drift, discard the failed staging copy from consideration and restore a matched archived pack, verifier and site in fresh storage. Never overwrite the original installation or move a preview into a release. Local validation is separate from rights review, independent evidence review and publication approval.

## Synthetic Laboratory example

In a publication with a validated research index containing council 1.0.0, open Laboratory and choose **Download synthetic plan reference (JSON)**. The file names a built-in Dispatch example in World.GOV.Experiments. Transfer it manually to the private installation and follow the [Workbench example](https://github.com/Razorsixfive/World.GOV.Experiments#from-laboratory-to-a-private-comparison). A local preview or older publication provides playback without this download. The published council uses different voting rules and cannot be reconstructed from the file. The static reader never opens a private server.

The same publication gate exposes **GPU and LLM experiments** in both locales. It explains the optional [private Workbench controls](https://github.com/Razorsixfive/World.GOV.Experiments/blob/main/WORKBENCH.md#gpu-and-language-models). The static site never probes a device or model service. The synthetic plan reference contains no provider settings or saved decisions. See the [post-7.7 implementation and verification notes](workbench-compute.md).

Use `WORLDGOV_BROWSER_RESEARCH=1` with the Pages harness above. On an eligible publication it prints both temporary download locations. Use those files in separate private browser checks. See [withdrawal](ecosystem-release.md#publish-or-withdraw-research).

## Ecosystem rehearsal

Use an operator-owned, quiet workspace with cached dependencies, no credentials and trusted local tools. Run the normal Release build, tests and validation from this checkout first. Neither sibling is required for those steps. The Content owner can supply a private review copy to a separately trusted validator. The Laboratory owner can replay against retained installations independently of Content. Paths here are examples. Keep editorial inputs outside the engine and all private research storage outside the site.

~~~powershell
$pack = '../World.GOV.Experiments/research/council-1.0.0.json'
$de = '../World.GOV.Content'
$plan = 'docs/specifications/revision-6.4-profile.json'
$lock = 'scripts/rehearsal/old.lock'
$descriptor = 'docs/specifications/revision-6.3-pack.json'
$cli = 'src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll'
dotnet $cli research preview $pack pair1 development $plan $lock $de $descriptor
pwsh -File scripts/Preview-Research.ps1 -Pack $pack -Profile development -Plan $plan -Lock $lock -Source $de -Descriptor $descriptor
python -B scripts/rehearse_ecosystem.py $de $pack
~~~

The first two commands are alternatives for data or a full loopback site. Both use fresh directories. The optional Python 3.11+ test runs eight exports with the fixed epoch 1796299200. It expects these specific DE and council pins. Inspect the JSON receipt and exit status. Preserve failures and use new directories on retry. It checks refusal of incomplete selections, production-lock substitution and output reuse. The same profile must reproduce its original data on withdrawal. The receipt includes input identities and output counts, excluding the web shell. Private scratch grows with each run. Allow 32 MiB and 1,024 entries per data inventory, 120 seconds per CLI invocation and one matrix at a time. Stop on failure and discard only verified disposable directories under operator control. Retain prior working bundles separately.

For local Engineering evidence run the following against a fresh data-only copy from the first command. Generation adds an evidence file after export and changes the tree digest. Keep measured originals intact.

~~~powershell
Copy-Item -Recurse .artifacts/research-pair1 .artifacts/pair-evidence
python -B scripts/engineering.py --data .artifacts/pair-evidence
dotnet examples/HistoryClient/bin/Release/net10.0/HistoryClient.dll read .artifacts/pair-evidence
~~~

Build examples/HistoryClient in Release first. The reader verifies the API and never learns from research records. For Studio, use the publication ID from this exact manifest and append development, plan, lock, source and descriptor in that order to [submission inspect](community-submissions.md). Preserve original bytes. Refresh [MCP](mcp.md) selection and revalidate staged changes after any base drift. A duplicate URL requires a human decision. No draft can self-approve. Follow [ADR 053](architecture/ADR-053-ecosystem.md) for custody and withdrawal.

## Portal review

Use the Pages rehearsal and the browser command above with WORLDGOV_BROWSER_AUDIT=1 for the populated archive. Pass a third argument to Test-InstitutionalPortal.mjs for private screenshots. Use WORLDGOV_BROWSER_AUDIT=selected for the optional Studio, Community, Laboratory and Engineering views. Clear the variable before running the full suite. Keep the audit separate from the interaction tests. The [route inventory](specifications/revision-6.22-inventory.md) records the starting point.

## Current editorial integration

Use [trusted publication and recovery](ecosystem-release.md). For an offline snapshot of committed Content run `dotnet run --project src/World.GOV.Cli -c Release --no-build -- ecosystem validate ../World.GOV.Content --save editorial`. Supply the generated files in .artifacts/editorial to [MCP](mcp.md#open-a-locked-content-profile) with the matching checkout. Only the production resolver selects upstream main.

## Historical release integration in 6.23

The mixed checkout example above uses old.lock. For a clean Git LF input tree add --lf to the Python matrix to select the independently checked LF candidate. Never switch profiles to excuse drift. See [ADR 055](architecture/ADR-055-ecosystem-release.md). Run the optional repositories as separate checkouts. On the engine side run the [operator rehearsal](ecosystem-release.md). No state or successful build report is implied when running ecosystem export without options.

On a populated disposable Pages rehearsal set WORLDGOV_BROWSER_CANONICAL_PAGES=1 and WORLDGOV_BROWSER_AUDIT=locales for the full bilingual route sweep and partial French injection. Clear AUDIT for the interactive modes. With a selected preview and Studio index use WORLDGOV_BROWSER_STUDIO=translation to test the one-key proposal, placeholder errors and browser download. Clear these variables after testing.
