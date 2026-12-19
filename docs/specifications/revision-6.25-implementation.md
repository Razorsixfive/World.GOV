# Revision 6.25 implementation record

19 December 2026. Local work in progress. [Handoff](revision-6.25-handoff.md) and [persistent obligations](revision-6-tracker.md#622-obligation-review). Both release slots remain empty. No government state change, remote change, signing or deployment was requested or performed.

## Baseline and authority

GitHub push checks reported success for the following pre-edit heads. These observations cover those commits only.

| Repository | Local HEAD | Successful workflows |
| --- | --- | --- |
| World.GOV | 5b6031f1924d87f224af8dfa4905b189db7d059c | CI, Ecosystem compatibility, Deploy GitHub Pages |
| World.GOV.Content | 249d32cf429cc00303d5339d6ecccc4d3884c3f8 | Validate editorial data |
| World.GOV.Experiments | 5c921f10e5eb40fbe1fe188b736d2eae0da3f978 | Verify research projection |

The hosted compatibility workflow uses Content 3c9a496cece8ff19385bf8d673c664ca80c33c00 and research 028086d0986f8a152375e8a0e315ec92b7da1b2e. The 46 editorial files and compact study match those paths at the respective local heads. Both sibling readers pin engine 580a9af603e27126b0be1404643a2b6e8e70ac50. The [candidate dossier](revision-6.24-implementation.md) remains authoritative for those versions, attribution and private evidence. No change to release inputs or historical pins.

## Implementation and boundaries

- [Country Creator](../content-studio.md) serializes a review envelope. CountryDraft uses existing source and incident fields. CommunityPreview treats each explicitly supplied private input as untrusted. CatalogReadScope bounds reads, ContentProfiles resolves the dependency graph and ContentCatalog reads virtual files with the existing schemas. StaticSiteExporter produces the private projection. A bundled extension appends sources, incidents and standards without replacing an executable registration.
- Website catalogs provide selector eligibility independently of historical language availability. Translation Studio compares keys, validates slots and keeps local publication metadata. An imported file requires source review. Inline incident titles remain in the record. [MCP](../mcp.md) returns templates and advisory inline results without enabling writes. CLI checks files separately.
- The early theme script uses system preference, a dedicated storage key and a live media listener. The layout uses translated native controls. Engineering reads the published country index and reports extension assemblies separately from incident counts. Candidate observations are separate from receipts.
- Private discovery does not expand editorial-v1 release ownership. A new country cannot be selected in a signed production profile by adding a draft file. Generalized reviewed external ownership, arbitrary repository admission, more detailed owner provenance and signed support for additional country sets remain unresolved.
- Historical translation proposals cover country display names and incident, standard and postmortem titles. Full document translation, field-level revision histories, full namespace filtering and published localized country name maps remain open. Existing contracts keep technical standards in English. Advanced history documents use JSON editing. The country importer reads the new envelope, not an arbitrary previous pack directory. Language codes follow the existing schema subset. No claim of comprehensive accessibility, contrast, visualization, physical-device, secondary-browser or scale verification.

## Local checks and failures

The Release build completed with zero warnings and zero errors. The full fixture-enabled run passed 482 application and 17 analyzer tests. Full reference validation reported two countries, 22 incidents and 48 registered sources. The isolated browser modes in scripts/Test-InstitutionalPortal.mjs use WORLDGOV_BROWSER_STUDIO=community for draft creation, records for translated title proposals and discovery for the combined private ZZ/fr-FR projection. WORLDGOV_BROWSER_THEME=1 checks preference changes and the map. WORLDGOV_BROWSER_DARK=1 with WORLDGOV_BROWSER_AUDIT=locales selects the dark route audit. Use a fresh trimmed shell with matching data for each run.

The first parallel build could not start a sandboxed WebAssembly task host. Running the local build with the task host available resolved it. A concurrent rebuild hit locked test DLLs. Sequential builds succeeded. Initial Python link tests needed a private filesystem with hard-link support. The label audit found literal direction codes and prompted translated labels. The 33 Python checks passed after correction.

The first browser fixture inadvertently served old language files. A separate fresh shell and a Danish label assertion caught the mismatch. A trimmed browser build could not restore SortedDictionary until its constructor was preserved. After correction headless Edge created, saved, restored and downloaded ZZ.country.json and fr-FR.json. The draft contained a source, a standard, a year-precision incident and its French title. CLI checks succeeded. The private export contained ZZ in the countries, search, Studio and public incident API projections. The partial French file exported in an isolated input tree and the existing LF lock still validated. The theme run checked light, dark, live system changes, independent Danish selection, reload, navigation, blocked storage and Studio widths 320, 375, 768 and 1280. All 22 existing bilingual proposal round trips and the single-key translation scenario passed.

The first sparse test lacked the community issue registry. Git archive also applied working-tree conversion on Windows. Raw git cat-file blobs checked against object IDs resolved the mismatch without changing the LF lock. Content validated with two countries and 42 incidents. The council file validated with SHA-256 1472d267cec92b29002edb3144d5499daa95f0253c06a82fb80803171ad3e785. The first four-way run encountered sandbox rename restrictions. Another detected a concurrent source edit. A stable run then matched repeat and withdrawal trees in all four configurations. Reproduce with the [local rehearsal commands](../ecosystem-release.md#rehearse-locally).

A second Edge session loaded the combined private ZZ and fr-FR projection. The country card linked to ZZ, missing French interface text used English, the country filter isolated the translated incident title and the standard opened by its stable ID. The original website and history projections remained separate.

The retained standalone Laboratory SDK installation passed 25 tests under its existing job limits. Its build receipt 95b7631752f138894529b5b39fe7765a1375570f39da2c93d89021d342f77f29 is historical. This does not certify a newly built bridge. Independent of portal integration, verification and policy-free replay on the original study installation matched council 5648a6cf9c23509c009e0a4d7c60486f6ca2b97b708f85238c679c077c862ae4 and expanded d18114a263830798747fdf61e4aa0f9176cbeb0e07dd5eea74efa85383026eb4. The compact projection reproduced all 62,724 bytes, including failures. No independent reviewer attestation is implied.

The route harness observed 76 reference routes in Danish and English at 375, 768 and 1280 pixels, 456 observations per pass. The first pass used browser defaults. A second forced dark mode, checking the resolved theme at every route. Both passed width assertions. The later map change shares the legend palette with the canvas and redraws on a theme change. The targeted Edge rerun confirmed changed canvas pixels. Width checks are not a full contrast or accessibility audit.

The Engineering browser check rejected a fourth startup request for the country index. The page now shows country IDs from the manifest and fetches the detailed list on request. The retest used three requests per language, 14 disclosures and 15 viewports in each language, including the accessibility checks. The combined ZZ and French fixture also passed the explicit load test. Navigation exercised 17 viewports per language.

The historical editor exported four French review drafts in a trimmed build. Independent reference checks matched the wording of DE, DE-1940-001, GOV-DE-001 and DE-PM-2020-BER. The original German inventory at 0afc8ec14d5bb986e897b873a3519a2cbf30cdab validated with the original Windows and LF locks, and the standalone production lock passed. A first nested recovery input was correctly refused until isolated outside the engine root.

| Final private rehearsal | Files | Publication prefix | Tree prefix |
| --- | ---: | --- | --- |
| Reference | 104 | ea292f317dcc | e18e76e921ea |
| Content | 153 | fa8bb9d8af93 | a81656447bce |
| Research | 105 | 2f7750098257 | a42a1fb3114d |
| Both | 154 | 0c168f8f1d3b | 92f251ba903e |

These prefixes describe static data with SOURCE_DATE_EPOCH 1796299200. The portal shell and Engineering receipts are measured separately.

## Documentation audit

Git listed 272, 16 and 8 Markdown files respectively before consolidation. All 50 historical handoffs are named by retained implementation reports. Removing them would break the evidence links. No handoff, report, specification, ADR, fixture or lock was deleted or moved. Master specifications preserve original acceptance context. The portal inventory and integration audit preserve historical limitations. The historical German recovery procedure still requires the exact original checkout. Consolidation removed duplicate architecture tables, milestone introductions, temporary handoff links and repeated status sections from the three README files. AGENTS, Studio, CLI, translation, MCP and contribution guidance now point to current workflows. The Engineering collector discovers reports by filename and displays the newest 24. Its admission registry remains distinct from report discovery. The baseline comparison covered 66 report and Engineering JSON files. All retained their original hashes. The added report brings the same inventory to 67. The local collector generated Engineering for 6.25. Local Markdown targets in the three READMEs, AGENTS, contribution guides, trackers and revised Studio and MCP documentation resolved. Eight YAML workflows parsed and external actions had immutable SHA references. No diagram rendering claim.

The synthetic state export was initially rejected by publication verification because no build status was supplied. After the successful Release build, a fresh local export with explicit build status verified revision 1, five cases and five reports. The synthetic input SHA-256 stayed 4db7195832ed729cb99257a53d7c28bb9d0a908a26e65c6cad72cbe926621af7. The post-consolidation four-way rehearsal matched all repeats and rollback outputs with 104, 153, 105 and 154 files for standalone, editorial, research and combined selections.

## Resumed verification

After an interrupted MSBuild run lost worker processes, a sequential Release build completed with zero warnings and errors. The fixture-enabled rerun passed all 482 application and 17 analyzer tests without skips. Validation again counted two countries, 22 incidents and 48 registered sources. The final four-way export and withdrawal digests still match the table above.

An Edge journey stopped on Denmark's historical state page. Two subsequent Edge launches closed before the browser connection was ready. Chrome for Testing 142 completed the history interaction. The default browser run then reported six failures because it expected four fixed demonstration cases and checked a closing balance in one of them. The isolated state instead uses generated GOV case IDs. The Pages harness reads those IDs from the published case index. The local Pages rehearsal uses a separate shell with the /World.GOV/ base, matching compressed variants and identical 404.html.

The CLI generated and benchmarked a private small fixture with seed 625191, ten countries and 100 incidents. The trimmed browser requested three cold landing datasets on both desktop and simulated constrained mobile. Cold and warm home times were 1,134 and 693 ms at 1440 × 900 and 8,275 and 1,805 ms at 390 × 844. Concurrent checks and uncontrolled OS caches make these observations unsuitable as regression thresholds. The MCP scale harness rejected this alternate seed as designed and was rerun on its prescribed seed 4202.

The local Pages run completed with zero failures, including 60 route samples per language at 15 widths, the library, postmortems, Historical Museum, visitor and fictional government journeys. It used WORLDGOV_BROWSER_CANONICAL_PAGES=1 and Chrome for Testing against the expanded synthetic publication. This does not verify the separate fixed demonstration balance. A repeat file-link check covered 487 local targets across the changed Markdown in all three trees. All 66 prior evidence hashes still matched.

The retained seed 4202 large browser fixture timed out at the museum in both modes. Its QAA compiler input contained zero periods. A fresh seed 625191 export contained the expected period. With 200 countries and 10,000 incidents the desktop and constrained runs completed, each using three cold landing requests. Desktop cold and warm times were 1,016 and 612 ms. Simulated mobile took 8,036 and 1,614 ms. Timeline and search took 911 and 1,105 ms on desktop and 5,195 and 6,214 ms under throttling. Keep performance obligation R8 open. The seeds and input histories differ from the original baseline.

Both seed 625191 exports reproduced every relative path and SHA-256 digest on the second pass. The small export contained 302 files and 851,737 bytes. The large export contained 12,006 files and 75,639,017 bytes. Historical projection hashes also matched between passes. Test-McpScale completed three samples each for small, medium and large seed 4202 profiles, including the small edit and restart scenario. These tests use private data only.

## Activation

Keep both slots null. Follow the [ordered authorization steps](revision-6.25-handoff.md#before-closure) and [commands and expected results](../ecosystem-release.md#freeze-and-admit-only-after-authorization). Editorial source passages and bilingual satire, rights, attribution, independent methods and replay, disclosure, reviewer keys, expiration and withdrawal contacts require review. No local check proves production selection, live availability or delivery of these edits.
