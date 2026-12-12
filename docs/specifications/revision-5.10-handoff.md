# Revision 5.10. Government Economy and Procurement

**Planned only.** [Master §15](revision-5.0.md#15-revision-510---government-economy-and-procurement) · [Tracker](revision-5-tracker.md) · [5.9 evidence](revision-5.9-implementation.md)

## Intake and ownership

Wait for 5.10 authorization. Record the actual HEAD, inherited edits, SDK, current test count and archive pins. Read AGENTS.md, [data authority](../architecture/ADR-013-revision-5-data-authority.md), [legislative boundaries](../architecture/ADR-021-legislative-runtime.md), [operating safeguards](../government-operations.md) and the current state and archive contracts. Keep research, historical evidence and fictional accounting separate. No economic decision may move real funds, modify workflow budgets or change production gates.

## Existing work to extend

1. Inspect GovernmentContracts, OperationRegistry, GovernmentPolicyTests, GovernmentEngine, GovernmentScheduler and GovernmentStateStore. FictionalBudget already distinguishes approved amount, expenditure, revised reporting baseline and overruns. BudgetReportingPolicy can reclassify an overrun. FundingDecision links allocations to events. Preserve the existing interpretation of previous snapshots and reports.
2. Follow the [contractor continuity scenario](../../government/scenarios/contractor-hot-swapping.json) through ProcurementOperation. It enforces ordered registration, insolvency and replacement, synthetic contractor IDs, workforce continuity and original spending. Preserve its local opt-in behavior. Review administrative closure and financial operations before defining any new contracts.
3. Inspect GovernmentNarrative, GovernmentProjection, publication verification, static export, metrics and existing public DTO allowlists. Keep reported success distinguishable from underlying transactions. The 5.9 preview has no persistent authority. Never import its console output as a grant, payment order or appropriation.

## Decisions for the next implementation

- Define a consistent fictional ledger or equivalent. Decide units, decimal precision, rounding, overflow handling, opening balances, authorized issuers, posting identities and reconciliation. Cover treasury, reserves, public budgets and revisions, agency allocations, taxes, fees, spending, debts, interest, contractual obligations, corrections and write-offs. Explain whether currency issuance applies.
- Define deterministic ordering, replay, deduplication and recovery across funding, procurement and accounting. Identify who can authorize each change. Record adjustments and counterentries with stable event IDs. Preserve liabilities and spending through insolvency, successor appointment and reporting changes.
- Model bounded tenders, competing bids, vendor selection, contracts, milestones, amendments, delays, penalties, overruns, succession, subcontract dependencies and auditing. Include a fictional incentive failure that disadvantages a responsible bid. Use synthetic parties and keep any historical inspiration explicitly separate.
- Keep satirical reports free to rename deficits, reclassify overspending, revise targets or describe penalties as savings. Derive economic metrics from recorded activity and reconcile to the accounting record.
- Decide persistence only after estimating worst-case journal, receipt and partition growth. Document any optional schema additions, reader compatibility, migration, rollback and public filtering before adopting them.

## Verification to plan

Exercise balanced postings, failed authorization, duplicate events, rounding boundaries, overflow, corrections, debt carry-forward, interest, transfer and default. Test deterministic bid ties, circular suppliers, invalid order, interrupted work, continuity of staff and liabilities, and reports that change labels without altering balances. Retain the old scenario results and the 5.9 isolation tests.

Repeat Release build, full tests including MCP, authored validation, resource measurements, applicable bilingual browser checks, deterministic exports, copied archive restore and equivalent UTC dry runs. Verify older state fixtures against the new reader and preserve source hashes. Record evidence, risks and the 5.11 handoff. Leave citizen journeys and subsequent phases deferred.
