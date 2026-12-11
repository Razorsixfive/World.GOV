# ADR-014 Historical graph publication and traversal

**Status** · Accepted for Revision 5.2 local implementation. [Data authority](ADR-013-revision-5-data-authority.md) · [Route-specific publication](ADR-007-route-specific-static-publication.md)

`ContentCatalog` loads optional version 1 sidecars. `ContentValidator` validates them against the same historical universe used by the CLI and exporter. `HistoricalGraphIndex` reads authored relationships and projects existing incident relations as context. The stateless Core traversal accepts a cancellable node-page reader. The CLI supplies the in-memory index and the portal supplies the static publication reader. A future MCP adapter can supply a scoped reader and compose its existing response/page budgets around the same traversal.

The graph has its own generation under `history/graph-v1/<sha256>/`. The top-level publication manifest advertises that generation's exact `index.json`. Its identity incorporates the ordered relative paths and serialized bytes of the index, membership buckets and adjacency pages. The publisher stages the generation, emits the main manifest after the datasets, and removes obsolete graph directories from reused export roots. The manifest's normal publication identity and request lifetime also scope graph requests and cache entries. Older publications omit the capability and require no graph requests.

An unadvertised bucket is empty. Advertised buckets resolve exact typed references and page counts. The portal uses membership for the starting record and uses validated references from admitted edges to read linked pages. A 404 or malformed response from an advertised file is a load failure. Retrying can recover the same selection after the file is restored. On navigation the existing manifest refresh detects a publication rollover, cancels reads under the previous identity and resets the request cache.

Membership uses one shard per occupied first byte of SHA-256 over the UTF-8 typed reference. The same hash names adjacency files. A country or period with neither incident links nor authored relationship edges needs only a membership row. An isolated authored entity has one adjacency page for its sources. This keeps empty records cheap and keeps direct lookup transfer independent of the total graph size. Grouping by country would couple shared nodes to ownership and could require large fetches for high-coverage countries. The hash buckets distribute node rows, and sparse adjacency makes the file count proportional to connected nodes and high-degree pages.

| Boundary | Limit |
| --- | --- |
| Authored sidecar | 1 MiB, 256 entities and 1,024 relationships per country, with at most eight source IDs per evidence record. |
| Static reads | 4 KiB graph index, 512 KiB membership bucket, 1 MiB adjacency page. Export rejects oversize files and the browser stops reading over its byte budget. |
| Traversal | Depth 1–4, 24 node-page reads, 256 inspected edges and at most 32 entries per direction per partition. |
| Browser graph transfer per query | At most 26 graph file reads, totaling at most 24 MiB plus 516 KiB before the existing portal manifest and locale requests. |
| Output | At most 256 distinct edge steps and the registered sources used by those steps or the root evidence. |

Queries walk breadth-first with a stable page order. Only matching edges advance the traversal. Direct pagination and descendant or work cutoffs are reported separately. Cycle detection uses actual edge direction in the bounded result. Direction follows source to target even when a query visits the edge backwards. The algorithm adds no causal or historical facts.
