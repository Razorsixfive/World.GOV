# Autonomous government release checklist

> Historical preactivation checklist from 30 November 2026. The initializer, automated operations, issue publication and Pages deployment subsequently succeeded. See the [stabilization and release report](stabilization.md) for verified production status.

Updated 30 November 2026. This records engineering results independently of fictional administrative success.

## Release status

Subsequent maintainer request: enabled the five runtime configuration switches. GitHub variables and workflow dispatch remain operator steps; this source change did not run or activate a remote workflow. The verification record below describes the earlier release-preparation checkpoint.

Local implementation and release rehearsal are complete. Source changes remain uncommitted in this checkout. Live operations, issue publication, Pages deployment and repository permission changes have not been activated. The requested remote initialization was attempted through the connected GitHub integration, but GitHub rejected creation of the state tree with HTTP 403, `Resource not accessible by integration`. No canonical branch was created by that attempt. A validated dormant canonical snapshot with five DIA cases and five reports exists locally in `.artifacts/release-rehearsal/`.

Use [First autonomous deployment](government-release.md) for the exact repository variables and manual initializer. After normal source review/merge, the initializer can use the repository's existing job-scoped GITHUB_TOKEN policy. Do not broaden repository permissions or disable protections to bypass a rejection.

## Release-blocking engineering requirements

| Requirement | Status and evidence |
| --- | --- |
| Safe initialization | Implemented. Manual workflow has a read-only rehearsal and exact repository-name confirmation for its separate write job. Existing canonical state is a no-op; partial, corrupt, foreign or demonstration state is rejected. Bootstrap seeds five fictional canonical cases while runtime switches remain false. |
| Durable archival | Implemented. Storage schema v2 indexes up to eight immutable compressed partitions with SHA-256 checksums, byte/expansion limits, configurable active retention and atomic Git reference publication. Case identifiers, full histories, deduplication and receipts are retained. |
| Migration and recovery | Implemented. Explicit canonical v1 migration, verified portable backup/restore, new-destination-only local restore, pinned old-commit reads, interrupted-write recovery and non-forced concurrent update rejection. Demonstrations cannot be promoted. |
| Publication recovery | Implemented. Reserve at most two case IDs per 24-hour window before issue writes; checkpoint each acknowledged receipt. Retry only the reserved cases. Only bot-owned fictional issues can be updated. No comments, closures, labels, merges or permission changes. |
| Agency records | Implemented. Funding decisions/disputes, investigation evidence and threat provenance, committees, approved public document copies and append-only fictional ink-retention reviews. Original money, deadlines, problems and documents remain retained. All seven agencies have bounded proactive schedules. |
| Portal breadth and growth | Implemented. Metadata organization chart, agency totals/activity, related policy cases, dedicated document routes and public redaction, 100-record registry partitions and incremental loading. Filters explicitly cover loaded records; full-snapshot agency totals remain available. |
| Existing website publication | Implemented. Shared exporter and existing Pages workflow, pinned canonical commit, final-artifact verification including gzip/Brotli companions, base path and 404 fallback. A paused or incomplete canonical state stops deployment rather than replacing it with empty government data. |
| Security and limits | Preserved. Fixed repository/API boundaries, no runtime executable loading, metadata-only event sampling, bot filtering, separate demonstration provenance, existing engine/API limits, agency/routing switches and all live config gates. No protections or account permissions changed. |
| Initial remote state | Pending external authorization capability: GitHub integration returned 403 on tree creation. Use the manual initializer after source merge; it is already implemented and rehearsed. |
| Hosted publication acceptance | Pending explicit live activation approval. Local and fake-HTTP checks cannot establish actual hosted token policy, Pages environment approval or a deployed public URL. |

## Verification

- Full solution: **111 passed, 0 failed, 0 skipped**. Final full run took 70 seconds. Tests cover archive/checksum/schema corruption, migration, restore, concurrent/ambiguous writes, partial publication reservations, demonstration/federation boundaries, agency records and partition loading, alongside the existing historical/content/translation regressions.
- The exact initializer rehearsal script built, tested, validated, initialized twice without a byte change, backed up/restored, published Blazor, and verified the final artifact including compressed dataset copies. Five canonical cases and five reports were visible in the artifact.
- After the final missing-archive safeguard, all **57 government regression tests passed** again. Missing objects cannot be treated as an absent canonical branch.
- Content validation: **2 countries, 20 incidents, 36 sources**. No historical country files changed.
- All workflows passed actionlint 1.7.12. Hosted execution of the new initializer/publication changes remains pending source merge and authorized execution.
- Browser: published repository-prefixed deep links, organization chart, DIA totals, investigation registry, canonical case/evidence/document navigation, English/Danish rendering and keyboard Enter/Escape verified. At 390 pixels the case and organization views had no horizontal overflow. No console errors. Temporary viewport restored.
- Dropdown dismissal on navigation/outside clicks remains implemented; Enter/Escape behavior was rechecked.

## Deliberate bounded scope

The Events API adapter samples at most the latest 100 events daily; it is not a comprehensive webhook delivery service. Archive objects/history are retained, with hard size limits that stop operations safely when reached; no automatic destructive pruning is performed. Registry filters apply to loaded batches, as labeled. Technical payloads and authored report/document bodies remain English.

Sixteen documented administrative patterns map to reviewed handlers; they are not claimed to be sixteen independent runtime subsystems. Independently authenticated agency Apps and cross-repository federation remain optional future architecture, not installed services. The fictional constitution grants no actual authority or permissions.

## Source map

- Core: shared configuration, case, agency, publication and public-data contracts.
- Tooling: GovernmentArchive/ArchiveStore/Initialization, GitHubGovernmentArchive/Client, engine/scheduler/event intake, substantive case records, projection and final publication verifier.
- CLI: dormant initialization, migration, backup/restore, pinned pulls, local simulation and verification commands.
- Web: existing Blazor portal, shared registries, organization chart, case/document pages and English/Danish labels.
- Workflows: manual `government-initialize.yml`, bounded `government.yml`, existing `deploy-pages.yml`, and independent disposable simulation preview.
- `scripts/Test-GovernmentRelease.ps1`: the reproducible local/CI release rehearsal.
- `government/deployment-profile.json`: reviewed candidate only; never loaded implicitly. Runtime `government/government.json` now has the approved enabled values.

See [operations](government-operations.md), [release instructions](government-release.md) and [ADR-005](architecture/ADR-005-global-fictional-government.md).
