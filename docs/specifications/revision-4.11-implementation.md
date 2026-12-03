# Revision 4.11 implementation report

**Increment** · Phase 7, Comprehensive Scalability Verification, 3 December 2026. [Master specification §13](revision-4.0.md#13-large-scale-stress-testing) · [Continuation specification §14](revision-4.3.md#14-large-scale-stress-testing) · [Scope and acceptance](revision-4.11-handoff.md)

**Source baseline** · `0179c556acd1afd1c77f296e7867036882f12311` on `main`, with the locally verified Revisions 4.8–4.10 included from the working tree. The baseline copy was captured before source edits. The SHA-256 of its sorted source inventory file is `965fdd4fb3e080103fdf5bcecd4ae7ff5fbc04eb84e7b6d356ca706a318ed3d7`. [Revision 4.10 report](revision-4.10-implementation.md)

**Status** · Implemented and locally verified on Windows and Debian. Revision 4.12 is prepared at its handoff. [Implementation tracker](implementation-tracker.md)

## What changed

- The seed 4202 scale fixture now gives three quarters of its countries two evidence-backed periods and a transition. The remaining countries exercise possible or absent coverage. Shared country membership, incident relations, evidence links, exact and imprecise dates, locale coverage and the two registry assets use the existing contracts. The standalone content benchmark times the search and timeline builders, as-of projection, and a complete validation pass containing one injected duplicate ID.
- The government benchmark uses seed 4202 to vary case, report, decision, pending-event, agency and receipt counts. It loads a marked minimal catalog, reuses the real archive codec, state schema, scheduler and publication verifier, and checks pager partitions. Reviewed constitutional scenarios are measured separately with an increasing background of synthetic cases and with receipt replay. The federation benchmark uses the existing pair creation, in-memory inventories and review path to exercise both directions at their configured limit.
- Archive validation indexes case, audit, event and report membership. Archive packing groups the latest audit date by case. Publication groups activity, approved reports, receipts, observations and related cases. The related-case lookup keeps the existing global date and ID order, including ties and overlapping policies. The existing public approval and filtering rules govern every row.
- The browser harness measures data requests and bytes by route, including the publication manifest refresh, registry index and geometry, and government paging. The stdio harness measures bounded MCP lookup and review, including a same-size edit with the prior modification time restored.
- Draft review uses the file check performed by each content read instead of performing a second existence probe. The snapshot still checks byte digests, directories and optional paths. Scoped incident loading uses the same path check for presence and access.

The increment uses the existing versioned input and publication contracts. It adds opt-in local benchmark entry points, with the deployment and lifecycle of the Roslyn package, federation and MCP recorded in their preceding reports. The .NET 10 dependency baseline and the coordinated DevServer 11.0.0 work for PR #23 carry forward. [Analyzer package](revision-4.10-implementation.md) · [Dependency maintenance](../dependency-maintenance.md)

## Reproducing the evidence

Use the [development commands](../development.md#generate-inspect-and-benchmark) from a fresh source copy. Run the existing CLI with `content generate <profile> --seed 4202`, `content validate-fixture --fixture <path>` and three fresh invocations of `content benchmark --fixture <path>` for each historical size. Each invocation records the first and same-process warm passes. The export fixed time for synthetic fixtures is 1 January 2026 at 00:00 UTC. Keep hashes as sorted lines of lowercase SHA-256, two spaces, and the relative path with forward slashes and LF terminators. Hash the resulting list for each fixture and dataset tree. Use the same input directory when comparing algorithms across revisions.

Use `content benchmark-government <workload> --fixture <minimal-path>`, `content benchmark-constitutions` and `federation benchmark --seed 4202` for the independent runtime checks. For stdio, run `node scripts/Test-McpScale.mjs <Release-MCP-DLL> <fixture>`. For browser delivery, publish the Blazor shell to an ignored local directory and use `WORLDGOV_BROWSER_SCALE_DATA` with that harness and the previously generated exports. Set `WORLDGOV_BROWSER_CONSTRAINED=1` for mobile. See the [complete commands](../development.md#measure-government-archives-federation-and-mcp).

Measurements used Windows 11 x64 build 26100 on an AMD Ryzen 5 5600H with 12 logical processors. Debian 13.2 x64 ran under WSL with eight logical processors. Tools were .NET SDK 10.0.404, runtime 10.0.15, Node.js 22.18.0 and headless Edge 158.0.4370.45. Browser JSON was served uncompressed on loopback. A first browser document starts with a fresh Chromium profile. The warm reload can use the normal browser cache, with a fresh request for the manifest. The same-process CLI passes include JIT and filesystem cache effects. OS caches and workstation load varied, so timings and peak working sets describe the recorded runs. Raw measurements, hashes, stdout and local rehearsals are under ignored `.artifacts/revision-4.11`.

## Historical catalog

The unchanged Revision 4.10 harness ran first on small (10 countries, 100 incidents), medium (50, 1,000) and large (200, 10,000). Its warm median catalog load was 127 ms, 896 ms and 6.52 s respectively. On the large load, median JSON file reads were 2.31 s, schema evaluation 1.49 s, parse 89 ms, deserialization 228 ms and index construction 37 ms. The large baseline exported 44,455,079 bytes, including 4,622 landing data bytes. Reference resolution covered 32,000 edges and country/timeline membership covered 12,000 rows. File I/O and schemas dominate index lookups at this scale.

The final CLI re-exported the original fixtures with identical files in both passes. Fresh fixtures then added 8, 38 and 150 history sidecars respectively. A year query and an exact-date query for every country exercise ambiguity, as-of cutoff, evidence and uncovered states. The large warm pass retained 32,000 resolved edges, 12,000 memberships, 5,000 category matches and 400 date-range matches. Its 400 as-of projections include 100 coverage gaps. Warm median reference resolution took 13 ms, category and date filtering about 2 ms each, search and timeline index construction 31 and 80 ms, and as-of projection 12 ms. An extra validity pass detected the injected duplicate ID in 86 ms.

| Fixture | Generation ms, one run | First load ms, median | Warm load ms, median [range] | Warm export ms, median | Output bytes | Landing data bytes |
|---|---:|---:|---:|---:|---:|---:|
| Small | 904 | 1,058 | 349 [344–500] | 259 | 527,634 | 2,596 |
| Medium | 3,165 | 2,942 | 1,669 [1,558–1,718] | 644 | 4,660,735 | 3,964 |
| Large | 15,368 | 11,363 | 8,829 [8,733–16,855] | 2,223 | 44,835,629 | 8,222 |

Final timing samples include the larger sidecar set and other local verification activity. Large warm peak working sets were 170–185 MiB on Windows. The Debian native-filesystem confirmation matched all 10,775 fixture input hashes and the large projection digest `41b440496f83dbefb7b0ee44bb9d6404d15bd7bd8e36a5f1fcbd0163e16fd5ee`, with 1.88 s warm loading and 0.91 s warm export. Each set of Windows first and warm passes produced identical exports from its fixture. The large fixture and export inventory SHA-256 digests were `08411354a1dcdbb2dc8718bb23e829b841cab16655a769e28d76e8260dfd70b7` and `3bac5d86db399c69935281d049f49fe37c9929c4603753f98ef7ce36db93bfdd` respectively.

## Browser and geography

Desktop runs use 1440 × 900. Mobile runs use 390 × 844, 60 ms latency, 15 Mbps down, 5 Mbps up and 2× CPU slowdown. The initial three datasets are `manifest.json`, `locales/index.json` and `catalog/landing.json`. Every SPA route revalidates the manifest. Directory navigation adds the compact country index. Opening a country adds only its own incident partition with the already loaded country index. The registry requests its own index and geometry without fetching history, timeline or search. The government page checks request one bounded registry page at a time.

The large catalog's directory, country, incident and historical state routes transferred 61,361, 104,462, 116,447 and 9,660 data bytes respectively, including the manifest. Search and timeline transferred 3,291,548 and 2,625,393 bytes. Their incident and date filters made no data requests. An unselected registry required three data requests and 37,093 decoded bytes including the manifest. Selecting the list-only QAB area then read its optional history sidecar without fetching geometry again.

Three fresh browser profiles ran per size and viewport on each build. The table shows median meaningful landing, search and timeline time in milliseconds. One warm landing data request went to the network while the other two used the HTTP cache. The final large run decoded 8,222 bytes of landing data, transferred 9,122 bytes on first load and transferred 6,847 on warm reload. Final large renderer peak was 227–246 MiB across profiles.

| Profile | Baseline first / warm landing | Final first / warm landing | Final search / timeline |
|---|---:|---:|---:|
| Small desktop | 1,483 / 750 | 1,748 / 1,107 | 184 / 161 |
| Small mobile | 7,297 / 1,410 | 10,449 / 4,031 | 440 / 467 |
| Large desktop | 1,419 / 810 | 1,649 / 1,049 | 1,377 / 1,115 |
| Large mobile | 7,995 / 1,979 | 9,200 / 2,673 | 7,262 / 7,872 |

Search and timelines load their complete route indexes at this size. On final large mobile runs they took 6.49–7.72 s and 5.44–8.69 s. The browser data counts distinguish this cost from Blazor startup and keep it outside the landing and directory routes.

In the large government export, the first Cases route loaded five datasets and 105,560 decoded bytes, including shared government metadata. The first Reports route reused that metadata and loaded three datasets and 28,500 decoded bytes. Each next page fetched one file, 85,402 bytes for cases and 24,502 for reports. Desktop median first and next page times were 480/169 ms for Cases and 138/123 ms for Reports. Constrained-mobile medians were 1,411/347 ms and 460/167 ms respectively.

## Government archives and constitutional runtime

The eight workloads below count generated records before addition of the constitutional case, signed decision and private report. The three base fixture agencies are present in every workload.

The existing historical benchmark also round-trips the three-event synthetic intelligence scenario, including its findings and cross-office provenance. The archive workloads measure record growth independently of that scenario.

| Workload | Cases | Reports | Audit | Pending | Added agencies | Publication receipts |
|---|---:|---:|---:|---:|---:|---:|
| Minimal | 8 | 8 | 8 | 1 | 1 | 4 |
| Cases | 1,600 | 8 | 8 | 1 | 1 | 4 |
| Reports | 8 | 3,200 | 8 | 1 | 1 | 4 |
| Audit | 8 | 8 | 4,800 | 1 | 1 | 4 |
| Pending | 8 | 8 | 8 | 64 | 1 | 4 |
| Agencies | 8 | 8 | 8 | 1 | 24 | 4 |
| Receipts | 8 | 512 | 8 | 1 | 1 | 512 |
| Large | 1,600 | 3,200 | 4,800 | 48 | 24 | 512 |

The large workload retained 800 active and 801 archived cases, eight parts, 6,529,026 serialized state bytes (LF) and 16,210,808 static publication bytes. The index used 198,204 bytes. The largest encoded and expanded parts used 76,000 and 683,381 bytes. The scheduler ran eight operations on each of the first two ticks at the same UTC instant, taking the next eligible schedules in order because the fixture has 24. With one eligible agency the offset-equivalent retry ran zero operations. A full future pending queue ran zero operations and left the queue bounded.

The matched large archive comparison used three fresh processes per build, each with a first and a warm pass. Values are median milliseconds with the warm range in brackets.

| Stage | Before first | After first | Before warm | After warm |
|---|---:|---:|---:|---:|
| Semantic state validation | 237 | 23 | 88 [85–124] | 4.8 [4.7–5.3] |
| Archive pack | 573 | 237 | 246 [217–269] | 102 [97–121] |
| Archive unpack, schema and semantic checks | 814 | 901 | 555 [538–659] | 656 [466–967] |
| Scheduler tick | 837 | 260 | 349 [329–426] | 99 [78–430] |
| Government projection | 18,784 | 179 | 22,570 [14,944–22,872] | 75 [41–193] |
| Full synthetic export | 25,373 | 9,218 | 30,030 [20,996–35,729] | 8,088 [6,323–11,823] |
| Complete publication verification | 21,391 | 4,452 | 26,046 [18,106–41,350] | 3,350 [3,051–5,585] |
| Read and check every registry page | 26 | 25 | 22 [21–31] | 25 [22–39] |

Warm serialization took 18 ms, the state schema check 398 ms and content hashes about 1.2 ms. Peak working set on the large warm passes was 379–392 MiB before and 301–410 MiB after. One archive index timer spanned a roughly 13.5-hour workstation interruption. The interrupted index timer is retained in the raw log and excluded from performance interpretation. Validation and projection improved through indexed lookups. The archive still reads and validates the whole state, and writing thousands of detail files dominates the final export.

For each workload the stored package, restored state, projection and final export hashes matched the corresponding pre-change pass. The large Windows archive index digest was `7a14c49865336d119e9597dc37ddd5cdb24b376755dfb872437c9f1b36e54ccf` and the restored state digest was `e2af23e133680770931f38f197008ba621d9c748c32b50722c0eeb1d2bfe8182`. The two archive and publication paths preserve ordering and permissions on both platforms.

The boundary rehearsal rejected an oversized index, a ninth part, and encoded and expanded partitions beyond their limits. An oversized backup left the previous index and immutable objects byte-identical and restorable. The current storage caps are 900,000 bytes for the index and each encoded part, 8,000,000 expanded bytes per part, and eight parts. [Archive planning](../government-operations.md#archive-capacity-planning)

The five reviewed constitutional scenarios produced the same 38 receipts for 0, 400 and 1,600 background cases. Windows warm execution medians across three processes were 86, 190 and 544 ms after the change, compared with 133, 263 and 1,173 ms before. Warm receipt verification at 1,600 cases fell from 74 ms (29–81) to 20 ms (15–23). The retained receipt digest was `38727c72059876aab8aa08299447854c3652c56574e473fa3bd433b60b87c709` across sizes, revisions and platforms.

## Federation

The benchmark opens fresh paired local inventories in each sample, establishes explicit bilateral consent, delivers a statement, replays its exact bytes and fills both 16-message directions. Additional sends reject at capacity. Reserved suspension and withdrawal still complete, and an exact replay retains the earlier receipt. The final inventories contain 17 and 19 receipts, 16 private operations per participant and zero approved public reports, pending events and outbox records. Statement and withdrawal messages are 334 and 301 bytes. [Protocol and scope](../federation.md)

Four pairs ran per platform in one fresh process. Windows first setup, consent and first delivery took 358, 79 and 221 ms. Across the next three pairs they took 16–29, 24–30 and 0.9–1.4 ms. Warm replay took 0.24–0.48 ms, filling both directions took 79–129 ms, and suspension plus withdrawal took 1.4–2.4 ms. Peak Windows working set ranged from 53 to 58 MiB. Debian reproduced the normalized demonstration transcript and the same benchmark receipt hash `973085d1e8dd9184de9e0b97bbefdaa0f2519eadf8c451fb82b4b44ffd34b4c3`.

## MCP

The benchmark records the MCP handshake separately from the first catalog read and the first draft review. Each subprocess runs 12 repeated lookup and search samples per operation and three reviews for each validation and preview combination. The typical batch contains three related incident, source and standard drafts. The maximum batch selects 16 standards totaling 48 KiB of record JSON. A 17th record returns `batch_limit`, and the concurrent pair yields one completed review and one `workspace_busy` result. In the small fixture copy a same-size edit with restored modification time returns `base_changed` in the running process, while discovery follows its documented per-process snapshot. Restart loads the updated title and draft base.

Warm review reads and hashes the scoped authored inputs to detect edits. The bridge takes one workspace operation at a time with a 45-second work deadline. Discovery limits pages to 25 rows and offsets to 65,536. The scope caps a read at 1 MiB per file, 64 MiB total and 65,536 filesystem operations. Transport and result limits are 24 KiB of structured data, 64 KiB per frame, 8,192 frames and 16 MiB of input per connection. [MCP operational limits](../mcp.md)

The validation request and response for the typical batch used 396 and 2,168 wire bytes. A maximum preview used 1,214 and 21,924 wire bytes. The two builds observed the same base revisions and wire sizes on the original small and medium fixtures. Medium warm typical validation medians were 1.74 s before and 1.31 s after. Maximum preview medians were 1.72 s before and 1.33 s after. Small warm typical validation was 251 ms before and 305 ms after, with individual final timings from 253 to 1,267 ms during other local verification. Report timings describe these run conditions.

The final large fixture completed three fresh-process samples. Initialize took a median 458 ms (436–841). The first catalog read took 15.60 s (8.71–21.24) and the first draft review took 19.94 s (15.47–21.90). The median lookup was 1.28 ms. Shallow incident search and offset 9,990 took 12.04 and 11.44 ms, with 7,490 and 7,206 typical response bytes. Warm typical validation took 6.63 s (4.91–7.62) and maximum preview took 6.32 s (4.93–9.87). Peak child working set ranged from 182 to 263 MiB. Both early and deep pages returned ten stable rows and the deep page ended pagination.

An earlier large run under contention returned the server's `work_limit` on first review. A sandboxed retest also hit the client watchdog. The final Windows stdio run completed the full matrix. Warm review still scales with authored file reads and remains sensitive to filesystem load. The server continues checking bytes for each authored base and uses the existing limits.

## Regression and production compatibility

| Check | Evidence |
|---|---|
| Release restore, build, tests and authored validation | Windows and Debian built with zero warnings and errors. Each passed all 237 tests, including 221 application and 16 analyzer tests. Full validation accepted 2 countries, 21 incidents and 46 registered sources. |
| Targeted regressions | The medium fixture checks shared references and transition evidence. A projection test checks the top ten across overlapping policy groups, date ties, case-sensitive policy IDs and private case exclusion. The MCP recheck test covers removal, identical-byte restoration and the addition of a previously absent sidecar. Existing tests cover UTC keys, recovery, provenance, approvals, constitutional receipts, MCP admission and the prior browser dataset contracts. |
| Local analyzer package | Windows and Debian passed the existing local-only feed, package inspection and clean consumer rehearsal. |
| Windows Pages and loopback | The development server served the direct country and registry routes and both geography assets. Both local Pages projections passed `government verify-publication` under `/World.GOV/` with matching fallback shells and no analyzer, MCP, federation or DevServer runtime files. The dormant local release rehearsal verified idempotent initialization, backup, restore and projection. |
| Debian Pages and loopback | The direct routes and registry assets passed the same HTTP smoke test. The complete canonical Pages projection and matching fallback passed under `/World.GOV/`. The repeat build used the SDK's standard Blazor publish path without optional WebAssembly workload optimization. |
| Bilingual Pages regression | Headless Edge checked 45 route samples at 14 sizes in English and Danish. Additional checks covered direct links, touch emulation, keyboard and accessibility behavior, filter and pager handling, failed loading and recovery, English Developer fallback and the Revision 4.4 and pre-sidecar exports. |
| Workflow safeguards | The workflow linter, JavaScript syntax checks and Git whitespace checks passed. Synthetic inputs retain the existing explicit marker and the authored validation, normal export and government command input guards. The 391 other source files matched the initial inventory hashes, covering workflow files, schedules, runtime settings, schemas and archive endpoints. All nine branch, tracking and tag refs matched. |

On 3 December 2026, a read-only public ref query observed `cbc615fef837969012c798f4f61dde2b173bc6dd` (revision 20). Its previous checkpoint was `8506cb128890d617297cae25170b7770b11e5f1f` (revision 19). Both copies contain 38 cases and public references, 85 reports and decisions, four pending events and four publication receipts. Windows checked the local archive paths against the pinned Git object IDs with Git text normalization. Both platforms preserved all 29 file hashes in each archive and matched all 250 fixed-time publication files against their respective Revision 4.10 artifacts. The fixed-time comparison used 2 December 2026 at 12:00 UTC. [Revision 20 snapshot](https://github.com/Razorsixfive/World.GOV/tree/cbc615fef837969012c798f4f61dde2b173bc6dd) · [Revision 19 snapshot](https://github.com/Razorsixfive/World.GOV/tree/8506cb128890d617297cae25170b7770b11e5f1f)

## Continuation and authorization

The README, changelog, development guide, operating guide and tracker link the verification, its local commands and capacity limits. Physical mobile and non-Chromium testing require suitable devices or browsers. The optional 200-country, 50,000-incident extreme profile was outside the measured workload. The large profile already exercises growth at the targeted 10,000 incidents. The checks use local tooling, with large runs opt-in and ordinary CI scope unchanged.

The [Revision 4.12 handoff](revision-4.12-handoff.md) starts at a clean release candidate rehearsal, then covers integration, security and community readiness. Phase 8 implementation begins in a separately authorized increment. Commit, push, merge, publishing, live workflows and canonical state writes require explicit maintainer authorization.

**Suggested commit** · `perf(tooling): verify scale and index government publication`
