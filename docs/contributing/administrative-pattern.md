# Contributing an administrative pattern

Search `government/patterns` before picking an unused `ADP-NNN` ID. Describe what the office tries to do, what it reports and what actually happens. Include one example and explain how to verify the result. The schema lists the required fields. Use existing agency and pattern IDs and scope policy references by country, as in `DK:GOV-003`. [Pattern schema](../../schemas/administrative-pattern-v1.schema.json)

Aim the joke at the procedure. If a real event inspired it, cite the source in the historical record and link to that record from the pattern. Reuse an existing operation where it fits. A new operation needs reviewed C# code and tests.

Use the optional `alias` when a proposal extends an existing entry. The registry searches it alongside the canonical name, the `concept` and the `diagnostic`. Add translations for the public name, alias, behavior and official response. If the pattern runs in a scenario, link the pattern and scenario in both directions. The [revision 3.0 mapping](../institutional-dysfunction.md) explains how the existing IDs were preserved.

Check configuration with `dotnet run --project src/World.GOV.Cli -- government validate`, content with `dotnet run --project src/World.GOV.Cli -- validate`, then run `dotnet test World.GOV.sln`. Proposing a pattern does not authorize running it in production or altering live limits. See [agency contributions](government-agency.md) and [operating boundaries](../government-operations.md).
