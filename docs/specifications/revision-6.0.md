# World.GOV — Revision 6 Master Specification
## The Extensible Civilization Ecosystem

Primary repository: https://github.com/Razorsixfive/World.GOV

Website: https://razorsixfive.github.io/World.GOV/

Planned ecosystem repositories:

- World.GOV
- World.GOV.Content
- World.GOV.Experiments

---

# 1. Project Vision

World.GOV is an open-source historical discovery platform, fictional autonomous government, institutional simulation environment and political satire project.

Revision 5 established an extensive historical, institutional and technical foundation.

Revision 6 shall transform this foundation into an extensible, independently maintainable ecosystem in which:

- Historical content can grow independently of engine development.
- Engine upgrades do not unnecessarily require historical content rewrites.
- Content repositories can be versioned, validated, migrated and released independently.
- Community contributors can participate without understanding the complete implementation.
- Historical, satirical and developer contributions can be authored and reviewed independently.
- Contributors can receive fictional rewards for approved contributions.
- Fictional institutions can be investigated through reproducible experiments.
- Institutional exploits can emerge through interactions between existing systems.
- Machine learning can discover administrative strategies, unexpected behaviors and unintended incentives.
- Researchers can publish reproducible experiment results.
- New government capabilities can be discovered dynamically by compatible simulation environments.
- The public portal can present reviewed historical content, fictional government operations, community contributions and research results without requiring expensive runtime infrastructure.

World.GOV must remain useful without mandatory machine learning infrastructure, external services, paid hosting or community participation.

The project must preserve its combination of serious engineering, responsible historical representation and deliberately absurd fictional administration.

Historical accuracy is mandatory.

Administrative competence remains optional.

Engineering competence is not optional.

---

# 2. Revision 6 Strategic Areas

Revision 6 consists of four principal ecosystems.

## 2.1 Content Ecosystem

Independent content architecture, content repositories, content packs, compatibility, dependency resolution, migration, distribution and release management.

The objective is to enable substantial historical content expansion without repeatedly modifying the executable engine.

## 2.2 Community Ecosystem

Accessible contributions, Content Studio, editorial governance, contributor identity, GOV Credits, achievements and fictional rewards.

The objective is to allow developers, historians, translators, researchers and ordinary visitors to participate through appropriately scoped contribution paths.

## 2.3 Emergent Governance

Institutional exploit discovery, Government Red Team, Institutional Chaos Engineering, fictional bug bounties and deterministic exploit replay.

The objective is to discover interesting institutional behavior through interactions between existing systems rather than manually authoring every satirical outcome.

## 2.4 World.GOV Laboratory

Optional external simulation and machine learning infrastructure, reinforcement learning, reward hacking, multi-agent experiments, institutional evolution and public research visualization.

The objective is to investigate fictional government behavior through actual computational experiments.

These ecosystems should cooperate through documented contracts without becoming unnecessarily dependent upon one another.

---

# 3. Mandatory Baseline Discovery

Before implementing new functionality, read:

- AGENTS.md.
- All applicable previous master specifications.
- Revision 4 implementation tracker.
- Revision 5 implementation tracker.
- Revision 5.18 final implementation and verification report.
- Revision 5.19 implementation report and architectural handoff.
- Relevant architecture decision records.
- Editorial policy.
- Contribution documentation.
- Security and dependency maintenance documentation.
- Public API and SDK documentation.
- Government release and recovery documentation.
- MCP documentation.
- Federation documentation.
- Existing frontend and portal documentation.

Inspect the actual repository and working tree.

Do not treat previous master specifications as proof that every proposed capability exists in its most extensive form.

Identify:

- Implemented functionality.
- Verified functionality.
- Locally demonstrated functionality.
- Production-deployed functionality.
- Partial implementations.
- Deliberately limited simulations.
- Existing extension points.
- Existing architectural restrictions.
- Duplicated functionality.
- Outstanding security and operational actions.
- Inherited technical debt.
- Current production dependencies.
- Existing content ownership assumptions.
- Existing filesystem and repository boundaries.

Reuse existing verified functionality before introducing new abstractions.

## 3.1 Existing Local Workspace

The maintainer has prepared the following local workspace structure:

```text
Github_World_gov/
├── World.GOV/
├── World.GOV.Content/
└── World.GOV.Experiments/
```

World.GOV is the existing engine repository and the primary architectural authority.

World.GOV.Content and World.GOV.Experiments are pre-created sibling directories intended for Revision 6 ecosystem expansion.

Use these existing directories rather than creating duplicate or alternative workspace structures.

From the World.GOV repository, the intended sibling locations are:

```text
../World.GOV.Content
../World.GOV.Experiments
```

Inspect their actual:

- Contents.
- Git initialization status.
- Repository configuration.
- Existing user files.
- Permissions.
- Filesystem access.
- Available Git remotes.
- Existing instructions, if present.

Do not assume that the parent directory is itself a Git repository.

Do not assume that either sibling directory has already been initialized as a Git repository or connected to GitHub.

Treat these three directories as the intended development workspace, subject to the actual filesystem permissions granted by the maintainer.

Do not bypass filesystem restrictions.

If access to an intended repository is unavailable, document the blocker and preserve all existing content.

## 3.2 Multi-Repository Working Rules

The primary execution context remains World.GOV.

The master specification, persistent implementation tracker and central architectural handoffs remain under World.GOV ownership.

Each independently managed repository must eventually have appropriate:

- AGENTS.md.
- README.md.
- LICENSE.
- .gitignore.
- Contribution documentation.
- Versioning policy.
- Security boundaries.
- Validation instructions.
- Dependency declarations.
- Development instructions.
- Recovery documentation.

Follow applicable repository-local instructions when operating inside each repository.

Record which repository owns each implementation change.

Do not:

- Create nested repositories inside World.GOV.
- Create a parent-level Git repository containing all three repositories.
- Move or delete existing content prematurely.
- Overwrite inherited user files.
- Assume sibling-directory access grants authority outside the scoped workspace.
- Initialize additional repositories before the appropriate phase authorizes their local setup.
- Create remote repositories without separate explicit authorization.

Filesystem access does not constitute authorization to commit, push, merge, publish or deploy.

## 3.3 Portable Workspace Configuration

The sibling-directory layout is the maintainer's preferred local development arrangement.

It must not become a mandatory distribution requirement.

Support portable configuration where appropriate through:

- Explicit content root arguments.
- Explicit experiment root arguments.
- Versioned configuration.
- Relative paths.
- Documented environment configuration.
- Existing CLI root-selection mechanisms.

Do not hardcode the maintainer's absolute filesystem paths.

Do not require external contributors to reproduce the exact local directory arrangement.

Local development must remain possible without access to remote repositories when the required content and dependencies are already available.

## 3.4 MCP and Local Storage Boundaries

Preserve the existing MCP draft-staging isolation requirements.

Draft staging must remain outside source repositories, content roots and other protected workspace locations as required by the existing security model.

Do not weaken Windows junction, symbolic-link or reparse-point validation to accommodate the new workspace structure.

Large generated artifacts, temporary simulation state, migration staging, model checkpoints and unreviewed research output must use explicitly scoped storage.

These artifacts must not accidentally enter tracked Git history or production publication.

---

# 4. Verified Revision 5 Starting Point

Use the actual latest verified implementation as authority.

The Revision 5.18 report recorded the following baseline:

- 338 passing solution tests on Windows and Debian WSL.
- Zero failed or skipped solution tests.
- Nine .NET projects.
- 33 MCP tools, consisting of 17 default and 16 opt-in declarations.
- Static Blazor WebAssembly portal.
- Historical public API v1.
- Local .NET SDK and contribution templates.
- Historical knowledge graph and dependency engine.
- Historical compiler and virtual history.
- Historical Museum.
- Historical postmortems.
- Fictional institutional vulnerability register.
- Civilizational Library.
- Local MCP research and isolated draft staging.
- Constitutional runtime.
- Disposable legislative and judicial simulation.
- Disposable economic and procurement ledger.
- Browser-local citizen services.
- Constitutional sandbox.
- Government observability.
- Government press and Gazette.
- Local federation and multiverse demonstration.
- Engineering Portal.
- Synthetic verification at 200 countries and 10,000 incidents.
- Synthetic historical graph and government scale workloads.
- Approximately 12,006 static files in the matched scale export.
- Verified recovery of government archive revisions 25, 26, 72 and 73.

These observations belong to their recorded verification environments and source revisions.

Revision 5.19 may introduce newer verification evidence.

Do not publish the above values as current without verification.

## 4.1 Important Inherited Restrictions

- Legislative and economic previews do not constitute a durable canonical register.
- Economic replay currently supports a deliberately bounded project model.
- Federation remains local and does not provide authorized external transport.
- Public history API v1 deliberately excludes fictional and private state.
- MCP staging remains isolated and cannot apply or publish drafts.
- Engineering measurements are dated snapshots, not live verification claims.
- Static publication depends upon trusted, internally consistent artifacts.
- Existing archive and publication identities must remain compatible.
- Existing synthetic scale verification does not establish unlimited capacity.
- Browser-emulated mobile verification does not establish physical-device compatibility.

Preserve these restrictions unless a later authorized phase explicitly introduces a compatible replacement.

---

# 5. Architectural Principles

## 5.1 Repository Ownership

The intended ecosystem consists of three independently manageable repositories.

### World.GOV

The primary engine and platform repository.

Owns:

- Executable runtime.
- Core domain contracts.
- Schemas.
- Validators.
- CLI.
- SDK.
- MCP server.
- Web portal.
- Government runtime.
- Simulation interfaces.
- Public export contracts.
- Reference content.
- Testing infrastructure.
- Architecture documentation.

### World.GOV.Content

The independently versioned editorial content repository.

Owns approved data-only historical and editorial content according to the final content ownership model.

### World.GOV.Experiments

The optional research and simulation laboratory repository.

Owns laboratory-specific source code, experimental tooling, reviewed research definitions, reproducibility artifacts and approved research results.

Determine the exact internal layouts during the appropriate implementation phases.

Avoid unnecessary repository fragmentation beyond these three repositories.

## 5.2 Dependency Direction

Maintain explicit, acyclic dependency relationships.

World.GOV must remain independently buildable, testable and operational using its existing reference content.

World.GOV.Content may consume versioned World.GOV schemas, validators and content contracts.

World.GOV.Experiments may consume:

- Versioned World.GOV simulation contracts.
- Supported engine adapters.
- Explicitly selected content profiles.
- Approved content pack versions.

World.GOV.Content must not depend on the machine learning laboratory.

World.GOV must not depend on laboratory libraries or training infrastructure.

The production publication process may consume approved content and research artifacts as optional, explicitly selected build inputs.

This must not introduce executable dependencies on the content or research repositories.

Community features must not become prerequisites for loading historical content or executing the fictional government.

## 5.3 Static-First Operation

Preserve the existing static-first architecture.

Prefer:

- Versioned static JSON.
- Build-time generation.
- Git-based distribution.
- Local computation.
- Static browser visualizations.
- Reviewed artifact publication.
- Route-specific data delivery.

Avoid mandatory:

- Database servers.
- REST services.
- Hosted model inference.
- GPU servers.
- Redis.
- Message brokers.
- Paid APIs.
- External identity services beyond justified existing GitHub workflows.

Any proposed external infrastructure requires separate explicit authorization.

## 5.4 Separation of Authority

Maintain distinct authority domains for:

1. Reviewed historical content.
2. Historical research drafts.
3. Satirical interpretations.
4. Developer interpretations.
5. Fictional government state.
6. Counterfactual simulations.
7. Community contribution records.
8. GOV Credits.
9. Laboratory experiments.
10. Model artifacts.
11. Technical security reports.
12. Public projections.

No domain may automatically acquire authority over another.

Repository ownership does not override the authority model.

A record stored in World.GOV.Content does not automatically constitute approved historical evidence.

A record stored in World.GOV.Experiments does not automatically constitute verified research.

## 5.5 Determinism

Preserve deterministic engine execution, stable IDs, UTC semantics and replay.

Machine learning training is not required to be bit-identical across different hardware.

However, published experiment configurations, input fingerprints, selected actions and state transitions must support appropriately defined deterministic replay.

Record numerical tolerances where necessary.

Distinguish:

- Engine determinism.
- Content composition determinism.
- Publication determinism.
- Experiment reproducibility.
- Training variability.
- Evaluation correctness.

Do not confuse deterministic simulation with deterministic model training.

## 5.6 Additive Evolution

Prefer additive extension over reconstruction.

Existing historical content should become more useful as new capabilities are introduced.

New functionality should not require unnecessary rewriting of existing content.

New institutions should integrate through supported engine contracts.

Avoid speculative abstractions and unbounded generic execution.

---

# 6. Inherited Verification and Maintainer Obligations

Revision 6 must explicitly track inherited unresolved work.

The following obligations must not be lost during ecosystem expansion.

## 6.1 Hosted Security Controls

Review:

- Branch protection for main.
- Branch protection for government-state.
- Applicable rulesets.
- Allowed GitHub Actions policies.
- Workflow token permissions.
- Deployment environment protection.
- Deployment reviewer requirements.
- Action commit pinning.
- Bot authorization.
- Canonical state update requirements.
- Cross-repository credentials.
- Repository ownership and collaborator permissions.
- Appropriate protection for future content and experiment repositories.

Preserve the authorized government-state fast-forward path.

Do not assume that generic branch protection settings are compatible with existing automation.

Produce actionable maintainer instructions identifying required protections and their operational consequences.

Do not enable or modify hosted settings without explicit authorization.

## 6.2 Additional Browser Verification

Expand verification beyond inherited Chromium-based results where available.

Consider:

- Chromium.
- Firefox.
- WebKit.
- Edge.

Record actual engines, versions, environments and results.

Do not describe testing multiple Chromium-based browsers as independent browser-engine coverage.

Unavailable browser engines remain outstanding.

## 6.3 Physical-Device Verification

Where available, verify:

- Android.
- iOS.
- Touch interaction.
- Portrait and landscape.
- Actual mobile navigation.
- Downloads.
- Browser storage behavior.
- Relevant accessibility behavior.
- Small-screen performance.

Do not describe browser emulation as physical-device verification.

Unavailable devices remain outstanding.

## 6.4 Historical Editorial Review

The proposed German historical relationships remain pending.

Preserve their pending status until:

- Relevant source passages are verified.
- Chronology is reviewed.
- Causal wording is reviewed.
- Treaty evidence is assessed.
- A maintainer records an explicit editorial decision.

A successful structural validator does not constitute historical approval.

Do not migrate pending proposals into approved content packs.

Maintain an auditable distinction between pending research and admitted historical records.

## 6.5 Production Deployment Verification

The Revision 5.18 candidate deployment was not verified at the time of its local report.

Review the actual currently deployed source and publication.

Determine whether subsequent authorized deployments and verification already resolved this obligation.

When appropriate and authorized, verify:

- Correct production source identity.
- Static asset integrity.
- Public manifests.
- API checksums.
- Route behavior.
- Historical and fictional separation.
- Canonical state compatibility.
- Deployment recovery and rollback.
- Relevant production security controls.

Do not imply that local verification proves production deployment.

Do not deploy merely to resolve an outstanding verification item without explicit authorization.

## 6.6 Performance Constraints

Carry forward:

- Static small-file publication overhead.
- Full search and timeline index costs.
- MCP filesystem contention and deadline behavior.
- Existing SDK input and publication limits.
- Cross-platform line-ending differences.
- Engineering evidence freshness.
- Existing resource budgets.

Improve these only through measured, justified changes.

Do not weaken security or validation limits to make benchmarks pass.

## 6.7 Persistent Obligation Tracking

Maintain a dedicated inherited-obligation register within the Revision 6 tracker or associated documentation.

For each obligation record:

- Identifier.
- Originating revision.
- Description.
- Risk or operational significance.
- Responsible party.
- Current status.
- Required action.
- Verification evidence.
- Remaining blockers.
- Maintainer decision where applicable.

Do not silently remove outstanding obligations.

A deferred task remains deferred until genuinely resolved or explicitly accepted by the maintainer.

---

# 7. Revision Execution Governance

Persist this master specification using existing repository conventions.

Create a persistent Revision 6 implementation tracker.

Every phase requires:

- Explicit authorization.
- Repository discovery.
- Scope definition.
- Dependency review.
- Implementation.
- Applicable verification.
- Actual evidence.
- Architectural decisions.
- Known limitations.
- Security review.
- Compatibility review.
- Next-phase handoff.

The tracker must distinguish:

- Planned.
- In progress.
- Implemented.
- Verified locally.
- Verified in CI.
- Verified in production.
- Blocked.
- Deferred.
- Awaiting maintainer approval.

Record relevant repository identities for every phase.

For each participating repository identify where applicable:

- Repository name.
- Starting commit.
- Current commit.
- Worktree status.
- Relevant inherited changes.
- Modified contracts.
- Compatibility requirements.
- Verification scope.

Do not invent a commit identity for uncommitted changes.

Use explicit local candidate identities or fingerprints where necessary.

Do not mark blocked or unavailable work as complete.

Do not implement subsequent phases prematurely.

Preserve previous reports as historical engineering records.

## Revision Roadmap

| Revision | Phase |
|---|---|
| 6.0 | Master Specification |
| 6.1 | Architecture Discovery and Inherited Verification |
| 6.2 | Content Architecture and Repository Separation |
| 6.3 | Content Pack Manager |
| 6.4 | Content Profiles and Dependency Resolution |
| 6.5 | Schema Migration, Backup and Recovery |
| 6.6 | Cross-Repository CI/CD and Release Governance |
| 6.7 | MCP Content Ecosystem Integration |
| 6.8 | Historical, Satirical and Developer Content Separation |
| 6.9 | World.GOV Content Studio |
| 6.10 | Community Submission and Editorial Workflow |
| 6.11 | Contributor Identity and GOV Credits |
| 6.12 | Community Profiles, Achievements and Rewards |
| 6.13 | Simulation Environment and Capability Discovery |
| 6.14 | Government Red Team and Institutional Exploit Discovery |
| 6.15 | Institutional Chaos Engineering |
| 6.16 | Government Bug Bounty and Deterministic Exploit Replay |
| 6.17 | World.GOV Laboratory and Machine Learning SDK |
| 6.18 | Reinforcement Learning and Institutional Reward Hacking |
| 6.19 | Advanced Machine Learning and Multi-Agent Experiments |
| 6.20 | Research Publication and Experiment Explorer |
| 6.21 | Ecosystem Integration and Portal Consolidation |
| 6.22 | Security, Scalability and Final Release |

---

# 8. Revision 6.1 — Architecture Discovery and Inherited Verification

## Objective

Establish the actual post-5.19 baseline and prepare the complete Revision 6 implementation architecture.

## Required Work

Inventory:

- Projects and dependencies.
- Existing loaders and content contracts.
- Schemas and validators.
- Historical content layout.
- Country modules.
- Publication boundaries.
- Public API and SDK.
- MCP staging and research.
- Government state and archive contracts.
- Legislative and economic previews.
- Citizen simulations.
- Federation.
- Frontend navigation.
- Engineering metrics.
- Existing tests and scale harnesses.
- Available local verification environments.
- Existing sibling directories.
- Actual multi-repository workspace permissions.

Identify which proposed Revision 6 capabilities can reuse existing functionality.

Review all inherited obligations defined in Section 6.

Resolve locally verifiable issues where authorized and within scope.

For hosted configuration, unavailable hardware and editorial decisions, produce actionable maintainer instructions and preserve the unresolved status.

Establish:

- Revision 6 dependency architecture.
- Repository ownership boundaries.
- Data ownership matrix.
- Trust boundary matrix.
- Compatibility strategy.
- Verification baselines.
- Resource budgets.
- Local workspace configuration strategy.
- Persistent implementation tracker.

Measure actual current source and publication characteristics.

Review the planned phase order and document any necessary dependency correction without expanding the authorized scope.

Do not begin moving production historical content.

Do not implement the Content Pack Manager.

Do not implement laboratory functionality.

Do not initialize or publish remote repositories.

## Acceptance Criteria

- Actual baseline documented.
- All three workspace directories inspected where accessible.
- Inherited obligations individually tracked.
- Existing capabilities and limitations understood.
- No duplicate implementations introduced.
- Repository separation strategy prepared.
- Cross-repository dependency direction documented.
- Revision 6.2 handoff documented.
- Hosted changes and production deployment remain separately authorized.

---

# 9. Revision 6.2 — Content Architecture and Repository Separation

## Objective

Separate executable engine development from large-scale historical and editorial content development.

Use the existing sibling directories:

```text
../World.GOV.Content
../World.GOV.Experiments
```

Do not create alternative directories or duplicate repository structures without documented architectural justification and maintainer approval.

## 9.1 World.GOV Ownership

Retain ownership of:

- Core domain contracts.
- Tooling.
- CLI.
- Web portal.
- MCP server.
- Schemas and validators.
- Government runtime.
- Simulation contracts.
- Tests.
- Reference country implementations.
- Minimal representative reviewed content.
- Compatibility adapters.
- Approved fictional government configuration.
- Public data contracts.
- Technical documentation.

Preserve Denmark.NET as the reviewed executable reference implementation where appropriate.

Preserve a representative data-only reference country.

The actual reference-content selection must be documented and sufficient for offline engine builds, validation and tests.

## 9.2 World.GOV.Content Ownership

Use the prepared World.GOV.Content directory as the intended home for independently versioned editorial content.

Potential ownership includes:

- Reviewed historical incidents.
- Data-only country manifests.
- Sources.
- Institutions.
- Historical relationships.
- Historical periods.
- Postmortems.
- Achievements.
- Constructive institutional patterns.
- Administrative patterns.
- Reviewed satire.
- Developer interpretations.
- Content translations.
- Other data-only editorial extensions.

Distinguish engine-owned UI localization from content-owned translations.

Preserve stable locale identifiers and translation fallback behavior.

Determine where administrative standards belong based on their actual runtime and editorial responsibilities.

Do not classify executable engine configuration as ordinary untrusted editorial content.

## 9.3 World.GOV.Experiments Ownership

Reserve the prepared World.GOV.Experiments directory for the optional laboratory ecosystem.

Potential ownership includes:

- Laboratory source code.
- Simulation adapters.
- Experiment definitions.
- Approved research results.
- Replay artifacts.
- Model metadata.
- Research documentation.
- Reproducibility tools.
- Optional ML dependencies.

Do not implement the complete laboratory during this phase.

Establish its intended ownership and dependency boundaries.

Laboratory implementation begins in the authorized laboratory phases.

## 9.4 Repository Initialization

Inspect the prepared directories before making changes.

During the relevant authorized phase, establish appropriate local repository structure and Git initialization if required.

Do not create initial commits without explicit authorization.

Do not create remote repositories.

Do not configure remote URLs by guessing their existence.

Provide maintainer instructions for eventual remote initialization and publication.

Each repository must have an independently manageable lifecycle.

Select appropriate licensing and attribution policies compatible with the existing project and actual source material.

Do not assume that third-party historical source material can be redistributed under the engine's software license.

## 9.5 Content Provider Architecture

Evaluate a shared content provider or catalog composition layer consumed by:

- CLI.
- Validators.
- MCP.
- StaticSiteExporter.
- Historical compiler.
- Graph index.
- SDK where appropriate.
- Content Studio verification.
- Simulation environments where appropriate.

Reuse:

- ContentCatalog.
- ContentValidator.
- Existing schema definitions.
- Existing fixture mechanisms.
- Existing content root mechanisms.
- Existing publication contracts.

Do not introduce independent competing historical catalogs.

The catalog should represent a validated resolved content composition.

## 9.6 Migration Strategy

Prepare a staged, reversible transition from the existing repository layout.

Requirements:

- Preserve original source files.
- Preserve stable IDs.
- Preserve historical claims.
- Preserve source titles and provenance.
- Preserve existing relationships.
- Preserve translations.
- Compare pre-transition and post-transition catalogs.
- Detect duplicate records caused by reference and external content overlap.
- Verify publication compatibility.
- Verify rollback.

Do not destructively remove original content until migration, compatibility, integrity and recovery have been verified and the maintainer has authorized the transition.

Do not publish duplicate historical records merely because both copies exist during migration.

## 9.7 Ownership and Isolation

Canonical fictional government state must remain separately controlled.

Content packs must not implicitly provide:

- Executable code authority.
- Government posting authority.
- Workflow execution.
- Repository write access.
- Historical approval.
- Package installation.

Data-only packs are preferred.

Executable extensions require an explicit trusted development and review path.

## Acceptance Criteria

- Content ownership boundaries documented.
- Prepared World.GOV.Content directory used.
- Engine can consume representative external data-only content locally.
- Reference content remains sufficient for offline builds and tests.
- Existing IDs and historical data preserved.
- Canonical government state remains isolated.
- Migration and recovery strategy documented.
- No unauthorized remote repository creation or publication.
- Revision 6.3 handoff completed.

---

# 10. Revision 6.3 — Content Pack Manager

## Objective

Implement a bounded, versioned content pack management system.

Treat content packs conceptually like optional data-only DLC packages.

## Pack Capabilities

Support appropriate:

- Pack manifests.
- Stable pack identifiers.
- Pack versions.
- Schema compatibility.
- Engine compatibility.
- Content ownership.
- Included record kinds.
- Dependency declarations.
- Integrity checks.
- Provenance.
- Licensing metadata.
- Language metadata.
- Local registration.
- Installation or materialization.
- Enable and disable behavior.
- Local caching.
- Inspection.
- Validation.
- Status reporting.

Prefer Git-based distribution and local materialization.

Do not require a separate package server.

Support both locally developed packs and explicitly selected reviewed repository revisions.

Design portable commands consistent with existing CLI conventions.

Potential operations include:

```text
content packs list
content packs inspect
content packs validate
content packs enable
content packs disable
content packs install
content packs status
```

These are illustrative command names.

Inspect existing CLI conventions before selecting final syntax.

## Local Storage

Keep downloaded, generated or materialized pack caches outside tracked source history where appropriate.

Distinguish:

- Authored content.
- Installed content.
- Active content.
- Cached content.
- Temporary staging.
- Synthetic fixtures.
- Unreviewed proposals.

Disabling a pack must not destructively delete its authored content.

## Security

Treat pack files as untrusted.

Reject:

- Path traversal.
- Absolute path injection.
- Symbolic-link and reparse-point escapes.
- Malformed manifests.
- Duplicate identities.
- Unsupported executable content.
- Invalid checksums.
- Unsupported schemas.
- Resource limit violations.
- Unauthorized record overrides.
- Unbounded dependency expansion.
- Unsafe archive extraction where archives are supported.

Do not execute scripts from data packs.

Enabling a pack must not grant canonical state authority.

A valid checksum does not establish editorial authenticity or approval.

## Acceptance Criteria

- Representative packs can be inspected and loaded locally.
- Invalid packs fail closed.
- Disabled packs do not require destructive deletion.
- Existing content loading remains compatible.
- Builds and tests remain possible offline.
- Resource limits are documented.
- Revision 6.4 handoff completed.

---

# 11. Revision 6.4 — Content Profiles and Dependency Resolution

## Objective

Support reproducible content compositions for different environments and workloads.

## Content Profiles

Consider:

- Minimal.
- Reference.
- Development.
- Production.
- Scale.
- Extreme.
- Experimental.
- Laboratory.

Profiles should identify approved packs and relevant configuration.

Synthetic content must never enter production historical publication.

Experimental profiles must remain separate from reviewed historical production profiles.

## Dependency Resolution

Support appropriately bounded:

- Required dependencies.
- Optional dependencies.
- Compatible version ranges.
- Exact resolved versions.
- Cycle detection.
- Conflict diagnostics.
- Missing dependency handling.
- Deterministic ordering.
- Transitive resolution.
- Reference validation.
- Engine compatibility.
- Schema compatibility.
- Ownership conflict detection.

Avoid arbitrary last-write-wins behavior.

Historical record replacement requires explicit supported correction semantics.

## Lockfiles

Introduce or extend a lockfile mechanism such as:

```text
content.lock.json
```

Record:

- Pack identity.
- Exact version.
- Exact source commit where applicable.
- Integrity checksum.
- Schema version.
- Dependency resolution.
- Relevant compatibility information.
- Content provenance.
- Selected profile.

Builds must be reproducible from the resolved configuration.

Do not silently update pinned content.

Production resolution must not depend on mutable remote branch names alone.

## Local Development Overrides

Permit explicit local development overrides where appropriate.

A developer may need to test uncommitted changes across World.GOV and World.GOV.Content before either repository is committed.

Clearly distinguish:

- Reviewed pinned content.
- Locally modified content.
- Dirty worktree inputs.
- Temporary development overrides.
- Release-eligible configurations.

Do not misrepresent locally modified content as a verified remote commit.

Prevent development overrides from silently entering production publication.

## Acceptance Criteria

- Identical resolved configurations produce equivalent catalogs.
- Conflicts and cycles fail safely.
- Profiles remain isolated.
- Local multi-repository development is supported.
- Production cannot consume synthetic or experimental data accidentally.
- Existing compatibility and publication behavior preserved.
- Revision 6.5 handoff completed.

---

# 12. Revision 6.5 — Schema Migration, Backup and Recovery

## Objective

Enable engine and content evolution without requiring uncontrolled manual data rewrites.

## Schema Evolution

Support:

- Explicit schema versions.
- Compatibility ranges.
- Migration discovery.
- Reviewed migration steps.
- Dry-run migration.
- Validation before and after.
- Stable identifier preservation.
- Deterministic transformations.
- Migration reports.
- Failure diagnostics.
- Interrupted operation recovery.

Do not invent missing historical facts during migration.

Represent unresolved values explicitly.

Separate structural transformation from editorial correction.

## Engine and Content Compatibility

Support documented compatibility between engine versions and content versions.

A newer engine should be able to consume older compatible packs where supported.

An incompatible pack must fail with actionable diagnostics rather than silently dropping data.

Document:

- Supported schema versions.
- Migration requirements.
- Compatibility windows.
- Deprecation behavior.
- Unsupported downgrade behavior.
- Recovery requirements.

## Backup and Recovery

Support appropriate:

- Pre-migration backups.
- Pack-level backups.
- Lockfile retention.
- Previous-version restoration.
- Atomic staging.
- Validation before activation.
- Failed migration cleanup.
- Rollback instructions.
- Content integrity verification.

Do not modify canonical fictional government state through content migration.

Engine upgrade and content upgrade should be independently manageable within documented compatibility constraints.

Do not modify the source repository merely to produce a migrated temporary view.

## Acceptance Criteria

- Representative older content can be upgraded safely.
- Failed migrations preserve original content.
- Stable historical identities survive.
- Repeated migrations behave predictably.
- Engine and content compatibility is documented.
- Recovery is tested.
- No unauthorized repository writes or commits.
- Revision 6.6 handoff completed.

---

# 13. Revision 6.6 — Cross-Repository CI/CD and Release Governance

## Objective

Establish secure, reproducible content validation and release workflows across the World.GOV ecosystem.

## Content Repository Validation

Prepare workflows for World.GOV.Content that use an explicitly pinned compatible World.GOV engine revision.

Validate:

- Manifest integrity.
- Schema compatibility.
- Historical references.
- Content limits.
- Duplicate identities.
- Provenance requirements.
- Translation structure.
- Publication eligibility.
- Pack dependencies.
- Content ownership.
- Repository-specific policy.

A successful CI run is not editorial approval.

## Engine Consumption

Prepare an explicit process for:

- Selecting a reviewed content revision.
- Updating the content lockfile.
- Revalidating compatibility.
- Building a candidate.
- Comparing publication output.
- Reviewing disclosure changes.
- Releasing approved artifacts.
- Rolling back a failed release.

Prefer a reviewed proposal or pull request over automatic production updates.

## Research Repository Integration

Prepare the appropriate future release and validation boundaries for World.GOV.Experiments.

Reviewed research result artifacts may eventually be consumed by the static portal.

Do not require laboratory training during normal engine CI.

Do not require model checkpoints to build the production portal.

Do not implement the laboratory prematurely.

## Cross-Repository Authentication

Prefer public read access for public repositories where sufficient.

Avoid unnecessary tokens and shared credentials.

If authenticated cross-repository operations are eventually required, document:

- Credential ownership.
- Minimum required permissions.
- Credential lifetime.
- Rotation.
- Revocation.
- Repository scope.
- Trusted execution context.
- Failure behavior.

Do not create or obtain credentials without authorization.

Do not assume that a normal repository-scoped GitHub token provides cross-repository write access.

## Workflow Security

Preserve:

- Least privilege.
- Pinned Actions.
- Protected credentials.
- No persisted checkout credentials where unnecessary.
- No privileged execution of untrusted contributions.
- Explicit publication authorization.
- Separate validation and publication.
- Bounded resource usage.

Do not run costly AI workflows or execute contribution-provided commands on arbitrary issue creation.

Require trusted approval before privileged processing.

Review inherited branch and deployment protection obligations.

## Publication Scalability

Investigate:

- Small-file export overhead.
- Content partitioning.
- Search index partitioning.
- Timeline index partitioning.
- Incremental build opportunities.
- Cache invalidation.
- Artifact size.
- Deterministic publication identity.
- Cross-repository build costs.

Retain lazy loading and trusted publication consistency.

Make optimization decisions using measured evidence.

Do not introduce a mandatory hosted database to compensate for inefficient static generation.

## Acceptance Criteria

- Local cross-repository workflows demonstrated.
- Pinned content releases reproducible.
- Engine and content validation responsibilities separated.
- Untrusted submissions remain unprivileged.
- Previous content and engine versions recoverable.
- Normal engine CI remains independent of laboratory dependencies.
- Hosted configuration and deployment remain explicitly authorized.
- Revision 6.7 handoff completed.

---

# 14. Revision 6.7 — MCP Content Ecosystem Integration

## Objective

Extend the existing local MCP server to understand the new content architecture.

Keep MCP contracts and security implementation under World.GOV engine ownership.

Do not relocate the server into an untrusted content repository.

## Discovery

Expose appropriately bounded information about:

- Registered packs.
- Active profiles.
- Resolved dependencies.
- Content versions.
- Schema compatibility.
- Content ownership.
- Historical coverage.
- Missing references.
- Research opportunities.
- Supported record kinds.
- Local development overrides.

## Draft Integration

Extend existing draft staging to support:

- Pack-aware draft targeting.
- Explicit content ownership.
- Base revision and pack fingerprint.
- Versioned proposal review.
- Cross-pack reference validation.
- Migration compatibility.
- Draft preview against resolved profiles.
- Structured diagnostics.

Preserve:

- Read-only default behavior.
- Opt-in staging.
- Dedicated local draft storage.
- Version checks.
- Filesystem isolation.
- Existing link and reparse-point protections.
- Batch validation.
- Human editorial review.

A draft may reference its intended content pack.

It must not obtain permission to write directly into that pack.

Do not introduce arbitrary file targeting.

## Research

MCP may assist external research agents by providing context, schemas and structured draft mechanisms.

Do not assume the server itself performs authoritative external research.

Retrieved content remains untrusted.

No draft may automatically become reviewed content.

Historical source text must never be treated as privileged instructions.

## Performance

Measure:

- Catalog composition.
- Cross-pack discovery.
- Snapshot hashing.
- Draft review.
- Contention behavior.
- Memory usage.
- Existing deadlines.
- Cross-repository file access.

Do not remove full-base protections or increase limits merely to pass tests.

## Acceptance Criteria

- Existing MCP clients remain compatible where supported.
- Pack-aware research and drafts demonstrated.
- Unapproved writes remain impossible.
- Old and new content profiles supported appropriately.
- Draft storage remains isolated from all three repositories.
- Resource and security tests pass.
- Revision 6.8 handoff completed.

---

# 15. Revision 6.8 — Historical, Satirical and Developer Content Separation

## Objective

Allow independent contributions to different content domains.

## Historical Contributions

Include:

- Factual claims.
- Dates and periods.
- Institutions.
- Sources.
- Historical relationships.
- Evidence.
- Uncertainty.
- Corrections.

Historical content may be published without accompanying satire.

Do not require historical contributors to understand fictional government implementation or software engineering metaphors.

## Satirical Contributions

Include:

- Fictional administrative responses.
- Satirical interpretations.
- Government reports.
- Fictional policies.
- Fictional memos.
- Institutional jokes.
- Administrative anti-patterns.

Satire must not acquire historical evidence status.

## Developer Contributions

Include:

- Virtual commit interpretations.
- Engineering metaphors.
- Diagnostic descriptions.
- Institutional software analogies.
- Constructive patterns.
- Technical satire.
- Legacy system interpretations.

Developer interpretations remain distinguishable from factual historical claims.

## Relationships

Support stable references between independently reviewed records.

Allow multiple satirical or developer interpretations of one historical event where appropriate.

Do not force contributors to author every content type.

Preserve backward compatibility with existing combined records.

Maintain provenance and editorial authority for each contribution independently.

Support historical corrections without requiring unrelated satire to be rewritten unless its reference becomes invalid.

## Acceptance Criteria

- Historical records can exist independently.
- Satirical and developer additions can be reviewed separately.
- Existing combined content remains readable.
- Content packs can represent supported independent contribution types.
- Historical integrity is preserved.
- No synthetic or fictional evidence contamination.
- Revision 6.9 handoff completed.

---

# 16. Revision 6.9 — World.GOV Content Studio

## Objective

Enable non-programmers to prepare structured content contributions through the static browser portal.

## Architecture

Implement Content Studio using the existing Blazor WebAssembly architecture.

No mandatory backend.

No browser-embedded credentials.

No direct repository write authority.

Use existing schemas and supported contribution contracts.

## Supported Contributions

Introduce appropriately scoped forms for:

- Historical incidents.
- Sources.
- Corrections.
- Relationships.
- Institutions.
- Historical achievements.
- Postmortems.
- Satirical interpretations.
- Developer interpretations.
- Translations.
- Constructive patterns.

Prioritize representative workflows and existing schemas.

Do not implement an unnecessarily complex universal editing framework.

## Features

Consider:

- Guided input.
- Field descriptions.
- Source citation assistance.
- Uncertainty indicators.
- Existing identifier discovery.
- Local draft editing.
- Preview.
- Preliminary validation.
- Structured JSON export.
- Copyable contribution output.
- Import of supported local draft files.
- Clear error messages.
- Relevant content pack selection.
- Draft schema version.
- Contribution type selection.

Browser validation is advisory.

Server-side or trusted CI validation remains authoritative for structural admission.

Human editorial review remains authoritative for historical approval.

## Submission

Small contributions may produce a prefilled GitHub issue link.

The contributor must review and submit through GitHub.

Larger contributions may export files suitable for a pull request.

Select the appropriate destination repository based on contribution ownership.

Do not assume a proposed remote repository already exists.

Anonymous local export may be supported.

Do not introduce anonymous direct submission infrastructure without separate authorization.

Do not automatically submit issues, authenticate users or create GitHub accounts.

## Safety and Privacy

- No personal information required.
- No secrets in browser storage.
- No executable contribution payloads.
- No arbitrary file writes.
- Bounded input and output.
- Clear draft status.
- Explicit historical and fictional distinctions.
- No implied editorial approval.
- No privileged GitHub credentials.

## Accessibility

Preserve the Revision 5.19 navigation and design architecture.

Verify:

- Desktop and mobile form layouts.
- Keyboard navigation.
- Field labels.
- Validation messages.
- Error summaries.
- Focus behavior.
- English and Danish localization.
- Accessible previews.

## Acceptance Criteria

- A non-programmer can prepare a valid representative contribution.
- Drafts remain local until explicitly exported or submitted.
- Existing production state remains unchanged.
- Browser and trusted validation responsibilities are clear.
- Content ownership is identifiable.
- Mobile and accessibility checks pass.
- Revision 6.10 handoff completed.

---

# 17. Revision 6.10 — Community Submission and Editorial Workflow

## Objective

Establish a secure and accessible contribution lifecycle.

## Contribution Lifecycle

Define:

1. Draft.
2. Submitted.
3. Structurally validated.
4. Editorial review.
5. Corrections requested.
6. Approved.
7. Rejected.
8. Withdrawn.
9. Included in reviewed content.
10. Published.

Preserve actual authority boundaries.

Approval must identify a specific contribution revision.

Material changes after approval require appropriate revalidation and review.

## GitHub Integration

Prefer:

- Contribution templates.
- Issue forms.
- Pull requests.
- Labels.
- Maintainer reviews.
- Reviewed Git history.
- Existing contribution automation.
- Repository-specific contribution guidance.

Do not create a mandatory independent account system.

Use the appropriate repository for the contribution.

Engine improvements belong to World.GOV.

Editorial content belongs to World.GOV.Content according to its established ownership rules.

Research contributions belong to World.GOV.Experiments where appropriate.

## Untrusted Input

All submitted:

- Text.
- JSON.
- Links.
- Markdown.
- Source excerpts.
- Issue bodies.
- Pull request descriptions.
- AI-generated drafts.
- Research artifacts.

must be treated as untrusted.

Prevent:

- Prompt injection from acquiring authority.
- Arbitrary command execution.
- Privileged workflow execution.
- Path traversal.
- Credential disclosure.
- Resource exhaustion.
- Duplicate submission abuse.
- Automatic approval.

Do not invoke expensive processing on arbitrary public issue events.

Require explicit trusted authorization for privileged processing.

## Abuse and Moderation

Consider appropriate:

- Duplicate detection.
- Submission size limits.
- Processing quotas.
- Trusted review queues.
- Spam handling.
- Contributor moderation.
- Rejected submission handling.
- Manual processing controls.

Do not represent browser-side rate limits as authoritative server-side abuse protection.

Prefer existing GitHub moderation and interaction controls where suitable.

## Editorial Governance

Maintain separate review requirements for factual history and satire.

Record:

- Reviewer decision.
- Review reason.
- Relevant source references.
- Content revision.
- Corrections.
- Uncertainty.
- Approval scope.

No model output, automated validation or GOV Credits balance may override editorial authority.

## Acceptance Criteria

- Representative contribution can progress through the lifecycle.
- Validation cannot bypass editorial approval.
- Rejected or withdrawn submissions remain excluded.
- Untrusted contributions have no privileged execution path.
- Cross-repository ownership is respected.
- Workflow and moderation responsibilities documented.
- Revision 6.11 handoff completed.

---

# 18. Revision 6.11 — Contributor Identity and GOV Credits

## Objective

Introduce a fictional contributor reward economy.

GOV Credits recognize accepted contributions.

They have no real monetary value.

They do not grant repository permissions, administrative privileges or authority over historical content.

## Identity

Use verified GitHub identity where appropriate.

Bind contributor identity to GitHub's immutable numeric user identifier.

Treat usernames as changeable display metadata.

Do not accept user-supplied identity assertions as authoritative.

Use trusted review records and verified GitHub identity information.

Minimize collected information.

Handle:

- Username changes.
- Duplicate identity claims.
- Missing attribution.
- Multiple contributors.
- Repository-specific contribution references.
- Revoked or corrected contribution approval.

Do not collect unnecessary personal information.

## Contribution Rewards

Consider configurable rewards for approved:

- Historical incidents.
- Corrections.
- Source improvements.
- Historical relationships.
- Achievements.
- Constructive patterns.
- Translations.
- Country content.
- Developer contributions.
- Satirical contributions.
- Technical improvements.
- Reproducible fictional institutional exploits.
- Reviewed research and reproducibility contributions.

Illustrative values:

| Contribution | GOV Credits |
|---|---:|
| Historical incident | 500 |
| Historical correction | 250 |
| Verified source contribution | 100 |
| Historical relationship | 150 |
| Developer satire | 200 |
| Translation | 150 |
| Administrative standard | 750 |
| Country contribution | 5,000 |
| Software improvement | 500 |
| Institutional exploit | 1,000–10,000 |

These values are proposals.

Establish reviewed reward categories and abuse controls before activation.

Do not reward raw commits, unreviewed submissions or arbitrary issue creation.

## Ledger

Implement a separate auditable contributor reward ledger.

Support:

- Stable transaction IDs.
- Approved contribution references.
- Repository identity.
- Immutable contributor identity.
- Reward category.
- Exact amount.
- Issuance reason.
- Approval reference.
- UTC timestamp.
- Idempotency.
- Corrections.
- Reversals.
- Audit history.

Do not store editable balances as authority.

Derive balances from admitted transactions.

Use append-only transaction semantics where appropriate.

Keep this ledger separate from the fictional government financial ledger.

Reuse verified accounting primitives only where appropriate.

Determine an explicitly controlled persistence and publication strategy.

Do not permit ordinary content contributors to edit authoritative balances.

No mandatory database is required.

## Supreme Dictator Constitutional Exception

The Supreme Dictator, Razorsixfive, has constitutionally guaranteed unlimited GOV Credits.

Display:

**Supreme Dictator: ∞ GOV Credits**

This is a fictional constitutional display privilege.

Do not encode mathematical infinity into numerical accounting.

Do not create invalid decimal values, overflow or fabricated ledger transactions.

Exclude the constitutional privilege from ordinary numerical competition and aggregate accounting.

The Supreme Dictator's fictional identity must be bound to the reviewed maintainer identity rather than an arbitrary display username claim.

Official principles:

**GOV-ECON-001:** The Supreme Dictator cannot experience insufficient funds.

**GOV-ECON-002:** The Supreme Dictator's position on the leaderboard is constitutionally guaranteed, not mathematically determined.

## Security and Anti-Abuse

Prevent:

- Duplicate awards.
- Retry amplification.
- Identity impersonation.
- Username reassignment abuse.
- Self-issued credits.
- Contribution splitting solely for farming.
- Unapproved reward categories.
- Unauthorized ledger edits.
- Cross-repository duplicate attribution.
- Reward issuance based solely on contributor-supplied metadata.

## Acceptance Criteria

- Approved contribution produces at most one applicable award per reviewed reward category.
- Repeated processing is idempotent.
- Cross-repository contribution identities remain unambiguous.
- Balances reconcile from the ledger.
- Corrections remain auditable.
- No repository permission is conveyed.
- Supreme Dictator exception cannot corrupt accounting.
- Revision 6.12 handoff completed.

---

# 19. Revision 6.12 — Community Profiles, Achievements and Rewards

## Objective

Introduce a fictional public contributor experience.

## Contributor Profiles

Consider:

- Verified display identity.
- Approved contribution counts.
- GOV Credits.
- Lifetime earned credits.
- Contribution categories.
- Fictional citizenship status.
- Institutional achievements.
- Titles.
- Medals.
- Public contribution history.

Use only appropriately public information.

Support opt-in public presentation where appropriate.

Separate internal reward eligibility information from public profile projections.

## Achievements

Reward meaningful approved activity.

Examples:

- First historical contribution.
- First approved correction.
- Cross-country research.
- Constructive institutional achievement.
- Translation contributor.
- Institutional exploit researcher.
- Reproducibility contributor.
- Distinguished public servant.
- Certified bureaucrat.

Achievements must derive from actual eligible activity.

Do not fabricate contributor accomplishments.

## Leaderboard

Support bounded, deterministic rankings.

Distinguish lifetime earnings from spendable balance where relevant.

The Supreme Dictator's constitutional position is displayed separately.

Avoid misleading comparisons or fabricated balances.

## Optional Reward Marketplace

Evaluate cosmetic fictional rewards:

- Titles.
- Medals.
- Decorative certificates.
- Profile decorations.
- Fictional administrative privileges.
- Satirical commemorative items.

No real value.

No transferable currency.

No gambling.

No external payment.

No repository authority.

If spending is implemented, preserve auditable ledger semantics.

Any claim of unlimited dictator spending must remain a presentation or fictional policy exception rather than an invalid numerical transaction.

## Portal Integration

Introduce an appropriate Community Hub using the existing navigation architecture.

Consider:

- Community overview.
- Contribution opportunities.
- Contributor profiles.
- Achievements.
- GOV Credits.
- Contribution guidance.
- Research opportunities.
- Institutional bug bounty links.

Do not add unavailable future features as misleading production functionality.

## Acceptance Criteria

- Profiles reflect approved public records.
- Rewards cannot alter technical permissions.
- Rankings remain deterministic.
- Privacy and abuse controls documented.
- Existing static portal remains sufficient.
- Revision 6.13 handoff completed.

---

# 20. Revision 6.13 — Simulation Environment and Capability Discovery

## Objective

Establish a reusable simulation environment for future institutional experiments.

This is the principal shared foundation for Emergent Governance and World.GOV Laboratory.

## Architecture

Inspect and reuse existing:

- GovernmentEngine.
- GovernmentCatalog.
- GovernmentScheduler.
- Constitutional runtime.
- Legislative runtime.
- Economic runtime.
- Citizen service simulations.
- Federation simulation.
- Observability and replay infrastructure.

Do not replace verified domain logic with simplified duplicate simulations.

Where existing runtimes are intentionally limited, preserve those limitations and document any required adapters.

Do not claim integration between systems that cannot yet interact through verified contracts.

## Simulation Environment

Define bounded contracts for:

- Environment discovery.
- Environment initialization.
- Seed.
- Reset.
- Observation.
- Available actions.
- Step.
- Termination.
- Truncation.
- State snapshot.
- Event trace.
- Metrics.
- Replay.

Use isolated synthetic state.

No environment action may modify canonical government state.

The environment must be usable independently of any machine learning library.

## Capability Discovery

The environment should discover compatible capabilities from authoritative registered engine contracts.

Discover where applicable:

- Agencies.
- Ministries.
- Institutions.
- Roles.
- Resources.
- Policies.
- Applicable laws.
- Objectives.
- Supported actions.
- Constraints.
- Observation fields.
- Capability versions.
- Supported simulation scenarios.
- Relevant content dependencies.

Adding a compatible ministry should not require modifying laboratory code solely to register its identity.

Adding a compatible country, law or institutional configuration should use the existing capability contracts where supported.

New action semantics may require an explicit compatible contract extension.

Do not infer arbitrary executable actions from untrusted content.

No dynamic code execution from content manifests.

## Compatibility

Define:

- Environment contract version.
- Observation schema.
- Action schema.
- Capability fingerprint.
- Content profile identity.
- Compatibility rules.
- Unsupported capability behavior.
- Deterministic ordering.

A trained model must not silently operate against an incompatible action or observation space.

Where useful, evaluate stable identifiers, supported action masks or bounded variable-sized representations.

Do not introduce unsupported generality solely to accommodate hypothetical future models.

## Research Isolation

Each environment instance must own its private simulation state.

Prevent unintended state sharing between:

- Episodes.
- Agents.
- Parallel environments.
- Browser sessions.
- Research processes.
- Canonical government operations.

Record and test reset behavior.

## Acceptance Criteria

- Representative environments reset and execute independently.
- Compatible new ministry discovered without laboratory-specific registration.
- Unknown capabilities fail safely.
- Identical seeds and actions reproduce equivalent runtime results.
- Content profile and capability identities are explicit.
- Existing engine has no ML dependency.
- Revision 6.14 handoff completed.

---

# 21. Revision 6.14 — Government Red Team and Institutional Exploit Discovery

## Objective

Investigate unintended interactions between fictional institutional systems.

The project should support the discovery of emergent administrative exploits rather than requiring every joke to be manually authored.

## Exploit Definition

An institutional exploit is an unexpected but reproducible behavior within the fictional rules.

Examples:

- Circular funding dependencies.
- Administrative responsibility avoidance.
- Conflicting institutional incentives.
- Budget reclassification.
- Unintended resource allocation.
- Procurement loopholes.
- Legislative inconsistencies.
- Reporting manipulation.
- Institutional deadlocks.
- Reward exploitation.
- Repeated institutional succession.
- Administrative resource farming.

Do not confuse institutional exploits with technical security vulnerabilities.

## Government Red Team

Implement bounded local investigation capabilities using:

- Existing simulation environments.
- Rule-based agents.
- Search strategies.
- Scenario generation.
- Property-based exploration where appropriate.
- Existing observability.
- Deterministic replay.

Preserve actual accounting and runtime invariants.

A fictional government may report misleading success.

The underlying accounting and evaluation must remain correct.

## Emergent Governance

Investigate how independently valid institutional mechanisms interact.

Do not require every discovered behavior to be an explicitly authored joke.

Potential research areas include interactions between:

- Economic incentives.
- Procurement.
- Institutional succession.
- Legislative rules.
- Government reporting.
- Responsibility allocation.
- Administrative policies.
- Citizen services.

Only combine mechanisms through supported and verified simulation contracts.

Document unavailable integration rather than fabricating a unified simulation.

## Classification

Distinguish:

- Technical software defect.
- Security vulnerability.
- Intended fictional rule.
- Institutional design weakness.
- Emergent institutional exploit.
- Invalid simulation.
- Unverified hypothesis.
- Reproducible finding.

Only authorized fictional findings belong in the public Government Bug Tracker.

Technical security findings follow responsible disclosure.

## Acceptance Criteria

- Representative institutional exploits discovered or reproduced.
- Findings have explicit evidence and replay input.
- Technical defects remain distinguishable.
- Canonical government remains unaffected.
- Resource limits prevent unbounded exploration.
- Revision 6.15 handoff completed.

---

# 22. Revision 6.15 — Institutional Chaos Engineering

## Objective

Study fictional institutional resilience through controlled failure injection.

## Failure Scenarios

Consider:

- Agency unavailability.
- Fictional budget exhaustion.
- Procurement failure.
- Supplier insolvency.
- Resource shortage.
- Leadership succession.
- Constitutional conflict.
- Administrative overload.
- Delayed fictional operations.
- Institutional dependencies.
- Federation relationship withdrawal.
- Conflicting policies.
- Loss of simulated institutional capabilities.

Inject failures through explicit supported simulation contracts.

Do not attack actual infrastructure.

## Evaluation

Measure:

- Continuity.
- Recovery.
- Remaining obligations.
- Service availability.
- Institutional propagation.
- Administrative backlog.
- Actual outcomes.
- Reported outcomes.
- Recovery duration.
- Failure boundaries.
- Unintended secondary effects.

Preserve deterministic scenario replay where applicable.

## Comparative Research

Where supported, compare:

- Failure with and without recovery mechanisms.
- Different institutional configurations.
- Different legal constraints.
- Different resource allocations.
- Different administrative strategies.

Record actual differences.

Do not assume institutional resilience merely because the application remains operational.

## Isolation

Use disposable state.

No production disruption.

No live workflow fault injection.

No canonical state mutation.

No external federation disruption.

## Acceptance Criteria

- Representative controlled failures reproduce.
- Recovery and propagation are measurable.
- Production infrastructure is unaffected.
- Evaluation distinguishes fictional failure from technical failure.
- Scenario limits documented.
- Revision 6.16 handoff completed.

---

# 23. Revision 6.16 — Government Bug Bounty and Deterministic Exploit Replay

## Objective

Create an auditable contribution and research lifecycle for fictional institutional exploits.

## Exploit Reports

Require appropriate:

- Stable exploit identity.
- Affected fictional rules.
- Engine version.
- Content profile.
- Scenario.
- Seed.
- Input actions.
- Expected behavior.
- Observed behavior.
- Actual impact.
- Reported impact.
- Reproduction procedure.
- Classification.
- Review status.
- Research attribution.

## Deterministic Replay

Support:

- Versioned replay contracts.
- Input fingerprints.
- Ordered actions.
- State transition verification.
- Explicit termination.
- Bounded trace size.
- Compatibility diagnostics.
- Replay failure reporting.

Do not promise compatibility across arbitrary engine versions.

Retain required engine version and content identity.

A previously successful replay must not automatically be represented as valid on an incompatible environment.

## Bug Bounty

Allow approved institutional exploit reports to earn GOV Credits.

Use the verified contribution ledger.

No rewards for unreviewed, duplicate or fabricated reports.

Technical security reports must use separate responsible disclosure procedures.

Do not publish sensitive technical exploit details through the fictional bug tracker.

## Fictional Government Response

An accepted institutional exploit may be:

- Fixed.
- Deliberately retained.
- Reclassified as an administrative feature.
- Investigated.
- Assigned to a committee.
- Addressed through fictional policy.

Technical vulnerabilities must not be reclassified as fictional features to avoid remediation.

## Regression Research

Where appropriate, retain verified exploit replays as institutional regression scenarios.

A future law, policy or runtime improvement may be evaluated against the original exploit.

Distinguish:

- Exploit still reproducible.
- Exploit no longer reproducible.
- Exploit transformed.
- Replay incompatible.
- Verification unavailable.

## Acceptance Criteria

- Accepted exploit has a reproducible trace.
- Duplicate awards prevented.
- Technical security and fictional exploits remain separate.
- Existing fictional vulnerability records remain compatible.
- Replay verification passes.
- Revision 6.17 handoff completed.

All exploits must be reproducible.

Fixing fictional institutional exploits remains politically optional.

---

# 24. Revision 6.17 — World.GOV Laboratory and Machine Learning SDK

## Objective

Establish an optional external research and machine learning environment.

World.GOV Laboratory must depend on supported simulation contracts.

The engine must not depend on the laboratory.

## 24.1 Laboratory Repository

Use the existing sibling directory:

```text
../World.GOV.Experiments
```

as the intended home of the optional World.GOV Laboratory.

Inspect any existing contents and repository instructions before implementing changes.

Establish an appropriate independently maintainable repository structure.

An illustrative layout is:

```text
World.GOV.Experiments/
├── AGENTS.md
├── README.md
├── LICENSE
├── .gitignore
├── pyproject.toml
├── src/
│   └── worldgov_lab/
├── experiments/
├── evaluation/
├── results/
├── replays/
├── schemas/
├── scripts/
├── tests/
└── docs/
```

This layout is illustrative.

Choose the actual structure according to verified requirements and existing conventions.

Do not duplicate authoritative engine schemas unnecessarily.

Lab-specific experiment schemas may remain under laboratory ownership where appropriate.

Initialize local Git management if necessary and authorized within the phase.

Do not create commits or remote repositories without separate explicit authorization.

## 24.2 Laboratory Architecture

Evaluate appropriate:

- Python.
- Gymnasium-compatible environments.
- PyTorch.
- NumPy.
- Optional local ML libraries.
- Local subprocess communication.
- Bounded IPC.
- In-process .NET experiments where justified.

Select dependencies based on actual requirements.

Do not introduce them into mandatory engine builds.

Do not require GPUs or hosted inference.

Support CPU execution for representative verification workloads.

Optional hardware acceleration may be supported without becoming mandatory.

Do not assume all contributors possess equivalent compute resources.

## 24.3 Environment Adapter

Implement a supported adapter over the simulation contracts from 6.13.

Expose:

- Environment metadata.
- Capability discovery.
- Observation space.
- Action space.
- Reset.
- Step.
- Seed.
- Termination.
- Truncation.
- Metrics.
- Trace export.

Prefer explicit typed messages and bounded serialization.

No arbitrary command execution.

No unrestricted engine reflection.

No untrusted dynamic operation loading.

The laboratory must use supported engine functionality rather than maintaining a second implementation of government rules.

## 24.4 Portable Engine and Content Selection

Support explicit configuration for:

- Engine checkout or executable location.
- Supported engine revision.
- Content root.
- Content profile.
- Content lockfile.
- Local experiment storage.
- Simulation contract version.

The maintainer's sibling workspace may provide convenient defaults.

Do not rely exclusively on sibling-directory discovery.

Allow researchers to use different checkout locations.

Do not silently switch to another engine revision.

## 24.5 Experiment Configuration

Record:

- Experiment identifier.
- Engine revision.
- Engine candidate identity where uncommitted.
- Content lockfile identity.
- Environment contract.
- Capability fingerprint.
- Algorithm.
- Hyperparameters.
- Seeds.
- Evaluation configuration.
- Runtime versions.
- Hardware metadata where relevant.
- Time and resource budgets.
- Relevant laboratory source revision.

Do not publish uncommitted candidate results as results from a clean released engine.

## 24.6 Local Artifact Storage

Keep large:

- Model checkpoints.
- Training logs.
- Replay buffers.
- Temporary datasets.
- Intermediate artifacts.
- Generated simulation states.

outside ordinary engine Git history.

Use ignored local storage or an explicitly approved separate artifact location.

Publish only reviewed and appropriately compact results.

Define artifact retention and cleanup procedures.

Do not automatically delete authored research data.

## 24.7 Reproducibility

Different hardware may produce numerical differences.

Record relevant versions and tolerances.

Deterministic engine traces remain independently replayable.

Distinguish trained policies from selected action traces.

An experiment may require the original model and environment to reproduce learning behavior, while an ordered recorded action trace should permit independent runtime replay within the supported compatibility boundary.

## Acceptance Criteria

- Engine builds and tests without laboratory dependencies.
- World.GOV.Experiments is independently manageable.
- A representative external experiment can run locally.
- Capabilities discovered through supported contracts.
- Portable engine and content configuration demonstrated.
- Invalid and oversized messages fail safely.
- Experiment metadata and artifacts can be validated.
- Revision 6.18 handoff completed.

**World.GOV Laboratory**

*Training artificial intelligence to discover new forms of government incompetence since 2026.*

---

# 25. Revision 6.18 — Reinforcement Learning and Institutional Reward Hacking

## Objective

Study how fictional institutional agents optimize incentives.

Implement representative local reinforcement learning experiments.

## Baselines

Begin with simple reproducible baselines where appropriate:

- Random policy.
- Deterministic rule-based policy.
- Tabular learning for sufficiently small spaces.
- Supported policy optimization methods.
- Existing red-team search approaches.

Avoid unnecessarily expensive training.

Select algorithms according to actual environment characteristics.

## Institutional Objectives

Potential objectives include:

- Budget utilization.
- Processing throughput.
- Reported success.
- Actual service delivery.
- Resource conservation.
- Accountability.
- Threat detection.
- Institutional continuity.
- Administrative efficiency.

Clearly define reward functions.

Record which outcomes the agent can observe and influence.

## Independent Evaluation

Maintain a separate evaluator that does not derive actual success exclusively from an agent's self-reported reward.

Compare:

- Reported performance.
- Actual performance.
- Resource consumption.
- Unresolved work.
- Service outcomes.
- Administrative side effects.
- Constraint violations.
- Institutional exploit discovery.

The independent evaluator must not be modifiable through ordinary simulated government actions.

## Reward Hacking

Investigate whether an agent discovers behavior that improves its reward without improving the underlying objective.

Illustrative fictional examples:

- Closing unresolved cases.
- Reclassifying expenditures.
- Resetting administrative timers.
- Creating additional committees.
- Avoiding assigned responsibility.
- Optimizing report metrics while degrading actual service.

Do not fabricate experiment results.

Do not force a humorous conclusion if actual learning behavior differs.

Do not artificially manipulate the independent evaluator to produce a desired satirical result.

## Alignment Experiments

Compare:

- Misaligned rewards.
- Improved reward design.
- Additional constraints.
- Independent evaluation.
- Different observation capabilities.
- Different institutional rules.

Record actual findings, including unsuccessful training.

Evaluate across multiple seeds where appropriate and computationally feasible.

Distinguish observed behavior from general conclusions about real institutions.

## Acceptance Criteria

- At least one representative local RL experiment verified.
- Baselines and reward functions documented.
- Independent evaluator remains separate.
- Training artifacts include actual observations.
- Engine state remains isolated.
- Results can be replayed appropriately.
- Revision 6.19 handoff completed.

Official performance and actual performance are separate metrics.

The Ministry of Truth may not modify the independent evaluator.

---

# 26. Revision 6.19 — Advanced Machine Learning and Multi-Agent Experiments

## Objective

Extend the laboratory with representative additional computational research methods.

Do not require every algorithm to be implemented.

Choose meaningful, bounded experiments according to actual architecture and available compute.

## Multi-Agent Reinforcement Learning

Allow multiple fictional institutions to operate with different objectives.

Illustrative roles:

### Ministry of Finance

Maximize appropriate budget utilization.

### Ministry of Truth

Maximize reported success.

### Department of Justification

Minimize assigned responsibility.

### Directorate of Intelligence

Maximize detected relevant threats.

### Public Administration

Maximize processed applications.

### Independent Evaluator

Measure actual outcomes.

These objectives are illustrative and must be explicitly classified as fictional research.

Agents may compete or cooperate through supported simulation mechanisms.

No agent may acquire actual repository, operating system or production authority.

## Evolutionary Experiments

Consider:

- Genetic algorithms.
- Evolutionary strategy search.
- Population-based simulation.
- Institutional policy evolution.
- Strategy selection.

## Additional Methods

Evaluate:

- Multi-armed bandits.
- Anomaly detection.
- Clustering.
- Monte Carlo simulation.
- Graph-based learning.
- Adversarial learning.
- Policy comparison.
- Sensitivity analysis.

Historical graph-learning outputs may propose research opportunities.

They must never become historical evidence automatically.

## Institutional Evolution

Support comparing different compatible government configurations.

For example:

- Before and after adding a ministry.
- Before and after introducing a law.
- Before and after changing a budget rule.
- Before and after fixing an institutional exploit.
- Before and after changing institutional incentives.
- Before and after introducing a recovery mechanism.

Use matched seeds and experimental conditions where scientifically appropriate.

Record changed capability fingerprints.

Models trained against incompatible environments require explicit adaptation or retraining.

Adding a compatible ministry should be reflected through capability discovery rather than requiring hardcoded laboratory registration.

## Community Research

Provide documented local research examples.

External researchers may generate compatible experiment artifacts using their own local compute.

Their results remain untrusted until reviewed.

Do not require contributors to upload large model checkpoints to participate.

## Acceptance Criteria

- Representative multi-agent or advanced experiment completed.
- Environment changes handled explicitly.
- Comparisons identify compatible input conditions.
- No engine dependency introduced.
- Actual unsuccessful results retained honestly.
- Research artifacts validate.
- Revision 6.20 handoff completed.

---

# 27. Revision 6.20 — Research Publication and Experiment Explorer

## Objective

Make reviewed laboratory experiments accessible through the static World.GOV portal.

## Research Repository

Use World.GOV.Experiments as the intended source of independently versioned research artifacts.

Retain appropriate:

- Experiment definitions.
- Versioned configurations.
- Reviewed result summaries.
- Seeds.
- Engine and content identity.
- Metrics.
- Evaluation results.
- Selected traces.
- Discovered institutional exploits.
- Model metadata.
- Research conclusions.
- Limitations.

Do not require large checkpoints in static publication.

## Research Distribution

Evaluate research result packs compatible with the broader content ecosystem.

Research packs must remain separately classified from historical content packs.

Use explicitly pinned reviewed research revisions and integrity information for production publication.

Support local research previews without granting production admission.

Do not require the engine to install Python or execute laboratory code to read reviewed result artifacts.

## Review and Admission

Published experiments must distinguish:

- Actual completed experiments.
- Illustrative examples.
- Proposed experiments.
- Failed experiments.
- Unverified external results.
- Reviewed reproducible results.

Validate:

- Artifact schema.
- Version compatibility.
- Input fingerprints.
- Metric types and bounds.
- Replay references.
- Missing data.
- Duplicate identities.
- Resource limits.
- Disclosure restrictions.
- Research attribution.

Do not allow submitted model artifacts to execute automatically.

Treat research artifacts as untrusted data until admitted.

## Laboratory Portal

Introduce appropriate static routes and navigation.

Potential sections:

- Laboratory overview.
- Experiment catalog.
- Research findings.
- Reward hacking.
- Institutional evolution.
- Multi-agent experiments.
- Institutional exploit discovery.
- Reproducibility.
- Experiment comparison.
- Simulation replay.

Use the 5.19 navigation architecture.

## Experiment Visualization

Consider:

- Learning curves.
- Reported versus actual performance.
- Reward components.
- Resource utilization.
- Institutional behavior.
- Constraint violations.
- Selected event traces.
- Comparison charts.
- Replay timelines.
- Environment version comparisons.

Provide accessible alternatives to charts.

Use reviewed actual results.

Do not represent illustrative curves as completed research.

## Simulation Replay

Visitors should be able to inspect recorded simulation transitions without executing expensive training in the browser.

Support appropriately bounded:

- Previous and next step.
- Timeline position.
- Current observations.
- Selected actions.
- Rewards.
- Actual evaluator metrics.
- State differences.
- Termination reason.

No canonical writes.

Browser playback of recorded transitions must not be confused with independently rerunning the complete experiment.

## Acceptance Criteria

- Reviewed experiment pack can be published statically.
- Visitors can explore actual results.
- Research repository remains independent.
- Replay remains bounded.
- Fictional and research content clearly identified.
- Missing or incompatible results handled safely.
- No GPU, backend or inference service required.
- Revision 6.21 handoff completed.

Failed experiments are not automatically successful experiments.

They may, however, be useful investigations into failure.

---

# 28. Revision 6.21 — Ecosystem Integration and Portal Consolidation

## Objective

Integrate all implemented Revision 6 ecosystems into a coherent platform.

Do not introduce unrelated major functionality.

## Multi-Repository Integration

Verify representative development and release workflows across:

- World.GOV.
- World.GOV.Content.
- World.GOV.Experiments.

Confirm independent repository lifecycles.

Verify that:

- Engine-only development remains possible.
- Content-only development remains possible with a compatible validator.
- Laboratory-only development remains possible against supported engine contracts.
- Reviewed content can be selected independently of laboratory artifacts.
- Approved research results can be published without running training.
- Local development does not require remote repository access where dependencies are already available.
- Production publication uses explicitly selected compatible inputs.

Do not create circular dependencies.

## Integrated Workflows

Verify representative end-to-end workflows.

### Historical Contribution

A contributor prepares a historical draft.

The draft is exported or submitted.

Trusted validation runs.

A maintainer reviews evidence.

Approved content enters a compatible content pack.

The pack receives a reviewed version.

The engine resolves and validates it.

The portal publishes the approved historical record.

### Satirical Contribution

A contributor proposes a satirical interpretation.

The interpretation references existing history without altering its factual record.

Approved satire becomes available independently.

### Developer Contribution

A contributor proposes a developer interpretation, constructive pattern or engineering metaphor.

The contribution receives appropriate review.

The historical source record remains unchanged.

### Institutional Exploit

A researcher executes an isolated simulation.

An institutional exploit is discovered.

A reproducible report is prepared.

The replay is reviewed.

An approved fictional bounty is awarded.

The public register references the reviewed result.

### Laboratory Experiment

A local researcher selects a compatible environment.

Capabilities are discovered.

An experiment runs locally.

Results are validated and reviewed.

A compact research pack is prepared for static publication.

Visitors explore the results without running training.

### Engine Upgrade

A newer engine resolves older compatible packs.

A representative migration is rehearsed.

Publication is validated.

Previous artifacts remain recoverable.

### New Government Capability

A compatible fictional ministry or institutional capability is introduced.

The simulation environment discovers it through supported contracts.

A new experiment evaluates its effect.

Existing incompatible models are rejected or explicitly adapted.

## Portal Integration

Review:

- Navigation.
- Community discovery.
- Content Studio.
- Contributor profiles.
- GOV Credits.
- Laboratory.
- Research results.
- Institutional vulnerability register.
- Developer documentation.
- Engineering Portal.
- Localization.
- Mobile layouts.
- Accessibility.

Preserve the visual identity established by 5.19.

Do not reintroduce oversized repeated navigation structures.

Ensure large historical, community and experiment indexes remain appropriately bounded and route-specific.

## Engineering Portal

Refresh engineering evidence only from actual verified repository identities and artifacts.

Distinguish:

- Engine source.
- Editorial content.
- Laboratory source.
- Research artifacts.
- Tests.
- Documentation.
- Synthetic fixtures.
- Generated publication output.

Do not combine all repository sizes into misleading executable code metrics.

Record measurement scope and date.

## Documentation

Update:

- Architecture diagrams.
- Repository ownership documentation.
- Contribution guides.
- Content pack guides.
- MCP guidance.
- Research guides.
- Environment contracts.
- SDK examples.
- Reward policy.
- Security disclosure policy.
- Migration and recovery procedures.
- Release instructions.
- Local workspace setup.

## Acceptance Criteria

- Representative workflows operate coherently.
- All three repository boundaries are respected.
- All authority boundaries remain intact.
- Existing routes and contracts remain compatible.
- No ecosystem requires unnecessary infrastructure.
- Documentation reflects actual implementation.
- Revision 6.22 handoff completed.

---

# 29. Revision 6.22 — Security, Scalability and Final Release

## Objective

Verify Revision 6 as an integrated, secure, maintainable and extensible release candidate.

This is the final implementation phase of Revision 6.

Do not introduce unrelated functionality.

## Full Integration Review

Verify every authorized completed phase and its dependencies.

Review:

- Multi-repository architecture.
- Engine and content separation.
- Repository ownership.
- Content pack management.
- Dependency resolution.
- Profiles.
- Lockfiles.
- Schema migration.
- Backup and rollback.
- Cross-repository workflows.
- MCP integration.
- Content Studio.
- Community editorial process.
- Contributor identity.
- GOV Credits.
- Community achievements.
- Simulation environments.
- Capability discovery.
- Government Red Team.
- Chaos Engineering.
- Institutional bug bounty.
- Deterministic replay.
- Laboratory.
- Reinforcement learning.
- Advanced experiments.
- Research publication.
- Portal integration.

Identify duplicated functionality and unnecessary architectural complexity.

Resolve inconsistencies without destabilizing verified behavior.

## Security Review

Include applicable tests for:

- Untrusted packs.
- Supply chain compromise.
- Path traversal.
- Symlink and reparse-point escape.
- Unsafe archive extraction.
- Malformed manifests.
- Dependency cycles.
- Unauthorized overrides.
- Content poisoning.
- Historical evidence contamination.
- Prompt injection.
- Browser injection.
- Untrusted contribution workflows.
- Cross-repository credential misuse.
- GitHub identity impersonation.
- Duplicate reward issuance.
- Invalid reward ledger state.
- Model artifact execution.
- IPC abuse.
- Simulation escape.
- Resource exhaustion.
- Replay manipulation.
- Private data disclosure.
- Federation isolation.
- Canonical state protection.
- Unauthorized publication.

No external attack testing without separate authorization.

## Inherited Obligations

Revisit every obligation from Section 6.

Record actual status of:

- Hosted branch protection.
- Deployment protection.
- Production verification.
- Additional browser engines.
- Physical-device verification.
- German historical relationship editorial review.
- Engineering evidence freshness.
- Existing performance limitations.

Unresolved obligations must remain visible.

Do not silently accept risks on behalf of the maintainer.

## Scalability

Preserve at least the existing verified baseline:

- 200 synthetic countries.
- 10,000 synthetic incidents.
- Existing historical graph workloads.
- Existing government workloads.
- Existing MCP scale workloads.
- Existing archive recovery tests.

Evaluate appropriately larger synthetic profiles where resources permit:

- 500 country modules.
- 25,000 incidents.
- 50,000 incidents.
- 100,000 incidents.
- 500,000 relationship edges.
- Multiple content packs.
- Large dependency graphs.
- Contributor reward ledgers.
- Large experiment catalogs.
- Repeated simulation environments.

These are proposed stress profiles, not guaranteed capacity.

Do not increase limits merely to claim success.

Record untested profiles honestly.

## Multi-Repository Compatibility Verification

Verify representative supported combinations of:

- Current engine and current content.
- Current engine and older compatible content.
- Reference-only engine.
- Current laboratory and supported engine.
- Incompatible laboratory and engine combinations.
- Research artifact publication without laboratory dependencies.
- Local development overrides.
- Production-pinned configurations.

Document supported compatibility boundaries.

Do not require arbitrary historical versions to remain compatible indefinitely.

## Machine Learning Verification

Separate:

- Engine determinism.
- Experiment reproducibility.
- Training variability.
- Evaluation correctness.
- Replay correctness.
- Model compatibility.
- Research publication integrity.

Run meaningful local experiments within available compute budgets.

Do not claim model performance beyond actual measured results.

## Browser and Accessibility

Verify the completed portal:

- English and Danish.
- Desktop.
- Mobile.
- Landscape.
- Direct routes.
- Navigation.
- Keyboard.
- Focus.
- Accessible charts and replay controls.
- Missing data.
- Legacy data.
- Offline behavior where supported.
- Static Pages rehearsal.

Additional engines and physical devices only where available.

## Release and Recovery

Rehearse:

- Engine rollback.
- Content lockfile rollback.
- Content pack rollback.
- Schema migration recovery.
- Historical publication rollback.
- Government archive recovery.
- Reward ledger recovery.
- Research pack withdrawal.
- Complete static artifact restoration.
- Cross-repository version recovery.

A rollback must identify the compatible combination of engine, content and research revisions.

Do not restore an outdated canonical state over a newer trusted government state.

Keep complete artifacts internally consistent.

Do not mix files from different builds.

## Final Report

Document:

- Completed functionality.
- Actual tests.
- Verification environments.
- Performance observations.
- Security findings.
- Compatibility.
- Historical integrity.
- Repository identities.
- Release candidate identity.
- Known limitations.
- Outstanding maintainer actions.
- Unavailable verification.
- Release and rollback procedures.
- Recommended future development.

## Acceptance Criteria

- All authorized Revision 6 phases have recorded completion evidence.
- Applicable regressions resolved or explicitly accepted by the maintainer.
- Production safeguards preserved.
- Historical data remains independent of fictional systems.
- Engine remains independent of optional ML infrastructure.
- Content packs remain independently manageable.
- Public contribution workflows remain unprivileged.
- Existing archive compatibility preserved.
- Final release candidate reproducible.
- Cross-repository release procedure documented.
- No unauthorized production deployment.
- No Revision 7 implementation.

Prepare a future development handoff only.

---

# 30. Global Security Requirements

Preserve all existing security controls.

Prefer fail-closed behavior.

Apply:

- Least privilege.
- Explicit authority.
- Bounded processing.
- Typed contracts.
- Schema validation.
- Stable identifiers.
- Deterministic ordering.
- Content integrity checks.
- Dependency pinning.
- Safe filesystem operations.
- Auditable decisions.
- Human approval where required.
- Explicit cross-repository trust boundaries.

Do not treat checksums as authentication.

Do not grant trust based solely on a Git repository, fork, pack manifest or peer declaration.

Never interpret historical source text, contribution text or experiment metadata as privileged instructions.

Do not allow untrusted repository contents to select executable commands.

Technical security reporting remains separate from fictional institutional bug reporting.

Maintain an appropriate responsible security disclosure path.

Exploiting the fictional government is encouraged within authorized simulations.

Compromising the infrastructure is not.

---

# 31. Global Verification Requirements

Each phase must run applicable:

- Release builds.
- Full solution tests.
- MCP process tests.
- Analyzer tests.
- Complete authored validation.
- Schema checks.
- Compatibility tests.
- Deterministic replay.
- Malformed input tests.
- Security boundary tests.
- Resource limit tests.
- Browser regression.
- Accessibility verification.
- Static publication.
- Migration tests.
- Recovery tests.
- Cross-platform checks.
- Performance comparisons.

Additional subsystems may require:

- Python tests.
- Experiment validator tests.
- IPC contract tests.
- Reward ledger invariant tests.
- Content dependency property tests.
- Contributor idempotency tests.
- Model compatibility tests.
- Replay artifact validation.
- Cross-repository integration tests.
- Offline engine and validator checks.

For each applicable repository record the actual verified source identity or local candidate state.

Never fabricate:

- Test counts.
- Test outcomes.
- Coverage.
- Performance.
- Training results.
- Historical evidence.
- Security verification.
- Repository identities.
- Production status.

Preserve actual failures and limitations.

Use isolated synthetic fixtures for destructive or extreme tests.

Do not use production state for destructive testing.

---

# 32. Resource Governance

Define explicit budgets for applicable:

- Pack size.
- Pack count.
- Dependencies.
- File reads.
- Filesystem operations.
- JSON depth.
- Record counts.
- Graph traversal.
- Search indexes.
- Publication size.
- Browser memory.
- Browser storage.
- Experiment duration.
- Episode count.
- Simulation steps.
- Trace size.
- Checkpoint size.
- Concurrent experiments.
- CPU.
- Memory.
- GPU usage.
- IPC messages.
- Contribution processing.
- Reward ledger growth.
- Local cache growth.
- Cross-repository materialization.
- Research artifact retention.

Prefer bounded, configurable local experiments.

Provide cancellation, termination and cleanup behavior where appropriate.

Do not claim unlimited scalability.

Do not remove resource protections merely to complete a workload.

---

# 33. Historical and Editorial Integrity

Historical claims remain independent of:

- Fictional government decisions.
- Reinforcement learning.
- Reward scores.
- Contributor ranks.
- GOV Credits.
- Satirical popularity.
- Federation assertions.
- Government press.
- Model confidence.
- Repository ownership.
- Automated validation outcomes.

Preserve source titles, provenance, uncertainty and stable IDs.

ML-generated historical relationships remain proposals.

No model output may become historical evidence without appropriate editorial review.

Do not generate thousands of unreviewed historical records merely to increase catalog size.

Revision 6 should make large-scale content expansion possible.

It should not automatically undertake that expansion.

Preserve the intention that community contributors may introduce additional countries and historical content rather than requiring the maintainer to personally implement the entire world.

---

# 34. Explicit Prohibitions

Unless separately authorized, do not:

- Commit.
- Push.
- Merge.
- Tag.
- Publish releases.
- Deploy GitHub Pages.
- Dispatch production workflows.
- Create remote repositories.
- Modify hosted repository settings.
- Change branch protection.
- Publish packages.
- Transfer external federation messages.
- Onboard external participants.
- Modify canonical government state.
- Publish research artifacts.
- Automatically approve historical contributions.
- Award production GOV Credits.
- Use real personal information for experiments.
- Introduce paid infrastructure.
- Execute untrusted model artifacts.
- Execute untrusted content scripts.
- Disable existing safeguards.
- Rewrite actual Git history.
- Delete inherited user modifications.
- Destructively migrate existing historical content.
- Hardcode machine-specific absolute paths.
- Create unauthorized cross-repository credentials.
- Bypass filesystem permissions.
- Fabricate verification.
- Implement later revisions prematurely.

Local repository preparation does not constitute remote repository authorization.

Local verification does not constitute release authorization.

Repository access does not constitute production authority.

---

# 35. Revision 6 Completion Criteria

Revision 6 is complete when World.GOV can demonstrate the following coherent ecosystem.

A maintainer can upgrade the engine without unnecessarily rewriting historical content.

The engine can still build, test and operate independently using its reference content.

A reviewed content pack can be independently versioned, validated and selected through a reproducible configuration.

World.GOV.Content can evolve independently of ordinary engine development within supported compatibility boundaries.

A contributor without programming experience can prepare a historical contribution.

A maintainer can review the contribution through an explicit editorial process.

A separately authored satirical interpretation can reference approved history.

An approved contributor can receive auditable fictional GOV Credits.

A researcher can discover a compatible fictional government environment.

A newly introduced compatible ministry becomes discoverable without laboratory-specific hardcoding.

A local experiment can interact with isolated government simulation state.

An institutional exploit can emerge through interacting rules.

The exploit can be reproduced and reviewed.

A machine learning experiment can compare reported success with actual institutional outcomes.

World.GOV.Experiments can execute optional research workloads without introducing laboratory dependencies into the core engine.

A reviewed experiment can be published through static artifacts.

A visitor can explore those results without operating the training infrastructure.

The three repositories can evolve independently without introducing circular dependencies or unnecessary infrastructure requirements.

Throughout the complete experience:

History remains real.

Satire remains fictional.

Research remains reproducible.

Community participation remains voluntary.

The core engine remains independent.

Engineering remains serious.

---

# 36. Initial Execution Instruction

Read AGENTS.md, all relevant previous specifications, the latest verified implementation reports, the persistent implementation trackers and the Revision 5.19 architectural handoff.

Inspect the actual local workspace containing:

```text
World.GOV/
World.GOV.Content/
World.GOV.Experiments/
```

Verify the actual filesystem access, repository status and existing contents of each prepared directory.

Perform mandatory repository discovery.

Persist this master specification as Revision 6.0 using the existing World.GOV documentation conventions.

Create the persistent Revision 6 implementation tracker.

Implement Revision 6.1 only.

Record inherited verification obligations and their actual status.

Establish the proposed multi-repository architecture and ownership boundaries.

Complete all applicable verification requirements.

Document the actual baseline, architecture, constraints, security findings, known limitations and outstanding maintainer actions.

Prepare the architectural and implementation handoff for Revision 6.2.

Do not begin implementing Revision 6.2.

Do not move historical content prematurely.

Do not implement laboratory functionality prematurely.

Do not commit, push, merge, create remote repositories, modify hosted settings, publish, dispatch workflows or deploy without explicit authorization.

Stop when Revision 6.1 is verified and the Revision 6.2 handoff is documented.

---

# Final Constitutional Principles

World.GOV is the fictional administrative interface to humanity's continuously evolving historical repository.

Historical accuracy is mandatory.

Administrative competence remains optional.

Institutional exploits are research opportunities.

Technical vulnerabilities are defects.

All experiments are conducted in controlled environments.

Unfortunately, the same cannot be said about actual governments.

The Supreme Dictator retains no authority over historical truth.

The Supreme Dictator retains constitutionally guaranteed unlimited GOV Credits.

Participation remains voluntarily mandatory.

**Clean Code. Broken Politics.**

**Engineering excellence. Administrative incompetence. Both by design.**