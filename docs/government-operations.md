# Fictional government: local operation and controlled publication

The implementation runs locally without credentials. Autonomous execution, GitHub writes and government website publication are disabled in the checked-in configuration. The [implementation checklist](government-implementation.md) identifies remaining specification work. Nothing in the fictional constitution changes real repository permissions or contributor rights.

## Local demonstration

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

Authored configuration is under `government/`; local mutable state defaults to ignored `.artifacts/government/state.json`. State schema version 1 includes cases, messages, processed-event IDs, decisions, reports, publication receipts and public fork metadata. Exclusive file access, revision comparison, exact-byte validation and atomic same-directory replacement protect local saves. Unknown schema versions fail closed. Back up the last valid snapshot before any manual repair; do not delete deduplication or audit records to unblock a run.

The optional canonical remote store is `state.json` on the separate `government-state` branch of the configured repository. Reads validate the schema and semantic references. Contents API writes use the current file SHA, so concurrent modifications fail instead of overwriting newer state. Identical state is not committed again. A pull preserves the canonical revision in its local copy. Missing remote branches/files fail; the client never initializes a branch or changes permissions automatically. Artifacts and caches are **not** canonical state.

`StaticSiteExporter` remains the sole publication path. It emits government manifest, agencies, case index, individual cases, latest 100 decisions, report index, individual reports, patterns and revolution registry. Full case histories load only on their detail routes. Public release requires an explicit boolean on the case and report; fictional classification does not grant permission. Raw pending queues, outbox bookkeeping, credentials and deduplication sets are absent. Revoked case/report files are removed on re-export. Validation completes before export begins, but local multi-file writes are not a filesystem transaction: use a fresh staging directory and publish only after success. The Pages workflow follows that rule and leaves the deployed site intact after a failed build/export.

Stable IDs and sorted projection support reproducible output with `SOURCE_DATE_EPOCH` and the same state/input/build metadata. Browser timestamps describe the exported snapshot. Old administrative data displays a stale-data notice; uncollected forks have an unknown state rather than an invented count. Public forks retain their actual repository URLs, numeric repository IDs and timestamps, with an explicitly fictional territory classification. No private forks or personal profile fields are collected.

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
| Canonical state | 900,000 bytes; further writes stop until archival support/maintenance |

Engine limits are schema-bounded configuration. HTTP/publication bounds are reviewed code constants. Fictional funding cannot alter either. The live workflow has up to four remote commands (operation, optional forks, optional observations, publication), so its maximum is 120 requests, not 30. Operation and observation commands each enforce the engine budget independently: together, at default limits, at most 64 operations and 16 new cases per workflow run. Observation intake also has a 24-hour interval. It has a serial concurrency group and job timeouts. Cancellation and handler failures leave caller state untouched. A future long-running handler needs a cancellable execution contract; pure current handlers finish synchronously.

The publisher reads bot-authored issues and excludes pull requests. It only updates the title/body of an issue with the configured bot author, exact case marker and fictional title prefix. It does not close issues, label them, comment, merge, change permissions or modify contributor discussions. No repository webhook intake is installed. Canonical reports supply the issue digest; only reports actually included in a batch receive receipts. Older digests remain available in GitHub edit history and the complete public case record.

If a write succeeds but its response or state save is lost, the next run searches for the existing case marker and compares the canonical body before creating/updating. Writes are never blindly retried. Reads retry once for 429/502/503 only, respecting a retry delay up to five seconds. Duplicate case markers, incomplete lookups, conflicting state SHAs and malformed responses fail for review. Mock HTTP tests exercise lost responses and conflicts; live publication has not been exercised.

## Public repository event intake

`government observe --events path/to/events.json --dry-run --state .artifacts/government/demo-state.json` previews a saved GitHub Events API array without network access or state writes. Input is limited to 100 entries and 2 MB. Live intake additionally requires `enabled` and `repositoryObservations` in reviewed configuration. The remote command is `government remote observe --allow-write`; no direct issue or pull-request workflow trigger is installed.

The adapter accepts public `IssuesEvent`, `PullRequestEvent`, `PushEvent` and `ForkEvent` metadata for the configured repository. It drops bot activity and private records; foreign repositories, malformed IDs and inconsistent URLs fail validation. It retains only an idempotency ID, event type/action, timestamp, public URL and the resulting fictional case reference. Issue text, labels, branch names, actor profiles and proposed code are discarded. A new public event produces a canned fictional review, not a claim about the contributor. Reopening only reuses a case when the observed issue author matches the configured publisher **and** canonical publication receipts already bind that exact issue URL to one case. Previous closure, original problem and budget/deadline histories remain intact.

Remote observation polls at most once per 24 hours and persists a longer `X-Poll-Interval` requested by GitHub. It samples the most recent 100 API entries and accepts at most the configured per-run case count (eight by default); duplicate delivery IDs survive restarts. This is deliberately a bounded sample, not a comprehensive repository event archive. High-volume events can leave the API window before a later sample accepts them. The Events API itself is delayed and has a finite history; do not infer continuous monitoring or complete coverage from this view. See the [official Events API limits](https://docs.github.com/en/rest/activity/events?apiVersion=2026-03-10) and [event payload contracts](https://docs.github.com/en/rest/using-the-rest-api/github-event-types?apiVersion=2026-03-10).

## Manual activation after review

These are operator instructions, **not actions performed during implementation**. Complete the open release checklist before treating the system as unattended production automation.

1. Review and merge source normally. Keep source branch protections and real contributor review rules. Create a separate `government-state` branch containing a valid empty `state.json`, generated with `government state initialize --state .artifacts/initial-state.json`. Use an isolated checkout or GitHub's normal branch/file controls; do not replace `main`. Keep an independent backup. The empty initializer does not seed demo cases.
2. Review `repository`, `stateBranch` and `publisherLogin` in `government/government.json`. Fork owners must point these at their own repository. Upstream never writes to forks. Configure `enabled` and `scheduledOperations` only when ready; leave `gitHubWrites` and `websitePublication` false until their separate reviews.
3. The read-only `Government simulation preview` workflow can be dispatched manually. Its isolated artifacts expire after seven days. `GOVERNMENT_PREVIEW_ENABLED=true` enables its daily scheduled preview.
4. `GOVERNMENT_AUTOMATION_ENABLED=true` allows the live workflow to run on the reviewed default branch. Job-scoped `GITHUB_TOKEN` writes only the state branch through Contents API. The token still receives repository-wide contents permission because GitHub's permission scope is not path-specific; branch protection and reviewed code remain essential.
5. Optional event sampling requires configuration `repositoryObservations=true` and `GOVERNMENT_REPOSITORY_OBSERVATIONS=true`. Public fork refresh additionally requires `GOVERNMENT_FORK_REGISTRY_ENABLED=true`. Publishing fictional issues requires both configuration `gitHubWrites=true` and `GOVERNMENT_GITHUB_WRITES=true`; only that job receives issues write permission.
6. Government Pages publication requires configuration `websitePublication=true` and `GOVERNMENT_WEBSITE_PUBLICATION=true`. Enable GitHub Pages using Actions through the normal repository settings. The reusable existing deployment workflow pulls canonical state, builds/tests/validates/exports, preserves the repository base path and `404.html`, then deploys in its separate job. This is an explicit reusable workflow call; it does not rely on a bot commit triggering another workflow.
7. Confirm permissions, first dry run, state receipts, actual build result and rendered pages. Disable the repository automation variable immediately to stop future autonomous jobs; set configuration switches false through normal review for durable shutdown. Agency `enabled=false` suspends its work/publication. Interdepartmental routing has a separate switch. Retained pending work can resume after re-enabling.

Schedules are UTC: preview 06:17, live operation 06:37. DIA's daily, ISO-weekly and monthly keys deduplicate repeated runs in the same period. This is periodic execution, not a continuously running service. GitHub scheduled workflows run from the default branch and may be delayed or dropped; public repositories can have schedules disabled after inactivity. See [scheduled event rules](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows), [workflow triggering](https://docs.github.com/en/actions/how-tos/write-workflows/choose-when-workflows-run/trigger-a-workflow) and [Pages custom workflows](https://docs.github.com/en/pages/getting-started-with-github-pages/using-custom-workflows-with-github-pages).

## Future independently authenticated agency apps

Today there is one workflow identity with visible agency attribution. There are no installed agency Apps or stored private keys. The domain engine receives no credentials and the publisher accepts an injected HTTP client, providing a boundary for later separation.

A future operator can register a GitHub App, install it only on the intended repository, give its installation the minimum contents/issues permissions needed for its specific job, and supply a short-lived installation access token as `GITHUB_TOKEN`. Update `publisherLogin` to the verified App bot identity. Keep the private key in GitHub secrets, never government data or artifacts. Mint the token using the [official installation-token process](https://docs.github.com/en/apps/creating-github-apps/authenticating-with-a-github-app/generating-an-installation-access-token-for-a-github-app), with a scoped repository and permissions; never assume a fixed token length. Credential rotation, separate per-agency Apps and federated remote delivery require additional reviewed implementation. Preserve canonical IDs, idempotency markers and rate limits when splitting services.
