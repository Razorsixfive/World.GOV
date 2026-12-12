# Revision 5.9 · Legislative Runtime and Judicial System

**Planned only.** [Master §14](revision-5.0.md#14-revision-59---legislative-runtime-and-judicial-system) · [Tracker](revision-5-tracker.md) · [5.8 evidence](revision-5.8-implementation.md)

## Intake and authority

Wait for 5.9 authorization. Record the actual commit, inherited changes, SDK, tests and archive pins. Review [data authority](../architecture/ADR-013-revision-5-data-authority.md), [constitutional simulations](../constitutional-runtime.md) and [operating safeguards](../government-operations.md). Keep historical legislation, research proposals and fictional enactments in separate domains. No historical graph edge, MCP review or agent consensus can authorize a fictional decision. German relationship proposals still await editorial review.

## Architectural decisions for the next implementation

1. Inspect ConstitutionalContracts, ConstitutionalRuntime, GovernmentCatalog, GovernmentEngine, LegislativeReview, existing scenarios, schema admission, state receipts, archive partitions and tests. Current charter grants and decision snapshots underpin authority. The permit and moratorium scenario illustrates version conflict and circular waits. Preserve its behavior and the explicit local demonstration gate.
2. Choose a bounded declarative contract for stable law IDs, immutable versions, effective intervals, scopes and authority. Define deterministic ordering for simultaneous events. Map proposal, review, vote, approval, rejection, commencement, amendment, repeal, replacement, transition, exemption, emergency power, renewal and sunset to auditable decisions.
3. Define fictional precedence, jurisdiction and conflict handling. Model constitutional review, administrative appeals, interpretation, competing rulings, precedent, invalidation, remand and exemption review. Snapshot the applicable charter, decision maker, grants, facts and affected law versions. Keep repealed identities addressable and earlier decisions reproducible.
4. Bound dependency and precedent traversal, pending work, renewals and receipt growth. Detect cycles, repealed references, contradictory obligations, expired powers, invalid assignments, conflicting jurisdictions and repeated temporary extensions. Keep model diagnostics distinct from technical validation failures. No general expression execution or real legal advice.
5. Decide whether existing receipt formats suffice before changing persistence. Review compatibility and migration explicitly. Retain UTC scheduling, deduplication, historical projections, publication filtering and archive restore. Keep later economy and citizen work deferred.

## Verification to plan

Exercise all existing constitutional scenarios, deterministic replay, competing same-date changes, expiry boundaries, prohibited authority, appeal loops, malformed rules, maximum dependency chains and cycle termination. Verify historical bytes and unapproved simulation isolation. Rehearse prior snapshots and copied revisions 25 and 26 with state hashes, replay, complete publication and equivalent UTC dry runs. Repeat Release, full tests including MCP, authored validation, deterministic exports, resource measurements and applicable bilingual browser checks. Document remaining risks and the 5.10 handoff after acceptance. No 5.9 code accompanies this plan.
