# Revision 5.3 Historical Compiler and Virtual Git handoff

This document records the intake checkpoint for Revision 5.3. See the implementation report for the delivered compiler and verification evidence. [Master specification §8](revision-5.0.md#8-revision-53--historical-compiler-and-virtual-git) · [Tracker](revision-5-tracker.md) · [Revision 5.2 verification](revision-5.2-implementation.md) · [Revision 5.3 implementation](revision-5.3-implementation.md)

## Starting point

Record the actual source revision, working tree and servicing status at intake. Read the Revision 5.2 report and retain its seed 4202 benchmark, comparison digest, archive checks and browser results as controls. Use the existing Denmark and Germany period sidecars for representative read-only examples and the minimal and large synthetic profiles for boundaries and scale. Two proposed German relationships await separate editorial approval. Their reserved IDs and source review are recorded in the 5.2 report.

| Existing entry point | How to reuse it |
| --- | --- |
| [HistoricalProjection and HistoricalTime](../../src/World.GOV.Core/HistoricalProjection.cs) | Use Gregorian interval selection, BCE handling, exact and exclusive boundaries, possible coverage and historical evidence records. Preserve `AsOf` and `Compare` callers. Project dependencies using relationship periods and precision under an explicit dating policy. |
| [HistoricalGraph and bounded node reader](../../src/World.GOV.Core/HistoricalGraph.cs) · [HistoricalGraphIndex](../../src/World.GOV.Tooling/HistoricalGraphIndex.cs) | Resolve stable typed identities, edge-level evidence, chronology, and provenance. Distinguish legacy context from relationship claims. If a compiled output uses a bounded selection, record the scope and any unread pages. A graph reachability path alone supplies no claim about indirect cause or date. |
| [ContentCatalog and VirtualHistoryBuilder](../../src/World.GOV.Tooling/ContentCatalog.cs) | Reuse the virtual commit identity, incident history, trace and blame. Keep actual repository commands on their existing Developer path. |
| [Historical CLI](../../src/World.GOV.Cli/HistoricalCommand.cs) · [Historical state route](../../src/World.GOV.Web/Pages/HistoricalStatePage.razor) | Keep historical checkout, `history --at`, comparison and their public URLs as compatible entry points. Add compiler or virtual-history operations through the same CLI and browser-compatible contracts. Adopt additive routes or data only where the established ones cannot express the selection. |
| [StaticSiteExporter](../../src/World.GOV.Tooling/StaticSiteExporter.cs) · [Route data service](../../src/World.GOV.Web/Services/PortalDataService.cs) | Reuse manifest-scoped loading, cancellation, retry and locale fallback. Keep the existing landing request set. |

## Decisions for 5.3 intake

1. Define a versioned deterministic compilation result for reviewed information available at a supported date. Select artifacts required by §8 and preserve the distinction between absent data, indeterminate dates, disputed claims and resource cutoff. Existing period-claim identities and territorial references need a compatibility review before use as compiled IDs. Dated territorial statements require reviewed evidence of applicability.
2. Define when an edge is active throughout the selection, possibly applicable, unordered, or excluded. A coarse date must retain its precision and meaning as an interval. Review legacy context, succession, disputed edges and shared events at both comparison cutoffs. Preserve source IDs, basis, attribution and provenance in a diff even when a row is absent from one side.
3. Inventory the already verified log, checkout, show, trace and blame paths against the full virtual operation list in §8. Propose deterministic, read-only virtual behaviors for the remaining operations. A virtual bisect reports the earliest supported observation or interval. Virtual fork, merge, revert and cherry-pick require supporting relationship semantics or explicitly fictional scenarios, with separate identities from real Git commits, observed GitHub forks and counterfactual branches.
4. Verify repeatable CLI and browser-compatible results, cutoff and uncertainty behavior, provenance in diffs, prior projection compatibility, the bounded large-catalog path, and complete Release, Pages and isolated archive gates. Inspect the resource limits against the 5.2 baseline and record actual measurements in the tracker. Leave museum and MCP-facing graph and compiler endpoints to their assigned phases.

The handoff changes documentation. Compiler commands, new virtual operations, and external publication remain outside the Revision 5.2 checkpoint.
