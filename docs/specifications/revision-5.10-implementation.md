# Revision 5.10. Government Economy and Procurement

**Implemented and verified locally, 12 December 2026** · [Master section 15](revision-5.0.md#15-revision-510---government-economy-and-procurement) · [Intake](revision-5.10-handoff.md) · [Tracker](revision-5-tracker.md)

## Scope and compatibility

Started at d5c7d15963aca2dac8369bf1d7c1f3f679ce2a0c with 35 modified and 47 untracked paths, including the verified 5.5 through 5.9 work. The previous report recorded 300 passing tests. Preserved inherited edits. Added [Core contracts](../../src/World.GOV.Core/Economy.cs), [Tooling replay](../../src/World.GOV.Tooling/EconomicRuntime.cs), CLI dispatch and help, tests and documentation.

[ADR 022](../architecture/ADR-022-economic-runtime.md) explains why this private computation uses the admitted procurement plan and leaves case spending and archives intact. The [operating guide](../economic-runtime.md) gives issuer rules, debit and credit pairs, recognition, rounding, obligations and failure recovery. The existing engine, funding decisions, budget policy, legislative authority, source registries and public allowlist keep their prior contracts. No state migration, dependency, web route, public string or workflow change.

## Acceptance evidence

[Seven regression tests](../../tests/World.GOV.Tests/EconomicRuntimeTests.cs) exercise the following behaviors.

| Criterion | Observed evidence |
| --- | --- |
| Accounting invariants | Independent reconstruction from each equal debit and credit reconciles every account. Treasury 120, reserve 100 and BPA 100 remain available. Cash, appropriation, precision, excessive interest and overpayment checks reject invalid events. Midpoint interest rounds both ways. |
| Auditable adjustments | A 75-unit service purchase is reversed by reference and cannot be reversed twice. Wrong issuer, duplicate fact and invalid reference fail. Penalty offsets require a pending delay and sufficient earned value. |
| Debt and obligations | Default preserves principal and interest until explicit repayment or relief. A terminated 100-unit contract with 70 earned cancels only 30. The alternate transfer preserves all 70 and nine workers. The reviewed example finishes with 630 debt and 80 payable. |
| Bounded procurement | Reordered tied bids pick the same ordinal winner. A 32-node supplier chain resolves. Excess offers, cycles, missing suppliers, dependence on the failed vendor, premature completion and work while insolvent fail. A 256-event run balances 256 billion units and rejects event 257. |
| Existing scenarios | The preview leaves the admitted catalog unchanged. GovernmentEvolutionTests retains the original contractor sequence, historical hashes, replay, workforce and state checks. GovernmentPolicyTests covers the original forecast policy. Both prior archive projections match. |
| Derived metrics | The reviewed price-only award of 850 ultimately costs 1,200 against the contingency bid of 1,050. Reporting reclassifies the 330 original overrun to zero without changing balances or budget. The deficit remains 890. |

## Local verification

Windows x64, SDK 10.0.404, runtime 10.0.15. Logs are under ignored .artifacts/revision-5.10. Used the retained 5.6 in-process WebAssembly and linker overrides with shared compilation and restore auditing disabled for local builds. No changes to repository build settings.

- `dotnet build World.GOV.sln -c Release -m:1` passed with zero warnings and errors (build2.log). `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` passed for two countries, 22 incidents and 48 registered sources (validate.log).
- `dotnet test tests/World.GOV.Tests -c Release --no-build --filter FullyQualifiedName~EconomicRuntimeTests` passed all seven tests (target.log).
- `dotnet test World.GOV.sln -c Release --no-build -m:1` passed 291 application tests including MCP and 16 analyzer tests with zero failures and zero skips (test.log). VSTest used its private temporary directory fallback. Local documentation targets and whitespace checks passed.
- Two `government economy --dry-run` executions produced identical 19,142-byte results with 27 receipts. Four invalid invocations failed without creating a state file. SHA-256 matched before and after for all 120 files inspected under countries, government, standards and sources (smoke.log).
- `dotnet list World.GOV.sln package --vulnerable --include-transitive --no-restore` failed to resolve the live NuGet source. Repeating against a copy of the retained 12 December cache with refreshed file timestamps found no known vulnerabilities across nine projects. Newer advisories remain unverified (audit.log, cached-audit.log).
- Copied archives passed canonical validation, restore, complete publication verification and repeated fixed-time export. Each restored 47 cases and 105 reports. All 351 paths including 261 government files matched the retained 5.8 baseline per pin. Source copies and restored hashes remained unchanged. Revision 26 scheduler previews at noon UTC and 13:00 +01:00 matched each other and the prior control (archives.log).
- The retained 5.7 Pages shell served the fresh revision 26 data over loopback. Edge checked constitutions, one public case, MFA and BPA in English and Danish at 14 sizes, including the constitutional detail and mobile history link. Zero recorded failures (browser.log). No physical device or live deployment test.
- The large seed 4202 fixture ran through `content benchmark` with 200 countries and 10,000 incidents. Both passes matched all 11,905 files, 73,701,249 bytes and historical projection and compiler comparison hashes from 5.8. Export took 9.84 and 9.91 seconds (benchmark.json, compare.log). This run used the first build before final preview-only input and penalty checks. The exporter was unchanged.

| Pin | Revision | Restored SHA-256 |
| --- | --- | --- |
| 7ff17d2 | 25 | fd49dae11a460c757c650ae00fd762dcae785d63de000d2a3e2954c08219218d |
| 0447661 | 26 | b1a72850856ebbd3ccacdf0834bac09a81e89cdc52cd0919db7fb351a7cfb888 |

## Runtime measurements and limits

A local Release harness replayed 256 events per sample and checked first and final serialized results for equality. Means cover 100 warm runs without serialization or catalog loading. Managed allocation is per thread per run. These observations overlap other checks and are neither peak memory nor guaranteed maximums (metrics-build.log, capacity.log).

| Workload | Mean ms | Allocated bytes | JSON bytes |
| --- | ---: | ---: | ---: |
| 254 allocations | 1.962 | 125,089 | 232,894 |
| 254 reports | 0.461 | 133,879 | 250,870 |
| 32 chained bids and 219 milestones | 0.519 | 150,783 | 176,285 |

The model covers one spending agency, one project, one replacement, a pooled loan and a project payable. It has no durable economic register or untrusted plan importer. Multi-project settlement, persistent authority and any future public projection need separate decisions. The proposed German relationships remain pending editorial review. [Revision 5.11 handoff](revision-5.11-handoff.md) is planning only.
