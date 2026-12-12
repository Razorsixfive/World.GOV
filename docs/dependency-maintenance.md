# Dependency maintenance

World.GOV targets `net10.0`. `global.json` selects .NET SDK 10.0.404 or a later stable .NET 10 feature band or patch. GitHub Actions installs the current `10.0.x` SDK. Check `dotnet --version` from the repository root before reviewing a dependency update. The 10.0.404 servicing release fixes CVE-2026-105544 in SDK-bundled VSTest. `Microsoft.NET.Test.Sdk` supplies project test infrastructure and has a separate release cadence. [Microsoft security advisory](https://github.com/dotnet/announcements/issues/517) · [.NET 10 servicing release](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.15/10.0.15.md)

## Review a servicing update

Dependabot checks monthly. It groups minor and patch version updates for Blazor, test tooling and the related Pages actions. Major updates and unmatched dependencies get individual review. Security updates retain their default behavior and their own pull requests. Review the resolved versions together, including the transitive graph. For Blazor servicing, check that the runtime and DevServer stay on a compatible .NET 10 patch and confirm the DevServer remains private to the web project. [GitHub configuration reference](https://docs.github.com/en/code-security/reference/supply-chain-security/dependabot-options-reference)

```text
dotnet nuget list source
dotnet restore World.GOV.sln
dotnet package list --project World.GOV.sln --include-transitive --no-restore
dotnet package list --project World.GOV.sln --include-transitive --vulnerable --no-restore
```

NuGet.org is the expected public feed. Review unexpected or credentialed sources before restoring. On `net10.0`, NuGet Audit checks transitive and direct references by default. Investigate audit source failures before recording a clean audit. Track advisories separately for the SDK and its bundled tools. [NuGet Audit](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages)

The standalone local MCP adapter pins `ModelContextProtocol.Core` 2.4.0. Review SDK updates against both supported wire lifecycles and run the MCP process tests on Windows and Linux. Check the transitive graph and confirm the SDK stays out of the CLI and Pages artifact. [MCP architecture decision](architecture/ADR-008-local-read-only-mcp.md)

Run the Release build, full regression suite and authored validation, then export, smoke-test the development server and publish locally. For Blazor changes, verify the published app under the Pages base path with the browser harness. For archive compatibility, use a pinned local copy and the release verification commands. [Development checks](development.md) · [Government operations](government-operations.md)

Pull requests run with `contents: read` and checkout credentials are kept out of the worktree. Scheduled and manual operations use reviewed source with the existing job-scoped permissions and activation controls. Review Actions changes for the upstream owner, changelog, permission requirements and workflow trigger boundaries. Repository workflows pin each direct external action by full upstream commit SHA. Check the release tag against the official repository and review the diff before updating the SHA and its version comment together. Review nested composite actions separately. [GitHub Actions security guidance](https://docs.github.com/en/actions/reference/security/secure-use)

## December 2026 security servicing

Blazor WebAssembly and its private DevServer package use 10.0.16. The WebAssembly package brings in Components Web, Forms and `Microsoft.Extensions.Validation` 10.0.16, which fixes the vulnerability reported by `NU1903`. The Release build also succeeded with the SDK 10.0.404 minimum, with zero warnings. NuGet.org reported no known vulnerable packages in the restored solution. [Microsoft security advisory](https://github.com/advisories/GHSA-rqwp-67g9-2w53)

The local development host loads ASP.NET Core from the selected SDK installation. SDK 10.0.405 includes the patched ASP.NET Core 10.0.16 runtime. Use that SDK or a later serviced .NET 10 SDK when running the portal. The loopback development-server check passed with a portable, checksum-verified 10.0.405 SDK. [Microsoft release notes](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.16/10.0.16.md)

All 245 tests and complete authored validation passed. The local Pages build matched all 344 data files from the Revision 5.2 projection of the copied revision 26 archive byte for byte. All 686 compressed variants decoded to the same files. Verification logs are in `.artifacts/servicing-10.0.16/`.

## PR #23 and .NET 11

PR #23 updates only the private development package. Both DevServer releases are distributed as MSBuild targets and tools with no compile-time framework assets. Inspection of their published archives shows that 10.0.15 launches a `net10.0` tool using `Microsoft.AspNetCore.App` 10.0.0 with runtime patch roll-forward. Version 11.0.0 launches a `net11.0` tool requiring `Microsoft.AspNetCore.App` 11.0.0. It can therefore pass a build that still targets `net10.0` and fail at launch with only .NET 10 installed. The .NET 11 package is deprecated and Microsoft documents `Microsoft.AspNetCore.Components.Gateway` as its successor. The .NET 11 SDK and runtime are released and in active STS support. [PR #23](https://github.com/Razorsixfive/World.GOV/pull/23) · [DevServer 10.0.15](https://packages.nuget.org/packages/Microsoft.AspNetCore.Components.WebAssembly.DevServer/10.0.15) · [DevServer 11.0.0](https://packages.nuget.org/packages/Microsoft.AspNetCore.Components.WebAssembly.DevServer/11.0.0) · [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0) · [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)

Keep the .NET 10 baseline for production. An explicitly authorized migration should proceed in a separate branch or isolated checkout using synthetic state and local read-only copies of canonical archives.

1. Choose a current stable 11.x SDK and runtime. Update `global.json`, the SDK setup in each CI, Pages, preview, initialization and government workflow, all solution target frameworks and the country-module template together. Inspect WebAssembly tooling/runtime pack resolution and update commands or scripts that name `net10.0` output paths.
2. Update the Blazor runtime to the corresponding 11.x release and evaluate Gateway through the standalone Blazor project. Confirm `StaticWebAssetSpaFallbackEnabled`, launch-profile and debugger settings against the .NET 11 template. Keep the Windows launcher and the cross-platform smoke test on the same development entry point. Check framework and static data requests, direct navigation, failed assets, culture switching and the English Developer fallback on Windows and Linux.
3. Run restore, audits, Release build, complete tests, authored validation and read-only archive compatibility. Publish Blazor locally and verify the Pages base path, `404.html`, all required `_framework` assets and exact canonical publication coverage. Run the existing browser harness on the published output, including mobile widths, both locales, direct routes and filters. Check that the dev tool does not enter the static artifact.
4. Record results and scope of any breaking changes. Keep the last reviewed .NET 10 source, SDK and Pages build as rollback inputs. Roll back by rebuilding the supported .NET 10 source against a pinned canonical snapshot, without rolling back canonical government state. Require maintainer authorization for merging a major upgrade, deploying or changing production settings. [Microsoft migration guide](https://learn.microsoft.com/en-us/aspnet/core/migration/100-to-110?view=aspnetcore-11.0)
