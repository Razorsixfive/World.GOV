# Historical postmortems

Visit **Historical postmortems** from the Historical Museum or an incident. Choose a report or use **Compare with** to read two reports together. Each report retains its own period, place, sources, attribution and evidence gaps. You can share either selection or open the linked incident in its historical view.

- `history/postmortems?report=DE-PM-2020-BER`
- `history/postmortems?report=DK-PM-1915-SUFFRAGE&compare=DE-PM-2020-BER`

The interface supports English and Danish. Authored report text uses English and identifies this fallback in Danish. The original source titles remain in their registered language. A fictional response, when present, appears in a separate disclosure.

## Authoring

Add an optional `postmortems.json` beside the owning country's manifest and use a stable `<country>-PM-<name>` ID. Follow the [postmortem schema](../schemas/historical-postmortems-v1.schema.json) and the [editorial policy](editorial-policy.md). A report can cover a failure or a successful institutional change.

1. Select the primary incident, define the report's place and period, and record an editorial review reference. Keep the primary incident's date and precision on its timeline step.
2. Cite existing registered source IDs and identify the author, publisher or editorial analyst for each claim. Name the limits of an interpretation, uncertainty or dispute. Keep competing accounts as separate claims with their own sources. Use the section's uncertainty note to describe the disagreement or explain missing coverage.
3. Keep impact, outcomes, and recurrence tied to documented evidence. Use an evidence-gap note when measurements or later outcomes are unknown. Add multiple contributing factors if supported, and explain limits on their relative importance.
4. Link existing typed historical nodes and explicitly authored relationship IDs for context. Cite evidence for any additional causal interpretation in a claim. Use the separate fiction field for an invented government response and optional references to administrative patterns already linked from the primary incident.
5. Run the full catalog validator and request the ordinary maintainer source review before release. Structural validation verifies source and record references. Editorial review verifies what the sources support.

## Initial cases

- **Denmark’s 1915 suffrage reform** covers the earlier municipal change, national rights under the 1915 reform and the first national elections under the expanded rights. It limits recurrence coverage to the selected period and preserves the remaining exclusions described by the parliamentary sources. [Grundlovens og folkestyrets udvikling](https://www.ft.dk/da/folkestyret/grundloven-og-folkestyret/grundlovens-og-folkestyrets-udvikling) · [Kvinder i Folketinget](https://www.ft.dk/folkestyret/grundloven-og-folkestyret/kvinder-i-politik)
- **Berlin Brandenburg Airport’s delayed opening** distinguishes recorded reasons for particular postponements, building acceptance, and the staged 2020 transfer. The federal announcement supplies the planned stages and the operator chronology confirms their execution. Scope and source limits are explicit for overall causation, costs, and operational impact. [BER takes off](https://www.bundesregierung.de/breg-en/service/archive/ber-opens-1806626) · [Berlin Brandenburg Airport](https://corporate.berlin-airport.de/en/company-media/history/berlin-brandenburg-airport.html)

The initial source sets leave the competing-interpretation sections open. Synthetic development reports exercise separately attributed disagreements and missing impact measurements. [Development profiles](development.md) · [Architecture and limits](architecture/ADR-017-historical-postmortems.md)
