# Revision 5.5 Historical Postmortems and Root Cause Analysis implementation

**Checkpoint** · 12 December 2026. **Scope** · Revision 5 master specification §10. [Master specification](revision-5.0.md#10-revision-55--historical-postmortems-and-root-cause-analysis) · [Tracker](revision-5-tracker.md) · [Intake handoff](revision-5.5-handoff.md) · [Revision 5.6 handoff](revision-5.6-handoff.md)

## Baseline and implementation

Intake started at `d5c7d15963aca2dac8369bf1d7c1f3f679ce2a0c` with a clean `main` tracking `origin/main`. Revision 5.4's verified Pages artifact, seeded scale profile and copied revisions 25 and 26 were the controls. The proposed German relationships remain in separate editorial review. [Revision 5.4 evidence](revision-5.4-implementation.md)

- Added optional version 1 country sidecars for attributed summaries, context, a dated timeline, contributing factors, competing interpretations, impact, institutional responses, corrections, outcomes, recurrence and lessons. The report retains its place, period and editorial reference. Every analytical claim reuses `HistoricalContext` and resolves exact source IDs. Unknown or unquantified sections can supply an evidence-gap note.
- Reused the country catalog, schema reader, historical dates and typed graph. Linked timeline steps retain the incidents' dates and precision. Explicit relationship links retain their attribution, period, semantics and supporting evidence. Context links do not establish causal claims.
- Added two source-checked analyses covering the 1915 Danish suffrage reform and Berlin Brandenburg Airport's delayed opening. Both keep uncertainty where their reviewed source sets leave gaps. An authored fictional response uses its own disclosure. The synthetic fixture exercises a governed pattern link, a disputed historical edge, and distinct accounts with separately cited sources. [Case and authoring guide](../historical-postmortems.md)
- Added the bilingual static directory, shareable single-report and comparison URLs, and links from the Museum and incidents. Comparison preserves the complete reports and their original contexts. The browser loads an optional bounded index and each selected report from the existing publication cache. [Architecture and limits](../architecture/ADR-017-historical-postmortems.md)
- The addition leaves the incident and government contracts, archived state, scheduler entry points, live workflow permissions and editorial approval flow intact. Revision 5.6 owns the fictional issue and vulnerability catalogs. Revision 5.7 owns broader reviewed achievement and constructive-pattern coverage.

## Verification

Verification ran on Windows 11 x64. The repository SDK and runtime were 10.0.404 and 10.0.15. The isolated local Pages artifact and development host used the retained serviced SDK 10.0.405. The browser checks used headless Chromium on loopback. Logs and local verification artifacts are under ignored `.artifacts/revision-5.5/`.

| Check | Evidence |
| --- | --- |
| Release build | `dotnet build World.GOV.sln -c Release` completed with zero warnings and zero errors. See `release-build.log`. |
| Complete Release suite | `dotnet test World.GOV.sln -c Release --no-build` passed 246 application and 16 analyzer tests with zero failures or skips. Eleven targeted cases cover authoring references, unknown timing and impact, separate attribution, older catalogs, stale output removal and bounded browser reads. See `release-test-final.log`. |
| Full authored validation | `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` passed for two countries, 22 incidents and 48 registered sources. See `release-validate.log`. |
| Local Pages artifact | The repository base path and fallback shell matched. The output reproduced 349 exported data files and all 696 compressed data variants decoded to their originals. `government verify-publication` passed for copied revision 26 with 47 cases and 105 reports. See `artifact-verification.log` and `pages-projection.log`. |
| Bilingual browser and previous publications | The Pages harness sampled 54 routes per locale at 14 sizes with zero reported failures. It checked the comparison and incident round trip, keyboard selection and fiction disclosure, the two named reports in the accessibility tree, Danish interface and English fallback, invalid selection, retry after an advertised report returned 503, and zero postmortem requests when the capability was absent. The broader checks also used retained Revision 4.3 and 4.4 publications. See `pages-browser-verified.log`. |
| Development host | `scripts/Test-PortalDevServer.ps1` served the postmortem comparison link, index and detail alongside the museum, compiler, graph, registry and country controls. See `devserver.log`. |
| Copied archive compatibility | Revisions 26 (`0447661`) and 25 (`7ff17d2`) restored and passed complete public projection verification. All 261 government files and 344 of the 346 previous publication files matched Revision 5.4 for each pin. The manifest and locales changed and three postmortem files were added. All 349 files matched repeated fixed-time exports. Copied archives and restored states retained their hashes. The revision 26 midday UTC dry-run matched both its UTC+01:00 equivalent and the retained preview. See `archive-verify-complete.log`. |
| Dependency audit and workspace | `dotnet list World.GOV.sln package --vulnerable --include-transitive` returned no known vulnerabilities from the configured NuGet source. Git refs match intake and `git diff --check` passed. See `nuget-audit.log` and the ref snapshots. |

The default execution sandbox could not start the Windows MSBuild task host. The approved local tool runs supplied that dependency. The validator caught a locale key whose English value differed from its source text. The key and Razor lookup were corrected. A rebuild attempted while an earlier test host still held DLLs was retried after that runner released them.

## Performance

The large seed 4202 fixture contains 200 countries, 10,000 synthetic incidents and 200 synthetic postmortems. Two Release exports matched across 11,905 paths and 73,701,249 bytes, taking 17.92 and 15.32 seconds on the 12-logical-processor verification host. The historical projection and compiler comparison digests matched Revision 5.4. The fixture landing retained three data responses totaling 8,379 decoded bytes, an increase of 30 bytes for the manifest capability. See `scale-benchmark-final.json` and `artifact-verification.log`.

The authored report directory is 322 bytes. The two details are 7,533 and 5,339 bytes. The direct comparison journey checks the directory and these two details alongside the shared manifest and locales. The scale timings below include manifest refresh on navigation and are measured over loopback. The constrained profile uses 60 ms latency, 15 Mbps downstream, 5 Mbps upstream and 2× CPU slowdown.

| Action | Data requests | Decoded bytes | Transferred bytes | Desktop 1440 × 900 | Constrained 390 × 844 |
| --- | ---: | ---: | ---: | ---: | ---: |
| Open the directory | 2 | 33,925 | 34,525 | 172 ms | 533 ms |
| Open the QAA report with the index warm | 2 | 11,272 | 11,872 | 214 ms | 475 ms |
| Add QAB with QAA warm | 2 | 9,132 | 9,732 | 61 ms | 160 ms |
| Open the fictional response | 0 | 0 | 0 | 6 ms | 16 ms |

Peak renderer working sets were 345.3 MB desktop and 320.6 MB constrained across the full scale journeys. Browser checks ran alongside other verification. OS caches were uncontrolled. See `scale-desktop.log` and `scale-mobile.log`.

## Acceptance evidence

| Revision 5.5 criterion | Evidence |
| --- | --- |
| Historical analysis remains attributable | Authors or publishers and precise source IDs appear per claim. Targeted tests check missing or mismatched sources, attribution and provenance. The published reports retain source titles and link to the matching registered sources. |
| Satirical interpretations cannot overwrite factual analysis | The claim model and timeline carry historical evidence. The separate fictional field has no evidence member and cannot enter claim enumeration. Browser checks opened the separate disclosure using the keyboard. Existing government projections matched byte for byte. |
| Historical outcomes are represented without invented metrics | The authored reports describe observable outcomes in prose and state the limits of impact and recurrence coverage. The scale report exercises an explicit missing-measurement state. Validation rejects a section with neither a claim nor an evidence-gap note. |
| Disputed explanations remain visible | Synthetic checks retain two named explanations, their separate citations and the dispute note, plus a disputed graph edge. Validation rejects two otherwise competing explanations assigned to the same sole attribution. |
| Comparative postmortems preserve their original context | Integration and browser checks preserve each report's source set, dates, period, place, language and uncertainty. The accessible document exposes two individually named articles. |
| Existing incident records remain compatible | Prior serializers and URLs continued to serve incidents. The legacy sidecar-free fixture validates and reexports the same incident bytes. Canonical and older publication journeys exercised the incident pages and their source links. |

## Limits and next checkpoint

The two authored cases rely on their registered institutional sources and explicitly describe where those sources leave competing explanations unresolved. The dispute, graph and fictional pattern cases use synthetic data for verification. Authored report prose currently uses English. The site uses emulated viewports and constrained networking, and archive verification uses local copies. Release remains subject to ordinary maintainer source review and authorization. [Editorial policy](../editorial-policy.md)

Revision 5.6 is planned. Its handoff covers fictional issue identities, vulnerability classifications, existing patterns and diagnostics, historical references and the persistence decision. [Architectural and implementation handoff](revision-5.6-handoff.md)
