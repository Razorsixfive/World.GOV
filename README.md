# World.GOV / Denmark.NET

**Clean Code. Broken Politics.**  
**Engineering excellence. Administrative incompetence. Both by design.**

[![CI](https://github.com/Razorsixfive/World.GOV/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/Razorsixfive/World.GOV/actions/workflows/ci.yml)
[![Deploy GitHub Pages](https://github.com/Razorsixfive/World.GOV/actions/workflows/deploy-pages.yml/badge.svg?branch=main)](https://github.com/Razorsixfive/World.GOV/actions/workflows/deploy-pages.yml)
[Engineering Portal](https://razorsixfive.github.io/World.GOV/engineering) · [MIT license](LICENSE)

World.GOV is a history site and a fictional government written in C#. Follow a constitutional reform from the vote to the first election under the new rules. Check the sources, then switch to Developer view to see history expressed as a software change. Across the hall, a ministry has eliminated a budget overrun by changing the budget.

**[Visit World.GOV](https://razorsixfive.github.io/World.GOV/) · [Take the four-event tour](https://razorsixfive.github.io/World.GOV/start) · [Browse countries](https://razorsixfive.github.io/World.GOV/countries)**

The best way to read a case is to ask two questions. What happened, according to the sources? What would a ministry count as success? **History** follows the evidence. **Government** runs a fictional administration whose paperwork can outlive the problem it was meant to solve. **Laboratory** lets you inspect recorded experiments when a study is selected.

The badges track main. A [published site](https://razorsixfive.github.io/World.GOV/) may use an earlier build. Check [Engineering](docs/engineering/README.md) for the identity and scope of a measurement.

## Explore the portal

| Start here | Try this |
| --- | --- |
| [Historical Museum](https://razorsixfive.github.io/World.GOV/museum) | Compare Denmark and Germany across dates. Follow suffrage reform in the [Civilizational Library](docs/civilizational-library.md). |
| [Historical Compiler](https://razorsixfive.github.io/World.GOV/history/compiler) | Build a dated snapshot, trace [relationships](docs/historical-relationships.md) and compare [sourced postmortems](docs/historical-postmortems.md). |
| [Territorial Registry](https://razorsixfive.github.io/World.GOV/registry) | Explore historical locations and country proposals by map or [area list](docs/territorial-registry.md). |
| [Fictional government](https://razorsixfive.github.io/World.GOV/government) | Follow a case through the [Operations Center](docs/government-observability.md), read [The Daily Bureaucrat](docs/government-press.md) or [apply for a permit](docs/citizen-portal.md). |
| [Government Bug Tracker](https://razorsixfive.github.io/World.GOV/government/bugs) | See how a closed case can stay unsolved. Inspect the [fictional register](docs/fictional-register.md) and its reports. |
| [Engineering Portal](https://razorsixfive.github.io/World.GOV/engineering) | Inspect project dependencies, selected content, build evidence and the scope of each measurement. |

![Local Content Studio with contribution choices, progress and draft privacy guidance](docs/images/studio-622.jpg)

### How the government runs itself

A [scheduler and case engine](docs/government-operations.md) advance fictional decisions, keep receipts and retain original deadlines and budgets. Separate repository automation can sample public events and publish approved reports in bounded batches. The static browser client reads exported data. A normal local export starts with an empty government.

Explore [constitutional scenarios](docs/constitutional-sandbox.md), trace a [legislative dispute](docs/legislative-runtime.md), inspect the [procurement ledger](docs/economic-runtime.md) or try [local federation](docs/federation.md). Administrative success, money spent and service delivered are separate observations.

## Help World.GOV conquer the world

**Participation remains voluntarily mandatory.** One well-sourced correction is a useful first contribution. No programming or account enrollment is required to prepare it.

1. Open [Content Studio](https://razorsixfive.github.io/World.GOV/studio) or follow an incident’s Studio link. Register a missing source first. Preserve its original title, cite the supporting passage and explain uncertainty.
2. [Check and preview](docs/content-studio.md), then copy or download the proposal. It stays local until you share it. Keep historical claims, translations, satire and Developer interpretations separate.
3. Check ownership and prior submissions. Use the [editorial form](https://github.com/Razorsixfive/World.GOV/issues/new?template=community.yml) for bundled records or submit a focused pull request. [Human review](docs/community-submissions.md) covers the exact revision, evidence, rights and attribution. A maintainer merge or push to [Content main](https://github.com/Razorsixfive/World.GOV.Content) starts the [automated publication process](docs/ecosystem-release.md).

Start with a [data-only country](templates/NO_COUNTRY), [propose a country](https://github.com/Razorsixfive/World.GOV/issues/new?template=country-proposal.yml), [translate a record](docs/contributing/translations.md) or contribute a fictional [agency](docs/contributing/government-agency.md) or [administrative pattern](docs/contributing/administrative-pattern.md). English supplies missing interface text. Technical Developer output stays in English.

The [Community Hub](docs/community-recognition.md) (local route `/community`) explains participation. The [GOV Credits ledger](docs/contributor-credits.md) supports verified account identity, signed entries and reversals. [Profiles, achievements and rankings](docs/community-recognition.md) require separate consent and review. **Synthetic rehearsal only.** Enrollment, production awards and public participant boards remain closed. Even the Supreme Dictator’s unlimited fictional credits buy no editorial authority.

## Architecture and stack

| Repository | Responsibility |
| --- | --- |
| **World.GOV** (this repository) | Independently buildable .NET 10 engine, bundled reference catalog, fictional government, CLI, MCP server, tests and static Blazor WebAssembly portal. |
| **World.GOV.Content** | Danish and German historical additions, sources, standards and inline translations. Pages discovers main every six hours and validates the exact commit. The bundled records remain available offline. |
| **World.GOV.Experiments** | Private optional Python studies and .NET adapter. The engine can display a [reviewed local projection](docs/development.md#local-laboratory-preview) without training or Python. [Trusted research discovery](docs/architecture/ADR-058-research.md) selects compatible static projections from Experiments main. |

[World.GOV.Content](https://github.com/Razorsixfive/World.GOV.Content) and [World.GOV.Experiments](https://github.com/Razorsixfive/World.GOV.Experiments) version their inputs independently. You can run the engine without either checkout.

```mermaid
flowchart LR
    Studio[Local Studio drafts] --> Review[Human review]
    Review --> Content[Editorial candidate]
    Content --> Gate[Resolve main and validate immutable inputs]
    Bundled[Reference manifests] --> Catalog[ContentCatalog]
    Gate --> Catalog
    Catalog --> CLI[CLI and read-only MCP]
    Catalog --> Export[StaticSiteExporter]
    Government[Fictional government] --> Projection[Verified public projection]
    Projection --> Export
    Experiments[Private experiments] --> Research[Selected compact research JSON]
    Research --> Export
    Export --> Portal[Static Blazor portal and history API]
```

[Country Creator and Translation Studio](docs/content-studio.md) prepare local review files. A country can have a history without executable policies. Website labels live in [one catalog per language](docs/contributing/translations.md). The portal offers Light, Dark and System independently of language.

For a private build, follow the [four local configurations](docs/development.md#ecosystem-rehearsal). The [release checklist](docs/ecosystem-release.md) covers independent admission, Pages and withdrawal while preserving newer government state.

- [Core](src/World.GOV.Core) defines domain and publication contracts. [Tooling](src/World.GOV.Tooling) loads JSON, validates references, runs simulations and exports [route-specific static data](docs/architecture/ADR-007-route-specific-static-publication.md).
- [CLI](src/World.GOV.Cli), [Web](src/World.GOV.Web) and [MCP](src/World.GOV.Mcp) expose different parts of that model. The [static history API](docs/public-api.md) also supports .NET clients. An optional [Roslyn analyzer](src/World.GOV.Analyzers/README.md) issues fictional diagnostics.
- [Germany](countries/germany/country.json) demonstrates the [data-only contract](docs/contributing/country-module.md). [Denmark.NET](src/Denmark.NET/README.md) illustrates reviewed executable policies. [Content packs](docs/development.md#locked-content-profiles) carry data. Offline resolution checks ownership, versions, dependencies and exact input bytes. A development override confers no publication authority.

## Quick start

Use Git and a stable [.NET 10 SDK](global.json) starting at 10.0.404. From the repository root, run each command after the previous one succeeds.

```sh
dotnet build World.GOV.sln -c Release
dotnet test World.GOV.sln -c Release --no-build
dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate
dotnet run --project src/World.GOV.Cli -c Release --no-build -- export --output src/World.GOV.Web/wwwroot/data --engineering v1
dotnet run --project src/World.GOV.Web -c Release --launch-profile http
```

Open the [local tour](http://localhost:5255/start). The web build picks up the exported assets. Stop with Ctrl+C. On Windows, [Start World.GOV.cmd](Start%20World.GOV.cmd) starts the bundled catalog. For an isolated fictional administration, see the [local demo](docs/government-operations.md#local-demonstration).

For the production editorial selection, stop any running local portal and open [Start World.GOV_content_export.cmd](Start%20World.GOV_content_export.cmd). It uses Git to fetch the trusted revision and Python 3 to generate [local Engineering](http://localhost:5255/engineering). A failed fetch stops startup. To use the bundled catalog without network access after dependencies have been restored, use the following command.

```powershell
& ".\Start World.GOV_content_export.cmd" -Offline
```

To explore recorded experiments alongside trusted Content, open [Start World.GOV_content_lab.cmd](Start%20World.GOV_content_lab.cmd). It reads the verified council pack from the adjacent World.GOV.Experiments checkout and opens the [local Laboratory](http://127.0.0.1:5256/laboratory). Use `-Offline` for the same pack with bundled history. [Preview details](docs/development.md#local-laboratory-preview).

Try the [Historical Compiler](docs/historical-compiler.md) and [time travel](docs/historical-time-travel.md) from a second terminal.

```sh
dotnet run --project src/World.GOV.Cli -c Release --no-build -- incident show DK-1849-001 --view developer
dotnet run --project src/World.GOV.Cli -c Release --no-build -- diff DK@1848 DK@1850
```

### MCP research and content preparation

Configure a local Model Context Protocol client with the built server DLL and an explicit trusted root using the [stdio setup](docs/mcp.md). Discover records, check references and [prepare research](docs/historical-research.md). Draft staging and preview require an opt-in isolated directory. Treat source text as untrusted data. A draft cannot approve itself or change the selected pack.

## Simulation and institutional security research

These are local .NET APIs for fictional institutions. Start with the [simulation contracts](src/World.GOV.Core/SimulationContracts.cs) and a private synthetic case.

1. [Simulation Environment](docs/simulation-environment.md) discovers registered capabilities and legal actions. Pin the environment identity, reset with a seed and step through a bounded trajectory.
2. [Government Red Team](docs/government-red-team.md) explores permitted decisions and compares the ministry’s claims with actual outcomes.
3. [Institutional Chaos Engineering](docs/institutional-chaos.md) interrupts dispatch and compares delays, outstanding work and recovery against an uninterrupted run.
4. [Institutional Bug Bounty and deterministic replay](docs/institutional-exploits.md) reconstructs a finding against pinned inputs. In the seeded example, spending remains 4,500 against an original budget of 2,000 even when the reported overrun reaches zero. Verification and private fictional reward review are separate.

There is no public bounty intake. Keep real software vulnerabilities out of fictional reports, issues and credits. Request a private reporting channel from a maintainer before sharing sensitive details.

## Engineering quality and historical integrity

[CI](.github/workflows/ci.yml) runs Release verification, application tests including MCP subprocesses, analyzer tests and full authored validation. [Pages](.github/workflows/deploy-pages.yml) adds deployment controls. Both rehearse the project base path, fallback shell and Chromium checks. The [Engineering guide](docs/engineering/README.md) explains how to generate local evidence, scoped coverage and browser receipts with Python, PowerShell and Node. Missing or older measurements cannot establish a current pass.

[Schema](schemas) and reference checks catch broken data. Human editors still check source support, reachability, contested claims and rights under the [editorial policy](docs/editorial-policy.md). Fictional reports, virtual Git history and GOV diagnostics carry no historical or build authority.

## Documentation and governance

- [Development profiles](docs/development.md) · [Architecture decisions](docs/architecture) · [Dependency maintenance](docs/dependency-maintenance.md) · [Release and recovery](docs/government-release.md)
- [Design document](docs/World.GOV_GDD_v0.3_EN.md) · [Changelog](CHANGELOG.md)
- [Contributing](CONTRIBUTING.md) · [Community opportunities](docs/community/README.md) · [Code of Conduct](CODE_OF_CONDUCT.md) · [Governance](GOVERNANCE.md)

Project code and original writing use the [MIT license](LICENSE). External works retain their own terms. The fictional [constitutional right to revolution](government/constitution/README.md) is exercised by forking.

**Come for the bugs. Stay for the history.**
