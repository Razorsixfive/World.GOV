# Ecosystem activation and rollback

[ADR 055](architecture/ADR-055-ecosystem-release.md) · [Local matrix](development.md#ecosystem-rehearsal) · [Government recovery](government-release.md)

The engine selection in release/selection.json starts with both slots null. No reviewer key, signed decision or activation is supplied. The following steps are for an authorized maintainer. A private rehearsal cannot be deployed.

## Local verification

From the engine checkout with .NET 10 and reviewed dependencies run the following. Choose a new output name every time.

~~~sh
dotnet build World.GOV.sln -c Release
dotnet test World.GOV.sln -c Release --no-build
dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate
dotnet run --project src/World.GOV.Cli -c Release --no-build -- translations status
dotnet run --project src/World.GOV.Cli -c Release --no-build -- ecosystem export rehearsal623
python -B scripts/engineering.py --data .artifacts/rehearsal623
~~~

The export command requires no Python, network or siblings when both slots are null. The last, optional command measures the local checkout. Ordinary export remains independent of release configuration. Use the existing four-way rehearsal for private development combinations. With a fixed SOURCE_DATE_EPOCH, pin the checkout bytes, engine, state, build inputs, repository metadata and decisions for deterministic comparisons. Compare data before adding time-dependent Engineering receipts. A decision may expire between runs.

## Operator checklist

- [ ] Confirm owners and release reviewers for all three repositories. Establish a private security channel and incident response process. Confirm license, source rights, contributor consent and disclosure scope. Keep unreviewed submissions, identities, private journals, training records and signing material out of Git and public artifacts.
- [ ] Require protected main branches, independent review, required status checks, stale approval dismissal, restricted bypass and protected workflow changes. Require owner review of release inputs, signing keys, validator, lock projection, actions and Pages configuration. Disallow force pushes. Independently confirm the authorized government writer can fast-forward its state branch before changing protections.
- [ ] Enable Actions only with reviewed immutable action hashes, read-only default tokens, no persisted checkout credentials and disposable GitHub-hosted runners. Confirm the named repositories and pinned objects are publicly readable. No new PAT, deploy key, repository secret, database, service or package publishing permission is needed. A private sibling requires a new access review. Do not send credentials to raw downloads.
- [ ] Require Content validation and Experiments projection verification for the respective changes. Require trusted main-branch SDK verification before accepting study evidence. Require World.GOV CI and Ecosystem compatibility on the candidate. Verify checks on the actual commits. The sibling workflows currently pin the observed 6.22 engine. Update separately after the new engine has an immutable reviewed commit. Never substitute a branch or tag.
- [ ] Confirm GitHub Pages uses Actions. Restrict the github-pages environment to main, require independent approval, prevent self-review and review automatic triggers before merging. Existing pushes to main, manual runs and authorized reusable government calls can build a candidate. Hold deployment until checks and production authorization match that exact revision. Build uses contents read and Pages read. Only deployment receives Pages write and OIDC id-token write. Review built-in GITHUB_TOKEN availability and the existing Linux hosted runner sandbox requirements.
- [ ] No new integration variables. Independently recheck GOVERNMENT_AUTOMATION_ENABLED, GOVERNMENT_WEBSITE_PUBLICATION, GOVERNMENT_PREVIEW_ENABLED, GOVERNMENT_FORK_REGISTRY_ENABLED, GOVERNMENT_REPOSITORY_OBSERVATIONS and GOVERNMENT_GITHUB_WRITES. Preserve current settings unless separately authorized. Initialization and operation use dedicated contents writes and approved reporting uses issue writes. Do not grant these to integration. Never replace unavailable canonical state with a blank export.
- [ ] Verify rights, provenance, immutable source commit, replay or editorial evidence and independent signature offline for each chosen slot. Prepare the protected files below. Require a second maintainer to review the engine change and confirm the current revocation list. Keep the last accepted site, shell, reader, locks, evidence and receipts together.
- [ ] Rehearse the locked selection, deselection and recovery against fresh directories. Check output manifests, Studio, CLI, public API, Laboratory, bilingual deep links, partial fallback, mobile, keyboard, accessibility and failure paths. Recheck the final Engineering verification and complete public government projection. Capture the deployment action receipt separately after authorized delivery. Verify live base path, reloads, publication ID, cache refresh and state revision. An uploaded candidate alone proves no delivery.

## Selection files in the trusted engine

The fixed slot names are content and research. For each enabled slot use release/SLOT.json, SLOT.pub and SLOT.sig. Use exact UTF-8 bytes and pin Git line endings. Protect the P-256 public key PEM independently of each decision. Keep private keys offline and outside every checkout. Sign the exact decision bytes with ECDSA SHA-256, using a binary DER signature. Verify the key fingerprint and signature independently. Store only a SHA-256 reference to the private review file in evidenceSha256. That file must identify reviewers, scope, original source, review date, execution or historical evidence, rights, disclosure exclusions, expiry and withdrawal contact.

The closed JSON decision requires all fields in this table. Digests are lowercase hex. A missing, revoked, expired, malformed or incompatible selection fails the build.

| Field | Content | Research |
|---|---|---|
| repository | Razorsixfive/World.GOV.Content | Razorsixfive/World.GOV.Experiments |
| revision | Exact 40-character Git commit | Exact 40-character Git commit |
| version | Descriptor semantic version matching VERSION | council-1.0.0 |
| contract | editorial-v1 | research-v1 |
| sha256 | EditorialSelection inventory digest | Exact compact projection SHA-256 permitted by ResearchPack |
| lockSha256 | SHA-256 of exact content.lock bytes | null |
| evidenceSha256 | Private editorial decision digest | Private replay and study review digest |
| expires | Future ISO 8601 UTC timestamp | Future ISO 8601 UTC timestamp |
| rightsCleared, publicDisclosure | Both true after review | Both true after review |
| replayVerified | false | true after independent replay |

For content prepare release/pack.json, plan.json and content.lock as a separately reviewed set. Use the twelve-file data inventory, descriptor pin in the plan and an explicit development overlay resolved on the target Git LF engine. The resolver label describes input composition only. Use a detached inventory descriptor with local revision and null commit for this data-only subset. The signed decision separately binds its upstream commit. A full Git tree descriptor requires files outside this permitted subset and fails. Retain the prior descriptor and lock. Compare every change against the authenticated upstream commit before sign-off. The historical review fixture has pending rights and must not be approved by copying it. Research uses only research/council-1.0.0.json. A different study needs a reviewed reader change.

Set only the selected keys in release/selection.json to the SHA-256 of their signed decision bytes. Preserve format 1 and the revoked array of decision digests. Null disables one slot. An authorized change to this protected file controls selection. Approval is separate from permission to publish. The export validates signatures before downloading, then verifies each byte pin, compatibility and complete catalog in fresh staging. Pages binds receipts to the resulting publication. Review public pack metadata only, never expose decision documents or keys in a site.

## Failure and withdrawal

Stop on a fetch failure, digest mismatch, stale lock, invalid signature, failed projection or missing evidence. Do not recalculate approval hashes, reuse an output name, delete the prior installation or silently fall back. Reproduce in a new workspace with the original inputs. For revocation add the decision digest to revoked and set that slot to null. For rollback select a still authorized previous decision and its matching files, or withdraw that slot. Verify the other slot and compare state hashes. Rebuild with the current trusted government state. Restore a previous complete site only if all its approvals and state still apply. A site rollback must never roll back the government. Rotate compromised keys and review all affected decisions before any further release.
