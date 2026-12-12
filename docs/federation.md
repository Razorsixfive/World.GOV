# Local fictional federation

## Revision 5.15 multiverse

Run from the authored repository after a Release build.

```powershell
dotnet run --project src/World.GOV.Cli -c Release --no-build -- federation multiverse --seed 4202
dotnet test tests/World.GOV.Tests -c Release --no-build --filter FullyQualifiedName~Federation
```

Three synthetic offices administer their own calendars, mandates, permissions and trade ceilings. Follow the output in order.

1. **history** previews unchanged source metadata from SRC-DE-001. The record remains a proposal requiring human review. The title, review status, source revision and uncertainty travel separately from fictional government cases.
2. **partial** shows the minutes office waiting for two more endorsements, including its own. **agreed** shows all three offices accepting the calendar union and two agreeing to exchange eight fictional units of blank forms.
3. **disconnected** shows the scheduling office leaving while the others still consider the union active. **final** shows the two delivered notices. The union is inactive everywhere. Paper trade continues between the other offices.
4. Compare the three final hashes across repeat runs. Each office keeps its own grants, approvals, receipts and private audit. Follow a review decision ID into its local relationship audit. The released report count should be zero.

To try different fictional policies in local code, follow [FederationDemo.Multiverse](../src/World.GOV.Tooling/FederationDemo.cs) and the [regression examples](../tests/World.GOV.Tests/FederationUniverseTests.cs). Use reviewed synthetic manifests, supply each office's own catalog, constitutional checkpoint, bill and policy, then explicitly wire the selected peers. For each pair request, approve and exchange recognition before establishing relations. Grant only the intended kinds. Approve identical terms with parties in ordinal ID order. Deliver the original bytes directly to each other party. A failed or partial agreement has no authority over a peer. Revoke a permission or close a relationship locally even if the peer is unreachable.

Historical exchange supports proposals for adding or correcting source and relationship records. Preserve the full record, authorship, uncertainty and provenance. Run a local preview, inspect the changes and findings, then follow [human review](editorial-policy.md) independently. There is no import command. [Design, security limits and rollback](architecture/ADR-027-federation-universes.md) · [Verification](specifications/revision-5.15-implementation.md)

## Original bilateral protocol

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
