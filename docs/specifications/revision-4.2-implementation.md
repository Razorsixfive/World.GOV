# Revision 4.2 implementation report

Phase 2 of the [master specification](revision-4.0.md) covers the Government Runtime. The [persistent implementation tracker](revision-4.1-implementation.md) links here from the Revision 4.1 baseline.

**Status** · Phase 2 verified on 2 December 2026.

## Progress

- [x] Read the master specification, repository instructions and implementation tracker.
- [x] Verify the Revision 4.1 content baseline and restore both the pinned and current canonical archives.
- [x] Add composable constitutional contracts, reviewed scenarios and append-only receipts through the existing government engine.
- [x] Link the minimal fixture's period and transition references to a constitutional example.
- [x] Add the localized public registry, administrative patterns and local workflow guide.
- [x] Complete Windows and Debian regression tests, local static publication, browser checks and fixture benchmarks.

## What changed

Core records describe arrangements, offices, holders, grants, succession, elections and coalition rules. An arrangement can combine a constitutional crown with elected leadership, or combine a federal structure with a representative legislature and coalition. The five reviewed examples exercise absolute and constitutional monarchy, democracy, dictatorship, federal and coalition mechanics and independent peers. The engine resolves succession and regencies, limits authority by office and scope, certifies synthetic elections and records coalitions, confidence motions, migrations, partial rollbacks and institutional forks.

The Department of Justification has one local-only route through the existing catalog, queue, `GovernmentEngine`, operation registry, audit, report and archive pipeline. Each step uses the existing limits. The route is disallowed in schedules and canonical state. The government's budgets, authorities, release gates, global scheduler, repository fork registry and storage remain on their existing paths. Static export derives a small read-only set of reviewed examples for the portal.

One new JSON Schema covers the reviewed scenarios and their transition receipts. State v1 and archive v2 accept the optional receipt and the local case origin. Old records serialize without the receipt. Each new record stores the effective date, command, outcome and its before and after snapshots. The catalog verifies the saved sequence, stable event IDs and reports against replay. Readers that predate Phase 2 can still read old snapshots. Opening a local simulation archive with constitutional receipts requires the new reader.

The example patterns reuse Legacy Preservation (ADP-010), Election Cache Invalidation (ADP-020) and Political Force Push (ADP-028). ADP-041 through ADP-048 cover hereditary selection, limited constitutional powers, succession crises, coalition conflicts, minority support, parliamentary confidence, breaking charter changes and partial rollback.

## Revision 4.1 and production compatibility

The full catalog validated with two authored countries, 21 incidents and 44 registered sources. The pinned Revision 4.1 archive restored revision 13, with 25 cases and public references, 67 decisions and reports, and two publication receipts. The public state branch was at `8506cb128890d617297cae25170b7770b11e5f1f` when checked. That archive restored revision 19, with 38 cases and public references, 85 decisions and reports, four publication receipts and four pending events. Both archives retained the Denmark and Germany registration baseline and the existing fork baseline. Their complete local static exports passed the canonical publication verifier.

At the same timestamp and Revision 4.1 state, 182 of the 184 existing files matched byte for byte. The pattern registry and locale index changed. The new `government/constitutions.json` registry adds 11,685 bytes and loads only on its route. Every existing artifact path remained present. The case and report files, agency catalog, manifest, historical data and community registry matched the baseline. The production configuration, agency schedules and workflows retain their existing budgets and UTC dispatch rules. The branch and artifact comparisons used read-only copies.

The Revision 4.1 and 4.2 binaries produced identical scheduler previews from the same revision 19 snapshot and fixed UTC timestamp. Each preview ran 12 operations, left four pending events and returned identical publication envelopes. The scheduler did not save state or send the envelopes.

## Fixture scale checks

The four Revision 4.1 profiles ran again on Windows x64 with .NET 10.0.14 and seed 4202. Times are first and warm passes in milliseconds. Each profile started a new CLI process. JIT overhead, OS cache state and concurrent verification affected the timings. Reports are in `.artifacts/revision-4.2/benchmarks/`.

| Profile | Countries | Incidents | Load ms | Schema ms | Index ms | Export ms | Static data MB | Peak process MB |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Minimal | 2 | 10 | 354 / 64 | 83 / 33 | 8.0 / 0.2 | 221 / 60 | 0.075 | 68.2 |
| Small | 10 | 100 | 603 / 294 | 160 / 111 | 10.1 / 0.8 | 234 / 114 | 0.404 | 72.7 |
| Medium | 50 | 1,000 | 2,156 / 1,590 | 660 / 447 | 12.6 / 4.9 | 464 / 354 | 3.656 | 92.5 |
| Large | 200 | 10,000 | 11,787 / 10,525 | 2,407 / 1,756 | 50.8 / 39.6 | 1,774 / 1,420 | 35.895 | 201.3 |

Large-catalog reference resolution took 6.8 ms on the warm pass. Catalog loading and per-file reads still dominate. Revision 4.1 measured the browser's eager historical startup separately. Its large profile fetched 35.8 MB of JSON on the landing page. These runs cover fixture and static-export compatibility. Larger active government archives and historical startup optimization belong to later scale work.

The seed 4202 minimal fixture matched byte for byte on Windows and Debian across 38 input files and 31 export files. The five reviewed scenarios executed 38 transitions through the engine and drained their queues. The two platforms produced identical outcomes and before and after snapshots for all 38 steps. The monarchy scenario's local archive round-tripped all 12 decisions and reports with no publication envelopes. Its three archive files totaled 6,249 bytes.

## Regression tests and schema validation

The final Windows and Debian Release builds finished with zero warnings and zero errors. All 150 regression tests passed on each platform. The final suites took 3 minutes 4 seconds on Windows and 1 minute 44 seconds on Debian. The ten new test cases exercise composition, authority, succession crises, elections, coalition behavior, retained records, archive resume, depth-limit deferral, local activation and schema rejection. The existing suite also validated schedule and publication behavior. The final Windows TRX is under `.artifacts/revision-4.2/test-results/`.

The authored plans passed JSON Schema and policy validation. State v1 and archive v2 both round-tripped the optional receipt. Complete production validation passed in both environments.

## Portal and localization

The local Release publish passed the Edge regression harness with 38 route samples at 14 viewport sizes in each locale. The harness opened a constitutional example directly, checked its translated title and coalition result, and followed its historical link. The expanded constitutional register passed the 320 px layout check in English and Danish. Verification used Chromium emulation. Device hardware and other browser engines were outside this pass.

The English and Danish catalogs include the scenario titles, system labels, outcomes and pattern summaries. The engineering notes and CLI keep their existing English convention. See the [constitutional simulations guide](../constitutional-runtime.md) for the local workflow, schema and archive compatibility.

## Scope and limits

The country content and its evidence remain in the existing historical catalog. The reference scenarios link to published incidents for Denmark and Germany. The twelve community countries remain reserved. Historical projections, historical checkout, maps, territorial registry, federation, analyzer and package work belong to later phases.

The reviewed plans contain at most twelve transitions each. Coalition support and elections use a small synthetic roster. The runtime keeps a law register and tracks institutional continuity. Fine-grained legal interpretation and law repeal are outside this model. Published example IDs and inputs are stable because archived local runs replay against them. The portal shows a compact summary and the CLI exposes the full decisions.

The runtime uses local .NET tooling and static publication. There are no new hosted services, credentials or background workflows. Live state writes, live workflow dispatch and deployment require maintainer authorization.

## Continuation point

Begin Phase 3 at section 9.2 of the master specification. Design the read-only date-boundary projection using documented constitutional periods for Denmark and Germany. Reuse the dated arrangement contracts and the fixture's opening and transition records. Start with boundary, unknown-date and source-provenance tests before adding the selector or CLI.

Suggested commit message · `feat(government): add the fictional constitutional runtime`
