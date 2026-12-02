# Revision 4.3 implementation report

**Increment** · Phase 3A, Dependency Baseline and Maintenance, from the [Revision 4.3 continuation specification](revision-4.3.md#phase-3a--dependency-baseline-and-maintenance) and [Revision 4.0 master specification](revision-4.0.md).

**Status** · Implemented and locally verified on 2 December 2026.

## Discovery and scope

Discovery began on a clean `main` at `f52f705056b09b7702f6575333916f43876961c9`, after the reviewed Revision 4.2 commit `11609fe98e49eef9a2a5f56e4f6a69687c8f538f`. On 2 December 2026 a read-only remote check matched local `origin/main` and found `cbc615fef837969012c798f4f61dde2b173bc6dd` at `government-state`. Public Actions history showed successful CI and Pages runs for the source baseline and a successful autonomous run at the Revision 4.2 commit. [GitHub Actions history](https://github.com/Razorsixfive/World.GOV/actions)

Discovery covered the repository instructions, contribution and operations guides, ADRs, solution and workflows, dependency manifests, catalog indexes and validators, deterministic fixtures, constitutional runtime, archive, exporter, CLI and portal routes. This increment reused the existing catalog, validator, engine, scheduler, archive and export services, the launcher’s HTTP profile, the release rehearsal and the browser harness. It introduces no domain contracts, schema changes or authored historical content. Existing historical browsing and constitutional simulations retain their Revision 4.2 behavior. [Revision 4.1 report](revision-4.1-implementation.md) · [Revision 4.2 report](revision-4.2-implementation.md)

## Dependencies and framework readiness

| PR | Observed state | Version in the Phase 3A baseline |
|---|---|---|
| [#21](https://github.com/Razorsixfive/World.GOV/pull/21) | Merged at `e39c7216c2d700c667905085d980b52ef9b088cf` | `JsonSchema.Net` 9.7.1 |
| [#22](https://github.com/Razorsixfive/World.GOV/pull/22) | Merged at `6e9fd83708b4ce470ad8ea2cfc9a124ee0005505` | `Microsoft.AspNetCore.Components.WebAssembly` 10.0.15 |
| [#24](https://github.com/Razorsixfive/World.GOV/pull/24) | Merged at `f52f705056b09b7702f6575333916f43876961c9` | `Microsoft.NET.Test.Sdk` 18.12.0 |
| [#23](https://github.com/Razorsixfive/World.GOV/pull/23) | Open at `50b8665a9ec9a22574da55b9418e63d9ad6d9ec6` | Private DevServer aligned from 10.0.14 to 10.0.15 in this increment |

The solution still targets `net10.0`. `global.json` selects a stable .NET 10 SDK at or above 10.0.404. The resolved graph includes 10.0.15 Blazor, JS interop, runtime and build assets, `JsonPointer.Net` 7.1.0, `Json.More.Net` 3.1.0, `Humanizer.Core` 3.0.10, and VSTest TestHost and ObjectModel 18.12.0. xUnit remains 2.9.3 with the Visual Studio adapter at 4.0.1. The Windows direct and transitive inventories are in `.artifacts/revision-4.3/dependencies.json` and `nuget-audit.json`.

The published DevServer archives have MSBuild `RunCommand` targets and executable tools. Their runtime configs identify `net10.0` and ASP.NET Core 10 for 10.0.15, and `net11.0` and ASP.NET Core 11.0.0 for 11.0.0. Reapplying PR #23’s single package change to isolated copies of the baseline built the web project with zero warnings and errors on Windows and Debian. Both launches failed at the host with only ASP.NET Core 10.0.15 installed. The old CI passed on the PR head and contained no development-server check. PR #23 remains open. Microsoft deprecates the 11.0.0 DevServer package and documents Blazor Gateway as the replacement. The migration path is prepared for a coordinated SDK, target-framework, Blazor package, launcher and CI change. The future Gateway configuration and its browser/debugger behavior remain unverified. [Microsoft ASP.NET Core 11 guidance](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0) · [Dependency and migration guide](../dependency-maintenance.md)

## Supply-chain findings

| Classification | Evidence and result |
|---|---|
| Confirmed SDK vulnerability | CVE-2026-105544 affects VSTest bundled in the original host SDK 10.0.403. The project’s `Microsoft.NET.Test.Sdk` upgrade does not replace that component. The repository SDK floor is 10.0.404 and the verification used Microsoft archives checked against their published SHA-512 digests. The machine’s system SDK installation was left as found. [Microsoft advisory](https://github.com/dotnet/announcements/issues/517) |
| Checked package exposure | NuGet.org was the enabled source. The direct and transitive vulnerability query found no known vulnerable packages in the restored solution graph and reported no source errors. [NuGet Audit](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages) |
| Addressed workflow risk | Pull-request CI retains `contents: read` and no longer persists checkout credentials. Its smoke uses exported authored data and a loopback server. Write and deployment jobs keep their existing reviewed-branch, activation and job-scoped permission boundaries. |
| Potential risk and proposed hardening | Existing first-party Actions major tags can move. Full upstream commit SHA pins are documented for separate review of the workflow fleet. Dependabot groups related minor and patch version updates, leaves majors separate and introduces no security-update group or suppression. [GitHub Actions security guidance](https://docs.github.com/en/actions/reference/security/secure-use) · [Dependabot options](https://docs.github.com/en/code-security/reference/supply-chain-security/dependabot-options-reference) |
| Unverified hosting settings | The review inspected workflow definitions, public run history and the canonical ref. Private repository settings and credentials were outside this check. |

## Local verification

The environment was Windows x64 and Debian 13.2 x64 under WSL2 with SDK 10.0.404 and .NET 10.0.15. Windows used PowerShell 7.6.9 and Edge 158.0.4370.45 with Node.js 22.18.0. Debian used PowerShell 7.7.0 and local Debian ICU libraries. Builds used the normal static publish workflow without the optional `wasm-tools` workload.

The original Windows dependencies built in 18.25 seconds with zero warnings and errors and passed all 150 tests in 3 minutes 21 seconds. The updated Windows build took 17.75 seconds and again produced zero warnings and errors. All 150 tests passed in 2 minutes 53 seconds. The updated Debian build took 1 minute 45 seconds with zero warnings and errors, and all 150 tests passed in 2 minutes 28 seconds. These are elapsed verification times from separate runs. Authored validation accepted 2 countries, 21 incidents and 44 registered sources on both platforms and on the original baseline. The earlier reports retain their scale measurements.

The Windows development server served the app shell, fingerprinted boot script, stylesheet, generated data manifest and direct `/country/DK` route via the existing `http` launch profile. A disposable run without exported data returned HTTP 404, correctly failed the smoke and released its port. The same positive smoke passed in the clean Debian copy after the authored export. Both platforms restored and built the solution, validated the authored catalog, exported the data and published Blazor locally. The read-only CI workflow runs the smoke with an outer two-minute limit. `actionlint` 1.7.12 passed for the workflow files, and the edited YAML and PowerShell parsed locally.

Windows release rehearsal verified dormant local initialization, idempotence, archival restore and the final static projection. For revision 20 the local Pages publication passed the canonical verifier with the `/World.GOV/` base, matching `index.html` and `404.html`, `_framework` output and no DevServer binary in the artifact.

Headless Edge passed 38 route samples at 14 viewport sizes in each of English and Danish using the four-case institutional fixture. The suite exercised direct links, constitutional and Developer rendering, localized amounts, keyboard navigation and focus, registry filters, public and internal case references, and empty and malformed registry data. Initial runs with a canonical export and the launcher’s generic demonstration lacked the suite’s four scenario-specific case IDs and closure data. The [development guide](../development.md#verify-the-development-server) now links to the required fixture. The canonical artifact passed the focused browser startup check with 12 landing data responses. Browser verification used Windows Chromium emulation. Historical as-of URLs await Phase 3B.

## Canonical compatibility

Both Git snapshots were unpacked into local read-only copies. `content check-canonical` checked schemas and archive hashes. Each archive restored into a separate file and passed the complete public-projection verifier. SHA-256 checks before and after confirmed that all 29 files in each copy stayed byte-identical.

| Snapshot | Revision | Cases and public references | Decisions and reports | Receipts | Pending |
|---|---:|---:|---:|---:|---:|
| `8506cb128890d617297cae25170b7770b11e5f1f` | 19 | 38 each | 85 each | 4 | 4 |
| `cbc615fef837969012c798f4f61dde2b173bc6dd` | 20 | 38 each | 85 each | 4 | 4 |

Both retained Denmark and Germany registrations and the established fork baseline. At a fixed `SOURCE_DATE_EPOCH` and with the same revision 20 state, the original and updated baselines exported 239 data files. Their relative paths and SHA-256 hashes all matched. Canonical and archive formats, schedule and deduplication semantics, receipts, publication limits and public URLs retain their existing implementation. The checks used only local copies of canonical data.

## Documentation, deferred scope and authorization

The continuation master was saved verbatim as `revision-4.3.md`. The previous reports, `AGENTS.md` and the development guide point to the persistent tracker. The README, stabilization guide and changelog describe the dependency floor, current registry scope and implemented Revision 4.1 and 4.2 features. The maintenance guide records the workflow review and framework decision.

Historical time travel, comparison and checkout are Phase 3B. Browser data-loading architecture is unchanged. Delivery scalability, MCP and content drafting, new geographic navigation, federation, analyzer and historical expansion remain later phases. The existing validation path still validates the full authored catalog. Private repository settings, physical-device and non-Chromium testing, hosted CI for these local changes and .NET 11 migration are outside the verified results of this increment.

Phase 3A adds one bounded step to the existing CI job and no hosted service, recurring workflow, privilege or deployment. Local files, build output and verification artifacts have not been deployed. Maintainer authorization is required to merge PR #23, migrate production to .NET 11, dispatch live workflows, change canonical state or deploy.

**Next increment** · Start Revision 4.4 at [Revision 4.0 §9.2](revision-4.0.md#92-historical-state-projection). The [tracker](implementation-tracker.md) records the first step, prerequisites and acceptance criteria.

**Suggested commit** · `chore(deps): verify and harden the .NET 10 baseline`
