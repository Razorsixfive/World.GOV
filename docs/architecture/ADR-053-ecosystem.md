# ADR 053 · Composing independent static selections

> Supersession for 6.23 — [ADR 055](ADR-055-ecosystem-release.md) replaces the temporary shell catalogs and adds a separately signed release path. The historical decisions and private preview restrictions below remain the baseline.

16 December 2026 · Revision 6.21 · Local verification only

```mermaid
flowchart LR
  Studio[Studio or MCP] --> Inspect[Trusted inspection]
  Inspect --> Editors[Human review by owner]
  Editors --> DE[Versioned editorial candidate]
  DE --> Lock[ContentProfiles and lock]
  Reference[Bundled catalog] --> Catalog[ContentCatalog and validator]
  Lock --> Catalog
  Catalog --> Export[StaticSiteExporter]
  Research[Private experiment and replay] --> Review[Separate research review]
  Review --> Pack[Bounded research JSON]
  Pack --> Preview[Preview only]
  Catalog --> Preview
  Preview --> Export
  Export --> Site[Fresh local static tree]
  Simulation[Isolated fictional simulation] --> Proof[Screened replay and inclusion]
  Proof --> Register[Fictional register]
  Proof --> Ledger[Signed test ledger]
  Ledger --> Board[Separate consent and disclosure review]
```

World.GOV owns the loader, contracts, .NET transitions, CLI, SDK, MCP, validation and site. Content owns proposed DE bytes. Experiments owns optional policies, definitions and private replay records. Neither sibling can nominate a command, change a production selection or authenticate its own review. The board and register are independent projections. They do not consume private journals in the browser.

## Composition

The [rehearsal](../development.md#ecosystem-rehearsal) uses the same positional selection parser for submission and preview. Absent selection means reference. A supplied selection must resolve exactly through ContentProfiles.Load. The named preview is a direct child of .artifacts, with the same staging and rename as profile exports. The exporter validates the complete resolved catalog and opens only the separately pinned compact research input. No supplied state or build status. The Studio index and Engineering summary use the resulting publication ID. This repairs a missing Studio index in standalone previews. Research selection changes the publication ID even for identical history. Inspect a draft against its own publication and selection.

The original study remains a reference run with its own training inputs. Pairing displays recorded evidence alongside a portal catalog. It does not rerun or reattribute the study. Engineering reports an advertised pack and expected digest without downloading the trial table. Laboratory validates the bytes when opened. Source measurements in the reviewed Engineering registry have a different admission process. No sibling autodiscovery or inferred coverage.

## Release boundary

Production continues with the reviewed engine reference and no research selection. Ordinary export clears stale research JSON and compressed siblings. CI Engineering generation and final site verification reject advertised or residual preview data. Never promote a preview, reuse a served root, or mix a shell, API and manifests from different attempts.

For future admission the release owner must separately authenticate the engine revision and whole source, exact editorial origin, descriptor, plan and lock, and exact research origin, commit, file, digest, contract and signed decision. The decision must identify reviewers, evidence, replay result, rights, disclosure scope, expiry and withdrawal contact. Verify authority independently of submitted bytes. Reject missing, expired, changed or revoked approvals. No admission reader or automatic promotion is enabled. Keep a complete matched rollback bundle and previous receipts. Use [release recovery](../government-release.md) for a separately authorized state operation. Never rewind newer trusted state to undo a site change.

