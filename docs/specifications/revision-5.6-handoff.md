# Revision 5.6 Government Bug Tracker and Institutional Vulnerability Database handoff

**Status** · Planned. Implementation requires authorization for the next phase. [Master specification §11](revision-5.0.md#11-revision-56--government-bug-tracker-and-institutional-vulnerability-database) · [Revision 5 tracker](revision-5-tracker.md) · [Revision 5.5 implementation and verification](revision-5.5-implementation.md)

## Starting point

Record the actual commit, working tree and SDK state. Use the Revision 5.5 Release, Pages, scale and copied-archive checks as controls. Inspect the existing case, report, pattern, diagnostic and public reference contracts before deciding which fields or projections need to change.

| Existing contract | Apply in Revision 5.6 |
| --- | --- |
| [Government cases, reports and state](../government-operations.md#state-and-public-contracts) | Consider whether a long-lived issue can reference existing cases or reports while keeping its own stable identity and fictional status. Preserve existing receipts, dates, audit links and public references. |
| [Administrative patterns](../institutional-dysfunction.md) and [incident diagnostics](../../src/World.GOV.Core/GovernmentIncident.cs) | Inventory existing concepts before naming issues and vulnerabilities. Use existing identifiers for related mechanisms, successful patterns and GOV diagnostics. Consolidate overlapping concepts or explain their relationship. |
| [Postmortems](../historical-postmortems.md) and [typed historical references](../historical-relationships.md) | Resolve examples through existing reviewed incidents, sources and postmortem IDs such as `DK-PM-1915-SUFFRAGE` or `DE-PM-2020-BER`. Require evidence for each example and preserve its original place, period, attribution and uncertainty. |
| [Data authority](../architecture/ADR-013-revision-5-data-authority.md) and [publication verification](../../src/World.GOV.Tooling/GovernmentPublicationVerifier.cs) | Keep the institutional classification explicitly fictional across wire contracts, labels and routes. Use a project namespace such as `GOV-VULN`. Keep actual incidents, constitutional outcomes, public cybersecurity identifiers and operational state under their existing authority. |

## Decisions for the next phase

1. Define issue and vulnerability identities, their relation to each other, and which published record owns resolution, recurrence or regression evidence. Represent an actual improvement in the historical references and fictional administrative status as separate fields. Include at least one successful resolution and one long-lived issue in verification.
2. Examine whether reviewed authored fictional catalogs and optional route-local static data satisfy persistence. If runtime mutation or a new archive field is required, propose a scoped decision and specify the compatibility and migration checks before changing persistence.
3. Inventory concepts from the existing pattern and GOV diagnostic catalogs. Define reference validation for historical examples, affected fictional components, related reforms, attempted and successful solutions, mitigations and pattern links. Keep vulnerability classifications distinct from official CVE identity and scores.
4. Define safe bidirectional navigation where needed. A fictional example may cite a postmortem. Any link back from history should be separately labeled and delivered through an optional projection. Preserve Revision 5.5 report bytes, meanings and older routes unless the phase documents an explicitly versioned additive contract.
5. Add bounded export and browser checks for unavailable datasets, malformed and stale references, repeated deterministic export, bilingual labels, mobile and keyboard reading. Rehearse copied revisions 25 and 26 and compare all prior government projections. Record actual verification evidence and prepare Revision 5.7's handoff when the phase is complete.

Revision 5.6 owns the fictional registries and their links. Broader reviewed achievement content, runtime government changes, canonical writes, workflow dispatch and delivery to a live site each remain under their existing authorization boundaries.
