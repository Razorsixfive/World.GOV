# Revision 5.17. Engineering Portal and Technical Showcase

**Planning only. Await explicit authorization.** [Master section 22](revision-5.0.md#22-revision-517--engineering-portal-and-technical-showcase) · [Tracker](revision-5-tracker.md) · [5.16 verification](revision-5.16-implementation.md) · [5.13 observability](revision-5.13-implementation.md)

## Intake and architecture

Record HEAD, worktree state, SDK, platform, verification date, existing gates and actual test totals. Read AGENTS.md, the master, tracker, latest report, [authority](../architecture/ADR-013-revision-5-data-authority.md), [route publication](../architecture/ADR-007-route-specific-static-publication.md) and [API decision](../architecture/ADR-028-static-history-api.md). Inspect the 5.13 operations summaries, browser Developer view, project references, ADRs, CI and release checks, MCP capabilities, federation and [public contract](../public-api.md). Verify which artifacts exist on a clean checkout. Ignored local logs and uncommitted changes have no durable commit identity.

Plan a dedicated static Blazor route such as `/engineering`. Reuse existing navigation, locale fallback, loading, accessibility and bounded data readers. Review whether a separate optional, versioned engineering dataset is needed. Keep the 5.16 history projection closed. Its checksum and publication identity have different meanings. Avoid recursive measurements of an artifact that contains its own size or hash.

## Implementation sequence once authorized

1. Map each claim to a public report, decision or reproducible command. Cover technology, project boundaries, domain ownership, integrity, publication, autonomous operations, security, MCP review, federation consent, testing, scale and recovery. Identify which versions are local contracts, packaged artifacts or actually released. Avoid promoting 5.16 local verification to production status.
2. Define reproducible metrics with source commit, measurement date, environment, tool, input scope and freshness. Separate authored history, documentation, tests, executable code, generated output and synthetic scales. Prefer machine-readable test outcomes. Show real failures and skips. Never infer coverage from test counts. Mark missing, dirty, stale or incomparable evidence clearly. Retain the distinction between technical build results and fictional diagnostics.
3. Consider generating dependency edges from project references and annotating runtime responsibilities with reviewed descriptions. Support keyboard navigation and a textual alternative covering publication, government, draft and federation boundaries. Keep heavy data off unrelated routes. Add public strings to English and Danish catalogs and test fallback.
4. Allowlist public evidence fields. Exclude machine paths, credentials, raw logs, environment variables, unreviewed content, private government and federation data. Test malicious labels, stale reports, mismatched identities, absent measurements, generation limits and old manifests. Keep package upload, deployment, dispatch and canonical writes separately gated.

## Verification and exit

Run Release build, full solution tests, authored validation, MCP and analyzer checks, clean client generation, deterministic export and compatibility comparisons. Check the real engineering route in both locales across existing viewport sizes, keyboard and screen-reader semantics, request counts and offline or missing-data behavior. Verify current and prior consumers, both archive pins, UTC dry runs and seed 4202 controls. Use the matched 5.5 scale-source workload for comparisons. Record source and environment for every number. Link evidence and limitations in the report and tracker. Prepare the 5.18 handoff only after acceptance. No 5.17 implementation is included in 5.16.
