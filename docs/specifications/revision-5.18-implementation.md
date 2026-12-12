# Revision 5.18 · Final Revision 5 implementation and verification

12–13 December 2026 · [Master specification](revision-5.0.md) · [Tracker](revision-5-tracker.md) · [Intake](revision-5.18-handoff.md) · [Recovery procedure](../government-release.md#6-existing-installations-and-rollback)

**Disposition** · **Local candidate verified on Windows and Debian WSL. Release pending maintainer review.** This report covers sections 6–29. Section 30 was the original 5.1 start instruction. No production authorization accompanies this report.

## Verification subject

Started on main at `81905037cb6b36b11a0b02d68c544bfe40bdd531`, the deployed 5.16 source. The inherited 5.17 work comprised ten modified files (README, changelog, two trackers, two locales, browser harness, layout, CSS and translation tests) and eight additions (ADR-029, baseline, report, handoff, two Python scripts, Engineering page and inventory). Preserved those changes. An isolated Git archive reproduced the previous Release build. The candidate includes uncommitted changes and has no independent commit ID. The 333 tests on the engineering page describe the archived clean commit. The incoming working tree passed 319 application and 16 analyzer tests.

Windows x64 build 26100, 12 logical processors, .NET SDK 10.0.404, runtime 10.0.15, PowerShell 7.7, Python 3.13.4, Node 22.18, Chromium Headless Shell. Logs, TRX, local archives and comparisons are under ignored `.artifacts/revision-5.18`. Keep that directory private. The measurements below are local observations with OS caching and overlapping workloads. They establish neither service levels nor capacity above the tested profiles.

## Acceptance review by revision

The linked reports contain each phase's individual criteria and original evidence. The following cross-checks distinguish reviewed data, synthetic tests and limited implementations. Historical reports remain as recorded at their checkpoints.

| Revision | Integrated result and scope |
| --- | --- |
| [5.1](revision-5.1-implementation.md) | Inventory, dependency order, 237-test baseline, [authority diagram](../architecture/ADR-013-revision-5-data-authority.md) and 5.2 handoff retained. Rechecked actual source, release gates, archived baselines and unresolved editorial work. |
| [5.2](revision-5.2-implementation.md) | Legacy direction and labels retained. Explicit citation, dispute, period, cross-border, high-degree and cycle behavior exercised by synthetic graph, CLI, reader and MCP tests. No approved explicit edges in current DE/DK compiler inputs. |
| [5.3](revision-5.3-implementation.md) | Stable projection and comparison hashes, provenance on both sides, indeterminate coverage, supported virtual operations, SIM identities and read-only aliases. No inference of causes or changes to Git history. |
| [5.4](revision-5.4-implementation.md) | Bilingual museum, shareable selections, accessible institutional groupings, comparison, dates and registry links passed. Geography is modern reference material. Historical borders remain unknown. |
| [5.5](revision-5.5-implementation.md) | Two contextual reports, attribution, separate response and evidence gaps. Competing interpretations and explicit relationship links exercised synthetically. |
| [5.6](revision-5.6-implementation.md) | Two persistent fictional issues, reopening and successful replacement, GOV vulnerability classification, reviewed contextual links and existing ADP identifiers. No real vulnerability assessment. |
| [5.7](revision-5.7-implementation.md) | One reviewed achievement and constructive pattern with benefit, exclusion, failure mode and linked fictional contrast. Data-only contribution and separate imaginary review. |
| [5.8](revision-5.8-implementation.md) | Local research roles, 17 default and 16 opt-in tools, versioned staging, batch review and preview. No apply operation. See MCP timing and contention below. |
| [5.9](revision-5.9-implementation.md) | Deterministic docket, preserved superseded and repealed identities, authority, jurisdiction, appeal and cyclic dependencies. Local preview anchored to one constitutional checkpoint. |
| [5.10](revision-5.10-implementation.md) | Balanced replay, explicit corrections and liabilities, tender, succession and reporting tests. One project and spending agency in a disposable ledger. No canonical legislative or financial register. |
| [5.11](revision-5.11-implementation.md) | One permit service with three paths, shared application rules, complaints and appeals. Verified eleven-step path, keyboard use, rejection of duplicate actions, isolated tabs, reset and clearly fictional downloads without personal input. |
| [5.12](revision-5.12-implementation.md) | Two disposable branches. Replayed 768 valid settings, rejected invalid combinations and checked dated reference, missing evidence, reset, opposite results and bounded export. No predictive model or saved charter import. |
| [5.13](revision-5.13-implementation.md) | 66 trace lengths verified, offline event navigation, 66 unsolved cases plus seven extensions yielded 73 page-local points. No inference about unexposed queue, judicial or other private events. |
| [5.14](revision-5.14-implementation.md) | Two report pages, 137 unique records across 13 UTC dates. Gazette transitions reconcile with decisions. Press, separate history desk, status, local office and masking exercised. No authoritative research publication dates or appointment feed. |
| [5.15](revision-5.15-implementation.md) | Independent local consent and withdrawal, malformed and replay checks, bounded disagreements, private decisions and quarantined history. Seed 4202 demo and multiverse matched 5.17 byte for byte. No remote transport, enrollment or durable cross-instance enforcement. |
| [5.16](revision-5.16-implementation.md) | Closed static history v1, local reader, data-only templates and offline consumer. See reader hardening and compatibility checks. No external package distribution. |
| [5.17](revision-5.17-implementation.md) | Reproduced inventory against retained TRX and benchmark. Two generator tests, safe translation rendering, 13 named disclosures and old-data fallback. Snapshot remains dated. No coverage or live build claim. |
| 5.18 | Section 23 results, measured limits and release decision below. |

### Integration decisions

Core owns shared contracts and pure projections. Tooling admits authored inputs through ContentCatalog and ContentValidator, executes fictional operations via GovernmentCatalog and GovernmentEngine, and exports through StaticSiteExporter. CLI and stdio MCP are adapters. Blazor consumes the manifest and route-specific data. No new service, storage format, URL migration, schema version, package or infrastructure.

The museum, compiler and counterfactual reference share the same dated selection. The library reuses the successful postmortem. Vulnerabilities point back to reviewed examples. Operations, press and Gazette reuse approved records and stable identities. The 100-item recent activity window would lose 37 decisions on the latest pin. Full case timelines and report pages remain necessary. Legislative and economic previews, citizen sessions and the constitutional sandbox do not feed autonomous state or newspaper headlines. These are explicit isolation boundaries. A visitor can inspect the published government and experiment in the browser. The full docket and ledger demonstrations require local CLI access. No duplicate registry or combined write path was added.

## Historical integrity

Compared all 22 incident API rows with authored IDs, countries, date displays, titles, evidence labels, explanations and source IDs. All 48 published source IDs, original titles and URLs matched the registries. No incident or source file changed since the 5.1 baseline. Counts were 18 documented, two disputed, one uncertain and one interpretive. The DK compiler retains the Jelling date range and uncertainty. DK and DE supplied 17 and five compiler incident rows. All compiler rows matched authored IDs, titles, date fields, historical summaries, evidence labels, explanations and source lists. All had SIM-prefixed virtual references. Neither input hit a cutoff. No proposed DE-REL identifier was present in the export. The incident page SHA-256 was `323c5f19f2aab1e5dc9583b30e0e147b3f002c06cd71f0bb6193ddb7466999e9` on all four pins.

Reopened the [Folketing constitutional history](https://www.ft.dk/da/folkestyret/grundloven-og-folkestyret/grundlovens-og-folkestyrets-udvikling) and [women in politics account](https://www.ft.dk/folkestyret/grundloven-og-folkestyret/kvinder-i-politik). DK-1915-001, the suffrage postmortem and ACH-DK-SUFFRAGE distinguish the 1915 change from first parliamentary use in 1918. CDP-FIRST-USE preserves the limits of that observation. The [airport operator chronology](https://corporate.berlin-airport.de/en/company-media/history/berlin-brandenburg-airport.html) separates the 2012 postponement, April 2020 acceptance and October–November opening stages. The [federal account](https://www.bundesregierung.de/breg-en/service/archive/ber-opens-1806626) supports the opening and multiple contributing factors. DE-2020-001 and the failure report leave overall causal attribution qualified. Neither account supplies a universal score.

This is a full structural comparison and targeted passage review. It does not recertify every external passage, translation or editorial judgment. Keep the two [German proposals](../contributing/germany-relationships.proposal.json) and treaty entity outside the catalog pending a recorded decision on chronology, causal wording and direct treaty evidence. Follow the [correction policy](../editorial-policy.md) with stable ID, precise claim, supporting passage, review reasons and dated changelog. Keep draft, synthetic, satirical and counterfactual material outside historical evidence.

## Security and regression findings

| Boundary | Finding, control and test |
| --- | --- |
| Time and persistence | The [5.3 discrepancy](revision-5.3-implementation.md#limits-and-next-checkpoint) came from forwarding an offset clock to the engine after deriving UTC keys. [GovernmentScheduler](../../src/World.GOV.Tooling/GovernmentScheduler.cs) now normalizes the instant before generating new operations. The new year-boundary regression compares entire serialized states. Prior state is never rewritten. |
| Public contracts | A rehashed row could lose its owning country or its qualification while still passing the [reader](../../src/World.GOV.Tooling/HistoryApi.cs). The reader now enforces both catalog rules. [Tests](../../tests/World.GOV.Tests/HistoryApiTests.cs) rebind hashes and exercise missing ownership, blank explanations, corrected data, duplicate keys and identities, path injection, oversize pages, stale files, wrong generations and private fields. Checksums cannot authenticate a substituted publication. |
| Financial display | The press check assumed 6,000 units from revision 26. The [browser harness](../../scripts/Test-InstitutionalPortal.mjs) now computes the expected value from the agencies (8,000 at 73). Agency readers reject negative values and decimal aggregate overflow before rendering. A [regression](../../tests/World.GOV.Tests/GovernmentPressTests.cs) tests corrupt fixtures and recovery. No change to ledger arithmetic or underlying allocation records. |
| Authored and rendered input | Schema and reference validation, exact source membership, HTTPS checks, bounded readers, retry, cancellation and encoded text. Browser probes include markup in translated strings, malformed or missing data, old manifest capabilities and stale generations. A trusted host and stationary local SDK input remain assumptions. |
| Research | Stdio defaults to read-only. Source instructions remain data. Linked paths, stale base and version conflicts, untrusted fields, oversized frames, missing references and busy workspaces are covered by the [process suite](../../tests/World.GOV.Tests/McpProcessTests.cs). No draft-to-publish command. A changed input byte, including a translation, can invalidate a review. Restart and revalidate. |
| Resource control | Graph probes stop at 24 pages or 256 inspections. Traces cap at 256 steps, depth 64 and 32 children, with a 100-case window. Sessions have at most 11 permit receipts or 12 decisions per branch. Legislative cycles, excessive plans, bad authority, unbalanced business operations, overpayment, double correction and insolvent procurement have regression coverage. |
| Local federation | Explicit peer, agreement, version, expiry, replay, suspension, withdrawal and per-direction limits. Both overflow attempts rejected, 17 and 19 receipts retained. Three-office history proposals remain private and require local editorial review. A fork supplies no consent. |
| Publication and recovery | GovernmentProjection and the publication verifier enforce approved cases, reports, references and compressed variants. Revocation, forged fields, corrupt archives and prior-version recovery use synthetic tests. No state file, Tooling, analyzer, DevServer or MCP runtime found in the candidate asset inventory. |
| Supply chain | NuGet audit used nuget.org for the nine projects. No new dependency. Replaced 19 mutable references in five workflow files with the exact upstream commits then resolved by the tags. GitHub reported verified commits for checkout 7.0.1, setup-dotnet 6.1.0, upload-artifact 7.0.2, configure-pages 6.0.0, upload-pages-artifact 5.0.0 and deploy-pages 5.0.1. The composite Pages uploader itself references a pinned upload-artifact 7.0.0. Normalizing the direct pins to their former major tags reproduced every original workflow byte. [Maintenance guidance](../dependency-maintenance.md) · [GitHub guidance](https://docs.github.com/en/actions/reference/security/secure-use) |

### Hosted controls observed read-only

The GitHub API reported **no active protection or applicable branch rules** for either main or government-state. Workflow token default was read, allowed actions policy was all. The Pages environment had a custom main branch rule and no reviewer rule returned. Pages uses workflow deployment. Automation, repository observations, fork registry, GitHub writes and website publication were all enabled. No setting changed. Treat a main update as deployment-capable and keep unreviewed content off both branches.

CI remains read-only. Checkouts do not persist credentials. The government workflow serializes runs, checks the default branch and master gate, restricts state writes to authorized jobs, adds issue writes only to the publisher, and sends the selected canonical commit to the gated website build. Initialization requires a separate confirmation. The Pages deploy job requires main, the environment, Pages write and OIDC. Existing projection verification and fallback checks remain before upload. This review did not execute those hosted jobs or prove future token behavior.

## Release and recovery rehearsal

The local remote-tracking ref was stale at b52044b (71). Read the current hosted SHA and its parent directly and obtained isolated complete archives. Rechecked the current SHA. The public [manifest](https://razorsixfive.github.io/World.GOV/data/manifest.json) and [government snapshot](https://razorsixfive.github.io/World.GOV/data/government/manifest.json) were readable, generated 12 December at 22:47 UTC. The existing [successful deployment run](https://github.com/Razorsixfive/World.GOV/actions/runs/49035670120) used 8190503, deployment 8503334247. Those observations concern the previous release.

| Archive commit | Revision | Cases / reports / decisions | Pending events / published receipts | Raw files / government files |
| --- | ---: | --- | --- | --- |
| `7ff17d26bbc3a7acffb14e6df60df345eb6e106e` | 25 | 47 / 105 / 105 | 4 / 5 | 353 / 261 |
| `04476619a978812b408ec2f3172a5ba6fae2c34c` | 26 | 47 / 105 / 105 | 4 / 6 | 353 / 261 |
| `58a8b567f0082be202cea98e58829fdd9b3eb046` | 72 | 66 / 137 / 137 | 0 / 44 | 444 / 352 |
| `46396381a3fe442f7bbff202406fc24c903c3733` | 73 | 66 / 137 / 137 | 0 / 44 | 444 / 352 |

For each pin, ran `content check-canonical`, restored into a new file, backed up and restored again, and compared state SHA-256. Verified unchanged archive contents and restored input after dry runs. Compared every case ID and public reference, published outbox ID and URL, and processed event ID across successive snapshots. All prior mappings survived. The 93 pending outbox entries at 73 are distinct from pending operations. Reconciled every published report to its event-derived ID, case, issuer, timestamp, operation and transition. No issue was sent.

Repeated raw exports and `government verify-publication` passed per pin. Fixed the comparison clock to 2026-12-03T12:00:00Z to match retained controls. This deliberately predates recent records and must not serve as a release timestamp. Revisions 25 and 26 matched the 5.17 raw exports. For 73 the restored state SHA-256 was `f3e1e41618e13cf3bd333fb17d83f6b693945258a241f9c496506a04f95f054b`. Under concurrent load, restore, backup and second restore took 5.22, 5.18 and 4.82 s including CLI startup. Timings and verification output are in recovery.log.

Tested equivalent 06:37 UTC and 07:37 +01:00 on 13 December and 23:37 UTC on 4 January 2027 against 00:37 +01:00 the following day. Both pairs matched on every pin. The latter revision 26 preview reproduced the retained 32-operation UTC output SHA-256 `c7a5e8a32a975df962a88357ffae69ed63b5adb222dcc89e7b58fe1a7873906d`. Revision 73 produced 26 operations in that preview. The scheduled retry tests also cover the same-period no-op.

Rebuilt the clean 8190503 source against revision 73, verified its assembled government projection and exercised both browser languages. Of 444 raw data files only locales/index.json, manifest.json and api-v1/index.json differed from the candidate. Locale content changes the generation and dependent checksum. All government, graph, compiler and incident files matched. Recovery is a source rebuild against the latest trusted state. Earlier checkpoints are diagnostic inputs only.

## Scalability

Used seed 4202. Re-ran the retained 4.13 Release CLI on its original large input, then the Revision 5 CLI on that same source. Separately ran the clean 8190503 and candidate CLIs on the retained 5.5 input. Both input sets contain 200 synthetic countries and 10,000 incidents. The newer fixture adds explicit relationships and 200 postmortems. Never compare compiler digests across these two different fixtures as if their claims matched.

| Source and fixture | Load first / warm, s | Export first / warm, s | Files | Data bytes |
| --- | ---: | ---: | ---: | ---: |
| 4.13 on 4.13 | 34.03 / 22.69 | 4.04 / 2.85 | 1,179 | 44,835,629 |
| Revision 5 on 4.13 | 19.76 / 12.86 | 21.68 / 21.77 | 11,737 | 71,124,391 |
| Clean 8190503 on 5.5 | 14.71 / 10.75 | 19.14 / 15.40 | 12,006 | 75,639,243 |
| Candidate after UTC correction on 5.5 | 12.42 / 8.36 | 16.13 / 13.85 | 12,006 | 75,639,243 |
| Final CLI on 5.5 | 10.62 / 8.90 | 15.47 / 14.74 | 12,006 | 75,639,243 |

The older fixture now writes 10,257 graph files (15,391,917 bytes) plus compiler inputs and API partitions. That explains much of the file count increase. Static export is materially more expensive than 4.13. The small-file cost trades against route-local delivery. The matched 5.5 candidate repeated all clean paths and file digests, including 100 API pages with 10,000 ordered unique IDs. Earlier and later run durations varied with contention. There is no controlled latency guarantee. Keep the existing limits and review the export cost before scaling publication.

Historical projection SHA-256 `41b440496f83dbefb7b0ee44bb9d6404d15bd7bd8e36a5f1fcbd0163e16fd5ee` held across fixtures. The 5.5 comparison hash was `6447186d9dc32fe4e86cb14b0f0e5e40a874fdc48efdc292dcf7a5c5414052ef`. Measurements from rc-scale.json include the following.

- 32,000 references, 150 history sidecars and 100 selections with possible gaps. Graph indexing took 90/81 ms for 10,545 nodes and 10,950 edges. The dense cycle stopped at 256 inspections in eight pages, 235 distinct results in 4.59/2.67 ms. The deep probe hit the 24-page ceiling. Search indexing took 9.2/7.4 ms.
- The 200 compiler inputs took 231/166 ms to read. Compile and compare took 67/15 ms and projection took 56/10 ms. No compiler cutoff. CLI peak working sets were 234/237 MB.
- The government workload used 1,600 cases, 3,200 reports, 4,800 decisions, 48 pending messages, 24 agencies and 512 receipts. Eight partitions, 6,529,026 state bytes. Largest encoded and expanded parts measured 76,000 and 683,381 bytes. State SHA-256 `e2af23e133680770931f38f197008ba621d9c748c32b50722c0eeb1d2bfe8182` matched 4.13. Both passes ran eight operations and eight on retry. The synthetic boundary probe rejected expanded, encoded, index and part-count excess while retaining revision 1.

| Government cost in ms | 4.13 first / warm | Revision 5 first / warm |
| --- | ---: | ---: |
| Serialize | 115.57 / 23.60 | 101.34 / 21.55 |
| State validation | 12.34 / 4.65 | 20.13 / 9.49 |
| Pack | 207.82 / 107.14 | 234.96 / 121.21 |
| Unpack | 958.26 / 564.68 | 1,118.39 / 710.08 |
| Scheduler | 226.49 / 100.83 | 256.29 / 162.81 |
| Projection | 128.29 / 119.22 | 177.80 / 171.46 |
| Publication verification | 4,681.81 / 3,930.70 | 4,450.29 / 3,401.33 |

- Five constitutional scenarios generated 38 receipts per pass with identical hashes at 0, 400 and 1,600 background cases. Warm execution took 119/203/567 ms. Rebuilt the retained 5.9 and 5.10 Release measurement programs against current Tooling. For 128 laws, 20-run means were 4.94 ms for a reverse chain, 2.09 ms for a 1,024-edge cycle and 17.42 ms for staggered starts. For 256 economic events, 100-run means were 3.49 ms for allocations, 1.69 ms for reports and 1.38 ms for 32 chained bids and 219 milestones. These include rule checks and exclude catalog loading and output serialization. First and final outputs agreed.
- Federation sample four took 33.47 ms to saturate, 0.18 ms for replay and 1.02 ms for withdrawal. The receipt digest matched the previous benchmark. Repeat CLI executions of the legislative, economy and multiverse previews matched.

### MCP deadline and contention

Two sandboxed runs under concurrent load stopped at the 45-second work limit. The incoming build timed out validating a batch. The clean 8190503 retry completed the first review in 38.92 s and later timed out on preview. Both failed closed. Full-base checks revisit every authored path and hash bytes, including same-length edits. Preserved that protection. No timing threshold or file budget changed.

With the normal Windows filesystem the [scale harness](../../scripts/Test-McpScale.mjs) completed all three large processes on the final MCP code, with some overlap with other tests. First discovery took 9.47–20.64 s and first review 15.85–34.09 s. Median warm lookup and deep search were 0.86 and 7.48 ms. All 36 subsequent checks finished in 6.27–11.69 s. Maximum 16-record validation and preview medians were 7.21 and 7.20 s compared with the recorded 4.13 16.07 and 16.27 s. Peak working set 288.3 MB. Each sample rejected record 17 and returned one workspace_busy for a concurrent pair. All agreed on the base revision. See verified-mcp.jsonl. Do not rely on successful review under heavy filesystem contention. Retry against a fresh validated base with competing bulk jobs stopped.

## Browser and static artifact

Used the [Pages rehearsal](../development.md#rehearse-a-pages-release) in isolated source copies. The assembled candidate at `release/.artifacts/site/wwwroot` under the evidence directory contains 1,491 files, 19,891,938 bytes including compression. All 444 raw data files matched the fixed-time export. All 886 Brotli and gzip variants decoded to their originals. Verified the /World.GOV/ base, matching 404 shell and absence of stale compressed shells. Local SDK publication used the standard build without the optional wasm-tools workload.

The final and rollback builds each passed 60 route samples per language at 14 sizes, including 320 pixels and landscape. The headless browser used loopback and temporary profiles. The final runs are in last-*.log and the previous source in rollback.log.

The focused Chromium modes ENGINEERING, OPERATIONS, PRESS, CITIZEN and SANDBOX exercised English and Danish, direct routes, keyboard activation, focus, accessibility tree semantics, offline disclosures, retries, stale data, legacy absence, duplicate records, invalid allocation, missing translations, downloads, independent tabs and unchanged browser storage. The separate issuer and history sections remained distinct. The engineering page requested manifest and locales only. The press journey used seven requests per language. The local browser profile tested no hosted deployment or actual screen-reader speech. Edge 159.0.4402.55 exited at startup. No second engine, physical phone or independent end-user accessibility evaluation.

| Route or metric | Desktop 1440 × 900 | Emulated mobile 390 × 844 |
| --- | ---: | ---: |
| Landing cold / warm, ms | 1,295 / 819 | 8,848 / 1,877 |
| Museum diagram, ms | 1,071 | 3,064 |
| Compiler comparison with warm input, ms | 173 | 274 |
| Dense graph, ms | 525 | 1,447 |
| Search, ms | 1,223 | 5,729 |
| Timeline, ms | 1,094 | 5,016 |
| Peak renderer working set, bytes | 352,993,280 | 326,897,664 |

Mobile emulated 60 ms latency, 15 Mbps down, 5 Mbps up and 2× CPU slowdown. Measurements include routing and rendering. The peak is the maximum reported by a renderer across the journey.

The search and timeline routes still consume complete indexes (3,291,190 and 2,625,035 decoded bytes including refresh). The dense graph step used eight requests and 393,665 decoded bytes after prior graph exploration. The museum step included a dense country input. Landing used three requests totaling 8,464 decoded bytes compared with 8,222 in 4.13. Preserve lazy loading. Prioritize measuring partitioned search and timeline proposals before increasing any limits.

## Reproduction and compatibility

Run from the root with a stable SDK and restored package cache.

```powershell
dotnet build World.GOV.sln -c Release
dotnet test World.GOV.sln -c Release --no-build
dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate
dotnet list World.GOV.sln package --vulnerable --include-transitive --no-restore
python scripts/engineering.py
python -B scripts/test_engineering.py
./scripts/Test-HistoryClient.ps1
./scripts/Test-AnalyzerPackage.ps1
```

Windows Release built with zero warnings and errors. All **338 tests** passed (322 application including the 15 MCP process tests, 16 analyzer, zero skipped). The initial sandbox build stopped without a diagnostic and single-node retry reported MSB4216 for the WebAssembly task host. The stock Windows SDK succeeded outside that restriction. No repository build overrides. The full catalog passed with two countries, 22 incidents and 48 registered sources. Both country checks passed individually. NuGet reported no known vulnerable packages at audit time. See release-build.log, release-trx, release-test.log, release-validate.log and release-audit.log. The generator also matched the original 5.17 logs using `--verify-run .artifacts/revision-5.17`.

The isolated dormant rehearsal used SDK 10.0.405, `scripts/Test-GovernmentRelease.ps1 -SkipTests` after separate solution runs and `scripts/Test-PortalDevServer.ps1`. Repeated initialization was idempotent. Local revision 1 restored and verified five cases and five reports. The serviced loopback server returned the shell, boot files, manifest, country and specialist deep links. No canonical installation command targeted a remote.

A separate Debian WSL build using the local SDK 10.0.404 and offline package sources passed with zero warnings and errors. All 338 tests passed with zero skips, followed by full validation of two countries, 22 incidents and 48 sources. Package auditing ran separately on Windows. See linux.log.

Debian independently restored revision 73 and verified the complete projection of 66 cases and 137 reports. Its restored SHA-256 `106fd331b169e6e183215ed556092642bc5c7b7bf2b8a7314c92162f94c3a88e` matched the Windows copy after CRLF to LF conversion in memory. Of 444 paths, 77 matched byte for byte and 365 differed only by line endings. The remaining manifest and API index differed in byte-derived publication IDs and the manifest's API checksum. Each pair agreed internally and both index checksums verified. This is equivalent content with platform-specific serialization. Retain the complete output from one build, including its own manifest. Never normalize a release in place or mix files across builds. See linux-pin.log, compare.log and compare.py.

Repeated `compile DK --at 1850-01-01`, `compile DE --at 1990-10-03`, `diff DK@1848 DK@1850` and `dependencies DK --at 1973` returned identical text per selection. Existing virtual-history regression tests and browser journeys supplement the detailed [5.3 CLI evidence](revision-5.3-implementation.md#verification).

The clean offline client and local analyzer package checks passed, including expected opt-in diagnostics. Both the clean previous and rebuilt example clients read all four raw projections, prior source export, assembled revision 73 JSON copy and 10,000-incident API. Both recognized the retained 5.15 absence. Directly reading an SDK publish directory containing compressed sidecars failed as designed. Use the [uncompressed copy procedure](../public-api.md#contract-and-traversal). The SDK's 500 pages, 1 MiB per file, 32 MiB aggregate API and depth 12 are bounds, not a 50,000-incident capacity claim.

For scale use [development fixtures](../development.md), a fresh marked minimal fixture for government and the explicit 5.5 root for matching historical comparisons. Replace local paths when reproducing. Retain the fixture marker and compare hashes before interpreting timings. Cold OS caches were not forced.

```powershell
$cli = 'src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll'
$root = '.artifacts/revision-5.5/scale-source'
$large = '.artifacts/content-lab/large-4202'
dotnet $cli content benchmark --root $root --fixture $large
node scripts/Test-McpScale.mjs src/World.GOV.Mcp/bin/Release/net10.0/World.GOV.Mcp.dll "$root/$large"
dotnet $cli content benchmark-constitutions
dotnet $cli government constitution legislation --dry-run
dotnet $cli government economy --dry-run
dotnet $cli federation benchmark --seed 4202
dotnet $cli federation multiverse --seed 4202
```

Run `content benchmark-government large` and `boundary` with the minimal fixture and its explicit root. For browser runs pass the assembled wwwroot and Chromium executable to [Test-InstitutionalPortal.mjs](../../scripts/Test-InstitutionalPortal.mjs) with WORLDGOV_BROWSER_CANONICAL_PAGES=1. Enable one focused WORLDGOV_BROWSER_ mode at a time. For engineering supply WORLDGOV_BROWSER_LEGACY_DATA pointing to 5.15 data. For scale use WORLDGOV_BROWSER_SCALE_DATA pointing at the synthetic benchmark output and repeat with WORLDGOV_BROWSER_CONSTRAINED=1.

## Section 23 exit decision

| Criterion | Result |
| --- | --- |
| Authorized phases have verification evidence | Local evidence recorded for all 18 phases. The matrix and linked phase reports cover the scoped implementations. Optional larger stress profiles remain untested. |
| Applicable regressions resolved or accepted | The identified clock, reader, allocation and test regressions have passing coverage. No maintainer risk acceptance is assumed. The known export cost and MCP contention remain explicit operating constraints. |
| Production safeguards intact | Local workflow diff preserves the gates and narrows dependency resolution. Hosted protection gaps remain open. No hosted edits. |
| Published identifiers and routes | Preserved current cases, receipt URLs, event IDs, historical rows and representative prior routes. No schema or URL migration. No claim to have tested every third-party bookmark. |
| Static hosting operational | Existing hosted deployment and manifests observed. Candidate and rollback rehearsed on loopback. Candidate deployment remains unverified. |
| Historical and fictional boundaries | Automated admission, disclosure, integrity and isolated session checks plus the targeted passage review above. Broader human editorial sign-off remains with maintainers. |
| Release and rollback documented | [Existing installations](../government-release.md#6-existing-installations-and-rollback), [local procedure](../development.md#rehearse-a-pages-release) and handoff below. |
| No unapproved production deployment | All work stayed local apart from read-only observations and dependency access. No commit, push, merge, tag, dispatch, external federation, canonical write, upload, release or deployment. |

## Maintainer handoff

1. Review the working tree including every untracked 5.17 file and this report. Review action pins and any upstream differences separately. Decide how to protect main and government-state, restrict allowed actions and require deployment review while preserving the approved bot's fast-forward path. No approval or exception is inferred. Recheck all hosted settings, current SDK servicing and dependency advisories at release time.
2. Keep the German proposal pending unless separately admitted. Review remaining source and translation questions via the editorial policy. Independently sample real mobile, another engine and assistive technology where available. Decide whether the measured search, small-file publication and concurrent review costs meet operational needs. Do not relax hard limits.
3. Before any authorized integration, select an immutable reviewed source. Rerun clean CI, the SDK and package probes, and a fresh Pages rehearsal with current and previous trusted state pins. Use an accurate fixed verification time. Keep trusted source, full archive, site inventory, successful run ID and verified rollback inputs. A change to locale bytes also requires a fresh draft review base. Keep the dated engineering record until a separate reviewed refresh.
4. Only with explicit authorization proceed through normal review and deployment. The existing installation needs no initialization or activation. Do not turn on a new gate, broaden token access, resend reports, or promote a demo. Check the actual environment decision, public manifests, expected state revision, history deep links, engineering report link, public case references and disclosures after deployment. Package distribution and external federation remain separate decisions.
5. On failure retain the last successful site. If containment is authorized, pause automation and inspect or cancel in-flight jobs separately. For a source rollback rebuild the last compatible source against the current verified archive, verify the full projection, shell and references, and obtain approval before redeployment. For state damage retain both pins, verify every object, restore separately, reconcile events and receipts and plan a reviewed forward repair. Never force-reset state or drop deduplication history. Resume only after maintainer review.

The [operations limits](../government-operations.md#actual-execution-and-publication-bounds) still govern production. Keep the 06:37 UTC schedule, 32 operations and reports, eight new cases, 64 queued messages, depth 16, 20-second checkpoints and 30 remote requests per command. Check the index and individual partitions against 900,000 encoded bytes and each partition against 8,000,000 expanded bytes. Plan capacity using the largest bucket. Future investigation should focus on measured static delivery and review costs, independent historical coverage, and hosted safeguards. No subsequent revision has started.
