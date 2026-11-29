# ADR-005: Data-first global fictional government

Status: Accepted for implementation. Date: 2026-11-29.

The global fictional administration is separate from historical sovereignty and country modules. Core owns additive v1 government contracts; Tooling discovers validated JSON agencies and uses an explicit compile-time operation registry. Configuration cannot name assemblies, commands, scripts or arbitrary URLs. No project per ministry and no dependency on Denmark.NET are introduced.

Government policy references use `country:standard`, for example `DK:GOV-003`. This is an explicit fictional adoption of a country's reporting pattern, not promotion of every Danish policy into universal law. The common budget arithmetic moves into Core while Denmark.NET retains its public service and report type as a compatibility adapter. No historical records change.

Authored government configuration, internal durable state and allowlisted public projections are distinct. Local state uses an exclusive lock, revision comparison and atomic same-directory replacement. Schema version 1 is the initial format; unknown versions fail closed and require an explicit future migration. Dry runs operate on detached state and never save it. An optional dedicated state branch stores the same JSON through Contents API SHA comparison; caches and expiring artifacts are not durable state. Remote state has a 900 KB fail-closed size limit pending partitioned archival support.

The existing StaticSiteExporter publishes additive government datasets. Older historical consumers ignore the new dataset; old publications without government data remain readable. Indexes omit full timelines; case details load individually. Simulation provenance and fictional classification never authorize public release. Technical build results remain unchanged by government policies.

Real automation is disabled by default. Live publication is a separate boundary from simulation. Repository owners retain normal maintainer control; fictional authority cannot grant GitHub permissions. Future independently authenticated publishers must reuse canonical case/report identifiers and reconcile outbox markers before retrying a write.

The initial publisher uses the configured workflow bot identity, reconciles case markers before writing and acknowledges only the bounded report batch included in the issue. It never closes issues or executes issue/PR text. Public fork collection is a read-only allowlisted projection. The scheduled orchestration explicitly calls the shared Pages workflow after canonical state persistence; bot-generated commits are not treated as a workflow trigger. See the operating guide for permissions and the implementation checklist for remaining archive and federation features.
