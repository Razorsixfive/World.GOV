# Autonomous government implementation tracker

Specification: user-supplied Master Implementation Specification revision 3.0, 29 November 2026.

This checklist records engineering status, independently of fictional administrative success. No push, deployment, GitHub App installation, repository permission change, or live automation activation is authorized in this implementation session.

## Repository-specific plan

1. Preserve the clean baseline, country contracts, historical records, Denmark.NET, and data-only Germany. Reuse Core for contracts, Tooling for validation/execution/export, the existing CLI and Blazor portal. No new project or runtime plugin loader.
2. Add the fictional constitution and configurable executive, seven agency manifests, scoped policy references, and a validated administrative pattern catalog.
3. Implement deterministic, idempotent bootstrap and interdepartmental scenarios using registered typed handlers. Preserve original problems, money, deadlines and decisions. Enforce real limits independently of fictional budgets.
4. Persist versioned state with exclusive access, optimistic revision checks and atomic replacement. Separate publication payloads from domain execution and explicitly project public data through StaticSiteExporter.
5. Add CLI inspection, validation, dry runs, demonstrations and export; integrate the optional dataset into the existing portal, with dynamic agency routes, case timelines, reports and provenance.
6. Extend English/Danish catalogs, group navigation, repair mobile date layout, and verify builds, tests, export and representative browser views.
7. Prepare disabled automation and document durable branch integration, publication recovery and optional GitHub Apps accurately. Track any unimplemented requirements below rather than claiming deployment readiness.

## Phase status

| Phase | Status | Evidence / continuation |
| --- | --- | --- |
| 0 Discovery | Implemented | Clean main working tree; no applicable AGENTS.md found. README, governance, changelog, GDD, ADRs, country/tooling/CLI/web/tests/workflows inspected. .NET 10.0.403 installed. |
| 1 Constitution | Implemented | Configurable executive, approved titles, ten articles, executive page and rights boundary. Graphical organization chart remains open; parent/appointment lists exist. |
| 2 Agency contracts | Implemented and tested | Seven discovered agencies; schemas, hierarchy, routes, schedules, templates and scoped policies validated. Data-only ARC fixture appears through shared export/UI; compile-time executable fixture uses the same interface. |
| 3 Policies and patterns | Partial | Shared GOV-003 arithmetic preserves Denmark's API. Sixteen complete metadata records; some reuse generic handlers rather than full specialized behavioral models. |
| 4 Administrative core | Implemented, growth partial | Deterministic IDs, bounded routing, audits, cancellation, persistent queues, atomic local state, SHA-checked remote state, public projection and CLI. Partitioned archives/migration tooling remain open. |
| 5 DIA | Partial | Five idempotent bootstrap cases, investigation/legitimacy reports and daily/ISO-weekly/monthly schedules. Public repository event sampling and guarded reopening are implemented; richer evidence/threat fields remain open. |
| 6 Portal foundation | Implemented, polish partial | Dynamic agencies/cases, financial/deadline registries, filtered/paginated activity/cases/reports, news, transparency, forks, patterns and locales. Further specialized documents and organization chart remain open. |
| 7 Specialized agencies | Partial | All seven agencies produce audited operations and canonical reports. MFA preserves budget revisions; DEA preserves deadline revisions. Full funding ledgers, committee/document objects and retention simulation remain open. |
| 8 Interdepartmental scenario | Implemented and tested | Twelve operations through seven agencies, closure and reopening. Original problem, budget and deadline remain visible. |
| 9 Automation/publication | Implemented opt-in, live unverified | Disabled preview/live workflows, durable state branch, bounded publisher with lost-receipt recovery, public fork collection and explicit reusable Pages call. No event triggers or live activation. |
| 10 Quality assurance | Passing checkpoint, ongoing | 101 tests pass, content validation and actionlint pass, deterministic exports and static publish succeed. Published deep links, route pagination reset, Danish mobile registries and an error-free browser console verified. |
| 11 Bot federation | Boundary documented | Single workflow identity with agency attribution, injected HTTP boundary and optional installation-token instructions. No separate Apps installed or federated services implemented. |

## Verification log

- Initial sandbox compiler attempt was canceled; later authorized builds succeeded.
- `dotnet test World.GOV.sln --configuration Release --no-restore`: **101 passed, 0 failed, 0 skipped**, latest completed run 38 seconds. Covers country compatibility, data-only/executable agencies, schemas, deterministic scenarios, limits, cycles, disabled gates, cancellation, corrupt/unknown state, CAS, locks, dry runs, public projection/revocation, HTML encoding, locale completeness, dynamic pages, schedule deduplication and fake-HTTP publication recovery/security.
- `validate`: **2 countries, 20 incidents, 36 sources**, plus valid government configuration/references. `git diff -- countries` is empty. Denmark.NET remains compatible; Germany remains data-only.
- `git diff --check`: passed; Git reports only Windows line-ending normalization on CSS.
- Official checksum-verified **actionlint 1.7.12**: all workflows pass. ShellCheck and Pyflakes integration disabled because they are not installed; hosted workflow execution remains untested.
- Static `dotnet publish` to `.artifacts/government-web`: succeeded. The SDK notes that optional `wasm-tools` native optimization is absent; normal trimmed Blazor output was generated.
- Demo bootstrap plus complaint: **6 cases, 17 reports, 0 pending messages, revision 2**. Repeating both commands leaves the state byte-identical.
- Two exports with `SOURCE_DATE_EPOCH=1767225600`: **57 files byte-identical**.
- Browser: dropdown closes on page links, outside content clicks and Escape. Historical date rows stack on mobile; government notice has no horizontal overflow at 390 pixels. Published `/World.GOV/government/cases/CASE-00001` loads through a Pages-style 404 fallback with all twelve decisions. Desktop MFA filter includes its participating case even though DIA currently owns it. Tablet Reports pagination reaches the remaining seven of seventeen reports.
- HTTP integration uses a stub only. No real GitHub writes, App installation, workflow dispatch, Pages deployment or live enablement has occurred.

## Remaining requirements

The full specification is **not complete**. Source changes are local and uncommitted. Continue in this order:

1. Completed browser regression: Reports page 2 now resets to News page 1. English/Danish, 390-pixel financial/deadline registries, 768-pixel report pagination and 1280-pixel case filtering verified. Viewports restored; no browser console errors.
2. Implemented bounded issue/PR/push/fork sampling and reopened **bot-owned fictional** case intake, durable event deduplication, local dry runs, hostile payload tests and bot filtering. The daily sample covers at most the latest 100 API events and is explicitly incomplete. A comprehensive delivery queue/webhook service remains optional future work; current workflow triggers remain manual/scheduled, preventing contributor-triggered job storms.
3. Implement versioned partitioned archival, indexed current state, retained deduplication/case tombstones, checksum verification, crash recovery, migrations and restore tests. The existing 900 KB remote state cap stops growth safely; it is not an archive solution. Configurable operational retention remains open.
4. Expand substantive agency behavior: per-agency funding ledgers/disputes, evidence/threat fields with provenance, committee/document objects, ink-fading/retention semantics and further proactive scenarios. Do not claim every documented pattern is an independently implemented subsystem.
5. Finish portal breadth: metadata-derived organization chart, richer related-case/investigation links, agency-specific metrics/allocations/activity and specialized public documents/redaction. Current news is the MOT report subset; transparency is the approved-report registry. Report bodies are explicitly English. Case/report summary indexes still download as whole arrays despite UI pagination; partition them for long-term growth.
6. Broaden integration tests for multi-case partial publication failures, malformed remote responses, archived-state resumption and federation boundaries, plus representative accessibility/keyboard testing. Validate future event workflows with actionlint and security review.
7. Only after engineering completion and separate authorization, perform controlled live state-branch, issue and Pages verification. Live activation remains outside this session's authorization.

## Agency implementation status

| Agency | Current behavior |
| --- | --- |
| DIA | Investigation opening, legitimacy audit, fictional reports, seeded and periodic cases. |
| MFA | Funding approval/refusal status; GOV-003 baseline reclassification with immutable original expenditure and revision history. |
| DOJ | Circular justification with audited review status. |
| BPA | Documentation requests, committee formation, responsibility referral, closure and reopening. |
| MOT | Success proclamation derived from canonical administrative outcomes and exposed as fictional news. |
| DPA | Fictional retention/ink-decay review; actual records remain retained. |
| DEA | Append-only deadline extensions with reasons, original/current dates and unresolved-task status. |

## Architectural decisions and changed files

Existing Core, Tooling, CLI, Blazor, locale catalogs and Pages pipeline are reused. No project per ministry, runtime assembly loader or country-specific engine dependency was added. `country:standard` references make fictional adoption explicit. Authored configuration, internal state and public projections are separate. Real governance, contributor rights and the MIT license are retained.

- `government/`: configuration, constitution, seven agency manifests, two scenarios and sixteen patterns.
- `schemas/`: government, agency, pattern, scenario and state v1 contracts, including nested event/case/report/receipt schemas.
- `src/World.GOV.Core/GovernmentContracts.cs`: shared contracts and GOV-003 arithmetic; Denmark.NET's existing service delegates without changing its API.
- `src/World.GOV.Tooling/`: catalog, operation registry, engine, scheduler, event intake, local state store, public projection and GitHub client; existing schema/export integration extended.
- `src/World.GOV.Cli/`: local/remote government modules and command/help/validate/export integration.
- `src/World.GOV.Web/`: government data service, shared page, emblems, navigation, filters/pager, dropdown dismissal and responsive CSS. Both maintained locale files extended.
- `tests/World.GOV.Tests/GovernmentEngineTests.cs` and `GovernmentPublicationTests.cs` and `GovernmentEventTests.cs`: domain, persistence, public rendering and fake-HTTP integration coverage.
- `.github/workflows/`: disabled preview/live government workflows and optional canonical state input on the existing Pages pipeline.
- `scripts/Start-Portal.ps1`: explicit `-GovernmentDemo` and `-GovernmentState` options; ordinary startup remains empty and disabled.
- README, CHANGELOG, CONTRIBUTING, GOVERNANCE, ADR-005, agency/operations guides and `templates/NO_AGENCY`: behavior, extension paths and boundaries.

Generated demos, exports, static build and verification helpers remain in ignored `.artifacts/` or ignored `wwwroot/data/`. See [the operating guide](government-operations.md) for local demonstration/preview, state strategy, public contracts, actual limits, activation and future GitHub App instructions. Do not rerun initial generation helpers over reviewed manifests or schemas.
