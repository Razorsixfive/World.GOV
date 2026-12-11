# Revision 5.4 Interactive Historical Museum handoff

**Status** · Planned pending maintainer authorization. [Master specification §9](revision-5.0.md#9-revision-54--interactive-historical-museum) · [Tracker](revision-5-tracker.md) · [Revision 5.3 verification](revision-5.3-implementation.md)

## Starting point

Record the actual source revision, working tree and SDK servicing state. Reuse the Revision 5.3 Release, CLI, Pages, large-fixture and copied-archive checks as controls. Use the existing Denmark and Germany periods for representative visitor journeys. The German relationship proposals still require separate editorial admission. Use synthetic graph fixtures to check disputed connections, timing and scale.

| Existing capability | Museum integration |
| --- | --- |
| [HistoricalCompiler](../../src/World.GOV.Core/HistoricalCompiler.cs) and [input reader](../../src/World.GOV.Web/Services/HistoricalCompilerData.cs) | Use the same signed Gregorian selections, exact and year precision, evidence-bearing comparisons and explicit coverage flags. Keep the existing compiler deep link as a usable entry point. |
| [Historical time travel](../historical-time-travel.md) and [timeline](../../src/World.GOV.Web/Pages/History.razor) | Reuse authored landmark dates, incident IDs, transition links, shared event identity and existing source inspection. Connect period changes to incidents only where records make that link. |
| [Relationship graph](../historical-relationships.md) | Reuse typed endpoint identities and the bounded graph reader. Use original edge labels and evidence in diagrams and equivalent text. A chronological or transitive path alone supplies no historical explanation. |
| [Territorial Registry](../territorial-registry.md) | Reuse validated source-backed incident locations and the equivalent area list. Date-aware territory needs reliable, licensed, reviewed historical geometry. When it is unavailable, fall back to qualified points, textual descriptions or unknown coverage. |
| [Static publication](../architecture/ADR-007-route-specific-static-publication.md) | Use publication-scoped loading, race cancellation, retry and locale fallback. Keep the history, compiler, graph, registry and incident URLs working against current and older exports. |

## Implementation sequence

1. Define a public historical-first visitor journey and shareable route parameters for a date, comparison and curated exhibit. Use current incident, country and period IDs. Reuse existing records for documented achievements. The broader civilizational library is assigned to Revision 5.7.
2. Prototype the dated timeline and institutional diagram against the existing compiler and graph contracts. Preserve the active, possible, unordered and disputed states and provide equivalent text, source links and keyboard navigation. Establish how the selected event leads to institutional change, evidence, optional technical interpretation and related events.
3. Join the Territorial Registry only where the location or geometry has a reviewed period and source. Present technical and satirical readings as optional views with visible labels. Keep fictional operations, observed forks and counterfactual state outside the museum's historical model.
4. Verify deterministic selection and link round-trips, mobile reflow and keyboard access, direct Pages navigation, both published locales and fallback, source preservation, legacy publication, and isolated government compatibility. Record the data requests and transfer sizes for landing, timeline, diagram, comparison and geography using the seed 4202 large fixture on desktop and constrained mobile.

Map or diagram requirements that exceed current evidence or budgets should identify the missing reviewed input and retain an accessible textual or unknown state. Use the existing static site before considering infrastructure expansion. Revision 5.4 verification should demonstrate that visualizations reflect supported records and remain accessible and usable on mobile without a paid map provider or backend.
