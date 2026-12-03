# ADR-011 · Local fictional federation

**Status** · Accepted for Revision 4.9.

## Authority and identity

A participant is an independently administered synthetic instance. Each instance owns its manifest, government catalog and state, and an explicitly reviewed copy of its peer's manifest for one relationship ID. Country registration, territorial geography and fork observation retain their existing meanings.

Version 1 pins the peer's instance ID, positive repository ID, synthetic repository URL and exact manifest bytes by SHA-256. A local recognition request also binds the reviewed peer to its in-process source object. The receiver obtains origin from that object, checks the envelope's origin claim against it and checks the packet hash against the source's issued messages. The mock trusts its local driver. Repository identifiers and URLs are review data. Synthetic URLs use the reserved `.invalid` domain.

Each instance records its own request and approval against the peer pin. An approved instance can issue one recognition envelope. Receipt of compatible recognition after local approval establishes recognition. A separate local decision opens relations on each side. Either participant can suspend or withdraw. Suspension closes ordinary exchange and allows withdrawal. Withdrawal is terminal within the relationship. Earlier decisions and receipts remain available for the session. A future relationship would require a fresh reviewed relationship ID, new requests and bilateral approvals. Older envelopes remain bound to their original ID.

## Wire and delivery

The manifest and typed envelope have separate version 1 schemas. The mock handles recognition, public fictional statements, disagreements tied to an earlier statement, suspension and withdrawal. A disagreement can be recorded once per statement and can only cite a statement from the opposite direction. Controls have empty payloads. Narrative text is plain display data and stays in the mock receipt.

Each explicit delivery handles one envelope. Two participants, 16 data envelopes and three control envelopes per direction bound a session. The manifest is limited to 2 KiB and envelopes to 4 KiB, with JSON depth 4 and prose at most 512 characters. Validation rejects duplicate and unexpected properties, non-UTC dates, invalid provenance, unreviewed sources, unknown types, and incompatible versions. The sender and receiver share a fixture UTC clock. New envelopes are valid from creation up to, but excluding, expiry, with a maximum validity of 24 hours. Delivery has a five-second cooperative budget, checked before any receipt or government state is committed. A review has one local operation and no continuation route. No worker, timer, network client or automatic response is registered.

Accepted receipts are retained by reviewed origin and message ID for the entire in-memory session. Exact byte replay returns the prior receipt and performs zero operations, including after expiry or withdrawal. Changed bytes reusing an accepted ID fail closed. Rejected attempts return a diagnostic and allocate no retained record. Control capacity is reserved independently of data capacity. A participant records local suspension or withdrawal when it creates the corresponding control. The peer applies it when it receives the control. Earlier packets delivered before the peer receives the control follow the peer's current consent and expiry rules.

## Government and publication

Only an accepted statement or disagreement starts a private local review. A fixed type-to-route mapping uses `GovernmentEngine`, `OperationRegistry`, and the usual case, event, correlation and decision records. The engine receives a generated case ID and reviewed canned text. The sender's text, names and identifiers supply no route, operation, instruction or publication permission. Recognition and withdrawal use protocol records because they change consent, which government operations cannot grant.

The mock owns its fresh, detached government state throughout the session. It has no archive migration, restart recovery, scheduler entry, public dataset or production command. `StaticSiteExporter` remains the publication boundary. A future persistent protocol must settle durable identity, receipt retention, atomic state and consent recovery, old readers and rollback before any network transport or public projection can be considered.
