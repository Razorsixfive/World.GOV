# Revision 7.5 · Static to private

29 December 2026 · **Locally verified** · [Tracker](revision-7-tracker.md) · [Matrix](revision-7-acceptance.md) · [Incoming handoff](revision-7.5-handoff.md) · [7.6 handoff](revision-7.6-handoff.md)

## Authority and decision

Entered after [7.4](revision-7.4-implementation.md) with the earlier 7.1 gap resolved. Clean local main trees W 212ebfe and E 1865026 each three commits ahead of tracking refs, C 1c27df5 clean. No fetch. Confirmed the operator implementation, old paired viewer, actual DK and DE package, inventory, reader, private templates and pinned installations. Reviewed three AGENTS files, [master](revision-7.md), linked designs, tracker, matrix, runbooks and ADRs 045, 049–052, 055, 057–060.

W changes Laboratory, English and Danish catalogs, portal harness and guides. E changes private HTTP handling, Workbench UI, tests, README and guide, with a cropped results capture. C 2.0.0 unchanged. No new public admission, SDK version, evidence format, history or government state change. [ADR 058](../architecture/ADR-058-research.md) governs selected data. The old withholding decision in RESEARCH.md stays with its evidence. The current manifest separately declares review of council 1.0.0 only.

**R5a passed.** Neither comparison-v1 nor council contains a complete private definition and replay inputs. The validated council study provides context for a separate experiment on the same DOJ dispatch problem. Its additional-ministry registration and votes cannot be imported. The existing [CPU reference](revision-7.0-implementation.md) includes a separately checked Dispatch CLI control. Use that built-in example only. Service Gap and operator turns stay private. No new source field, artifact ingestion or public ADR needed.

The authenticated selection here means the operator's reviewed local installation. A checksum cannot identify a file's author. TrustedResearch checks regular committed blobs, license, manifest, evidence, methods and review declarations before export. ResearchInventory checks the bundle and source manifest, including exact council bytes, before the viewer offers a link. The web shell owns a fixed 128-byte synthetic-v1 reference with format, recipe and sha256 only. It checks the reference digest before creating the data URL. No new dataset, fetch, public callback, private route link or model.

| Binding | SHA-256 |
|---|---|
| Exact UTF-8 download | 20751d895bd7298b4794b9e059e002747f048a539ee6519f31699c5d3da5b146 |
| Compact sorted paired-v1 plan | 4fceddf6eca76f306ec3a5d5c45489dba91907128f24b7cb88d76e72ba86dcf8 |
| Paired source | 940fd4d90267f9ff96983799e3607f4db1b079b54d6d45f03029083e3235db62 |
| LAB_BUILD | 0cc61431500d6a2cf8d436de8adb178ea0e30645701f5d727078c963d3e65adf |
| LAB_IDENTITY | c9136f4c0abcd831bb4e288287beb264097ac6c6e26683eb13d5788627cd4b31 |
| SDK record, both languages and CLI | ba9f505c7a4a47f290ef984d637db25eded5811b86852a8816755770e9ef7629 |
| README dispatch-window.png | b54ea1f23458fe94471db64669562816ccb390b67b04389f845fccaef48b6e13 |

Each language's file was explicitly selected in a separate Workbench. After rejection of an ordinary definition the valid file focused the compatibility result. Review left the queue empty. Enter on confirmation started one run. Inspect opened seven paired rows and 21 trial rows. Training at 4202 covered 30 paths. Held-out 4211–4213 each saw first, random, search, official, revised, intake and clock. DOJ intake offered DEA then DOJ. The engine rechecks legal recipients at each step. Five operations including intake, 51 trajectories and 255 forward steps per run. Search and official each reported one resolution per seed. All 21 trials solved zero. These calendar variations give no independent-sample inference.

**R5b and X2 passed.** Browser size and byte checks precede any transfer to the private server. Exact compact JSON only at /review, bounded decode and full local template validation. Identity binds reference profile, content, no lock, registration and contracts 1/1/1. The plan binds the audit, rights through the selected policies, objectives, 180-second ceiling and seeds. Schedule availability is checked before submission. The latest review replaces the single in-memory ticket. /confirm consumes it under the Jobs lock and rechecks the template and selection. No editable field participates. No resume across restart. Existing draft validation remains separate.

HTTP and browser regressions rejected oversized, malformed UTF-8, padded, truncated, duplicate, nested, unknown, executable, path, wrong-version and changed-digest inputs, incompatible identity and missing DOJ, changed local budget after review, stale and repeated tickets. One accepted submission. Restored the completed English installation to fresh storage. Exact verification and policy-free replay each completed 255 steps, all five original Workbench JSON files unchanged. Captured the reported metric from that live dashboard after both checks. No independent reproduction claim.

## Local verification

Windows x64, SDK 10.0.404, Python 3.13.4, Node 22.18.0, Edge 159.0.4402.78. Cached NuGet packages with advisory audit disabled. Private copies and original 7.0 receipt, bridge and sources, current W as input root. No pin changes. Host permission for build tasks, hard links and local browsers.

W root, existing Release CLI, all exit 0.

~~~text
dotnet build World.GOV.sln -c Release -m:1
dotnet test World.GOV.sln -c Release --no-build
dotnet run --project src/World.GOV.Cli -c Release --no-build -- validate
dotnet run --project src/World.GOV.Cli -c Release --no-build -- ecosystem validate ../World.GOV.Content
dotnet run --project src/World.GOV.Cli -c Release --no-build -- research inventory ../World.GOV.Experiments
dotnet run --project src/World.GOV.Cli -c Release --no-build -- research preview ../World.GOV.Experiments/research/council-1.0.0.json legacy75
python -B -m unittest discover -s scripts
dotnet publish src/World.GOV.Web -c Release --no-restore -o ../link75/web
node scripts/Test-InstitutionalPortal.mjs PAGES_COPY EDGE
~~~

**X1 passed.** Zero build warnings/errors. Focused inventory filter passed seven tests. ResearchTests.cs shares ContentPipelineTests and ran in the full 551 application and 17 analyzer suite. No skips. 38 script tests. Authored 2 countries, 22 incidents, 48 sources. Committed Content 2/83/89. Committed E council SHA-256 1472d267cec92b29002edb3144d5499daa95f0253c06a82fb80803171ad3e785. RESEARCH.md dbc29e8ad98da3208d9f5c029dab5ecbad7eaa98cc4a3d52103c63e9abafae8e and manifest 5c768921664d74c7b363a970b13fbf68cee29916ef97b01c4e620f3067f37c41 unchanged. Signed and trusted compatibility paths remain covered by W.

E private copies, one guarded command at a time, exit 0. Substitute the table pins, W absolute input root, installed EDGE, downloaded FILE and suite closure record f86ba1f1a98cf71ab36029a77461246df98e9d6b4bcbc35705be6a10e9c8f287 for CLOSURE. Repeat the file check once per language. RECORD is the SDK digest above.

~~~text
python -B -m unittest discover -s tests -p test_research.py
python -B -m unittest discover -s tests -v
dotnet build tests/Control.csproj -c Release -p:EngineRoot=W
dotnet tests/bin/Release/net10.0/Control.dll W ddaf03478f327f48070a58171c41403b8e0ba223fc6142ef48d9e8fba546e07c CLOSURE
python -B tests/browser_workbench.py EDGE FILE
python -B tests/browser_workbench.py EDGE
python -B -m dispatch_lab train --build LAB_BUILD --identity LAB_IDENTITY --root W --definition experiments/dispatch.json --storage dispatch
python -B -m dispatch_lab verify --build LAB_BUILD --identity LAB_IDENTITY --root W --definition experiments/dispatch.json --storage dispatch --artifact RECORD
python -B -m dispatch_lab replay --build LAB_BUILD --identity LAB_IDENTITY --root W --definition experiments/dispatch.json --storage dispatch --artifact RECORD
python -B -m council_lab replay --build ORIGINAL --identity REGISTRATION --root INPUT --definition experiments/council.json --storage SLOT --artifact ARCHIVE
python -B project_research.py
~~~

E passed 3 focused projection tests, the focused synthetic reference test and 48 full tests with no skips in 236.909 seconds. Direct OriginalOverrunDisclosure matched at step 9 and the entire snapshot at 12. For archived council and expanded use separate mixed and mixedplus input trees, [6.19 registration identities](revision-6.19-implementation.md), RESEARCH.md original 3d4f78c2…ecec receipt and project_research.py RECORDS under [7.0 custody](revision-7.0-implementation.md). Both original archives replayed. The reconstructed 62,724-byte projection matched, retaining 60 trials and six deadlocks. No new historical fitting or replacement.

**X3 passed locally.** Existing Host, port, Origin, X-Lab, JSON and framing checks cover both new routes. Depth 32, body 8192 bytes and reference and compact plan each at most 4096 bytes. No file path or credential in reference or result image. Same single worker, four outstanding, 256 history entries, cancellation, interruption, restore and saturation tests. Windows guard limited E runs to two logical CPUs, 2 GiB and 599 seconds with sampled private storage under 1 GiB. English and Danish browser runs took 28.651 and 29.372 seconds. Ordinary browser 97.276 seconds, sampled peak RSS 1,245,208,576 bytes across the process tree. Host isolation was not independently audited.

**X4 passed locally.** Trimmed WebAssembly, Pages base and identical fallback, no stale compressed entry points. Used WORLDGOV_BROWSER_CANONICAL_PAGES=1 and WORLDGOV_BROWSER_RESEARCH=1. Optional wasm-tools optimizations absent. Public checks included en-US and da-DK, partial Danish fallback, reduced motion, keyboard activation, accessible table, focus, text status, offline download and playback, unchanged storage and only same-origin HTTP requests. Tested responsive fit from 320 to 2560 px on council and comparison views. Both indexed sites passed. Legacy preview retained both deep links including expanded/4213/official and council/4211/consent with no offer. Unknown trial, comparison, missing research and drift had no offer. W and W+C served the empty state. E technical English review at 320 and 1280 px, keyboard confirmation and result focus, table comparison and existing browser journey passed. Physical devices, other browsers, manual screen reader and reader review remain open.

## X5 · Withdrawal and recovery passed locally

A disposable .NET test host used the W Tooling test assembly access, SOURCE_DATE_EPOCH=1796299200, TrustedEditorial.Resolve and TrustedResearch.Resolve with explicit committed local roots. It refused a changed bundle in ResearchInventory.Read. Used StaticSiteExporter.ExportReviewed with null state (new empty fictional government, revision zero) and null build status. No policy edit or sibling execution. Order W, WC, WE, WCE, WC, WCE, WE, W. Removing E withdrew eligibility while preserving C. Restoring E recovered identical bytes. Removing C retained the E bundle. Eight distinct destinations. On separate copies ran `python -B scripts/engineering.py --data .artifacts/NAME` with --check-selection for both combined exports. Matched each repeated file inventory including Engineering. The Engineering digests below reflect the implementation before the tracker exit, when 7.4 was the last verified phase.

| Slots | Files | Manifest SHA-256 | Export tree SHA-256 | Engineering SHA-256 | Local comparison receipt SHA-256 |
|---|---:|---|---|---|---|
| w | 104 | 18016ea6ac79f8d867a312c93f70c687b877e613e306029f8a6546fe93a50e03 | 12d0ed75d92f5760a9999ce88632c6a418ab60632716dd4646f0a94e9beb8e2e | cdec498053e802bbfd9b5ae4314f8545d21239d8ae00654b9b4fc82a0d8575eb | 9c6b1e371596806b9e433b6d558a1591e913c435408c6d6d53aa51fbfcde0a83 |
| wc | 217 | 855947a9dfb9a20d60813a5bc485868700ea53e4c4a3bd75663912bcf96c6c7c | fd965c89e5ca10819c668b8e225382796dd6fa6bb548bacc4a1b5173edc2b5fc | 124123f5c589cf3dac5bee123f3ba212e80154b07dd03538abfd8cb5a51f8f90 | dd55d20897cc1b6048a42772f0851dd9e35c077ae9a6b823c363244e7be86eaa |
| we | 105 | 283125f3f025616702d996f0c22c5d73c0f77dd6e76c097ed3235cd097417e4c | cf55addd454c861d7eb85e113c817322776c14c2028a7ce455fe120e0f48770b | 57f2fd88380a745c9a86d1582e2761fc6f7d773da539fe0c7fc376fbc4db898f | e5c7d2bd7556404c7dc6e342aef853d4f78dff8728250047c50341aff2e3fbb7 |
| wce | 218 | b03a9748271e9dc03b5a8f7d255bba079b117703e488286d89c996d310f9c196 | 8bae410d62143c56c1b8c69e092ecc9c32b81cf7f16d8e68cb6a971417cf7135 | fe32828b0a88193fcc79eca5e47f679481bba172d4610206a110b3aaef6b488e | edf5a6af72b5d6d1a240993b6dd82aa8099e9f936bc3d5e9dadac7cf2520d895 |

Tree digest hashes compact sorted JSON mapping relative slash paths to raw SHA-256. Receipt hashes compact sorted JSON with publication (publicationId), files (count), tree, government (same method over government/ paths), manifest, engineering, content (engineering-content.json), bundle and editorial (selected digests or null). These are local comparisons only. Government e14b1f79321de57e660ff667fdb4f44ee14ad8b1fe8a71faab1c8bf14bd32c22 across every export. Editorial 42cf67a2fb068d63c37a3d18eacef285aa19cefde268e05e09601996b3518abc and research bcc4db7c20d6b78bf599464bbff36a85bb4cb51938e94b3d282c9fd1fe058cc4 wherever selected.

A post-documentation sandbox repeat encountered WinError 5 creating hard links in both test_limits_and_links cases. Repeating unchanged with native host permissions passed all 38 tests. A fresh combined Engineering check with --check-selection reported implemented and compatibilityReport 7.5. No failed local gate remains. Restore matched shell and data together. Offline files cannot be recalled. Reject any incompatible local installation, retain originals, review private copies within seven days and use new storage for a retry. No release decision, independent rights review, hosted receipt, workflow, deployment, production action or 7.6 implementation. Prior operator and human obligations remain open.
