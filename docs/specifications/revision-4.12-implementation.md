# Revision 4.12 implementation report

**Increment** · Phase 8, Integration and Release Readiness, 3 December 2026. [Master specification](revision-4.0.md#phase-8--integration-and-release-readiness) · [Continuation specification](revision-4.3.md#phase-8--integration-and-release-readiness) · [Scope and acceptance](revision-4.12-handoff.md)

**Status** · Locally verified on Windows and Debian. The candidate is ready for maintainer release review. [Implementation tracker](implementation-tracker.md)

**Candidate identity** · `main` at `0179c556acd1afd1c77f296e7867036882f12311` with the locally verified Revisions 4.8–4.11 worktree and the Phase 8 changes. The initial isolated source inventory lists 417 paths and has SHA-256 `4cd0baec47c484508d9cdcedfb43cbeac3881e207ba51aeec2ddfcedba43813f`. The final verification inputs list 418 paths and have SHA-256 `803dc7c9426f1401096fb56eff6aeb04f0f4ebe592ad101d8e`, recorded before this report and the tracker status update. Both inventories use sorted lines of lowercase SHA-256, two spaces and the relative path with forward slashes and LF terminators. Isolated source copies, command logs, archive copies and artifact inventories are under ignored `.artifacts/revision-4.12`.

## What changed

- The incident explorer now announces the localized number of filtered matches. The shared record pager announces changes to page position and record count. Both reuse the public locale catalog, so the existing English and Danish text and formatting slots apply to the announcements.
- The browser harness serves the published Pages fallback with HTTP 404 on deep links under `/World.GOV/`. Canonical checks derive case and report links from the export and walk from the overview to the directory, registry, country, historical state, incident and evidence. A separate path verifies the fictional status, case references, English Developer details and approved reports. The demonstration still tests the four institutional cases, including culture-specific formatting.
- The Pages workflow validates the rewritten base path and removes stale SDK-compressed copies of `index.html`. The dormant rehearsal does the same. The browser harness rejected the previous artifact whose compressed shell retained `/`. The local release ZIP script now runs complete authored validation explicitly before export.
- The changes reuse the existing publication manifest, route readers, pager, archive and approval verifier. The constitutional simulations, historical projection, territorial map and list, optional MCP read and draft tools, in-memory federation, and local `GOV9001` package keep their existing contracts. The increment adds no schema, dependency, authored incident, administrative pattern or government capability.

## Release build and complete content validation

Windows 11 x64 and Debian 13 x64 under WSL used SDK 10.0.404 and runtime 10.0.15. The initial and candidate Release builds reported zero warnings and errors. Both platforms passed all 237 tests, comprising 221 application and 16 analyzer tests. Full validation accepted two countries, 21 incidents and 46 sources. Windows also audited direct and transitive NuGet packages on the public feed and found no reported advisories for the resolved versions. [Dependency maintenance](../dependency-maintenance.md)

```text
dotnet restore World.GOV.sln
dotnet build World.GOV.sln -c Release
dotnet test World.GOV.sln -c Release --no-build
dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate
dotnet package list --project World.GOV.sln --include-transitive --vulnerable --no-restore --format json
```

Debian also restored from the retained Revision 4.10 local feed with `--source <dependency-feed> -p:NuGetAudit=false`. The public-feed audit was performed separately on Windows. The candidate stays on .NET 10 with Blazor and private DevServer 10.0.15. Dependabot PR #23 was observed open and unmerged. DevServer 11.0.0 requires the separately coordinated .NET 11 runtime, SDK, Pages, launch path and analyzer compatibility review. [PR #23](https://github.com/Razorsixfive/World.GOV/pull/23) · [Migration requirements](../dependency-maintenance.md#pr-23-and-net-11)

## Canonical archives and rollback

A read-only `git ls-remote origin refs/heads/government-state` observed revision 26. The public Pages manifest reported that same revision with 47 cases and 105 reports. The deployed manifest did not advertise the Territorial Registry. Registry and other candidate features described here were exercised locally. [Public government manifest](https://razorsixfive.github.io/World.GOV/data/government/manifest.json) · [Public catalog manifest](https://razorsixfive.github.io/World.GOV/data/manifest.json)

| Archive checkpoint | Input paths | Cases and public references | Reports and decisions | Pending | Receipts | Export files |
|---|---:|---:|---:|---:|---:|---:|
| Current, revision 26, [0447661](https://github.com/Razorsixfive/World.GOV/tree/04476619a978812b408ec2f3172a5ba6fae2c34c) | 38 | 47 | 105 | 4 | 6 | 299 |
| Previous, revision 25, [7ff17d2](https://github.com/Razorsixfive/World.GOV/tree/7ff17d26bbc3a7acffb14e6df60df345eb6e106e) | 37 | 47 | 105 | 4 | 5 | 299 |
| Revision 4.11 reference, revision 20, [cbc615f](https://github.com/Razorsixfive/World.GOV/tree/cbc615fef837969012c798f4f61dde2b173bc6dd) | 29 | 38 | 85 | 4 | 4 | 250 |
| Revision 4.11 reference, revision 19, [8506cb1](https://github.com/Razorsixfive/World.GOV/tree/8506cb128890d617297cae25170b7770b11e5f1f) | 29 | 38 | 85 | 4 | 4 | 250 |

Each copied input blob matched its pinned Git object and its SHA-256 stayed fixed through the checks. The current and previous snapshots have identical cases, references, decisions, reports, pending events, processed event IDs, observations and registration data. One outbox row gained its publication receipt in revision 26. The Windows fixed-time projections exactly matched the Phase 8 baseline on the current two pins and the Revision 4.11 output on the two older pins. Debian repeated the current two projections with identical bytes and matched the two older exports against the retained Linux reference. Cross-platform comparison matched all four trees after normalizing line endings and accounting for the manifest's byte-derived publication ID.

From the candidate source root, execute these commands with an isolated copy of each archive. Set `SOURCE_DATE_EPOCH` to `1796299200` for revisions 25 and 26 and `1796212800` for the older comparison. Omit the Pages repository and branch metadata when comparing to the same metadata-free references. Use unique restore and output paths per pin.

```text
dotnet run --project src/World.GOV.Cli -c Release --no-build -- content check-canonical --archive PINS
dotnet run --project src/World.GOV.Cli -c Release --no-build -- government state restore --archive PINS --state STATE
dotnet run --project src/World.GOV.Cli -c Release --no-build -- export --government-state STATE --output OUTPUT --build-status succeeded
dotnet run --project src/World.GOV.Cli -c Release --no-build -- government verify-publication --state STATE --data OUTPUT
```

The archive rollback rehearsal backed up revision 25 with `government state backup --state STATE --output ARCHIVE`, restored it to a new path and verified that it matched the original model and its complete public projection. Repeating restore against that destination failed and preserved its hash. The source rollback rehearsal rebuilt the clean public source at `0179c556` against revision 26 and verified the complete Pages projection. This provides a source rollback with current government data and a separate tested recovery checkpoint. [Rollback procedure](../government-release.md#6-existing-installations-and-rollback)

## Static delivery, browser and accessibility

Both operating systems built and verified the complete revision 26 artifact. Debian ran the export, publish and verification steps from the Pages workflow locally. An earlier Debian rehearsal included a duplicate smoke-test export after reusing a populated copy. The clean rebuild matched the exact Windows dataset paths and normalized content. The development smoke served direct country and registry routes and both geography datasets on both systems. The final artifacts kept the analyzer, DevServer, MCP and federation tooling out of the web runtime.

| Final Pages artifact under `.artifacts/revision-4.12` | Files | Bytes including compressed variants | Sorted SHA-256 inventory hash |
|---|---:|---:|---|
| Windows, `candidate/.artifacts/pages-final/wwwroot` | 1,035 | 17,773,359 | `5cd44562a437416e51c994ff312cbfdb432c30552670a6de262341e2a7cb3c0e` |
| Debian, `linux-pages-final-wwwroot` | 1,035 | 17,737,544 | `254ee76b07393a64279614cc46dd6c3cadfa58814d78bac3c2b09fd7b92cf30d` |

The root-path release ZIP passed a full archive integrity read and contained the fallback, runtime and authored datasets with an empty government snapshot. The dormant Pages rehearsal initialized twice, restored its backup and verified five cases and five reports.

With Node.js 22.18.0 and headless Edge 158.0.4370.45, the Windows canonical artifact passed 42 route samples in each of English and Danish at 14 sizes, including 320 px and two landscape mobile viewports. The local demonstration passed 45 route samples per locale at the same sizes. The rebuilt Debian artifact passed the bilingual canonical journeys and interaction checks in the same browser. The suite exercised keyboard activation and focus, menu dismissal, map keyboard and emulated touch access, selected area semantics, reduced motion, public language switching, English Developer output, filter and pager status, malformed data recovery, direct historical links, browser history and older exports. The older inputs were the actual Revision 4.4 and pre-sidecar exports. The canonical journey also exercised the distinction between the 23 May 1949 incident and the 24 May transition recorded in the historical sidecar. [Browser harness](../../scripts/Test-InstitutionalPortal.mjs) · [Rehearsal commands](../development.md#rehearse-a-pages-release)

Run `pwsh -NoProfile -File scripts/Test-PortalDevServer.ps1`, `pwsh -NoProfile -File scripts/Test-GovernmentRelease.ps1` and `pwsh -NoProfile -File scripts/Publish-Release.ps1` in isolated copies. For Pages, export the restored pin with the intended repository and branch metadata, publish the web project with `dotnet publish src/World.GOV.Web -c Release --no-restore -o .artifacts/web`, and apply the Pages base path and fallback from the workflow. Run `government verify-publication` on the artifact. Use `WORLDGOV_BROWSER_CANONICAL_PAGES=1` with `node scripts/Test-InstitutionalPortal.mjs <published-wwwroot> <Chromium-executable>`. Clear the variable for a four-case demo.

The candidate overview still requests three datasets. The fuller performance evidence remains in Revision 4.11. At 200 countries and 10,000 incidents, search and timeline used 3,291,548 and 2,625,393 decoded bytes including the manifest. These indexes still load in full on their own routes. Draft review still rechecks authored bytes. Archive planning still tracks the largest partition and the independent index budget. A format or limit change needs its own compatibility review. The portal continues to use static Pages delivery and locally shipped geography. [Scale measurements](revision-4.11-implementation.md) · [Archive capacity](../government-operations.md#archive-capacity-planning)

## Security, contributor and release readiness

- **Workflow guards.** Reviewed PR permissions, checkout credential handling, job-scoped write access, default-branch and repository gates, master and feature switches, concurrency, pinned archive selection for autonomous publication and mandatory final projection verification. The workflow edit is confined to preparing the published HTML. The baseline and final inventories match for schedules, runtime settings, schemas and archive handling. Git branch, tracking and tag refs matched. Actionlint 1.7.7, JavaScript and PowerShell parsing and Git whitespace checks passed.
- **Local boundaries.** The regression suite covers synthetic admission, read-only projection, archive limits, UTC schedule keys, deduplication, release approval and receipts, MCP path and resource limits, isolated draft review, and federation consent, protocol and replay. The seed 4202 federation demo used in-memory synthetic participants. The analyzer package rehearsal ran `pwsh -NoProfile -File scripts/Test-AnalyzerPackage.ps1` on both platforms and verified a clean local feed and consumer. First-party workflow steps still select action major tags. Immutable SHA pinning remains a separate supply-chain review for the maintainer. [Dependency maintenance](../dependency-maintenance.md#review-a-servicing-update)
- **Contributor onboarding.** Focused validation succeeded for Denmark.NET and data-only Germany. The disposable seed 4202 walkthrough exercised MCP discovery, evidence and projection reads, staging, validation, preview and discard with identical before/after fixture hashes. The contribution and translation guides retain editor-only and manual authoring paths alongside the optional MCP workflow. The contributor walkthrough was executed from the docs. First-time visitor and contributor usability sessions remain open. [Contributor guide](../../CONTRIBUTING.md) · [Translation guide](../contributing/translations.md) · [MCP guide](../mcp.md)
- **Remaining release checks.** Physical mobile, a non-Chromium engine and assistive-technology user testing were unavailable. The browser checks provide sampled accessibility evidence. The maintainer owns hosted permission and Pages environment checks, review of the final source and archive pins, and any decision to deploy or tag the proposed stable release. The rehearsal ran locally with the stock WebAssembly runtime. GitHub reads were public and read-only.

## Continuation and authorization

The separate [Revision 4.13 handoff](revision-4.13-handoff.md) starts with selecting one small reviewed historical contribution batch through the existing community workflow. Phase 9 remains prepared. Commit, push, merge, tagging, deployment, live workflows, canonical writes, package publication and external federation require explicit maintainer authorization.

**Suggested commit** · `fix(release): verify canonical Pages integration and rollback`
