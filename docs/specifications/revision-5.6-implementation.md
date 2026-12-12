# Revision 5.6 · Government Bug Tracker and Institutional Vulnerability Database

**12 December 2026 · Implemented and verified locally.** [Master §11](revision-5.0.md#11-revision-56--government-bug-tracker-and-institutional-vulnerability-database) · [Tracker](revision-5-tracker.md) · [Intake](revision-5.6-handoff.md) · [5.7 handoff](revision-5.7-handoff.md)

## Baseline and scope

Started on main tracking origin/main at `d5c7d15963aca2dac8369bf1d7c1f3f679ce2a0c`. The uncommitted 5.5 tree included 19 modified files and 14 new files covering postmortems, locale and portal changes, tests and documentation. Preserved that work and used its retained verified exports for comparison. No commits, workflow changes, canonical writes, deployments or remote publication.

Added an optional [version 1 register](../../government/fictional-register.json), [schema](../../schemas/fictional-register-v1.schema.json), shared shape validation, catalog loading, reference validation, deterministic static export and bilingual read-only pages. [ADR-018](../architecture/ADR-018-fictional-register.md) records ownership, resource limits and why authored persistence fits. [Authoring guide](../fictional-register.md)

## Acceptance evidence

| Criterion | Evidence |
| --- | --- |
| Fiction is visible | The wire classification is mandatory. The directory and both detail views display the disclosure. Status and component labels identify fiction. |
| Evidence is required | Each example resolves the report, primary incident, complete summary source set and incident diagnostic. Negative tests reject missing or mismatched references. Links retain the original attributed report and uncertainty. |
| No official finding | Only invented offices and components appear in the fictional entries. The closed schema rejects a score field and the namespace test rejects a CVE ID. Institutional names and analogy quality still need editorial judgment. |
| Resolution and recurrence | GOV-BUG-0001 reopens in the fictional Calendar Office. GOV-BUG-0002 records a successful rule replacement and its limited scope. Removing the successful solution fails validation. |
| Existing patterns | The register resolves ADP-002 and ADP-010 through GovernmentCatalog. An unknown ID fails. Previously published government files match the control. |
| Consolidation | Shared classifications own their mechanisms and derive linked examples through issues. Duplicate titles and orphaned classifications fail validation. The guide distinguishes existing overlapping patterns. Semantic duplicates require review. |

## Verification

Windows x64, SDK 10.0.404, runtime 10.0.15. Logs are local under ignored `.artifacts/revision-5.6/`. The default baseline build failed to launch the isolated MSBuild task host. An ignored CustomAfterMicrosoftCommonTargets file ran the installed WebAssembly and ILLink tasks in process. Builds used a single MSBuild node and disabled shared compilation. No repository build settings changed.

- `dotnet build World.GOV.sln -c Release -m:1` passed with zero warnings and errors. See release.log and link-build.log.
- `dotnet test World.GOV.sln -c Release --no-build -m:1` passed all 258 application tests and 16 analyzer tests with zero failures or skips. The 12 new register tests also passed separately. See link-suite.log and targeted.log.
- `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` passed for two countries, 22 incidents and 48 registered sources. See link-validate.log.
- The archive rehearsal used local copies of 0447661 (26) and 7ff17d2 (25). For each, check-canonical, restore and government verify-publication passed with 47 cases and 105 reports. All 261 government files and 347 of 349 previous files matched 5.5. Only manifest and locales changed. The new register brought the total to 350. Repeated fixed-time exports matched exactly. Archive and restored state hashes were stable. The revision 26 dry-run matched both its UTC+01:00 equivalent and the retained preview. See archives.log.
- The isolated Pages build reproduced all 350 data files. All 698 compressed variants decoded to their originals. The repository base and fallback shells matched. Test-PortalDevServer.ps1 served the deep link and JSON alongside the earlier controls. See artifacts.log and dev.log.
- The package audit used the local NuGet advisory cache from 12 December after live DNS failed. `dotnet list World.GOV.sln package --vulnerable --include-transitive --no-restore` reported no known vulnerable packages in that snapshot. See audit-cache.log. No dependencies were added.

## Browser verification

Headless Edge on loopback exercised the local Pages artifact. The default private pipe timed out and long sessions exited. An ignored copy of Test-InstitutionalPortal.mjs used an ephemeral loopback WebSocket and divided the same route checks into three 19-route batches per language. All 57 samples per language passed at 14 sizes, including the register directory, resolved ticket and vulnerability detail. See en-US and da-DK logs with offsets 0, 19 and 38.

Four interaction batches passed with no reported failures (first.log, middle.log, history.log, last.log). The register checks covered absent capability with zero register requests, a simulated 503 and retry, Danish and English headings, keyboard entry into the successful ticket, English fallback, the vulnerability link, postmortem and pattern targets and the request allowlist. Prior publication checks used the retained 4.3 and 4.4 Pages data. These are emulated viewports. No actual device or live site was used.

## Performance

The authored compact register is 2,902 bytes. It shares the 322-byte postmortem index. The register journey allows only these datasets, manifest and locales. The large fixture contains no register. It measures backward compatibility and baseline cost. The retained seed 4202 fixture contains 200 countries, 10,000 incidents and 200 postmortems. Two content benchmark exports took 11.90 and 12.40 seconds and matched across 11,905 files and 73,701,249 bytes. The historical projection matched the prior digest and compiler comparisons agreed. Desktop and constrained mobile landing each requested three datasets totaling 8,379 decoded bytes. Timings are local with uncontrolled caches. See scale-benchmark-final.json, desktop.log and mobile.log.

## MCP test fixture verification

The first full run and targeted retry failed during setup for RejectsLinkedAuthoredPathsAndResourcePaths and StagingChecksEveryPathAndEnforcesTransportRecordAndBatchLimits. Windows denied junction creation (test.log and retest.log). The [test helper](../../tests/World.GOV.Tests/McpProcessTests.cs) still attempts a junction first on Windows. If that fails, it creates a real directory symbolic link, verifies the reparse-point attribute and checks the resolved target. Failure to create or verify the link fails the test. The MCP process and its security assertions are unchanged.

Both tests passed in isolation and in the complete Release suite using the symbolic link fallback. This environment could not exercise the junction branch successfully. See link-focused.log and link-suite.log. Full validation and git diff --check passed.

The [5.7 handoff](revision-5.7-handoff.md) is documentation only. No 5.7 implementation has started.
