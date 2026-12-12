# World.GOV / Denmark.NET

**Clean Code. Broken Politics.**  
Come for the bugs. Stay for the history.

Explore the [Civilizational Library](docs/civilizational-library.md) from the Historical Museum. Follow Denmark's suffrage reform from the constitutional change to the first election under the expanded rights.

**Engineering excellence. Administrative incompetence. Both by design.**

World.GOV is a history site and a fictional government written in C#. Read what happened, check the sources, then switch to Developer view to see how the event might look as a broken software system.

[Live portal](https://razorsixfive.github.io/World.GOV/) · [Four-event tour](https://razorsixfive.github.io/World.GOV/start) · [Fictional government](https://razorsixfive.github.io/World.GOV/government)

![World.GOV government dashboard showing the executive office, seven agencies and a four-case fictional demonstration](docs/images/government-overview.jpg)

The government dashboard running locally with four demo cases.

## What's inside

**The historical record.** Browse Denmark and Germany by incident, country or timeline. The Danish collection goes from the Jelling stones to constitutional changes, occupation, Cold War civil defence and European integration. The Germany catalog covers the occupation of Denmark, the Basic Law, the opening of the Berlin Wall at Bornholmer Straße, reunification and the opening of Berlin Brandenburg Airport. Try REGAN Vest for a fictional memo with redactions you can toggle while the historical account and sources stay in view. The public site supports English and Danish, with English source text where a Danish translation is pending. Developer text and GOV standards are in English.

**The Territorial Registry.** The local release candidate includes a map and an equivalent area list for country modules, community proposals, and documented historical locations. [Territorial Registry guide](docs/territorial-registry.md)

**Government bug tracker.** Follow a reopened deadline problem or a resolved eligibility rule through the [fictional register](docs/fictional-register.md). The linked reports show what actually happened.

**Historical postmortems.** Read and compare source-attributed accounts of institutional failures and successful changes. Each report connects back to the historical incident and shows what the sources leave unresolved. [Historical postmortems guide](docs/historical-postmortems.md)

**The fictional government.** Seven agencies handle cases and publish reports. Four monthly reviews cover a citizen application, a committee reduction effort, a legislative reform and a synthetic intelligence assessment. The case history keeps the original decisions, budgets and deadlines so you can see exactly what changed when an agency declared success. The registry covers administrative patterns used in cases and constitutional simulations. [Patterns and worked examples](docs/institutional-dysfunction.md)

**Read [The Daily Bureaucrat](docs/government-press.md).** Browse the fictional Gazette, check publication status or visit the jobs desk. Reviewed historical anniversaries have their own section.

**Inspect the [Government Operations Center](docs/government-observability.md).** Follow an approved fictional case from one decision to the next and see how deadline extensions contribute to administrative debt.

**Explore the [Constitutional sandbox and World.GOV: What If?](docs/constitutional-sandbox.md).** Test an invented charter or compare two fictional outcomes beside a sourced historical snapshot.

**Try the [Citizen portal](docs/citizen-portal.md).** Apply for a fictional building permit, compare an early referral with a closed counter and appeal a refusal. The case stays in the current page.

**The code.** A .NET CLI validates the JSON, resolves references and exports the data for the Blazor WebAssembly site. GitHub Actions builds and deploys the site to Pages, runs the simulation, and publishes approved fictional cases in limited batches. The CLI can also run the simulation locally without credentials. A normal local export starts with an empty government. To seed six demo cases on Windows, run `powershell -NoProfile -File scripts/Start-Portal.ps1 -GovernmentDemo`. [Local demo, state storage and publishing limits](docs/government-operations.md#local-demonstration)

## Requirements

- .NET 10 SDK 10.0.404 or a later stable .NET 10 SDK. [Dependency maintenance](docs/dependency-maintenance.md)
- Git for authentic `real-history` and `real-blame` commands

## Build and run locally

On Windows, double-click **Start World.GOV.cmd** and leave the terminal open while you browse. The launcher builds the solution, validates and exports the data, then rebuilds the web project's static asset manifest and serves the site on port 5255. [Open the local tour](http://localhost:5255/start)

For loader, validator or contract work, start with the ten-incident fixture. The development guide also shows how to generate a larger catalog and check a local copy of the canonical archive. [Development profiles](docs/development.md)

Revision 4.11 records seed 4202 scale checks for historical data, browser routes, government archives, the constitutional runtime, mock federation and local MCP. [Scalability report](docs/specifications/revision-4.11-implementation.md)

The optional local MCP adapter supports authored discovery and validation. Contributors can opt in to an isolated directory for staging and previewing drafts before maintainer review. [MCP developer guide](docs/mcp.md) · [Research and editorial review](docs/historical-research.md)

Read the [static history API](docs/public-api.md) from .NET or generate a local workspace with two countries, fictional agencies and simulations.

Try [local fictional federation](docs/federation.md) with two independent offices or a three-party agreement. Revision 5.15 adds local mandates, explicit permissions, disconnected withdrawal and a separate historical proposal preview.

Revision 4.10 provides an opt-in C# analyzer for fictional administrative reviews. Try `GOV9001` in a separate sample project using a locally packed NuGet feed. [Analyzer guide](src/World.GOV.Analyzers/README.md)

The static portal loads a small overview summary and reads country records, search indexes and historical evidence when their routes need them. [Publication architecture](docs/architecture/ADR-007-route-specific-static-publication.md)

The Historical Compiler builds sourced snapshots for a country and date. Compare dates or countries in the portal or CLI. Virtual Git exposes historical observations and reviewed relationship metaphors through read-only commands. [Historical Compiler guide](docs/historical-compiler.md)

The Historical Museum brings dated timelines, constitutional change, institutional diagrams and sourced places into one visitor view. Open an exhibit or compare two dates or countries. [Historical Museum guide](docs/historical-museum.md)

The consolidated Revision 4 report records the local release candidate, acceptance evidence and remaining operator actions. [Final implementation report](docs/specifications/revision-4.13-implementation.md)

If World.GOV is already running on that port, the launcher opens the existing portal. Stop its original terminal with Ctrl+C before launching again to rebuild changes. If another program owns the port, the launcher reports that before building; choose a different port with `powershell -NoProfile -File scripts/Start-Portal.ps1 -Port 5256`.

Run these commands from the repository root.

    dotnet restore World.GOV.sln
    dotnet build World.GOV.sln --configuration Release
    dotnet test World.GOV.sln --configuration Release --no-build
    dotnet run --project src/World.GOV.Cli -- validate
    dotnet run --project src/World.GOV.Cli -- export --output src/World.GOV.Web/wwwroot/data --build-status succeeded
    dotnet run --project src/World.GOV.Web

Only pass `--build-status succeeded` after the build command has succeeded. Without a supplied build result, the exported report says `Not reported`. The web app is static Blazor WebAssembly; it does not require a hosted application server after publication.

## CLI

Run a command from the repository root with `dotnet run --project src/World.GOV.Cli -- <command>`.

    countries list
    incident show DK-1849-001
    incident show DK-1849-001 --view developer
    history DK
    compile DK --at 1850-01-01
    diff DK@1848 DK@1850
    trace DK-1915-001
    diagnostics DK
    government constitution run constitution-monarchy
    government constitution legislation --dry-run
    government economy --dry-run
    standards list
    translations status
    validate
    export --output publish-data
    real-history
    real-blame countries/denmark/incidents/DK-1849-001.json

Virtual history IDs use the `SIM-` prefix and are explicitly fictional. `history --include-classified` prints a fictional redaction notice and does not access or claim to reveal classified information. Domain diagnostics never determine the technical build exit code.

Use `history DK --at 1849-06-05` to see the documented constitutional period and related records. The portal offers the same as-of view and comparison from country pages and the historical timeline. [Historical Time Travel guide](docs/historical-time-travel.md)

The [constitutional simulations guide](docs/constitutional-runtime.md) shows how to preview a succession, coalition or charter change and save its local audit. Try the [fictional permit dispute](docs/legislative-runtime.md) to trace a law from a vote through amendment and judicial review. The [fictional procurement ledger](docs/economic-runtime.md) follows a low bid through insolvency and transfer, with unpaid invoices still on the books.

## Data contract

Each `countries/<slug>/country.json` manifest lists its supported locales and relative incident and standard files. Each country also has a `sources.json` registry. Incidents store one or more `countryIds`, a structured date with calendar, precision, optional range, and display text, plus stable source IDs. Every published incident needs a factual summary, evidence status, and at least one registered HTTPS source. Related records use a typed link with an incident ID and a short label. The validator resolves source, standard, and cross-country incident references. It validates URL structure, but a maintainer must still review source reachability and historical accuracy.

Run the validator before exporting. Exports use a consistent file order. Set `SOURCE_DATE_EPOCH` to fix the manifest timestamp for a reproducible build. The browser uses that timestamp to fetch fresh JSON after publication.

## Help World.GOV Conquer the World

The [registered country catalog](https://razorsixfive.github.io/World.GOV/countries) shows the histories already represented. The remaining world is awaiting administrative registration.

You do not need to be a programmer. Start with one sourced historical incident using the [data-only country template](templates/NO_COUNTRY) and [country guide](docs/contributing/country-module.md). Document achievements, successful reforms, administrative failures or institutional evolution. [Germany](countries/germany/country.json) demonstrates the data-only path; [Denmark.NET](src/Denmark.NET/README.md) is the optional executable example.

- [Find open country opportunities](https://github.com/Razorsixfive/World.GOV/issues?q=is%3Aissue%20is%3Aopen%20label%3Acountry-module) or [propose your own country](https://github.com/Razorsixfive/World.GOV/issues/new?template=country-proposal.yml).
- Read the [editorial guidelines](docs/editorial-policy.md) and [translation guide](docs/contributing/translations.md).
- Contribute [administrative patterns](docs/contributing/administrative-pattern.md) or a [fictional agency](docs/contributing/government-agency.md).
- Exercise the fictional [constitutional right to revolution](government/constitution/README.md) by forking under the real MIT license.

**Participation remains voluntarily mandatory.** If one incident sounds like enough bureaucracy for now, that’s a perfectly good first pull request. [Published contribution issues](docs/community/README.md) · [Code of Conduct](CODE_OF_CONDUCT.md)

## Contribute a translation

English is the default and the complete source language. English and Danish are maintained; other languages can be contributed in small pull requests. Create a blank website language file with `dotnet run --project src/World.GOV.Cli -- translations new de-DE --name Deutsch --english-name German`, fill in any values, and run `validate`. Missing entries use English automatically. Read [the translation guide](docs/contributing/translations.md) for public incident translations, formatting slots, previews, and the English-only developer boundary. The About page shows website translation progress.

## GitHub Pages

The deployment workflow runs on pushes to `main`. In the repository settings, select **GitHub Actions** as the Pages build source. The workflow builds and validates the reviewed source, exports JSON, publishes Blazor WebAssembly, sets the repository base path, and adds a `404.html` SPA fallback. Pull request workflows have read-only repository permissions and do not deploy.

## Project map

- `src/World.GOV.Core` — shared domain and publication contracts
- [src/Denmark.NET](src/Denmark.NET/README.md) — compile-time reference country module with executable fictional policies and satirical regression tests
- `src/World.GOV.Tooling` — content loading, validation, diagnostics, and export
- `src/World.GOV.Cli` — command-line history, trace, diagnostics, and content tools
- `src/World.GOV.Web` — static Blazor WebAssembly portal
- `src/World.GOV.Mcp` — local stdio content tools and optional isolated draft staging
- `src/World.GOV.Analyzers` — optional satirical C# diagnostic and local package
- `countries` — country manifests, incidents, and GOV standards
- `government` — fictional constitution, agency manifests, scenarios and administrative patterns
- `schemas` — JSON Schema documents for version 1 country and incident records
- `docs` — GDD and architecture/contributor notes

## Engineering limits

Open **Developer → Engineering** (`/engineering`) to explore project references, publication, fictional operations, MCP draft review and federation consent. The [measurement report](docs/specifications/revision-5.17-implementation.md) explains the archived local results, synthetic workload and limits. [Architecture decision](docs/architecture/ADR-029-engineering-portal.md)

Technical build failures remain real. GOV diagnostics are satire and are exported separately. The site has no backend, visitor code execution, login, or live government-system access. The regression suite covers the content and export pipeline, portal data loading, shared-country records, translations, and timeline ordering. The analyzer uses a separate local package, and MCP and federation run through separate local entry points.

The optional repository automation is a separate offline-capable process, not a browser backend. It cannot recover money or solve a problem by changing a status. Bounded public event sampling now handles issues, pull requests, pushes, forks and verified reopening of bot-owned fictional cases. Versioned state archival and specialized agency records are implemented; the [operating guide](docs/government-operations.md) describes actual limits and activation requirements.

## Release

Run `powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Publish-Release.ps1` to restore, build, test, validate, export, and package a static site under `.artifacts/releases`. The execution-policy option applies to that process only. Each failure stops the release. The ZIP is for an HTTP static host; opening its HTML directly from disk does not run WebAssembly correctly.

Revision 4.12 records the local release candidate, production compatibility checks and remaining steps before a stable release. The deployment guide covers first-time initialization and recovery for existing installations. [Release readiness report](docs/specifications/revision-4.12-implementation.md) · [Changelog](CHANGELOG.md) · [Government release and recovery](docs/government-release.md)

The original design document is available for context. Project code and writing use the MIT license. External sources retain their own terms. [Design document](docs/World.GOV_GDD_v0.3_EN.md) · [Governance](GOVERNANCE.md) · [License](LICENSE)
