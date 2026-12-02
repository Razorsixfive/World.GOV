# ADR 008 · Local read-only MCP adapter

**Status** · Accepted for Revision 4.6 on 2 December 2026.

Revision 4.7 preserves this default and adds a separately enabled draft store. [ADR 009](ADR-009-isolated-mcp-draft-staging.md)

## Decision

Use the official `ModelContextProtocol.Core` C# package, pinned to 2.4.0, in the standalone `net10.0` executable. The SDK handles JSON-RPC, tools and resources, request cancellation, discovery for MCP `2026-07-28` and the earlier initialization-based lifecycle. Integration tests exercise `2026-07-28` and `2025-11-25` explicitly. Core’s stream transport supports stdio without the hosting and dependency-injection conveniences of `ModelContextProtocol` or the HTTP transport in `ModelContextProtocol.AspNetCore`. Core adds the Microsoft Extensions AI, logging and DI abstractions to the adapter dependency graph. The public WebAssembly app and CLI have no dependency on the adapter or SDK. [SDK release](https://github.com/modelcontextprotocol/csharp-sdk/releases/tag/v2.4.0) · [NuGet metadata](https://www.nuget.org/packages/ModelContextProtocol.Core/2.4.0) · [Protocol versioning](https://modelcontextprotocol.io/specification/2026-07-28/basic/versioning)

The process accepts only an explicit absolute workspace root. MCP requests use newline-delimited UTF-8 JSON-RPC on stdin and stdout. Startup and transport-limit diagnostics use stderr. EOF disposes the transport and process. The adapter does not request client roots or capabilities that grant filesystem access. [MCP stdio binding](https://modelcontextprotocol.io/specification/2026-07-28/basic/transports/stdio)

## Read model

The adapter selects and pages fields from the indexed `ContentCatalog`. It reads administrative patterns using the same schema and deserializer as `GovernmentCatalog`. It shares `ContentValidator`, the translation count and `HistoricalProjection.AsOf` and `Compare` with the existing tooling. Pattern loading in MCP reads only authored pattern records. Runtime policy, agency and scenario validation stays in the CLI and CI. The adapter does not load extensions or start a government engine.

Catalog and pattern reads are initialized lazily once per process. Failed or cancelled loads can be retried. The process lifetime defines the discovery snapshot. Restart after editing input. This makes offsets repeatable and avoids a catalog reload per tool invocation. Allowlisted schema and guide resources are read on demand. Tools accept stable IDs and bounded selectors with separate summary and full-record operations. The tool result provides structured JSON and equivalent text for older clients.

## Trust and budgets

Application inputs are untrusted. Strict tool schemas reject unknown arguments, invalid IDs and malformed date queries. The resource dispatcher matches exact allowlisted URIs. The scoped loader applies filesystem bounds at the read and enumeration sites, enforces repository and country-folder containment, and rejects links and reparse points in path components. The trust model assumes the local operator controls file replacement and hard links inside the configured workspace. Run with the ordinary permissions of the contributor and choose a trusted checkout or generated fixture.

| Limit | Value |
|---|---:|
| Incoming frame | 64 KiB, then disconnect |
| Total input per connection | 8,192 frames or 16 MiB, then disconnect |
| Structured result or resource text | 24 KiB, before JSON-RPC framing and text compatibility overhead |
| Page | 10 rows by default, 25 max |
| Concurrent workspace operations | 1 per process, with excess calls rejected |
| Work deadline | 45 seconds, cooperative |
| Scoped load | 1 MiB per file, 64 MiB total, 65,536 filesystem entries and guarded operations |

The SDK carries `notifications/cancelled` into handler tokens. The adapter checks the deadline and cancellation at work boundaries, including per-file and per-record loops. A local syscall or schema evaluation already underway finishes before the next checkpoint. Cancellation does not publish partially loaded catalog instances. The protocol is local stdio only, and the executable requires no credentials or remote infrastructure.

## Compatibility

The stricter scoped reader is used by the adapter. Existing CLI loads, public schemas, production workflow gates and deployment paths keep their existing entry points. Shared diagnostics retain their stable codes and CLI reporting. The MCP interface grants no write, draft, runtime, network, Git or release authority. [Developer guide](../mcp.md)
