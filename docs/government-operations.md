# Fictional government: local operation and controlled publication

You can run the simulation locally without credentials. On GitHub, repository variables control whether the scheduled workflow runs and whether it reads public activity, publishes issues or updates Pages. Repository permissions and contributor rights follow the project's regular rules. [First deployment](government-release.md) · [Production status](stabilization.md) · [Governance](../GOVERNANCE.md)

## Compare 98 fictional days

From the World.GOV root, run one pair at a time. Redirect stdout to a fresh private file outside any web root. The optional Python step prints the paired counts, denominators, rate differences and failed gates. It only reads the local file.

~~~text
dotnet build World.GOV.sln -c Release
dotnet run --project src/World.GOV.Cli -c Release --no-build -- government schedule-v1 expanded 101 --dry-run > ../my-schedule-pair.json
python -B scripts/g3_metrics.py ../my-schedule-pair.json
~~~

Choose `original` for seven agencies or `expanded` for eleven. Seed 17 is calibration. Seeds 101, 202 and 303 shift when counter discrepancies arrive. The returned array contains legacy then contextual results. Each starts empty on January 1, 2026. A delayed check retains its first due day and case key. Look at day 31, then day 32 under pressure. The contextual desk may simply file a receipt when nothing changed.

Each journal contains private diagnostics and synthetic outbox entries. Keep it separate from portal data and all government state files. This command accepts no state path, never publishes, and writes no checkpoint. It checks the day 31 restart, final action replay and archive round trip internally. A refusal leaves no authorized continuation. Preserve the failed inputs and investigate the version, registration and limits before rerunning in fresh storage. The existing scheduled workflow stays on its original registration and can still miss a key if a saturated period ends before retry.

See the [comparison ledger](specifications/revision-7.G3-ledger.md), [parallel editions](specifications/revision-7.G3-weeks.md) and [recovery design](architecture/ADR-059-schedule-rehearsal.md).

## One missing letter

Run the private, fictional P-17 review from the solution root with .NET 10. Each command prints the complete ledger and takes no state path.

~~~text
dotnet run --project src/World.GOV.Cli -c Release -- government permit-v1 brief --dry-run
dotnet run --project src/World.GOV.Cli -c Release -- government permit-v1 register --dry-run
dotnet run --project src/World.GOV.Cli -c Release -- government permit-v1 recurring --dry-run
~~~

Read `review.audit` in order. All three applications ask BPA to restore the missing “a” in “Procedurl”. In `brief`, the Ministry of Scope Creep (MSC) defends the original request. In `register`, MSC proposes a national terminology register. BPA rejects it and retains authority over its own form. In `recurring`, three confirmed defects qualify for a smaller pilot. Look for the MFA allocation, the BPA acceptance and the next day's review. The pilot has been approved. The typo remains in service.

Compare `review.cases[0].documents` with the master recorded in `evidence`. Only verification changes `problemSolved`. Staff days in the funding record and spending in the findings belong to the pilot. The one ordinary correction requires no additional funding. Every new step uses the next UTC day from 1 January 2026. A run ends within eight decisions.

This separate registration leaves the seven scheduled offices unchanged. Reports stay private, the outbox stays empty and the CLI writes no snapshot. For a step-by-step .NET example see [PermitTests](../tests/World.GOV.Tests/PermitTests.cs) and the [verification report](specifications/revision-7.G1-implementation.md).

## Permit counter trials

Open **Government → Agencies → Permit counter trials**. Select MAS, MPTS or MDT and expand a case to read each official claim alongside what changed. The reader works in English and Danish. Each office has a direct link under `government/service-examples/`, for example `government/service-examples/MPTS`. These are fixed fictional examples. No visitor action opens a real case or sends a report.

Run a trial from the solution root. Substitute any input in the table for `confirm`.

~~~text
dotnet run --project src/World.GOV.Cli -c Release -- government service-v1 confirm --dry-run
dotnet run --project src/World.GOV.Cli -c Release -- government service-v1 confirm --pause MDT --dry-run
~~~

| Desk | Inputs | What to check in `review.audit` |
|---|---|---|
| Administrative Simplification (MAS) | `simplify`, `safeguard`, `confirm`, `backlog` | Compare retired forms with required steps. Three confirmations can turn four steps into five. A queue of six makes reuse preferable. |
| Permanent Temporary Solutions (MPTS) | `repair`, `renew`, `unsafe` | Check temporary access, maintenance days, root repair and the dated renewal separately. |
| Digital Transformation (MDT) | `online`, `duplicate`, `retention` | Compare online intake with a receipt verified by BPA. DPA can refuse a second copy and send the applicant back to the counter. |

Only the exact dry-run syntax is accepted. An optional `--pause MAS`, `--pause MPTS` or `--pause MDT` before `--dry-run` closes intake for trials requiring that desk. The CLI prints the roster, intake result and private ledger. It saves nothing. Existing registrations, schedules and the published roster stay unchanged.

For isolated .NET runs, load `GovernmentCatalog.LoadServiceV1(root, input, paused)` with the same input on every restart. Keep one private store per input. Start at `PermitReview.Start` and call `ServiceReview.Advance` at each first pending UTC instant. Save with the expected revision and reload on conflict. Paused intake still drains committed work. A disabled recipient keeps its queue until restored. Keep the matching reader for backups. Never transfer a trial to canonical storage. See the [recovery tests](../tests/World.GOV.Tests/ServiceReviewTests.cs) and [G2 evidence](specifications/revision-7.G2-implementation.md).

## Local demonstration

For private .NET episodes with discovery, one operation per step and deterministic replay, use the [simulation environment](simulation-environment.md). It starts empty and has no state file.

From the repository root, with .NET 10 installed:

On Windows, `powershell -NoProfile -File scripts/Start-Portal.ps1 -GovernmentDemo` builds, prepares the labeled demo and starts the portal. Use `-GovernmentState path/to/state.json` to select an existing snapshot instead. Stop any existing portal first so the launcher can rebuild it. These switches never enable remote automation.

```text
dotnet build World.GOV.sln --configuration Release
dotnet test World.GOV.sln --configuration Release --no-build
dotnet run --project src/World.GOV.Cli --configuration Release --no-build -- validate
dotnet run --project src/World.GOV.Cli --configuration Release --no-build -- government bootstrap --state .artifacts/government/demo-state.json
dotnet run --project src/World.GOV.Cli --configuration Release --no-build -- government scenario run administrative-closure --state .artifacts/government/demo-state.json
dotnet run --project src/World.GOV.Cli --configuration Release --no-build -- export --government-state .artifacts/government/demo-state.json --output src/World.GOV.Web/wwwroot/data --build-status succeeded
dotnet run --project src/World.GOV.Web --configuration Release --no-build --no-launch-profile --urls http://localhost:5255
```

Only supply `--build-status succeeded` after a successful build. Open `/government`, `/government/cases/CASE-00001`, `/government/budgets`, `/government/deadlines`, `/government/news` and `/government/transparency`. Historical routes remain under `/history`, `/incidents` and `/countries`. Stop the server with Ctrl+C. The ordinary Windows launcher exports an empty government unless `-GovernmentDemo` or `-GovernmentState` is selected; it does not silently create demonstrations.

The five DIA seeds plus the complaint produce six cases and seventeen reports. The complaint visits all seven agencies through twelve operations. Its approved budget remains 2,000, expenditure 4,500 and original overrun 2,500. Reporting changes the baseline to 4,500 and the reported overrun to zero; money recovered remains zero. The original 2027 deadline becomes 2028. Closure, reopening and the unresolved problem all remain in the timeline. These are explicitly seeded demonstrations dated 1 January 2026, not observations of current activity. Repeating either scenario does not duplicate its cases or reports.

```text
dotnet run --project src/World.GOV.Cli -- government status
dotnet run --project src/World.GOV.Cli -- government agencies list
dotnet run --project src/World.GOV.Cli -- government agency show DIA
dotnet run --project src/World.GOV.Cli -- government patterns list
dotnet run --project src/World.GOV.Cli -- government case show CASE-00001 --state .artifacts/government/demo-state.json
dotnet run --project src/World.GOV.Cli -- government tick --dry-run --at 2026-11-29T06:37:00Z --state .artifacts/government/demo-state.json
```

Local `bootstrap`, `scenario run`, `run`, `tick` and `observe` support `--dry-run`. Proposed outbox payloads appear in JSON stdout; no state is saved. Explicit local scenarios may run while the global switch is off. Ordinary `run` obeys it; `tick` also requires scheduled operations unless previewing with `--dry-run`. Remote commands reject `--dry-run` before HTTP access; pull a snapshot and preview it locally instead. CLI output and report bodies remain English.

## State and public contracts

The [newspaper and Gazette](government-press.md) use the existing report partitions. The [publication decision](architecture/ADR-026-government-press.md) covers legacy verification, correction and withdrawal. No additional publishing step is required.

The [Operations Center and case trace](government-observability.md) read the approved snapshot. The guide defines workload, administrative debt, causal links and missing stages. [ADR 025](architecture/ADR-025-government-observability.md) records transfer and traversal limits.

Authored configuration is under `government/`; local mutable state defaults to ignored `.artifacts/government/state.json`. State schema version 1 includes cases, messages, processed-event IDs, decisions, reports, publication receipts and public fork metadata. Exclusive file access, revision comparison, exact-byte validation and atomic same-directory replacement protect local saves. Unknown schema versions fail closed. Back up the last valid snapshot before any manual repair; do not delete deduplication or audit records to unblock a run.

The canonical remote store is the separate `government-state` branch. Storage v2 keeps `state.json` as an indexed manifest and up to eight immutable `objects/<sha256>.gz.b64` partitions (four current and four archived buckets). Domain records retain schema v1. Each read pins a Git commit, checks every object hash/size, decompresses within a strict byte budget, checks index membership and revalidates all domain references. The configurable `activeRetentionDays` (30 by default) moves quiet cases without pending work/publications into archival storage. All case IDs, evidence, history, deduplication IDs, observation IDs and receipts are retained; archives are fully rehydrated for execution, reopening and website export. Archival never reports deletion as actual data removal.

Writes create objects and a Git tree/commit before one non-forced reference update. Concurrent sibling commits fail rather than overwrite each other. Identical snapshots create no commit. Old objects/history remain retained for recovery; orphaned objects from an interrupted write are not referenced by the active index. The explicit initializer creates a data-only branch and five canonical fictional bootstrap cases without enabling operations. Legacy canonical v1 snapshots have an explicit migration command; demonstrations cannot be promoted. Pulls preserve revision, and artifacts/caches are not canonical state. Backup/restore commands verify portable packages and refuse destructive destination replacement. See the release guide for recovery steps.

`StaticSiteExporter` remains the sole publication path. It emits government manifest, agencies, partitioned case/report/document indexes (100 records per fetch), individual cases and documents, latest 100 decisions with matching case summaries, individual reports, patterns and revolution registry. Full case histories load only on their detail routes. Registries load the first batch and offer an explicit next-batch button; the UI states when filters cover only loaded records. Agency totals use the complete approved snapshot. Documents publish only their approved public copies, with explicitly fictional redaction and ink-fading displays. Public release requires an explicit boolean on the case and report; fictional classification does not grant permission. Raw pending queues, outbox bookkeeping, credentials and deduplication sets are absent. Revoked case/report files are removed on re-export. Validation completes before export begins, but local multi-file writes are not a filesystem transaction: use a fresh staging directory and publish only after success. The Pages workflow follows that rule and leaves the deployed site intact after a failed build/export.

Stable IDs and sorted projection support reproducible output with `SOURCE_DATE_EPOCH` and the same state/input/build metadata. Browser timestamps describe the exported snapshot. Old administrative data displays a stale-data notice; uncollected forks have an unknown state rather than an invented count. Public forks retain their actual repository URLs, numeric repository IDs and timestamps, with an explicitly fictional territory classification. No private forks or personal profile fields are collected.

## Archive capacity planning

For a release or recovery rehearsal, use separate copies of the latest verified archive and its previous trusted checkpoint. The [release recovery guide](government-release.md#6-existing-installations-and-rollback) covers a Pages failure, source rollback and archive recovery.

The archive index and each base64-encoded partition have independent 900,000-byte caps. Each expanded part has an 8,000,000-byte cap. There are four current buckets and four archived buckets. Review the largest bucket in both encoded and expanded form. Moving a case between buckets does not reclaim its history, and one report or receipt can change the byte distribution more than several cases.

At the two pinned checkpoints from 3 December 2026, the local index copies were 7,991 bytes. The referenced parts topped out at 12,008 encoded and 74,635 expanded bytes. The seed 4202 large workload used 198,204 index bytes, up to 76,000 encoded and 683,381 expanded bytes in one part, and all eight buckets. It retained 1,601 cases, 3,201 reports, 4,801 decisions, 48 pending entries and 512 publication receipts. [Revision 4.11 archive measurements](specifications/revision-4.11-implementation.md#government-archives-and-constitutional-runtime)

The configured schedule has one daily key, one ISO-weekly key and eleven monthly keys. That allows up to 47 distinct scheduled case seeds in a 31-day month and conservatively up to 551 in a year, subject to the 8-case, 32-operation, 32-report and 64-pending limits. Using the large fixture's observed record mix and bucket distribution, 551 additional cases would add about 68 kB to the index and about 26 kB encoded and 235 kB expanded to its largest partition. This model excludes repository-event growth and changes in report lengths, receipt counts or bucket balance. Plan from repeated measurements of pinned copies, using the established limits.

Review capacity with the maintainer when any index or part reaches half of its cap, or when recent growth would reach a cap before the next planned review. Half capacity is a planning checkpoint. A rejected archive write leaves the previous snapshot available to restore. Keep it pinned and use the local backup and restore checks when evaluating capacity changes.

## Actual execution and publication bounds

| Boundary | Default enforced limit |
| --- | --- |
| Engine operations / reports | 32 per run |
| New cases / pending messages | 8 per run / 64 queued |
| Message depth | 16; further work remains pending |
| Agency operations | 12 per agency per run |
| Engine duration | 20 seconds, checked between operations |
| HTTP requests | 30 per remote command, including retries |
| HTTP timeout / command lifetime | 30 seconds / 2 minutes |
| Issue publication | At most 2 case batches per 24 hours; at most 20 reports per batch |
| Issue body | 60,000 characters; oversized batch fails before writing |
| Issue/fork lookup | At most 10 pages of 100 records; incomplete collection fails closed |
| Canonical archive | Index and each compressed object at most 900,000 bytes; up to 8 partitions, each at most 8 MB expanded |

Engine limits are schema-bounded configuration. HTTP/publication bounds are reviewed code constants. Fictional funding cannot alter either. The live workflow has up to six remote commands including snapshot pinning and the Pages pull (operation, optional forks, optional observations, snapshot, publication, website), so its conservative maximum is 180 requests, not 30. Publication checkpoints consume the same per-command budget; a budget failure safely resumes in a later run. Operation and observation commands each enforce the engine budget independently: together, at default limits, at most 64 operations and 16 new cases per workflow run. Observation intake also has a 24-hour interval. It has a serial concurrency group and job timeouts. Cancellation and handler failures leave caller state untouched. A future long-running handler needs a cancellable execution contract; pure current handlers finish synchronously.

The publisher reads bot-authored issues and excludes pull requests. It only updates the title/body of an issue with the configured bot author, exact case marker and fictional title prefix. It does not close issues, label them, comment, merge, change permissions or modify contributor discussions. No repository webhook intake is installed. Canonical reports supply the issue digest; only reports actually included in a batch receive receipts. Older digests remain available in GitHub edit history and the complete public case record.

The publisher durably reserves at most two case IDs before the first write and checkpoints each receipt. Retries within 24 hours resume only that reserved window; they cannot select extra cases. Oldest pending cases are selected first. If a write succeeds but its response or state save is lost, the next run searches for the existing case marker and compares the canonical body before creating/updating. Writes are never blindly retried. Reads retry once for 429/502/503 only, respecting a retry delay up to five seconds. Duplicate case markers, incomplete lookups, conflicting state SHAs and malformed responses fail for review. Mock HTTP tests exercise lost responses and conflicts; hosted publication evidence is recorded in the [stabilization report](stabilization.md).

## Public repository event intake

`government observe --events path/to/events.json --dry-run --state .artifacts/government/demo-state.json` previews a saved GitHub Events API array without network access or state writes. Input is limited to 100 entries and 2 MB. Live intake additionally requires `enabled` and `repositoryObservations` in reviewed configuration. The remote command is `government remote observe --allow-write`; no direct issue or pull-request workflow trigger is installed.

The adapter accepts public `IssuesEvent`, `PullRequestEvent`, `PushEvent` and `ForkEvent` metadata for the configured repository. It drops bot activity and private records; foreign repositories, malformed IDs and inconsistent URLs fail validation. It retains only an idempotency ID, event type/action, timestamp, public URL and the resulting fictional case reference. Issue text, labels, branch names, actor profiles and proposed code are discarded. A new public event produces a canned fictional review, not a claim about the contributor. Reopening only reuses a case when the observed issue author matches the configured publisher **and** canonical publication receipts already bind that exact issue URL to one case. Previous closure, original problem and budget/deadline histories remain intact.

Remote observation polls at most once per 24 hours and persists a longer `X-Poll-Interval` requested by GitHub. It samples the most recent 100 API entries and accepts at most the configured per-run case count (eight by default); duplicate delivery IDs survive restarts. This is deliberately a bounded sample, not a comprehensive repository event archive. High-volume events can leave the API window before a later sample accepts them. The Events API itself is delayed and has a finite history; do not infer continuous monitoring or complete coverage from this view. See the [official Events API limits](https://docs.github.com/en/rest/activity/events?apiVersion=2026-03-10) and [event payload contracts](https://docs.github.com/en/rest/using-the-rest-api/github-event-types?apiVersion=2026-03-10).

## Manual initialization and activation

Follow [First autonomous deployment](government-release.md). Initialization is manually triggered, idempotent and independent of live activation. The runtime configuration matches the approved enabled profile. The separate deployment profile is never loaded implicitly; repository variables remain independent gates. Do not change permissions or protections to accommodate failed jobs.

Schedules are UTC: preview 06:17, live operation 06:37. DIA uses daily, ISO-weekly and monthly keys. The other six agencies each have a monthly proactive review. Four additional monthly reviews use scenario templates and can continue across UTC dates. Excess due cases defer to the next run within the existing limits. These are periodic operations, not a daemon. GitHub schedules can be delayed or dropped and public schedules can be disabled after inactivity. See [scheduled event rules](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows).

## Local fictional federation

Use `federation multiverse --seed 4202` for the local three-office exercise. Its fictional approvals and historical proposals are disposable. No fork observation enrolls a participant. [Authority and limits](architecture/ADR-027-federation-universes.md)

The `federation demo` command runs two synthetic instances with separate in-memory state and explicit bilateral approval. Statements and disagreements use the same local engine limits and audit conventions as other reviewed operations. Demo reviews are private and create no outbox entries. The command has no production state or workflow entry point. [Local federation guide](federation.md)

## Future independently authenticated agency apps

Today there is one workflow identity with visible agency attribution. There are no installed agency Apps or stored private keys. The domain engine receives no credentials and the publisher accepts an injected HTTP client, providing a boundary for later separation.

A future operator can register a GitHub App, install it only on the intended repository, give its installation the minimum contents/issues permissions needed for its specific job, and supply a short-lived installation access token as `GITHUB_TOKEN`. Update `publisherLogin` to the verified App bot identity. Keep the private key in GitHub secrets, never government data or artifacts. Mint the token using the [official installation-token process](https://docs.github.com/en/apps/creating-github-apps/authenticating-with-a-github-app/generating-an-installation-access-token-for-a-github-app), with a scoped repository and permissions; never assume a fixed token length. Credential rotation, separate per-agency Apps and federated remote delivery require additional reviewed implementation. Preserve canonical IDs, idempotency markers and rate limits when splitting services.
