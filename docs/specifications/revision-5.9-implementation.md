# Revision 5.9. Legislative Runtime and Judicial System

**Implemented and verified locally, 12 December 2026** · [Master §14](revision-5.0.md#14-revision-59---legislative-runtime-and-judicial-system) · [Intake](revision-5.9-handoff.md) · [Tracker](revision-5-tracker.md)

## Baseline and boundary

HEAD `d5c7d15963aca2dac8369bf1d7c1f3f679ce2a0c`. Preserved 31 modified and 40 untracked paths at intake, including 5.5 through 5.8 and the MCP link fixtures. Previous verified baseline was 289 tests. Scope covers the [typed docket and decision records](../../src/World.GOV.Core/Legislation.cs), [runtime and reviewed example](../../src/World.GOV.Tooling/LegislativeRuntime.cs), shared constitutional grant checking, CLI, regression coverage and documentation. No historical edits, archive migration, new service, workflow dispatch or deployment.

[ADR 021](../architecture/ADR-021-legislative-runtime.md) records why the timeline is copied into a private preview. [Runtime guide](../legislative-runtime.md) describes the ordering, decisions and limits. GovernmentCatalog still admits constitutional scenarios. GovernmentEngine keeps its local demonstration guard and existing DOJ receipts. The permit and moratorium operation in LegislativeReview, UTC scheduling, public filtering and archive readers are unchanged.

## Acceptance evidence

| Criterion | Evidence |
| --- | --- |
| Deterministic legislative transitions | [Regression suite](../../tests/World.GOV.Tests/LegislativeRuntimeTests.cs) replays serialized facts, reverses simultaneous successor inputs, tests a tied ballot, transition and exclusive sunset, and exercises the renewal cap. The same-day losing successor cannot overwrite the winning version. |
| Previous versions remain auditable | The permit example records both versions, predecessor, sitting, votes, signature, transition and takeover. The original applies during the transition. The final CLI result has 25 receipts, only permit-two controlling and no outstanding exemption. |
| Repealed identity survives | Replacement and later repeal retain the earlier decisions. Re-enactment under the retired identity fails. A dependent loses control and names the missing predecessor. |
| Explicit judicial authority | A clerk cannot invalidate a law, a former sovereign cannot sign and a district cannot create a grant. Tests cover confirmation, invalidation, jurisdiction, precedent conflict, interpretation, administrative exemption review, appeal, remand and rejection of closed or self-referential appeals. |
| Bounded dependencies | A reverse 128-law chain resolves completely. Closing the cycle produces 128 GOV-LEG-001 receipts and no controlling law. Excess entries, dependencies, invalid dates, unknown actions, duplicate keys and malformed facts fail admission. |
| Constitutional compatibility | All five reviewed scenarios produced 38 receipts per pass in the existing benchmark. All six hashes matched. Existing archive continuation, private projection and canonical-state rejection tests remain in the full suite. |
| Separation from historical legislation | The new route takes no authored law, research draft or state path. Two CLI executions produced identical 12,901-byte output. Four attempts without the exact preview arguments failed and created no state file. SHA-256 checks matched for all 120 files inspected under countries, government, standards and sources. Both archive projections matched the prior implementation. |

## Local verification

Windows x64, SDK 10.0.404, runtime 10.0.15. Ignored logs are under `.artifacts/revision-5.9/`. Used the retained 5.6 in-process WebAssembly and linker task overrides with shared compilation and restore auditing disabled for these builds. No repository build settings changed.

- `dotnet build World.GOV.sln -c Release -m:1` passed with zero warnings and errors. `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` passed with two countries, 22 incidents and 48 registered sources (final-build.log, final-validate.log).
- `dotnet test World.GOV.sln -c Release --no-build -m:1` passed all 284 application and 16 analyzer tests with zero failures and zero skips (final-test.log). VSTest used its private temporary directory fallback. Local documentation targets and `git diff --check` passed.
- The focused Release run passed 11 legislative tests and all 15 MCP process tests together, with no skips (final-target.log). The first full run before adding district coverage passed 283 application and 16 analyzer tests.
- `dotnet list World.GOV.sln package --vulnerable --include-transitive --no-restore` could not resolve the live NuGet service. Repeating against a local copy of the retained 12 December advisory cache with refreshed cache timestamps reported no known vulnerabilities in nine projects. Later advisories remain unverified. No new package reference (audit.log, cached-audit.log).
- `government constitution legislation --dry-run` and negative CLI calls passed (smoke.log, final-demo.json). `content benchmark-constitutions` reproduced SHA-256 `38727c72059876aab8aa08299447854c3652c56574e473fa3bd433b60b87c709` on first and warm passes with 0, 400 and 1,600 background cases (final-constitutions.json).
- Copied archives 0447661 and 7ff17d2 passed canonical checks, restore, complete publication verification and repeat fixed-time export. Each restored 47 cases and 105 reports. All 351 paths per pin, including 261 government files, matched 5.8 byte for byte. Original archive copies and restored state hashes stayed unchanged. Revision 26 previews at noon UTC and 13:00 +01:00 matched each other and the retained scheduler control (final-archives.log).

| Revision | Restored state SHA-256 |
| --- | --- |
| 25 | `fd49dae11a460c757c650ae00fd762dcae785d63de000d2a3e2954c08219218d` |
| 26 | `b1a72850856ebbd3ccacdf0834bac09a81e89cdc52cd0919db7fb351a7cfb888` |

The unchanged 5.7 Pages shell served the final revision 26 data over loopback. A focused Edge run checked the constitutional route in English and Danish at 14 sizes, the expanded coalition outcome and the mobile historical link with zero recorded failures (final-browser.log). No new browser UI or public strings. No physical device or live deployment test.

The retained large seed 4202 fixture ran through `content benchmark` with 200 countries and 10,000 incidents. Before the final district refinement, both exports matched all 11,905 files and 73,701,249 bytes and the historical projection and compiler comparison hashes from 5.8. Export times were 13.44 and 11.63 seconds (benchmark.json, compare.log). The district refinement only changes the disposable docket. The final archive checks used the rebuilt solution.

## Runtime measurements and limitations

A local Release harness used the same sign-records-act checkpoint and 128 bills per run. It checked the controlling count and compared the first and final serialized results. Means exclude catalog loading and output serialization, over 20 warm executions per row. Allocation is per-thread managed allocation per run, not peak memory. Execution overlapped other checks. These are sample workloads, not guaranteed maximums. The initial harness launcher failed to build. Explicit single-node build and direct DLL execution passed (metrics-build.log, capacity.log).

| Workload | Mean ms | Allocated bytes | JSON bytes | Receipts |
| --- | ---: | ---: | ---: | ---: |
| Reverse dependency chain | 2.88 | 1,622,613 | 234,489 | 640 |
| Dense cycle, 1,024 edges | 1.88 | 681,308 | 275,090 | 768 |
| 128 staggered starts | 19.57 | 8,373,040 | 234,489 | 640 |

The preview models binary obligations, exact districts, aggregate votes and one charter checkpoint. It does not import untrusted dockets, follow later charter changes or persist legislative receipts. Durable integration and any broader jurisdiction model would need separate review. The proposed German relationships remain pending editorial review. [Revision 5.10 handoff](revision-5.10-handoff.md) is planning only.
