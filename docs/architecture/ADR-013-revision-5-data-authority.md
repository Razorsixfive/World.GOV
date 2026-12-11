# ADR-013 · Data authority and delivery in Revision 5

**Status** · Accepted for the Revision 5.1 architecture baseline, 11 December 2026.

## Context

World.GOV already delivers sourced history, fictional government and optional contributor tooling from one repository. Revision 5 adds relationships, historical compilation, researched drafts and interactive simulations. Similar terms such as government, actor, succession and fork occur in several of these areas. Each term needs a contract that identifies who or what can make a claim, change a record or publish a result. [Revision 5 master specification](../specifications/revision-5.0.md) · [Baseline and inventory](../specifications/revision-5.1-implementation.md)

## Decision

Retain the existing projects and static hosting. Core owns shared records and pure projections. Tooling owns schema admission, catalog indexing, local execution and export. The CLI and MCP are adapters. Blazor WebAssembly reads published projections and may run separately authorized disposable simulations. Keep existing application entry points, schemas and archive readers available as each phase adds opt-in contracts.

```mermaid
flowchart LR
    Evidence["Reviewed country records and source registries"] --> Catalog["ContentCatalog and ContentValidator"]
    Catalog --> History["Historical projections and navigation"]
    Catalog --> ReadMCP["Local CLI and bounded MCP discovery"]
    Research["Research and MCP drafts"] --> Staging["Isolated staging and dry-run preview"]
    Staging --> Review["Contributor and maintainer evidence review"]
    Review --> Evidence
    Catalog -->|"Explicit, read-only references"| Scenarios["Fictional scenarios"]
    Scenarios --> Engine["GovernmentEngine and GovernmentScheduler"]
    Engine --> State["Private fictional state and archive"]
    State --> Gate["Allowlisted GovernmentProjection and verification"]
    History --> Export["StaticSiteExporter"]
    Gate --> Export
    Export --> Browser["Static Blazor WebAssembly portal"]
    History -->|"Reviewed read-only scenario inputs"| Sandbox["Disposable local and counterfactual sessions"]
```

| Record boundary | Authority and permitted flow |
| --- | --- |
| Reviewed history | Authored country data, registered sources and maintainer review. A claim retains stable identity, scope, date precision, evidence status, attribution and provenance. Structural validation verifies shape and references. Editorial review verifies source support and competing accounts. |
| Historical projections | A reproducible read model over a particular accepted catalog and query. Missing, possible and disputed coverage stay visible. A relationship path shows the recorded steps. Causality requires a separate explicit, sourced claim. |
| Satirical presentation | Explicitly fictional incident fields, GOV domain diagnostics and virtual timeline metaphors. Preserve the existing `SIM-` identity and actual Git commands. Keep historical evidence and fictional prose distinct in projections, search, UI and machine output. |
| Fictional government | Reviewed configurations and scenarios enter the existing execution and authority checks. Private state and receipts change only through authorized operations. The browser receives the verified public projection. Preserve UTC keys, deterministic state transitions, archive restore and publication deduplication. |
| Local and counterfactual simulations | Future sessions use explicit fictional inputs and isolated lifetimes. If initialized from historical coverage, retain the input snapshot and label assumptions, unknowns and generated outcomes. Session IDs and generated reports stay in their simulation namespace. |
| Research and draft staging | External text, automated research and staged edits are untrusted proposals. Only the normal contribution and maintainer review path can turn a proposal into authored evidence. MCP clients retain their local workspace and resource budgets. |
| Federation | Consent and authenticated fictional identity govern delivery. A received historical contribution can enter evidence review as a proposal. A peer message grants no control over local government state or the reviewed catalog. |

### Compatibility and execution

- Keep country, incident and source IDs, published case references, public URLs and previously valid authored files readable. Use optional versioned sidecars and route datasets when adding data. New codecs and publication manifests need explicit version handling, round-trip checks and older-publication fallback.
- Keep date handling in `HistoricalDate` and `HistoricalTime`. Preserve authored calendars, exclusive period ends and uncertain bounds. Document canonical order, deterministic IDs, selected input versions and output checksums for new derived artifacts. Use fixed timestamps and independent archives when comparing bytes.
- Keep the graph a bounded historical read model over `ContentCatalog`. Stable typed references disambiguate entities. Preserve legacy incident-link labels and direction while marking their lack of relationship-level evidence. Explicit authored edges carry their own evidence and review provenance. Cycles are allowed and detection applies to the explored subgraph.
- Keep browser data tied to the manifest publication identity and load it on the consuming route. Use versioned, bounded partitions, safe path construction, request cancellation, retry and accessible text. Define an explicit difference between an unavailable dataset, a missing record, a filter excluding results, a resource cutoff and unknown historical coverage.
- Use a separate dependency-maintenance change for servicing updates. A new dependency, service, authority boundary or persisted format needs evidence of the requirement and a scoped decision before integration.

### Resource and release ownership

Revision 4's validated ceilings continue to govern the archive, scheduler, external requests, MCP and federation. New traversal, search and simulation work needs budgets at the input, work and output boundaries. Test dense and cyclic graphs, deep pages, malformed inputs and cancellation independently. Record saturation and truncation explicitly. Measurements distinguish authored coverage, generated workload and historical claim counts. [Baseline measurements](../specifications/revision-5.1-implementation.md#performance-and-capacity) · [Government limits](../government-operations.md#actual-execution-and-publication-bounds) · [MCP limits](ADR-008-local-read-only-mcp.md#trust-and-budgets)

Use reviewed source and a pinned snapshot for local publication comparisons. CI uses read-only permissions. Existing live controls retain feature flags, repository and branch gates, job-scoped write grants, approvals, and verified publication projection. Canonical mutation, workflow dispatch, external messaging, package publication and deployment require maintainer authorization. [Release and recovery](../government-release.md)
