# Engineering evidence v1

[Engineering maintenance audit and refresh rules](portal-maintenance.md) · 28 December 2026

[Trusted editorial operations](../ecosystem-release.md) use the observed main head, selected revision, inventory and generated lock in manifest.json. The development profile identifies the composition mechanism. The trusted selection identifies its publication authority. Compare the publication ID with the separate Pages action result. The preparation notes below predate activation.

## Revision 6.8.2 dashboard

The dashboard separates the last attempted checks, last successful checks by channel, and archived observations. Source match compares the entire source identity. A green build establishes only the build result. Missing counters have no denominator. Stale results stay in detail and drop out of the current metric cards. Pending means that a stage has no completed outcome. A failed prerequisite can make a later stage inapplicable. Repository selection describes participation, independent of whether somebody has an adjacent checkout. Each source bar uses the same scale from zero to the total production and test lines. Numbers are available alongside the bars.

The [extended schema](schema-v1.json) keeps the original required properties and allows a closed set of additions. The legacy runtime field accepts null. Old responses still work with the new reader. An older strict reader can fall back to the architecture links with an extended response. Deploy matching client and data together. Keep the 64 KiB response and 12-level reader limits. The content publication ID excludes the post-export projection. Browser and coverage details inherit the enclosing publication and run identities respectively.

### Toolchain and test coverage

SDK comes from dotnet --version. The old collector read the Host entry from dotnet --info. A 10.0.405 SDK paired with an 11.0.0 CLI host says nothing conclusive about the runtime executing tests. New runs capture System.Environment.Version and TargetFramework inside the Web build via [MSBuild](../../scripts/Engineering.targets). Each suite records the executing test host version in [TRX output](../../tests/RuntimeObservation.cs). The machine architecture and logical processors describe the collector host. Neither observation establishes the browser's WebAssembly runtime.

The existing Microsoft.NET.Test.Sdk 18.12.0 supplies the Microsoft Code Coverage collector. The [run settings](../../scripts/engineering.runsettings) restrict instrumentation to named production assemblies loaded by the two test hosts. Exclude test assemblies, build directories, generated filename suffixes, native instrumentation and child processes. Razor sequence points can contribute. MCP subprocess tests count toward the test result but their subprocess execution contributes no coverage. Only modules with measurable points are listed. No extrapolation to unobserved modules, browser execution, scripts or physical source lines.

Read fresh Cobertura attachments once, ignoring TRX copies. Accept the merged report or disjoint suite reports. Count each file and line once per module, covered if any class line has positive hits. Sum taken and measurable branch arms from class-line condition counts, excluding method duplicates. Reject repeated modules and inconsistent totals. Divide summed counts and round the display to one decimal. The total can differ from a tool's sequence-point totals. A zero denominator is inapplicable. Time is the UTC completion of the verification containing this measurement. No percentage threshold. Keep raw XML and TRX private and transient.

### Browser and Pages

Both existing workflows run the [pinned Linux browser](../../scripts/verify-engineering-browser.sh) after staging the Pages shell and before upload. The script checks the Google Chrome for Testing archive SHA-256 before extraction and uses pinned Node with Chromium's private debugging pipe. There are no npm installs. Recheck the archive digest and review a new version together. The job step has 13 minutes including download and two five-minute probes. The project-site base is /World.GOV/. A different base requires review.

For a local equivalent use a trusted Chromium executable and a fresh dotnet publish output in .artifacts/web. Apply the workflow's base rewrite, remove obsolete compressed index variants and copy index.html to 404.html. Then run

```sh
python -B scripts/engineering.py --browser ABSOLUTE_CHROMIUM_EXECUTABLE --finalize-site .artifacts/web/wwwroot
```

The first probe checks the candidate. A successful result binds to the canonical evidence digest and the locally served publication. Replace the staged response, remove its obsolete compressed variants, then verify the finalized bytes again. A failure stops upload. Use a fresh candidate for a retry. The static URL count covers distinct same-origin asset response paths during the normal Engineering journeys. It excludes intentional recovery probes. The checks include localized navigation labels, offline keyboard expansion, accessibility tree, responsive overflow, JS exceptions and console errors. This is one Chromium engine with emulated sizes. Physical devices, spoken assistive technology and other engines need separate checks.

Pages records a link to the generating run and attempt. Inspect the artifact upload step, deployment action and post-action job summary there. The summary records repository, source SHA, publication ID, run, attempt, environment, UTC observation time and actual action outcome. Skipped, interrupted or absent observations establish no success. Rerunning only the deploy job can create a later attempt. Review that attempt separately. No independent live URL probe or deployment ID is assumed. The page makes no GitHub request for status. A reviewer can admit one deployment-N.N.json summary from that exact repository and workflow after checking the matching upload, SHA, attempt, environment and result. It remains a separately labelled archive even when IDs coincide. Failed builds cannot refresh a previously deployed site. No additional deployment is needed.

The workflow inventory counts literal external uses references in tracked workflow YAML ending in .yml, excluding local calls. A 40-character lowercase hexadecimal ref counts as pinned. This is a source check only. No dependency audit or general security assurance follows from it.

### Chromium startup and diagnostics

The shared step requires non-root Linux x64 and a private writable temporary directory. It uses Node 24.22.3 from the image when present or verifies the pinned official Linux archive. Chrome for Testing 159.0.8154.59 keeps its existing SHA-256. Check both pins when updating. Missing shared objects, a mismatched version or a failed startup stop the gate. Run `node --test scripts/Test-BrowserPipe.mjs` locally with Node 22 or 24 for the transport regressions. Simulated failures there exercise the diagnostic paths.

On Ubuntu with restricted unprivileged user namespaces the downloaded shell can exit before the first CDP response. Follow [Chromium’s AppArmor guidance](https://chromium.googlesource.com/chromium/src/+/main/docs/security/apparmor-userns-restrictions.md). Only an ephemeral GitHub-hosted Linux VM with the restriction active uses the temporary exception. The step rechecks the digest on a root-owned archive, extracts into a unique root-owned directory and loads an in-memory profile for that exact executable. The rule grants user namespace creation so Chromium can sandbox its renderers. Only staging, the profile and cleanup need non-interactive sudo. No sysctl or on-disk policy is edited. Other restricted hosts must supply a trusted sandbox-compatible browser through the local procedure. Never turn off the sandbox to obtain a pass.

The launch uses a new private profile and debugging pipes. Browser.getVersion must reply within 15 seconds before target creation. A process exit, pipe error, malformed frame or unexpected EOF rejects pending and subsequent commands. Stderr is drained continuously. Only fixed diagnostic labels from the first 8 KiB plus stage, exit and signal are reported. Look for sandbox, dependency and profile errors before investigating rendering. The 285-second internal deadline reserves teardown time inside each existing 300-second probe. Passing JSON follows a close acknowledgment, zero exit and profile cleanup. The Python collector verifies exit status and the expected browser version before accepting a result. A failed verification requires a fresh candidate.

### Review and retention

Use `python -B scripts/engineering.py --inventory FULL_SHA` to print a reconstruction from a trusted local commit. The collector reads bounded Git blobs without checkout, build or historical execution. Review inventory-N.N.json and its digest together. Commit UTC labels this inventory. Optional MCP, profile, content and coverage aggregates require separate evidence on that exact source and selection. Never derive test or benchmark results from Git. Compare matching scopes only. The 6.8.1 verification was transcribed from its [original report](../specifications/revision-6.8.1-implementation.md) using the stated dirty base and fingerprint. Keep the 5.16 records intact. Require UTC time, validation, provenance and any dirty fingerprint for new archived verifications.

At most 49 admitted records overall, 12 inventory points, 32 verifications, 16 benchmarks, one research aggregate and one deployment observation. Records are sorted newest first by observation time or date, using deterministic filename or commit ordering for ties. Rotate reviewed entries before hitting any limit. Preserve original reports and the 5.16 baseline. No CI artifact crawl, history fetch or automatic admission.

For a deliberate benchmark in a stationary, freshly built Release checkout run `python -B scripts/engineering.py --benchmark minimal --seed 682 --report 6.8.2`. Use a free seed in a fresh fixture directory. The minimal synthetic reference has two countries and ten incidents. Use large only in a separately authorized resource window. Generation and measurement have 600 and 1200 second limits. The existing CLI produces first-process and warm passes, rounded stage milliseconds, peak process working set (cumulative high-water mark), bytes, files and graph edges. Review the printed projection against the local fixture, environment and report before admission. Keep raw outputs private and clean up spent fixtures under local retention procedures. Never infer speedup across unlike workloads.


[Decision](../architecture/ADR-039-engineering-evidence.md) · [Wire schema](schema-v1.json) · [Generator](../../scripts/engineering.py) · [Admission list](admission.json)

## Generate from a trusted checkout

Use a stationary, reviewed engine checkout with Git, SDK 10 and Python 3.11 or later. No pip dependencies. Normal engine builds need only .NET. Cached NuGet dependencies suffice offline. From the repository root run

```sh
dotnet restore World.GOV.sln
python -B scripts/test_engineering.py
python -B scripts/engineering.py --verify
dotnet run --project src/World.GOV.Cli -c Release --no-build -- export --output src/World.GOV.Web/wwwroot/data --build-status succeeded --engineering v1
python -B scripts/engineering.py --receipts
```

Stop the publication sequence on any failed command. Only supply succeeded after a successful build. Verification runs the Release build without restoring, a full no-build test run into a fresh private TRX directory and authored validation. A failing run returns nonzero. Its reduced attempt remains inspectable with `--receipts` against a compatible local export. Never publish a failed candidate. Raw reports are transient.

After generation, open the Engineering route through the local portal. Use `pwsh -File scripts/Start-Portal.ps1 -EngineeringReceipts` for a matching verified workspace. The plain preview omits verification. Any changed input requires fresh verification. For a local run without coverage use `python -B scripts/engineering.py --verify --without-coverage` in place of the verifier above. CI rejects this option. Browser verification remains separate.

For a quick preview, build Release and export with `--engineering v1`, then omit `--receipts` to generate an inventory without a local verification claim. Start-Portal.ps1 uses the latest workspace receipt with -EngineeringReceipts. Use this switch only for a trusted private workspace. Run with a clean output directory when changing candidates. Publish-Release.ps1 runs verification before assembling the local archive. CI and Pages use `--ci` with a clean GitHub checkout, matching SHA, successful fresh run and reference content. Pages retains the separate canonical verification and permissions. This job does not read other workflow runs or confer deployment authority.

For the optional browser step, stage a local Pages rehearsal at `.artifacts/engineering-site/wwwroot` with the /World.GOV/ base, identical 404 shell and matching or absent compressed variants. Run `python -B scripts/engineering.py --browser ABSOLUTE_CHROMIUM_EXECUTABLE` with Node 22 and a trusted local browser, then repeat generation with `--receipts`. This checks the published client on loopback. The receipt binds to the exact canonical projection before adding the browser result. Reassemble static assets after finalization. Do not reuse stale compressed files.

## Source and measurement scope

The first bold Revision entry in [the tracker](../specifications/implementation-tracker.md) identifies development. For a series heading, the last explicit numeric verification link on that entry identifies the development baseline. Never scan past the entry to find an older dotted heading. A report filename supplies a link only. Git HEAD, porcelain dirtiness and a SHA-256 fingerprint distinguish worktrees. The fingerprint includes all checkout inventory paths, raw input hashes and Git status. It is local evidence, sensitive to checkout line endings. Commit links from dirty worktrees lead to the base. Source measurement uses the export UTC clock. Set SOURCE_DATE_EPOCH for repeatable exports with identical inputs. Verification uses actual UTC completion time.

### Checkout accounting

Run `python -B scripts/engineering.py --audit` in the engine root for an inventory without a build or verification claim. The same accounting runs during `--verify`. Inspect the private `.artifacts/engineering/inventory.json` locally. Its sorted rows carry a repository-relative path, category, language or file type, physical lines where measurable, raw bytes and solution project where applicable. The header records the source identity and method. Repeating on identical files and status produces identical bytes. Never upload this ledger. Only aggregate counts go into the public inventory. The existing project links use constrained repository-relative paths.

Method **checkout-2** enumerates existing tracked and nonignored untracked engine files from Git, once per path. It reads no sibling repository or Git history. The size is the sum of checkout file bytes, excluding Git storage and ignored output. A clean checkout is required for CI. Keep under 12,000 Git path entries, 8 MiB per file, 96 MiB of inputs and an 8 MiB private ledger. Ordinary file, link and identity checks apply. The final public response remains capped at 64 KiB.

Classification follows [the collector](../../scripts/engineering.py). Dependency directories, generated directories, minified files, known generated suffixes and comment markers take precedence. The Web publication data path is excluded from source. Authored folders named Data or Models remain eligible. Physical lines include comments and blanks using UTF-8 with optional BOM and splitlines. Binary files contribute bytes and file counts. An unknown extension falls outside source. The categories are exclusive.

- Production covers recognized source under src. Tests include test projects, tests and test-prefixed scripts or scripts under tests directories. The nearest solution project directory owns its eligible files. Shared files such as tests/RuntimeObservation.cs count once outside both test projects even when compiled into both.
- Recognized extensions include C#, Razor, HTML, CSS, JS/MJS/CJS/JSX, TypeScript variants, Python, PowerShell, shell, Windows batch, SCSS, F#, Visual Basic and SQL. TypeScript declaration files are contracts. The language chart includes only observed production and test files. The full width is all production plus all test lines. Each segment uses that same denominator. Rounded percentages can differ from 100 in sum.
- Build scripts, workflow YAML, MSBuild targets, the root launcher and geography/build-reference.mjs belong to automation. The examples, samples and templates have their own category outside the language comparison. Solution and project definitions are counted separately.
- Configuration, documentation, contracts, historical data, fictional simulation data and static assets remain separate. The independent documentation indicator covers only Markdown under docs. The engine schema indicator counts *.schema.json under schemas. The contracts category also includes the Engineering schema. These indicators describe subsets and should never be added to repository totals.
- The optional finalized browser stage measures the uncompressed staged site separately. It counts files and bytes excluding .br, .gz and the changing engineering-v1.json. Use an empty target directory on every site assembly to avoid stale files. A staged artifact says nothing about whether Pages deployed it.

**Legacy reconstruction** keeps the original src, tests and scripts scopes, C#, Razor, CSS, JS/MJS, Python and PowerShell extensions, original exclusions and supporting scripts as production. The three admitted Git points use that method. Do not compare them with checkout-2 or recompute them silently. Unextended v1 responses omit file counts. Current MCP counts use the built reference workspace and draft declarations without a profile override.

## Resolved inputs

Pass the usual reviewed --content-root and --content-sha256 pair, enabled pack pair or locked content profiles export options with `--engineering v1`. Use a fresh direct child of .artifacts, for example `--output .artifacts/selected`, and finalize with `python -B scripts/engineering.py --data .artifacts/selected`. Preserve the existing review and output restrictions. Copy only an authorized complete projection to a preview. The engine's fixed editorial-v1 compatibility rules, including format 2 incident schema support, remain in [PackManifest](../../src/World.GOV.Tooling/PackManifest.cs).

Counts come from one validated catalog. Each incident and registered source ID contributes once. Relationships are historical graph edges including inline links. Translations count incident locale entries. Satire and developer figures count incidents with each view, including combined v1. The external subset counts files supplied by the German overlay and Danish additions, including the corresponding registry entries. It is already included in totals. Selection digest means the selected editorial inventory, installed descriptor or exact profile lock respectively. The external version comes from those same selected bytes. Reference has no implicit installed packs. An override may be an unreviewed development candidate. No proposal directory, synthetic benchmark, state, sibling checkout or remote is scanned.

Experiments remains optional. A reviewed aggregate research record can describe a commit, observation date, production and test lines, definitions, verified experiments, published results, replays and simulation contract versions. Without admission the dashboard marks the laboratory as planned. No lab loader, draft reader or simulator is part of this phase.

## Wire contract, trust and freshness

The optional export summary `engineering-content.json` binds to the existing publicationId after hashing. The final `data/engineering-v1.json` is a closed UTF-8 object with format 1, source, measured UTC, projects, languages, documentation, decisions, schemas, MCP pair, public versions, content, optional research, attempt, previous, browser, history, benchmarks and report revisions. The Python [schema definitions](../../scripts/engineering_contract.py) drive validation. Regenerate the embedded schema after an intentional contract change with

```sh
python -B -c "import sys,json,pathlib; sys.path.insert(0,'scripts'); import engineering_contract as c; pathlib.Path('docs/engineering/schema-v1.json').write_bytes((json.dumps(c.schema,indent=2)+chr(10)).encode())"
```

Only the Engineering route reads the final response, with a fresh query because checks may change within a catalog generation. The reader caps it at 64 KiB, depth 12, rejects unknown and duplicate keys, validates the built-in schema and checks the publication ID. Project links have fixed origin and constrained relative paths. Additional Danish labels live in the Web engineering locale catalog to preserve production catalog pins. English keys supply fallback. Existing translated roles and flows continue through PortalDataService.

Keep .artifacts/engineering private to the trusted runner. Never import receipts from downloads, pull request artifacts, content packs or other machines. Each run replaces attempt.json and only successful runs replace verified.json. An unsuccessful attempt takes precedence over retained success. Match revision, HEAD, dirtiness and fingerprint for freshness. Different sources retain their original labels and require renewed verification. Missing stages stay null. Per-suite pass, fail and skip counters must agree with individual results and discovered test projects. MCP process passes are a subset. Never sum OS runs. Coverage and Pages observations follow the separate procedures above. A failed gate cannot refresh a live static site.

Review historical verification, benchmark and research aggregates separately. Add only schema-conforming numeric and identifier fields under an allowed filename in this directory, check the underlying evidence and provenance independently, then review the admission list change together with the record. Digests cover UTF-8 JSON with two-space indentation in record order, LF and one final newline. The trusted checkout and review authorize inputs. A digest only detects substitution. No arbitrary URL, file path, environment dump, log or command is accepted. Require ordinary local paths, no links and no concurrent writers.

[Original numeric evidence](../specifications/revision-5.17-baseline.json) and [original inventory](original-inventory.cs.txt) remain available. The [archived benchmark](benchmark-5.16.json) also includes rounded load times, graph edges and verified file counts from the retained workload. Benchmark format 1 is independently admitted, newest first. Each profile, seed, source, workload and environment is shown separately. No speedup is inferred. Reproduce costly runs separately per [development guidance](../development.md) and review fixture identity, output and resource limits before admission.

### Revision 6.21 selection evidence

The [optional rehearsal](../development.md#ecosystem-rehearsal) records a measured UTC time, whole engine identity, CLI digest, descriptor, plan, lock, registered study inputs, exact compact artifact and per-output inventories. The manifest clock can be deliberately fixed. Use the receipt clock for the execution date. A publication ID alone cannot distinguish two selectors producing identical public records. Preserve both the lock digest and the complete inventory.

The portal distinguishes advertised static research from separately admitted source observations. The latter remain absent until independently reviewed. Do not copy candidate measurements into admission.json. Current sibling inventories and scope are recorded in the [implementation report](../specifications/revision-6.21-implementation.md). CI refuses a preview manifest or remaining research data including compressed variants.

### Revision 6.23

The export manifest supplies signed selection metadata to the same Engineering view as the publication-bound evidence. The browser counts current locale keys directly. Local selections and registered measurements remain separate. A missing review means no reviewed selection. CI and Pages compare the decision SHA, expiry, revocation, lock and exact research bytes against the trusted selection and reject residual variants. A completed delivery still requires a matching Pages receipt. See [release operations](../ecosystem-release.md).

### Editorial preparation

19 December 2026, private observation only. [Review and operator steps](../ecosystem-release.md#content-only-queue). The three clean local heads matched GitHub main at inspection. These checks predate the runbook edits and confer no approval on future files.

| Repository | Main at inspection | Hosted evidence |
|---|---|---|
| World.GOV | `8472a318628f08a34212a1a49f7267e6918cae70` | [CI](https://github.com/Razorsixfive/World.GOV/actions/runs/50482371312), [compatibility](https://github.com/Razorsixfive/World.GOV/actions/runs/50482371381/job/155767010321) and [existing Pages run](https://github.com/Razorsixfive/World.GOV/actions/runs/50482371331) succeeded with empty selection |
| World.GOV.Content | `20beaf1b9805bbd15d158b3b17ba4f610a9cc92d` | [Validation](https://github.com/Razorsixfive/World.GOV.Content/actions/runs/50482363211/job/155766985829) reported 2 countries, 42 incidents and 51 sources |
| World.GOV.Experiments | `04f08f8ee3898e1821f1e85d8a25cab008c6b7a1` | [Projection and Laboratory](https://github.com/Razorsixfive/World.GOV.Experiments/actions/runs/50482356274) succeeded. Research remains unselected |

Hosted job logs confirmed both sibling workflows use `580a9af603e27126b0be1404643a2b6e8e70ac50`. The current engine matrix consumes Content `3c9a496cece8ff19385bf8d673c664ca80c33c00` and study `028086d0986f8a152375e8a0e315ec92b7da1b2e`. Selected paths matched the later heads. Anonymous downloads matched every pinned editorial file. Git comparison with 1.0.0 found 34 additions under countries and no edits to the eleven German files. The engine retains Denmark.NET and the reference catalog.

Git LF reproduction used the [detached inputs](../../scripts/candidate624) and the [expanded rehearsal](../ecosystem-release.md#rehearse-locally). Inventory SHA-256 `2314fa67e6476b3ec78ebe706768b2f7dd24dea128d66ea76657c8a0937fcb65`. The descriptor and plan matched the [recorded hashes](../specifications/revision-6.24-implementation.md#content-review-dossier). Fresh resolution reproduced `8289e199c9e949db1ca5954184edc671c238f223ad7d27e209630d6e325e7ce8`. This lock still contains pending rights. The four-way private matrix passed, including repeated trees, negative controls and research removal. Disposable signed tests use offline transport. No production decision was signed.

For the stateful comparison use SOURCE_DATE_EPOCH=1796299200, no hosted repository metadata, Release build status succeeded and a verified state copy. Run ecosystem export with empty slots, locked development profile export with Engineering v1, then repeat both in fresh directories. Compare files before generating local Engineering evidence. All four passed government verify-publication against revision 106 (87 cases, 158 reports) pulled from government-state `4596b32546b628da504549396c8b2c7c4ea668cd`. Local snapshot SHA-256 stayed `93116f58e60e69b35857d5a7fdaf074bb9f2b5c4c9c3d5721cd7436d69a50e2e`. Always pull fresh state for delivery.

| Private result | Files | Publication ID |
|---|---:|---|
| Reference and withdrawal | 530 | `f4c11e20a31352083dfff79a5584f9db6e592ac324c137c13f4b7b33d7523ae5` |
| Locked preview and restoration | 579 | `3cc087d3fa56adb732d5f3bad07e3d0c5a8415aac04770cc460af608091c602d` |

Each pair matched by relative path and raw file hash. Manifest, API, Studio and Engineering publication IDs agreed. No research dataset was present. Baseline records survived in both country lists, search, standards, sources and public incident API. The two countries went from 22 to 42 incidents, 48 to 51 sources, 15 to 25 standards and 19 to 39 links. The overlay supplies 25 incidents and 13 sources including the German baseline. There are 41 translated incidents. MCP exposed 18 tools, resolved the three new sources and returned zero validation errors or warnings. DK had 27 incidents and 39 sources, DE 15 and 12. Each had two postmortems. Both site catalogs had 1,870 strings.

Both local Release builds (working checkout and Git LF) completed without warnings or errors. Each fixture-enabled suite passed 482 application and 17 analyzer tests without skips. Reference validation passed twice. All 26 Engineering and seven recovery Python tests passed. The CLI accepts the overlay for validation and export. Ordinary country and incident commands remain reference-only. The locked MCP process adds get_content_profile to the 17 default tools. Neither country's missing-source or unresolved-relationship query returned findings. These checks cover references, not source truth.

The Engineering production guard accepted the two empty selections and rejected both unsigned expanded outputs as expected. The dashboard test failed on the unmeasured shell because engineering-v1.json was absent. A separate local measurement retained the publication ID and added only that file. The Engineering browser test on that copy reported zero errors across both languages and 15 viewports. No hosted receipt was created locally.

The trimmed Release shell used /World.GOV/, matching index and 404 files, and no stale compressed index. Edge exited before connecting. Chrome for Testing 142 completed the canonical Pages harness with zero reported failures, 60 route samples per language and 15 viewport sizes. The dark audit covered 78 routes in each language at 375, 768 and 1280 pixels without overflow, including the expanded filter, incident titles, fictional standards and a separate partial French fallback check. The navigation test covered 17 viewport sizes per language. Theme changes, Studio draft save and restore, historical proposals and 22 bilingual proposal round trips passed. Parallel browser modes shared flags, so only mode-specific results were used. This is local Chromium evidence only.

**Delivery hold.** GitHub reported all three main branches unprotected. Pages used Actions with a main branch policy and no required reviewer listed. The government automation, website publication, fork registry, repository observation and GitHub write flags were true. No preview flag appeared in the repository variable list. No settings were changed. Verify independent protections before pushing. The signed export, admission checks, deployment receipt and live verification must be repeated for the final authorized bytes.
