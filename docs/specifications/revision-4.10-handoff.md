# Revision 4.10 Roslyn Analyzer and Developer Ecosystem handoff

**Status** · Prepared. Phase 6 begins with the optional satirical analyzer and an offline package rehearsal. [Master specification §12](revision-4.0.md#12-roslyn-analyzer-and-developer-ecosystem) · [Continuation specification §13](revision-4.3.md#13-roslyn-analyzer-and-developer-ecosystem)

## Exact continuation point

Read [AGENTS.md](../../AGENTS.md), the [implementation tracker](implementation-tracker.md) and the [Revision 4.9 report](revision-4.9-implementation.md). Record the analyzer isolation, diagnostic ID allocation and compiler-host support in an ADR. Check existing compiler-facing and fictional `GOV` identifiers before selecting a rule ID. Start with one positive compilation and one negative compilation in a dedicated test project. The proposed first rule recognizes a directly returned Boolean success literal in a method explicitly annotated as a fictional administrative review. The paired negative case compiles the same method without the opt-in annotation. Treat the proposed ID `GOV9001` as provisional until that scan and ADR are complete.

## Architecture

| Area | Design for Phase 6 |
|---|---|
| Project boundary | Use a separate candidate `World.GOV.Analyzers` project, sample and tests. The analyzer can participate in solution builds as a project without being referenced as an analyzer by the historical platform, CLI, web app, MCP adapter, country module or government runtime. Keep GitHub workflows and production configuration out of the installation path. |
| Compiler contract | Choose the minimum supported compiler host and Roslyn references together. Evaluate `netstandard2.0` against the stated host matrix before setting the target. Pin compatible dependencies for package development. Exercise the package as a compiler consumer so loader and dependency errors are visible. Keep Workspaces and IDE dependencies isolated if a code fix needs them. |
| Diagnostics | Use a resolved annotation symbol and operation or syntax shape for the first rule. Scope the annotation to the sample and opted-in consumer code. Check block and expression bodies, aliases, absent or unrelated annotations, nonliteral returns, nested functions and generated code. Keep the diagnostic location stable. Start with informational severity and support standard .editorconfig and suppression. Document the detected code pattern and the fictional interpretation separately. |
| Code fix | After the analyzer-only test passes, evaluate an explicitly invoked comment-only fix. Inspect the resulting diff, semantic behavior and idempotence. Record an explicit decision if the available compiler hosts support the diagnostic but the optional fix is deferred. |
| Package and documentation | Prepare a local NuGet artifact with C# analyzer assets under `analyzers/dotnet/cs/`, package metadata, README, repository license, rule table, offline install instructions, a sample project and suppression examples. Inspect the package contents and install from a local source into a clean consumer. Record actual CLI and IDE evidence. Link to a reviewed administrative pattern only when there is a direct relationship. |
| Operational boundary | Keep diagnostics local to the compiler or IDE. The package has no telemetry, source upload, automatic source changes, publishing credentials or deployment hook. NuGet publication requires explicit authorization. Preserve the existing historical diagnostics, government findings, and reviewed production gates. |

## Verification and acceptance

1. Demonstrate the opt-in rule with a stable ID, category, location and informational severity. Cover representative positives, defensible negative cases, standard suppression and configuration, and ordinary builds with warnings treated as errors.
2. Verify analyzer loading from the locally packed artifact with `dotnet build` on supported hosts. Where IDEs are available, verify the rule and any code fix in them. Record the support matrix and every host limitation. Confirm local build and package use with a populated local dependency cache.
3. If a fix ships, verify explicit invocation, preservation of behavior, idempotence and expected output. Inspect the package for runtime dependency leakage, metadata, licensing and docs. Keep release artifacts local.
4. Run Release restore, build, full tests and authored validation on Windows and Linux when available. Run the existing smoke, local Pages, pinned archive and federation demonstration checks. Verify that installing the analyzer remains a consumer choice.
5. Record the baseline, toolchains, evidence and remaining limits in the Phase 6 implementation report. Phase 7 scalability work follows after the analyzer increment is independently verified.
