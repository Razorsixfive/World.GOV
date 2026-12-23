# Revision 6.26 · Trusted Content pipeline and handoff

21 December 2026 · Local implementation and verification. Hosted delivery remains unobserved.

**Revision 6.26 is the revision where World.GOV abolishes its own bureaucracy.**

## What changed

[ADR 057](../architecture/ADR-057-trusted-editorial.md) makes maintainer-controlled Content main the editorial source. [Operations and recovery](../ecosystem-release.md) cover validation, automatic and manual refresh, withdrawal and pinning. Content CI reads the candidate Git commit using the trusted engine. Pages performs its own validation. A pull request, local preview or green sibling check cannot deploy.

The engine reads Git objects without checking out sibling code. It enforces regular files, bounded paths and sizes, the existing license and attribution notice, the German reference mirror, DK and DE ownership, 2.0.x and the existing schema, dependency, locale and historical checks. It generates a descriptor and plan, resolves and rechecks the lock and records the selected commit in the publication. The working profile still uses the existing development resolver. Only the trusted export attaches repository provenance. Automatic validation cannot establish historical accuracy, translation quality, contributor consent or rights to third-party material. The [earlier source observations](../ecosystem-release.md#content-only-queue) and limitations remain applicable.

## Verification

The local and remote main heads matched at inspection. World.GOV was 8472a318628f08a34212a1a49f7267e6918cae70 with prior activation work in the working tree. Content was 20beaf1b9805bbd15d158b3b17ba4f610a9cc92d. Experiments was 04f08f8ee3898e1821f1e85d8a25cab008c6b7a1. The engine changes here are uncommitted.

| Check | Local result |
| --- | --- |
| Release build | Zero warnings and errors |
| Release tests | 501 application and 17 analyzer passed, including the optional combined fixture, legacy signed selections and synthetic addition |
| Python | 34 tests passed, including Engineering discovery, recovery and lock mismatch |
| Bundled validation and withdrawal | 2 countries, 22 incidents, 48 sources |
| Public main through ecosystem export | 2 countries, 42 incidents, 51 sources, no research |
| Determinism | 153 files matched across repeat exports before receipt generation, including the final reader, with SOURCE_DATE_EPOCH=1797811200 and no government snapshot |
| History API | Verified page digest and 42 incidents |
| Synthetic change | An isolated additional incident changed the generated lock, resolved consistently and increased the exported API count. Mismatched identity failed. |
| MCP | Generated profile lock matched the export. Stdio get_content_profile and get_incident returned the profile, DE-1990-011 and DK-1939-001. |
| Trimmed Edge | Engineering passed 15 sizes per language with zero errors. Navigation passed 17 per language with DK and DE incident searches. Light, Dark and System, Studio save and restore, community drafts, record proposals and website translation passed. The local Pages shell used the exported data and local Engineering measurements. |
| Recovery | Pin 3c9a496cece8ff19385bf8d673c664ca80c33c00 resolved against main, with the same inventory and a distinct publication. The complete demonstration projection verified five cases and five reports at revision 1. The state SHA-256 stayed 2cf1d5d093a853dfe1204ad0cd09d97a0e40c64176c8b87745a10a4cfdff25ec. An unknown commit failed without creating a candidate. |
| Workflow checks | Parsed the three changed workflows, checked immutable action references, trigger and permission structure, and checked Pages Bash syntax. Read-only GitHub inspection showed Actions Pages, main only and no reviewer or timer requirement. |

For the automatic Content 2.0.0 export on this Windows checkout the inventory was `2314fa67e6476b3ec78ebe706768b2f7dd24dea128d66ea76657c8a0937fcb65`, lock `fe03cbe22ef23e8332e40db78f099613a7149540b078b07dfa5f0ceaf845ab4d` and publication `b73ec2258723ce4aa87af65da958022a9f9595f87b68f883d10f2c0c1103e777`. Compare locks only for identical engine bytes. Hosted timestamps, state and build evidence change the publication. These are observations, never release pins.

## Delivery order after authorization

1. Commit World.GOV first, including the existing activation changes, new reader, active selection, workflows, tests, locale catalogs and documentation. Suggested subject `feat: publish trusted editorial snapshots from Content main`. Push World.GOV main first with `git push origin main` from that checkout. Its Pages run can consume the existing Content main immediately.
2. Check the engine CI, compatibility and Pages run. Compare its deployment result and publication ID with the public manifest. The first hosted runs must still demonstrate the Linux browser gate, live canonical read, upload, deployment and served assets.
3. Commit World.GOV.Content workflow and guidance with subject `ci: validate the editorial Git snapshot with the trusted engine`. Push its main with `git push origin main` from that checkout. It needs the new engine command. Check Content validation and the next scheduled engine discovery. The documentation and CI commit changes Git identity even when editorial bytes stay identical. Manual refresh uses the Pages workflow on main.
4. Leave World.GOV.Experiments unchanged. No research activation, government state writes, hosted settings changes, commits, pushes, workflow dispatches or deployments occurred here.

## Revision 7 handoff

Start from [the previous handoff](revision-6.25-handoff.md) with ADR 057 replacing the editorial approval queue. Retain the outstanding Studio, specialized translation, accessibility, device, performance and broader profile obligations. New country ownership still needs deliberate engine support. Keep the Laboratory isolated with its existing custody and replay requirements. Preserve previous receipts and locks. No Revision 7 work has begun.
