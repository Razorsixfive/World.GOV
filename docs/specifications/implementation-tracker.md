# World.GOV implementation tracker

**Current state, 2 December 2026** · Revision 4.4 is implemented and locally verified. Revision 4.5 is prepared for the next authorized increment.

| Revision | Phase | Status |
|---|---|---|
| 4.1 | Discovery and Content Scalability Foundation | Verified. [Report](revision-4.1-implementation.md) |
| 4.2 | Government Runtime | Verified at `11609fe98e49eef9a2a5f56e4f6a69687c8f538f`. [Report](revision-4.2-implementation.md) |
| 4.3 | Phase 3A, Dependency Baseline and Maintenance | Verified locally from source baseline `f52f705056b09b7702f6575333916f43876961c9`. [Report](revision-4.3-implementation.md) |
| 4.4 | Phase 3B, Historical Time Travel | Verified locally on Windows and Debian, including the 164-test suite and bilingual Edge checks. [Report](revision-4.4-implementation.md) |
| 4.5 | Phase 3C, Historical Delivery Scalability | Prepared for a later implementation. [Handoff](revision-4.5-handoff.md) |

Start a new session with [AGENTS.md](../../AGENTS.md), this tracker and the linked section for the current phase. Use the [Revision 4.3 continuation specification](revision-4.3.md#18-implementation-order) for phase order and the [Revision 4.0 master specification](revision-4.0.md) for inherited requirements.

## Verified baseline for the next session

- The solution targets `net10.0` and requires stable SDK 10.0.404 or later within .NET 10. PRs [#21](https://github.com/Razorsixfive/World.GOV/pull/21), [#22](https://github.com/Razorsixfive/World.GOV/pull/22) and [#24](https://github.com/Razorsixfive/World.GOV/pull/24) were merged on the source baseline. WebAssembly and DevServer are aligned at 10.0.15. [PR #23](https://github.com/Razorsixfive/World.GOV/pull/23) remains open. Its replacement path is documented separately. [Dependency maintenance](../dependency-maintenance.md)
- Restore, build, 150 tests, authored validation, export, the DevServer smoke and static publish passed on Windows and Debian. Edge passed the bilingual institutional browser suite and the canonical artifact startup check. The [Revision 4.3 report](revision-4.3-implementation.md#local-verification) records fixture setup and coverage limits.
- The last observed canonical ref was `cbc615fef837969012c798f4f61dde2b173bc6dd`, revision 20. Both that archive and the earlier `8506cb128890d617297cae25170b7770b11e5f1f` archive passed the read-only compatibility checks. Re-observe the ref before relying on its revision or counts. [Canonical verification](revision-4.3-implementation.md#canonical-compatibility)
- Revision 4.4 verified both archives again. The fixed-time public export matched 236 unchanged files and added two historical sidecars alongside manifest, locale and source-index updates. The historical route fetches only the selected advertised sidecar. The existing landing data path still made 12 requests for the two authored countries. [Revision 4.4 verification](revision-4.4-implementation.md#verification)

## Exact continuation point for Revision 4.5

At [Revision 4.3 §7.1](revision-4.3.md#71-existing-measurements), reproduce the current delivery baseline using the seed 4202 small and large profiles and the existing browser harness. Capture request counts, transfer sizes, timing and memory before changing the landing path. The [handoff](revision-4.5-handoff.md) records the data dependencies, implementation order and compatibility checks.

## Revision 4.4 scope and reference architecture

The seed 4202 QAA/QAB fixture exercised the projection before the reviewed Denmark and Germany examples. Use the [Historical Time Travel guide](../historical-time-travel.md) and [editorial policy](../editorial-policy.md) when extending their evidence.

| Area | Starting point |
|---|---|
| Historical contracts | [HistoricalDate](../../src/World.GOV.Core/HistoricalDate.cs) holds signed years, calendar, precision, range, approximation and display text. [HistoricalContext](../../src/World.GOV.Core/HistoricalContext.cs) holds evidence status, uncertainty and source IDs. [CountryDefinition](../../src/World.GOV.Core/CountryDefinition.cs) describes the country and authored coverage. Preserve stable incident and source IDs. |
| Read and validate | [ContentCatalog](../../src/World.GOV.Tooling/ContentCatalog.cs) already indexes countries, incidents, memberships and sources. Reuse its lookup methods, [ContentSchema](../../src/World.GOV.Tooling/ContentSchema.cs) for structural validation and [ContentValidator](../../src/World.GOV.Tooling/ContentValidator.cs) for dates and reference checks. [ContentFixture](../../src/World.GOV.Tooling/ContentFixture.cs) generates `fixture-periods.json` with opening and transition incident links. [ContentFixtureTests](../../tests/World.GOV.Tests/ContentFixtureTests.cs) and [ContentPipelineTests](../../tests/World.GOV.Tests/ContentPipelineTests.cs) are existing regression entry points. |
| Constitutional vocabulary | [ConstitutionalContracts](../../src/World.GOV.Core/ConstitutionalContracts.cs) and [ConstitutionalRuntime](../../src/World.GOV.Tooling/ConstitutionalRuntime.cs) supply arrangement, office and transition vocabulary. Their scenarios are fictional and use `DateOnly`. Historical projection must depend on reviewed historical records. Keep it independent of the runtime, scheduler, archive and state stores. |
| CLI and export | [WorldGovCommand](../../src/World.GOV.Cli/WorldGovCommand.cs) has `countries list`, `history <country> --year`, incident lookups and virtual trace. `VirtualHistoryBuilder` in `ContentCatalog.cs` produces the existing `SIM-` timeline. Keep virtual historical checkout read-only under [ADR-002](../architecture/ADR-002-virtual-history-is-not-git.md). [StaticSiteExporter](../../src/World.GOV.Tooling/StaticSiteExporter.cs) owns the publication manifest and per-country datasets. |
| Portal | [PortalDataService](../../src/World.GOV.Web/Services/PortalDataService.cs) reads existing datasets for [History](../../src/World.GOV.Web/Pages/History.razor) and [CountryDetails](../../src/World.GOV.Web/Pages/CountryDetails.razor). Keep `/history`, `/country/{CountryId}` and `/incident/{Id}` working and preserve Pages base-path fallback. Use English public source keys and Danish localization with English fallback. [ADR-003](../architecture/ADR-003-public-translations-and-english-developer-output.md) |

## Historical schema design scope

The optional version 1 country sidecar records stable IDs, temporal bounds, evidence classification, uncertainty, source and incident references, arrangements, institutions, leadership and transition links. New portals load older exports without sidecars. [Projection ADR](../architecture/ADR-006-evidence-backed-historical-projection.md)

## Risks and limitations

- `HistoricalDate.CompareTo` orders timeline entries. It does not decide which span contains a query. Year-only, approximate and uncertain boundaries can support multiple possible results. Apply explicit boundary and overlap rules, preserve the no-year-zero convention and account for BCE and calendar semantics before comparing dates. Some calendar comparisons may need an explicit unknown result.
- `HistoricalCoverage` records the span of contributed incidents. Sparse incident coverage, modern country IDs, and fictional transition receipts give no historical authority to reconstruct rulers, institutions or sovereignty. Use the evidence labels and preserve provenance for each claim. `DK-1849-001` and `DE-1949-001` are starting points for reviewing existing sources.
- The portal eagerly loads historical incidents, timelines and diagnostics. Keep any Phase 3B delivery additions small and avoid magnifying landing-page traffic. Phase 3C owns the broader delivery redesign and benchmarks. [Prior scale measurements](revision-4.1-implementation.md#browser-measurements)
- Keep authored history separate from fictional cases, canonical archives, Git operations and community country reservations. Older state and published URLs are compatibility inputs. Live state writes, deployment and the .NET 11 migration retain their existing authorization requirements.

## Recorded Revision 4.4 implementation order and regression coverage

1. **Exact continuation point** · Start at [§9.2 Historical State Projection](revision-4.0.md#92-historical-state-projection). Generate the minimal fixture, inspect its opening and transition references, and define the as-of boundary semantics in tests. Begin with an exact transition day, a year-only query spanning that transition, an undocumented interval and preservation of source IDs. Establish the projection contract before adding a CLI flag or page control.
2. Implement the smallest evidence-backed read model and catalog integration. Test BCE and no year zero, same-day ordering, approximate and range dates, disputed and overlapping arrangements, missing leadership, incident cutoffs and previous/next boundaries. Treat valid unknown results as normal output. Reject malformed, duplicated or dangling references with actionable validation failures.
3. Use a single read-only projection for as-of selection, comparison and virtual checkout. Extend the existing CLI conventions and preserve the original `history --year` behavior. Cover output ordering, valid unknowns, invalid arguments and repeatable results. Verify that checkout leaves the working tree, Git refs and state snapshot hashes intact.
4. Add the minimum reviewed Denmark and Germany examples and test the additive export with older authored data and published datasets. Then add date selection, transitions, comparison and uncertainty to the existing portal. Test direct and shareable URLs under the Pages base path, reload and browser history, mobile and keyboard operation, locale switching and English Developer fallback.
5. Run Release restore, build, full tests and authored validation, plus the development smoke, local Pages publication and browser suite. Check existing incident and country routes, stable IDs, and the pinned read-only canonical archive and public projection. Record any unavailable checks in the Phase 3B report.

## Acceptance criteria

- A date or year query returns the supported arrangements, periods, institutions, leadership, past incidents, nearby transitions and references, with explicit ambiguity or unknowns wherever the evidence requires them.
- CLI and localized portal share the same as-of and comparison semantics. Shareable historical-state URLs work alongside existing routes. Virtual checkout neither changes the working tree nor rewinds the fictional government.
- Both reference countries demonstrate the feature with a small reviewed source-backed dataset. Source titles and identifiers remain stable. Tests exercise precise and imprecise boundaries, overlaps, provenance, absent data and prior publication compatibility.
- Existing runtime, UTC scheduling, archives, receipts and publication controls retain their verified behavior. The full verification results and any limitations are recorded before Phase 3C begins.
