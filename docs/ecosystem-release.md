# Trusted publication and recovery

[ADR 057](architecture/ADR-057-trusted-editorial.md) · [Government recovery](government-release.md) · [Engineering](engineering/README.md)

## Publish or withdraw research

The Laboratory offers a separate built-in synthetic Dispatch reference only for the validated council entry in research-index-v1. No source entry can supply plan fields or a destination. To withdraw eligibility, omit council from the next reviewed selection or deselect research and rebuild with the same editorial selection. Confirm the download is absent and check the government projection and retained slot. Restore a matched source inventory and shell together and repeat the checks. Previously downloaded files remain local. See [the example](development.md#synthetic-laboratory-example).

[ADR 058](architecture/ADR-058-research.md) defines the manifest and the recorded evidence required for each study. Check committed Experiments HEAD with the trusted engine using `dotnet run --project src/World.GOV.Cli -c Release --no-build -- research inventory ../World.GOV.Experiments`. This ignores uncommitted changes. Inspect the selected studies and verify the rights, attribution, public disclosure, method, retained failures and replay record before merging to Experiments main. Only that branch authorizes automatic research updates. The six-hour Pages poll checks both repositories independently.

To withdraw one study remove its manifest entry. An empty packs array withdraws all studies. For emergency isolation set `trustedResearch` to null in [selection](../release/selection.json). For recovery set its pin to a full lowercase commit from Experiments main history with a compatible manifest or the documented migration commit. Restore `{"repository":"Razorsixfive/World.GOV.Experiments","branch":"main","pin":null}` to resume polling. Leave the legacy research slot null and the Content selection untouched. Use a fresh build with current canonical state for every change. Confirm the selected and observed commits, inventory and manifest SHA-256 values in Engineering. A bad selection fails the entire candidate before upload. Correct the source or pin a good commit to resume updates.

## Publish an editorial update

1. Research the claim and document the supporting passage, source title, uncertainty, authorship, attribution and reuse terms. Keep fictional interpretations separate. Withhold material with unresolved permission problems.
2. Follow [Content contributions](https://github.com/Razorsixfive/World.GOV.Content/blob/main/CONTRIBUTING.md). The maintainer checks the diff and languages. Run the [local validator](development.md#current-editorial-integration) on the proposed Git snapshot. CI repeats validation on pushes and pull requests with read-only permissions.
3. A maintainer push or merge to Razorsixfive/World.GOV.Content main expresses publication intent. Pages checks every six hours at minute 17 UTC. Engine main pushes, government publications and **Actions → Deploy GitHub Pages → Run workflow → main** build immediately. A poll skips a matching public manifest. The engine repeats authoritative validation even if Content CI has not finished.
4. Inspect the [Pages run](https://github.com/Razorsixfive/World.GOV/actions/workflows/deploy-pages.yml). The export logs the exact selection. The summary binds the inventory and lock to the publication ID and separately records the deploy action outcome. Compare the successful run with the [public manifest](https://razorsixfive.github.io/World.GOV/data/manifest.json) and Engineering. A local export cannot confirm delivery.

Use Pages with GitHub Actions and the github-pages environment restricted to main. Routine deployment needs no required reviewers or wait timer. Only the deployment job gets Pages write and OIDC. Content requires public Git read access and no cross-repository secrets. The existing government workflow alone handles canonical writes. No change to government automation settings is needed.

## Failure and withdrawal

Failed discovery, validation, state checks or verification stop before upload. The last deployed site remains available. Check the first failing step and commit in Actions. Correct the data on Content main and let the next poll retry, or use the manual refresh. A rejected commit cannot report itself through the unchanged public site.

For recovery change only `trustedEditorial` in the engine's [selection](../release/selection.json). Keep content and research null and preserve revoked entries. Use the same verified deployment path with current government state.

| Intent | Configuration |
| --- | --- |
| Pin a compatible prior selection | Set trustedEditorial.pin to its full lowercase 40-character commit from main history. |
| Withdraw external content | Set trustedEditorial to null. The bundled engine catalog remains available. |
| Resume automatic discovery | Restore `{"repository":"Razorsixfive/World.GOV.Content","branch":"main","pin":null}`. |

The resolver revalidates every restored input. Never deploy an old site over newer canonical state. Correct rights issues by withdrawing or reverting the affected material. Historical signed decisions retain their original expiry, signature and revocation rules.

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

With automatic discovery the export reads public Git. Ordinary bundled validation stays offline. A local export without a state path has no canonical records. Use a fresh name and fixed SOURCE_DATE_EPOCH for repeat comparisons before Engineering receipts.

## Content-only queue

Historical preparation from 19 December 2026. The following source observations remain useful. The previous approval queue is retired.

The rehearsal used Content `3c9a496cece8ff19385bf8d673c664ca80c33c00`, version 2.0.0, editorial-v1, with the [existing inventory and hashes](specifications/revision-6.24-implementation.md#content-review-dossier). The hosted engine matrix consumes this object. The old council checkout is retained for compatibility tests. Current production discovery runs separately. The [evidence index](https://github.com/Razorsixfive/World.GOV.Content/blob/20beaf1b9805bbd15d158b3b17ba4f610a9cc92d/CONTRIBUTING.md) is a review aid outside the selected inventory.

| Scope | Passage and review focus |
|---|---|
| SRC-DK-100 | [Folkeafstemninger](https://www.ft.dk/-/media/sites/ft/pdf/folkestyret/valg-og-afstemninger/folkeafstemninger.pdf), dated rows. Check 1939 against all eligible voters (44.5%), 1969 rejection against 1978 adoption (174,616 more yes votes), 1986 advisory status, 1992 defeat (46,847 more no votes), 1993 supplemented proposal, 2009 birth order, 2014 court and separate 2015 justice and 2022 defence decisions. |
| SRC-DE-101 | [Die freie Volkskammer 1990](https://www.bundestag.de/parlament/geschichte/75jahre/ddr/freie-volkskammer-934446), opening paragraphs. Distinguish the March election from the April sitting and presidency. |
| SRC-DE-100 | [Der Weg zur Deutschen Einheit](https://webarchiv.bundestag.de/archive/2015/1223/blob/388614/8b191cc25d95b20295ff3055bc69ebbd/dossier_deutsche_einheit-data.pdf), printed chronology pp. 88–90. Compare May signature with July commencement, 22 July legislation with August accession vote, 31 August signature with 20 September votes (442 and 299), 4 October attendance with December turnout and separate thresholds. Review “both chambers” in DE-1990-009 for clarity about two separate parliaments. |
| Inherited DE records | Review the five incidents, periods, two standards and postmortem against SRC-DE-001 through 010. The cited occupation pages support the invasion and occupation. The operation name was absent from the passages checked. [Danmarkshistorien](https://danmarkshistorien.lex.dk/Bes%C3%A6ttelsen_den_9._april_1940) corroborates it outside the inventory. Resolve coverage of DE-1940-001 and the sovereignty interpretation. Check the [museum heading](https://en.natmus.dk/historical-knowledge/denmark/german-occupation-1940-1945/) against SRC-DE-002 and preserve both country IDs. Direct reading of [Article 9](https://www.gesetze-im-internet.de/einigvtr/art_9.html) failed in the review reader. The [official consolidated treaty](https://www.gesetze-im-internet.de/einigvtr/BJNR208890990.html), Article 9 paragraphs 1–3, supports conditional continuation. Recheck the direct link and conditions for DE-1990-001 and DE-HIST-1990-UNITY. Recheck promulgation and entry into force, the travel announcement embargo and barrier opening, and airport postponement versus staged opening. Preserve DE-1989-001 English fallback. |

Review the twenty SAT memos and GOV-DK/DE-101 through 105 as fictional procedures, the twenty Related links as comparisons without causality and DK-PM-MAASTRICHT and DE-PM-DMARK as limited comparisons. Keep interpretive lessons and missing evidence visible. Do not infer motives or economic benefit. Keep pending relationships excluded.

The maintainer must resolve AI-assisted text and translation attribution, authorship, contributor consent, notice retention, third-party terms per source, privacy and public disclosure for every included file. Retain the World.GOV MIT notice for covered original work. Check [Folketinget usage guidance](https://www.ft.dk/da/aktuelt/presse-og-kommunikation) and [Bundestag terms](https://www.bundestag.de/services/impressum/impressum-196472) for each work. Do not assume parliamentary document permissions cover explanatory web pages or archived dossiers. Exclude source reproductions, images and private review material.

<details>
<summary>Historical signed operator procedure and research controls</summary>

The editorial instructions below apply only to legacy signed inputs. ADR 057 supersedes the former editorial and deployment approval requirements. ADR 058 governs automatic research discovery. Signed research decisions below remain valid only under the legacy policy.

### Preparing the state copy

Use the existing authenticated read-only operator environment on a trusted engine, separate from the signing station. Supply a fresh private STATE path, check the canonical branch SHA independently and pin it for the entire comparison. Do not pass credentials to sibling downloads. Before delivery check for a newer state and rebuild if it has advanced.

~~~sh
set -euo pipefail
cli=src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll
git ls-remote https://github.com/Razorsixfive/World.GOV.git refs/heads/government-state
dotnet "$cli" government remote pull --revision "${VERIFIED_STATE_SHA:?}" --state "${STATE:?}"
openssl dgst -sha256 "$STATE"
~~~

### Offline content operator

Run the first block in Bash at the verified Git LF engine root after building Release. Supply EDITORIAL as the isolated VERSION and countries tree from the approved commit, REVIEW as a fresh private directory outside Git containing only the newly reviewed pack.json and plan.json, and STATE as the latest independently verified local state copy. Check the descriptor digest against the plan before resolution. Compare all three hashes with a second operator's results. Never overwrite an earlier lock.

~~~sh
set -euo pipefail
set -C
cli=src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll
opts=(--profile development --plan "${REVIEW:?}/plan.json" --source "${EDITORIAL:?}" --descriptor "$REVIEW/pack.json")
dotnet "$cli" content profiles resolve "${opts[@]}" > "$REVIEW/content.lock"
openssl dgst -sha256 "$REVIEW/pack.json" "$REVIEW/plan.json" "$REVIEW/content.lock"
opts+=(--lock "$REVIEW/content.lock")
dotnet "$cli" content profiles validate "${opts[@]}"
dotnet "$cli" content profiles export "${opts[@]}" --government-state "${STATE:?}" --engineering v1 --output ".artifacts/${FRESH:?}"
dotnet "$cli" government verify-publication --state "$STATE" --data ".artifacts/$FRESH"
~~~

On the offline signing station use a fresh directory outside Git. Supply EVIDENCE as the sealed private record and AUTHORIZED_KEY as the custodian's existing offline P-256 key path. Compare the public key's DER SHA-256 with the independently authorized fingerprint. Stop on any mismatch. After approvals, prepare content.json with exactly the fields in [Selection files](#selection-files-in-the-trusted-engine). Verify the inventory against the proposed commit, the lock and evidence hashes against the files, the approved UTC expiry and the decision's scope. Sign only after that comparison and explicit signing authority.

~~~sh
set -euo pipefail
set -C
openssl dgst -sha256 "${EVIDENCE:?}" "${REVIEW:?}/content.lock"
openssl pkey -in "${AUTHORIZED_KEY:?}" -pubout > content.pub
openssl pkey -pubin -in content.pub -text -noout
openssl pkey -pubin -in content.pub -outform DER | openssl dgst -sha256
~~~

~~~sh
openssl dgst -sha256 -sign "$AUTHORIZED_KEY" content.json > content.sig
openssl dgst -sha256 -verify content.pub -signature content.sig content.json
openssl dgst -sha256 content.json
~~~

Have the independent verifier repeat fingerprint and signature verification on the transferred bytes. Only the last digest is eligible for the content slot. Keep evidence and key material private. Use the existing release attributes for LF text and binary signatures. After authorized assembly run the [export and withdrawal checks](#freeze-and-admit-only-after-authorization) against the exact protected files. Pending rights, an unsigned profile and ephemeral test keys cannot authorize that export.

## Operator checklist

- [ ] Confirm owners and release reviewers for all three repositories. Establish a private security channel and incident response process. Confirm license, source rights, contributor consent and disclosure scope. Keep unreviewed submissions, identities, private journals, training records and signing material out of Git and public artifacts.
- [ ] Require protected main branches, independent review, required status checks, stale approval dismissal, restricted bypass and protected workflow changes. Require owner review of release inputs, signing keys, validator, lock projection, actions and Pages configuration. Disallow force pushes. Independently confirm the authorized government writer can fast-forward its state branch before changing protections.
- [ ] Enable Actions only with reviewed immutable action hashes, read-only default tokens, no persisted checkout credentials and disposable GitHub-hosted runners. Confirm the named repositories and pinned objects are publicly readable. No new PAT, deploy key, repository secret, database, service or package publishing permission is needed. A private sibling requires a new access review. Do not send credentials to raw downloads.
- [ ] Require Content validation and Experiments projection verification for the respective changes. Require trusted main-branch SDK verification before accepting study evidence. Require World.GOV CI and Ecosystem compatibility on the candidate. Verify checks on the actual commits. Check the [6.24 integration pins](specifications/revision-6.24-implementation.md#workflow-verification) against the actual hosted checkouts. Both Experiments jobs and the SDK build argument must agree with the Content engine pin. Never substitute a branch or tag.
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

## Signed withdrawal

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

1. Verify the 6.24 reader at 580a9af603e27126b0be1404643a2b6e8e70ac50 and its protected checks. Keep both slots null and hold Pages separately. The prior f45c9956cb35e5932258e64b6100800d091a6cd3 reader supports the historical German overlay only.
2. Review the sibling workflow changes independently. Require authorization before commits and hosted runs. Check Content validation and Experiments projection and main-only SDK results separately. Preserve the study at 028086d0986f8a152375e8a0e315ec92b7da1b2e.
3. Require fresh engine CI evidence on Content 3c9a496cece8ff19385bf8d673c664ca80c33c00 and the pinned study. Check all four configurations with --lf --expanded and both fixture variables above. For recovery use 0afc8ec14d5bb986e897b873a3519a2cbf30cdab with --lf alone and unset WORLDGOV_TEST_CONTENT_624.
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

</details>
