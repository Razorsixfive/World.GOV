# Government release and recovery

World.GOV’s canonical branch is initialized. For a release of existing installations, start with the [local rehearsal and recovery steps](#6-existing-installations-and-rollback). Sections 1–4 retain the first-installation procedure. The [Revision 4.12 report](specifications/revision-4.12-implementation.md) records the observed production checkpoint and the local candidate.

The reviewed upstream runtime configuration enables five capabilities. Repository variables, job conditions and command-level checks govern activation. Initialization runs independently of activation, and repository settings, permissions and protections are managed separately.

## 1. Review and merge source

Merge this release through the repository's existing review process. The new manually triggered workflow must be on the default branch (`main`) before GitHub can offer its Run workflow button. Keep the master repository variable absent or `false` until canonical initialization succeeds.

`government/deployment-profile.json` is a reviewed candidate containing enabled capabilities and the same repository, publisher, limits and executive configuration. **It is not loaded by the application.** It cannot activate anything by being present. Its enabled values have now been applied to `government/government.json` as requested. No further configuration copy is needed for this release. For future configuration preparation, use a normal reviewed commit. On Windows the candidate can be prepared with:

```powershell
Copy-Item -LiteralPath government/deployment-profile.json -Destination government/government.json
git diff -- government/government.json
```

Check repository identity and any intervening configuration edits before merging that change. Keep the master repository variable false until the final activation step below. Fork operators must review both configuration files for their own repository; runtime rejects a different `GITHUB_REPOSITORY` and never writes upstream or to another fork.

## 2. Initialize dormant canonical state

Open **Actions → Initialize dormant government state → Run workflow**, select **main**. Leave `confirm_repository` empty for a read-only rehearsal. It builds/tests the solution, initializes a local canonical fixture twice, verifies archive backup/restore, publishes Blazor under `/World.GOV/`, verifies every public dataset against the restored state, and uploads a seven-day review artifact. This artifact is never promoted into canonical state.

To initialize the real branch, run the same workflow with `confirm_repository` exactly **`Razorsixfive/World.GOV`**. The write job uses only job-scoped `contents: write`. It creates a data-only `government-state` branch with a version 2 archive index, immutable checksummed objects, five DIA cases and their initial reports. It then reads the state back. No issue or Pages publication is performed, and no schedule is enabled. Existing valid canonical state is validated without changes; an unrelated, partial, corrupt or demonstration branch causes failure instead of replacement.

Equivalent commands, for an operator already authenticated with GitHub CLI:

```text
gh workflow run government-initialize.yml --ref main
gh workflow run government-initialize.yml --ref main -f confirm_repository=Razorsixfive/World.GOV
```

Initialization is the only ordinary path that can create a missing state branch. Operation/publication commands cannot initialize implicitly. Repeating initialization after an interrupted response is safe. A `403`, protected-reference rejection or organization policy failure is an error for the maintainer; do not disable protections or broaden permissions to get around it.

The existing website stays in place while activation is withheld. Once this release is merged, a normal Pages rebuild detects dormant canonical state and stops rather than publishing an empty government over it. A repository with no canonical branch and disabled configuration can still publish its historical-only website.

## 3. Exact repository variables

Use **Settings → Secrets and variables → Actions → Variables → Repository variables**. These are non-secret booleans, spelled exactly `true` or `false`. No PAT, custom secret or GitHub App is required. Existing repository/organization policy must allow the job permissions declared by the workflows; this implementation does not change that policy.

| Variable | Before approval | Approved full operation | Function |
| --- | --- | --- | --- |
| `GOVERNMENT_AUTOMATION_ENABLED` | absent / `false` | `true`, set last | Master gate for autonomous jobs and canonical website publication |
| `GOVERNMENT_REPOSITORY_OBSERVATIONS` | absent / `false` | `true` | Sample public issue/PR/push/fork metadata, at most daily |
| `GOVERNMENT_FORK_REGISTRY_ENABLED` | absent / `false` | `true` | Refresh public fork registration |
| `GOVERNMENT_GITHUB_WRITES` | absent / `false` | `true` | Publish bounded fictional case issues |
| `GOVERNMENT_WEBSITE_PUBLICATION` | absent / `false` | `true` | Include canonical state in the existing Pages publication |
| `GOVERNMENT_PREVIEW_ENABLED` | absent / `false` | optional | Disposable simulation schedule; unrelated to live operation |

Initialization needs **none** of these variables. Configuration independently gates `enabled`, `scheduledOperations`, `repositoryObservations`, `gitHubWrites` and `websitePublication`. Agency enablement and interdepartmental routing switches still apply. The candidate keeps all existing execution limits and sets active archival retention to 30 days.

## 4. Activate only after explicit approval

Source configuration enablement is approved. After a successful dormant initialization, the maintainer can complete activation:

1. Merge the reviewed production configuration while the master variable remains false.
2. Set the four feature variables to true. Confirm existing Pages settings use GitHub Actions; preserve existing environment protection and branch rules.
3. Set `GOVERNMENT_AUTOMATION_ENABLED=true` last, then manually run **Autonomous fictional government** on **main** (`gh workflow run government.yml --ref main`). This also permits future 06:37 UTC scheduled runs. Schedules can be delayed; they are not a continuously running service.
4. Inspect `operate`, `publish-reports`, and `publish-website` jobs. The website job uses the exact canonical commit emitted by the successful operation/publisher job, builds/tests/exports, verifies the final public datasets, and then deploys through the existing Pages environment. No bot-push trigger is required.
5. Check `/government`, `/government/cases`, `/government/investigations`, `/government/reports`, `/government/activity`, `/government/agencies/DIA`, `/government/transparency` and a `DIA-001` detail link on the existing public website. Initial cases and all approved reports appear on the site immediately after publication; only two case issue batches can be published per 24 hours, so the remaining issue links arrive in later runs.

A successful rehearsal verifies the software and static artifact. Only an approved hosted run can verify actual GitHub token policy, Pages environment approval and the final public URL. No local test is reported as proof of those external conditions.

## 5. Stop, resume and recover

Set `GOVERNMENT_AUTOMATION_ENABLED=false` to stop future autonomous jobs. Cancel an already running workflow through Actions if an immediate stop is required; changing a variable does not cancel a job already in progress. Turn off individual feature variables or reviewed configuration switches as appropriate. A paused canonical website build fails before uploading, preserving the last successful public site. Re-enable deliberately; queued work, receipts and deduplication IDs remain intact.

Use `government remote pull --state .artifacts/canonical.json` to obtain a validated snapshot. Then:

```text
dotnet run --project src/World.GOV.Cli -- government state backup --state .artifacts/canonical.json --output .artifacts/canonical-backup
dotnet run --project src/World.GOV.Cli -- government state restore --archive .artifacts/canonical-backup --state .artifacts/restored.json
```

Restore refuses to overwrite an existing destination. Backups include the index and all referenced objects; copying just `state.json` from a v2 branch is insufficient. A selected old commit can be read with `government remote pull --revision FULL_COMMIT_SHA --state NEW_PATH`. Inspect it and verify its export before any separately reviewed recovery commit. Never force-reset the state branch or delete receipts to retry a run. Canonical legacy v1 state can be migrated with `government remote migrate --allow-write`; demonstration snapshots cannot be promoted by migration.

Archive index replacement is atomic. Interrupted unreferenced objects do not become visible state. Concurrent commits are rejected by a non-forced fast-forward update. A lost acknowledgement is reconciled by reading the branch; the next initializer is a no-op on valid state. Checksums, unknown versions and foreign repository identities fail closed.

## 6. Existing installations and rollback

Use an isolated source copy for the [local release checks](development.md#rehearse-a-pages-release). Record the reviewed source commit, the current canonical SHA and the previous checkpoint SHA. Keep the candidate Pages artifact with its inventory and verification result. Keep the last successful deployment's source commit and run ID as recovery inputs.

The Revision 4.13 rehearsal records the exact pins and fixed-time comparison with the Phase 8 publication. Re-observe the current ref and confirm environment protections and publication settings before an authorized release. [Final verification report](specifications/revision-4.13-implementation.md#canonical-state-and-release-compatibility)

1. **Failed build or verification.** The Pages build verifies the assembled artifact before upload. Leave the last successful site serving while reviewing the failed step. Rehearse the corrected source with the canonical SHA that the intended deployment will use.
2. **Incorrect deployed site.** Determine whether the issue is in the source, artifact, or archive. For a source rollback, rebuild the last known good, archive-compatible source against the current verified canonical pin. Verify the complete public projection and the base path and fallback before a separately approved deployment. A retained artifact can serve as evidence of the previous deployment. Inspect its state revision and receipt coverage before considering redeployment.
3. **Suspect archive checkpoint.** Pause automation and check any running jobs if containment is needed. Retain the current pin and the previous trusted pin. Verify and restore each complete archive to a separate new local path, compare records, UTC keys, references and receipts, and export the previous checkpoint to check whether it is readable. Use the resulting comparison to plan a reviewed forward recovery for canonical state. The earlier projection is a recovery rehearsal and may lack newer public records. Preserve the branch history, receipts and deduplication data.
4. **Resume.** The maintainer confirms the intended source and state SHAs, approves any live action and checks that the successful Pages artifact and public manifest reflect the intended state revision.

References: [manual dispatch](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows#workflow_dispatch), [workflow permissions](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#permissions), [Git reference updates](https://docs.github.com/en/rest/git/refs?apiVersion=2026-03-10), [Git trees](https://docs.github.com/en/rest/git/trees?apiVersion=2026-03-10), [reusable workflows](https://docs.github.com/en/actions/reference/workflows-and-actions/reusing-workflow-configurations).

## Matched release recovery

Retain the complete previous shell, 404 fallback, data, manifest and compressed variants with their checksums. Restore to a new directory and compare every file. Rehearse the reader and deep links there. A site rollback never authorizes replacing newer canonical state. See the [release gates](specifications/revision-6.22-implementation.md).
