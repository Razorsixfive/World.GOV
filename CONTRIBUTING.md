# Contributing

For Danish and German additions use [World.GOV.Content](https://github.com/Razorsixfive/World.GOV.Content/blob/main/CONTRIBUTING.md). Maintainer changes to its main branch enter [automated validation and publication](docs/ecosystem-release.md). Keep new country ownership and schema changes in an engine proposal.

The **Community Hub** under Historical records explains fictional medals and GOV Credits. You can contribute without a profile. Public enrollment is closed. Keep identity and consent details out of proposals and public issues. See the [recognition rules](docs/community-recognition.md).

Open **Historical records → Content Studio** to prepare a [local contribution](docs/content-studio.md) in English or Danish. An incident's Studio link selects that record. Download the proposal for review. Keep it outside reviewed directories. Follow the [submission and withdrawal guide](docs/community-submissions.md) to choose the owner and explicitly share a revision. Plain text is welcome.

Start with [one incident in a browser editor or a generated development workspace](docs/public-api.md#extend-one-part). The same guide covers country, agency, government and simulation examples.

To propose a historical achievement or constructive pattern, follow the [data-only library checklist](docs/civilizational-library.md#data-only-contribution-checklist).

For a fictional issue or vulnerability, follow the [register authoring checks](docs/fictional-register.md). Reuse the reviewed report and existing pattern IDs.

One well-sourced incident is enough for a first pull request. Start with `templates/NO_COUNTRY` and the steps below. Germany is a good example of a country built entirely from JSON and Markdown. [Germany's manifest](countries/germany/country.json)

If you’re looking for a topic, pick an open issue or suggest a country. Successful reforms are fair game alongside administrative failures. [Open country issues](https://github.com/Razorsixfive/World.GOV/issues?q=is%3Aissue%20is%3Aopen%20label%3Acountry-module) · [Propose a country](https://github.com/Razorsixfive/World.GOV/issues/new?template=country-proposal.yml) · [Smaller first tasks](docs/community/README.md)

To add a fictional office, start with `templates/NO_AGENCY` and reuse the existing operations. A new operation needs a reviewed C# handler and tests. [Agency guide](docs/contributing/government-agency.md) · [Operating guide](docs/government-operations.md)

## Translations

Translate the public interface in `locales/<locale>.json` or the public text in an incident's `translations` object. A handful of strings is enough to get started. Missing text falls back to English. Developer view, technical output and GOV standards stay in English. [Translation guide](docs/contributing/translations.md)

## Historical content

Use the [postmortem authoring guide](docs/historical-postmortems.md#authoring) to add a source-attributed analysis tied to an existing incident.

- Keep historical facts, interpretation, and fictional satire in distinct fields.
- Cite credible sources for factual claims. Mark disputed or uncertain details clearly.
- Do not invent quotations or present satirical text as historical evidence.
- Treat casualties and suffering respectfully; direct satire at institutional decisions and processes.
- Keep original-language source titles intact and include the source language.

## Country modules and incidents

Check the incident and standard indexes before adding a file. If another record already covers the same event from the same perspective, fix it there. Give each file one linked row in its index. Sort incidents by start date and then ID. Sort standards by adoption date where known, or by ID with a note about the missing date. List content files in the manifest and keep index READMEs in their folders.

For an existing country, add the sourced incident, update its manifest and incident index, and extend its source registry as needed. The Bornholmer Straße entry in Germany demonstrates this path and links to a separate event in the same catalog. [Worked data-only example](countries/germany/incidents/DE-1989-001.json)

1. Copy `templates/NO_COUNTRY` to `countries/<slug>`.
2. Leave `extensionAssembly` null. Use [Germany](countries/germany/country.json) as the data-only example; there is no need to change the solution or application code.
3. In `country.json`, replace `XX`, `new-country`, names, locales, and coverage. Add credible sources to `sources.json` with stable `SRC-CC-NNN` identifiers. Fill in `incidents/incident.json` with a stable ID, `countryIds`, correct `regions`, source IDs, and the factual and satirical text. Represent dates with explicit year/month/day fields, precision, calendar, and display text; set `circa` for approximate dates. For additional incidents, use `CC-YYYY-NNN.json` filenames and add each path to `incidentFiles`.
4. Keep coverage limited to the records actually contributed. English is the source language; native-language translations are welcome but optional. Update the incident and standard indexes alongside the manifest.
5. Add a GOV standard only when an incident needs one; list it in `standardFiles`. Use typed relations with clear labels; relation targets may belong to another country.
6. Run `dotnet run --project src/World.GOV.Cli -- validate` and `dotnet build World.GOV.sln`.

The CLI checks data structure and URL format. Reviewers check that links work and that the sources support the account. [Editorial policy](docs/editorial-policy.md)

To contribute a constitutional period or transition, add an optional country `history.json` with its own supported bounds and evidence. Reuse existing incident and source IDs. [Historical Time Travel guide](docs/historical-time-travel.md#contributing-a-period)

For an attributed relationship with its own evidence, use the optional country `relationships.json` after editorial review. [Historical relationships guide](docs/historical-relationships.md#contributing-sourced-relationships)

Edit the authored country records and sources when changing content. The exporter derives the overview, directory, search and timeline datasets during publication. [Development profiles](docs/development.md) · [Publication architecture](docs/architecture/ADR-007-route-specific-static-publication.md)

Use the optional local MCP adapter to find record IDs, schemas and existing references. You can enable an isolated directory to stage and preview related drafts for maintainer review. Check source evidence and submit reviewed changes through the normal contribution process. [MCP developer guide](docs/mcp.md) · [Research and editorial review](docs/historical-research.md)

Use Denmark.NET as the example if your country needs an executable fictional policy. [Optional C# extension](docs/contributing/country-module.md#optional-executable-extension) · [Denmark.NET](src/Denmark.NET/README.md)

## Code and data

- Keep shared domain contracts in `World.GOV.Core`.
- Prefer data files for ordinary historical entries. Country-specific C# is optional.
- Preserve published incident IDs and slugs.
- Technical build failures must remain visible. Domain diagnostics do not block successful code builds.
- Do not add visitor-executed commands or arbitrary server-side code to the static site.

## Review and deployment

Pull requests run build and content validation with read-only permissions. Production deployment runs only from the reviewed `main` branch. Review covers technical correctness, source support, accurate uncertainty, accessibility, and satire boundaries.

For an optional local drafting walkthrough, use the synthetic seed 4202 fixture and a dedicated staging directory. Review each cited passage and apply approved draft records through the same file and pull-request process used for hand-written contributions. [MCP walkthrough](docs/mcp.md#walk-through-seed-4202) · [Editorial policy](docs/editorial-policy.md)

## Cross-repository changes

Follow [the ecosystem guide](docs/architecture/ADR-053-ecosystem.md). Send editorial proposals to the owner selected by the trusted catalog. Keep independent satire and developer drafts separate from historical corrections. Preserve the exported bytes and publication ID. A changed base requires fresh inspection. Participation and recognition are optional. Keep evidence of consent and account verification private. Route technical issues through [security guidance](SECURITY.md).

## Draft a contribution

Choose Community → Content Studio. Select an intent and country, supply the evidence, then check the preview and download the proposal. [Draft privacy and review](docs/content-studio.md) apply even to small corrections.
