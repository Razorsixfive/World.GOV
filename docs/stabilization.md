# Production stabilization · revision 3.1

This report records the Revision 3.1 production checkpoint and the roadmap as it stood then. The [Revision 4.12 report](specifications/revision-4.12-implementation.md) records the current release rehearsal and observed production. The [tracker](specifications/implementation-tracker.md) links the verification for each phase.

## Baseline

The clean default-branch checkout was `387fe702fea3fd4a26037067f4614bb7d8915a4e`. GitHub CI and Pages succeeded at that revision. The latest autonomous run used `8fa418a0e4b1ed0152cb01cc2cb64d252e458b38`. Pages currently serves revision 11, 17 cases and 38 reports. The four monthly reviews are configured in the default-branch source. Their execution is checked independently in the canonical snapshot. Community issues #5–#20 are open. [CI](https://github.com/Razorsixfive/World.GOV/actions/runs/46665447338) · [Pages](https://github.com/Razorsixfive/World.GOV/actions/runs/46665447236) · [Autonomous run](https://github.com/Razorsixfive/World.GOV/actions/runs/46535689144) · [Issues](https://github.com/Razorsixfive/World.GOV/issues?q=is%3Aissue%20is%3Aopen)

## Confirmed defects and corrections

| Severity | Reproduction | Proposed correction | Verification |
|---|---|---|---|
| High | At 320 px open the Developer view for DK-2025-001. The body expands to 518 px. DK-1963-001 expands to 370 px. | Let the detail grid shrink independently of code, and contain code scrolling. | Reproduced in Edge in English and Danish. |
| Medium | At 320 px switch to Danish and open the landing, timeline, incident or government dashboard. The document extends past the screen. The dashboard also exceeds 360 px. | Allow grid tracks, long headings and notices to wrap. | Reproduced in Edge. |
| Low | Open the government dashboard on desktop. Adjacent cards receive the vertical margin intended for stacked panels. | Let the grid's gap control spacing. | Reproduced in the dashboard screenshot. |
| Medium | At narrow widths open the incident explorer. Responsive rules hide country and evidence cells. | Reflow both cells into each result. | Confirmed in baseline CSS. |
| Medium | Switch the incident or archive view and inspect the pressed state. Boolean Razor attributes produce missing or nonstandard values for an ARIA token. | Emit the literal ARIA values and give disclosures and toggles visible focus. | Reproduced in the incident view. |
| Medium | Start the browser in English, select Danish and inspect the fictional application's closing balance. English-start WebAssembly selects an ICU shard that lacks Danish formatting rules. | Bundle the full culture file so the existing language picker can switch date and decimal formats at runtime. | Reproduced in the published application. [Blazor globalization](https://learn.microsoft.com/en-us/aspnet/core/blazor/globalization-localization?view=aspnetcore-10.0) |
| Medium | Search the pattern registry for `DE-1990-001` or `legislative-modernization`. Search omits both relationship fields. | Index historical IDs and scenario names. Open direct links at the target pattern after its dataset renders. | Relationship omission confirmed in source. |
| Medium | Load the portal under latency. Independent historical datasets are fetched serially. | Parallelize independent reads and reuse the validated registry index for additional partitions. | Confirmed by the browser request waterfall. |
| Medium | Compare recruitment and activation documentation with open issues and successful autonomous jobs. | Link current status here and retain first-deployment records as dated checkpoints. | Confirmed against GitHub. |

The mobile menu changes also reduce the space taken by navigation above government content. The dashboard now links to recent published decisions and displays timestamps with locale formatting and an explicit UTC label. Case details display the public reference and retain the canonical identifier in Developer view. Contributor links cover smaller starter tasks as well as country proposals.

## Production and operational follow-through

The canonical branch was inspected at `d7ce4f1293dca6f00c672ba8b1e2f1093303b365`. Its v2 archive index restores to v1 domain revision 11 with 17 public case references, 38 reports and two published receipts. The country baseline contains Denmark and Germany. The fork baseline is established with zero observed forks at the checkpoint. Local publication verification accepted the restored dataset. The snapshot contains zero institutional findings and no cases carrying the new scenario patterns. All four revision 3.0 monthly reviews still await their first canonical execution. Pages publishes the newer source against the existing canonical snapshot. A direct Pages route returns the SPA shell with HTTP 404. The client resolves the route from the URL.

After review and merge, the existing **Autonomous fictional government** workflow can run on its next schedule. For a separately authorized manual run, open **Actions → Autonomous fictional government → Run workflow → main**, or run `gh workflow run government.yml --ref main`. Confirm that the completed run used the intended source SHA and that `operate` succeeded. Pull the resulting pinned archive through the existing read-only command. Look for each scenario’s pattern IDs on canonical cases, corresponding signed findings in the audit, stable public references and matching Pages revision when publication runs. Capacity and next-day routing can defer cases and follow-up decisions. Check subsequent scheduled periods for the remainder. The branch is already initialized. [Operating guide](government-operations.md)

With an existing read credential supplied through `GITHUB_TOKEN`, use the canonical commit recorded by the successful run’s snapshot or publish step.

```text
dotnet run --project src/World.GOV.Cli -c Release -- government remote pull --revision <canonical-commit> --state .artifacts/post-release-state.json
dotnet run --project src/World.GOV.Cli -c Release -- government validate --state .artifacts/post-release-state.json
```

In the resulting JSON, compare `cases[].patterns`, `audit[].finding`, `pending` and the existing publication receipts. In a completed cohort, the citizen application has a posted fee and service finding, the efficiency reform has a revised target, intelligence has a source verification finding, and modernization has a circular wait. Compare the state revision with the public government manifest after any corresponding Pages job completes.

## Proposed stable release

**World.GOV v1.0.0 · Government Operational. Problems Remain Unresolved.**

The proposed version reflects the public .NET and Blazor portal, the country contribution contracts, the canonical archive, and the bounded agency workflow that have shipped since the 0.4.0 milestone. The proposed release includes the English and Danish portal improvements, the case history and administrative-pattern registry, and the published contributor entry points. [Consolidated changelog](../CHANGELOG.md)

Use a stable .NET 10 SDK that meets the repository SDK floor to build and validate. Serve published files over HTTP under the configured base path. GitHub Pages requires the generated 404 fallback and uses ordinary browser cache headers. Canonical and public schemas preserve their existing versions. Once revision 3.0 fields enter production state, a rollback must retain a reader that understands them. Registry filters cover loaded batches. The web UI keeps signed technical reports and developer output in English. [Dependency maintenance](dependency-maintenance.md)

Hosted CI and Pages validation of this candidate follow the maintainer’s normal review and merge. Tagging `v1.0.0`, creating the GitHub Release, or manually dispatching production remains an authorized maintainer action. Use the proposed title and consolidated release notes after the reviewed commit passes CI and Pages. No repository write, dispatch, issue change, tag or release was performed during this increment.

## Roadmap

- **Revision 4.0 · Government Runtime.** Explore country-specific constitutional runtimes for monarchies, democracies, dictatorships, federal and coalition governments. Model elections, succession, regencies, migrations and institutional crises. Candidate patterns include Hereditary Dependency Injection, Royal Backward Compatibility, Constitutional Permission Sandbox, Leadership Election Protocol and Constitutional Breaking Changes.
- **Government federation.** Explore voluntary relationships between independently maintained repositories, reviewed manifests, diplomatic recognition and explicitly consented fictional data exchange.
- **Developer ecosystem.** Explore optional Roslyn analyzers, GOV diagnostics, NuGet packaging and architecture examples.
- **Historical content.** Continue reviewing sourced incidents, achievements, administrative failures, institutional evolution, constitutional changes and cross-country relationships through community contributions.

## Verification

| Check | Result |
|---|---|
| Windows x64 | .NET 10.0.403 Release build succeeded with zero warnings and zero errors. All 135 tests passed. |
| Debian x64 | .NET 10.0.403 Release build succeeded with zero warnings and zero errors. All 135 tests passed. |
| Browser | Headless Edge checked 37 route samples in English and Danish at 320, 360, 375, 390, 414, 430, 480, 768, 1024, 1280, 1440 and 1920 CSS px, plus 667 × 375 and 844 × 390 landscape. No page-level horizontal overflow, unexpected static asset failure or JavaScript error occurred in the suite. |
| Browser interactions | Passed keyboard Enter and Escape, focus restoration, outside-click and route dismissal, browser back and forward, pattern-filter and fragment navigation, public and canonical case references, Danish decimal formatting, expanded patterns and Developer panels, and empty and malformed registry fixtures. |
| Build and content checks | The content validator accepted two countries, 21 incidents and 44 sources. Government validation, actionlint, the local community batch validator, and complete static publication verification passed. Canonical and demonstration projections were verified independently. |
| Canonical data | All original cases, reports, audit decisions, outbox records, observations, deduplication IDs and metadata matched the decompressed archive by identity. Workflow definitions, runtime limits, publication gates and schema files had no source changes. |

The browser results cover desktop Chromium with touch emulation and sampled route data. They establish neither physical-device or Safari behavior nor full WCAG 2.2 AA conformance. Screen-reader testing and broader browser coverage remain open. The local publish used the stock WebAssembly runtime without the optional native optimization workload. [Reusable browser harness](../scripts/Test-InstitutionalPortal.mjs) · [Preparing the four-case local fixture](institutional-dysfunction.md#reproducing-the-demonstration)

### Screenshots

The refreshed JPEGs show the rendered release candidate. The government screenshots use the four local demonstration cases. [Landing page](images/portal-overview.jpg) · [Government dashboard](images/government-overview.jpg) · [Danish incident Developer view](images/danish-developer-view.jpg) · [390 px Danish case](images/mobile-case.jpg)

### Static delivery

On local Edge with a fixed 75 ms delay for every dataset response, the same 12 landing datasets reached response headers in 1.82 s on the baseline and 0.89 s on the candidate. Timing starts at the manifest request and excludes runtime startup. The independent localization, source, standards and build-report reads now run together. The per-country incident, timeline and diagnostic reads run together once the country catalog is available. Additional registry batches reuse the index already held by the page.

The local candidate publishes about 6.89 MB of uncompressed WebAssembly and 2.27 MB of Brotli WebAssembly companions across 37 files. The demonstration contains 69 JSON files totaling 567 KB. The initial route fetches only the common datasets and subsequent routes request their own records. Production returned a ten-minute cache lifetime for the sampled entry point and manifests. The measured timings are loopback results and the compressed sizes are artifact sizes. Neither describes a real visitor's network transfer time.

The full culture file is 1,526,128 bytes raw and 329,770 bytes Brotli in the candidate. An English start previously loaded a shard of 550,832 bytes raw and 143,983 bytes Brotli. This download increase lets visitors switch to Danish without reloading and preserves culture data for future locale contributions.

Suggested commit message · `fix(portal): stabilize responsive navigation and prepare the 1.0 release`
