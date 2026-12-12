# ADR 022. A disposable fictional project ledger

Accepted locally on 12 December 2026 for Revision 5.10. [Authority boundaries](ADR-013-revision-5-data-authority.md) and [operating rules](../economic-runtime.md)

## Decision

GovernmentEngine guards original case expenditure and keeps contractor history append-only. GovernmentStateStore checks plan, funding and audit references. GovernmentNarrative and GovernmentProjection distinguish original and reported numbers. Treating past budget reports as transactions would invent opening balances. Keep those contracts intact.

Use the reviewed GovernmentCatalog scenario as a source of synthetic identities only. Reuse ProcurementOperation.ValidatePlan, FundingDecision, FictionalBudget and BudgetReportingPolicy. Core owns the typed records and Tooling executes a private replay. The CLI accepts only the built-in dry run and returns before constructing a store. As with [legislative previews](ADR-021-legislative-runtime.md), a fictional role check models a decision within a local simulation. It grants no real permission. Legislative output, visitor input, historical records and MCP drafts have no posting authority.

## Bounds and recovery

- One project, one envelope, one spending agency, one pooled debt balance, one tender and at most one transfer. Input is a typed list of 1 through 256 events. IDs use 1 through 48 ASCII letters, digits or hyphens. Synthetic parties use SIM- and 1 through 60 uppercase ASCII letters, digits or hyphens.
- At most 256 receipts, postings, funding decisions or reports each. No generated commands. An account's magnitude is bounded by 256 billion units. Even the intermediate interest multiplication by 100 fits decimal. Funding checks scan at most 256 earlier grants. Award follows at most 32 chains of 32 nodes iteratively. No background work, external requests or shared mutable sessions.
- Invalid input discards the private run. Reproduce from the version, original plan and ordered facts. Recovery replays a known valid prefix. There is no import of printed balances, no implicit retry and no mutation of an earlier result.
- With bounded ASCII fields and fixed records, a conservative 4 KiB per event including a receipt, posting and optional projection would budget about 1 MiB per full preview plus headers. Even one such run would consume meaningful space under the existing 8 MB expanded partition cap. Compression and distribution are unproven. Repeated retention would grow with every replay. Keep archive, browser storage and publication growth at zero. [Archive limits](../government-operations.md#archive-capacity-planning)

## Consequences

There is no new JSON file reader, state schema, public DTO, scheduler key, workflow, service or package. Retiring the local entry point and runtime requires no data rollback. The preview has no control over real resources, canonical receipts, publication gates or historical evidence. Durable multi-agency accounting would require a separately reviewed opening balance, authority model, deduplication and migration policy with pinned archive and public projection tests.
