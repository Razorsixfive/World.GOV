# World.GOV Revision 5 implementation tracker

**Current state, 12 December 2026** · Revision 5.4 is implemented and verified locally. The bilingual Historical Museum uses the existing compiler, relationship and registry contracts. The proposed German relationships await maintainer review. Revision 5.5 has a documented handoff and remains planned. [Master specification](revision-5.0.md) · [Revision 4 tracker](implementation-tracker.md) · [5.4 implementation and evidence](revision-5.4-implementation.md) · [5.5 handoff](revision-5.5-handoff.md)

## Phase order and boundaries

Follow the numbered phase order and close each phase with its own acceptance evidence and handoff. The dependency column names the principal upstream capabilities each phase consumes. Inherited Revision 4 capabilities are available from the baseline identified in the 5.1 report. [Data authority ADR](../architecture/ADR-013-revision-5-data-authority.md)

| Revision | Phase | Principal dependencies and scope | Status |
| --- | --- | --- | --- |
| 5.1 | Architecture Discovery and Foundation | Verified Revision 4 baseline. Inventory, contract boundaries, measurements, tracker and the next handoff. | Verified locally on Windows. Release build, 237 tests, complete catalog validation, bilingual Pages rehearsal, seed 4202 baselines and both prior archive projections passed. [Acceptance evidence](revision-5.1-implementation.md#acceptance-review) |
| 5.2 | Historical Knowledge Graph and Dependency Engine | 5.1. Extend typed links with sourced relationships, bounded graph navigation and route-local publication. | Verified locally on Windows. Release build, 245 tests, full authored validation, bilingual Pages and dev-server checks, seed 4202 desktop and constrained-mobile scale, deterministic exports and revisions 25 and 26 archive checks passed. [Acceptance evidence](revision-5.2-implementation.md#acceptance-evidence) |
| 5.3 | Historical Compiler and Virtual Git | 5.2 and existing historical projection and virtual history. Versioned CLI and browser snapshots, provenance-preserving comparison, dated dependencies and evidence-aware virtual operations. | Verified locally on Windows. Release build with zero warnings, 251 tests, full authored validation, bilingual Pages with 46 route samples per locale, serviced dev-server smoke test, 10,000-incident deterministic scale and revision 25 and 26 archive checks passed. [Acceptance evidence](revision-5.3-implementation.md#acceptance-evidence) |
| 5.4 | Interactive Historical Museum | 5.2–5.3 and the Territorial Registry. Visitor exhibits, dated timelines, accessible institutional diagrams and geography lists, historical-first incident views and comparisons. | Verified locally on Windows. Release build with zero warnings, 251 tests, full authored validation, 51 Pages route samples per locale at 14 sizes, desktop and constrained-mobile scale at 10,000 incidents, and copied revisions 25 and 26 archive checks passed. [Acceptance evidence](revision-5.4-implementation.md#acceptance-evidence) · [Intake scope](revision-5.4-handoff.md) |
| 5.5 | Historical Postmortems and Root Cause Analysis | 5.2–5.3. Authored, attributed analyses of systems, factors, consequences and disputed interpretations. | Planned. [Architectural and implementation handoff](revision-5.5-handoff.md) |
| 5.6 | Government Bug Tracker and Institutional Vulnerability Database | 5.5 and existing government cases, reports, diagnostics and patterns. Fictional registries with separate historical context references. | Planned |
| 5.7 | Civilizational Library and Humanity's Greatest Pull Requests | 5.2, 5.4 and 5.5. Reviewed historical achievements and constructive patterns with evidence and tradeoffs. | Planned |
| 5.8 | Historical Intelligence Agency and MCP Expansion | 5.2–5.5, 5.7 and the existing stdio and draft workflow. Read APIs and bounded research proposal review. | Planned |
| 5.9 | Legislative Runtime and Judicial System | 5.1 authority rules and the existing constitutional runtime, legislative operation and engine audit. Fictional legislative transitions, jurisdiction, review and decisions. | Planned |
| 5.10 | Government Economy and Procurement | 5.9 and existing case budgets, financial metrics and procurement operation. Fictional accounting, procurement lifecycle and replay. | Planned |
| 5.11 | Interactive Citizen Portal | 5.9–5.10 and existing public cases and WebAssembly. Disposable browser-local service journeys with an audit trail. | Planned |
| 5.12 | Constitutional Sandbox and Alternative History | 5.2–5.3, 5.9 and 5.11 isolation. Authored fictional experiments and read-only historical initialization with explicit assumptions. | Planned |
| 5.13 | Government Observability and Distributed Tracing | 5.9–5.12 and existing audit decisions, receipts and metrics. Correlation, bounded trace and public-safe operational summaries. | Planned |
| 5.14 | Government Newspaper and Living Universe | 5.9–5.10, 5.13 and verified government publication. Deterministic public summaries, gazette and status from admitted records. | Planned |
| 5.15 | International Federation and World.GOV Multiverse | 5.8, 5.9, 5.13 and the local federation consent protocol. Peer isolation, provenance and explicit authorization for exchange. | Planned |
| 5.16 | Public API, SDK and Developer Ecosystem | Verified 5.2–5.15 records and runtimes selected for public consumption. Versioned static contracts, extension tooling and examples. | Planned |
| 5.17 | Engineering Portal and Technical Showcase | 5.13 and 5.16, plus evidence from the completed phase reports. Publish supported engineering evidence and interactive architecture documentation. | Planned |
| 5.18 | Integration, Security, Scalability and Final Release | 5.1–5.17. Integration and regression checks, security and scale review, pinned archive rehearsal and maintainer release handoff. | Planned |

## Operating notes

- Track historical, satirical, fictional, counterfactual and research records under their separate authority boundaries. Keep the site static-first and retain existing release and state protections. [ADR-013](../architecture/ADR-013-revision-5-data-authority.md)
- A phase report records the source baseline, change scope, tests, performance, compatibility, security findings, uncertainty and next handoff. Cite the report when updating status.
- Resume only the phase the maintainer authorizes. Existing partial work, a passing smoke check and a local release rehearsal carry their own evidence status.
