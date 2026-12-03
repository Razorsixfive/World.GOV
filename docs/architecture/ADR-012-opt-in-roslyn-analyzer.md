# ADR-012 · Opt-in Roslyn analyzer

**Status** · Accepted for Revision 4.10.

## Context

World.GOV already records GOV incident diagnostics and government simulation findings. Those contracts describe fictional outputs and feed the CLI and portal. A compiler rule needs its own identifier, scope and release path.

## Decision

- Allocate `GOV9001` to the compiler rule. The repository scan found the identifier in the master specification and the Phase 6 handoff as a proposal. Historical diagnostics and simulation findings retain their existing IDs. New compiler IDs require the same collision check and an analyzer release entry.
- Use a separate `World.GOV.Analyzers` solution project and dedicated compiler tests. Package the analyzer under `analyzers/dotnet/cs/`. Opt in by installing the local package and applying the source-defined `World.GOV.Satire.AdministrativeReviewAttribute` to a method. The marker is resolved in the consumer assembly and recognized by symbol identity.
- The rule reports at the `true` token of a directly returned literal in a marked C# method returning `bool`. It defaults to informational severity with standard Roslyn configuration and suppression. The diagnostic describes fictional administrative review. The analysis tests only the annotated code shape.
- Target `netstandard2.0` and pin `Microsoft.CodeAnalysis.CSharp` 4.11.0 as a private build dependency. The design floor is a host with Roslyn 4.11 APIs, which corresponds to Visual Studio 2022 17.11 for the compiler API. The repository and sample have separate SDK requirements. Record actual compiler and IDE results in the implementation report. [Microsoft's Roslyn version mapping](https://learn.microsoft.com/en-us/visualstudio/extensibility/roslyn-version-support?view=visualstudio)
- Defer an optional comment-only code fix. It adds a Workspaces dependency and a second host contract for a rule whose immediate purpose is an informational diagnostic. A future fix needs explicit invocation and separate behavior, edit and idempotence verification.
- Local source analysis uses the compiler's input and reports a diagnostic. The package has no runtime assets, build targets, source generator, network dependency, telemetry or publishing hook.

## Consequences

The public platform and government runtime can build and run without the package installed. Consumer authors decide which methods to mark and how to configure the diagnostic. Build-tool compatibility and IDE live-analysis compatibility are verified independently. NuGet publication requires explicit authorization.
