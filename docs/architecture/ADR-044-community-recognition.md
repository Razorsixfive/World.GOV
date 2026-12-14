# ADR 044 · Community recognition on the static portal

15 December 2026 · Accepted for local rehearsal under [Revision 6.12](../specifications/revision-6.0.md#19-revision-612--community-profiles-achievements-and-rewards). [Operator procedure](../community-recognition.md) · [Private accounting](ADR-043-contributor-credits.md)

## Authority and scope

A contributor can decline recognition without affecting submission, inclusion or review. Keep [human review](../community-submissions.md), private credit authorization and opt-in disclosure as three separate decisions. The last requires a fresh alias reservation and a reviewed, exact disclosure. The maintainer and privacy owner must resolve G1 and G2 before any real participation. Site builds have no issuer keys, journals, identity lookups or enrollment endpoint.

[CommunityRecognition.Project](../../src/World.GOV.Tooling/CommunityRecognition.cs) invokes the existing signed reducer against the retained head and current inclusion evidence. It takes the final transition per repository and PR, excludes reversals and counts corrected work once for its current author. It cross-checks the v1 tariff and work count against the reducer. A disputed surviving award stops reconciliation. An absent, declined or moderated disclosure excludes the profile. A conflicting reservation, duplicate alias, stale approval or inconsistent calculation stops projection. No implicit consent from past participation.

## Recognition rules

The lifetime figure is the sum of still-valid awards. Private gross receipts include all positive postings. Reversed or reassigned amounts are the magnitude of the negative postings. Their difference is the recognized total. Only that total is shown, so a correction cannot earn extra recognition and the profile does not disclose disputed work. No spendable balance exists. A category medal needs at least one surviving award. Five across categories confer a title. These are computed honors with no second issuance stream. Rebuilding cannot mint anything.

| Approved category | Credits per addition | Medal |
|---|---:|---|
| Source | 100 | Source scout |
| Incident | 500 | History keeper |
| Developer | 200 | Code clerk |
| Satire | 200 | Official satirist |

Rank equals one plus the count of strictly higher visible totals. Sort equal totals by ordinal alias and keep the same rank across page breaks. Display the reviewed [constitutional identity](../../src/World.GOV.Core/ConstitutionalCredits.cs) above every page, even on failure. GOV-ECON-001 guarantees sufficient funds. GOV-ECON-002 guarantees this position independently of arithmetic. It occupies no profile, rank, threshold slot or posting.

We considered purchasable decorations and certificates. They would require a separately authorized debit, retry, refund and recovery design. Earned medals and titles provide recognition within the existing journal. No marketplace, exchange, payments, transfers, gambling, permissions or influence over editorial or government outcomes.

## Publication boundary

[CommunityBoard v1](../../src/World.GOV.Core/CommunityBoard.cs) is a closed canonical JSON contract. Publication binds the exact manifest identity. ReviewedUtc binds one UTC review. Profiles carry only Alias and four counts. Reject unknown, duplicate, noncanonical, incorrectly ordered, expired, future or oversized data. Complexity is bounded by the existing 4 MiB and 1,024 decisions, 512 active contributions, up to 512 profiles and ten rendered profiles per page. The optional site request reads at most 65,537 bytes with a ten-second deadline. There is no browser persistence. Recheck expiry on render and every 30 seconds while open, subject to client clock and tab suspension.

The independent site build pins the approved bytes. A checksum alone cannot authenticate a reviewer. Protect the build, digest and staging separately. The optional file sits outside the historical export and Engineering receipts. Default builds request nothing. Old clients ignore it. Old manifests without an identity, missing files and rejected projections keep the contribution links, office and empty board. The distinct /government/community simulation route is unchanged. No change to content loaders, editorial schemas, snapshots, state, MCP, pack or sibling access, workflow permissions or release commands.
