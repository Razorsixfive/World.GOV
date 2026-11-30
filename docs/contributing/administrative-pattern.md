# Contributing an administrative pattern

Search `government/patterns` for an existing metaphor before proposing one. Pick an unused stable `ADP-NNN` ID and follow `schemas/administrative-pattern-v1.schema.json`. Describe intent, motivation, applicability, behavior, fictional outcome, actual consequence, failure mode and verification. Use registered agencies, existing pattern IDs and country-scoped policies such as `DK:GOV-003`.

Keep the joke about institutional behavior. Documented historical inspiration belongs in sourced historical records; a pattern's fictional example is never evidence. New operations require reviewed compile-time code and tests. A data-only pattern using existing operations needs no new project.

Check configuration with `dotnet run --project src/World.GOV.Cli -- government validate`, content with `dotnet run --project src/World.GOV.Cli -- validate`, then run `dotnet test World.GOV.sln`. Proposing a pattern does not authorize running it in production or altering live limits. See [agency contributions](government-agency.md) and [operating boundaries](../government-operations.md).
