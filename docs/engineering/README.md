# Engineering evidence v1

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

For a quick preview, build Release and export with `--engineering v1`, then omit `--receipts` to generate an inventory without a local verification claim. Start-Portal.ps1 uses the latest workspace receipt with -EngineeringReceipts. Use this switch only for a trusted private workspace. Run with a clean output directory when changing candidates. Publish-Release.ps1 runs verification before assembling the local archive. CI and Pages use `--ci` with a clean GitHub checkout, matching SHA, successful fresh run and reference content. Pages retains the separate canonical verification and permissions. This job does not read other workflow runs or confer deployment authority.

For the optional browser step, stage a local Pages rehearsal at `.artifacts/engineering-site/wwwroot` with the /World.GOV/ base, identical 404 shell and matching or absent compressed variants. Run `python -B scripts/engineering.py --browser ABSOLUTE_CHROMIUM_EXECUTABLE` with Node 22 and a trusted local browser, then repeat generation with `--receipts`. This checks the published client on loopback. The receipt binds to the exact canonical projection before adding the browser result. Reassemble static assets after finalization. Do not reuse stale compressed files.

## Source and measurement scope

The first bold Revision entry in [the tracker](../specifications/implementation-tracker.md) identifies development. A report filename supplies a link only. Git HEAD, porcelain dirtiness and a SHA-256 fingerprint distinguish worktrees. The fingerprint includes inventory paths and raw input hashes, status and changed tracked files plus untracked authored inputs in the selection scopes. It is local evidence, sensitive to checkout line endings. Commit links from dirty worktrees lead to the base. Source measurement uses the export UTC clock. Set SOURCE_DATE_EPOCH for repeatable exports with identical inputs. Verification uses actual UTC completion time.

Read solution C# project paths, literal ProjectReference entries and physical files under the nearest project directory. This is a source inventory, not evaluated MSBuild output. The tests directory and IsTestProject identify test projects. Count C#, Razor, CSS, JS/MJS, Python and PowerShell under src, tests and scripts. Test-prefixed scripts count as tests. Production includes supporting tools. Comments and blank lines count. Exclude generated suffixes and headers, dependencies, caches, bin, obj, data, model and checkpoint directories. Count Markdown bytes under docs, ADR Markdown files in docs/architecture and *.schema.json files under schemas separately. MCP counts use the built reference workspace and draft declarations, without a profile override. Profile-only tools are outside this scope.

## Resolved inputs

Pass the usual reviewed --content-root and --content-sha256 pair, enabled pack pair or locked content profiles export options with `--engineering v1`. Use a fresh direct child of .artifacts, for example `--output .artifacts/selected`, and finalize with `python -B scripts/engineering.py --data .artifacts/selected`. Preserve the existing review and output restrictions. Copy only an authorized complete projection to a preview. The engine's fixed editorial-v1 compatibility rules, including format 2 incident schema support, remain in [PackManifest](../../src/World.GOV.Tooling/PackManifest.cs).

Counts come from one validated catalog. Each incident and registered source ID contributes once. Relationships are historical graph edges including inline links. Translations count incident locale entries. Satire and developer figures count incidents with each view, including combined v1. The external DE subset uses manifest ownership and registry country. It is already included in totals. Selection digest means the selected editorial inventory, installed descriptor or exact profile lock respectively. The external version comes from those same selected bytes. Reference has no implicit installed packs. An override may be an unreviewed development candidate. No proposal directory, synthetic benchmark, state, sibling checkout or remote is scanned.

Experiments remains optional. A reviewed aggregate research record can describe a commit, observation date, production and test lines, definitions, verified experiments, published results, replays and simulation contract versions. Without admission these remain unavailable. No lab loader, draft reader or simulator is part of this phase.

## Wire contract, trust and freshness

The optional export summary `engineering-content.json` binds to the existing publicationId after hashing. The final `data/engineering-v1.json` is a closed UTF-8 object with format 1, source, measured UTC, projects, languages, documentation, decisions, schemas, MCP pair, public versions, content, optional research, attempt, previous, browser, history, benchmarks and report revisions. The Python [schema definitions](../../scripts/engineering_contract.py) drive validation. Regenerate the embedded schema after an intentional contract change with

```sh
python -B -c "import sys,json,pathlib; sys.path.insert(0,'scripts'); import engineering_contract as c; pathlib.Path('docs/engineering/schema-v1.json').write_bytes((json.dumps(c.schema,indent=2)+chr(10)).encode())"
```

Only the Engineering route reads the final response, with a fresh query because checks may change within a catalog generation. The reader caps it at 64 KiB, depth 12, rejects unknown and duplicate keys, validates the built-in schema and checks the publication ID. Project links have fixed origin and constrained relative paths. Additional Danish labels live in the Web engineering locale catalog to preserve production catalog pins. English keys supply fallback. Existing translated roles and flows continue through PortalDataService.

Keep .artifacts/engineering private to the trusted runner. Never import receipts from downloads, pull request artifacts, content packs or other machines. Each run replaces attempt.json and only successful runs replace verified.json. An unsuccessful attempt takes precedence over retained success. Match revision, HEAD, dirtiness and fingerprint for freshness. Different sources retain their original labels and require renewed verification. Missing stages stay null. Per-suite pass, fail and skip counters must agree with individual results and discovered test projects. MCP process passes are a subset. Never sum OS runs. Coverage and deployment are unknown. A failed gate cannot refresh a live static site.

Review historical verification, benchmark and research aggregates separately. Add only schema-conforming numeric and identifier fields under an allowed filename in this directory, check the underlying evidence and provenance independently, then review the admission list change together with the record. Digests cover UTF-8 JSON with two-space indentation in record order, LF and one final newline. The trusted checkout and review authorize inputs. A digest only detects substitution. No arbitrary URL, file path, environment dump, log or command is accepted. Require ordinary local paths, no links and no concurrent writers.

[Original numeric evidence](../specifications/revision-5.17-baseline.json) and [original inventory](original-inventory.cs.txt) remain available. The [archived benchmark](benchmark-5.16.json) also includes rounded load times, graph edges and verified file counts from the retained workload. Benchmark format 1 is independently admitted, newest first. Each profile, seed, source, workload and environment is shown separately. No speedup is inferred. Reproduce costly runs separately per [development guidance](../development.md) and review fixture identity, output and resource limits before admission.
