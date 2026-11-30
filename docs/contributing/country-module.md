# Adding a country module

Historical contributors need only JSON and sources. Start with [the data template](../../templates/NO_COUNTRY), compare [Germany](../../countries/germany/country.json), and propose one sourced incident. No C# project, full national history, government-engine knowledge or complete translation is required. Search existing incidents and open/closed country proposals before starting. Successful reforms and achievements are welcome too.

1. Create `countries/<slug>/country.json` using `schemas/country-v1.schema.json`.
2. Keep the stable country ID and slug unique.
3. Add sources to `countries/<slug>/sources.json`, assigning stable `SRC-CC-NNN` IDs and retaining original-language titles.
4. Add incident files using `schemas/incident-v1.schema.json`, list them in `incidentFiles`, and reference sources by ID.
5. Assign each incident one or more `countryIds` and geographic `regions` from the schema. Use `globalEventId` only when separate country records describe perspectives on the same historical event.
6. Record date precision, calendar, approximate dating, and ranges explicitly in the structured date fields; use `displayText` for readable historical wording.
7. Add localized historical text only when a reviewed translation exists. Keep `defaultLocale` among the actually available content locales.
8. Add standards only when needed, as Markdown files with a first heading in the form `# GOV-001: Standard title`; list them in `standardFiles`. Otherwise leave the list empty.
9. Use typed relations for contextual, causal, or continuity links and write a short label describing the link.
10. Run `dotnet run --project src/World.GOV.Cli -- validate` and `dotnet build World.GOV.sln`.

Validation confirms structure and reference resolution. It does not replace source review or historical fact-checking.

Keep `extensionAssembly` null for this path. Update the manifest's coverage and linked incident/standard indexes; proposals themselves never belong in the country registry. English content is required; reviewed translations and additional incidents are optional.

## Optional executable extension

For an explicitly proposed C# policy, [Denmark.NET](../../src/Denmark.NET/README.md) demonstrates the compile-time reference architecture. Copy `templates/NO_COUNTRY.NET` to `src/<CountryName>.NET`, rename `NO_COUNTRY.NET.csproj`, and add it with `dotnet sln add src/<CountryName>.NET/<CountryName>.NET.csproj`. Set `CountrySlug` when it differs from the lowercased project name. Register any executable extension through ordinary code review and the existing shared contracts; never load arbitrary contributor assemblies at runtime. Do not copy this project solely to publish historical data.
