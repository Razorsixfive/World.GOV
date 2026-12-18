# ADR 036 · Separate Content validation from release authority

> See [ADR 055](ADR-055-ecosystem-release.md) for the 6.23 hosted repository model. The previous rehearsal pins remain historical evidence. Production slots remain empty.

14 December 2026 · Local decision for [Revision 6.6](../specifications/revision-6.0.md#13-revision-66--cross-repository-cicd-and-release-governance) · [Runbook](../development.md#cross-repository-rehearsal) · [Evidence](../specifications/revision-6.6-implementation.md)

## Two jobs and a separate decision

Content owns the independent version, inventory, source and rights records and proposed editorial changes. A trusted operator selects a fixed validator and a single active [proposal](../../scripts/rehearsal/proposal.json) outside submitted files. The [runner](../../scripts/rehearse_content.py) accepts a private data snapshot. Its validate job consumes no archive. It checks the complete repository including guidance, then invokes the pinned engine's existing development profile validation. The digest admits exactly one data set. For new submissions, review the inventory and prepare a separate tentative engine proposal before running the validator. A mismatch stops before build. Never run Git, install dependencies, import scripts or read workflow instructions from the submission. Do not fetch paths, refs, tools or secrets from it.

The engine owns schemas, commands, resolver, locks and eligibility. Use [ADR 034](ADR-034-content-profiles.md) for ownership, dependency bounds, translation slots, source references and duplicate checks and [ADR 035](ADR-035-content-migration.md) for backup and restoration. Record and Content versions remain independent of descriptor format. Keep the Git acquisition record separate from the local descriptor's provenance. Hash the raw checkout even when Git identities agree. The runner checks operator-supplied revision attestations against the frozen proposal. It cannot authenticate a Git origin or a reviewer. Protect acquisition records and the active digest separately. Withdrawal means removing the digest from the trusted job inputs, stopping running jobs and quarantining their results. Never allow the caller of an untrusted event to choose this value.

The engine candidate job compares the locked production fallback, original development override, restored backup and explicitly proposed migration against independently retained complete publication digests. A different publication requires a new review of every changed path, API and disclosure before recording a new baseline. Compare the raw plan, descriptor, inventory, dependency closure, optional omissions, claims, passages, attribution, language slots, license, provenance and release flag. Preserve the prior bundle. CI cannot settle historical questions or grant distribution rights.

Only a separate release owner decision can select a reviewed, eligible engine and artifact. The current override is ineligible. Continue using engine references and the [production procedure](../government-release.md). Confirm current archive, predecessor, checksums, identity, routes, disclosures, receipts and pending events again immediately before any authorized release. A stale base or revoked dependency cancels the proposal. Leave the last working site intact on failure. Rebuild the previous pair offline and compare the retained shell and data. For an actual recovery preserve newer events and roll forward under operator approval. Never reset state, resend reports, replay live schedules or silently promote a preview.

## Hosted design remains inactive

Keep these jobs outside active workflows. Before adoption resolve [H1–H13 and P1–P6](../specifications/revision-6-tracker.md#inherited-obligations). A future read-only check may run on a bounded Content PR snapshot in a disposable job using separately protected workflow code, public immutable downloads and no secrets, persisted checkout credentials, write scope, environments, shared writable caches or OIDC. Pin every external action and verify transitive uses. No privileged PR context, issue-triggered computation, artifact execution, automatic pin updates or deployment triggers. Treat results as untrusted. Rebuild in a clean trusted context after human review. Keep deployment and serialized government writes under their existing independent event, actor, ref and environment gates.

For private inputs only, the repository owner would approve a separate read-only installation for the one source repository. Limit issuance to the protected engine validation job at an approved ref and event with an immutable target. Use one job token lasting at most one hour, rotate issuer keys with the security owner before expiry and on personnel change, revoke installation and tokens on withdrawal or exposure and discard affected outputs. Fail closed on expiry, access failure or missing pins. No shared key, repository-token write assumption or cross-repository write grant. No credentials created here.

Experiments may later offer a bounded, versioned static result with origin, inputs, reproducibility record, license, safety and editorial review, schema and digest. Require a separate engine admission decision. Reject active content, model files and untrusted code. Keep results labelled as research outside evidence and fictional state. Absence must leave the portal build and ordinary CI unchanged.

## Resource envelope

Use quiescent private local trees with trusted plain parent directories, local package cache and SDK. Reject links, reparse points, special files, hard links and oversized inputs before materialization. Hash sorted UTF-8 paths as lowercase SHA-256, two spaces, relative slash path and LF. Keep raw line endings. Count directories and files together, depth at most 16. The tree identity covers regular files. Empty directories are never materialized.

| Input per job | Entries | Bytes |
|---|---:|---:|
| Engine including documentation | 1,024 | 32 MiB |
| Content including guidance | 32 | 2 MiB |
| Backup comparison per copy | 40 | 3 MiB |
| Each of four archive copies | 512 | 8 MiB |
| Each of at most 16 data trees | 1,024 | 8 MiB |

Limit restored state to 4 MiB each, proposal to 16 KiB, locks to 64 KiB each. Preserve all tighter engine limits. One CLI process at a time per job, 180 seconds per invocation. Only a Windows profile staging access denial with absent destination may retry twice after two seconds, each with a fresh engine stage. Require a disposable worker with a 30-minute outer deadline, two CPUs, 4 GiB RAM and 2 GiB scratch quota before hosted use. Those outer limits are proposed, not measured host enforcement. No GPU, AI, persistent build cache or additional browser storage. Stop the job tree on cancellation, discard partial output, retain protected evidence and one known-good rollback set outside scratch, then reclaim only the isolated workspace and logged temporary stores. Never use a partial report or reuse a failed directory.
