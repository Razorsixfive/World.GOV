# Adding a country module

For an editorial contribution begin in [Country Creator](../content-studio.md#country-creator). The manual steps below describe a bundled reference. Executable policies require separate engine review.

Pick one event you can back up with sources. Before starting, check the incident catalog and both open and closed country proposals. One incident is enough to open a pull request. Use Germany as a reference. [Country template](../../templates/NO_COUNTRY) · [Germany's manifest](../../countries/germany/country.json)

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

The validator checks the file format and resolves references. Check the historical claims and open the sources before submitting. [Editorial policy](../editorial-policy.md)

When adding to an existing country, review adjacent records and reuse relevant source IDs. Add only the files and references the new event needs. For the Bornholmer Straße entry, the Germany manifest and incident index gained one row, the source registry gained two citations and the incident links to the existing reunification record. Its day-level date also places it in as-of queries through the ordinary incident list. [Example incident](../../countries/germany/incidents/DE-1989-001.json)

Keep `extensionAssembly` null for this path. Update the manifest's coverage and linked incident/standard indexes; proposals themselves never belong in the country registry. English content is required; reviewed translations and additional incidents are optional.

If reviewed modern reference geometry is available, add an explicit feature-to-country mapping. Countries without mapped geometry appear in the Territorial Registry area list. [Geography review guide](../territorial-registry.md#reviewing-geography)

## Optional executable extension

For an explicitly proposed C# policy, [Denmark.NET](../../src/Denmark.NET/README.md) demonstrates the compile-time reference architecture. Copy `templates/NO_COUNTRY.NET` to `src/<CountryName>.NET`, rename `NO_COUNTRY.NET.csproj`, and add it with `dotnet sln add src/<CountryName>.NET/<CountryName>.NET.csproj`. Set `CountrySlug` when it differs from the lowercased project name. Register any executable extension through ordinary code review and the existing shared contracts; never load arbitrary contributor assemblies at runtime. Do not copy this project solely to publish historical data.
