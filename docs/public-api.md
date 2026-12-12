# Static history API v1 and developer quick start

Revision 5.16 provides a local .NET 10 reader and a static JSON contract. Start with a trusted checkout. You need no service, credentials, production archive or write access to GitHub. Restore the solution once with the pinned SDK and dependencies available. The [example project](../examples/HistoryClient/Program.cs) references Tooling and Core directly.

## Run a complete example

From the repository root in PowerShell, choose an unused integer seed.

```powershell
dotnet build World.GOV.sln -c Release -m:1
dotnet build examples/HistoryClient -c Release -m:1
$client = 'examples/HistoryClient/bin/Release/net10.0/HistoryClient.dll'
$result = dotnet $client generate . 516
$result
dotnet $client read $result[-1]
```

For an automated offline check after solution restore, run [scripts/Test-HistoryClient.ps1](../scripts/Test-HistoryClient.ps1) with PowerShell 7.3 or later. It copies the client into a fresh directory, disables package sources, builds from the local cache and checks the demonstrations, data counts and legacy fallback.

The generator calls [ContentFixture](../src/World.GOV.Tooling/ContentFixture.cs) with the minimal profile. It refuses to overwrite a workspace. It validates the generated catalogs, runs two demonstrations in separate empty states at the Unix epoch, then runs the two-pass local benchmark. The last line names a disposable data directory. Expect 3 intelligence decisions, 1 constitutional decision, 2 synthetic countries and 10 incidents. Generated records are development inputs only. Keep the fixture marker and use the [fixture commands](development.md) for subsequent checks.

For reviewed data, run `dotnet run --project src/World.GOV.Cli -c Release --no-build -- export --output .artifacts/history-example` and pass `.artifacts/history-example` to `read`. Use an empty output location. This local export uses no saved government state.

```csharp
using World.GOV.Tooling;

var snapshot = HistoryApi.Read(args[0]);
if (snapshot is null || snapshot.Index.Synthetic) return;
foreach (var entry in snapshot.Incidents.Where(i => i.EvidenceStatus == "Disputed"))
    Console.WriteLine($"{entry.Id} {entry.Title} {entry.Uncertainty}");
```

## Contract and traversal

Use the directory containing `manifest.json`, typically `data/`. Read a complete, stable local copy of regular uncompressed files. The [reader](../src/World.GOV.Tooling/HistoryApi.cs) has no network client. Its [wire records](../src/World.GOV.Core/HistoryApi.cs) share the existing Core assembly.

1. Read the [site manifest](../src/World.GOV.Core/PublishedDataContracts.cs) with `schemaVersion` 1. Absent `apiV1Sha256` means unsupported or legacy. The reader returns null and ignores residual files. Use an existing site reader for the original routes or report unavailable. Explicit null is invalid.
2. Verify `api-v1/index.json` against `apiV1Sha256`. All hashes are lowercase hexadecimal SHA-256 over exact UTF-8 bytes as written, before HTTP compression. Avoid newline conversion, BOM insertion and JSON reserialization. Compare the index's `publicationId` to the root and require index `schemaVersion` 1. See the [index schema](../schemas/history-api-index-v1.schema.json).
3. `countries` is an ordinal ID-ordered array of unique IDs and English display names. Its IDs match the root in order. `synthetic` labels the whole snapshot. Keep fixtures separate even when their evidence labels resemble real records.
4. For each zero-based `pageSha256` position, read `api-v1/incidents-0000.json`, `incidents-0001.json` and so on using four decimal digits. Verify each digest before decoding. The [page schema](../schemas/history-api-page-v1.schema.json) covers arrays of 100 rows except a possibly shorter final page. Zero incidents means zero pages. Require the exact page set and `incidentCount`. IDs increase strictly in ordinal order across pages. Use IDs for joins and bookmarks. Page positions can change on each export.
5. Every incident has an ID, linked `countryIds`, English `title`, display `date`, `evidenceStatus`, nullable `uncertainty` and `sourceIds`. Shared incidents occur once. Preserve the display date including approximations and ranges. Never infer a precise instant. Keep the four [evidence labels](editorial-policy.md) and uncertainty together. Null means no separate uncertainty note. An absent incident implies no claim about coverage. Source IDs refer to the reviewed catalog in the same generation. The existing `sources/index.json` can supply original titles through the site reader and lies outside this checksum contract.

The reader checks the whole snapshot before returning it. Limits are 500 pages, 50,000 rows, 1 MiB per file including the root, 32 MiB for index and pages together and JSON depth 12. It rejects unexpected files inside `api-v1`, linked paths, duplicate properties, unknown fields, unsupported versions, missing pages and mismatched identities or hashes. Handle IO, access, JSON and invalid-data errors as unavailable. Refresh the entire snapshot from a trusted source. Never combine generations or downgrade after an error. Checksums detect corruption and mixing. Anyone able to replace the entire copy can recompute them. Choose a trusted, stationary local directory without concurrent writers. Render text as text.

Use the raw exporter output for the SDK. A Blazor publish directory can also contain `.br` and `.gz` files, which the strict reader rejects. To check a trusted assembled site, copy its root data manifest and **all** uncompressed API JSON files to a fresh directory, preserving the layout. Leave the site intact.

```powershell
$data = '.artifacts/web/wwwroot/data'
$copy = New-Item -ItemType Directory -Path ".artifacts/api-$([Guid]::NewGuid())"
$api = New-Item -ItemType Directory -Path "$copy/api-v1"
Copy-Item -LiteralPath "$data/manifest.json" -Destination $copy
Get-ChildItem -LiteralPath "$data/api-v1" -File -Filter '*.json' | Copy-Item -Destination $api
dotnet $client read $copy.FullName
```

Revision 5.18 aligns the reader with catalog rules GOVDATA031 and GOVDATA032. Include the incident ID's owning country in `countryIds`. Interpretive, uncertain and disputed accounts require a nonblank explanation. The v1 fields and checksums remain unchanged.

## Extend one part

The generated workspace is `.artifacts/content-lab/minimal-516` for the above seed. Edit copies locally. Validate with `dotnet run --project src/World.GOV.Cli -c Release --no-build -- content validate-fixture --fixture .artifacts/content-lab/minimal-516`. Preserve fixture IDs, tags, counts and cross-references.

| Start here in the workspace | Exercise |
| --- | --- |
| `countries/synthetic-fixture-qab/country.json` | Data-only country with a source registry and incident list. QAA also demonstrates a reviewed module reference. |
| `government/agencies/assessment/agency.json` | Follow detection through review and verification. Use [NO_AGENCY](../templates/NO_AGENCY) for an authored proposal with the repository's parent and policy references. |
| `government/scenarios/fixture-intelligence.json` and `government/constitution/simulations/constitution-fixture.json` | Compare ordinary case routing with a fictional constitutional transition. |
| `government/government.json` | Inspect the synthetic repository and executive. Keep production gates disabled. |

To propose **one incident without a compiler**, use [Workflow B](../templates/README.md#workflow-b--country-data-already-exists-incident-data-only) in a browser editor. Copy the [incident skeleton](../templates/NO_COUNTRY/incidents/incident.json), assign a unique stable ID, cite the original source titles through the country's registry, preserve uncertainty and separate satire. Add the file to `incidentFiles` and the chronological index. Submit for CI and human source review. No C# project is needed. With a local SDK, try `content validate-country DE` for Germany and then `validate` for the full catalog. For a new country follow the [country guide](contributing/country-module.md). Executable extensions use the reviewed `ICountryModule` and analyzer path exemplified by Denmark.NET. The reader never loads assemblies from data.

For local research, use the [stdio configuration and examples](mcp.md) with the Release MCP binary. Substitute absolute paths and omit draft staging.

```json
{
  "mcpServers": {
    "worldgov": {
      "command": "dotnet",
      "args": ["/checkout/src/World.GOV.Mcp/bin/Release/net10.0/World.GOV.Mcp.dll", "--root", "/checkout"]
    }
  }
}
```

## Compatibility and change log

5.16 introduces v1. The optional root field leaves original IDs, publication hashing, routes and state formats intact. V1 payloads are closed. Publish incompatible fields, changed semantics or additional datasets under a separate version and update readers before extending the strict root contract. Record migrations, coexistence and retirement here before removing a supported version. No retirement is scheduled. No NuGet package, hosted API or automatic release is part of this phase. Package distribution and deployment each require explicit authorization. [Design decision](architecture/ADR-028-static-history-api.md)
