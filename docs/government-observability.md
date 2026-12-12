# Government Operations Center

Open **Government → Operations Center** at `government/operations`. Select a case to open its trace. The same link appears on each case file. Everything in the dashboard describes the fictional administration. The publication timestamp and revision identify the data you are reading. The site makes no availability or latency claim.

## Reading the numbers

The top section covers the whole approved snapshot, including retained archival records. Cases and reports come from the government manifest. Each decision counts once under its recipient. An agency's case count includes assignment or participation, so adding those counts can count a case more than once. Reports count by issuing agency. Allocations sum recorded funding by allocating agency in fictional units. Workload bars scale to the busiest recipient.

The lower section uses one registry page of up to 100 distinct cases, newest creation first. Its bars use the page count as denominator. Processed means at least one visible event type. Closed and Administratively Resolved use exact current statuses. The separate problem flag determines solved and unsolved counts. These categories overlap. A reopened file retains its earlier closure in the trace.

**Administrative Debt Index v1** adds one point per unsolved problem and one per deadline extension in the window. Three cases, two unsolved, with zero, one and two extensions respectively give five points. A solved case retains its accumulated extensions. An empty page has zero points. Missing deadline coverage makes the score unavailable. Equal weights are a design choice. The score grows with window size, ignores severity and elapsed time, and can change as new cases shift page boundaries. It cannot rank real governments or establish a trend across different populations.

## Following one case

The selector follows the published audit order. Use the stage buttons to reach the first matching event. Cause and child buttons follow explicit dependencies, including when display order differs. Keyboard users can activate buttons with Enter and continue from the focused event heading. Reading the loaded trace works offline. Opening a different file or report may require the static host.

- Citizen intake uses the application filing operation. Routing shows sender and recipient. The first routing shortcut selects the first transfer between distinct identities, including executive dispatch.
- Funding and committee entries use the source event recorded on the allocation or committee. Committee creation offers evidence of referral to a committee, without implying a subsequent meeting.
- Legislative review uses the law operations. Judicial coverage requires an explicit constitutional Judge grant request. The current local court and constitutional previews stay private. A DOJ recipient alone establishes no hearing.
- Each decision shows its previous and resulting status. Repeated means another occurrence of the operation name earlier in display order. A referral counts only `responsibility.refer`. Rejections identify funding refusal or explicit authority denial. Previously deferred means the executed message carried the later scheduling flag. Pending work and other reasons for delay are unknown.
- Publication links an approved report to its issuing event. This establishes inclusion in the static snapshot. External issue receipts remain case-level references on the case page. Finding links describe recorded institutional relations separately from causal edges.

Dates on events use simulated UTC. A missing stage or parent can reflect disclosure limits. No action, cause or duration is inferred from silence. An invalid or oversized trace is unavailable. The regular case registry remains independently accessible.

[Architecture and limits](architecture/ADR-025-government-observability.md) · [Government operations](government-operations.md)
