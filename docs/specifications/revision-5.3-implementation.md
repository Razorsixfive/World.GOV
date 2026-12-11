# Revision 5.3 Historical Compiler and Virtual Git implementation

**Checkpoint** · 11 December 2026. **Scope** · Revision 5 master specification §8. [Master specification](revision-5.0.md#8-revision-53--historical-compiler-and-virtual-git) · [Tracker](revision-5-tracker.md) · [Intake handoff](revision-5.3-handoff.md) · [Revision 5.4 handoff](revision-5.4-handoff.md)

## Baseline and implementation

Intake started at `b44e6f264fd221147cbed728521249e890e37983` on a clean `main` tracking `origin/main`. That checkpoint includes the verified Revision 5.2 relationship graph and Blazor package servicing to 10.0.16. The retained seed 4202 projection digest and two copied canonical archive projections were the comparison controls. [Revision 5.2 evidence](revision-5.2-implementation.md) · [Servicing checkpoint](../dependency-maintenance.md#december-2026-security-servicing)

- Added `compile`, `diff` and `dependencies` and a bilingual browser compiler at `history/compiler`. The shared Core implementation reuses the established interval projection and historical incident cutoff. The compiler builds one versioned JSON snapshot per selection with recorded government arrangements, institutions, evidence, transitions, incidents, relationships and supported incident locations. Comparisons carry both input selections' evidence and changes in record presence and timing.
- Reused the graph index and Territorial Registry in the compiler input. Added a versioned per-country dataset to the existing static manifest, consumed through the bounded publication reader. The original historical state, graph, trace, timeline and real Git paths remain compatible.
- Reused the existing `SIM-` identities for virtual log and show, added period and transition tags, and implemented bisect as evidence-window ranking. Fork, merge, revert and cherry-pick list virtual views of explicit reviewed relationship annotations. Existing graph, blame and checkout are available under the virtual command as aliases.
- The version 1 authored relationship schema adds an optional `virtualOperation` property with semantic validation. Inputs that omit it retain their existing semantics and serialization. Compiled output is derived data. No authored historical records, government state contracts, production workflows, dependencies or canonical storage changed. [Architecture and limits](../architecture/ADR-015-historical-compiler.md) · [Usage and evidence policy](../historical-compiler.md)

## Verification

Logs and local artifacts are under ignored `.artifacts/revision-5.3/`. Tests used Windows 11 x64. The repository SDK was 10.0.404 with runtime 10.0.15. The isolated Pages build and development host used the retained serviced SDK 10.0.405. Browser checks used Chromium on loopback.

| Check | Evidence |
| --- | --- |
| Release build | `dotnet build World.GOV.sln -c Release` passed with zero warnings and zero errors. See `build.log`. |
| Release tests | `dotnet test World.GOV.sln -c Release --no-build` passed all 251 tests, with 235 application tests and 16 analyzer tests. Zero failures or skips. Compiler regressions cover dated and unordered records, disputes, shared identities, positive and rejected virtual annotations, round-trip equivalence, resource cutoffs, older manifests and invalid published inputs. See `test.log`. |
| Complete authored catalog | `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` passed for two countries, 22 incidents and 48 registered sources. See `validate.log`. |
| CLI process and deterministic selections | Denmark 1850, German reunification, both comparison forms, dependency selection and virtual commands passed. Repeated outputs matched byte for byte. Invalid dates, duplicate flags, an unknown country and a country outside the bisect scope returned exit code 1. Four operation annotations were exercised on copied synthetic data. Graph, blame and checkout aliases matched the established commands. Git refs remained unchanged. See `cli-checks.log`. |
| Archive and runtime compatibility | Local copies of `0447661` (revision 26) and `7ff17d2` (revision 25) restored and passed complete publication verification with 47 cases and 105 reports each. All 261 government files and 342 previously published files matched per pin. The manifest and locales changed and two compiler files were added. Same-time repeat exports matched on all 346 paths per pin. Copied archive and restored state hashes stayed fixed. Active scheduler previews returned 32 operations and matched the retained baseline byte for byte for each of four timestamps. Equivalent UTC and UTC+01:00 previews whose supplied dates agreed also matched each other. See `archive-checks.log` and `utc-scheduler.log`. |
| Pages build and asset integrity | Verified the public projection from the copied revision 26 state. The local artifact matched all 346 exported files. All 690 compressed data variants decoded to the corresponding files. The repository base path and fallback shell matched. The serviced loopback development host served the compiler deep link and data plus the existing graph and registry paths. See `pages-verify.log`, `artifact-compatibility.log` and `devserver.log`. |
| Browser checks | Chromium completed 46 route samples in each of English and Danish at 14 viewport sizes, with zero reported failures. The compiler journey checked direct URLs, loading only the two selected country inputs, source-backed incident geography, the accessibility tree, older-publication behavior and recovery from an advertised unavailable file. See `pages-browser.log`. |
| Dependency audit | The official configured NuGet source returned no known vulnerable packages for the restored solution in `dotnet list World.GOV.sln package --vulnerable --include-transitive`. See `nuget-audit.log`. |

## Performance and limits

The seed 4202 large profile contains 200 countries and 10,000 incidents. Two Release CLI benchmark passes in one process matched across 11,704 paths. The original historical projection repeated the Revision 5.2 digest `41b440496f83dbefb7b0ee44bb9d6404d15bd7bd8e36a5f1fcbd0163e16fd5ee`. The 200 compiled same-country comparisons repeated digest `6447186d9dc32fe4e86cb14b0f0e5e40a874fdc48efdc292dcf7a5c5414052ef`. Across both passes, no country hit the compiler cap. The dedicated cutoff regressions exercise transfers above the cap and comparisons with a limited input.

| Workload | First pass | Warm pass |
| --- | ---: | ---: |
| Complete fixture export | 15.71 s | 16.15 s |
| Read and deserialize 200 compiler inputs | 320.0 ms | 258.5 ms |
| Compile and compare two dates for each country | 103.0 ms | 39.8 ms |
| Densest dependency selection (950 rows) | 1.34 ms | 0.65 ms |
| Peak CLI working set | 208.3 MB | 216.5 MB |

The 200 compiler inputs total 10,015,590 bytes. The largest is 1,101,241 bytes for QAA. The whole export is 73,186,258 bytes. Landing data increased from 8,322 to 8,349 decoded bytes, with three requests in both phases. The benchmark ran on the 12-logical-processor Windows host with uncontrolled OS caches and overlapping verification activity. Its timings describe observed runs, including per-country read and processing costs. They do not isolate filesystem contention. See `scale-benchmark-final.json` and `artifact-compatibility.log`.

The warmed app's dense QAA comparison used two requests totaling 1,107,915 decoded bytes, including manifest refresh. It took 1.06 s at 1440 × 900 and 3.70 s at 390 × 844 with 60 ms latency, 15 Mbps downstream and 2× CPU slowdown. The relationship section opened in 29 ms and 51 ms respectively, with zero data requests. Keyboard paging used the loaded input and each results page displayed at most 20 records. Peak renderer working sets across the complete scale journeys were 344.1 MB and 304.9 MB. See `scale-browser-desktop.log` and `scale-browser-mobile.log`.

## Acceptance evidence

| Revision 5.3 criterion | Evidence |
| --- | --- |
| Deterministic compilation | Repeated CLI JSON, country inputs, both scale comparison digests and complete export paths and bytes matched. |
| Incomplete and disputed evidence | The compiler retains gaps, indeterminate dates and disputed evidence independently. Synthetic tests include exclusive boundaries, year versus exact-day selections, a non-Gregorian relationship, multiple competing sources and explicit resource cutoffs. |
| Provenance in historical diffs | Rows present on one side retain their evidence in that side's snapshot. Tests cover record presence, timing and relationship attribution, source titles and IDs, cutoff date boundaries and shared incident identity. |
| Existing historical projections | The seed 4202 projection digest matched the previous revision. Existing checkout and trace outputs matched the alias outputs. The government archive comparisons confirmed backward-compatible public output. |
| Separation of virtual and real Git | Virtual commands used historical IDs and approved annotations, ignored a real commit hash as an observation ID and left Git refs unchanged. Existing authentic commands retain their paths. |
| CLI and browser-compatible compilation and comparison | Both surfaces use the same Core result and evidence contract. Static country inputs, browser route locality, evidence links and legacy capability fallback were checked. |
| Bounded and benchmarked large catalog | The 10,000-incident fixture, dense relationships, request counts, output bytes and desktop and constrained-mobile timing are recorded above. |

## Limits and next checkpoint

The authored catalog has selective period and incident evidence. Its proposed German edges still await editorial admission, so the dense dependency, dispute and virtual operation checks use synthetic data. The compiler shows sourced incident locations where available. Historical territorial extent remains unknown. Relationship projection uses direct scoped edges and applies no transitive or causal inference. Above the byte or record cap, a country returns an explicit resource-limit result. Mobile results are from emulation.

The scheduler cross-midnight comparison exposed an inherited display limitation. Equivalent instants with different local dates produced the same case IDs and operation counts, with two fictional deadline strings reflecting the supplied local date. The retained Revision 5.2 servicing binary reproduced each result byte for byte. This behavior is in the fictional report formatter. The copied state hash stayed fixed.

Revision 5.4 planning covers the visitor journey, historical cartography and accessible alternatives using the verified data contracts. [Architectural and implementation handoff](revision-5.4-handoff.md)
