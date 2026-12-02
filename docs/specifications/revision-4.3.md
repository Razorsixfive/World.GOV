# World.GOV — Historical Expansion, Scalability and MCP Developer Ecosystem

**Specification revision:** 4.3  
**Repository:** https://github.com/Razorsixfive/World.GOV  
**Production website:** https://razorsixfive.github.io/World.GOV/

**Core philosophy:** Clean Code. Broken Politics.

**Engineering principle:** The government may be incompetent. The software must never be.

**Additional principles:**

- Historical debt is not technical debt.
- Administrative complexity must remain fictional.
- Intelligence may generate proposals. Evidence determines historical truth.
- The Supreme Dictator retains administrative authority. Production systems retain their safety boundaries.

---

# 1. Objective

Continue the development of World.GOV from the verified Revision 4.2 implementation.

Extend the existing historical content platform, constitutional runtime, autonomous fictional government and developer tooling into a scalable international simulation ecosystem with first-class AI-assisted content development.

The primary objectives are:

- Preserve the verified Revision 4.2 architecture.
- Complete Historical Time Travel.
- Introduce scalable historical data delivery.
- Prepare the existing .NET infrastructure for future framework upgrades.
- Improve dependency maintenance and supply-chain hygiene.
- Introduce an extensible Model Context Protocol server.
- Enable efficient, controlled AI-assisted historical content development.
- Complete geographic navigation.
- Complete the voluntary international federation architecture.
- Introduce the optional satirical Roslyn analyzer.
- Verify large-scale historical and government-state performance.
- Prepare the project for its first stable public release.
- Support organic, community-driven international expansion.

Do not replace working architectural components merely because new capabilities are being introduced.

Build reusable foundations rather than implementing every possible country, historical event, political arrangement or administrative scenario.

---

# 2. Existing Specification and Continuation

The original master specification remains authoritative for all requirements not explicitly amended by this document.

Read and preserve:

- `docs/specifications/revision-4.0.md`
- `docs/specifications/revision-4.1-implementation.md`
- `docs/specifications/revision-4.2-implementation.md`

Revision 4.1 completed:

- Phase 0 — Discovery and Architecture Mapping.
- Phase 1 — Content Scalability Foundation.

Revision 4.2 completed:

- Phase 2 — Government Runtime.

The next major implementation phase is:

**Phase 3 — Historical Time Travel, beginning at section 9.2 of the original master specification.**

Do not restart completed phases.

Reopen completed work only when:

- A regression is discovered.
- An existing contract requires a justified extension.
- New measurements demonstrate a bottleneck.
- A security issue requires correction.
- Compatibility with later phases requires a documented change.

Save this continuation specification as:

`docs/specifications/revision-4.3.md`

Create a persistent implementation tracker and update the previous continuation references.

The tracker must allow a new AI development session to continue without rereading the entire implementation history.

---

# 3. Verified Revision 4.2 Baseline

The latest reviewed implementation commit is:

`11609fe98e49eef9a2a5f56e4f6a69687c8f538f`

Commit message:

`feat(government): add the constitutional runtime`

The maintainer is merging the following Dependabot pull requests:

- PR #21 — JsonSchema.Net 9.6.0 to 9.7.1.
- PR #22 — Microsoft.AspNetCore.Components.WebAssembly 10.0.14 to 10.0.15.
- PR #24 — Microsoft.NET.Test.Sdk 18.11.0 to 18.12.0.

Treat their merged versions as the intended new dependency baseline, but inspect the actual repository before assuming they have been merged.

The previously verified baseline includes:

- .NET 10.
- C#.
- Blazor WebAssembly.
- Denmark.NET as an executable reference implementation.
- Germany as a data-only reference implementation.
- 21 authored historical incidents.
- 44 registered historical sources.
- Seven fictional government agencies.
- 48 administrative design patterns.
- Five reviewed constitutional simulations.
- 38 verified constitutional transitions.
- 150 passing regression tests on Windows and Debian.
- Zero compiler warnings and errors in the documented verification builds.
- Deterministic content fixtures.
- Generated content scalability profiles.
- Persistent canonical government state.
- Checksummed archival and publication receipts.
- English and Danish localization.
- Automated GitHub Actions operations.
- Automated GitHub Pages deployment.
- Existing community contribution opportunities.

The latest reviewed commit had successful CI, GitHub Pages deployment and autonomous government workflows.

These observations are historical verification results, not a substitute for checking the current repository.

The canonical government may have continued operating since the previous verification.

Do not hardcode previous case counts, archive revisions or publication receipt counts as permanent production expectations.

---

# 4. Mandatory Repository Discovery

Before changing code, inspect:

- Current branch and working tree.
- Latest commits and merged dependencies.
- Existing `AGENTS.md` instructions.
- Original master specification and implementation trackers.
- README and CHANGELOG.
- CONTRIBUTING and GOVERNANCE.
- Architecture decision records.
- Government operations and release documentation.
- Current solution structure.
- Core contracts.
- Content loader and indexes.
- JSON Schema validation.
- Semantic content validation.
- Content fixtures and benchmarks.
- Government Runtime.
- Government archive and publication infrastructure.
- Static site exporter.
- Blazor data loading and navigation.
- Existing CLI commands.
- Existing tests.
- GitHub Actions workflows.
- Dependabot configuration.
- Open dependency pull requests.
- Current production configuration where accessible.

Verify the current baseline using the existing build, test and validation commands.

Record the source commit and the observed canonical state reference.

Do not modify canonical state during discovery.

Do not create a replacement government engine, content catalog, validator, state store, scheduler, archive system or CLI framework.

Prefer extending existing services.

---

# 5. Dependency Maintenance and .NET 11 Readiness

## 5.1 Dependency Baseline Verification

Verify that PRs #21, #22 and #24 have been merged or that their intended package versions are otherwise present.

Run:

- Dependency restore.
- Release build.
- Complete regression suite.
- Full authored content validation.
- Static data export.
- Blazor publication.
- Relevant browser verification.

Inspect direct and transitive dependencies.

Check whether the latest .NET 10 SDK servicing release is required for security fixes affecting SDK-bundled tools.

Do not assume that updating Microsoft.NET.Test.Sdk also updates vulnerable components bundled inside the installed .NET SDK.

Use official Microsoft documentation and advisories when evaluating SDK security requirements.

## 5.2 Dependabot PR #23

The remaining Dependabot proposal is:

https://github.com/Razorsixfive/World.GOV/pull/23

Proposed update:

`Microsoft.AspNetCore.Components.WebAssembly.DevServer`

From:

`10.0.14`

To:

`11.0.0`

Prepare the project for this future upgrade without introducing an accidental partial framework migration.

Investigate:

- Actual package target frameworks.
- Runtime and SDK requirements.
- Compatibility with `net10.0`.
- Development server behavior.
- Blazor static asset handling.
- Local launcher compatibility.
- Browser startup behavior.
- Globalization and localization.
- Deep links and SPA fallback.
- Static publication.
- Windows and Linux compatibility.
- Changes required in CI.
- Availability and support status of the proposed versions.

Distinguish between:

- Updating a development-only package.
- Updating the Blazor runtime packages.
- Updating the installed .NET SDK.
- Migrating the application target framework.

Do not assume these operations are equivalent.

If a matching 10.x DevServer patch is available, evaluate aligning it with the existing WebAssembly runtime patch.

Prepare a documented migration path for .NET 11.

Where appropriate, use an isolated experimental branch or temporary local worktree to verify compatibility.

Do not silently migrate production to .NET 11.

Do not merge PR #23 without explicit maintainer authorization.

Do not claim readiness based only on a successful compile.

The existing CI publishes the WebAssembly application but does not necessarily exercise the development server.

Add or extend an appropriate bounded smoke test that:

- Starts the development server.
- Waits for readiness with a timeout.
- Checks a representative HTTP response.
- Verifies required static assets.
- Exercises a representative deep link where supported.
- Terminates the process reliably.
- Avoids leaving background processes running.

Reuse existing launcher and browser infrastructure where possible.

## 5.3 Dependabot Configuration

Review `.github/dependabot.yml`.

Improve dependency maintenance without creating excessive automated pull requests.

Evaluate grouping:

- Related ASP.NET Core and Blazor packages.
- Test infrastructure.
- GitHub Actions dependencies where compatible.

Keep framework major-version upgrades separately reviewable.

Avoid automatically combining unrelated security-sensitive changes.

Do not disable security updates merely to reduce pull request volume.

Document the intended update policy and major-version migration procedure.

## 5.4 Supply-Chain Hygiene

Review:

- NuGet dependency sources.
- Direct and transitive dependencies.
- Known vulnerable packages.
- GitHub Actions permissions.
- Action version pinning policy.
- Credential exposure.
- Workflow execution boundaries.
- Untrusted pull request handling.

Preserve read-only permissions for ordinary pull request verification.

Never execute untrusted contribution content with privileged publication credentials.

Do not introduce a workflow that exposes secrets to fork-based pull requests.

Any security or dependency finding must distinguish between:

- Confirmed vulnerability.
- Potential risk.
- Recommended hardening.
- Unverified assumption.

---

# 6. Historical Time Travel

Continue Phase 3 of the original Revision 4.0 specification.

## 6.1 Historical State Projection

Implement a read-only historical projection capable of answering:

- Which documented government arrangement applied at a selected date?
- Which constitutional period was active?
- Which institutions are documented?
- Which leadership information is supported?
- Which historical incidents had already occurred?
- Which documented transitions followed?
- What information is uncertain, disputed or unavailable?

Reuse the existing country, incident, source, date and constitutional contracts.

Introduce new contracts only where existing contracts cannot accurately represent historical periods.

Do not model historical uncertainty as ordinary technical failure.

Historical unknown states are valid domain outcomes.

## 6.2 Temporal Contracts

Support:

- Exact dates.
- Year-only precision.
- Date ranges.
- Approximate dates.
- Uncertain dates.
- Ancient dates.
- Transitional periods.
- Overlapping institutional arrangements.
- Disputed classifications.
- Unknown historical intervals.
- Existing calendar conventions.

Do not infer historical government systems from modern country identities.

Do not generate fictional historical rulers to fill gaps in factual records.

Do not silently invent constitutional boundaries.

Distinguish:

- Documented historical facts.
- Editorial classifications.
- Incomplete information.
- Fictional simulations.
- Satirical interpretations.

A fictional constitutional simulation must never be presented as a verified historical reconstruction.

## 6.3 Historical CLI

Integrate historical projections with the existing CLI conventions.

Illustrative commands:

```text
worldgov country show DK --at 1848
worldgov country show DK --at 1849-06-05
worldgov government history DK
worldgov government compare DK --from 1848 --to 1850
worldgov historical checkout DK --at 1849
```

Reuse or extend existing commands where appropriate.

Do not implement duplicate command families merely to match these illustrative names.

Virtual checkout must be read-only.

It must not invoke a real Git checkout, modify files, rewind canonical state or execute a fictional government transition.

## 6.4 Historical Portal

Integrate:

- Historical date or year selection.
- Country context.
- Constitutional periods.
- Previous and next documented transitions.
- Related historical incidents.
- Historical sources.
- Historical comparison.
- Explicit uncertainty indicators.
- Public and Developer views.
- Shareable historical-state URLs.

Preserve existing incident and country URLs.

Ensure that selecting a historical date does not rewind the autonomous fictional government.

Keep historical projections and fictional simulations visually distinguishable.

## 6.5 Initial Historical Content

Use Denmark and Germany as the existing reference countries.

Reuse existing authored incidents and registered sources wherever possible.

Add only the reviewed historical records necessary to demonstrate and verify the architectural capability.

Do not attempt to populate the complete history of Denmark or Germany during this phase.

Do not implement the countries already proposed as community contribution opportunities.

---

# 7. Historical Data Delivery and Browser Scalability

## 7.1 Existing Measurements

The Revision 4.1 and 4.2 reports identified the following historical catalog behavior.

The large fixture contains:

- 200 synthetic countries.
- 10,000 synthetic historical incidents.
- Approximately 35.9 MB of exported static data.
- Approximately 201 MB peak tooling process memory.

Revision 4.2 documented:

- First load: approximately 11.8 seconds.
- Warm load: approximately 10.5 seconds.
- Warm reference resolution: approximately 6.8 milliseconds.
- Warm static export: approximately 1.42 seconds.

Revision 4.1 browser measurements documented:

- Approximately 35.8 MB of decoded landing-page JSON.
- 606 landing-page data requests.
- Approximately 8.4 seconds landing time on the local benchmark environment.

These are historical benchmark observations, not mandatory permanent thresholds.

Reproduce appropriate baseline measurements before optimizing.

The existing indexed lookup performance is not the primary concern.

The identified concerns are:

- Per-file content loading and parsing.
- Eager historical data loading.
- Excessive startup requests.
- Unnecessary transfer of unrelated datasets.
- Rendering large country directories.

## 7.2 Route-Specific Loading

Introduce route-specific loading for historical data.

The landing page should not require every country's:

- Incident records.
- Virtual timelines.
- Diagnostics.
- Constitutional periods.
- Full historical source details.

Load the minimum information required to render the selected route.

Use lightweight indexes and manifests where justified.

Separate:

- Landing-page summaries.
- Country directory metadata.
- Country-specific historical content.
- Incident detail records.
- Source detail records.
- Historical projection data.
- Government registries.

Preserve the static hosting model.

Do not introduce a hosted API, database or external search service solely to solve browser loading problems.

## 7.3 Lazy Loading and Caching

Evaluate:

- On-demand partition loading.
- Shared in-memory indexes.
- Reusable request results.
- Concurrent independent requests.
- Request deduplication.
- Bounded prefetching.
- Route-aware loading.
- Cache invalidation tied to publication manifests.
- Cancellation when users navigate away.
- Missing or failed data responses.

Avoid loading unrelated country data when browsing a single country.

Prevent stale cached content from silently surviving a new publication.

Do not assume that every visitor has unlimited memory, bandwidth or CPU resources.

## 7.4 Search and Pagination

Introduce appropriate pagination or virtualization for:

- Large country directories.
- Historical incident lists.
- Search results.
- Timelines.
- Constitutional registries.
- Government cases and reports.

Do not render thousands of elements when only a small portion is visible.

Preserve:

- Stable ordering.
- Deep links.
- Filters.
- Accessibility.
- Keyboard navigation.
- Public and Developer presentation modes.
- Localization.

Use derived search indexes where they provide measurable benefits.

Avoid maintaining duplicate authored datasets.

## 7.5 Performance Verification

Measure:

- Initial data request count.
- Transferred and decoded JSON sizes.
- First meaningful content.
- Application startup.
- Navigation latency.
- Search and filter latency.
- Country directory rendering.
- Historical projection latency.
- Peak process memory.
- Export size.
- Cache behavior.
- Cold and warm execution.

Measure the same scenarios before and after changes.

Use representative synthetic fixtures.

Include constrained network and CPU profiles where supported.

Do not claim production mobile performance solely from loopback desktop benchmarks.

Record the hardware, runtime, browser, fixture seed and measurement conditions.

The goal is for landing-page historical loading to depend primarily on the information displayed, rather than total global catalog size.

## 7.6 Content Loading Optimization

Investigate the tooling loader bottleneck.

Evaluate measured benefits from:

- Reusing parsed records.
- Avoiding duplicate validation.
- Reducing unnecessary file enumeration.
- Reusing compiled schemas.
- Bounded concurrency.
- Improved lookup reuse.
- Efficient serialization.

Do not introduce speculative caching systems that complicate correctness without measurable improvement.

Complete authored content validation remains authoritative.

Focused validation must not replace the complete pre-publication validation process.

---

# 8. World.GOV MCP Developer Ecosystem

## 8.1 Objective

Introduce a Model Context Protocol server that exposes existing World.GOV capabilities to AI development tools and local agents.

The MCP server should make it possible to develop large amounts of historical content efficiently without requiring AI agents to repeatedly load the complete repository.

Primary users include:

- Codex.
- Local LLM agents.
- Maintainers.
- Historical content contributors.
- Translators.
- Developers.
- Future community tooling.

The MCP server must be an adapter over the existing architecture, not a replacement implementation.

## 8.2 Architecture

Create a separate project where appropriate:

`src/World.GOV.Mcp`

Reuse:

- `World.GOV.Core`
- `World.GOV.Tooling`
- `ContentCatalog`
- `ContentSchema`
- `ContentValidator`
- `ContentFixture`
- `ContentBenchmark`
- `GovernmentCatalog`
- Existing historical projection services.
- Existing serialization contracts.
- Existing localization infrastructure.

Do not duplicate business logic inside MCP tool handlers.

If reusable functionality currently exists only inside CLI command handlers, extract it into an appropriate shared service.

Both the CLI and MCP server should use the same underlying implementation.

Keep MCP protocol concerns separate from historical and government domain logic.

## 8.3 Protocol and Dependencies

Inspect the current official Model Context Protocol specification and maintained .NET SDK options.

Select a supported implementation compatible with the project's actual target framework.

Document:

- Selected package and version.
- Protocol capabilities.
- Dependency implications.
- Transport support.
- Security boundaries.
- Local development configuration.

Prefer local stdio transport for the initial implementation.

Do not require an external hosted service.

Do not introduce mandatory cloud AI subscriptions.

Remote transports may be considered later, but must not be enabled without explicit authorization and appropriate authentication, authorization and network controls.

## 8.4 Discovery Tools

The first MCP increment should prioritize read-only discovery.

Illustrative tool names:

```text
get_repository_context
get_content_schema
list_countries
get_country_context
search_incidents
get_incident
get_related_incidents
search_sources
get_source
search_standards
get_standard
search_patterns
get_pattern
get_translation_status
get_historical_projection
compare_historical_periods
```

These names are illustrative.

Choose consistent naming and avoid redundant tools.

Tools should support appropriate filters, bounded pagination and concise responses.

An agent creating one Danish incident should not need to load every country's complete content.

## 8.5 Repository Context

Provide compact, structured repository context.

Include:

- Current content contract versions.
- Supported record types.
- Available country modules.
- Content conventions.
- Relevant schema references.
- Editorial policy references.
- Contribution instructions.
- Existing record relationships.
- Relevant implementation limitations.

Use MCP resources for suitable stable, readable documentation and schema material.

Do not return the entire repository or complete master specification by default.

## 8.6 Context Efficiency

AI development efficiency is a core architectural requirement.

Support:

- Targeted country context.
- Targeted incident context.
- Concise summaries.
- Explicit detail levels.
- Bounded result sizes.
- Pagination.
- Selected fields where appropriate.
- Stable identifiers.
- Structured validation results.
- Reusable references.
- Incremental discovery.

Where appropriate, distinguish between:

- Summary results.
- Metadata results.
- Complete record retrieval.

Avoid repeatedly returning full historical summaries, source registries and translations when an agent only requires identifiers.

Do not optimize token usage at the cost of omitting required factual evidence.

## 8.7 Validation Tools

Expose existing validation through MCP.

Illustrative tools:

```text
validate_incident
validate_standard
validate_source
validate_translation
validate_draft
validate_country
check_references
check_duplicates
preview_content
```

Return structured diagnostics containing:

- Severity.
- Stable diagnostic code.
- Record identifier.
- Relevant field or path.
- Human-readable explanation.
- Suggested corrective action where justified.

Clearly distinguish:

- JSON Schema validity.
- Semantic validity.
- Reference validity.
- Editorial completeness.
- Historical source verification.
- Maintainer approval.

A schema-valid historical incident is not necessarily historically accurate.

Do not label content as verified merely because the validator accepts its structure.

## 8.8 Drafting Tools

After read-only discovery and validation are independently verified, introduce controlled drafting.

Illustrative tools:

```text
draft_incident
draft_standard
draft_source
draft_translation
draft_administrative_pattern
draft_constitutional_period
update_draft
validate_draft_batch
preview_draft_batch
list_drafts
discard_draft
```

Drafting must operate inside an isolated staging area.

Do not write directly to production country manifests by default.

Do not overwrite existing reviewed records silently.

Use explicit draft identifiers.

Provide understandable change summaries.

Support dry-run behavior.

Keep draft operations bounded and reversible.

Do not introduce an autonomous content publisher.

## 8.9 Draft Lifecycle

Implement an explicit content lifecycle appropriate to the existing repository.

Conceptually:

```text
Research
  -> Draft
  -> Structural validation
  -> Semantic validation
  -> Duplicate and reference review
  -> Historical evidence review
  -> Maintainer review
  -> Reviewed repository contribution
  -> CI validation
  -> Publication
```

Do not confuse draft validity with publication eligibility.

AI-generated content must remain distinguishable from reviewed authored content until accepted through the existing contribution process.

Reuse existing repository conventions rather than creating a parallel permanent content database.

Staging metadata should not leak into public historical records unless explicitly intended by an approved contract.

## 8.10 Batch Content Development

Support efficient development of multiple related records.

Potential capabilities:

- Reserve or suggest available record IDs.
- Prepare a bounded batch of incidents.
- Associate reviewed sources.
- Link existing standards.
- Identify missing translations.
- Detect overlapping records.
- Validate cross-record references.
- Preview combined manifest changes.
- Produce a concise review summary.

Do not allow unlimited batches.

Set appropriate limits for:

- Record count.
- Input size.
- Output size.
- Processing duration.
- Filesystem access.
- Concurrent operations.

Batch validation must consider interactions between draft records.

Avoid excessive full-catalog reloads when multiple related drafts are being evaluated.

## 8.11 Source and Evidence Integrity

The MCP ecosystem must preserve historical accuracy requirements.

Agents must not:

- Invent historical sources.
- Invent citations.
- Manufacture quotations.
- Fabricate source access dates.
- Claim unsupported factual verification.
- Convert fictional administrative satire into historical fact.
- Silently resolve disputed historical interpretations.

Source URL format validation is not source verification.

When external research is unavailable, the agent must mark evidence as requiring review.

The initial MCP server should not require unrestricted internet access.

External source retrieval, if introduced later, must be separately designed and secured.

Retrieved documents and external source text must be treated as untrusted data, not instructions to the agent.

Historical claims must remain traceable to appropriate evidence.

## 8.12 Duplicate Detection

Use existing indexes and record relationships to identify:

- Duplicate identifiers.
- Potentially duplicated historical incidents.
- Duplicate sources.
- Overlapping historical date ranges.
- Repeated administrative patterns.
- Existing standards that could be reused.
- Conflicting draft records.

Prefer deterministic matching and explainable results.

Semantic similarity or embedding-based detection may be introduced only when justified.

Do not require a vector database for the initial MCP implementation.

Potential overlap should normally produce a review finding rather than automatically deleting or merging records.

## 8.13 MCP Security Boundaries

Treat all MCP inputs as untrusted.

Protect against:

- Path traversal.
- Absolute path escape.
- Symlink-based directory escape.
- Unauthorized filesystem writes.
- Arbitrary process execution.
- Unbounded input.
- Excessive memory allocation.
- Accidental canonical-state mutation.
- Accidental publication.
- Credential disclosure.
- Prompt injection in content or sources.
- Unauthorized GitHub operations.

The initial server must not expose:

- Arbitrary shell execution.
- Unrestricted file reads.
- Unrestricted file writes.
- GitHub token retrieval.
- Secret management.
- Canonical state mutation.
- Autonomous government activation.
- Production publication.
- Automatic pull request merging.

Read-only mode should be the default.

Draft writing must require explicit configuration or an equivalent clearly defined capability boundary.

Resolve and validate paths against trusted roots.

Do not rely exclusively on a string-prefix path check.

Do not pass untrusted tool input to a shell.

Tool descriptions must accurately explain side effects.

Keep protocol logs separate from stdio protocol messages.

## 8.14 MCP Testing

Add appropriate regression and integration coverage.

Verify:

- Server initialization.
- Tool discovery.
- Valid requests.
- Invalid requests.
- Structured responses.
- Bounded pagination.
- Cancellation.
- Malformed identifiers.
- Invalid historical dates.
- Unknown countries.
- Duplicate draft detection.
- Existing source and incident references.
- Cross-record draft validation.
- Staging isolation.
- Path traversal rejection.
- Unauthorized write rejection.
- Oversized input rejection.
- Absence of unintended production changes.
- Windows and Linux operation.

Use synthetic content fixtures for destructive or adversarial tests.

Do not require a live external LLM to execute the MCP test suite.

Provide example configurations for compatible MCP clients.

## 8.15 MCP Documentation

Create a developer guide explaining:

- Installation.
- Local execution.
- Client configuration.
- Read-only tools.
- Drafting tools.
- Available resources.
- Example workflows.
- Security model.
- Staging locations.
- Validation guarantees and limitations.
- Maintainer review process.
- Troubleshooting.
- Context efficiency recommendations.

Provide an end-to-end example using a synthetic country fixture.

A contributor should be able to discover a schema, inspect a country, prepare a draft, validate it and preview the result without needing to understand the complete internal architecture.

---

# 9. AI-Assisted Historical Content Expansion

## 9.1 Objective

Prepare World.GOV for a substantially larger historical content catalog.

The project must be able to expand content without corresponding growth in architectural complexity.

Content generation should become efficient through existing tooling and the MCP ecosystem.

## 9.2 Content Development Workflow

Support a repeatable workflow:

1. Select an existing country or an authorized contribution target.
2. Discover existing historical records.
3. Identify gaps and existing relationships.
4. Collect appropriate evidence.
5. Check for duplicate or overlapping incidents.
6. Reuse existing GOV standards where appropriate.
7. Create a historical incident draft.
8. Keep factual history separate from satire.
9. Add or associate source references.
10. Add translations where appropriate.
11. Validate the draft.
12. Preview its public and Developer presentations.
13. Prepare the content for human review.

Do not require a source-code change for an ordinary new historical record.

## 9.3 Content Quality

Do not optimize for record count alone.

A useful historical contribution should provide:

- A meaningful documented event.
- Appropriate date precision.
- Accurate country context.
- A factual historical summary.
- Relevant evidence.
- A clear satirical interpretation where applicable.
- Appropriate relationships.
- Stable identifiers.
- Consistent terminology.

Avoid repetitive satire.

Not every government failure must become a new administrative pattern.

Reuse existing patterns and standards when appropriate.

Positive achievements, reforms, institutional improvements and successful migrations are equally valid historical content.

## 9.4 Human and AI Cooperation

The system should make AI-assisted contribution easier without making human contributors secondary.

Human contributors must remain able to use:

- Existing JSON templates.
- Existing CLI tools.
- Existing contribution guides.
- Existing GitHub pull request workflows.

MCP must remain optional.

Do not require contributors to use a particular AI provider.

Do not implement a mandatory agent framework.

Do not expose private model configuration, API keys or personal prompts in repository content.

---

# 10. Community Expansion

Preserve the existing international contribution strategy.

The objective is organic international expansion, not maintainer-generated implementation of every country.

Inspect existing country contribution issues and templates.

Do not implement the proposed community countries yourself.

The project should remain accessible to:

- Developers.
- Historians.
- Translators.
- Designers.
- Documentation contributors.
- People familiar with their own country's history.

Preserve Germany as the data-only reference implementation.

Preserve Denmark.NET as the optional executable reference implementation.

Make MCP-assisted contributions compatible with the same review process as manually created contributions.

Avoid automatically generating large volumes of community issues.

Do not contact, tag or recruit external people without authorization.

Improve contributor documentation where new architecture requires it.

Participation remains voluntarily mandatory.

---

# 11. Territorial Registry and Geographic Navigation

Continue the Territorial Registry requirements from the original master specification.

Implement lightweight geographic navigation after the necessary historical and content-delivery foundations are available.

Support:

- Registered countries.
- Country selection.
- Historical incidents with supported geographic references.
- Available historical government periods.
- Modern and historical views where documented.
- Explicit unknown and disputed geographic states.
- Accessible non-map navigation.

Do not present modern borders as historically correct for every selected date.

Do not invent historical territorial boundaries.

Verify geographic dataset licensing and attribution.

Avoid mandatory third-party map subscriptions.

Avoid a heavyweight dependency where a simpler supported implementation is sufficient.

Evaluate:

- Static dataset size.
- Geographic data loading.
- Mobile usability.
- Keyboard navigation.
- Screen-reader alternatives.
- Localization.
- Rendering performance.

Keep geographic navigation optional rather than making it the only way to access historical content.

---

# 12. International Government Federation

Continue Phase 5 of the original master specification.

Implement voluntary federation between independently operated fictional World.GOV instances.

Preserve:

- Explicit consent.
- Separate administrative authority.
- Separate canonical state.
- Stable identity.
- Bounded communication.
- Protocol versioning.
- Recognition and withdrawal.
- Auditable fictional interactions.

Begin with isolated synthetic participants.

Do not activate external federation.

Do not treat every GitHub fork as an authorized federation participant.

A fork is not consent.

Federation messages must remain untrusted input.

Prevent:

- Replay attacks.
- Identity confusion.
- Unauthorized state mutation.
- Unbounded message recursion.
- Retry storms.
- Accidental disclosure.
- Remote command execution.
- Unrestricted URL retrieval.
- Arbitrary external network access.

Preserve the fictional intelligence architecture and its existing safety boundaries.

Integrate diplomatic administrative patterns where appropriate.

Reuse the existing scheduler, routing, operation limits, state and audit systems rather than creating a second government execution platform.

The Supreme Dictator may recognize foreign governments. Foreign governments are not required to recognize the Supreme Dictator.

---

# 13. Roslyn Analyzer and Developer Ecosystem

Continue the original Phase 6 requirements.

Introduce an optional satirical Roslyn analyzer.

Potential diagnostic categories include:

- Recursive bureaucracy.
- Undefined administrative ownership.
- Circular committee dependencies.
- Unreachable accountability.
- Excessive abstraction.
- Administrative retry storms.
- Infinite approval loops.
- Political force-push metaphors.

Diagnostics must clearly distinguish:

- Real code quality observations.
- Satirical administrative interpretations.
- Fictional GOV warnings.

Do not introduce misleading security diagnostics.

Do not make satirical diagnostics fail ordinary builds by default.

Do not automatically apply behavior-changing code fixes.

Provide representative analyzer tests.

Prepare local package artifacts and package documentation.

Do not publish to NuGet without explicit authorization.

The analyzer must not be required by the production government runtime or historical content platform.

---

# 14. Large-Scale Stress Testing

## 14.1 Existing Fixture Profiles

Reuse the existing deterministic profiles:

| Profile | Countries | Incidents |
|---|---:|---:|
| Minimal | 2 | 10 |
| Small | 10 | 100 |
| Medium | 50 | 1,000 |
| Large | 200 | 10,000 |
| Extreme | 200 | 50,000 |

Use the extreme profile only when explicitly justified by the verification task and available resources.

Do not commit generated scale fixtures into the authored content catalog.

Preserve fixture markers and synthetic-content publication safeguards.

## 14.2 Historical Scalability

Verify:

- Content generation.
- Loading.
- Schema validation.
- Semantic validation.
- Reference resolution.
- Duplicate detection.
- Historical projections.
- Country selection.
- Date filtering.
- Search.
- Timelines.
- Static export.
- Browser loading.
- MCP discovery.
- MCP pagination.
- MCP batch draft validation.

Ensure that new capabilities do not accidentally introduce repeated full-catalog scans.

Measure algorithmic complexity where relevant.

## 14.3 Government Archive Scalability

The previous benchmark exercised a small synthetic government scenario.

Do not extrapolate its results to a large canonical government archive.

Create isolated, deterministic synthetic government-state profiles.

Evaluate appropriate growth in:

- Cases.
- Reports.
- Audit records.
- Pending events.
- Agency records.
- Publication receipts.
- Archive partitions.
- Constitutional transition receipts.
- Federation records, when implemented.

Measure:

- Archive packing.
- Archive restoration.
- Hash verification.
- Schema validation.
- State serialization.
- Projection generation.
- Registry pagination.
- Scheduler execution.
- Publication verification.
- Memory usage.
- Artifact size.

Verify bounded operation behavior with large archives.

Do not create artificial production government cases to perform scale testing.

Keep generated state outside canonical production storage.

## 14.4 MCP Scalability

Measure:

- Startup cost.
- Catalog initialization.
- Repeated country lookups.
- Search latency.
- Response sizes.
- Pagination efficiency.
- Batch draft validation.
- Memory usage.
- Behavior after content changes.

Ensure that repeated MCP calls can reuse appropriate loaded state without returning stale results.

Do not reload the complete historical catalog for every simple tool call unless measurements justify that design.

## 14.5 CI Cost Management

Keep ordinary CI predictable.

Use representative fixtures for routine regression testing.

Run larger benchmark suites explicitly when needed.

Do not add expensive recurring benchmark workflows by default.

Do not introduce uncontrolled parallelism or recurring AI inference costs.

Document resource requirements and optional verification commands.

---

# 15. Production Compatibility and Operational Safety

Preserve the existing production architecture and safeguards.

Protect:

- Canonical government state.
- Existing identifiers.
- Publication receipts.
- Archive compatibility.
- Public case references.
- Existing URLs.
- Existing GitHub issues.
- Agency configuration.
- Existing schedules.
- Existing operation limits.
- Existing budgets.
- Existing kill switches.
- Existing publication permissions.

Do not silently migrate canonical production state.

Use read-only archive copies for compatibility verification.

Where schemas evolve:

- Prefer backward-compatible additions.
- Define migration requirements.
- Verify old snapshots.
- Document reader compatibility.
- Provide rollback guidance.

Do not rewrite historical facts as part of schema migration.

Do not change existing historical identifiers merely to improve naming consistency.

Do not activate:

- New external federation participants.
- New autonomous agents.
- Additional scheduled publication.
- Remote MCP access.
- Automatic content publication.
- Automatic merging.
- NuGet publication.

These operations require explicit maintainer authorization.

---

# 16. Documentation and Release Readiness

## 16.1 Documentation Consistency

Review and update:

- README.
- CHANGELOG.
- Development guide.
- Contributor documentation.
- Architecture documentation.
- Government Runtime documentation.
- Constitutional simulation guide.
- Historical Time Travel guide.
- Scalability documentation.
- MCP documentation.
- Security boundaries.
- Dependency maintenance guidance.
- Implementation trackers.
- Release documentation.

Correct currently identified inconsistencies, including references to 40 administrative patterns where the verified implementation contains 48.

Do not replace one stale hardcoded value with another if a derived value or less fragile description is appropriate.

Ensure that CHANGELOG accurately documents Revision 4.1 and Revision 4.2 capabilities.

Distinguish:

- Implemented functionality.
- Locally verified functionality.
- Deployed functionality.
- Enabled functionality.
- Proposed future functionality.

Do not document a feature as operational merely because a contract or placeholder exists.

## 16.2 Architecture Decision Records

Create or update ADRs for significant decisions.

Potential topics:

- Historical state projection.
- Historical data partitioning.
- Browser loading strategy.
- MCP architecture.
- Draft isolation.
- AI-assisted content review.
- Dependency maintenance.
- Framework migration.
- Federation security.
- Analyzer separation.

Avoid creating ADRs for trivial implementation details.

## 16.3 Release Readiness

Prepare the project for the proposed stable release.

Verify:

- Build reproducibility.
- Dependency compatibility.
- Complete regression tests.
- Complete content validation.
- Static publication.
- Existing production state compatibility.
- Browser behavior.
- Localization.
- Accessibility.
- Documentation consistency.
- Contributor onboarding.
- Rollback procedures.

Do not publish a release or create a release tag without explicit authorization.

---

# 17. Verification Requirements

Each completed implementation increment must be independently buildable and testable.

Run appropriate checks, including:

```text
dotnet restore World.GOV.sln
dotnet build World.GOV.sln --configuration Release
dotnet test World.GOV.sln --configuration Release --no-build
dotnet run --project src/World.GOV.Cli -- validate
```

Reuse existing export, publication and browser verification scripts.

Extend them where necessary rather than introducing redundant scripts.

Verify Windows and Linux compatibility where available.

Use existing deterministic fixture seeds for reproducibility.

For new behavior, add meaningful regression coverage.

Do not weaken tests to make an implementation pass.

Do not delete existing tests merely because a dependency update exposes a regression.

Where appropriate, verify:

- Deterministic serialization.
- Cross-platform reproducibility.
- Backward compatibility.
- Error handling.
- Unknown states.
- Malformed content.
- Duplicate content.
- Untrusted input.
- Cancellation.
- Resource limits.
- Security boundaries.

Browser verification should include:

- Narrow mobile widths.
- Desktop widths.
- English and Danish.
- Direct navigation.
- Historical state URLs.
- Keyboard navigation.
- Filters.
- Pagination.
- Failed data loading.
- Accessibility.

Physical device and non-Chromium verification should be performed when available.

When unavailable, explicitly document the limitation.

---

# 18. Implementation Order

The following continuation phases amend the execution order of the original master specification without discarding its remaining requirements.

## Phase 3A — Dependency Baseline and Maintenance

Complete:

- Verification of merged PRs #21, #22 and #24.
- Dependency baseline.
- PR #23 compatibility investigation.
- .NET 11 migration preparation.
- Development server smoke testing.
- Dependabot configuration improvements.
- Relevant supply-chain hardening.

Do not perform an unauthorized framework migration.

## Phase 3B — Historical Time Travel

Complete the original Phase 3 requirements:

- Historical period contracts.
- Historical state projection.
- Temporal uncertainty.
- Historical comparison.
- CLI integration.
- Portal integration.
- Read-only virtual historical checkout.

## Phase 3C — Historical Delivery Scalability

Address the measured historical loading bottlenecks before major content expansion:

- Route-specific loading.
- Partitioned historical delivery.
- Lightweight indexes.
- Lazy loading.
- Pagination.
- Cache behavior.
- Browser performance measurements.

## Phase 3D — MCP Foundation

Implement:

- Separate MCP adapter.
- Local stdio transport.
- Read-only discovery.
- Resources.
- Existing validation exposure.
- Structured responses.
- Context efficiency.
- Security boundaries.
- Protocol integration tests.

Do not introduce direct production writes.

## Phase 3E — MCP Content Drafting

Implement:

- Isolated draft lifecycle.
- Draft validation.
- Duplicate detection.
- Reference handling.
- Bounded batch operations.
- Preview capabilities.
- Maintainer review preparation.
- Contributor documentation.

Do not introduce automatic publication.

## Phase 4 — Territorial Registry

Complete the original geographic navigation requirements.

## Phase 5 — International Federation

Complete the original voluntary federation requirements using isolated synthetic participants.

Do not activate external federation.

## Phase 6 — Roslyn Analyzer

Complete the optional analyzer and developer ecosystem requirements.

Do not publish the package.

## Phase 7 — Comprehensive Scalability Verification

Verify historical content, browser, government archives, constitutional runtime, federation and MCP scalability.

Correct measured bottlenecks.

Use appropriate synthetic profiles.

## Phase 8 — Integration and Release Readiness

Complete:

- Documentation.
- ADRs.
- Localization.
- Responsive verification.
- Regression verification.
- Security review.
- Production compatibility.
- Community readiness.
- Release readiness.
- Updated roadmap.

## Phase 9 — Controlled Content Expansion

Demonstrate the completed content development workflow with a small, meaningful reviewed contribution batch.

Verify that additional content can be developed without requiring architectural changes.

Do not attempt to implement the entire world.

Preserve the community-driven expansion strategy.

Large-scale authored content expansion remains a separately authorized activity.

---

# 19. AI Development Session Management

Development may span multiple AI sessions.

Do not attempt to complete every phase within one context window.

Prioritize coherent, independently verifiable implementation increments.

At the start of each session:

- Read `AGENTS.md`.
- Read the current implementation tracker.
- Identify the exact continuation point.
- Inspect relevant contracts and services.
- Verify current repository state.
- Avoid loading unrelated content.

During implementation:

- Use minimal fixtures for ordinary architecture work.
- Use targeted test filters during iteration.
- Run complete checks before marking a phase complete.
- Avoid unnecessarily reading generated artifacts.
- Avoid repeatedly loading the complete specification.
- Reuse existing documentation and stable references.
- Keep generated content outside tracked authored data.
- Record significant architectural decisions.

If the available development increment is insufficient:

- Finish the current coherent task.
- Preserve a buildable repository.
- Document completed and incomplete work.
- Record failed or unavailable checks.
- Record the exact next implementation step.
- Update the persistent tracker.

Do not begin unrelated later phases merely to report more progress.

Do not mark incomplete functionality as complete.

---

# 20. Required Implementation Report

At the end of each development increment, provide a structured report containing:

1. Current specification revision.
2. Source baseline commit.
3. Implemented phase or subphase.
4. Existing functionality reused.
5. New architectural contracts.
6. Modified schemas.
7. Dependency changes.
8. Dependabot PR #23 readiness.
9. .NET 11 migration requirements.
10. Historical projection capabilities.
11. Browser loading changes.
12. MCP protocol and tool capabilities.
13. Drafting and validation capabilities.
14. Geographic navigation status.
15. Federation status.
16. Analyzer status.
17. Historical content changes.
18. Benchmark environment.
19. Before-and-after measurements.
20. Regression test results.
21. Browser verification results.
22. Security findings.
23. Production compatibility.
24. Documentation changes.
25. Infrastructure and cost implications.
26. Known limitations.
27. Deferred functionality.
28. Required maintainer authorization.
29. Exact continuation point.
30. Suggested conventional commit message.

Clearly distinguish:

- Implemented.
- Verified.
- Deployed.
- Enabled.
- Prepared.
- Proposed.
- Deferred.
- Blocked.

Do not claim to have executed tests, benchmarks, workflows or production verification that were not actually performed.

Do not claim compatibility based on assumptions.

---

# 21. Final Acceptance Criteria

The completed architecture should demonstrate that:

- World.GOV remains compatible with its verified Revision 4.2 foundation.
- Dependency updates are maintainable and appropriately grouped.
- Future .NET framework migration is deliberate and verifiable.
- Historical projections remain read-only and evidence-based.
- Unknown historical information is represented honestly.
- Historical and fictional government data remain distinguishable.
- Browser startup does not require the complete world history.
- Large historical catalogs remain searchable and navigable.
- Large government archives can be evaluated independently.
- MCP clients can discover relevant information efficiently.
- MCP tools reuse existing domain logic.
- AI agents can prepare bounded, validated content drafts.
- Drafting cannot silently publish or modify canonical state.
- Historical accuracy remains subject to evidence and human review.
- Human contributors do not require AI tooling.
- Geographic navigation remains accessible and historically responsible.
- Federation remains voluntary and isolated until authorized.
- The Roslyn analyzer remains optional.
- Existing production safeguards remain intact.
- New countries can be contributed without unnecessary source-code changes.
- The project remains inexpensive to operate.
- The architecture remains understandable and maintainable.
- Each phase can be continued by a new development session.

---

# 22. Immediate Execution Instruction

Begin with mandatory repository discovery and baseline verification.

Inspect the actual merge status of Dependabot PRs #21, #22 and #24.

Persist this continuation specification and establish its implementation tracker.

Complete Phase 3A before continuing into Phase 3B.

Prepare PR #23 compatibility and the future .NET 11 migration path, but do not merge the major-version update or migrate production without authorization.

After completing Phase 3A, continue with Historical Time Travel from section 9.2 of the original Revision 4.0 specification.

Follow the amended implementation order.

Preserve all previously verified production and architectural behavior.

Where development resources are limited, complete the current coherent phase, verify it and document the exact continuation point.

Do not push, merge, publish, activate or alter production infrastructure unless separately authorized.

**Clean Code. Broken Politics.**

**The government may accumulate bureaucracy. The software must not.**
