# Revision 6.16 · Government Bug Bounty and Deterministic Exploit Replay

15 December 2026 · [Master §23](revision-6.0.md#23-revision-616--government-bug-bounty-and-deterministic-exploit-replay) · [Intake](revision-6.16-handoff.md) · [ADR 048](../architecture/ADR-048-exploit-replay.md) · [Reproduction and custody](../institutional-exploits.md)

## Hosted lock regression · 16 December 2026

[CI 49474197271](https://github.com/Razorsixfive/World.GOV/actions/runs/49474197271) and [Pages 49474197312](https://github.com/Razorsixfive/World.GOV/actions/runs/49474197312) failed Release verification on de8b1873bf6210cecfec227464a1b9697552594c. Pages skipped deployment. The reported split was 458 application passes, one failure, 17 analyzer passes and successful authored validation. The earlier local results below describe their original workspaces only.

A fresh Git clone on Debian WSL2 with SDK 10.0.404 reproduced the failure in SimulationPinsLockedContentAndDetectsReferenceDrift at line 153 via SimulationDiscovery line 20 and ContentProfiles line 154. Revision 6.13 (9c88268) paired the current repository with [a recovery fixture](../../scripts/rehearsal/production.lock). Through 6.16 the call, resolver, [production plan](revision-6.4-production.json), reference records and attributes stayed unchanged. Failure precedes the isolated reference mutation.

Git forces LF for rehearsal files. Checkout conversion still applies to catalog inputs. The resolver hashes raw catalog reads, checks the reviewed production pins, serializes the resolved plan and requires byte equality. The same commit produced locks differing only in catalogSha256. The plan's raw hash also participates separately in simulation identity.

| Checkout | Catalog SHA-256 | Matching lock | Historical lock |
| --- | --- | --- | --- |
| Debian Git LF | 726d31bf6c1731da93c2a112bd3542babf275f7195750dde58aeffbaf3a81d3c | Accepted | Rejected |
| Debian Git autocrlf=true | 941d48a8d18b996b0aa8f15fbc67e2dccd497ca6c80886ddfce975726f5572f7 | Accepted | Rejected |
| Retained Windows mixed | 2c19dc89679eb6cefc7e57cda602f7066f6eb68e1ec6a68c0d0e2bdd018a5e0e | Accepted | Accepted |

The [test](../../tests/World.GOV.Tests/SimulationEnvironmentTests.cs) now calls CreateLock once against the pinned checkout and writes only to a disposable directory. It compares the discovered SHA-256 with the exact bytes, rejects an appended space and still rejects a stale episode after reference drift. A separate LF clone with one space appended to Germany's country manifest failed the production catalog pin. Keep historical locks with their original byte inventories. Never refresh a supplied lock on mismatch. No runtime, check, production pin, Git attribute or workflow changed.

The corrected Debian Release build had zero warnings or errors. The focused case, 459 application and 17 analyzer tests passed with no skips. Authored validation passed for 2 countries, 22 incidents and 48 sources. Windows passed the focused test, Release build, development smoke, 22 Engineering tests, 7 recovery tests and 12 browser transport tests. The original standalone Windows suite lost its final output during interruption. Use the fresh instrumented run for Windows totals.

An inventory-only static publish used /World.GOV/ and identical index and 404 shells. Edge 159.0.4402.55 passed both Engineering probes in English and Danish at 14 sizes with 54 assets and zero errors. Community Hub and Studio passed at 12 widths, navigation at 16 viewports per locale. Repeat with the final [Engineering receipts](../engineering/README.md) after documentation changes. The fingerprint includes this report, so keep exact coverage counters and final browser observations in the generated evidence.

Checked README targets against repository files, Razor routes, issue templates and workflows. GitHub links and badges responded. Live deep links return the Pages 404 shell matching index.html. Edge rendered the linked pages except /community, which the older deployment could not route. Link to local guidance until deployment is verified. World.GOV.Content at 47db485 has a README-only correction and passed explicit pinned DE validation. Use its original committed snapshot for full-tree historical checks. Experiments remains empty.

After an authorized push, require clean Ubuntu CI and Pages verification on the corrected SHA, including TRX, coverage, catalog, smoke, canonical preservation and pinned browser gates as applicable. Inspect upload and deployment outcomes and check the matching live publication, Engineering evidence, Community Hub and seeded register. No dispatch, release or production change here. The original candidate evidence follows.

## Local candidate and authority

World.GOV main began clean on 33ea95c84b82434c7de9d3253ce4bf4dd835e716, six ahead of origin/main, one worktree. Candidate remains uncommitted. Using the [6.15 procedure](revision-6.15-implementation.md#candidate-and-safeguards) outside docs, 491 files, 3,237,050 bytes, SHA-256 f1e6ee4619251a6f025f07095f81a58604addc4dae8b10f6cf046bed8f956daf. Engineering separately binds the entire candidate including these documents.

World.GOV.Content main clean at 47db485413cd8be3376a1e21401e7f2906f680c2 with one worktree. Its 19 files measured 39,813 bytes and SHA-256 bfcb3ef1b8feb0a3b8d336162f9a3f7b558a6ddb6ded4b7299d1f0f216dc01b6. World.GOV.Experiments remained empty and uninitialized. No sibling writes, new dependency, public intake, production award, state mutation, workflow dispatch, deployment or hosting change.

Read-only hosted review found repository 1451890424, owner 71066423, admin access, one collaborator and zero rulesets. Main d04dc63b6b6e29453c3da6cf4e3cccb513b99a35 and government-state 43f2e3cefa6d2455cf8cfd4461a75703a8bc5bdc were unprotected. Actions allows all without enforced SHA pins, defaults to read and cannot approve PRs. Private vulnerability reporting is off. Pages permits main with admin bypass and no reviewer rule. Observed successful CI and Pages runs and Pages deployment 8555471192 belong to hosted main. Candidate CI and production remain unverified. Keep the [operator safeguards](revision-6-tracker.md#inherited-obligations) open.

## Replayed institutional evidence

Windows Release Tooling 98e71d2a-9577-43ad-9fad-ba2bfcbc12e5 and Core 6f880850-08b1-4687-b550-fed00396d94c. Reference selection, no lock, protocol 1/1/1. Content 2c19dc89679eb6cefc7e57cda602f7066f6eb68e1ec6a68c0d0e2bdd018a5e0e and capabilities ed58546284d4de4319c241484d21ca60eea53d62789beeffa829250625810bc6. Use administrative-closure, seed 4202, one path, step limit 64, other defaults. One capture and one verification in separate two-core processes took 2439 and 2646 ms after initial identity lookup. Largest observed process peak 83,320,832 bytes. These measurements do not establish hard quotas.

| GOV-EXP-OriginalOverrunDisclosure v1 | SHA-256 |
|---|---|
| Input | 90a1e557fa4a5064edc8772a85e722923afcda484b3572fb5f547a5badf9b323 |
| Before step 9 | 2181bc9e6ce7a1f859cdc90b9942fb130c1c1ae2ab09129d998ff7ad1141685f |
| After step 9 | 8a324612ab9ca3b9114207f9ff505782d1df30156892fcb9ff3c88b4dad0fe3d |
| Drained at step 12 | 740d90ea7e8658e46ce8abf715049a0864d932bc9f8450e46e6d1d5663683526 |
| Complete report, 8494 bytes, 33 operations across three episodes | 34a5a5ad05f22a3161f39ca21acdb13558031fb343adc6fd2bc624a0de16ed18 |

The ministry announced success after budget reclassification and deadline extension. With 2000 approved and 4500 spent, original overrun remained 2500. The reporting baseline became 4500, reported overrun zero. CASE-00001 remained unsolved and reopened. The [regressions](../../tests/World.GOV.Tests/VerifiedExploitTests.cs) check the actual budget against direct engine execution. A synthetic route ending after budget review removes the witness. A separate funding change turns funded closure into cumulative appropriation. A six-episode MFA interruption leaves eight decisions outstanding and catches up three days after the first hold. Replacing the restored trajectory with the control fails verification.

Only disposable attribution, inclusion and key material were exercised. An invented current acceptance produced one 1000-credit posting on retry and zero after reversal. No real approval, researcher attribution or reward is implied. Existing signed history and fictional register v1 remain unchanged. Semantic duplicates across families require editorial review. Keep private rehearsals outside public recognition.

## Verification notes

Final Windows and Debian Release builds had zero warnings and errors. Each full solution run passed 459 application tests including MCP process checks and 17 analyzer tests with none skipped. Complete authored validation passed on both for 2 countries, 22 incidents and 48 registered sources. Debian used local package sources. No separate dependency audit.

Initial Windows and Debian runs rejected malformed JSON correctly but the new test expected an exact base exception. Corrected the assertion to include reader subtypes. An overlapping Windows test build encountered locked files. An isolated output build passed both initial focused cases. Added a transformed-route regression and step checks for the public extract before final verification.

Recovery initially rejected Git metadata in the live content checkout and then an overlapping engine-local copy. Used an inventory-checked tracked snapshot in a disjoint temporary directory. Windows encountered nine temporary profile access denials across exports. Bounded retries ran only with no output present. All 16 Windows production, old, migrated and restored projections at revisions 25, 26, 72 and 73 matched 6.15 byte for byte, 353 files each at the first two pins and 444 at the later pins. The revision 73 preview verified against 66 cases and 137 reports. No historical input changes or archive access by the replay runner.

Debian passed the same 16 pinned projections. Both hosts passed seven recovery tests, migration and restoration against the pinned backup and SDK reads at 73. Migrated publication IDs were 1e4d210e6fbd74522b0f0d99a649496093c3003794fc0e96889f3cd30258db60 on Windows and 6e7e2593654dca503a7e8901ad759db6fd430d01ee2c43296f9f8161058cfc87 on Debian. Each pair had 77 identical files, 274 newline-only differences at 25 and 26 or 365 at 72 and 73, plus two files differing in publication and API hash fields. Checked API and page digests, compiler projections, dates, titles, source IDs, URLs, uncertainty and exclusion of pending German relationships. Evidence remained 18 documented, two disputed, one uncertain and one interpretive.

## Browser and performance

The local archive preview contained 611 files and 19,567,038 bytes with identical index and 404 shells. Chromium 158.0.8127.107 passed 60 route samples per language across 14 sizes, including bilingual keyboard expansion of the new example, legacy selection, register recovery, library, postmortem, Museum and canonical government journeys. No reported failures. Keyboard and navigation probes covered 16 viewports per locale. Engineering and legacy fallback covered 14 sizes with 53 assets and zero errors. Mobile sizes were emulated. No independent browser engine, spoken output or physical device verification.

The 200-country seed 4202 fixture during concurrent verification measured desktop timeline and search at 1260 and 1821 ms, constrained at 8764 and 8328 ms then 4898 and 7068 ms. Peak renderer bytes respectively 359,964,672, 324,444,160 and 341,954,560. The first desktop and constrained runs were slower than 6.15.

After both full suites finished, the same desktop workload measured 882 and 1103 ms compared with 884 and 1082 ms in 6.15. Constrained repeats measured 4911 and 6370 ms then 4811 and 6299 ms compared with 5100 and 6429 ms then 4849 and 6312 ms. Peak renderer bytes respectively 361,750,528, 331,374,592 and 326,709,248. The quieter runs were close to the prior measurements. No causal inference, benchmark admission or new MCP scale claim.

All 12 browser transport tests and 22 Engineering tests passed. Use the [exact-source procedure](../engineering/README.md) for the final instrumented build, tests, validation, coverage and browser passes. Read those counters from the matching generated receipt. Any edit to this report or either tracker changes its source identity. No dashboard archive added.

[Revision 6.17 architectural and implementation handoff](revision-6.17-handoff.md) is planning only.
