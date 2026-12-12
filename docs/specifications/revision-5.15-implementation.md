# Revision 5.15. International Federation and World.GOV Multiverse

**Implemented and verified locally, 12 December 2026** · [Master section 20](revision-5.0.md#20-revision-515--international-federation-and-worldgov-multiverse) · [Intake](revision-5.15-handoff.md) · [Tracker](revision-5-tracker.md)

Started at `6a4af40ee5316467da34fcd97d9c3bb3facacaa6` with a clean worktree. Windows x64, 12 logical processors, SDK 10.0.404, runtime 10.0.15. [5.14](revision-5.14-implementation.md) closed with 325 tests. Scope covers offline synthetic federation, independent local administration, historical review, verification and the next handoff only.

## Acceptance evidence

[ADR 027](../architecture/ADR-027-federation-universes.md) defines trust, transitions, bounds and rollback. [Operator examples](../federation.md) cover both demonstrations. Inspected WorldGovCommand, FederationDemo, both v1 schemas and contracts, FederationWire and FederationInstance, private GovernmentCatalog subscriptions, GovernmentEngine, LegislativeRuntime, DraftCatalog, ContentValidator, GovernmentProjection, StaticSiteExporter, verification and the workflow gates.

| Criterion | Local result |
| --- | --- |
| Independent relations | [Multiverse](../../src/World.GOV.Tooling/FederationDemo.cs) established three independently approved pairs. Partial endorsement stayed pending. All three accepted the calendar union. Withdrawal first affected only the disconnected office. After both notices all three saw an inactive union. The separate bilateral paper trade remained active. |
| Local authority | [Universe tests](../../tests/World.GOV.Tests/FederationUniverseTests.cs) checked an unauthorized signer (GOV-LEG-005), distinct agency and policy, unknown grants, conflicting terms, duplicate identity, asymmetric recognition and grants, mission, treaty, negotiation, sanctions and peace. Six trade units exceeded the receiver's five-unit ceiling. The receiver's serialized snapshot stayed unchanged. No ledger writes. |
| Replay and input | [V1 tests](../../tests/World.GOV.Tests/FederationTests.cs) and new checks covered wrong sources, incompatible versions, Unicode, duplicate keys, excessive depth, oversized packets, cancellation, expiry, altered bytes, revocation, replay and delayed delivery. Both directions saturated in the benchmark. History also exhausted 16 slots with suspension and withdrawal still available. No extra review on replay. |
| Separate history | A no-change proposal preserved SRC-DE-001 and returned zero changed fields and zero validation errors, still requiring editorial review. A peer-reviewed label granted nothing. The local draft preview excluded a fictional object. An endorsement could not become a historical preview. No history delivery produced a government operation. |
| Disclosure | Eight private decisions across three offices (3, 3, 2). Each trace links a digest, receipt, decision, event and case. All three actual projected report indexes had count zero. No new export, archive or public feed. |
| Disconnected and external controls | All inputs use local schemas, reviewed catalog and explicitly wired synthetic identities. No transport, credential intake, fork enrollment, executable content, peer-selected path, repository mutation, remote dispatch, scheduled work or automatic publication. Only the trusted local driver can run preview or choose targets. |
| Compatibility | Original CLI demo output matched the pre-change binary byte for byte. Both v1 schemas, four-argument endpoint constructor, existing receipt and snapshot formats and support for disagreements remain. The local transfer is additive and resolved only through pinned in-memory issuance records. No migration. |

## Repeatability and performance

Ignored local evidence under `.artifacts/revision-5.15`. Run the Release CLI with `federation demo`, `federation benchmark` and `federation multiverse`, each with `--seed 4202`. Original demo SHA-256 `F04428C5FA56D871B3D926589E34C22FBF9CB37D5CAD876F7DDE4329EA583A91`. The two multiverse processes produced the same 84,340 bytes, SHA-256 `5C45D13C9461BB87630F379224B876FFCAB80E29825C2AAA5159D43DFB635053`. Wall times including catalog loading, preview and JSON output were 6.13 and 4.42 seconds under concurrent verification.

| Final local state | SHA-256 of compact snapshot |
| --- | --- |
| Calendar | C946666C3B7EA6D4294256FBEA04E7E9E10C2850407C6EBFF6B7C7658B1A048C |
| Minutes | 37FA8E73EE89062279A5E0A1FC1F7291E0D5519800A2C93BC93940636BD08542 |
| Scheduling | F956FF8BC173096A6A0E2E5294438F7312A1C029E8C2E9303C553D74FD7F9561 |

The original benchmark retained 17 and 19 receipts, rejected both overflows, and preserved the receipt SHA-256 `973085D1E8DD9184DE9E0B97BBEFDAA0F2519EADF8C451FB82B4B44FFD34B4C3`. Fourth-sample saturation was 41.82 ms before and 79.73 ms during concurrent browser and suite execution. See oldbench.json and newbench.json.

Ran `content benchmark --root .artifacts/revision-5.5/scale-source --fixture .artifacts/content-lab/large-4202`. Both 200-country, 10,000-incident passes matched 5.14 across 11,905 SHA-256 comparisons per pass, 73,701,588 bytes each, including historical projection and compiler comparison controls. Exports took 11.88 and 13.03 seconds against 15.41 and 14.38 in 5.14. Peak working sets were 240,672,768 and 249,372,672 bytes. Cache and competing workload were uncontrolled. See benchmark.json and scale.log.

## Recovery, publication and browser

Used isolated copies of both retained 5.2 archives for content check-canonical, government state restore, fixed-time export and government verify-publication against both new and prior projections. At 2026-12-03T12:00:00Z each repeat matched all 351 files, including 261 government files and both compiler datasets. Each pin retained 47 cases, 105 decisions, 105 reports and four pending events. Revision 26 dry runs at noon UTC and 13:00 +01:00 matched each other and the retained 5.3 scheduler bytes. Archive and restored state hashes stayed constant. See recovery.log and final.log.

| Pin | Revision | Receipts | Restored SHA-256 |
| --- | ---: | ---: | --- |
| 7ff17d2 | 25 | 5 | fd49dae11a460c757c650ae00fd762dcae785d63de000d2a3e2954c08219218d |
| 0447661 | 26 | 6 | b1a72850856ebbd3ccacdf0834bac09a81e89cdc52cd0919db7fb351a7cfb888 |

The strict initial comparison exposed an inherited mismatch. The 5.14 final-verified copies predate five headline keys per locale in the retained Pages build. Only locales/index.json and manifest.json differed on both pins. Both new locale indexes matched that Pages copy. All 351 revision 26 data files and all 113 tracked Web and Core source files matched the corresponding Pages data and build inputs. No locale edits in this phase.

Reused that isolated trimmed Pages build on loopback with [Test-InstitutionalPortal.mjs](../../scripts/Test-InstitutionalPortal.mjs), headless Edge and WORLDGOV_BROWSER_CANONICAL_PAGES=1. The sandbox timed out creating a tab. The authorized retry passed 60 route samples per locale at 14 sizes, bilingual historical and government journeys and the registry. PRESS mode checked both pages in English and Danish (330 and 436 ms, seven requests each), limits, fallback, old registries and missing government. OPERATIONS checked both locales, 47 case traces, offline navigation and recovery. See browser-FULL.log, browser-PRESS.log and browser-OPERATIONS.log.

## Release checks and remaining limits

- Used the ignored 5.6 in-process WebAssembly and linker task overrides, shared compilation and automatic NuGet audit off. No repository build settings changed. An intermediate CLI build overlapped a benchmark holding the DLL open. Rebuilt after it exited. Corrected the report count probe to read PublicIndex and the malformed-record test to accept JsonException subclasses.
- `dotnet build World.GOV.sln -c Release -m:1` passed with zero warnings and errors. `dotnet test World.GOV.sln -c Release --no-build -m:1` passed 314 application and 16 analyzer tests, zero failures or skips. VSTest reported its private temporary-directory fallback. Focused runs passed all 36 federation and 15 MCP process tests. The multiverse command also completed for seed -2147483648. See build.log, test.log, target2.log and mcp.log.
- `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` passed two countries, 22 incidents and 48 registered sources. The separate `dotnet list World.GOV.sln package --vulnerable --include-transitive --no-restore` check reported no known vulnerable packages across nine projects after a network-enabled retry for sandbox DNS failure. See validate.log and audit-retry.log.
- SHA-256 controls matched 150 baseline files including six retained publication controls. A second comparison against HEAD matched 152 tracked inputs including Denmark.NET and locales after line-ending normalization. Government enablement, default branch, GitHub writes and website publication gates, workflow permissions and concurrency stayed unchanged. See integrity.log and head.log.
- After browser completion the benchmark's fourth saturation sample measured 54.01 ms, peak 60,424,192 bytes. All 12 samples across the three benchmark runs had the same receipt hash. Timing differences are observations on a shared machine. See recheck.json.

The trusted driver is sequential and local. No durable receipt recovery for disposable sessions, external authentication, autonomous enforcement, public federation feed or transport. Only source metadata and relationship proposals fit this review path. Larger records need ordinary review. The pending German relationships remain unapproved. No production state changes, dispatch, commit, push, merge, publication or deployment. [Revision 5.16 handoff](revision-5.16-handoff.md) is planning only.
