# Contributing a government agency

An agency is usually one JSON file. Give it a job and choose the events it should handle. If you're adding history or translating the site, start with those guides. [Country modules](country-module.md) · [Translations](translations.md)

## Data-only agency

Copy `templates/NO_AGENCY/agency.json` to `government/agencies/<slug>/agency.json`. Choose a stable uppercase identifier, parent authority, name, mandate, motto and an emblem from the existing original shield symbol set. The default parent is `EXECUTIVE`; agency parent cycles are rejected.

Each subscription pairs an event with an operation. To hand the case to another office, set both `nextAgency` and `nextEvent` and check that the receiving office subscribes to that event. A valid agency shows up automatically in the CLI, the static export, the organization chart and `/government/agencies/<ID>`.

Operations are registered in `OperationRegistry`: documentation, investigation, legitimacy audit, funding approval/rejection, justification, retention review, committee formation, responsibility referral, success announcement, closure, reopening, budget revision and deadline extension. Manifests cannot specify commands, assemblies, scripts or arbitrary executable handlers. Unknown JSON properties and unknown operation names fail validation.

Policy references are scoped, such as `DK:GOV-003` or `DE:GOV-DE-002`. Adoption in a fictional agency does not change the historical country's sovereignty or the standard's scope. A pattern may reference reviewed standards; historical links require evidence and editorial review.

`reportTemplate` permits `{decision}`, `{case}` and `{agency}`. It is text, not executable code or HTML. Translate public names, mandates, mottos and explanations by adding their canonical English strings to `locales/en-US.json` and translations to `locales/da-DK.json`. Unavailable translations fall back to English. Developer terminology and signed report bodies remain English. Public pattern names, descriptions and findings use the website catalogs.

Optional schedules contain `cadence` (`daily`, `weekly`, `monthly`) and a subscribed `eventType`. `government tick` executes each period at most once, obeying the global and agency controls. Scheduled processing requires both `enabled` and `scheduledOperations`; `--dry-run` previews proposed period operations without saving.

## Scenarios and policies

Add a `government/scenarios/*.json` file with stable case IDs, fictional complaints and initial agency events. Repeated execution cannot create those cases again. Events carry case/correlation/causation IDs, timestamps and depth. The engine retains pending work when actual per-run, agency or depth limits are reached. Raising a fictional budget cannot raise those limits.

Use only fictional complaints. Do not import issue bodies or personal data as scenarios. Administrative closure does not solve a problem. Preserve that distinction and all original budgets, deadlines and audit decisions. Content authors can add a scenario using existing handlers; new behavior requires reviewed code and tests.

## Executable extension

Implement `IAdministrativeOperation` in a reviewed compile-time component and register it explicitly through `OperationRegistry`. `Execute(OperationContext)` returns a new case and explanation; it receives no publisher, credential or command executor. The engine rejects changes to protected case identity, original complaint, provenance, public-release consent, original budget/expenditure and original deadline. See `BudgetOperation` and `DeadlineOperation` for production examples and `CompileTimeExecutableExtensionUsesTheSameValidatedAgencyContract` for the extension test.

Do not add a project per ministry or a runtime assembly loader. Operations must be pure, bounded and cancellation-friendly at operation boundaries. Specialized long-running handlers need an explicit cancellable contract before introduction.

## Review

Run `dotnet run --project src/World.GOV.Cli -- validate`, then the government tests and the full suite. Frontend contributors should verify the shared dynamic agency page, case timeline, English fallback and narrow viewport layout. Security contributors should review public projection eligibility, state integrity, limits and future external publication boundaries. Administrative pattern authors should document actual consequences, failure modes and tests without claiming that a prose pattern has a dedicated executable implementation.


## Permit counter authority

The [maintenance handoff](../specifications/revision-7-maintenance.md) covers the four counter ministries. The checked-in `monthlyCounterReviews` flag schedules four independent BPA intakes per UTC month. Set it to false to pause new monthly intake while existing referrals drain. No research policy is required for these cases. The loader checks each service and permit event against its reviewed owner and successor. Keep the corresponding BPA, DPA and MFA subscriptions together with the ministries. To pause new work, set the relevant manifest's `enabled` to false. Leave the manifest and subscriptions present for archives. The engine holds pending work for a paused recipient. Restore that recipient and drain the queue before retiring any route. A free-standing timer or scenario cannot seed a counter edge.

## Synthetic intelligence desks

Declare an optional `intelligenceDesks` array in a reviewed agency manifest. Each desk has a globally unique `SIM-` identifier, a role (`assessment` or `verification`) and a fictional clearance level from 0 to 3. An optional `country` must identify an accepted country in validated content. Omitting it identifies a global desk. A single agency may host one desk of each role.

```json
{ "id": "SIM-EXAMPLE-REVIEW", "role": "verification", "clearance": 2, "country": "DK" }
```

Subscribe the reviewing agency to a distinct event with operation `signal.review`. Point the assessing route’s `nextAgency` and `nextEvent` at that subscription, then route the signed result back for `signal.verify`. Set `nextDay` on a route when its successor should wait for another UTC date. The existing agency and cross-agency switches and budgets apply. Desk IDs persist in signed findings, so preserve them across mandate changes. Clearance only models fictional report access.

A schedule may name a `scenario` whose single seed matches the schedule’s agency and event. The scheduler uses the template’s title, original objective and pattern references with a new period-derived case ID. The complete example and its fixture-only international exchange are documented in the [implementation report](../institutional-dysfunction.md).
