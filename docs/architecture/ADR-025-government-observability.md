# ADR 025. Read-only government observability

Accepted locally for Revision 5.13 on 12 December 2026. [Authority](ADR-013-revision-5-data-authority.md) · [Metric definitions](../government-observability.md)

## Decision

Reuse GovernmentProjection and the publication verifier. Agency summaries cover admitted activity across the snapshot. The recent activity feed stops at 100 decisions and cannot support complete counts. The legacy closure measure counts operations. Use page-local case statuses for current counts and the approved PublicCase timeline for causal navigation. This avoids a new release surface and an all-case download. Private queue depth, internal rejections without decisions, external publication bookkeeping and visitor actions remain unavailable. Citizen, court, economic and counterfactual sessions supply no missing stages.

GovernmentEngine delegates its existing stable ID calculation to Core. An event and its decision share an ID. The correlation is the canonical case ID. Causation identifies an event. Report identity uses the same SHA-256 prefix of the event ID, newline and report suffix as before. Require same-case approval, issuer and time for linked reports. A finding requires its issuing report. Report citations must point to a different visible report at or before issue time. Other institutional links remain escaped text. Resolve only visible causes, never expose missing targets through navigation. Increasing depth on every resolved edge precludes cycles. Keep disconnected events inspectable.

## Delivery and limits

- PublicationPage owns cancellation and reload on version changes. PortalDataService reuses streamed bounded reads, versioned URLs and the shared 32-entry completed request cache. No background aggregation, user storage, telemetry endpoint or server. Concurrent tabs remain independent. Normal shell manifest and locale requests are separate.
- A cold dashboard requests four files sequentially. Government manifest 64 KiB, agencies 512 KiB and 128 entries, case index 2 MiB and 10,000 pages, one numbered partition 512 KiB and 100 cases. A cold trace requests the manifest and one canonical case up to 1 MiB. No recursive fetch. Byte limits apply to declared and streamed sizes. Never follow arbitrary dataset paths.
- At most 256 decisions, 256 reports, 256 funding entries and 256 committees. One parent, 32 children, depth 64, at most 255 resolved causal edges and 16 institutional links per finding. Two indexed passes plus bounded link checks, no recursive traversal. Only one event detail renders at a time. Limits affect these views only.
- Require v1 manifests with matching generation instants and a matching v1 registry count. Absent government publication displays the existing empty state. A failed transfer can be retried. A damaged snapshot may need a corrected publication and reload. The same-origin static host and verified export remain trusted. Individual v1 case files carry no independent publication signature. An older valid snapshot is labelled by its time and a warning appears after seven days without a confirmed run.
- No new persistence, archive bucket, schema, package or release process. Existing URLs, consent gates, scheduler and receipt formats remain in force. Reverting the views requires no state migration. See [verification](../specifications/revision-5.13-implementation.md).
