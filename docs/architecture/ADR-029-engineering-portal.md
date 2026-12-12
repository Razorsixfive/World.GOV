# ADR 029. A reviewed snapshot for the engineering portal

Accepted locally for Revision 5.17 on 12 December 2026. [Authority](ADR-013-revision-5-data-authority.md) · [Static routes](ADR-007-route-specific-static-publication.md) · [API v1](ADR-028-static-history-api.md) · [Verification](../specifications/revision-5.17-implementation.md)

## Decision

Ship a small, reviewed snapshot with the [Blazor page](../../src/World.GOV.Web/Pages/Engineering.razor). The Developer menu links to `/engineering`. Project references are compile-time relationships. Separate numbered flows describe runtime responsibilities. Each disclosure has a keyboard-operable summary, plain text and a source link. The existing translation service supplies English fallback. The build console and fictional Operations Center retain their own meanings and readers.

Use the last clean verified commit as the source for every metric. Label the snapshot as archived even on its measurement date. A visitor cannot infer the current build, production release, code coverage or a deployed package from this evidence. Keep claims about the analyzer package, SDK and contract limits tied to reviewed documentation and source at the pin. The phase report link follows main so it becomes public with the reviewed change.

## Trust and lifetime

[The optional Python generator](../../scripts/engineering.py) reads pinned Git objects with replacement disabled. It counts only tracked inputs in named scopes. It checks project and reference names against a fixed set and emits only numeric fields, the fixed SHA and reviewed names. The [small numeric record](../specifications/revision-5.17-baseline.json) has a reviewed digest. Its digest detects accidental substitutions and does not authenticate a publisher. Trusted local TRX and benchmark files can be checked separately. No log or report ingestion runs in the browser, export or CI build.

The snapshot is under 4 KiB of generated C# source. The build includes it in Web, so every client shares a small assembly and translation cost. Only the engineering route renders its disclosures. There is no new HTTP dataset, browser storage, telemetry, server, graph traversal or script execution. Existing route preparation still reads the manifest and, when advertised, locales. Missing data retains the global error and retry control. Fixed links and Razor text encoding keep configuration and translated text out of executable markup.

## Refresh and rollback

Reproduce the inventory with `python scripts/engineering.py` from a checkout containing the pinned object. Rebuild the checked file with `--write`. Normal builds, including shallow checkouts, need neither Python nor the pinned object's history. To refresh, review a new clean source, toolchain, measurements and workload together. Review the allowlist, report digest, roles, links, version claims, date and translations as one change. Rerun generation, comparison and browser tests. If evidence is unavailable or incompatible, retain the dated snapshot and report the gap. Never use a passing snapshot to set live build status.

A technical release rollback can restore the prior Web client against verified public data. The older client ignores additional translations. Reverting the translations also changes the publication identity, dependent API index checksum and catalog review base. Re-export a complete generation. Preserve the current archive, receipts and UTC schedule. No state migration or new release permission is required by this design.
