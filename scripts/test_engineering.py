"""Offline contract, admission and discovery regressions."""
import json
import os
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

import engineering as e


class EvidenceTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory(dir=".")
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name).resolve().relative_to(Path.cwd())

    def test_trusted_selection_matches_discovery_and_verified_lock(self):
        repo = "Razorsixfive/World.GOV.Content"
        config = dict(repository=repo, branch="main", pin=None)
        policy = dict(content=None, trustedEditorial=config, research=None)
        content = dict(publicationId="site", profile="development", selectionDigest="a"*64, externalVersion="2.0.1")
        pack = dict(repository=repo, version="2.0.1", revision="b"*40, observed="b"*40,
                    lockSha256="a"*64, sha256="c"*64, discovery="main")
        manifest = dict(publicationId="site", editorial=pack, datasets=[])
        with patch.object(e, "load", side_effect=lambda path: policy if path.name == "selection.json" else content):
            e.require_no_preview(self.root, manifest)
            pack["revision"] = "d"*40
            with self.assertRaises(ValueError):
                e.require_no_preview(self.root, manifest)
            config["pin"] = pack["revision"]
            pack["discovery"] = "pinned"
            e.require_no_preview(self.root, manifest)
            pack["lockSha256"] = "e"*64
            with self.assertRaises(ValueError):
                e.require_no_preview(self.root, manifest)

    def test_trusted_research_recovery_and_withdrawal(self):
        config = dict(repository="Razorsixfive/World.GOV.Experiments", branch="main", pin=None)
        policy = dict(content=None, trustedResearch=config, research=None)
        content = dict(publicationId="site", profile="reference", selectionDigest=None, externalVersion=None)
        source = e.encode(dict(format=1, packs=[]))
        bundle = e.encode(dict(manifest=e.base64.b64encode(source).decode(), artifacts=[]))
        path = self.root / "research-index-v1.json"
        path.write_bytes(bundle)
        pack = dict(repository=config["repository"], version="research-index-v1", discovery="main",
                    revision="a"*40, observed="a"*40, sha256=e.hashlib.sha256(bundle).hexdigest(),
                    lockSha256=e.hashlib.sha256(source).hexdigest())
        site = dict(publicationId="site", research=pack, datasets=[path.name])
        with patch.object(e, "load", side_effect=lambda p: policy if p.name == "selection.json" else content):
            e.require_no_preview(self.root, site)
            pack["observed"] = "b"*40
            with self.assertRaises(ValueError):
                e.require_no_preview(self.root, site)
            pack["discovery"] = "pinned"
            config["pin"] = pack["revision"]
            e.require_no_preview(self.root, site)
            path.write_bytes(bundle + b" ")
            with self.assertRaises(ValueError):
                e.require_no_preview(self.root, site)
            policy["trustedResearch"] = None
            withdrawn = dict(publicationId="site", datasets=[])
            with self.assertRaises(ValueError):
                e.require_no_preview(self.root, withdrawn)
            path.unlink()
            e.require_no_preview(self.root, withdrawn)

    def test_ci_refuses_preview_and_unadvertised_research(self):
        policy = dict(content=None, research=None, revoked=[])
        content = dict(publicationId="site", profile="reference", selectionDigest=None, externalVersion=None)
        stub = patch.object(e, "load", side_effect=lambda path: policy if path.name == "selection.json" else content)
        stub.start()
        self.addCleanup(stub.stop)
        manifest = {"datasets": [], "publicationId": "site"}
        e.require_no_preview(self.root, manifest)
        with self.assertRaises(ValueError):
            e.require_no_preview(self.root, {"datasets": ["research-v1.json"], "publicationId": "site"})
        for suffix in ("", ".br", ".gz"):
            path = self.root / ("research-v1.json" + suffix)
            path.touch()
            with self.assertRaises(ValueError):
                e.require_no_preview(self.root, manifest)
            path.unlink()

    def test_ci_binds_editorial_decision_to_exact_publication_profile_and_lock(self):
        import hashlib

        summary = dict(repository="fixture", version="1.0.0", revision="fixture", sha256="inventory")
        decision = dict(summary, expires="2099-01-01T00:00:00Z", lockSha256="lock")
        approval = hashlib.sha256(e.encode(decision)).hexdigest()
        policy = dict(research=None, content=approval, revoked=[])
        content = dict(publicationId="site", profile="development", selectionDigest="lock", externalVersion="1.0.0")
        manifest = dict(publicationId="site", editorial=dict(summary, decisionSha256=approval), datasets=[])
        inputs = {"selection.json": policy, "content.json": decision, "engineering-content.json": content}
        with patch.object(e, "read", side_effect=lambda path: e.encode(inputs[path.name])):
            e.require_no_preview(self.root, manifest)
            for field in content:
                with self.subTest(field=field), patch.dict(content, {field: "changed"}), self.assertRaises(ValueError):
                    e.require_no_preview(self.root, manifest)
            policy["content"] = None
            del manifest["editorial"]
            with self.assertRaises(ValueError):
                e.require_no_preview(self.root, manifest)

    def test_selected_projection_checks_policy_bytes_and_compressed_siblings(self):
        import hashlib

        payload = self.root / "research-v1.json"
        payload.write_bytes(b"opaque")
        summary = dict(sha256=hashlib.sha256(b"opaque").hexdigest(), repository="fixture", version="1", revision="fixture")
        decision = dict(summary, expires="2099-01-01T00:00:00Z")
        approval = hashlib.sha256(e.encode(decision)).hexdigest()
        policy = dict(research=approval, content=None, revoked=[])
        (self.root / "engineering-content.json").write_bytes(e.encode(dict(
            publicationId="site", profile="reference", selectionDigest=None, externalVersion=None)))
        manifest = dict(publicationId="site", research=dict(summary, decisionSha256=approval), datasets=["research-v1.json"])
        original = e.read

        def inputs(path):
            if path.name == "selection.json":
                return e.encode(policy)
            if path.name == "research.json":
                return e.encode(decision)
            return original(path)

        with patch.object(e, "read", side_effect=inputs):
            e.require_no_preview(self.root, manifest)
            policy["revoked"].append(approval)
            with self.assertRaises(ValueError):
                e.require_no_preview(self.root, manifest)
            policy["revoked"].clear()
            payload.write_bytes(b"changed")
            with self.assertRaises(ValueError):
                e.require_no_preview(self.root, manifest)
            payload.write_bytes(b"opaque")
            (self.root / "research-v1.json.br").touch()
            with self.assertRaises(ValueError):
                e.require_no_preview(self.root, manifest)

    def test_public_razor_labels_use_the_catalog(self):
        # Catch plain labels that would be invisible to the T/E literal inventory.
        # The following are specific brand names and technical output, never a page exemption
        # for mixed public/technical routes.
        fixed = {
            "WG", "WORLD.GOV", "World.GOV", "WORLD.GOV / DENMARK.NET", "Clean code.",
            "Clean code. Broken politics.", "World.GOV · .NET · Blazor WebAssembly",
            "World.GOV.Content", "World.GOV.Experiments", "GitHub Pages", "SHA-256",
        }
        developer = {
            "HistoricalStateResult": {"Historical checkout", "Read-only projection from published historical records."},
            "BuildConsole": {"OPERATIONAL", "UNKNOWN", "SIMULATED CMD"},
            "Government": {"Canonical ID:"},
            "InstitutionalRegister": {
                "GovernmentRedTeam.Investigate · reference · administrative-closure · seed 4202 · 64 steps max · 1 path",
                "CASE-00001 · 2000 approved · 4500 spent · reporting baseline raised to 4500",
            },
        }
        label = e.re.compile(r'<(?:button|label|option|h[1-6]|a|p|summary|dt|legend|th|strong|small|span)\b'
                             r'[^<>\n]*>\s*([A-Za-z][^<>{}@\n]*)<')
        for folder in ("Pages", "Layout", "Components"):
            for path in (Path("src/World.GOV.Web") / folder).rglob("*.razor"):
                if path.stem == "DeveloperImplementation":
                    continue
                markup = path.read_text(encoding="utf-8-sig").split("@code {")[0]
                literals = {text.strip() for text in label.findall(markup)}
                self.assertFalse(literals - fixed - developer.get(path.stem, set()), str(path))

    def test_schema_matches_reader_and_danish_labels(self):
        self.assertEqual(e.wire.schema, e.load(e.REVIEW / "schema-v1.json"))
        page = Path("src/World.GOV.Web/Pages/Engineering.razor").read_text(encoding="utf8")
        labels = json.loads(e.read(Path("locales/da-DK.json"), 1048576))["strings"]
        self.assertFalse(set(e.re.findall(r'\bE\("([^"]+)"', page)) - labels.keys())

    def test_discovery_uses_solution_and_references(self):
        files = {"World.GOV.sln": b'Project("id") = "Example", "src\\Example\\Example.csproj", "id"',
                 "src/Example/Example.csproj": b'<Project><ProjectReference Include="../Other/Other.csproj"/></Project>',
                 "src/Example/File.cs": b"// authored\n\n",
                 "src/Example/Generator.cs": b"// <auto-generated/>"}
        project, = e.inventory(files)["projects"]
        self.assertEqual(("Example", ["Other"], 2), (project["name"], project["references"], project["lines"]))
        files["World.GOV.sln"] = files["World.GOV.sln"].replace(b"Example\\", b"..\\")
        with self.assertRaises(ValueError):
            e.projects(files)

    def test_roles_and_discovery(self):
        for ext, kind in {"cs": "CSharp", "razor": "Razor", "cshtml": "Razor", "html": "HTML",
                          "css": "CSS", "cjs": "JavaScript", "jsx": "JavaScript", "MJS": "JavaScript",
                          "ts": "TypeScript", "tsx": "TypeScript", "py": "Python", "psm1": "PowerShell",
                          "sh": "Shell", "cmd": "Batch"}.items():
            self.assertEqual(("Production", kind), e.classify("src/Example/Data/x." + ext, b"source", None))
        for category, paths in {
            "Tests": ["scripts/test_case.py", "scripts/Test-Portal.mjs", "tests/RuntimeObservation.cs"],
            "Automation": ["scripts/verify.sh", "geography/build-reference.mjs", ".github/workflows/ci.yml",
                           "Start World.GOV.cmd", "scripts/Engineering.targets"],
            "Configuration": ["src/app.config.ts", "src/settings.json", "locales/en-US.json"],
            "Historical": ["countries/example/incident.json"],
            "Assets": ["geography/x.geojson", "src/wwwroot/icon.svg"],
            "Projects": ["World.GOV.sln", "src/Web/Web.csproj"],
            "Documentation": ["docs/readme.md", "docs/engineering/original-inventory.cs.txt"],
            "Contracts": ["schemas/example.schema.json", "src/types.d.ts"],
            "Examples": ["examples/HistoryClient/Program.cs", "samples/Sample.cs", "templates/code.cs"],
            "Simulation": ["government/config.json"],
            "Other": ["src/unreviewed.xyz"]
        }.items():
            for path in paths:
                self.assertEqual(category, e.classify(path, b"", None)[0], path)

    def test_generated_and_dependency_exclusions(self):
        for folder in ("vendor", "node_modules", "third_party", "packages", "wwwroot/lib"):
            self.assertEqual("Dependencies", e.classify(f"src/x/{folder}/file.js", b"x", None)[0])
        for path in ("src/Web/obj/x.cs", "src/App/generated/x.cs", "src/x.min.js", "src/App.g.i.cs",
                     "src/World.GOV.Web/wwwroot/data/archive.js", "src/Web/dist/client.js"):
            self.assertEqual("Generated", e.classify(path, b"x", None)[0])
        self.assertEqual("Generated", e.classify("src/a.cs", b"\xef\xbb\xbf// <auto-generated/>", None)[0])
        self.assertEqual("Production", e.classify("src/a.cs", b'var x = "<auto-generated>";', None)[0])

    def test_ledger_reconciles_every_file_once(self):
        files = {"World.GOV.sln": b'Project("id") = "A", "src\\A\\A.csproj", "id"',
                 "src/A/A.csproj": b"<Project/>", "src/A/a.js": b"a\n\n", "src/A/foo.html": b"x\r\ny",
                 "src/A/vendor/third.js": b"x", "scripts/Test-a.mjs": b"x", "scripts/run.sh": b"run",
                 "src/A/test.g.cs": b"generated", "src/A/p.png": b"\x00", "tests/a.cs": b"test"}
        with patch.object(e, "PRIVATE", self.root):
            result = e.inventory(files, {"revision": "1.0"})
        ledger = json.loads((self.root / "inventory.json").read_bytes())["files"]
        self.assertEqual(sorted(files), [row["path"] for row in ledger])
        self.assertEqual(result, e.inventory(dict(reversed(list(files.items())))))
        repo = result["repository"]
        self.assertEqual(len(files), sum(g["files"] for g in repo["groups"]))
        self.assertEqual(sum(map(len, files.values())), sum(g["bytes"] for g in repo["groups"]))
        self.assertEqual(dict(production=0, tests=2), repo["shared"])
        self.assertEqual(4, result["projects"][0]["lines"])
        self.assertEqual({"CSharp", "HTML", "JavaScript"}, {l["language"] for l in result["languages"]})
        js = next(l for l in result["languages"] if l["language"] == "JavaScript")
        self.assertEqual(dict(language="JavaScript", production=2, tests=1, files=2), js)
        self.assertNotIn(b"third.js", e.encode(result))
        self.assertFalse(any(g["lines"] is not None for g in repo["groups"] if g["kind"] == "PNG"))
        with self.assertRaises(ValueError):
            e.validate(e.wire.repository, dict(repo, method="unknown"))

    def test_retained_method_is_independent(self):
        files = {"World.GOV.sln": b'Project("id") = "A", "src\\A\\A.csproj", "id"',
                 "src/A/A.csproj": b"<Project/>", "src/A/index.html": b"html", "scripts/code.py": b"py"}
        self.assertEqual("Python", e.legacy_inventory(files)["languages"][0]["language"])
        self.assertEqual("HTML", e.inventory(files)["languages"][0]["language"])
        e.validate(e.wire.schema["properties"]["languages"], e.legacy_inventory(files)["languages"])

    def test_coverage_opt_out_is_local_only(self):
        self.assertEqual([], e.coverage_settings(False, True))
        self.assertEqual(e.coverage_settings(True, False), e.coverage_settings(False, False))
        with self.assertRaises(ValueError):
            e.coverage_settings(True, True)

    def test_artifact_excludes_compressed_copies_and_self(self):
        (self.root / "data").mkdir()
        for name in ("data/engineering-v1.json", "index.html", "index.html.gz", "index.html.br"):
            (self.root / name).write_bytes(b"abc")
        self.assertEqual(dict(files=1, bytes=3), e.measure_site(self.root))

    def test_active_series_does_not_fall_through_to_archived_revision(self):
        for phase in ("8.1", "8.12"):
            heading = f"**Revision 8** [8.0 baseline](revision-8.0-implementation.md) [{phase} verification](revision-{phase}-implementation.md)"
            self.assertEqual(phase, e.revision(heading + "\n**Revision 6.27**"))
        with self.assertRaises(ValueError):
            e.revision("**Revision 8** [8.2 handoff](revision-8.2-handoff.md)\n**Revision 6.27**")

    def test_phase_requires_explicit_status_and_matching_report(self):
        root = "docs/specifications/revision-"
        files = {root + "8.3-implementation.md": b"# Revision 8.3 exercise\n**Locally verified**"}
        self.assertIsNone(e.verified_phase(files, "8.3"))
        tracker = root + "8-tracker.md"
        files[tracker] = (b"Latest [8.3 verification](revision-8.3-implementation.md)\n"
                          b"| [8.3](prompt) | [Checks](revision-8.3-implementation.md) | Locally verified |")
        self.assertEqual("8.3", e.verified_phase(files, "8.3"))
        self.assertIsNone(e.compatibility_report(files, "8.3"))
        files[root + "8.3-implementation.md"] += (
            b"\nW root, existing Release CLI, all exit 0.\n~~~text\n"
            b"dotnet run --project src/World.GOV.Cli -c Release --no-build -- ecosystem validate ../World.GOV.Content\n~~~")
        self.assertEqual("8.3", e.compatibility_report(files, e.verified_phase(files, "8.3")))
        files[tracker] = files[tracker].replace(b"Locally verified", b"Waiting")
        self.assertIsNone(e.verified_phase(files, "8.3"))

    def test_pinned_export_separates_ci_candidate_and_deployment(self):
        files = {"World.GOV.sln": b'Project("id") = "Example", "tests/Example/Example.csproj", "id"',
                 "tests/Example/Example.csproj": b"<Project/>",
                 "docs/specifications/revision-8.5-implementation.md": b"**Historical block before activation**"}
        source = dict(commit="a"*40, dirty=False, revision="8.4", fingerprint="b"*64)
        stamp = "2001-02-03T04:05:06Z"
        run = dict(format=1, source=source, channel="ci", time=stamp, os="Linux", sdk="1.0", runtime=None,
                   build=True, warnings=0, errors=0, tests=True, validation=True,
                   suites=[dict(name="Example", passed=1, failed=0, skipped=0, mcp=None)])
        e.save(self.root / "manifest.json", dict(publicationId="c"*64, countries=[], generatedAt=stamp, schemaVersion=1))
        e.save(self.root / "engineering-content.json", dict(format=1, publicationId="c"*64, profile="reference",
               selectionDigest=None, externalVersion=None, packs=[], externalIncidents=0, externalSources=0,
               countries=0, incidents=0, sources=0, relationships=0, translations=0, satire=0, developer=0, schemas=[]))
        env = dict(GITHUB_ACTIONS="true", GITHUB_SHA=source["commit"], GITHUB_REPOSITORY="Razorsixfive/World.GOV",
                   GITHUB_RUN_ID="42", GITHUB_RUN_ATTEMPT="3", ENGINEERING_PAGES="1")
        with (patch.dict(os.environ, env), patch.object(e, "PRIVATE", self.root),
              patch.object(e, "snapshot", return_value=(source, files)), patch.object(e, "output", return_value="1 2"),
              patch.object(e, "require_no_preview")):
            e.record_receipt("attempt.json", run)
            first = e.generate(self.root, True, True)
            self.assertEqual(e.encode(first), e.encode(e.generate(self.root, True, True)))
            self.assertEqual(first["ciRun"], first["pagesRun"])
            self.assertEqual(first["benchmarks"], e.reviewed()["benchmarks"])
            self.assertEqual([], first["reports"])
            self.assertIsNone(first["implemented"])
            self.assertIsNone(first["deployment"])
            for bad in [dict(run, tests=False), dict(run, source=dict(source, commit="d"*40))]:
                e.record_receipt("attempt.json", bad)
                with self.assertRaises(ValueError):
                    e.generate(self.root, True, True)

    def test_revision_and_dirty_identity(self):
        self.assertEqual("7.21", e.revision("**Revision 7.21 · today**"))
        for dirty in ("", " M example"):
            with patch.object(e, "git", side_effect=[e.TRACKER, dirty, "a"*40]):
                self.assertEqual(bool(dirty), e.snapshot()[0]["dirty"])

    def test_reviewed_snapshot_and_no_lab_required(self):
        evidence = e.reviewed()
        old = next(r for r in evidence["history"] if r["revision"] == "5.16")
        self.assertEqual(333, sum(s["passed"] for s in old["suites"]))
        self.assertEqual(2, len(next(b for b in evidence["benchmarks"] if b["revision"] == "5.16")["passes"]))
        e.save(self.root / "admission.json", dict(format=1, records={}))
        self.assertIsNone(e.reviewed(self.root)["research"])

    def test_tampering_and_path_rejection(self):
        for name in ("../outside", "verification-1.0.json"):
            e.save(self.root / "admission.json", dict(format=1, records={name: "0"*64}))
            e.save(self.root / "verification-1.0.json", {"private": "log"})
            with self.assertRaises(ValueError):
                e.reviewed(self.root)

    def test_limits_and_links(self):
        path = self.root / "input"
        path.write_bytes(b"x"*65537)
        with self.assertRaises(ValueError):
            e.read(path)
        path.write_bytes(b'{"a":1,"a":2}')
        with self.assertRaises(ValueError):
            e.load(path)
        os.link(path, self.root / "alias")
        with self.assertRaises(ValueError):
            e.read(path)

    def test_missing_and_failed_runs_are_not_passes(self):
        self.assertFalse(e.successful(dict(build=False)))
        with self.assertRaises(ValueError):
            e.validate(e.wire.run, {})
        for outcome in ("Passed", "Failed"):
            failed = int(outcome == "Failed")
            path = self.root / "result.trx"
            path.write_text(f"""<TestRun><Results><UnitTestResult testId="1" outcome="{outcome}"/></Results>
                <UnitTest id="1"><TestMethod className="X.McpProcessTests" codeBase="/secret/Tests.dll"/></UnitTest>
                <ResultSummary outcome="{'Failed' if failed else 'Completed'}"><Counters total="1"
                passed="{1-failed}" failed="{failed}" notExecuted="0"/></ResultSummary></TestRun>""")
            row = e.suite(path)
            self.assertEqual(failed, row["failed"])
            self.assertNotIn("secret", str(row))
            self.assertEqual(not failed, e.successful(dict(build=True, tests=True, validation=True, errors=0, suites=[row])))
        path.write_text("<!DOCTYPE x><x/>")
        with self.assertRaises(ValueError):
            e.suite(path)

    def test_stale_success_and_failed_attempt_remain_distinct(self):
        old = dict(revision="1.0", commit="a"*40, dirty=False, fingerprint="b"*64)
        current = dict(old, revision="1.1")
        row = dict(name="Example", passed=1, skipped=0, failed=0, mcp=None)
        prior = dict(format=1, source=old, time="2000-01-01T00:00:00Z", channel="local", os="Linux",
                     sdk="1.0", runtime="1.0", warnings=0, errors=0, build=True, tests=True, validation=True, suites=[row])
        e.validate_run(prior, {}, current)
        failed = dict(prior, source=current, tests=False, suites=[dict(row, failed=1)])
        e.validate_run(failed, {}, current)
        self.assertFalse(e.successful(failed))
        self.assertTrue(e.successful(prior))
        for bad in [dict(prior, suites=[row, row]), dict(prior, suites=[dict(row, failed=1)]), dict(prior, suites=[])]:
            with self.assertRaises(ValueError):
                e.validate_run(bad, {}, current)

    def test_runtime_requires_process_evidence(self):
        host = "Host:\n Version: 11.0.0\n"
        self.assertEqual((None, None), e.build_runtime(host))
        self.assertEqual(("10.0.15", "net10.0"), e.build_runtime(host + " EngineeringRuntime=10.0.15 Target=net10.0\n"))
        with self.assertRaises(ValueError):
            e.build_runtime("EngineeringRuntime=1.0 Target=x\nEngineeringRuntime=2.0 Target=y")

    def test_coverage_counts_unique_lines_and_weighted_totals(self):
        def file(name, body):
            path = self.root / (name + ".xml")
            path.write_text(f'<coverage><packages><package name="{name}"><classes><class filename="/private/src">'
                            f'<lines>{body}</lines></class></classes></package></packages></coverage>')
            return path
        a = file("A", '<line number="1" hits="0" /><line number="1" hits="3" branch="True" condition-coverage="50% (1/2)" />')
        b = file("B", ''.join(f'<line number="{i}" hits="0" />' for i in range(1, 10)))
        result = e.coverage([b, a], {"A", "B"})
        self.assertEqual([10, 1, 2, 1], [result[k] for k in ("lines", "covered", "branches", "taken")])
        self.assertNotIn("private", str(result))
        self.assertEqual(result, e.coverage([a, b], {"A", "B"}))
        for paths in [[a, a], [], [file("Tests", "")]]:
            with self.assertRaises(ValueError):
                e.coverage(paths, {"A"})
        with self.assertRaises(ValueError):
            e.check_coverage(dict(result, taken=3))

    def test_reviewed_history_keeps_original_dirty_identity(self):
        reviewed = e.reviewed()
        old = next(h for h in reviewed["history"] if h["revision"] == "6.8.1")
        self.assertTrue(old["commit"].startswith("29fa333"))
        self.assertTrue(old["fingerprint"].startswith("b8af1b46"))
        self.assertTrue(old["validation"])
        self.assertLessEqual(len(reviewed["observations"]), 12)
        self.assertTrue(all("suites" not in p for p in reviewed["observations"]))
        self.assertEqual(e.encode(reviewed), e.encode(e.reviewed()))

    def test_pages_action_has_independent_identity(self):
        self.assertIsNone(e.reviewed()["deployment"])
        observation = dict(repository="Razorsixfive/World.GOV", environment="github-pages", commit="a"*40,
                           publicationId="b"*64, run="12", attempt="1", time="2026-12-14T01:02:03Z", outcome="failure")
        e.validate(e.wire.deployment, observation)
        for change in (dict(repository="fork/World.GOV"), dict(outcome="built"), dict(run="../1"), dict(attempt="0")):
            with self.assertRaises(ValueError):
                e.validate(e.wire.deployment, observation | change)
        workflow = Path(".github/workflows/deploy-pages.yml").read_text()
        self.assertLess(workflow.index("verify-engineering-browser.sh"), workflow.index("actions/upload-pages-artifact"))
        self.assertLess(workflow.index("actions/deploy-pages@"), workflow.index("steps.deployment.outcome"))

    def test_optional_extension_is_closed(self):
        browser = e.wire.schema["properties"]["browser"]
        legacy = dict(time="2026-12-14T01:02:03Z", passed=True)
        e.validate(browser, legacy)
        checks = dict(engine="Chromium", route="/engineering", version="142.0.0.0", locales=["en-US","da-DK"],
                      sizes=["320x844"], assets=4, errors=0)
        e.validate(browser, dict(legacy, checks=checks))
        for change in (dict(engine="Device"), dict(route="/private"), dict(sizes=["0x1"]), dict(path="private")):
            with self.assertRaises(ValueError):
                e.validate(browser, dict(legacy, checks=checks | change))

    def test_aborted_browser_cannot_leave_a_pass(self):
        # Even a complete-looking summary is invalid on nonzero process exit.
        import subprocess
        site = self.root / "site"
        target = site / "data/engineering-v1.json"
        source = dict(revision="6.9", dirty=True, commit="a"*40, fingerprint="b"*64)
        candidate = dict(source=source, browser=None, content=dict(publicationId="c"*64))
        e.save(site / "data/manifest.json", candidate["content"])
        summary = e.encode(dict(engine="Chromium", version="159.0.8154.59", route="/engineering",
                                locales=["en-US", "da-DK"], sizes=["320x844"], assets=4, errors=0))
        ok = subprocess.CompletedProcess([], 0, stdout=summary)
        crash = subprocess.CompletedProcess([], 1, stdout=summary)
        with (patch.object(e, "PRIVATE", self.root), patch.object(e, "snapshot", return_value=(source, {})),
              patch.dict(os.environ, {"GITHUB_ACTIONS": "false"}), patch.object(e.wire, "schema", e.wire.fields(
                  source=e.wire.source, content=e.wire.fields(publicationId=e.wire.digest),
                  browser=e.wire.schema["properties"]["browser"]))):
            for outcomes in ([crash], [ok, crash], [ok, subprocess.TimeoutExpired("node", 300)]):
                e.save(target, candidate)
                e.record_receipt("browser.json", dict(passed=True))
                with patch.object(e.subprocess, "run", side_effect=outcomes), patch("builtins.print"):
                    with self.assertRaises((RuntimeError, subprocess.TimeoutExpired)):
                        e.check_browser(Path(__file__).absolute(), site, True)
                self.assertFalse(e.receipt("browser.json")["passed"])
                self.assertFalse((e.load(target)["browser"] or {}).get("passed"))

    def test_receipt_integrity(self):
        with patch.object(e, "PRIVATE", self.root):
            e.record_receipt("attempt.json", {"build": False})
            self.assertFalse(e.receipt("attempt.json")["build"])
            path = self.root / "attempt.json"
            path.write_bytes(path.read_bytes().replace(b"false", b"true"))
            with self.assertRaises(ValueError):
                e.receipt("attempt.json")

    def test_disclosure_and_determinism(self):
        data = e.reviewed()["history"][0]
        self.assertEqual(e.encode(data), e.encode(dict(reversed(list(data.items())))))
        for mutation in ({"os": "secret"}, {"commit": "../x"}, {"warnings": -1}, {"token": "private"}):
            with self.assertRaises(ValueError):
                e.validate(e.wire.verification, data | mutation)


if __name__ == "__main__":
    unittest.main()
