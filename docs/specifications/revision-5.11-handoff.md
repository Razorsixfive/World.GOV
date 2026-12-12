# Revision 5.11. Interactive Citizen Portal

**Planning only. Await explicit authorization.** [Master section 16](revision-5.0.md#16-revision-511---interactive-citizen-portal) · [Tracker](revision-5-tracker.md) · [5.10 evidence](revision-5.10-implementation.md)

## Start from the existing service

Record HEAD, inherited edits, SDK, test counts and pinned archive hashes. Read AGENTS.md, [data authority](../architecture/ADR-013-revision-5-data-authority.md), [legislative boundaries](../architecture/ADR-021-legislative-runtime.md) and [economic boundaries](../architecture/ADR-022-economic-runtime.md). Inventory the public case pages, manifest loader, localization fallback, accessibility checks and browser download support.

Trace [APP-001](../../government/scenarios/citizen-application.json) from application.file through InstitutionalOperations, OperationRegistry, GovernmentEngine and GovernmentProjection. Inspect the certificate cycle, retries, three sequential fees, service review and returned findings. Preserve the existing fictional closing balance of 84.01 and the autonomous monthly scenario. Identify pure domain decisions that Core can share with WebAssembly without importing Tooling, the store or remote clients. The 5.9 and 5.10 previews are private examples. Their JSON cannot authorize a visitor's ruling or payment.

## Scope decisions for implementation

1. Select a representative end-to-end journey with a real completion path. Map prerequisites, missing documents, fees, referral, deadline changes, decision, complaint and appeal to explicit domain transitions. Show why a request is blocked and how to continue. Keep terminal and exhausted states legible.
2. Define disposable browser-local state, deterministic fictional references and ordered receipts. Plan an explicit reset and bounded export with clearly fictional documents. Use synthetic choices only. Avoid free-form personal details, accounts, telemetry, writes to canonical state, external publication and workflow calls.
3. Set hard bounds for actions, referral and complaint depth, duplicate submissions, storage, generated files and concurrent sessions. Decide what survives a refresh and how navigation and reset affect outstanding operations. Preserve static Pages routing and existing public URLs.
4. Provide English and Danish strings, keyboard navigation, visible focus, accessible feedback and mobile layouts. Distinguish a local simulation from the published government and real authorities throughout.

## Acceptance and verification

Demonstrate a complete interactive process based on shared behavior. Test successful and blocked paths, cycle exhaustion, replay, fee rounding, repeated clicks, deadline changes, appeals, export safety, reset and two independent sessions. Check network activity and unchanged canonical fixtures. Exercise both locales and fallback, narrow and landscape sizes, browser back navigation and resource ceilings. Repeat Release build, full tests including MCP, authored validation, deterministic exports, copied archive recovery and equivalent UTC dry runs. Record measurements, limitations and the next handoff. Leave the 5.12 sandbox deferred.
