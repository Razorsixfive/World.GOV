# Revision 5.4 Interactive Historical Museum implementation

**Checkpoint** · 12 December 2026. **Scope** · Revision 5 master specification §9. [Master specification](revision-5.0.md#9-revision-54--interactive-historical-museum) · [Tracker](revision-5-tracker.md) · [Intake handoff](revision-5.4-handoff.md) · [Revision 5.5 handoff](revision-5.5-handoff.md)

## Baseline and implementation

Intake started at `53e2898a90af9ab8c1b4b7d6a020d3557a933989` with a clean `main` tracking `origin/main`. The branch contained the verified Revision 5.3 compiler, virtual history and relationships. The copied canonical archives and seed 4202 digests from that phase served as controls. [Revision 5.3 evidence](revision-5.3-implementation.md)

- Added the bilingual `/museum` route with shareable dates, comparisons, selected events and three curated exhibits. The links use existing Denmark and Germany records. The voting-rights exhibit uses the documented 1915 constitutional reform.
- Reused the bounded compiler publication reader and Core projection for the interactive event timeline, institutional diagram, constitutional changes and country or date comparisons. Institutional branches group the same records represented by headings and lists. Comparison rows retain each selection's own sources. A visitor can open the same selection in the existing compiler.
- Integrated sourced relationships and incident places using the graph and Territorial Registry inputs already in the compiler. Historical place links open the corresponding area in the separately labeled modern reference registry at the incident date. The museum shows historical boundaries as unknown.
- Added the optional `view=history` incident entry point. The visitor can move from an event and its evidence to a linked constitutional change, choose technical or satirical views, and follow the original incident relationships. Technical diagnostics remain English and fictional material is visibly labeled.
- Extended the browser reader to reject malformed incident references, invalid transition pointers and malformed place feature IDs before rendering. No historical records, authored schemas, dataset paths, dependencies, state contracts, or workflow permissions changed. [Architecture and limits](../architecture/ADR-016-historical-museum.md) · [Visitor guide](../historical-museum.md)

## Verification

Verification ran on Windows 11 x64. The repository SDK and runtime were 10.0.404 and 10.0.15. The isolated local Pages artifact and development host used the retained serviced SDK 10.0.405. Browser checks used Chromium on loopback. Logs and local artifacts are in ignored `.artifacts/revision-5.4/`.

| Check | Evidence |
| --- | --- |
| Release build and tests | `dotnet build World.GOV.sln -c Release` and `dotnet test World.GOV.sln -c Release --no-build` passed. The full suite includes 235 application and 16 analyzer tests and now checks null, cross-country and missing-period transition references in compiler input. See `release-build.log` and `release-test.log`. |
| Complete authored catalog | `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` passed for two countries, 22 incidents and 48 registered sources. Repeated authored Denmark compilation matched and both CLI comparison forms returned changes. See `release-validate.log` and `cli-controls.log`. |
| Local Pages artifact | The rewritten repository base path and fallback shell matched. The output reproduced 346 data files and all 690 compressed variants decoded to their corresponding originals. `government verify-publication` passed for copied revision 26 with 47 cases and 105 reports. See `artifact-final.log` and `pages-projection-final.log`. |
| Bilingual browser and prior publications | The Pages harness exercised keyboard selection and evidence disclosure, direct links and browser history, exact and invalid dates, same- and cross-country comparisons, an event outside the cutoff, evidence links, history-first related incidents, locale fallback and optional English Developer output. It completed 51 route samples per locale at 14 sizes with zero reported failures. The checks included ordinary incident views, older publication fixtures, absent compiler capability and retry after an advertised input returned 503. See `pages-browser-verified.log`. |
| Local development host | `scripts/Test-PortalDevServer.ps1` served the museum and compiler deep links, their shared compiler file, and the graph, registry and country controls. See `devserver-final.log`. |
| Pinned archive compatibility | Copied revisions 26 (`0447661`) and 25 (`7ff17d2`) restored and passed complete public projection verification. All 261 government files and 344 of 346 files per pin matched Revision 5.3. Only the manifest and locale index changed. All 346 files matched on fixed-time repeats. Both copies and restored states kept their hashes. The revision 26 midday UTC dry-run matched both its UTC+01:00 equivalent and the retained previous output. Git references matched intake. See `archive-verify-final.log` and `cli-controls.log`. |
| Dependencies | `dotnet list World.GOV.sln package --vulnerable --include-transitive` returned no known vulnerabilities from the configured NuGet source. See `nuget-audit.log`. |

The default execution sandbox could not start the Windows MSBuild task host. The approved local Release build completed with zero warnings and zero errors. The test and browser rehearsals caught a duplicate locale key and a changed first keyboard destination in the History menu. The duplicate was removed and the original first destination was restored. The browser harness now selects the Developer button by its English-language control instead of its position.

## Performance

The seed 4202 large profile contains 200 countries and 10,000 synthetic incidents. Two Release benchmark passes produced identical bytes on 11,704 paths. Both retained the 5.3 historical projection digest `41b440496f83dbefb7b0ee44bb9d6404d15bd7bd8e36a5f1fcbd0163e16fd5ee` and comparison digest `6447186d9dc32fe4e86cb14b0f0e5e40a874fdc48efdc292dcf7a5c5414052ef`. No country reached the compiler cutoff in this fixture. The full export was 73,186,258 bytes. The overview used three data responses totaling 8,349 decoded bytes, matching the prior fixture. `scale-benchmark.json` and the artifact comparison log record the measurements.

The browser runs compare a 1440 × 900 viewport with a constrained 390 × 844 viewport at 60 ms latency, 15 Mbps downstream and 2× CPU slowdown. The data counts below include any manifest refresh. The directory was already warm when opening the museum landing. QAA was warm when adding QAB to the comparison. The table reports local loopback observations.

| Museum action | Data requests | Decoded bytes | Transferred bytes | Desktop | Constrained mobile |
| --- | ---: | ---: | ---: | ---: | ---: |
| Open museum landing | 1 | 6,674 | 6,974 | 126 ms | 155 ms |
| Open QAA institutional diagram | 2 | 1,107,915 | 1,108,515 | 866 ms | 3,426 ms |
| Switch to the dated timeline | 0 | 0 | 0 | 6 ms | 19 ms |
| Open the incident geography list | 0 | 0 | 0 | 6 ms | 11 ms |
| Add QAB to the comparison | 2 | 53,323 | 53,923 | 118 ms | 371 ms |

Peak renderer working sets across the complete scale journeys were 334.5 MB and 301.2 MB. The Windows host had 12 logical processors. OS caches were uncontrolled and other verification ran concurrently. See `scale-desktop-final.log` and `scale-mobile-final.log`.

## Acceptance evidence

| Revision 5.4 criterion | Evidence |
| --- | --- |
| Visualizations generated from supported records | Pages checked the Rigsdag diagram, the dated incident timeline, source-backed constitutional links, the documented voting-rights exhibit and the Bonn place record. Seed 4202 checked a dated diagram, an attributed disputed relationship with two sources, and the linked place with a negative-year date. |
| Historical and fictional content clearly distinguishable | The historical incident view initially rendered the historical account and source list. Separate Developer and Satire controls revealed the existing labeled sections. Related incident links preserved the historical-first view. Copied government projections matched. |
| Visible historical uncertainty | Pages covered an unknown arrangement and an event outside the selected coverage. The scale run checked unknown timing, a visible dispute note and both supporting source links. Existing projection tests cover possible periods, inexact calendars and input cutoffs. |
| Mobile usability | Pages sampled two locales at 14 sizes, checked the diagram disclosure in the accessibility tree and exercised keyboard selection and browser history. The constrained scale run exercised the timeline, evidence, comparisons and geography. |
| Route-specific publication | Direct exhibit requests used the directory and one compiler file in addition to the manifest and locale catalog. The scale harness measured each section and verified data dependencies. Sections reused the loaded input. The older manifest test fetched no compiler file. |
| Static operation | The actual Pages artifact ran on loopback in a browser. The museum used semantic HTML and CSS for diagrams and geography lists and loaded no map geometry. Registry links used the existing local renderer on its own route. |

## Limits and next checkpoint

The exhibit set is selective and based on existing reviewed records. The authored catalog has limited relationship coverage, so dispute and dense-graph checks use synthetic data. Historical geometry has no reviewed input. The museum presents documented incident places and unknown boundaries. The institutional diagram expresses recorded grouping and supplies no chain of command or causal inference. The browser measurements use emulation, and verification used local copies of the prior archive pins.

Revision 5.5 planning covers attributable historical postmortems, competing explanations and contextual comparisons. Its authored model, validation and experience remain a separate phase. [Architectural and implementation handoff](revision-5.5-handoff.md)
