<!-- worldgov-community:cross-country -->
## Administrative invitation (fictional)

The administration has approved a small unit of useful work. This real contribution remains voluntary and subject to normal review.

## Scoped contribution

Review one pair of existing incidents concerning a shared event. Propose a typed relation with a precise label and source support; explain whether it establishes context or actual causation. Reuse existing records and IDs. Add only the reviewed relationship and its regression coverage.

Read [the relevant guide](https://github.com/Razorsixfive/World.GOV/blob/main/docs/contributing/country-module.md), [editorial policy](https://github.com/Razorsixfive/World.GOV/blob/main/docs/editorial-policy.md) and [contributor rules](https://github.com/Razorsixfive/World.GOV/blob/main/CONTRIBUTING.md). Search open and closed issues for overlapping work before starting.

## Acceptance

One reviewable contribution meeting the guide, preserving stable identifiers and historical/satirical separation. Explain sources or translations reviewed, files changed and checks run. A proposal can precede implementation; no fake activity or new country placeholders.

Run from the root with .NET 10:

```text
dotnet run --project src/World.GOV.Cli -- validate
dotnet run --project src/World.GOV.Cli -- government validate
dotnet build World.GOV.sln --configuration Release
dotnet test World.GOV.sln --configuration Release --no-build
```
