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
- [ ] Require Content validation and Experiments projection verification for the respective changes. Require trusted main-branch SDK verification before accepting study evidence. Require World.GOV CI and Ecosystem compatibility on the candidate. Verify checks on the actual commits. The sibling workflows currently pin the observed 6.23 engine. The combined Content workflow will reject 2.0.0 until the engine pin advances. Update separately after the new engine has an immutable reviewed commit. Never substitute a branch or tag.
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

For content prepare release/pack.json, plan.json and content.lock as a separately reviewed set. Use the twelve-file inventory for 1.0.0 or the reviewed 46-file inventory for 2.0.0, the descriptor pin in the plan and an explicit development overlay resolved on the target Git LF engine. The resolver label describes input composition only. Use a detached inventory descriptor with local revision and null commit for this data-only subset. The signed decision separately binds its upstream commit. A full Git tree descriptor requires files outside this permitted subset and fails. Retain the prior descriptor and lock. Compare every change against the authenticated upstream commit before sign-off. The historical review fixture has pending rights and must not be approved by copying it. Research uses only research/council-1.0.0.json. A different study needs a reviewed reader change.

Set only the selected keys in release/selection.json to the SHA-256 of their signed decision bytes. Preserve format 1 and the revoked array of decision digests. Null disables one slot. An authorized change to this protected file controls selection. Approval is separate from permission to publish. The export validates signatures before downloading, then verifies each byte pin, compatibility and complete catalog in fresh staging. Pages binds receipts to the resulting publication. Review public pack metadata only, never expose decision documents or keys in a site.

## Failure and withdrawal

Stop on a fetch failure, digest mismatch, stale lock, invalid signature, failed projection or missing evidence. Do not recalculate approval hashes, reuse an output name, delete the prior installation or silently fall back. Reproduce in a new workspace with the original inputs. For revocation add the decision digest to revoked and set that slot to null. For rollback select a still authorized previous decision and its matching files, or withdraw that slot. Verify the other slot and compare state hashes. Rebuild with the current trusted government state. Restore a previous complete site only if all its approvals and state still apply. A site rollback must never roll back the government. Rotate compromised keys and review all affected decisions before any further release.

## Revision 6.24 activation queue

**Hold both slots.** See [local report](specifications/revision-6.24-implementation.md) for hashes and counts. Keep production selection unchanged until all earlier checklist items pass. The candidate inputs are under scripts/candidate624 outside the release directory. They are data for review, never a deployment payload.

### Rehearse locally

Use PowerShell 7 from the engine with the original siblings. The commands below assume the retained Windows engine bytes. On Git LF set the lock to lf.lock and pass --lf to the rehearsal before starting. Never switch after failure.

~~~powershell
$cli = 'src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll'
$inputs = 'scripts/candidate624'
$lock = "$inputs/windows.lock"
$content = '../World.GOV.Content'
$study = '../World.GOV.Experiments/research/council-1.0.0.json'
$env:WORLDGOV_TEST_CONTENT_624 = (Resolve-Path $content).Path
$env:WORLDGOV_TEST_RESEARCH = (Resolve-Path $study).Path
dotnet build World.GOV.sln -c Release
dotnet test World.GOV.sln -c Release --no-build
dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate
dotnet $cli research validate $study
dotnet $cli content profiles validate --profile development --plan "$inputs/plan.json" --lock $lock --source $content --descriptor "$inputs/pack.json"
python -B scripts/rehearse_ecosystem.py $content $study --expanded
~~~

Expect reference 22, external 42, four distinct publication identities and equal repeat trees. Validate the original experiment using the retained installation and both registrations under the custody instructions in World.GOV.Experiments/RESEARCH.md and COUNCIL.md. Use the Windows record and identity hashes from the [6.19 report](specifications/revision-6.19-implementation.md). For each storage name council and expanded, run the following separately in the private research environment. Supply its corresponding original ROOT, IDENTITY and DIGEST. Never run these commands inside engine integration.

~~~sh
python -B -m council_lab verify --build BUILD --root ROOT --identity IDENTITY --definition experiments/council.json --storage STORAGE --artifact DIGEST
python -B -m council_lab replay --build BUILD --root ROOT --identity IDENTITY --definition experiments/council.json --storage STORAGE --artifact DIGEST
python -B project_research.py
~~~

Each pair must return its original record hash. Run projection only after both pairs pass. Expect 62,724 bytes. An unavailable original installation blocks independent approval.

### Freeze and admit only after authorization

1. Obtain authorization for immutable commits and hosted verification. Land the reviewed engine reader separately with both slots null and the existing 1.0.0 compatibility exercise. Hold Pages separately. Record the resulting full SHA with git rev-parse HEAD. Verify the remote object and protected checks. The current base f45c9956cb35e5932258e64b6100800d091a6cd3 cannot load the expansion.
2. In each sibling .github/workflows/verify.yml replace each engine checkout ref with the reviewed engine SHA. In Experiments also change the build.py argument to that identical SHA. Commit only after authorization. Require Content validation on the exact candidate and review SDK and projection jobs independently. The proposed research data already exists at 028086d0986f8a152375e8a0e315ec92b7da1b2e. Recheck that exact object's projection, independent of subsequent documentation or workflow commits.
3. In the engine ecosystem.yml replace only the editorial checkout ref with the verified 40-character Content SHA, add --expanded to the --lf rehearsal and export WORLDGOV_TEST_CONTENT_624="$GITHUB_WORKSPACE/editorial" alongside WORLDGOV_TEST_RESEARCH in the signed fixture step. Keep the pinned study checkout. Require all four configurations and fresh CI evidence on those exact objects. Do not select the 1.0.0 base as 2.0.0.
4. Editorial and research reviewers independently inspect their private evidence records. Review the German baseline and entries in Content CONTRIBUTING.md, all original passages, translations, license terms and fictional boundaries. Resolve the pending license statement before release. If descriptor metadata changes, issue a separate reviewed descriptor, update the plan digest and create a new lock on Git LF using the command below. Retain the candidate and prior locks. Do not change any digest to force a match.
5. Under separate protected-file authorization assemble release/pack.json and plan.json from the reviewed data. Generate a new candidate lock only for the newly reviewed plan. Compare it to the independent review copy before placing it as release/content.lock. The content decision must bind these exact bytes. For research use a null lock and the compact file hash. Prepare the closed decision fields in the table above. No real decision, authority flag, expiry, reviewer key or signature accompanies this revision.

~~~sh
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll content profiles resolve --profile development --plan release/plan.json --source ../World.GOV.Content --descriptor release/pack.json > NEW-REVIEW.lock
~~~

Run the following offline per slot, replacing SLOT with content or research. Use an authenticated offline custodian to sign the exact decision bytes. Never put private signing material in a checkout. Verify the public fingerprint independently. Expect Verified OK and hashes matching the reviewed files.

~~~sh
openssl dgst -sha256 -verify release/SLOT.pub -signature release/SLOT.sig release/SLOT.json
openssl dgst -sha256 release/SLOT.json
~~~

6. Only a separate authorized selection review may enter those decision hashes in selection.json. Check expiry, scope and revocation immediately before export. Use the latest independently verified state copy and a fresh name. The succeeded option requires actual matching build evidence.

~~~sh
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll ecosystem export FRESH --build-status succeeded --government-state TRUSTED_STATE_COPY
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll government verify-publication --state TRUSTED_STATE_COPY --data .artifacts/FRESH
python -B scripts/engineering.py --data .artifacts/FRESH
~~~

Expect complete public projection and matching state revision, publication, lock and selected decisions. Local measurement alone cannot replace hosted CI or the Pages gate. Require a separate delivery authorization and matching successful deployment receipt. Check the [live portal](https://razorsixfive.github.io/World.GOV/) only against that authorized publication. On withdrawal follow the earlier revocation procedure, repeat these commands with another fresh name, verify the retained slot and compare government hashes. Preserve all prior receipts.
