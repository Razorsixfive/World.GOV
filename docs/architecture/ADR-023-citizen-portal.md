# ADR 023. One disposable application per citizen page

Accepted locally on 12 December 2026 for Revision 5.11. [Data authority](ADR-013-revision-5-data-authority.md) · [Service guide](../citizen-portal.md)

## Decision

The autonomous APP-001 plan records signed events, complaints and a service return even when no further requests are admitted. A successful visitor appeal would change that plan. Keep GovernmentCatalog, OperationRegistry, GovernmentEngine, scheduler, projection and state store on their existing paths. Extract the existing iterative cycle check, reciprocal checklist, two-retry policy and sequential fee calculation into Core. InstitutionalOperations still constructs its own findings in the original order.

CitizenSession accepts only a current revision and a permitted action. Each transition appends an immutable receipt. The page checks the session instance as well, so callbacks from before reset cannot act on a replacement. A single referral requests review. Open intake grants an exception. Closed intake requires a refusal, one complaint and one appeal to obtain the exception. FORM-B then satisfies FORM-A and the two forms allow approval. These are local service rules. Neither [judicial previews](ADR-021-legislative-runtime.md) nor [ledger previews](ADR-022-economic-runtime.md) confer authority. No visitor record becomes evidence, funding, a published case or a scheduler input.

## Lifetime and limits

- One synchronous desk per mounted page. No shared mutable session, tab registry, account, background queue, import, worker or session storage. Tabs scale independently with browser resources. The site has no cross-tab cap. Reset replaces the instance. Component disposal or publication replacement drops it. The shell still uses its existing language preference and manifest freshness requests.
- A fixed two-edge checklist, two retries, one extension, one referral, three charges in one payment, one decision, one complaint, one appeal and two form steps. All paths end after 6, 8 or 11 actions. Invalid commands append nothing. Choices never exceed two and the receipt list cannot exceed 11. No graph input from the browser, recursive referrals, clock, random IDs or caller-supplied amounts.
- At most two current plain-text download links. Only approved cases have a certificate. A fixed fiction marker, synthetic reference, controlled strings and formatted values are encoded as UTF-8 and base64. Above 8,192 bytes per document the page displays an error and omits the link. At most 10,924 base64 characters per file plus the fixed media prefix. Repeated saves are browser-managed. No blobs to revoke, upload, script evaluation or external request. The human-readable files have no machine import contract.
- No new dataset, schema, project, package or workflow. The literal route takes precedence over the existing government section parameter. Older locale catalogs fall back to English. Removing the page and link requires no migration. Recovery is a fresh run from the recorded actions.
