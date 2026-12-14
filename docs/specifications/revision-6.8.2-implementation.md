# Revision 6.8.2 · Engineering dashboard

14 December 2026 · [ADR 041](../architecture/ADR-041-engineering-observations.md) · [Methods](../engineering/README.md) · [Handoff](revision-6.10-handoff.md)

## Chromium startup regression

Follow-up on 14 December 2026 within 6.8.2, after the inventory work. The development line remains 6.9. Inspected [CI build 151880196705](https://github.com/Razorsixfive/World.GOV/actions/runs/49353306800/job/151880196705) and [Pages build 151880198094](https://github.com/Razorsixfive/World.GOV/actions/runs/49353306772/job/151880198094) at f9d8f6fc0227e34c4322ff661a65750c9cb19555. Both used Ubuntu 26.04 image 20261129.15.1 and Node 24.22.3. Both verified the ZIP and died with an unhandled socket read ECONNRESET roughly three seconds later. Neither reached the finalized probe. The old harness discarded stderr and listened only for process exit. The hosted logs contain no browser exit signal or fatal message. No hosted sandbox setting was measured.

### Reproduction and correction

On Debian 13 under WSL2 as a non-root user, the first native dependency check found missing libraries. After staging them privately, Node 24.22.3 and the exact SHA-256 verified Linux Chrome Headless Shell 159.0.8154.59 passed the original script with its sandbox. Denying only user namespace creation to a temporary browser child reproduced Chromium's fatal “No usable sandbox!” and the original unhandled ECONNRESET. Chromium needs user namespaces for this sandbox and the downloaded shell lacks a setuid helper. The [Chromium Ubuntu guidance](https://chromium.googlesource.com/chromium/src/+/main/docs/security/apparmor-userns-restrictions.md) explains why an executable outside the installed Chrome profile can fail. This is the reproduced cause and leading hosted explanation. The two logs alone cannot distinguish every cause of early process death.

The [Linux gate](../../scripts/verify-engineering-browser.sh) now pins the Node version, verifies dependencies, checks the binary and CDP versions and retains the original Chrome digest. On a restricted GitHub-hosted Linux runner only, a transient AppArmor rule permits user namespaces for one verified, root-owned executable. It is removed at step exit. Chromium runs as the ordinary user. No global setting, persistent policy, browser security flag or workflow permission changes. The [pipe implementation](../../scripts/BrowserPipe.mjs) verifies readiness, rejects outstanding commands, classifies bounded stderr and requires successful shutdown before emitting results. A failed second pass revokes the staged success. Canonical verification remains after both probes and before upload.

### Local evidence and remaining check

Dirty Windows candidate on f9d8f6f, SDK Release build with zero warnings and errors, 424 application and 17 analyzer-suite passes. Authored validation covered 2 countries, 22 incidents and 48 registered sources. Development server smoke passed. All 29 Python checks and 12 Node pipe checks passed locally. Windows Node 22.18.0 and headless Chrome 142.0.7444.162 exercised the portal. The negative Linux test reported a sandbox diagnosis and SIGTRAP with no result. The profile parsed with AppArmor 4.1 in offline mode. It was never loaded on the local host.

An initial rehearsal rejected a mismatched manifest. Rebuilt in an empty staging directory. The Linux shell gate passed both probes against the fresh reference preview at publication `9658323edeedda0339cec6d7f6ba7e1938945894c5cee7c4e907c6cae65a99db`, dirty fingerprint `3f6bccc063613c255d79f000b3b5c2b15627c79d1af126a26194932a6ad3e7d1` before documentation closeout. First observation 18:17:39 UTC. Each pass exercised English and Danish at 14 sizes, 14 keyboard disclosures, accessibility tree and 53 static URL paths with zero JS errors. This preview had no verification receipt. Its Linux browser result is independent of the Windows test-host observations.

Still required on an authorized future GitHub-hosted run: observe Ubuntu policy detection, any transient profile load and cleanup, candidate and final browser results, and the independent canonical Pages check when applicable. Neither a hosted pass nor deployment is claimed. No dispatch, release, upload or repository setting change. The earlier acceptance records below retain their original scope.

## Scope and baseline

Started from a clean World.GOV 838d23360e18bad16b769ebc9905a5247101b610 with Revision 6.9 Content Studio already committed. Keep 6.9 as the development revision and 6.10 at intake. No laboratory code, new grants, schedule, hosted changes or production operations. Content remained at 47db485413cd8be3376a1e21401e7f2906f680c2. The optional Experiments directory had no entries.

Extended the route-specific v1 contracts, private verification collector, bilingual page and existing workflows. Added separate build, test, validation, browser, coverage, deployment and source status. The previous host parser could display 11.0.0 beside SDK 10.0.405 without observing either executing process. Runtime probes replace that assumption. Source and coverage denominators remain independent.

Reconstructed three Git inventories from original blobs at commit UTC. Production/test counts were 22,255/10,079 at 29fa333, 22,900/10,238 at 4c4c105 and 23,516/10,464 at 838d233. No tests inferred. Checked the 6.8.1 archive against the original report on dirty 29fa333. Retained both original 5.16 records. Classified 19 external workflow references as SHA-pinned, excluding one local reusable workflow. This inventory provides no vulnerability assessment.

## Inventory refinement within 6.8.2

The follow-up audit used the same 6.9 base. The private file ledger for dirty fingerprint `f60b564f3e1952fae3e78c2349072a115d06f6d1fddf7cf652ed93696a4b2aee` counted 665 checkout files and 5,130,585 bytes before documentation closeout. An independent Git path listing, raw byte sums and physical line recount matched the ledger. Only 247 files contributed to source. Documentation edits change the fingerprint and checkout bytes. Use [the audit procedure](../engineering/README.md#checkout-accounting) for current values.

| Language | Production | Tests | Files |
|---|---:|---:|---:|
| C# | 15,704 | 7,598 | 176 |
| Razor | 6,326 | 0 | 58 |
| CSS | 695 | 0 | 2 |
| HTML | 30 | 0 | 1 |
| JavaScript | 202 | 2,350 | 4 |
| PowerShell | 0 | 368 | 4 |
| Python | 0 | 353 | 2 |
| **Total** | **22,957** | **10,669** | **247** |

The denominator is 33,626 lines. Nine solution projects account for 22,957 production and 7,584 test lines. Shared tests contribute 3,085, including the linked test runtime probe once. The JavaScript production total was correct. studio.js contributes 17 and territorial-map.js 185. Test-InstitutionalPortal.mjs grew from 2,121 to 2,146 with the new checks. Test-McpScale.mjs contributes 204. geography/build-reference.mjs adds 33 to automation only. HTML was previously omitted. Shell, batch, workflow and shared tooling now have explicit automation accounting. Examples, samples and templates remain outside production. No TypeScript source was present.

All three legacy reconstructions reproduced their admitted records exactly. Legacy and checkout-2 counts have different scopes. The reader rejects inconsistent language, project and file aggregates. The staged site has its own file and byte observation independent of repository size.

The receipt-free Chromium preview passed both languages at 14 sizes, including 14 keyboard disclosures, numeric and percentage checks, invalid totals, legacy evidence, accessibility tree and no horizontal overflow. It recorded three route data reads per locale, 53 static URL paths and zero JS errors. The local development server smoke test and 28 Python tests passed, including 21 engineering checks. Local coverage opt-out is explicit. Hosted verification retains its coverage requirement. No hosted execution or deployment.

The refined Windows Release build passed with zero warnings and errors. The full ordinary solution run passed 424 application tests and 17 analyzer-suite tests. Authored validation passed for two countries, 22 incidents and 48 registered sources. The earlier acceptance fingerprint and coverage table below identify the initial dashboard candidate only.

## Local verification

Windows Release and ordinary full tests passed. A first compile caught a Razor delimiter error. Corrected before acceptance. The initial coverage probe showed VSTest could merge attachments across hosts. The reducer accepts merged or disjoint reports and rejects repeated modules. The Windows sandbox blocked the hard-link test and service discovery, so the full checks used the host. The first Chromium pass exercised missing optional observations. Development server deep links and static assets passed. Studio passed the existing bilingual 12-width journey.

A separate reviewed DE export (selection f19b46497ef6797d231ebc701946ad8cabba1bd410a70987a848d87666e384e4) selected Content 1.0.0. Five external incidents and ten external sources were included once within 22 and 48. Reference selection included no external records. With SOURCE_DATE_EPOCH=1797206400 an isolated five-case, five-report demonstration matched all 124 ordinary files against the control. Only the two engineering files and Studio projection were additional.

An optional minimal synthetic probe on dirty 838d233 (fingerprint 88f2f49b7f1dff31f9b47d98844dbcdd6a3431f821ef55d8c73bd3d17c859188) used seed 682 and two countries, ten incidents, 13 edges. On Windows x64, SDK 10.0.404, runtime 10.0.15 and 12 logical processors, first/warm load took 383/106 ms, export 375/200 ms, peak process bytes 75,075,584/81,190,912. Each emitted 78 files and 151,069 bytes. This was a script exercise during other verification work. No admission, new large measurement or comparison with 5.16.

## Acceptance candidate

Verified dirty worktree `89e4c82e1f4d838225bad0d87c77f4f3d04b6fb2ecf680ff93508b63ac23ae8a` on 838d233 at 17:19:32 UTC before these closeout documents. SDK 10.0.404, net10.0 Web target, MSBuild and both test hosts 10.0.15, Windows AMD64, 12 logical processors. Zero warnings and errors. 424 application passes including 16 MCP process tests, plus 17 analyzer-suite passes. Each suite includes one host observation. Zero failures or skips. Authored validation passed for two countries, 22 incidents and 48 registered sources. All 15 engineering Python checks passed.

| Test-host assembly | Covered lines | Taken branches |
|---|---:|---:|
| Denmark.NET | 30/31 | 15/20 |
| Analyzers | 41/41 | 28/28 |
| CLI | 199/791 | 271/1,039 |
| Core | 1,320/1,357 | 1,677/1,998 |
| Tooling | 5,106/5,801 | 5,463/6,803 |
| Web | 1,318/4,242 | 1,878/5,549 |
| **Total** | **8,014/12,263 (65.4%)** | **9,332/15,437 (60.5%)** |

The test-host scope excludes child processes, including MCP. No browser coverage or whole-system percentage. No private reports admitted.

Local Pages demonstration publication `f0e6a4ff816bc9314ed40a8a99aa1b9a32cd65301e6d1c453cde15bdf7d5fcc1`. Repeated candidate evidence SHA-256 `9a8f1a88d32acf75a06c7776641941cd86ce504a021326310e0eddda266609d9`. Chromium 142.0.7444.162 passed before and after embedding the 17:19:57 UTC observation. Final projection 6,067 bytes. English and Danish each exercised 14 emulated sizes, three route data requests and 13 keyboard disclosures. 53 static URL paths, zero JavaScript errors. Checks included coverage totals, accessible headings and disclosure state, offline expansion, old shape, missing and malformed data, pending build-only evidence, stale failure, failed deployment, escaping and recovery. Final government verification accepted five cases and five reports. The SDK reported that optional wasm-tools optimizations were unavailable.

## Outstanding at initial acceptance

Both workflow YAML files parsed locally. Verified the pinned Linux archive digest and executable entry, without executing the Linux binary. No hosted CI or Pages action, independent live observation, dependency audit, large benchmark, cross-platform repeat, Firefox, WebKit, spoken output or physical-device result is claimed. The [6.9 register](revision-6-tracker.md#69-obligation-review--14-december-2026) carries forward, including prior recovery, platform, security and scale obligations. Repeat verification on a selected clean candidate. No release, commit, push or deployment.
