# Revision 6.24 · Ecosystem activation and content expansion

18 December 2026 · Local Windows review candidate · **Both release decisions withheld**

[Architecture](../architecture/ADR-056-history.md) · [Activation and withdrawal commands](../ecosystem-release.md#revision-624-activation-queue) · [Handoff](revision-6.24-handoff.md)

## Initial custody and scope

| Checkout | Observed main commit at start | Disposition before the 6.24 commits |
|---|---|---|
| World.GOV | f45c9956cb35e5932258e64b6100800d091a6cd3 | Reader, portal, tests, rehearsal and documentation changes have no commit |
| World.GOV.Content | 0afc8ec14d5bb986e897b873a3519a2cbf30cdab | Verified original VERSION and eleven German files from Git objects. 2.0.0 has no immutable commit |
| World.GOV.Experiments | 028086d0986f8a152375e8a0e315ec92b7da1b2e | Proposed immutable research input. Git object and local projection agree. Workflow and notes changed separately |

The original local rehearsal preceded the 6.24 commits. It used the 1.0.0 compatibility workflow and both sibling workflows still referenced the 6.23 reader. The following check records the subsequent integration changes separately.

## Workflow verification

[Content run 50253104202](https://github.com/Razorsixfive/World.GOV.Content/actions/runs/50253104202/job/154996472398) built f45c9956cb35e5932258e64b6100800d091a6cd3 successfully. Its v1 reader rejected `countries/germany/postmortems-add.json` before inventory verification. The local negative control rejected `countries/denmark` first. Both are required parts of 2.0.0. Directory enumeration determines which unsupported entry appears first.

| Git object verified locally and on GitHub | Integration use |
|---|---|
| World.GOV `580a9af603e27126b0be1404643a2b6e8e70ac50` | Content validation, both Experiments checkouts and SDK build argument |
| Content `3c9a496cece8ff19385bf8d673c664ca80c33c00` | Failed run input and expanded engine rehearsal |
| Experiments `028086d0986f8a152375e8a0e315ec92b7da1b2e` | Retained study pin. Compact bytes identical at `a587e187ce9bb1451d41b5bda6aa2ba476fd3b95` |

For reproduction use separate no-checkout clones with `core.autocrlf=false`. Before detached checkout of the objects above, use `git sparse-checkout set --no-cone /VERSION /countries/` in Content and `git sparse-checkout set --no-cone /research/council-1.0.0.json` in Experiments. Use the full engine. Follow the [local commands](../ecosystem-release.md#rehearse-locally) with `lf.lock` and `--lf --expanded`. The two signed tests require both fixture variables.

On Windows with SDK 10.0.404, checkout bytes matched Git blobs. All 46 paths and hashes matched the detached descriptor, including the eleven original German files. The inventory, descriptor, plan and both lock hashes below held without changes. The expanded candidate passed direct validation with 2 countries, 42 incidents and 51 sources. The v1 digest failed against 2.0.0 and passed against the original 12 files (22 incidents, 48 sources). Both LF rehearsals passed, including refusal checks. The expanded run produced these tree hashes.

| Selection | Without research and after withdrawal | Preview and repeat |
|---|---|---|
| Reference | `cc3c37566fa3ff55c4514bceeab17d77209e569d2905a68485c1275ec30f1029` | `c658fc5940c556f52401edce5081471c9d52b8a8a4cf4f1d396b784238fe05f8` |
| Content 2.0.0 | `69ce6bd5096e985cacead7e0e6c3d11cafee33a1954c0ed0e9e51b03ffc36189` | `aee082c4213f3f79474897b7e3ecbc53683145886c564daebb9a3cc09cf26a63` |

The root Release build passed with zero warnings and errors. All 473 application and 17 analyzer tests passed with no skips. Standalone validation returned 2 countries, 22 incidents and 48 sources. Both disposable signed tests and the separate empty-selection export passed. All eight workflow files parsed with 32 immutable action references and five immutable cross-repository checkouts. The SDK job was inspected only. Fresh hosted checks and independent approvals remain outstanding. Both release slots remain null.

## Content review dossier

Develop new history in World.GOV.Content. Its CONTRIBUTING.md maps each incident to the exact passage, source ID, translated title and fictional procedure. Twenty new v2 incidents have English and Danish factual text, related-event labels and separately attributed fictional memos. None invents a real quotation, technical diagnostic or counterfactual. GOV-DK-101 through 105 cover voting denominators, age, attachments, scope and exceptions. GOV-DE-101 through 105 cover parliamentary constitution, currency, boundaries, majority checks and electoral thresholds. The two postmortems DK-PM-MAASTRICHT and DE-PM-DMARK mark evidence gaps and separate interpretations from claims.

* DK-1939-001, DK-1969-001, DK-1978-001, DK-1986-001, DK-1992-001, DK-1993-001, DK-2009-001, DK-2014-001, DK-2015-001 and DK-2022-001 cover constitutional change, enfranchisement, European treaties, succession, patent jurisdiction and opt-outs. The dated rows and outcomes were read in [Folkeafstemninger](https://www.ft.dk/-/media/sites/ft/pdf/folkestyret/valg-og-afstemninger/folkeafstemninger.pdf).
* DE-1990-002 through DE-1990-011 cover the election and first sitting of the Volkskammer, monetary union signature and commencement, state formation, accession vote, Unification Treaty signature and approval, the joint sitting and the December election. Checked against [Die freie Volkskammer 1990](https://www.bundestag.de/parlament/geschichte/75jahre/ddr/freie-volkskammer-934446) and [Der Weg zur Deutschen Einheit](https://webarchiv.bundestag.de/archive/2015/1223/blob/388614/8b191cc25d95b20295ff3055bc69ebbd/dossier_deutsche_einheit-data.pdf), printed pages 88–90.

All three institutional documents were readable through the research reader. Availability is a dated observation. No reuse grant was inferred. Human source, rights, satire and native-language reviews remain outstanding. Preserve original German titles. The read-only MCP service returned valid with zero errors and warnings, resolved all three new sources and found no missing sources or unresolved relationships in either country. It counted DK 27 incidents and 39 sources, DE 15 and 12. The combined graph counts 39 links including the twenty new contextual links. The typed relationship registry remains unchanged.

All IDs are unique per record family. No new URL duplicates another source. Historical SRC-DK-007 and SRC-DE-002 identify the same museum article in different country registries. Keep both cited identities. The earlier DE-1989-001 deliberately exercises English fallback. The combined catalog therefore has 41 translated incidents, including all twenty additions. Website catalogs have 1,809 keys each. Independent schema fields remain unchanged.

| Input | SHA-256 |
|---|---|
| Content 2.0.0 inventory | 2314fa67e6476b3ec78ebe706768b2f7dd24dea128d66ea76657c8a0937fcb65 |
| [Detached descriptor](../../scripts/candidate624/pack.json) | 71835b1b5b62a2d66cd299e7108a137d46e0b863401b94af52dab1e61bc3d353 |
| [Plan](../../scripts/candidate624/plan.json) | 566ddc2ff73aff93ee0742343965af0b95f51cc2d44349b09be12691eb6f14c5 |
| [Windows](../../scripts/candidate624/windows.lock) | 9332e1597a218f657575bc9a58b4f45a986be04bc1d1ce9540ce41d5b632d137 |
| [Git LF](../../scripts/candidate624/lf.lock) | 8289e199c9e949db1ca5954184edc671c238f223ad7d27e209630d6e325e7ce8 |

## Research review dossier

The proposed research-v1 input is council-1.0.0, 62,724 bytes, SHA-256 1472d267cec92b29002edb3144d5499daa95f0253c06a82fb80803171ad3e785. Its engine is aee7bce9edbe4b245604f6bda99fdc8c3d084ca7, build 3d4f78c27c11651b9e265f712803270361319c88d9a43cff0389406c0d5decec, study source d5111f122a9861456b8b9b893b8f4c9fec03566a7130d9128c56b3ea67f27035 and original reference catalog 2c19dc89679eb6cefc7e57cda602f7066f6eb68e1ec6a68c0d0e2bdd018a5e0e. Neither the portal nor its editorial lock redefines the study.

Using the retained private installation and the [6.19 identities](revision-6.19-implementation.md), regeneration and policy-free replay both returned the original council and expanded record hashes. The reference inputs were reconstructed from the retained variant by excluding only MOTEST. The expanded run kept MOTEST. Original projection reproduced exactly. The current bounded reader also accepted it. Sixty held-out trials include six deadlocks and zero solved cases. Preserve unsupported reported resolutions and the short horizon, calendar-only variation, training-tree access and exploratory limits. No generalization to real institutions. No private records, paths, training trajectories, model output or keys in public data. A separate disposable SDK test installation exercised the current engine and matched the independent twelve-step closure snapshot with divergence at step nine.

## Local verification and recovery

.NET 10.0.404, Python 3.13.4, Node 22.18.0, headless Chromium 142.0.7444.162. SOURCE_DATE_EPOCH 1796299200. Prefixes below identify local development observations only. Receipts and the browser shell are outside the tree digest.

| Inputs | Files | Bytes | Publication prefix | Tree prefix |
|---|---:|---:|---|---|
| Reference | 104 | 929857 | fdc3b749ff40 | 15b976bd7383 |
| Content | 153 | 1059465 | e39769336857 | 1c0c4bcaee7e |
| Research | 105 | 992606 | 41afc67602d5 | ef04d3363915 |
| Both | 154 | 1122214 | dcd3363ab258 | 2b386f91804a |

Each repeat and research withdrawal matched. The reference and expanded histories differ by exactly the additions. Existing incident, standard, source, timeline, search and API records match. Research changes only its own file, manifest and publication-bound indices. Install, enable and disable worked in a private pack store. The old Windows, LF and production locks still validate. Replaying all four [6.23 exports](revision-6.23-implementation.md) with the original website catalogs and Git-pinned editorial inputs matched the retained full tree hashes. The new LF lock was validated on retained LF data checked against normalized inputs. No Linux runner is implied.

Both the reference ecosystem export and expanded locked export verified the complete earlier synthetic projection at revision 1 with five cases and five reports. The state SHA-256 stayed 4db7195832ed729cb99257a53d7c28bb9d0a908a26e65c6cad72cbe926621af7. The private research preview has no state argument. Exercise its viewer separately from stateful publication checks. Never replace live state with this fixture.

The first external-count implementation attempted to count external files on a reference profile. Guarding the count by the presence of a selection corrected it. An early harness check confused the legacy virtual feed with the History index. Both are now checked independently. The default empty preview lacks case pages, so the complete portal run used the separate stateful fixture. Hosted and physical-device verification remain open.

### Test record

| Local check | Result |
|---|---|
| Release solution | Zero warnings and errors, full reference validation passed |
| .NET tests with both optional fixtures | 473 application and 17 analyzer tests, none skipped |
| Laboratory | 25 passed in the isolated current-engine installation. Both original private council records verified and replayed separately |
| Python | 33 Engineering and recovery tests passed. The new fixtures were separated from the flat archived rehearsal directory |
| Browser | 78 routes per language at 375, 768 and 1280 pixels, 468 observations. Partial French fallback passed. The full Pages journey checked 60 samples per language across 15 viewports with zero recorded failures |
| Combined preview | Engineering accessibility tree and responsive checks in both languages, playback and damaged data, navigation, Community and 22 Studio round trips passed |
| Workflow inspection | Eight YAML files parsed and 32 external action references pinned by full SHA |

The evidence above covers local data and code paths. Disposable signatures and an offline HTTP handler exercised the real exporter including invalid signatures, revocation, altered bytes, single-slot withdrawal and the pair. They cannot establish real reviewer identity, hosted availability or deployment. Run fresh evidence on each final immutable source. Do not copy any .artifacts files into release.
