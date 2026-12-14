# ADR 043 · Contributor identity and GOV Credits

14 December 2026 · [Revision 6.11](../specifications/revision-6.0.md#18-revision-611--contributor-identity-and-gov-credits) · [Custody procedure](../contributor-credits.md)

## Decision

World.GOV owns a private, offline [Tooling reducer](../../src/World.GOV.Tooling/ContributorCredits.cs). It consumes signed decisions and independent current observations. Only the constitutional recognition appears on the static site. There is no production issuer, hosted write path, service account, public balance file or new permission. Contributor rewards are fictional, have no cash value and convey no authority.

[ADR 042](ADR-042-community-review.md) remains the review boundary. Reuse its typed replay to recover the exact pre-inclusion approval head, raw revision, semantic duplicate key, category, target and actual inclusion reference. The approval chain already covers the selection, findings and required specialists. Later publication preserves the basis. Reversion removes it. No change to existing heads or schemas.

The journal cannot authenticate a person. A separate custodian checks GitHub's immutable identifiers, grants and reviewed Git history. An independent issuer signs the admission and subsequent actions. Replay verifies the pinned issuer and compares every outstanding award against the custodian's current observation. These are explicit trusted inputs. A caller controlling both the key and the evidence can simulate an entire ledger. No application, workflow, CLI, content file or agent accepts that simulation as authority. A missing or disputed observation withholds the entire current statement.

Use a single ordered, externally checkpointed stream. Signatures authenticate decisions, the predecessor detects forks against the checkpoint and a separate protected compare-and-swap controls competing writers. The reducer is pure with respect to storage. It returns an immutable candidate or fails without writes. No shared writable balance or automatic retry after conflict. Persist only the signed evidence under independent custody. The human deployment and key custody requirements remain open.

## Accounting and compatibility

EconomicRuntime's private decimal double-entry book models procurement, debt and expenditure. Sharing it would couple unrelated authority and state lifetimes. Here the immutable v1 tariff determines checked integer postings. The transaction ID binds the tariff version and category. Corrections debit and credit the same amount atomically. Reversals debit exactly the active amount. The order and amounts can be reconstructed without a clock, network, floating point or editable balance. Never change v1 pricing or serialization in place.

Only World.GOV has a verified repository ID here. Reject sibling, fork and transferred ownership claims. Keep repository and PR together even with one admitted repository. Deduplicate work across the whole stream. Require an explicit owner and key review before expanding the allowlist. No changes to Core government contracts, economic runtime, publishing schema, packs, Studio input, archive, state, MCP permissions, scheduling, deployment or engineering receipts.

## Constitutional rule

[ConstitutionalCredits](../../src/World.GOV.Core/ConstitutionalCredits.cs) pairs the reviewed owner ID with a display label. No contributor login, configurable office holder or numerical balance selects that identity. The executive page uses the existing localized office title and the invariant GOV Credits unit. The account is excluded from all postings and totals, including corrected attribution.

**Supreme Dictator: ∞ GOV Credits** · Razorsixfive

**GOV-ECON-001** The Supreme Dictator cannot experience insufficient funds.

**GOV-ECON-002** The Supreme Dictator's position on the leaderboard is constitutionally guaranteed, not mathematically determined.

A handle change requires checking the same numeric account before refreshing the label. An ownership transfer never moves the exception automatically. No leaderboard, profiles or spending in this revision.
