# GOV Credits · private operator procedure

The [Community Hub](community-recognition.md) uses a separate publication review. Participation in private accounting never authorizes public display.

[Architecture](architecture/ADR-043-contributor-credits.md) · [Executable synthetic examples](../tests/World.GOV.Tests/ContributorCreditsTests.cs)

**Local rehearsal only.** No production awards, public claims or collection of contributor data are enabled. The examples use disposable keys and invented people. Anyone can submit work without participating. Credits cannot influence review, moderation, government finances, repository permissions or publication.

## Establish evidence before signing

1. Complete [community review](community-submissions.md) under the [editorial policy](editorial-policy.md). Require actual reviewed inclusion in the owning repository and a still-current approval. A merged PR alone is insufficient. Work from the frozen pre-change selection and exact bytes with `DraftCatalog.InspectCreditBasis`. Confirm the independently retained latest journal head. Hold fragments, partial assemblies, the unsupported manual route, edits, failed validations, disputed rights and unresolved findings.
2. A custodian independent of the issuer checks the authenticated GitHub repository and PR records directly. Match repository ID 1451890424, owner ID 71066423, intended base ref and PR number. Verify the merged commit against the inclusion evidence and its reachability on the reviewed ref. Inspect the complete diff and subsequent changes for replacement or revert. Check the reviewed head, dismissals, approvals, UTC records, grants and specialist independence at decision time and again before admission. Do not equate PR opener, committer, email, signature label or issue author with the contributor.
3. Confirm attribution with the actual authenticated account and the reviewed authorship record. Read GitHub's numeric user ID from that account. Require one consenting human author, an independent approving editor and a distinct authorized issuer. Reject bots, conflicting or missing evidence, multiple authors including duplicate claims, and any reviewer with an authorship conflict. Obtain private opt-in covering the retained fields and audit retention first. Respect a refusal. Hold joint work without splitting or assigning everything to the submitter. No handle is retained, so renames preserve attribution and reassigned handles inherit nothing.
4. Search the private register across open, closed and reversed cases, forks and sibling mirrors. Group translations, splits and cosmetic retries of one underlying change under one opaque random 32-byte work ID. Assign it independently of contributor metadata. Escalate ambiguous or coordinated claims to another maintainer. Record the review and issuer decision references privately. No automatic detection of semantic farming is assumed.
5. Freeze a consistent private observation per repository and PR as `VerifiedInclusion`. Supply the full set of verified authors before applying consent. Recheck on every reconciliation. Stop on revocation, expired grants, stale history, a moved base, unknown ownership, missing proof or conflicting records. Never populate the observation by echoing the ledger.

## Version 1 decisions

The local rehearsal tariff awards 100 for source, 500 for incident, 200 for developer and 200 for satire. Only complete additions supported by replay qualify. One award per PR and work group, even across categories. Targets are unique within category. Revision, duplicate key, approval and decision reference cannot be recycled. No raw commits, issues, models, unreviewed content or research awards. New categories and production rates require separate review.

Use a protected .NET 10 operator process referencing Tooling. Start from an independently established empty array and `ContributorCredits.Genesis` only once. Pin an independently verified P-256 public key and issuer account outside the evidence store. The signer keeps its private key offline. Use the typed records in [ContributorCredits.cs](../src/World.GOV.Tooling/ContributorCredits.cs) with default System.Text.Json casing. All digest fields and random identifiers use nonzero lowercase hex, 64 characters except the 40-character inclusion commit. Use positive signed 64-bit GitHub IDs, UTC at offset zero, chronological decisions, a fresh opaque decision reference and a short nonpersonal reason. Never include a token, handle, contact detail, private path or proposal text.

- An `award` has the current head in Previous and null Replaces. Its Admission contains the evidence above.
- A `correct` names the active transaction in Replaces and changes only the beneficiary within Admission. Require fresh independent authorization and corrected evidence. The equal debit and credit post together.
- A `reverse` names the active transaction, retains its Admission and records the reviewed reason, such as a revert, withdrawal or invalid approval. Preserve historical evidence. Reversals are terminal. For a scope or category error reverse and hold for review. No silent reissue.

Sign `CreditDecision.SigningBytes()` with ECDSA P-256 and SHA-256 using fixed-width IEEE P1363 format. Base64 encode the 64-byte signature. The lowercase SHA-256 of those signing bytes identifies the transaction independently of signature randomness. Use one decision per changed PR per batch. A retry of an identical decision is a no-op. A competing successor, duplicate stored row, partial file, invalid signature, broken checkpoint or invalid transition aborts the batch.

```csharp
var candidate = ContributorCredits.Reconcile(historyBytes, protectedHead, issuerId,
    pinnedPublicKey, lookupVerifiedInclusion, signedBatch, cancellationToken);
var nextBytes = JsonSerializer.SerializeToUtf8Bytes(candidate.History.Select(row => row.Evidence));
var check = ContributorCredits.Reconcile(nextBytes, candidate.Head, issuerId,
    pinnedPublicKey, lookupVerifiedInclusion, token: cancellationToken);
```

## Custody and recovery

Keep immutable generations and encrypted backups in a private operator store outside repositories, public artifacts, state, logs and packs. Restrict signing, review and checkpoint control separately. Use one writer, regular single-link files and an independently versioned checkpoint. Verify readback, head and derived balances before atomically advancing the checkpoint conditional on the old head. Only a committed generation counts. On interruption discard unreferenced staging, compare the protected head and replay the last committed generation before retrying. Never accept a shorter history on its own. Suspend on suspected key compromise, restore against the independent checkpoint, review every affected decision and require a separately reviewed key transition. No automated key rotation or production storage adapter is installed.

Bound history reads to 4 MiB before allocation, JSON depth six, 1,024 decisions and at most 1,024 append inputs. Reserve one reversal per active award, allowing at most 512 simultaneous awards and 256,000 outstanding credits. Stop new work before exhaustion. Retain the old stream for a reviewed migration. Use an outer watchdog for I/O and pass cancellation through replay. Keep independent evidence lookup local and bounded. Failures produce no publishable statement.

Minimize the private register. Restrict access to authorized reviewers, purge temporary copies after review, recheck consent and retention at closure, and handle erasure conflicts privately before enrollment. On withdrawal suspend the projection and arrange a reviewed reversal. Preserve only authorized audit evidence. Confirm retention duration, disclosure contact, independent roster, protected refs, key custody and recovery drills before any real enrollment. No private evidence goes to Engineering, the site or public issues.
