# Revision 5.19 · Portal experience

## Intake on 13 December 2026

At c31385d15b44e7d102a3188a8d24c8589e3b61d5 the working tree already included tracker edits, ADR-030 and Revision 6 discovery notes. Those are independent of this frontend follow-up to 5.18.

MainLayout owns the skip link, persistent language choice, two disclosures and the 820 px hamburger. Government is a single direct link. GovernmentNavigation repeats 22 links in three groups on the general page, press family, operations, citizen and sandbox views. A second mobile toggle controls those links. The bug tracker sits outside that list. Only country and incident details have breadcrumbs. History has five header links and three stacked shortcuts on its timeline. Library, postmortems and compiler take indirect paths. Patterns appears in two sections. Engineering already links the technical references and labels its archived measurements.

The dashboard already reads status, agency summaries, metrics and up to three decisions from bounded activity data. Preserve those reads, manifest freshness checks, stale and missing states, historical evidence and simulation notices. The 5.18 report and retained local pins, browser logs and large seed 4202 export are the comparison baseline.

## Changes and route review

[ADR-031](../architecture/ADR-031-portal-navigation.md) · [Route inventory and reproduction](../development.md#portal-navigation) · [Revision 6 handoff](revision-5.19-handoff.md)

One shared hierarchy serves the header and breadcrumbs. Government has six named groups and 24 destinations on the complete authored export. The dashboard is the first link. What If keeps its historical URL while appearing under fictional governance. The bug tracker is capability-aware. No public page exists for a federation transfer, legislative docket or procurement ledger. None was added.

The dashboard leads with linked registry totals and last run beside the executive office. Shortcuts reach citizen services, press and operations without fetching them. Existing metrics, origins, staleness notices and recent decisions retain their original bounds. Press, Gazette, investigations and the other existing views are substantive destinations. Category labels do not generate extra pages.

Historical records now exposes the library, postmortems, timeline, state, compiler and relationship explorer alongside museum, tour, countries, incidents and registry. The timeline groups related links. Reviewed identifiers remain on the records. Breadcrumbs use localized record types and collection links even on missing details. No user-supplied path segment is echoed. Filters, evidence qualifiers, uncertainty and fictional disclosures remain in their page components. Developer retains technical English and localized Engineering. Patterns is linked contextually from Engineering. The archived 5.17 measurements retain their original source, scope and date.

## Rehearsal and regression evidence

Windows x64, SDK 10.0.404, Node 22.18, Chromium headless shell on loopback. Local logs and screenshots are ignored under .artifacts/revision-5.19. No production workflow or hosted state access. The sandbox blocked the WebAssembly task host and Chromium startup. Used the installed host outside the sandbox with a single MSBuild node and restored dependencies. An overlapping build encountered locked test assemblies. Rebuilding after the test host exited succeeded.

- Full catalog validation passed for two countries, 22 incidents and 48 registered sources.
- Restored isolated copies of the 5.18 pins at revisions 25, 26, 72 and 73. Checked canonical archives, backup and restore, fixed epoch 1796299200, two exports per pin and complete publication verification. Restored state bytes and copied archives matched the retained inputs. Repeated exports matched across 353 files each at 25 and 26 and 444 each at 72 and 73. Compared with 5.18 only locales/index.json, manifest.json and api-v1/index.json changed. All 261 or 352 government files per pin matched. See pins.log.
- The Pages assembly uses the revision 73 export with 66 cases and 137 reports, the /World.GOV/ base and an identical 404 shell. The browser harness serves deep routes through that fallback. No archive, state or private tooling is required in the site.
- The navigation test initially sampled an in-flight case page during locale switching. The measurement now begins when filters render. The accessibility tree also revealed a decorative glyph in button names. A CSS border triangle removes it. A keyboard probe showed Blazor updated the skip-link fragment while focus stayed on the link. The skip action now explicitly focuses main and keeps the current URL intact.
- Representative contrast ratios against the menu background are 10.77 to 1 for links and 10.80 to 1 for headings. Breadcrumb labels and links against the canvas measure 6.17 and 5.38 to 1. Existing reduced-motion rules remain in force. Focus checks use Chromium and the browser accessibility tree. No physical device, spoken screen reader, Firefox or WebKit verification. No conformance certification.

## Interaction measurements

The NAVIGATION mode passed at 16 sizes in each language, including 320 px, 667 × 375, 844 × 390, both sides of 820 px and 1920 px. Enter to visible disclosure took 11–28 ms in English and 14–30 ms in Danish including automation overhead. No data responses during menu exercises. The test checks last-link reachability, 44 px link heights, no horizontal overflow, active section, named landmarks and buttons, Tab, nested Escape, focus return, outside click, route dismissal, query preservation on back, forward, missing detail privacy and skip-link focus. See keyboard-NAVIGATION.log and screens. Desktop and mobile menu screenshots were also inspected.

Engineering requested only the manifest and locales. Both languages passed all 13 disclosure checks, fallback with the retained 5.15 data, missing manifest and recovery. The focused press journey used seven requests per language, matching 5.18. Operations exercised 66 traces. Citizen and sandbox journeys include isolation and recovery. The browser uses temporary profiles and local data.

| Journey in ms | 5.18 English / Danish | 5.19 English / Danish |
| --- | --- | --- |
| Open press | 603 / 557 | 574 / 596 |
| Open Operations | 229 / 271 | 279 / 402 |
| Open trace | 280 / 293 | 388 / 313 |

These are single observations. Opening press and Operations now includes opening the Government menu. Solution tests and other browser modes overlapped. Slower samples warrant a quiet rerun. They do not establish the cause of the differences.

## Matched scale sample

Retained 5.18 large seed 4202 fixture, 200 countries and 10,000 incidents. Compare last-desktop.log and last-mobile.log from 5.18 to verified-desktop.log and verified-mobile.log. Standard is 1440 × 900. Constrained is 390 × 844 with the [existing throttling profile](../development.md#measure-browser-data-delivery). Times are milliseconds. Peak is renderer working set in MiB.

| Profile | Revision | Cold home | Warm home | Directory | Country | Incident | Timeline | Search | Peak |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| desktop | 5.18 | 1295 | 819 | 275 | 298 | 236 | 1094 | 1223 | 336.6 |
| desktop | 5.19 | 1145 | 764 | 173 | 283 | 210 | 1001 | 1233 | 351.9 |
| mobile | 5.18 | 8848 | 1877 | 509 | 604 | 489 | 5016 | 5729 | 311.8 |
| mobile | 5.19 | 8358 | 2017 | 536 | 714 | 520 | 5052 | 6049 | 321.2 |

Both profiles retained three cold data requests, 8,464 decoded bytes and one warm network transfer. Cold home was faster in these runs. Mobile warm home increased by 140 ms, country by 110 ms and search by 320 ms. Peak renderer memory rose by 15.3 MiB on desktop and 9.4 MiB on mobile. Browser cache state, system load and timing variance limit the comparison. The repeated hierarchy adds links to the shared shell while removing the per-page Government menu. No route readers or historical queries changed.

## Final verification

The Release build completed with zero warnings and errors. The complete solution passed 346 tests, 330 application including 15 MCP process tests and eight new navigation cases, plus 16 analyzer tests. Zero skipped or failed. The verified-trx results, verified-build.log and verified-test.log record the run. Used dotnet build World.GOV.sln -c Release -m:1 --no-restore and dotnet test World.GOV.sln -c Release --no-build -m:1 with TRX logging. Repeated the full CLI validation after the final build.

The verified-site rehearsal passed the full Chromium harness with zero reported failures across 60 route samples per language and 14 sizes, including portrait and landscape. All five focused modes passed separately. The dedicated keyboard mode also passed on this assembly. See verified-FULL.log, verified-ENGINEERING.log, verified-OPERATIONS.log, verified-PRESS.log, verified-CITIZEN.log, verified-SANDBOX.log and keyboard-NAVIGATION.log. The 605 local site files totaled 18,979,288 bytes with uncompressed data. The 444 data files matched the isolated export. Both compressed CSS variants decoded to the source stylesheet. The index and fallback matched. The file inventory check found no state.json, MCP implementation, analyzer, tooling or development server payloads.

After the other tests exited, the Operations rerun took 204 / 212 ms to open and 208 / 208 ms for trace in English / Danish. All 66 traces passed again. See quiet-OPERATIONS.log.

An isolated constrained rerun after the other suites finished measured cold and warm home at 7395 and 1303 ms, country at 528 ms, timeline at 4452 ms and search at 5507 ms. Peak renderer usage was 309.5 MiB. See quiet-mobile.log. Treat the spread as a reason to compare multiple matched runs before setting budgets.

Local verification is complete. The [handoff](revision-5.19-handoff.md) records the source-pin decision, independent accessibility review and remaining maintainer work. No deployment, commit, tag, workflow dispatch or canonical state change was performed.
