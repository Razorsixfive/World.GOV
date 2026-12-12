# Contributing to the Civilizational Library

Start in the Museum or open `history/library`. Select an achievement for the dated account, attributed sources, results and unresolved questions. The fictional review is collapsed. Follow a constructive pattern to compare implementations or open a graph dependency. The selection has no ranking.

## First use

[ACH-DK-SUFFRAGE](../civilizational-library.json) reuses the [Danish report](../countries/denmark/postmortems.json) and its [source review](historical-postmortems.md#initial-cases). Read the 1908 municipal change, the Rigsdag amendment of 5 June 1915 and the 1918 elections separately (Folketinget, SRC-DK-015 and SRC-DK-016). The report records exclusions including people without a fixed residence and leaves subsequent changes open. The campaign account has limited coverage of bargaining.

CDP-FIRST-USE develops the report's interpretive lesson about checking the exercise of a right. DK-1915-001 identifies the legal change being checked. [ADP-011](../government/patterns/ADP-011.json) illustrates fictional closure without resolution. This contrast makes no claim about how the Rigsdag measured success.

## Data-only contribution checklist

1. Use the existing [postmortem process](historical-postmortems.md) for a successful change. Cite registered sources for each claim. Include participants, prior constraints, motivation, chronology, documented results, remaining limitations and later improvements where known. Preserve attribution, competing accounts and explicit gaps. A disputed result alone cannot establish success.
2. Copy the example in [civilizational-library.json](../civilizational-library.json). Give the selection a stable ACH- ID and unique reportId. Add it to an existing pattern's achievementIds or propose a CDP- entry. Use uppercase letters, digits and hyphens. Keep IDs stable across corrections.
3. Explain the problem, mechanism, conditional benefit, limitation and possible failure in English. Supply an editorial review reference covering each implementation. Keep factual claims in sourced reports. Check the existing patterns for overlap. List only relevant typed graph dependencies and separately labeled ADP contrasts. Use empty arrays for absent links.
4. Optionally add a fictionalPullRequests entry keyed by achievementId. Invent the reviewer, review and merge. Target administrative process. Keep historical actors, quotations, source claims, actual commits and rankings out of the joke.
5. Run `dotnet run --project src/World.GOV.Cli -c Release -- validate`. Check the [schema](../schemas/civilizational-library-v1.schema.json), [limits](architecture/ADR-019-civilizational-library.md) and both language views at `history/library?id=YOUR-ID`. Include the IDs, evidence passages, unresolved questions and editorial reasoning in the contribution. Maintainers check each source and interpretation under the [editorial policy](editorial-policy.md) before merge.
