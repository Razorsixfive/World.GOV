# ADR-019 · Civilizational Library

**Accepted for local implementation, 12 December 2026.** [Authority](ADR-013-revision-5-data-authority.md) · [Contribution guide](../civilizational-library.md)

## Decision

Use a single optional [catalog file](../../civilizational-library.json) at the repository root for cross-country curation. Core defines the version 1 contract. Tooling admits the [closed schema](../../schemas/civilizational-library-v1.schema.json) through ContentCatalog and validates references before export. The file sits outside both government configuration and country evidence. Its absence preserves older catalogs. Removing it also removes the exported copy and manifest entry at the next export.

The Museum previously highlighted one reform. The typed graph can represent achievements, but Denmark has no separate reviewed achievement node. The successful Danish postmortem already supplies the timeline, attributed accounts and open questions. Each ACH selection points to exactly one successful report with a documented summary, documented outcome and populated impact. The explorer reads that report on demand using its existing index and validation. It retains competing interpretations and links the full report. No relationship is inferred and no pending German proposal is promoted.

CDP entries describe editorial design advice. Implementations and historical development come from linked achievements. Dependencies resolve as typed historical nodes for navigation. They do not add causal edges. Contrasts resolve through GovernmentCatalog and remain fictional. FictionalPullRequests are separate keyed presentation records. They cannot provide sources, enter the compiler, execute Git, close a case or update a receipt.

## Costs and compatibility

The authored and compact library each have a 128 KiB ceiling. There are at most 64 achievements, 64 patterns, eight implementations, eight dependencies and eight contrasts per pattern, 600 characters per prose field and one optional review per achievement. Admission resolves links against the existing graph and postmortem indexes. No recursive traversal occurs. Authored array order controls display and serialization. The exporter includes the bytes in the publication identity. The browser uses publication cancellation, bounded reads, retry and escaped graph links. The directory needs only the library and postmortem index (256 KiB maximum) beyond shell data. A detail adds at most one report (256 KiB). No state migration, hosted service, new dependency or browser storage is required.

This deliberately limits the first edition to successes with qualifying reports. Other evidence needs review through the existing report process. Revisit partitioning before growing beyond the cap. Schema validation cannot determine whether a benefit is fair, whether a report discusses every exclusion or whether two lessons overlap. Those checks belong to editorial review.
