# Revision 6.6 · Cross-repository CI/CD and release governance

14 December 2026 · [Master §13](revision-6.0.md#13-revision-66--cross-repository-cicd-and-release-governance) · [Intake](revision-6.6-handoff.md) · [ADR 036](../architecture/ADR-036-release-governance.md) · [Instructions](../development.md#cross-repository-rehearsal) · [Persistent register](revision-6-tracker.md)

## Local verification subject

The [6.5 report](revision-6.5-implementation.md) described an uncommitted candidate on 12882d3. At intake engine main was clean at fc953b43d9c913e06b32c27cfaca3b26dcb6b084, parent 12882d3cfc8ee2e09454e08c2cd71460606a8f50. Cached origin/main still c31385d15b44e7d102a3188a8d24c8589e3b61d5. One worktree per repository. Content main clean at 47db485413cd8be3376a1e21401e7f2906f680c2 with no remote, one commit and VERSION 1.0.0. Experiments empty without Git identity. No sibling changes.

The original 442 non-docs files and 2,834,770 bytes matched 03db1ae011c371e38779229a8d78eb56a3b4dab6451be9c9c798e66337b79819. The earlier engine matched the 6.4 digest bdada8a8765d4805b67580f3920068904b837b38de2bfe309b95bcabd22e8de5. Recovered PackManifest.cs and EditorialSelectionTests.cs from the retained raw baseline after uniform CRLF reconstruction failed. Verified each source path against the immutable Git blob ID directly or after comparing CRLF with LF. Of 614 current engine, 609 previous engine and 19 Content files, 417, 409 and five needed that comparison respectively. All matched. Raw snapshots stayed separate. No runtime normalization.

R6.6-local is the uncommitted orchestration and documentation on fc953b4. The [6.4 fingerprint procedure](revision-6.4-implementation.md) gives 448 non-docs files, 2,853,875 bytes and 59ef268ff7c9eef0104625c0e2adbb22dbdebef7b79dc63e1f93e8c452c5c9be. Only trailing whitespace was removed from the runner after the integration runs. The parsed Python syntax tree was unchanged. It uses the two pre-existing immutable validators. No live workflow edits. Reviewed CI, government, initialization, preview and Pages separation. Counted 19 external uses with 40-hex references and seven checkout steps with credential persistence disabled. This checks local definitions only.

## Frozen proposal and disclosure review

[Proposal](../../scripts/rehearsal/proposal.json) raw SHA-256 0e29806eff6ca9c4a9bcbf490c8d3aec7fd674fef13546d9f54f40f6981039a1 binds both complete engine trees, all Content bytes, three exact locks, backup and platform-specific archive restoration and data expectations. The active digest is a trusted operator input. Withdrawing it blocks subsequent jobs. No automated revocation service or independent approval is implied.

| Field | Engine rehearsal | Development trial and migration |
|---|---|---|
| Input | [Production plan](revision-6.4-production.json), raw 066561ce73097f1785c8b92f92ff3ef9745d7456b8d1f76df8f38f1a5ccc33c3 | [Original plan](revision-6.4-profile.json) and [descriptor](revision-6.3-pack.json), proposed pins and backup as in [6.5](revision-6.5-implementation.md#scope-and-reproduction) |
| Selection | production, engine, root worldgov.de | development, override, adds collection.review with DK-0965-001, DE-1940-001, required DE ^1.0.0 and omitted optional collection.more 1.0.0 |
| Common | format 1, editorial-v1, schema 1, DK and DE 1.0.0, DE requires DK 1.0.0 | Same owners, dependencies, languages en-US and da-DK |
| Provenance | engine-baseline with null revision, inventory, source, license and descriptor | local-worktree-unreviewed, revision local, 12-file editorial inventory f19b46497ef6797d231ebc701946ad8cabba1bd410a70987a848d87666e384e4, trial from 8bc98e8, limited MIT notice with third-party rights and redistribution pending |
| Locks | [Engine](../../scripts/rehearsal/production.lock) includes its distinct catalog hash | [Original](../../scripts/rehearsal/old.lock) and [proposal](../../scripts/rehearsal/final.lock) have identical catalog hashes. Only descriptorSha256 changes between these locks. Both preserve final LF. |
| Authority | releaseAuthorized false | Same. No editorial, distribution or release approval. C1 and C2 open. |

Content has no older independent commit. Recovery uses the previous engine and original working Content 1.0.0 with its original descriptor and exact lock. The proposed descriptor upgrades the same data. The committed-tree proof from 6.3 remains distinct. No new historical record or schema, ownership reassignment, state writer or research dependency.

## Failures and corrections

The sandbox Windows build failed without compiler diagnostics. The isolated CLI build also failed there and creating a hard-link test fixture was denied. Reran on the local host. The first host rehearsal hit an underscore in a generated temporary directory. Changed to hexadecimal private store names. A Windows profile stage then returned access denied. Kept the destination unavailable and bounded retries to that specific transient failure. The first Debian rehearsal rejected restored state 25 against the Windows byte digest. Confirmed LF serialization and added separate raw pins for all four revisions. A temporary WSL path disappeared between calls. Recreated the package cache and fixtures in one fresh session. Earlier results and the superseded proposal are excluded from acceptance.

## Acceptance checks

SDK 10.0.404. Ran the root Release build, full --no-build tests and CLI validate on Windows. The Debian WSL baseline used a fresh copy of the exact fc953b4 checkout, local feeds, isolated NuGet cache, explicit restore, Release --no-restore build, tests and full validation before adding Content. The 6.6 additions are Python and policy files outside the solution. Both builds had zero warnings and errors. Each passed 390 application tests including MCP processes, schema, profile, migration and deterministic recovery coverage plus 16 analyzer tests. Full validation found two countries, 22 incidents and 48 registered sources. No sibling or lab dependency was required.

The [new suite](../../scripts/test_rehearse_content.py) passed seven tests on each OS, plus both existing engineering tests on Windows. Checked missing, wrong and mutable revisions, stale and withdrawn active pins, policy and lock tampering, entry and byte limits, hard links, changed guidance, added build targets, invalid commands and protected options, disclosure differences and interrupted or mixed output. Also exercised an isolated actual Windows 73 stage with only the manifest, a substituted 72 manifest, a changed API index and a missing incident page. Rejected all four, accepted the complete control. The separate Windows validate job accepted Content with no state operation. No hosted privilege tests.

For each OS, two fresh candidate jobs each rebuilt the CLI and verified 16 complete data trees. The previous-engine job separately rebuilt 12882d3 and verified eight. Each restored independent archive copies at 25, 26, 72 and 73. Checked every raw restored state digest after each export, including UTC keys, receipts, pending events, deduplication and historical records, and ran government verify-publication for each pair. The two preview reports agreed within each OS. Windows repeat report SHA-256 d564aaaec694c9c5989e04b614aaac8342bcec8ff7b6b1004834fd906aea9358. Zero final stage retries. The shell from the 5.19 rehearsal and either candidate or earlier original 73 data reproduced all 605 files, digest 8276ecfebf7d8ae1283373f28c816c95b2bd1a6c86085e2ce66c4871ec9a6b8d. No public assets or routes changed.

Compared every path, including graph, compiler, translations, diagnostics and historical projections. Verified manifest, index and API page chain and matched incident IDs, dates, source references, titles, URLs, uncertainty and evidence against authored records. Eighteen documented, two disputed, one uncertain and one interpretive. No pending DE relationships admitted. Each cross-OS comparison had 77 identical files, 274 or 365 newline-only differences and two identity-bearing files differing after newline comparison only in publicationId or apiV1Sha256. Built examples/HistoryClient separately on each OS. Both read 22 non-synthetic rows across two countries at 73. Windows publication 1e4d210e6fbd74522b0f0d99a649496093c3003794fc0e96889f3cd30258db60 and Debian 6e7e2593654dca503a7e8901ad759db6fd430d01ee2c43296f9f8161058cfc87.

Reused the retained Chrome for Testing headless shell and loopback setup from [6.5](revision-6.5-implementation.md#historical-publication-and-browser-comparisons) with the byte-identical Windows site. Both locales passed 60 route samples at 14 sizes, library, postmortem, museum, visitor and fictional government journeys. Three landing responses, registry map ready in 945 ms under load. Keyboard, skip link, focus return and direct navigation passed at 16 sizes per language, menus 8–39 ms English and 15–28 ms Danish. Engineering passed 13 disclosures at 14 sizes per language, legacy fallback, safe labels and missing-manifest recovery. These checks do not establish spoken output or physical device results.

## Cost and publication decision

Sum of logged subprocess durations in seconds, excluding Python snapshot and hash work. Jobs overlapped across platforms. Wall time and peak RAM are not inferred from these sums. No hosted performance claims.

| OS | Candidate 1 | Candidate 2 | Recovery | CLI build within first job |
|---|---:|---:|---:|---:|
| Windows | 127.89 | 133.53 | 72.97 | 14.882 |
| Debian | 118.09 | 126.46 | 81.26 | 27.759 |

Windows validate alone spent 14.111 s building and 2.117 s in profile validation. Snapshot cost estimates below sum individual gzip level 6 files, excluding headers at the HTTP layer. Actual browser transfer follows separately.

| Input | Files | Raw bytes | Gzip estimate |
|---|---:|---:|---:|
| Engine | 614 | 4,697,606 | 1,789,809 |
| Content | 19 | 39,813 | 15,507 |
| Windows 73 data | 444 | 2,089,321 | 583,194 |
| Windows complete site | 605 | 18,979,288 | 11,182,230 |

Windows 25 and 26 contained 353 files, 1,782,315 and 1,782,441 bytes respectively. Both later pins had 444 files. At 73, 307 files were below 4 KiB. Search and timeline indexes measured 25,375 and 7,552 bytes. The seed 4202 comparison used the same synthetic 200-country data, shell, browser, desktop 1440 × 900 and constrained 390 × 844 conditions as 6.5 after the builds finished.

| Viewport | Cold / warm landing ms | Timeline ms | Search ms | Renderer peak bytes |
|---|---:|---:|---:|---:|
| Desktop | 1,098 / 798 | 933 | 1,123 | 364,396,544 |
| Constrained | 7,641 / 1,307 | 4,987 | 6,189 | 325,292,032 |
| Constrained repeat | 7,883 / 1,626 | 4,959 | 7,161 | 327,589,888 |

Landing transferred 9,364 bytes in three network requests cold and 7,089 in one warm, 8,464 decoded each. Each timeline and search fetched the manifest and one index. Timeline transferred 2,625,635 bytes and decoded 2,625,035. Search transferred 3,291,790 and decoded 3,291,190. The second constrained search was slower than both 6.5 samples with identical bytes. Keep R8 open.

Keep route-level lazy loading and static delivery. Retain the fresh manifest and publication-versioned cache keys. A future benchmark should compare timeline date partitions and language-specific search shards with the current two-request routes including global queries. Extra lookups can cost more on constrained connections. Consider reuse only for unchanged raw outputs keyed by complete engine, input, locale, state and build identities. Rebuild dependent graphs, indexes and manifests together and verify the whole chain before switching. No incremental production change or new storage service follows from these measurements.

**Verified locally only.** [Obligations](revision-6-tracker.md#66-obligation-review--14-december-2026) · [6.7 handoff](revision-6.7-handoff.md). No commit, push, merge, tag, remote setup, hosted change, CI dispatch, publication, deployment or canonical state write.
