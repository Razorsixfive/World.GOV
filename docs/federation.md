# Local fictional federation

Revision 4.9 demonstrates two independently administered synthetic World.GOV instances. Each instance has its own identity, reviewed peer manifest, consent decisions and government review state. [Architecture and authority](architecture/ADR-011-local-federation.md)

From the repository root, run the deterministic seed 4202 exchange.

```powershell
dotnet run --project src/World.GOV.Cli -c Release --no-build -- federation demo --seed 4202
```

The JSON output includes both synthetic manifests, delivery results, local consent decisions and government audit records. The first recognition attempt returns `MutualRecognitionPending`. The accepting instance explicitly approves the pinned peer before the same envelope can be accepted. Both participants receive recognition and independently establish relations. One statement and one disagreement each produce one private local operation. Every exact replay returns its original receipt and reports zero operations.

The disagreement cites the earlier statement. Suspension stops ordinary exchange. Withdrawal closes the relationship and retains accepted receipts, including the earlier statement and disagreement. A delayed new statement returns `Closed`. For an envelope accepted earlier, replay still returns the retained receipt after expiry or withdrawal. An unaccepted envelope can be retried only during its original validity window. Issue a new data envelope with a new ID where consent and capacity allow. If an initial recognition expires before acceptance, rehearse a fresh relationship with new approvals. A withdrawal takes effect locally on issuance and at the peer on receipt.

Each direction accepts up to 16 data messages plus its recognition, suspension and withdrawal controls. Manifests use at most 2 KiB. Messages use at most 4 KiB, JSON depth 4, UTC timestamps, and up to 512 characters of plain fictional prose. The reserved repository addresses are identity labels for the mock. The demo reads the checked-in schemas and uses in-memory government state. There is no setup step for credentials or external participants. [Manifest schema](../schemas/federation-manifest-v1.schema.json) · [Envelope schema](../schemas/federation-envelope-v1.schema.json)

Run the focused checks after a Release build.

```powershell
dotnet test World.GOV.sln -c Release --no-build --filter FullyQualifiedName~FederationTests
```

External participant onboarding, remote delivery, live government workflow dispatch, production state writes and publication require separate maintainer authorization. [Verification report](specifications/revision-4.9-implementation.md)
