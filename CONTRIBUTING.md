# Contributing

Start with `templates/NO_COUNTRY` for a data-only contribution. No C# project or government automation knowledge is required. The copy-and-fill steps are below. Read [editorial policy](docs/editorial-policy.md) for evidence labels and corrections, and [governance](GOVERNANCE.md) for review and licensing. Run content validation and a solution build before submitting.

World.GOV welcomes researchers, students, translators, writers and developers. Historical achievements, successful reforms and functioning institutions are as welcome as administrative failures. One sourced incident is a useful first contribution; a complete national timeline and translations into every language are not required. Check [open country opportunities](https://github.com/Razorsixfive/World.GOV/issues?q=is%3Aissue%20is%3Aopen%20label%3Acountry-module) or [propose a country](https://github.com/Razorsixfive/World.GOV/issues/new?template=country-proposal.yml). Participation is voluntary; fictional authority does not decide real contributor rights.

For the fictional government, use [the agency contributor guide](docs/contributing/government-agency.md) and `templates/NO_AGENCY`. Data authors can add an office using existing operations; reviewed compile-time handlers provide new behavior. Historical research and translation contributions do not require learning the government engine. See [operating instructions](docs/government-operations.md) and [open implementation work](docs/government-implementation.md) before changing automation or state contracts.

## Translations

English remains the default for the project, all code, Developer view, simulated commits, GOV diagnostics, compiler/terminal output, and standards. Contributors can translate the public interface in `locales/<locale>.json` and public incident content in its existing `translations` object. Missing translations fall back to English. Start with [the translation guide](docs/contributing/translations.md); adding a language needs no C# or country module. English and Danish are maintained here; other languages are community contributions.

## Historical content

- Keep historical facts, interpretation, and fictional satire in distinct fields.
- Cite credible sources for factual claims. Mark disputed or uncertain details clearly.
- Do not invent quotations or present satirical text as historical evidence.
- Treat casualties and suffering respectfully; direct satire at institutional decisions and processes.
- Keep original-language source titles intact and include the source language.

## Country modules and incidents

Before adding content, check the country's `incidents/README.md` and `standards/README.md` indexes and open possible matches. Check other countries for shared events and overlapping rules. Reuse or correct an existing record when it covers the same event and perspective. Keep one short linked row per file: incidents by event start date (then ID), standards by adoption date when known, otherwise ID with the missing chronology stated. Update indexes alongside the records and manifest; keep index READMEs out of `incidentFiles` and `standardFiles`.

1. Copy `templates/NO_COUNTRY` to `countries/<slug>`.
2. Leave `extensionAssembly` null. Use [Germany](countries/germany/country.json) as the data-only example; there is no need to change the solution or application code.
3. In `country.json`, replace `XX`, `new-country`, names, locales, and coverage. Add credible sources to `sources.json` with stable `SRC-CC-NNN` identifiers. Fill in `incidents/incident.json` with a stable ID, `countryIds`, correct `regions`, source IDs, and the factual and satirical text. Represent dates with explicit year/month/day fields, precision, calendar, and display text; set `circa` for approximate dates. For additional incidents, use `CC-YYYY-NNN.json` filenames and add each path to `incidentFiles`.
4. Keep coverage limited to the records actually contributed. English is the source language; native-language translations are welcome but optional. Update the incident and standard indexes alongside the manifest.
5. Add a GOV standard only when an incident needs one; list it in `standardFiles`. Use typed relations with clear labels; relation targets may belong to another country.
6. Run `dotnet run --project src/World.GOV.Cli -- validate` and `dotnet build World.GOV.sln`.

The CLI validator checks local data structure and URL shape. Maintainers still review source quality and factual accuracy; the validator does not certify that a source is credible or reachable.

Only if you want reviewed executable fictional policies, follow [the optional extension guide](docs/contributing/country-module.md#optional-executable-extension). [Denmark.NET](src/Denmark.NET/README.md) is that reference path, not a prerequisite for historical research.

## Code and data

- Keep shared domain contracts in `World.GOV.Core`.
- Prefer data files for ordinary historical entries. Country-specific C# is optional.
- Preserve published incident IDs and slugs.
- Technical build failures must remain visible. Domain diagnostics do not block successful code builds.
- Do not add visitor-executed commands or arbitrary server-side code to the static site.

## Review and deployment

Pull requests run build and content validation with read-only permissions. Production deployment runs only from the reviewed `main` branch. Review covers technical correctness, source support, accurate uncertainty, accessibility, and satire boundaries.
