# Revision 6.1 · Architecture discovery and inherited verification

13 December 2026 · [Master §§3–8](revision-6.0.md) · [Tracker and open actions](revision-6-tracker.md) · [ADR 030](../architecture/ADR-030-repository-boundaries.md) · [6.2 intake](revision-6.2-handoff.md)

## Post-5.19 verification

**Verified locally · Revision 6.1 · R6.1-docs-2 · 13 December 2026.** The [5.19 report](revision-5.19-implementation.md), [architectural handoff](revision-5.19-handoff.md) and [ADR-031](../architecture/ADR-031-portal-navigation.md) are present as local files. They supersede the missing-input finding in the original inspection below. B1 closes for this working tree. Release source selection remains B2. The 6.0 master already matched the recorded SHA-256 and was preserved byte for byte.

### What was verified

World.GOV main, origin/main and GitHub main resolve to the same c31385d commit recorded below. Intake had 18 modified files, one deletion and ten untracked files, nothing staged. The delta includes the existing discovery documents and 5.19 documentation, two UI catalogs, the portal harness, Web layout, components, pages, styling, shell, PortalNavigation and NavigationTests. The old GovernmentNavigation component is absent. No dependency, schema, authored history, government configuration, workflow or runtime contract delta. This reconciliation changes documentation only.

The non-docs input fingerprint is **`da6b61f27c0ef3cf7af08ddb8c0b7044d89ebf6b1271bf7488f7770c1ea98713`**. From the repository root take the sorted unique paths from `git ls-files --cached --others --exclude-standard`, omit missing files and the docs/ subtree, and use forward slashes. For each file concatenate its lowercase SHA-256 over checkout bytes, two spaces, path and LF. Hash the resulting UTF-8 stream with SHA-256. This includes root documentation and excludes ignored build products. Keep checkout line endings intact.

| Working inputs | Files | Bytes |
|---|---:|---:|
| All fingerprinted files | 432 | 2,750,282 |
| src | 196 | 1,223,379 |
| tests | 38 | 364,647 |
| schemas | 21 | 151,435 |
| countries | 49 | 149,797 |
| government | 71 | 141,146 |
| locales | 3 | 238,097 |

Both sibling directories were readable, empty including hidden entries and outside any Git worktree. No instructions, inherited files, repository configuration or remotes. Both now appear in the session write roots. The sandbox group ACL showed read and execute. Effective creation remains untested until authorized setup. No probes or initialization. The engine is the sole participating repository.

### Architecture and compatibility

The inventory below still applies except for navigation, source counts, workspace grants and measurements superseded here. [PortalNavigation](../../src/World.GOV.Web/Services/PortalNavigation.cs) owns the history, government and developer hierarchy. MainLayout shares it across widths and breadcrumbs. Seven links check published capabilities. The complete government menu has six groups and 24 destinations. Preserve existing historical paths even for What If. Keep the two UI languages, English fallback, technical labels and local Engineering snapshot independent of content selection. [NavigationTests](../../tests/World.GOV.Tests/NavigationTests.cs) cover route privacy, uniqueness and localized labels.

[ADR-030](../architecture/ADR-030-repository-boundaries.md) remains the proposed ownership, dependency, trust and budget decision. During future composition keep historical drafts, satire and developer commentary distinct from approved evidence. Community submissions, moderation decisions and credit events need independent provenance. Research replay metadata must not grant authority to models, technical findings or public projections. Use explicit portable configuration and pinned data. No additional repository, catalog, laboratory dependency or migration is needed for discovery. The [6.2 handoff](revision-6.2-handoff.md) records sequencing and rollback. No phase reordering is needed.

### Verification record

Used ignored local outputs under `.artifacts/61check` and retained 5.19 evidence. The sandboxed build failed without diagnostics. The authorized Windows retry ran the three root commands from AGENTS.md. Debian WSL used the same checkout bytes, including new files and excluding deleted and ignored files, in an isolated temporary directory. Restored through cached feeds with NuGet audit off, then used Release build with --no-restore and the same test and validation commands. A wrapper concatenated validate and command after the first successful Linux test run. The temporary directory expired before a standalone retry. The corrected wrapper separates those commands.

| Environment | Release warnings / errors | Application + analyzer passed | Failed / skipped | Countries / incidents / sources |
|---|---|---|---|---|
| Windows | 0 / 0 | 330 + 16 | 0 / 0 | 2 / 22 / 48 |
| Debian WSL, corrected run | 0 / 0 | 330 + 16 | 0 / 0 | 2 / 22 / 48 |

Both use SDK 10.0.404. The 330 application cases include 15 MCP process cases and eight navigation cases. The original matrix below describes the earlier 322. Two Python engineering tests passed. Windows transitive NuGet audit reported no known vulnerable packages across nine projects. Retain the existing malformed input, security, deterministic replay, archive, schema and resource regression suites. Pack migration, ledger, IPC and laboratory tests do not apply to this documentation phase.

### Recovery, publication and performance

Rechecked the retained 5.19 archive copies for 72 and 73 with the CLI sequence below and `government verify-publication --state … --data …`. Both have the counts recorded below. Fresh restored bytes matched the saved states. Use SOURCE_DATE_EPOCH=1796299200, GITHUB_REPOSITORY=Razorsixfive/World.GOV, GITHUB_REF_NAME=main and build status succeeded. This historical comparison epoch predates the last government run. Use an accurate time for any release rehearsal.

Omitting repository and branch first yielded null source metadata and changed only manifest.json and api-v1/index.json. Matching the inputs reproduced all 444 paths and SHA-256 values per pin against the 5.19 outputs, 2,089,321 bytes each. The 73 export also matched the retained site's data. The 25 and 26 saved export pairs matched at 353 files each. These two older archives were not freshly restored. No DE-REL proposal appeared in either fresh export. The 73 SDK read returned two countries and 22 non-synthetic rows after a failed implicit build was retried with a single-node Release build and --no-build. The incident page digest matches the hosted sample below.

Debian independently exported the same restored 73 input and verified the complete projection. All 444 paths matched Windows. Of these, 77 matched byte for byte and 365 matched after in-memory CRLF to LF comparison. The remaining two differed only in publicationId and the root’s apiV1Sha256. Both root-to-index and index-to-page hashes verified against each platform’s original bytes. Preserve each build intact. Never normalize in place or mix manifests. This reproduces the 5.18 platform distinction.

The retained 5.19 site measured 605 files and 18,979,288 bytes. Its stylesheet matched source. Locale data measured 247,804 bytes, catalog incidents 25,375 and timeline 7,552. Raw data grew 665 bytes per recent pin relative to the original inspection. This stays within ADR-030’s two-country trial thresholds. The [5.19 matched measurements](revision-5.19-implementation.md#interaction-measurements) remain the scale evidence. The constrained timeline took 5,052 ms versus 5,016 in 5.18 and 4,452 on quiet repeat. See R8 for search variation. No new scale or capacity claim.

Edge 159.0.4402.55 on Windows with Node 22.18 ran Test-InstitutionalPortal against the retained 5.19 verified-site on loopback with WORLDGOV_BROWSER_CANONICAL_PAGES=1. With WORLDGOV_BROWSER_NAVIGATION=1 both locales passed 16 viewports, keyboard, focus, deep links, disclosure and layout checks. Menu samples ranged from 10–31 ms in English and 11–24 ms in Danish. The full mode passed 60 route samples per language across 14 sizes, including bilingual library, postmortem, Museum and government journeys with zero failures. Landing used three responses and the map was ready at 1,013 ms. No Firefox or WebKit runner found. Physical devices and spoken accessibility remain open.

### Hosted review and exit

Read-only GitHub queries reconfirmed both branch tips, zero effective branch rules, zero repository rulesets, Actions defaults, collaborator role, Pages branch policy, bypass status, deployment ID and successful CI and Pages runs recorded below. The live build report still names c31385d and the government manifest states revision 73. The root and API index share publication ID `74e14c1fe9fd9c7b1bf2b6d55675d68cb6757e695b19dc9826be69cb0a3b96e2`. Index SHA-256 `77f393e0ac822d96d0669d5cc35578ecd86cf791ddaa236b53fe3654ec76b204` and incident hash matched the advertised values. Four mapped framework scripts passed integrity comparison. Government, history/library and engineering returned HTTP 404 with the same bytes as the root and 404 shell. Rendered production journeys and exhaustive asset verification remain open.

Local review found 19 pinned external action uses and one local reusable deployment workflow. The government job retains the master gate, default-branch check and serialization. Initialization remains separate. The publisher needs issue writes and the Pages deploy job retains main, environment and OIDC restrictions. Preserve the authorized state fast-forward path. See the [obligation register](revision-6-tracker.md) for individual risks and release decisions. No production mutation or candidate deployment. Stop at the documented 6.2 intake.

---

## Original 5.18 discovery record

The following dated observations describe R6.1-docs-1 only. Its blocker, access notes and measurements are historical.


**Locally verified on the available 5.18 source. Post-5.19 confirmation is blocked.** The checkout, local history for the expected report paths, hosted main specification directory, branch list and open PR list provided no 5.19 implementation report or navigation handoff. The [5.18 report](revision-5.18-implementation.md) describes an uncommitted candidate based on 8190503. The inspected commit contains the report and Engineering portal. Its actual tree is the basis for this assessment. See B1 before adopting a later navigation design.

## Scope and reproducibility

World.GOV main and origin/main both resolved to `c31385d15b44e7d102a3188a8d24c8589e3b61d5`, with a clean initial worktree. Origin fetch and push point to [Razorsixfive/World.GOV](https://github.com/Razorsixfive/World.GOV). The non-bare checkout and ignored artifacts were readable and local project writes succeeded. The supplied 6.0 file and saved copy had SHA-256 `fdd23330cafc450c46d13d8e830ce73a16d40908113655c6c07e6aac99302f76` before Git normalization. R6.1-docs-1 changes only the documents identified in the tracker. Tests exercise the unchanged executable source. No release or CI verification of the new documents is implied.

Both prepared directories, `../World.GOV.Content` and `../World.GOV.Experiments`, were independently listed including hidden entries. Each was empty, with no user files or instructions. Git reported no enclosing repository from either location, so neither has local configuration, branches, pins or remotes. Sandbox ACL entries allowed read and execute. Both are outside the granted write roots. No write probes, initialization, parent repository, remote setup or permission changes.

The [4.0 specification](revision-4.0.md), [dependency revision](revision-4.3.md), [4.x tracker](implementation-tracker.md), [5.0 specification](revision-5.0.md), [5.x tracker](revision-5-tracker.md) and 5.18 closeout establish intended scope and previous evidence. Current source, schemas, tests and read-only hosted observations take precedence for current status. Apply [contribution rules](../../CONTRIBUTING.md), [editorial review](../editorial-policy.md) and [maintenance guidance](../dependency-maintenance.md). No standalone SECURITY.md was found. Keep technical reports separate from the fictional register.

## Inventory and reuse

Git tree sizes from `git ls-tree -r -l HEAD` exclude metadata, ignored artifacts and checkout newline expansion. The 579 blobs total 4,271,369 bytes. Selected groups follow.

| Path | Files | Bytes |
|---|---:|---:|
| src | 196 | 1,207,167 |
| tests | 37 | 358,183 |
| schemas | 21 | 146,972 |
| countries | 49 | 147,395 |
| government | 71 | 137,066 |
| docs | 148 | 1,566,078 |

Nine solution projects build with SDK 10.0.404. Core supplies shared contracts and pure projections to Tooling, Web, CLI and Denmark.NET. Tooling uses JsonSchema.Net 9.7.1. CLI and MCP call Tooling. MCP uses ModelContextProtocol.Core 2.4.0. Static Web uses Blazor WebAssembly and private DevServer 10.0.16. The opt-in netstandard2.0 analyzer uses private Roslyn 4.11.0. Application and analyzer test projects use the xUnit tooling stack (SDK 18.12.0, xUnit 2.9.3, runner 4.0.1 across the solution). HistoryClient, the analyzer sample and country template are separate consumers. No laboratory runtime is required.

| Surface | Working implementation and constraint | Reuse |
|---|---|---|
| Admission | [ContentCatalog](../../src/World.GOV.Tooling/ContentCatalog.cs) discovers countries and solution together. One root supplies trusted schemas, country.json, sources.json, listed incidents and Markdown standards, optional history, relationships, postmortems, library, register and locales. [ContentValidator](../../src/World.GOV.Tooling/ContentValidator.cs) checks translation, evidence, dates, duplicates and references. First-row lookup does not resolve duplicate ownership. | 6.2–6.5 should separate schema authority from data selection. Preserve the marker for synthetic fixtures, scope checks, location diagnostics and full validation. |
| History | DK has the executable reference, DE a data-only manifest. Historical projection, graph, compiler, virtual changes, Museum, postmortems and Library derive from admitted inputs. Geography has separate registry validation. | 6.8–6.10 should keep one stable identity across translations, interpretations and reviews. Virtual changes have no Git authority. |
| Static delivery | [StaticSiteExporter](../../src/World.GOV.Tooling/StaticSiteExporter.cs) loads government configuration, writes route projections and verifies API output. [Core wire records](../../src/World.GOV.Core/HistoryApi.cs) expose only historical fields. The [local SDK](../public-api.md) checks uncompressed bytes. | 6.6 and 6.21 should reuse publication identity, optional features and existing deep links. Search, timeline, graph and API repeat projections for different readers. Never merge them as independent sources. |
| Authoring | [MCP](../mcp.md) process tests assert 17 default declarations and 33 with opt-in tools. Research and draft review reuse admission. DraftStorage guards paths and protected markers. | 6.7 and Studio should share validation, review base and bounded previews. Staging cannot apply, approve or publish. Future roots require explicit overlap tests before use. |
| Canonical state | GovernmentCatalog validates configuration and patterns. GovernmentEngine and GovernmentScheduler own fictional transitions and UTC scheduling. State v1 and archive v2 have separate schemas. [Operations](../government-operations.md) and [recovery](../government-release.md) preserve objects, events, public references, receipts and deduplication. | Keep contributor identity, credit ledger and awards in 6.11–6.12 independent of canonical state and citizen sessions. |
| Simulations | [Legislation and judicial review](../legislative-runtime.md), [bounded project economics](../economic-runtime.md), [citizen services](../citizen-portal.md), [sandbox](../constitutional-sandbox.md) and [federation](../federation.md) provide disposable or local demonstrations. No durable preview register, external transport or authenticated citizen identity. | 6.13–6.20 can adapt deterministic scenarios and replay behind capability discovery. Keep research traces separate from [observability](../government-observability.md), [press](../government-press.md) and admitted history. |
| Portal | MainLayout provides skip navigation, overview, history group, government and Developer links including Engineering. English source, Danish fallback paths and technical English coexist. [ADR 029](../architecture/ADR-029-engineering-portal.md) describes dated metrics. | Preserve route contracts and snapshot attribution. Do not infer the requested 5.19 visual design or current verification from the displayed 333 tests. |

## Local evidence

From the repository root on Windows run the three commands in [AGENTS.md](../../AGENTS.md). The first sandbox build returned failure with no diagnostics. The authorized retry succeeded. Debian WSL used an isolated Git archive, retained Linux SDK and local package feeds with restore auditing disabled, then the same Release gates with no second restore.

| Environment | Release build | Application + analyzer tests | Complete validation |
|---|---|---|---|
| Windows | 0 warnings, 0 errors | 322 + 16 passed, 0 failed or skipped | 2 countries, 22 incidents, 48 sources |
| Debian WSL | 0 warnings, 0 errors | 322 + 16 passed, 0 failed or skipped | Same counts |

The suites cover schema and malformed data, historical graph and compiler bounds, translation fallback, MCP process isolation, drafts and research, archive and publication compatibility, runtime replay, scheduling, federation, SDK and analyzer regressions. Two Python engineering tests passed. Windows `dotnet list World.GOV.sln package --vulnerable --include-transitive --no-restore` reported no known vulnerable packages from the configured NuGet source. This is a point-in-time result. No new behavior, schema, pack, migration, ledger or research subsystem required additional executable tests.

### Recovery and local publication

Used ignored `.artifacts/revision-6.1` for private local outputs. Exported Git archives of the cached state tip and parent to independent directories. Ran CLI `content check-canonical --archive`, `government state restore --archive … --state …` to fresh files and `export --government-state … --output … --build-status succeeded` with SOURCE_DATE_EPOCH 1797120000. No production writes.

| State | Commit | Check and restore | Raw files | Bytes |
|---|---|---|---:|---:|
| 72 | 58a8b567f0082be202cea98e58829fdd9b3eb046 | Passed | 444 | 2,088,656 |
| 73 | 46396381a3fe442f7bbff202406fc24c903c3733 | Passed | 444 | 2,088,656 |

Each check reported 66 cases, 137 reports, 137 decisions, 66 public references, 44 receipts and zero pending. A second 73 export took 2.15 s including CLI startup and matched all 444 relative paths and SHA-256 digests. HistoryClient with `read` accepted the raw 73 output (non-synthetic, two countries, 22 rows). A directory-only invocation printed usage. The 307-byte index references one 7,108-byte incident page. Catalog incidents and timeline measured 25,375 and 7,552 bytes. The largest raw file was locales/index.json at 247,180 bytes.

A local Release Web build from the clean archive produced a historical-only site. The initial browser harness required populated government pages and stopped on an empty page list. Reused the static runtime, replaced the data tree in a separate assembly with raw 73 output, set the Pages base, excluded stale compressed shells and copied index to 404. This local layout totals 605 files and 18,964,963 bytes. It omits data compression sidecars, so comparison with the 5.18 compressed 1,491-file assembly would be misleading.

Ran [Test-InstitutionalPortal](../../scripts/Test-InstitutionalPortal.mjs) on loopback with WORLDGOV_BROWSER_CANONICAL_PAGES=1. Edge 159.0.4402.55 on Windows passed 60 route samples per locale across 14 sizes, including bilingual Museum, library, postmortems and government journeys, keyboard navigation and narrow layout checks. Landing used three responses (547 ms to headers), map ready at 1,008 ms. Chrome 142.0.7444.162 with WORLDGOV_BROWSER_CITIZEN=1 passed English and Danish citizen isolation, navigation, fallback and resource checks at 14 sizes. Both use Chromium. No independent engine, physical device, screen reader or comprehensive accessibility certification.

### Limits and comparison

[Development profiles](../development.md), Test-McpScale, government benchmarks, portal scale mode and engineering.py provide repeatable probes. The 5.18 matched seed 4202 large fixture measured 12,006 files and 75,639,243 bytes at 200 countries and 10,000 incidents. That historical measurement and archive 25/26 results were not rerun. No performance change claimed. Preserve API limits of 100 rows per page, 500 pages, 1 MiB per file, 32 MiB aggregate and depth 12. Graph caps are depth 4, 24 nodes and 256 inspected edges. MCP limits include 64 KiB frames, 24 KiB results, 25 rows, 45 seconds, 8 KiB per draft record, 16 records and 48 KiB per batch. See ADR 030 for trial budgets.

## Hosted evidence on 13 December

Read-only GitHub checks found successful [CI](https://github.com/Razorsixfive/World.GOV/actions/runs/49040719660) and [Pages](https://github.com/Razorsixfive/World.GOV/actions/runs/49040719562) runs on the inspected commit. Deployment 8503946138 created 12 December at 23:36:18 UTC reported success. The [live report](https://razorsixfive.github.io/World.GOV/data/build-report.json) identified the same commit, and government manifest revision 73 agreed with the hosted state tip. This updates the deployment uncertainty recorded in 5.18.

The [root manifest](https://razorsixfive.github.io/World.GOV/data/manifest.json) matched the [API index](https://razorsixfive.github.io/World.GOV/data/api-v1/index.json) hash and publication ID. The sole page matched its advertised SHA-256 and local export, `323c5f19f2aab1e5dc9583b30e0e147b3f002c06cd71f0bb6193ddb7466999e9`. The v1 projection excludes private and fictional state. Root and 404.html returned identical shells. Direct government and history/library requests returned HTTP 404 with that same fallback body. Four fingerprinted framework JS assets matched the import map integrity values. The four unversioned aliases returned HTML 404 responses when requested directly. Use mapped URLs. These HTTP checks do not prove full production rendering or artifact integrity.

Branch APIs reported both branches unprotected and an empty ruleset list. Actions allowed all, SHA enforcement off, default token read, PR approval disabled. External workflow actions inspected were SHA-pinned. Pages had a main policy, admin bypass and no visible reviewer gate. The collaborator listing showed one administrator. [H1–H7 and P2](revision-6-tracker.md) retain the operational risks and verification steps. No hosted edits, workflow dispatch, deployment, merge or commit. Stop here pending baseline reconciliation and separate phase authorization.
