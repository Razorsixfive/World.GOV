# World.GOV implementation tracker

**Revision 5 continuation** · See the [Revision 5 tracker](revision-5-tracker.md) and [consolidated 5.18 verification and release handoff](revision-5.18-implementation.md). The candidate passed all 338 tests on both Windows and Debian WSL. Release requires separate approval. This page retains the Revision 4 verification record.

**Current state, 3 December 2026** · Revisions 4.1 through 4.13 are implemented and the final candidate is locally verified on Windows and Debian. The consolidated report records the acceptance evidence, limitations and operator handoff. [Final implementation report](revision-4.13-implementation.md)

| Revision | Phase | Status |
|---|---|---|
| 4.1 | Discovery and Content Scalability Foundation | Verified. [Report](revision-4.1-implementation.md) |
| 4.2 | Government Runtime | Verified at `11609fe98e49eef9a2a5f56e4f6a69687c8f538f`. [Report](revision-4.2-implementation.md) |
| 4.3 | Phase 3A, Dependency Baseline and Maintenance | Verified locally from source baseline `f52f705056b09b7702f6575333916f43876961c9`. [Report](revision-4.3-implementation.md) |
| 4.4 | Phase 3B, Historical Time Travel | Verified locally on Windows and Debian, including the 164-test suite and bilingual Edge checks. [Report](revision-4.4-implementation.md) |
| 4.5 | Phase 3C, Historical Delivery Scalability | Verified on Windows and Debian with 168 tests on each platform, bilingual Edge checks and both pinned archives. [Report](revision-4.5-implementation.md) · [Original scope](revision-4.5-handoff.md) |
| 4.6 | Phase 3D, MCP Foundation | Verified locally on Windows and Debian with 175 tests on each platform, seed 4202 scale checks and both pinned archives. [Report](revision-4.6-implementation.md) · [Original scope](revision-4.6-handoff.md) |
| 4.7 | Phase 3E, MCP Content Drafting | Verified on Windows and Debian with 180 tests on each platform, seed 4202 batch measurements, pinned archive checks and bilingual Edge checks. [Report](revision-4.7-implementation.md) · [Original scope](revision-4.7-handoff.md) |
| 4.8 | Phase 4, Territorial Registry | Verified on Windows and Debian with 188 tests on each platform, bilingual Edge checks and both pinned archives. [Report](revision-4.8-implementation.md) · [Original scope](revision-4.8-handoff.md) |
| 4.9 | Phase 5, International Federation | Verified on Windows and Debian with 219 tests on each platform, seed 4202 mock exchange, bilingual Edge checks and both pinned archives. [Report](revision-4.9-implementation.md) · [Original scope](revision-4.9-handoff.md) |
| 4.10 | Phase 6, Roslyn Analyzer and Developer Ecosystem | Verified on Windows and Debian with 235 tests on each platform, clean local analyzer package consumers, bilingual Edge checks and both pinned archives. [Report](revision-4.10-implementation.md) · [Original scope](revision-4.10-handoff.md) |
| 4.11 | Phase 7, Comprehensive Scalability Verification | Verified on Windows and Debian with 237 tests on each platform, seed 4202 scale measurements, bilingual Pages checks and both pinned archives. [Report](revision-4.11-implementation.md) · [Original scope](revision-4.11-handoff.md) |
| 4.12 | Phase 8, Integration and Release Readiness | Locally verified on Windows and Debian, including 237 tests on each platform, bilingual Pages checks, pinned archive compatibility and rollback. [Report](revision-4.12-implementation.md) · [Original scope](revision-4.12-handoff.md) |
| 4.13 | Phase 9, Controlled Content Expansion | Maintainer-reviewed Bornholmer Straße incident and two sources. Verified with the full suites, bilingual Pages, synthetic scale profiles and four pinned archives. [Final report](revision-4.13-implementation.md) · [Original scope](revision-4.13-handoff.md) |

Start a new session with [AGENTS.md](../../AGENTS.md), this tracker and the final report. The [Revision 4.3 continuation specification](revision-4.3.md#18-implementation-order) records the phase order and the [Revision 4.0 master specification](revision-4.0.md) records the inherited requirements.

## Exact continuation point

The next step is maintainer release review. Inspect the candidate diff, retain the tested artifacts and previous deployment inputs, and re-observe the canonical pins and hosted settings before any authorized release. Future content goes through the ordinary community review process. [Required operator actions](revision-4.13-implementation.md#manual-operator-actions)

## Verified candidate and inherited safeguards

- The final candidate validated two countries, 22 incidents and 48 registered sources. Both operating systems passed 237 tests, complete Pages projection verification and browser checks at 14 sizes in English and Danish. Current and previous snapshots and two older checkpoints retained their restored bytes and public government projections. [Final report](revision-4.13-implementation.md)

- The local Phase 8 candidate exercises the actual Pages fallback at `/World.GOV/` and both English and Danish journeys. The package and rollback rehearsals preserve the static architecture and separate local tools. The public site was observed with canonical revision 26. Hosted deployment and tagging of the candidate require maintainer authorization. [Revision 4.12 report](revision-4.12-implementation.md)

- Revision 4.11 exercised 200 countries and 10,000 synthetic incidents, independent archive dimensions, five reviewed constitutional scenarios, bounded federation and local MCP. Matched archive and publication bytes accompany the before and after results. Large search and timeline still load their route indexes. MCP checks exact authored bytes and remains subject to its work deadline. [Revision 4.11 report](revision-4.11-implementation.md)

- The solution targets `net10.0` with stable SDK 10.0.404 or later within .NET 10. WebAssembly and DevServer use 10.0.15. PRs [#21](https://github.com/Razorsixfive/World.GOV/pull/21), [#22](https://github.com/Razorsixfive/World.GOV/pull/22) and [#24](https://github.com/Razorsixfive/World.GOV/pull/24) are part of the verified source baseline. The DevServer 11.0.0 update requires coordinated .NET 11 migration. [Dependency maintenance](../dependency-maintenance.md)
- The static portal uses the version 1 manifest, locale catalog and a bounded overview dataset. Country, search, timeline and evidence load by route. The existing search and timeline URLs and older publication readers remain supported. [Publication ADR](../architecture/ADR-007-route-specific-static-publication.md)
- The separate local MCP project uses the official Core SDK 2.4.0 over stdio. Discovery and validation use the authored `ContentCatalog`, `ContentValidator`, `GovernmentCatalog` pattern reader and `HistoricalProjection`. A process retains its loaded catalog for repeated reads. Restart it after editing input. [MCP architecture](../architecture/ADR-008-local-read-only-mcp.md)
- Revision 4.7 extends the local MCP adapter with explicit opt-in draft staging, versioned batches and dry-run preview. Draft review uses an in-memory overlay and checks its authored inputs before returning findings. Historical source verification and maintainer approval use the existing contribution process. [Draft staging ADR](../architecture/ADR-009-isolated-mcp-draft-staging.md)
- Revision 4.8 adds a static Territorial Registry with a modern reference map, an equivalent list and evidence-backed historical links. The registry does not grant fictional recognition or federation membership. Its two optional datasets leave the landing route at three requests. [Territorial Registry ADR](../architecture/ADR-010-territorial-registry.md)
- Revision 4.9 adds an explicitly wired in-memory federation mock. The seed 4202 demonstration verifies bilateral approvals, typed statements and disagreements, exact replay and withdrawal. Accepted data runs one private operation through the existing government engine. [Federation ADR](../architecture/ADR-011-local-federation.md)
- Revision 4.10 adds the independently packaged `GOV9001` informational diagnostic for explicitly annotated methods. Restore the package from an isolated local feed to opt in. The government runtime and historical platform build independently of the analyzer reference. [Analyzer ADR](../architecture/ADR-012-opt-in-roslyn-analyzer.md)
- The observed canonical ref was `04476619a978812b408ec2f3172a5ba6fae2c34c`, revision 26. Its previous checkpoint was `7ff17d26bbc3a7acffb14e6df60df345eb6e106e`, revision 25. Both retained their archive hashes and all 299 fixed-time publication files in the local checks. Re-observe the ref before relying on these checkpoints. [Archive verification and rollback](revision-4.12-implementation.md#canonical-archives-and-rollback)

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
- Revision 4.4 eagerly loaded historical incidents, timelines and diagnostics. Phase 3C replaced that startup path with route-specific datasets. [Performance comparison](revision-4.5-implementation.md#measurements)
- Keep authored history separate from fictional cases, canonical archives, Git operations and community country reservations. Older state and published URLs are compatibility inputs. Live state writes, deployment and the .NET 11 migration retain their existing authorization requirements.

## Recorded Revision 4.4 implementation order and regression coverage

1. **Exact continuation point** · Start at [§9.2 Historical State Projection](revision-4.0.md#92-historical-state-projection). Generate the minimal fixture, inspect its opening and transition references, and define the as-of boundary semantics in tests. Begin with an exact transition day, a year-only query spanning that transition, an undocumented interval and preservation of source IDs. Establish the projection contract before adding a CLI flag or page control.
2. Implement the smallest evidence-backed read model and catalog integration. Test BCE and no year zero, same-day ordering, approximate and range dates, disputed and overlapping arrangements, missing leadership, incident cutoffs and previous/next boundaries. Treat valid unknown results as normal output. Reject malformed, duplicated or dangling references with actionable validation failures.
3. Use a single read-only projection for as-of selection, comparison and virtual checkout. Extend the existing CLI conventions and preserve the original `history --year` behavior. Cover output ordering, valid unknowns, invalid arguments and repeatable results. Verify that checkout leaves the working tree, Git refs and state snapshot hashes intact.
4. Add the minimum reviewed Denmark and Germany examples and test the additive export with older authored data and published datasets. Then add date selection, transitions, comparison and uncertainty to the existing portal. Test direct and shareable URLs under the Pages base path, reload and browser history, mobile and keyboard operation, locale switching and English Developer fallback.
5. Run Release restore, build, full tests and authored validation, plus the development smoke, local Pages publication and browser suite. Check existing incident and country routes, stable IDs, and the pinned read-only canonical archive and public projection. Record any unavailable checks in the Phase 3B report.

## Recorded Revision 4.4 acceptance criteria

- A date or year query returns the supported arrangements, periods, institutions, leadership, past incidents, nearby transitions and references, with explicit ambiguity or unknowns wherever the evidence requires them.
- CLI and localized portal share the same as-of and comparison semantics. Shareable historical-state URLs work alongside existing routes. Virtual checkout neither changes the working tree nor rewinds the fictional government.
- Both reference countries demonstrate the feature with a small reviewed source-backed dataset. Source titles and identifiers remain stable. Tests exercise precise and imprecise boundaries, overlaps, provenance, absent data and prior publication compatibility.
- Existing runtime, UTC scheduling, archives, receipts and publication controls retain their verified behavior. The full verification results and any limitations are recorded before Phase 3C begins.
