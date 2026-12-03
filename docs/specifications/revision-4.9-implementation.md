# Revision 4.9 implementation report

**Increment** · Phase 5, International Federation, on 3 December 2026. [Master specification §11](revision-4.0.md#11-international-government-federation) · [Continuation specification §12](revision-4.3.md#12-international-government-federation) · [Original scope](revision-4.9-handoff.md)

**Source baseline** · `0179c556acd1afd1c77f296e7867036882f12311` on `main`, plus the locally verified Revision 4.8 work already present in the working tree. [Revision 4.8 report](revision-4.8-implementation.md)

**Status** · Implemented and locally verified on Windows and Debian.

## Implementation

- The local CLI command `federation demo --seed 4202` constructs two synthetic instances with independent inventories, government state and reviewed peer pins. Each instance records its request, local approval, accepted peer recognition and decision to establish relations. Suspension stops ordinary exchange. Withdrawal closes the relationship and retains accepted receipts and consent history. [Federation guide](../federation.md)
- The separate version 1 manifest and envelope schemas bind the participant, repository identity, relationship, protocol, timestamps and public fictional provenance. The mock verifies original issuance against the pinned source object. It accepts a typed statement, one disagreement per referenced statement and explicit control messages. Exact replay returns the original receipt and zero operations, even after expiry or withdrawal. A changed envelope reusing an accepted ID fails closed. [Federation ADR](../architecture/ADR-011-local-federation.md)
- The government engine executes one private review per accepted data envelope using its existing case correlation, audit, report and operation limits. Statements use `justification.issue` and disagreements use `committee.establish`. The two local protocol outcomes `DiplomaticProtocolMismatch` and `MutualRecognitionPending` use the specification's diplomatic vocabulary. The government catalog retains its existing set of administrative pattern IDs. Inbound prose stays in protocol receipts. The reviewed operation receives canned text.
- The release adds two private protocol schemas and uses the existing JSON schema package. The .NET 10.0.404 SDK, WebAssembly and DevServer 10.0.15, MCP discovery and draft staging, historical projection, territorial map and locale catalogs use the Revision 4.8 baseline. The DevServer change proposed in PR #23 still depends on the separately planned coordinated .NET 11 migration. [Dependency maintenance](../dependency-maintenance.md)

## Demonstration and resource bounds

| Step | Result | Government operations |
|---|---|---:|
| Recognition sent before the peer's approval | Pending, no receipt | 0 |
| Same envelope retried after approval, then reciprocal recognition | One accepted recognition per receiving instance | 0 |
| Public fictional statement | Accepted, one private review | 1 |
| Exact replay | Original receipt | 0 |
| Disagreement citing the statement | Accepted, one private committee review | 1 |
| Withdrawal | Both instances closed, histories retained | 0 |
| Delayed new statement | Closed | 0 |
| Original statement replayed after expiry and withdrawal | Original receipt | 0 |

Each direction has capacity for 16 data messages and three controls. Manifests and envelopes cap at 2 and 4 KiB respectively, JSON depth at 4, prose at 512 characters and envelope validity at 24 hours. The five-second delivery budget is cooperative. Each accepted data message can run one synchronous review with an empty continuation queue. Saturation tests fill the data allocation and demonstrate that suspension and withdrawal still fit.

Four seed 4202 runs against a directory containing only the two schemas produced byte-identical JSON after trimming the terminal newline. Process wall times on Windows x64 with SDK 10.0.404 were 585–862 ms, including process startup and JSON output, while other verification was running. The demonstration exercises two local inventories and bounded exchange. Throughput and larger federation profiles belong to Phase 7. The mock adds no hosted component, network request, paid service or credential requirement.

## Verification

| Check | Result |
|---|---|
| Release and authored data | Restore and build passed with zero warnings and errors on Windows x64 and Debian 13.2 x64 with SDK 10.0.404. All 219 tests passed on each platform. Complete authored validation passed for 2 countries, 21 incidents and 46 sources. |
| Federation regression cases | The 31 new cases exercise bilateral consent, source and manifest conflicts, versions, unsafe locations, invalid payloads, expiry, replay, conflicting duplicates, disagreement cycles, suspension, withdrawal, cancellation and concurrent delivery. The full seed 4202 JSON matched between Windows and Debian after trimming the terminal newline. |
| Malformed input regression | Invalid UTF-8 and unpaired JSON surrogates initially threw during lazy string decoding. The wire reader now checks decoding within the bounded input and reports `Malformed` before any operation or receipt is recorded. Both cases passed in the full suites. |
| Development server and Pages | Windows and Debian served the shell, boot assets, direct country and registry routes and both registry datasets. Both platforms built and verified the canonical Pages projection under `/World.GOV/` with matching 404 shells. The Windows institutional demonstration passed the same projection check. Both used the installed WebAssembly tooling. |
| Dormant release rehearsal | Windows verified initialization, repeat initialization, backup, restore and complete projection in an isolated source copy. |
| Browser | Headless Edge 158.0.4370.45 with Node.js 22.18.0 checked 45 route samples at 14 sizes in each of English and Danish. Interaction checks included keyboard and accessibility-tree behavior, locale switching, registry and chronological navigation, text reflow, touch emulation and older Revision 4.4 and pre-sidecar data. The canonical landing route requested three datasets. |
| Safeguards | Workflow lint and the whitespace check passed. The protected workflow, country, government configuration, scheduler, and state and archive files match the source baseline. Local Git references stayed intact. |

## Production compatibility

The read-only public ref query on 3 December 2026 observed `cbc615fef837969012c798f4f61dde2b173bc6dd` at revision 20. The previous checkpoint is `8506cb128890d617297cae25170b7770b11e5f1f` at revision 19. Each archive contains 38 cases and public references, 85 reports and decisions, four pending events and four publication receipts.

Both archive copies matched the pinned Git object paths using Git's text normalization. Windows and Debian verified and restored both archives in isolation and preserved the raw hashes of all 29 files in each copy. Both fixed-time exports, using 2 December 2026 at 12:00 UTC, matched all 250 files from Revision 4.8 byte for byte on each platform. Government state and archive contracts, scheduler UTC keys, permission and activation gates, publication limits, historical identities and public dataset paths remain on the verified Revision 4.8 baseline. Workflow lint and the existing runtime regression tests cover those paths.

## Limits and continuation

The in-process driver is the source attestation boundary. Consent and receipts last for the mock session. A new relationship requires a fresh relationship ID and new bilateral consent. Repeating the deterministic fixture reconstructs the same synthetic IDs in fresh instances. A peer applies a timely control when it receives it. An unaccepted packet can be retried during its original validity window. Remote authentication and transport, durable federation archives and public federation projections are deferred. They require a separate reviewed design for authority, retention, recovery and release.

The [implementation tracker](implementation-tracker.md), [federation guide](../federation.md), [operating guide](../government-operations.md) and [ADR](../architecture/ADR-011-local-federation.md) record the local entry point and its limits. External onboarding, live workflow dispatch, production state writes and publication require explicit maintainer authorization.

Revision 4.10 is prepared at the architectural handoff. Its first step is the analyzer isolation and diagnostic ID ADR, followed by one opted-in positive and one negative compiler fixture. [Exact continuation point](revision-4.10-handoff.md#exact-continuation-point)

**Suggested commit** · `feat(federation): verify bounded local diplomatic exchange`
