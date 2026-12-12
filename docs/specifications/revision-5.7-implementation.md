# Revision 5.7 · Civilizational Library and Humanity's Greatest Pull Requests

**12 December 2026 · Implemented and verified locally** · [Master §12](revision-5.0.md#12-revision-57---civilizational-library-and-humanitys-greatest-pull-requests) · [Intake](revision-5.7-handoff.md) · [Tracker](revision-5-tracker.md)

## Scope and baseline

Started at `d5c7d15963aca2dac8369bf1d7c1f3f679ce2a0c` with 21 modified and 24 untracked paths, including 5.5 and 5.6, the two MCP fixture checks and their documentation. Preserved that work. The previous report recorded 274 passing tests. No editorial change to the historical accounts, source registry or pending German relationships. No state writes to production, workflow changes, Git history operations or remote publication.

The Museum now advertises `history/library` when available. [ADR-019](../architecture/ADR-019-civilizational-library.md) covers the optional version 1 contract, limits, routes, fallback and authority. The implementation uses ContentCatalog, ContentValidator, HistoricalGraphIndex, GovernmentCatalog, StaticSiteExporter, PortalDataService and the existing postmortem renderer. The scheduler, state format, compiler, federation and MCP protocol have no new operations.

## Acceptance evidence

| Criterion | Evidence |
| --- | --- |
| Positive history | ACH-DK-SUFFRAGE opens the existing successful report with its source titles, participants, dated steps, interpretations, results and explicit coverage gaps. A missing report, failed project or disputed-only outcome fails admission. |
| Benefits and limitations | CDP-FIRST-USE explains the benefit, limits and failure mode of checking actual exercise of a right. Its linked implementation distinguishes 1915 and 1918 and preserves the residence exclusion. The automated test rejects a blank limitation. |
| Fictional separation | The closed schema rejects merge data inside an achievement. The review is a separate, collapsed disclosure. Removing reviews leaves the report and fictional register byte-identical. |
| Existing patterns and graph | The pattern links to ADP-011 as a fictional contrast and to the DK-1915-001 historical graph node. Unknown targets fail validation. No new historical edge or government action is generated. |
| Data-only contribution | The [example](../../civilizational-library.json) and [checklist](../civilizational-library.md) use the versioned schema and report references. The route derives its list and details from data. New interpretations require human review. |

## Local verification

Windows x64, SDK 10.0.404, runtime 10.0.15. Evidence under ignored `.artifacts/revision-5.7/`. Reused the 5.6 local in-process WebAssembly and linker task workaround, single-node builds and disabled shared compilation. No repository build settings changed. Restore auditing was disabled for the build and run separately.

- `dotnet build World.GOV.sln -c Release -m:1` passed with zero warnings and errors (release.log). `dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate` passed for two countries, 22 incidents and 48 registered sources (validate.log).
- `dotnet test World.GOV.sln -c Release --no-build -m:1` passed 270 application tests including both MCP link checks and 16 analyzer tests, zero failures or skips (test.log). VSTest used its private temporary directory fallback.
- All 12 library cases passed independently (targeted.log), covering schema, references, uncertainty, missing results, size, malformed delivery, retry, deterministic bytes and optional removal.
- Copied archives 0447661 and 7ff17d2 passed check-canonical, restore and verify-publication for revisions 26 and 25, each with 47 cases and 105 reports. All 261 government files and 348 of 350 previous files matched per pin. Only manifest and locales changed. Both fixed-time repeats matched all 351 files. Archive and restored hashes stayed stable. Revision 26 dry-run matched the prior preview and the equivalent UTC+01:00 instant (archives.log).
- The isolated Pages build reproduced 351 files and all 700 compressed data variants. The base path and 404 shell matched. The development server served the new deep link and JSON alongside earlier checks (artifacts-final.log, dev.log).
- Live NuGet DNS failed. `dotnet list World.GOV.sln package --vulnerable --include-transitive --no-restore` against a copy of the 12 December cache reported no known vulnerabilities. A separate range comparison found zero matches among 64 resolved package versions across nine projects (audit-snapshot.log, offline.log). No new dependencies. Documentation targets and `git diff --check` passed. This snapshot cannot detect later advisories.

## Browser and performance

Headless Edge on loopback used the earlier local WebSocket transport workaround with the updated portal checks. Each language passed three batches of 20 route samples at 14 sizes, including both details. One English navigation timed out and its entire batch passed on retry (en-US-0-retry.log, offsets 20 and 40, da-DK offsets 0, 20 and 40). Four interaction batches reported no failures (first, middle, history, last). Checks included absent capability with no library request, simulated 503 and retry, unknown ID, English fallback, Danish labels, keyboard selection and disclosure, history and satire separation, evidence links, graph and anti-pattern targets and restricted requests. Earlier publication controls used retained 4.3 and 4.4 data. Viewports were emulated. No physical device or live deployment was tested.

The compact library is 1,152 bytes. The 322-byte report index supplies titles. Only a selected achievement needs its report. The initial benchmark resolved an older seed 4202 fixture and failed the 5.6 projection comparison. The explicit 5.5 scale-source root used by 5.6 restored the intended 200 countries, 10,000 incidents and 200 reports. The two content benchmark exports took 19.99 and 12.74 seconds with other checks running, versus 11.90 and 12.40 seconds previously. All 11,905 files (73,701,249 bytes) matched between passes and against the retained 5.6 export (scale-control.log). Both the historical projection and compiler comparison digests matched 5.6. The fixture has no library and measures compatibility. Desktop and constrained mobile each loaded three landing datasets totaling 8,379 decoded bytes (scale-postmortems.json, desktop-final.log, mobile-final.log). The older fixture browser attempts exited or timed out. Timings are local observations with uncontrolled caches.

The first edition is limited to one qualifying report. Additional implementations, new factual claims and broader source coverage require editorial review. The pending German relationships remain outside this phase.

[Revision 5.8 handoff](revision-5.8-handoff.md) is documentation only.
