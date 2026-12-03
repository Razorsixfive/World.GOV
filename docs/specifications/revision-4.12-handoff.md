# Revision 4.12 Integration and Release Readiness handoff

**Scope at the start of Phase 8.** See the [Revision 4.12 report](revision-4.12-implementation.md) for current evidence. [Revision 4.11 report](revision-4.11-implementation.md) · [Implementation tracker](implementation-tracker.md) · [AGENTS.md](../../AGENTS.md) · [Master phase scope](revision-4.0.md#phase-8--integration-and-release-readiness) · [Continuation phase scope](revision-4.3.md#phase-8--integration-and-release-readiness)

## Exact continuation point

Record the source commit and worktree hashes, then run Release restore, build, tests and complete authored validation from an isolated source copy. Re-observe the public `government-state` ref before selecting the current and previous pins. Run the fixed-time publication comparison and review the resulting Pages artifact under `/World.GOV/` with the bilingual browser harness. Use the Revision 4.11 archive and route measurements as the starting reference. This establishes the candidate that the integration and release review will assess.

## Architecture and implementation order

| Area | Work for Phase 8 |
|---|---|
| Static portal and localization | Review the existing Blazor routes and publication cache together. Verify the visitor path from overview to country, historical state, registry and evidence. Verify the separate path through the fictional government, and the English Developer output in both public locales. Reuse the current versioned datasets, direct URLs, base path and fallback shell. Check responsive layout, keyboard access, focus, motion, filter announcements, paging and recovery, including physical mobile and another browser engine where available. |
| Release integration | Review the final asset inventory and the Release, Pages and dormant government rehearsal scripts. Confirm how the same pinned state flows through archive restore and `GovernmentPublicationVerifier`. Document rollback for a failed publication and an archive checkpoint. Keep the analyzer package, local stdio MCP and in-memory federation optional and outside the public app. |
| Security and operational review | Inspect workflow conditions, repository permissions, kill switches, pinning and credentials boundaries. Recheck synthetic rejection, canonical archive limits, UTC schedules, publication approvals and receipt continuity. Review MCP resource and path limits, isolated draft staging, and federation consent and replay invariants through the existing tests. |
| Documentation and community | Reconcile README, CHANGELOG, contribution and translation guides, ADRs, historical and constitutional guides, MCP and federation documentation, government release and operations guides, dependency maintenance, and the roadmap. Check contributor onboarding with the Denmark.NET and Germany examples and a disposable MCP fixture. Distinguish the deployed system, locally verified features and future proposals. Document gaps with owners or concrete next verification steps. |
| Toolchain | Verify the existing supported .NET 10 line and the opt-in analyzer package for the candidate. Keep the .NET 11 and DevServer 11 coordination in dependency maintenance. Any migration needs its own build, workload, Pages and analyzer compatibility evidence. |

## Acceptance and release boundary

- Record one reproducible release candidate and the exact local verification commands. Include results for both platforms where available, authored validation, package isolation, bilingual responsive navigation, accessibility, pinned archives and rollback.
- Review the Phase 7 residual costs. Large search and timeline routes still load complete per-route indexes. MCP review performs a complete byte-level base check. Archive planning uses the largest partition and the independent index budget. A format or limit change requires a separate compatibility decision.
- Record security and supply-chain findings, documentation and contributor readiness, outstanding limitations, and the maintainer decisions needed to release. Check the release scripts in isolation.
- Commit, push, merge, tagging, deploying Pages, writing canonical state, dispatching live workflows, publishing packages or connecting external federation participants require explicit maintainer authorization. Phase 9 controlled authored expansion has its own scope.
