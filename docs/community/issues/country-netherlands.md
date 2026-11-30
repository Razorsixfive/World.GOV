<!-- worldgov-community:country-netherlands -->
## Official administrative notice (fictional)

The infrastructure review notes that not every successful system should be replaced. Contributions documenting things that worked are particularly welcome.

The Supreme Dictator has provisionally authorized a contribution invitation. Real integration requires ordinary maintainer review and successful validation. Participation is voluntary.

## Actual contribution

Introduce **Netherlands** through the existing data-only country contract. Researchers, students, writers and people without C# experience are welcome. Start with one sourced historical incident; no complete timeline, executable project, government automation knowledge or full translation is required.

Copy the [country template](https://github.com/Razorsixfive/World.GOV/tree/main/templates/NO_COUNTRY) and follow the [country guide](https://github.com/Razorsixfive/World.GOV/blob/main/docs/contributing/country-module.md). Read the [editorial policy](https://github.com/Razorsixfive/World.GOV/blob/main/docs/editorial-policy.md). [Germany](https://github.com/Razorsixfive/World.GOV/tree/main/countries/germany) is the data-only example; [Denmark.NET](https://github.com/Razorsixfive/World.GOV/blob/main/src/Denmark.NET/README.md) is an optional executable example. Keep `extensionAssembly` null for historical data.

## Possible areas of interest

Water management; engineering achievements; public institutions; trade; institutional reforms.

These are suggestions, not required topics or historical conclusions. Bring original ideas. Achievements, successful reforms and functioning institutions are equally welcome alongside administrative failures.

## Minimum acceptance criteria

- A unique valid country manifest and stable country/incident identifiers.
- At least one original, properly sourced historical incident with date precision, evidence status and any material uncertainty.
- Registered HTTPS sources with original titles, language and reviewed claim support.
- Historical facts and fictional software interpretation in separate fields.
- Valid regions, source IDs, optional standards and any local/cross-country relationships.
- Updated manifest coverage and linked incident/standard indexes; no placeholder entries.
- Successful validation and build. No unnecessary C# project.

Additional incidents, reviewed translations, standards and executable policies are optional. The validator checks structure and references, not source credibility; maintainers still review factual support. Search existing country issues before starting and coordinate on any existing proposal.

## Validate from the repository root

```text
dotnet run --project src/World.GOV.Cli -- validate
dotnet build World.GOV.sln --configuration Release
dotnet test World.GOV.sln --configuration Release --no-build
```

.NET 10 is required to run these checks. Research-only proposals are welcome before implementation.
