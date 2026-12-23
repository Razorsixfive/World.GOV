# ADR 055 · Website identity and reviewed ecosystem releases

[ADR 057](ADR-057-trusted-editorial.md) supersedes editorial admission and fixed addition counts for trusted main. Other contracts remain in effect.

18 December 2026 · Proposed for maintainer review · [Audit](../specifications/revision-6.23-audit.md)

## Authority

World.GOV owns English interface keys, translations, runtime, schemas, trusted reviewer keys and the release selection. Each language has exactly one authored file under locales. The Blazor client reads the exported locale index. UI helpers call PortalDataService.Translate, including Engineering, Laboratory and Studio. A selector may map a protocol code to an English label. It cannot choose a language. Before Blazor starts, the static shell uses a language-neutral progress indicator and minimal English recovery text. After startup, the selected catalog supplies the error panel. No HTML from a translation is interpreted.

A translation proposal carries the current publication ID and one locale change. Editors check the original key, numbered slots, attribution, language, reading direction and current publication. Studio makes a local file only. MCP stages changes against its own current draft revision. CLI, MCP, Studio, About and Engineering use the same source keys. Old translation keys absent from English produce warnings and never count. Remove retired keys from English during the change that retires them. Dynamic keys from records need human review. Keep incident translations, standards, technical diagnostics and recorded evidence with their owners.

## Identity compatibility

The read snapshot retains every actual read, including the directory listing, locale bytes and schema. Normal validation and draft freshness still see these inputs. The locked draft path explicitly checks live translations. StaticSiteExporter hashes the actual serialized locale index in the publication. New interface languages never extend the language contract of an editorial pack.

The historical v1 projection in CatalogReadSnapshot.HistoricalRevision reproduces the locale observations of the [6.22 source](https://github.com/Razorsixfive/World.GOV/tree/1456d7ea4e5bb7dd481b56953bd80ddd524a88eb/locales). It replaces only the website directory inventory and two archived website file observations with their original SHA-256 values. The observed v1 schema digest identifies the original CRLF checkout family. The other supported checkout uses Git LF. The schema itself, every country, historical translation, source and other historical observation still contribute unchanged. Both profile resolution and reference discovery use this projection. No historical text is read from the frozen hashes. Current website labels cannot affect transitions or supply research input. New builds still need their own executable review.

For independent verification extract the two original Git blobs at that commit. Hash raw LF bytes and the same bytes with LF converted to CRLF, preserving the final newline. Compare with the four constants and the v1 schema hash before accepting the migration. Keep the old mixed checkout locks and archives intact. The separate lf-candidate.lock is an unapproved development fixture checked against the original unmodified engine on Git LF inputs. It cannot authorize distribution. Do not select a lock by retrying after failure. For unsupported legacy line endings or other historical baselines restore the matching original checkout and reader. Any new schema or digest algorithm requires separate version review and compatibility tests.

## Release authority

ADR 052 still limits the static reader to the bounded council projection. ADR 053 still governs private previews. The release command uses fresh staging and a separate engine-controlled decision per slot. The development resolver supplies the compatible overlay. Its releaseAuthorized flag stays false. Permission comes from a signed release decision and a protected engine selection. A pack, a matching digest, a successful CI result, and a preview directory confer no permission.

The exporter checks the decisions before fetching bounded data from fixed HTTPS paths at full Git revisions. No credentials, redirects, discovery, dependency installation or code execution. The descriptor fixes the paths and hashes. The lock fixes the resolved profile. The research reader rechecks its exact digest and semantics. Publication metadata includes the selected source, revision, version, inventory or file hash and decision identifier. The manifest contributes to publication identity. Research never changes the history API payloads or reattributes training. The Pages job still verifies government state independently. Delivery requires a separate deployment receipt.

Only the engine release process can make a trusted release. Protect its checkout, workflow, trust anchors and offline keys. Admission depends on independent human investigation of the evidence referenced by the signed digest. The engine cannot judge legal rights or authenticate the people behind a newly supplied trust anchor. See the [operator checklist](../ecosystem-release.md).
