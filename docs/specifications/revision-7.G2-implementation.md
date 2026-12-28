# Revision 7.G2 · the permit counter

28 December 2026 · W · [Tracker](revision-7-tracker.md) · [Acceptance](revision-7-acceptance.md) · [Operator guide](../government-operations.md#permit-counter-trials)

**Locally verified.** G2a and G2b passed. X1–X4 passed for the applicable local checks. X5 introduced no ecosystem integration requirement. [Next handoff](revision-7.G3-handoff.md).

Final clean Release build, authored validation and full solution exited 0. No warnings or errors. 2 countries, 22 incidents and 48 registered sources. All 542 application and 17 analyzer tests passed, zero skipped. All 35 script tests passed. The first complete run and its isolated retry are retained below.

## Registration and authority

Started on clean local main trees W 7c56f67 (three ahead), C 1c27df5 and E 1d089f5 (one ahead). Read the [7.0 custody record](revision-7.0-implementation.md#recovery), [G1 exit](revision-7.G1-implementation.md), [design](revision-7-government.md), [incoming handoff](revision-7.G2-handoff.md) and local instructions. C remains the data-only DK/DE overlay at version 2.0.0. E retains its pinned Environment replay and one manifest-listed council study. Neither repository changed. Only local observations.

W adds `service-v1` under [GovernmentCatalog](../../src/World.GOV.Tooling/GovernmentCatalog.cs). It loads the seven offices, the reviewed MSC identity and three ministries. The [closed trials](../../src/World.GOV.Core/ServiceTrials.cs) supply common fictional facts for private decisions and the bilingual examples. [ServiceReview](../../src/World.GOV.Tooling/ServiceReview.cs) registers operations explicitly, validates the agency schema, derives the legal prefixes in isolation with GovernmentEngine and compares each restored prefix, including pending IDs, due times, reports and provenance. The v2 archive sorts processed IDs. Compare these as an ordinal set and retain chronological decisions. A valid shorter prefix cannot replace a longer one through the store. A registration change requires its own store.

The compiled examples have no external decision input. The reviewed input binds the case ID and fixes the finite choices before admission. Each next event is selected from a closed office and operation map. BPA owns checks and receipt matching, DPA can reject retention, MSC may refer one evidenced addition to BPA. No ministry grants funding or deadlines. Policies are fictional citations only. All dates in the ledger are UTC. Each example starts January 1, 2026, has the same one-year deadline, no funding entry and no change to the original budget. The review admits at most one operation per invocation at the next recorded UTC instant. Late calls use the first pending instant. A renewal has a separate ID and can never overtake a blocked test.

BPA checks this fictional counter only. MAS cites accountability (DK:GOV-002) for keeping safeguards. MPTS uses technical debt preservation (DK:GOV-009) to distinguish maintenance from repair. MDT uses engineering quality (DK:GOV-001) for channel checks. These citations confer no additional powers.

No change to the scheduled roster, permit-v1 semantics, state v1, archive v2, simulation discovery, publishing rights, workflow, research or selection. Existing ADRs [005](../architecture/ADR-005-global-fictional-government.md), [025](../architecture/ADR-025-government-observability.md), [026](../architecture/ADR-026-government-press.md), [045](../architecture/ADR-045-simulation-environment.md) and [055](../architecture/ADR-055-ecosystem-release.md) apply. No new persistence or authority boundary requiring an ADR. The reader shows the authored examples from the same calculation, never a private ledger, production report or live dispatch. No additional public dataset or reflection-based browser serializer.

## G2a · trials and CLI receipts

[Regression cases](../../tests/World.GOV.Tests/ServiceReviewTests.cs) · [Reader](../../src/World.GOV.Web/Pages/ServiceExamples.razor). Each row lists one decision and one private narrative per office in order. The final column is the SHA-256 prefix of Windows CLI stdout, byte-identical across two runs per input. No public approvals or issue outbox entries.

| Input | Ordered owners | Evidence and terminal outcome | SHA-256 prefix |
|---|---|---|---|
| simplify | BPA MAS BPA | Three forms and four steps become one form and two steps. Signature retained. | c565cc9e170ecc64 |
| safeguard | BPA MAS BPA | No duplicate. MAS refuses removal. BPA retains signature, three forms and four steps. | 90600fba20812389 |
| confirm | BPA MAS MDT MSC BPA | Two retirements. Three confirmations raise two steps to five, two repeated entries. MSC cites the walkthrough in a one-day proposal. BPA declines without funds. Revision stays one. | 166727b5f755911c |
| backlog | BPA MAS MDT MDT BPA | Same five-step finding with six waiting. Reuse removes three confirmations and both duplicate entries. No proposal. Verified receipt, no visit. | ec6ba9c4d1d45c95 |
| repair | BPA MPTS BPA MPTS | Temporary desk January 2. BPA confirms repair January 3 and cancels the queued January 4 renewal. Desk retired January 4. One maintenance day, zero renewals. | c103e441875120d3 |
| renew | BPA MPTS BPA MPTS MPTS | Failed January 3 test preserves the original January 4 callback. One justified renewal until January 5, then expiry. Two maintenance days. Root fault remains and access closes. | 8ea803253ce55d82 |
| unsafe | BPA MPTS | Refuse bypass of identity checks. No access, maintenance or renewal. | d0a15215a2f7de8c |
| online | BPA MDT BPA | Online January 2, still unsolved. BPA matches receipt January 3. | 1044a2e298bda84f |
| duplicate | BPA MDT | Existing channel. Refuse second portal and keep the desk. No receipt. | a44033bcf1236ae7 |
| retention | BPA MDT DPA MDT | Duplicate field proposed. DPA records refusal on the design document. Suspend upload and preserve one visit. | 93b80e8e48f139ca |

36 decisions, 36 private reports and two verified receipts in ten trials. A receipt here confirms the fictional applicant's result. It carries no publication authority. Unsolved cases with no pending work stop with a documented disposition.

## G2b · roster and disablement

| Registration | Intake control | Pending owner and event tested | Recovery |
|---|---|---|---|
| Original seven | Existing gates | Administrative closure and original UTC triggers | Original inputs and binary, no new IDs |
| permit-v1 | Explicit request | MSC and original BPA/MFA routes | Same request and G1 reader |
| service-v1 MAS · registry · DK:GOV-002 | Pause MAS | MAS forms.remove | Drain confirm, admit online independently |
| service-v1 MPTS · clock · DK:GOV-009 | Pause MPTS | MPTS access.open and access.renew, BPA access.test | Restore repair and renew separately. Keep simplify or online available |
| service-v1 MDT · broadcast · DK:GOV-001 | Pause MDT | MDT channel.launch | Drain online, admit repair independently |

Each pause refuses new trials requiring the office. The roster projection marks its intake disabled and retains the ID. Existing work drains under the recorded registration. A separate hard recipient disablement holds work until restored. Save by revision, unpack each prefix in fresh storage, retry before due, resume late, compare exact events, restore intake and check terminal retry. [ServicePausePreservesWork](../../tests/World.GOV.Tests/ServiceReviewTests.cs) verifies enabled and paused projections using the exporter shell and GovernmentPublicationVerifier. No private case IDs or public decisions. No change to source registrations for rollback. Reopen with matching inputs and resume from the verified pending item.

## Verification ledger

Windows x64, SDK 10.0.404, Python 3.13.4, Node 22.18.0, Edge 159.0.4402.78. Compare the worktree to fresh copies of tracked files plus untracked implementation files, excluding ignored artifacts and Git metadata. 438/438 files under src, tests, scripts, locales, government and schemas matched by bytes in both the final test and Pages copies. No sibling code runs in the export. For the solution use WORLDGOV_TEST_CONTENT_624 with the retained expanded candidate (46/46 file hashes matched scripts/candidate624/pack.json), WORLDGOV_TEST_RESEARCH with the E council preview and WORLDGOV_TEST_RESEARCH_GIT with E's Git root.

~~~text
dotnet build World.GOV.sln -c Release -m:1
dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate
dotnet test World.GOV.sln -c Release --no-build -m:1 --logger "console;verbosity=normal"
python -B -m unittest discover -s scripts
dotnet run --project src/World.GOV.Cli -c Release --no-build -- research inventory ../World.GOV.Experiments
dotnet run --project src/World.GOV.Cli -c Release --no-build -- ecosystem validate ../World.GOV.Content
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll government permit-v1 INPUT --dry-run
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll government service-v1 INPUT --dry-run
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll government service-v1 INPUT --pause OFFICE --dry-run
$env:SOURCE_DATE_EPOCH='1767225600'
./scripts/Test-GovernmentRelease.ps1 -SkipTests
$env:WORLDGOV_BROWSER_CANONICAL_PAGES=1
$env:WORLDGOV_BROWSER_PRESS=1
node scripts/Test-InstitutionalPortal.mjs PUBLISHED_WWWROOT EDGE PRIVATE_SCREENSHOT_DIRECTORY
~~~

The final worktree Release build exited 0 with no warnings or errors. The focused run below passed 35/35, exit 0. The complete solution also exercises partial classes with other method names.

~~~text
dotnet test tests/World.GOV.Tests -c Release --no-build -m:1 --filter "FullyQualifiedName~GovernmentEngineTests.Service|FullyQualifiedName~GovernmentEngineTests.Simulation|FullyQualifiedName~GovernmentPolicyTests|FullyQualifiedName~GovernmentEngineTests.Permit|FullyQualifiedName~GovernmentEngineTests.Publication|FullyQualifiedName~GovernmentEngineTests.DisabledAgency|FullyQualifiedName~EngineeringCountsOnlyResolvedOwnersAndDisclosesNoPrivateMetadata"
~~~

### X1 · direct controls and custody

Both committed sibling checks exited 0. C 1c27df5 inventory 42cf67a2…8abc resolved 2 countries, 83 incidents and 89 sources. E 1d089f5 inventory bcc4db7c…8cc4 contains council 1.0.0 only. No selection, signing or admission.

Before locale changes repeated [7.0 recovery](revision-7.0-implementation.md#recovery) in the original isolated installations. Rehashed receipt 3d4f78c2…ecec. With its LAB_BUILD, mixed LAB_ROOT and LAB_IDENTITY c9136f4c…4b31 the retained helper ran `Environment.replay(4202, 64, artifact["snapshot"]["Actions"])` on 11884cb0…458e. Matched the complete snapshot 418c7ce5…b848 at drain step 12. Separately ran `dotnet tests/bin/Release/net10.0/Control.dll W ddaf03478f327f48070a58171c41403b8e0ba223fc6142ef48d9e8fba546e07c CLOSURE_FILE` using receipt 0cc61431…5adf and f86ba1f1…f287. Exit 0, GOV-EXP-OriginalOverrunDisclosure step 9 and complete snapshot match at 12. Original pins apply only to original bytes. Changed locales are new inputs.

Service Gap envelope 81837c53…9f32, record 434b2246…8119, council records 5648a6cf…2ae4 and d18114a2…6eb4, preview 1472d267…e785 and evidence dbc29e8a…ae8e retain their original SHA-256 values. Hash checks only for those studies. Original exact execution and replay remain [7.0 evidence](revision-7.0-implementation.md). No new E admission, installation or independent reproduction.

All three permit-v1 inputs ran twice with exit 0. All three full stdout hashes matched the [G1 ledger](revision-7.G1-implementation.md#g1b--three-ledgers), 4, 5 and 8 decisions. All ten service pairs and MAS/confirm, MDT/online and MPTS/renew pauses exited 0. Missing dry-run, unknown trial, state argument and BPA pause each exited 1. Largest new response 25,322 bytes. CLI takes no credentials or paths.

### X2 and X3 · recovery and boundaries

ServiceRejectsDriftAndForeignAuthority rejects wrong inputs, unknown or duplicate pauses, changed routes, lost work, invented approval, agency collision and ordinary scenario injection. Prefix comparisons detect a changed date and distinguish otherwise similar inputs. Validate restored v2 partitions and compare the replayed state, receipts and pending items before resuming. Keep the prior valid file on interruption. Reopen after conflict and never replay a stale write into a different registration. Existing schema, store and archive checks still govern duplicate JSON properties, unknown fields, versions, interrupted writes, references, revisions and repository identity.

Two fresh local release rehearsals exited 0. The final synthetic initializer produced revision 1 twice without a byte change. State 91f7c489…4d28 and fresh restore 6061a119…91eb differ only in ordering of five entries each in processedEvents, audit, reports and outbox. Compared every member. Final trimmed Pages government manifest cd0f93c4…e052 and agency projection 92f93a66…444a. Verified all five synthetic cases and reports against the restored state. No production reads or writes.

One private case per store, two pending at most, two to five decisions, no new worker, network, callback, telemetry, browser storage or remote path. Existing queue, cancellation and capacity controls remain in force. No change to E's loopback, quotas or job lifecycle. Retain the [prior boundary evidence and limits](revision-7.0-implementation.md). No claim of ambient network isolation for external build, script and browser checks.

### X4 · reader

Both trimmed Pages rehearsals passed the extended [portal harness](../../scripts/Test-InstitutionalPortal.mjs). Each route below loaded directly under /World.GOV/ in en-US and da-DK. The harness expanded the first example with Enter and checked a visible focus outline, localized emblem name, reduced motion preference, offline expansion of the loaded examples, text outcomes and horizontal fit with all details open. The selected link uses underline and aria-current. Ordered text lists provide every outcome without a chart. No cold offline installation claim.

| Route suffix under government/service-examples | Examples per language | Widths in CSS pixels |
|---|---|---|
| MAS | 4 | 320, 360, 375, 390, 414, 430, 480, 768, 1024, 1280, 1440, 1920, 2560 and landscape 667, 844 |
| MPTS | 3 | Same 15 |
| MDT | 3 | Same 15 |

With only WORLDGOV_BROWSER_CANONICAL_PAGES=1, `node scripts/Test-InstitutionalPortal.mjs PUBLISHED_WWWROOT EDGE` also exited 0 with an empty failure list. Both languages passed 60 route samples at 15 viewport sizes each, plus library, postmortem, museum, visitor and fictional government journeys.

Partial Danish retained the translated MDT heading with English trial title fallback. Press and Gazette keyboard, error, legacy and partial locale checks passed. Inspection of the first Danish 320 px capture exposed a duplicated arrow and overly tall navigation. The revised layout puts the emblem beside the name. Checked the final Danish MPTS capture. No human reader panel, screen reader, physical device, other browser engine or hosted observation.

### X5 · scope

No changed ecosystem integration, selection, accepted payload, or release path. The private roster projection uses existing public types and the ordinary exporter still discovers seven agencies. No four-way re-export, withdrawal, hosted workflow or deployment exercise triggered by this change. Preserve the [Revision 6 obligations](revision-6-tracker.md#inherited-obligations).

## Failures and resolution

* The first sandbox solution build failed with MSB4216 and MSB4027 on ComputeWasmBuildAssets. The external local build started the task host normally. Two temporary hard-link fixtures hit WinError 5 inside the sandbox. The same 35 script tests passed outside it, exit 0.
* The first targeted test command used `dotnet test tests/World.GOV.Tests -c Release --no-restore -m:1` with filter `FullyQualifiedName~GovernmentEngineTests.Service|FullyQualifiedName~Permit|FullyQualifiedName~GovernmentPolicyTests|FullyQualifiedName~GovernmentPublicationTests|FullyQualifiedName~SimulationEnvironmentTests`. The latter two filenames are partial GovernmentEngineTests, so this filter alone did not cover those files. 17 passed and six failed. Three failures involved the required nonempty publicBody field for a private document. Added neutral text and retained both approval gates. Three verifier fixtures lacked the enclosing portal manifest. Used the normal exporter to supply the shell before comparing private roster projections.
* The first complete application run passed 540 of 541. Windows denied a temporary directory move in EngineeringCountsOnlyResolvedOwnersAndDisclosesNoPrivateMetadata. All 17 analyzer checks passed. The same test passed alone with `dotnet test tests/World.GOV.Tests -c Release --no-build -m:1 --filter FullyQualifiedName~EngineeringCountsOnlyResolvedOwnersAndDisclosesNoPrivateMetadata`. The underlying filesystem cause was not established. Repeated the full suite in fresh storage, including the additional repair ordering test. No production code change to the preview path and no relaxation of the assertion.
* The first browser run passed the assertions but exposed the mobile layout issue described above. Rebuilt and retested the improved layout from a new copy. The optional wasm-tools workload was unavailable. The published app used assembly trimming.
