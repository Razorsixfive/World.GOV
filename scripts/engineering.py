"""Offline, opt-in engineering projection. Run from a trusted engine checkout."""
import argparse
import base64
import datetime as dt
import hashlib
import json
import os
import platform
import re
import stat
import subprocess
import tempfile
import xml.etree.ElementTree as ET
from pathlib import Path, PurePosixPath

import engineering_contract as wire
from engineering_contract import require, validate

DATA = Path("src/World.GOV.Web/wwwroot/data")
PRIVATE = Path(".artifacts/engineering")
REVIEW = Path("docs/engineering")
TRACKER = "docs/specifications/implementation-tracker.md"
LEGACY_LANGUAGES = {".cs": "CSharp", ".razor": "Razor", ".css": "CSS", ".js": "JavaScript",
             ".mjs": "JavaScript", ".py": "Python", ".ps1": "PowerShell"}
EXCLUDED = {"obj", "bin", "node_modules", "vendor", "packages", "generated", "dist", "checkpoints",
            "testresults", "__pycache__", "data", "coverage", "cache", "models", "publish", "_framework"}


def now():
    return dt.datetime.now(dt.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ")


def plain(path):
    require(not path.is_absolute() and ".." not in path.parts and ":" not in str(path))
    for item in [*reversed(path.parents), path]:
        try:
            info = item.lstat()
        except FileNotFoundError:
            continue
        require(not stat.S_ISLNK(info.st_mode) and not getattr(info, "st_file_attributes", 0) & 1024)
    return path


def read(path, limit=65536):
    info = plain(path).stat()
    require(stat.S_ISREG(info.st_mode) and info.st_nlink == 1 and info.st_size <= limit)
    with path.open("rb") as stream:
        result = stream.read(limit + 1)
    require(len(result) == info.st_size)
    return result


def unique(pairs):
    require(len(dict(pairs)) == len(pairs))
    return dict(pairs)


def load(path):
    return json.loads(read(path), object_pairs_hook=unique)


def encode(value):
    return json.dumps(value, sort_keys=True, separators=(",", ":"), allow_nan=False).encode()


def save(path, value, limit=65536):
    data = encode(value)
    require(len(data) <= limit)
    plain(path).parent.mkdir(parents=True, exist_ok=True)
    with tempfile.NamedTemporaryFile(dir=path.parent, delete=False) as out:
        out.write(data)
    os.replace(out.name, path)


def output(*args):
    return subprocess.check_output(args, timeout=60, encoding="utf8", env=dict(os.environ, DOTNET_CLI_UI_LANGUAGE="en-US")).strip()


def git(*args):
    return output("git", "--no-replace-objects", "-c", "core.safecrlf=false", *args)


def revision(text):
    # Only the leading entry can identify development. Older headings are history.
    heading = re.search(r"^\*\*Revision ([0-9]+(?:\.[0-9]+)*)\b(.*)$", text, re.M)
    require(heading)
    major, links = heading.groups()
    if "." in major:
        return major
    phases = re.findall(r"\[(" + major + r"(?:\.[0-9]+){1,3}) verification\]\(revision-\1-implementation\.md\)", links)
    require(phases)
    return phases[-1]


def verified_phase(files, current):
    """A phase report documents local scope, never CI or a checkout receipt."""
    major = current.split(".")[0]
    root = "docs/specifications/revision-"
    tracker = files.get(root + major + "-tracker.md", b"").decode("utf-8-sig")
    latest = re.search(r"Latest \[([0-9.]+) verification\]\(revision-\1-implementation\.md\)", tracker)
    if not latest or latest[1].split(".")[0] != major:
        return None
    phase = latest[1]
    report = files.get(root + phase + "-implementation.md", b"").decode("utf-8-sig")
    row = next((line for line in tracker.splitlines() if line.startswith(f"| [{phase}](")), "")
    if (row.rstrip().endswith("| Locally verified |") and f"(revision-{phase}-implementation.md)" in row
            and report.startswith(f"# Revision {phase} ") and "**Locally verified**" in report[:512]):
        return phase
    return None


def compatibility_report(files, phase):
    # A verified phase may have no integration checks. Keep the link scoped to
    # a successful engine CLI block, independent of the current selection.
    if not phase:
        return None
    report = files.get(f"docs/specifications/revision-{phase}-implementation.md", b"").decode("utf-8-sig")
    block = re.search(r"^W root, existing Release CLI, all exit 0\.\s+~~~text\r?\n(.*?)^~~~", report, re.M | re.S)
    if block and re.search(r"^dotnet run --project src/World\.GOV\.Cli .* -- ecosystem validate \.\./World\.GOV\.Content\r?$",
                           block[1], re.M):
        return phase
    return None


def snapshot():
    paths = git("ls-files", "-z", "--cached", "--others", "--exclude-standard").split("\0")
    require(len(paths) <= 12000)
    files, total = {}, 0
    fingerprint = hashlib.sha256()
    for name in sorted(set(filter(None, paths))):
        if not plain(Path(name)).exists():
            continue
        data = read(Path(name), 8 << 20)
        total += len(data)
        require(total <= 96 << 20)
        files[name] = data
        fingerprint.update(name.encode() + b"\0" + hashlib.sha256(data).digest())
    status = git("status", "--porcelain", "--untracked-files=all")
    fingerprint.update(status.encode())
    source = dict(commit=git("rev-parse", "HEAD"), dirty=bool(status),
                  revision=revision(files[TRACKER].decode("utf-8-sig")), fingerprint=fingerprint.hexdigest())
    validate(wire.source, source)
    return source, files


def xml(data):
    require(b"<!DOCTYPE" not in data and b"<!ENTITY" not in data and b"\0" not in data)
    return ET.fromstring(data.decode("utf-8-sig"))


def projects(files):
    rows = []
    solution = files["World.GOV.sln"].decode("utf-8-sig")
    for path in re.findall(r'^Project\([^\n]+?\) = "[^"]+", "([^"]+\.csproj)"', solution, re.M):
        path = path.replace("\\", "/")
        validate(wire.project["properties"]["path"], path)
        root = xml(files[path])
        refs = sorted({PurePosixPath(node.attrib["Include"].replace("\\", "/")).stem
                       for node in root.findall(".//{*}ProjectReference")})
        test = path.startswith("tests/") or root.findtext(".//IsTestProject", "").lower() == "true"
        row = dict(name=PurePosixPath(path).stem, path=path, lines=0, references=refs, test=test)
        validate(wire.project, row)
        rows.append(row)
    require(rows and len({r["name"] for r in rows}) == len(rows))
    return sorted(rows, key=lambda row: row["path"])


LANGUAGES = LEGACY_LANGUAGES | {
    ".csx": "CSharp", ".cshtml": "Razor", ".html": "HTML", ".htm": "HTML",
    ".scss": "SCSS", ".cjs": "JavaScript", ".jsx": "JavaScript",
    ".ts": "TypeScript", ".tsx": "TypeScript", ".mts": "TypeScript", ".cts": "TypeScript",
    ".psm1": "PowerShell", ".sh": "Shell", ".bash": "Shell", ".cmd": "Batch", ".bat": "Batch",
    ".fs": "FSharp", ".fsx": "FSharp", ".vb": "VisualBasic", ".sql": "SQL"}
TYPES = {".md": "Markdown", ".txt": "Text", ".json": "JSON", ".geojson": "GeoJSON",
         ".yml": "YAML", ".yaml": "YAML", ".svg": "SVG", ".jpg": "JPEG", ".png": "PNG",
         ".csproj": "MSBuild", ".sln": "Solution", ".targets": "MSBuild", ".props": "MSBuild",
         ".runsettings": "XML", ".lock": "Lock"}
GENERATED = (EXCLUDED - {"data", "models", "vendor", "packages", "node_modules"}) | {".artifacts", "out", "build-output"}
DEPENDENCIES = {"node_modules", "vendor", "packages", "third_party", "third-party", "thirdparty", ".venv", "venv"}


def classify(path, data, owner):
    name = path.lower()
    parts = PurePosixPath(name)
    directories = set(parts.parts[:-1])
    root = parts.parts[0]
    ext = parts.suffix
    language = LANGUAGES.get(ext)
    kind = language or TYPES.get(ext, "Other")
    if directories & DEPENDENCIES or "/wwwroot/lib/" in name:
        return "Dependencies", kind
    if (directories & GENERATED or name.startswith("src/world.gov.web/wwwroot/data/")
            or name.endswith((".g.cs", ".g.i.cs", ".generated.cs", ".designer.cs", ".min.js", ".min.css", ".map"))
            or language and re.search(rb"(?im)^\s*(?://|/\*|#|<!--|\*)\s*(?:<auto-generated\b|@generated\b)",
                                      data[:512].removeprefix(b"\xef\xbb\xbf"))):
        return "Generated", kind
    if ext in (".sln", ".slnx", ".csproj", ".fsproj", ".vbproj"):
        return "Projects", kind
    if name.endswith((".d.ts", ".d.mts", ".d.cts")):
        return "Contracts", kind
    if ".config." in parts.name and language in ("JavaScript", "TypeScript"):
        return "Configuration", kind
    if name.endswith(".schema.json") or root == "schemas" or name == "docs/engineering/schema-v1.json":
        return "Contracts", kind
    if ext in (".md", ".txt") or name == "license":
        return "Documentation", "Text" if name == "license" else kind
    if (root == "countries" and ext == ".json") or name in ("geography/registry.json", "civilizational-library.json"):
        return "Historical", kind
    if root == "government" and ext == ".json":
        return "Simulation", kind
    if root in ("examples", "samples", "templates"):
        return "Examples", kind
    if name.startswith(".github/workflows/") or ext in (".targets", ".props"):
        return "Automation", kind
    if language:
        if (root == "tests" or (owner and owner["test"]) or
                (root == "scripts" and ("tests" in directories or parts.name.startswith(("test_", "test-"))))):
            return "Tests", kind
        if root == "src":
            return "Production", kind
        if root == "docs":
            return "Documentation", kind
        return "Automation", kind
    if ext in (".svg", ".jpg", ".jpeg", ".png", ".ico", ".geojson", ".woff", ".woff2", ".webp"):
        return "Assets", kind
    if root == "docs":
        return "Documentation", kind
    if ext in (".json", ".config", ".xml", ".yaml", ".yml", ".lock", ".runsettings", ".toml") or parts.name.startswith("."):
        return "Configuration", kind
    return "Other", kind


def accounting(files):
    rows = projects(files)
    ledger = []
    for path, data in sorted(files.items()):
        owner = max((r for r in rows if path.startswith(r["path"].rsplit("/", 1)[0] + "/")),
                    key=lambda r: len(r["path"]), default=None)
        category, kind = classify(path, data, owner)
        source = category in ("Tests", "Production")
        lines = None
        if kind not in ("JPEG", "PNG") and b"\0" not in data:
            try:
                lines = len(data.decode("utf-8-sig").splitlines())
            except UnicodeDecodeError:
                pass
        if source:
            require(lines is not None)
            if owner:
                owner["lines"] += lines
        ledger.append(dict(path=path, category=category, kind=kind, lines=lines, bytes=len(data),
                           project=owner["name"] if owner and source else None))
    return rows, ledger


def inventory(files, audit_source=None):
    rows, ledger = accounting(files)
    counts, groups = {}, {}
    shared = dict(production=0, tests=0)
    for entry in ledger:
        category, kind, lines = entry["category"], entry["kind"], entry["lines"]
        group = groups.setdefault((category, kind), dict(category=category, kind=kind, files=0, lines=0, bytes=0))
        group["files"] += 1
        group["bytes"] += entry["bytes"]
        group["lines"] = None if group["lines"] is None or lines is None else group["lines"] + lines
        if category in ("Production", "Tests"):
            role = category.lower()
            item = counts.setdefault(kind, dict(language=kind, production=0, tests=0, files=0))
            item[role] += lines
            item["files"] += 1
            if entry["project"] is None:
                shared[role] += lines
    require(sum(g["files"] for g in groups.values()) == len(files))
    require(sum(g["bytes"] for g in groups.values()) == sum(map(len, files.values())))
    for role, test in (("production", False), ("tests", True)):
        require(sum(row["lines"] for row in rows if row["test"] == test) + shared[role] ==
                sum(item[role] for item in counts.values()))
    repository = dict(method="checkout-2", groups=[groups[k] for k in sorted(groups)], shared=shared)
    validate(wire.repository, repository)
    if audit_source is not None:
        save(PRIVATE / "inventory.json", dict(source=audit_source, method=repository["method"], files=ledger),
             limit=8 << 20)
    return dict(projects=rows, languages=[counts[k] for k in sorted(counts)], repository=repository, **documentation(files))


def documentation(files):
    docs = [p for p in files if p.startswith("docs/") and p.endswith(".md")]
    reports = [m[1] for p in docs
               if (m := re.fullmatch(r"docs/specifications/revision-([0-9]+(?:\.[0-9]+){1,3})-implementation\.md", p))
               and b"**Historical block" not in files[p][:512]]
    return dict(documentation=sum(len(files[p]) for p in docs),
                decisions=sum(p.startswith("docs/architecture/ADR-") for p in docs),
                schemas=sum(p.startswith("schemas/") and p.endswith(".schema.json") for p in files),
                reports=sorted(reports, key=lambda v: tuple(map(int, v.split("."))), reverse=True)[:24])


def legacy_inventory(files):
    rows = projects(files)
    counts = {}
    for path, data in files.items():
        language = LEGACY_LANGUAGES.get(PurePosixPath(path).suffix)
        if not language or not path.startswith(("src/", "tests/", "scripts/")):
            continue
        if b"<auto-generated" in data[:512].lower():
            continue
        owner = max((r for r in rows if path.startswith(r["path"].rsplit("/", 1)[0] + "/")),
                    key=lambda r: len(r["path"].rsplit("/", 1)[0]), default=None)
        test = owner["test"] if owner else path.lower().startswith(("tests/", "scripts/test_", "scripts/test-"))
        lines = len(data.decode("utf-8-sig").splitlines())
        if owner:
            owner["lines"] += lines
        counts.setdefault(language, dict(language=language, tests=0, production=0))["tests" if test else "production"] += lines
    return dict(projects=rows, languages=[counts[k] for k in sorted(counts)], **documentation(files))


def reconstruct(commit):
    """Read only bounded committed inventory blobs, without checkout or execution."""
    validate(wire.sha, commit)
    tree = git("ls-tree", "-rlz", commit, "--", "src", "tests", "scripts", "docs/architecture",
               "schemas", TRACKER, "World.GOV.sln").split("\0")
    require(len(tree) <= 12000)
    blobs, total = {}, 0
    for row in filter(None, tree):
        info, path = row.split("\t", 1)
        if PurePosixPath(path).suffix not in (*LEGACY_LANGUAGES, ".csproj", ".md", ".sln", ".json"):
            continue
        if any(part.lower() in EXCLUDED for part in PurePosixPath(path).parts) or path.endswith(
                (".g.cs", ".generated.cs", ".min.js", ".min.css")):
            continue
        mode, kind, oid, size = info.split()
        total += int(size)
        require(mode in ("100644", "100755") and int(size) <= 4 << 20 and total <= 64 << 20)
        blobs[path] = (oid, int(size))
    raw = subprocess.check_output(["git", "--no-replace-objects", "cat-file", "--batch"],
                                  input="".join(oid + "\n" for oid, _ in blobs.values()).encode(), timeout=60)
    pos, files = 0, {}
    for path, (oid, size) in blobs.items():
        header = f"{oid} blob {size}\n".encode()
        require(raw.startswith(header, pos))
        pos += len(header)
        files[path] = raw[pos:pos + size]
        pos += size + 1
    data = legacy_inventory(files)
    stamp = dt.datetime.fromtimestamp(int(git("show", "-s", "--format=%ct", commit)), dt.timezone.utc)
    result = dict(commit=commit, date=stamp.date().isoformat(), time=stamp.strftime("%Y-%m-%dT%H:%M:%SZ"),
                  revision=revision(files[TRACKER].decode("utf-8-sig")),
                  projects=len(data["projects"]), decisions=data["decisions"], schemas=data["schemas"],
                  production=sum(r["production"] for r in data["languages"]), tests=sum(r["tests"] for r in data["languages"]))
    validate(wire.point, result)
    return result


def reviewed(folder=REVIEW):
    index = load(folder / "admission.json")
    require(set(index) == {"format", "records"} and index["format"] == 1 and len(index["records"]) <= 49)
    history, benchmarks, research, points, deployment = [], [], None, [], None
    for name, digest in sorted(index["records"].items()):
        require(re.fullmatch(r"(verification|benchmark|research|inventory|deployment)-[0-9]+(?:\.[0-9]+)+\.json", name))
        record = load(folder / name)
        require(hashlib.sha256((json.dumps(record, indent=2) + "\n").encode()).hexdigest() == digest)
        if name.startswith("deployment"):
            require(deployment is None)
            validate(wire.deployment, record)
            dt.datetime.strptime(record["time"], "%Y-%m-%dT%H:%M:%SZ")
            if "publishedAt" in record:
                dt.datetime.strptime(record["publishedAt"], "%Y-%m-%dT%H:%M:%SZ")
                require(record["outcome"] == "success" and record["publishedAt"] <= record["time"])
            deployment = record
            continue
        dt.date.fromisoformat(record["date"])
        if name.startswith("inventory"):
            validate(wire.point, record)
            if "time" in record:
                require(record["time"][:10] == record["date"])
            require(len(record.get("mcp", [0, 0])) == 2)
            if "coverage" in record:
                check_coverage(record["coverage"])
            points.append(record)
            continue
        if name.startswith("verification"):
            validate(wire.verification, record)
            require(len({s["name"] for s in record["suites"]}) == len(record["suites"]))
            require(record["suites"] and not record["errors"] and not any(s["failed"] for s in record["suites"]))
            if "time" in record:
                require(record["time"][:10] == record["date"] and record["validation"])
                dt.datetime.strptime(record["time"], "%Y-%m-%dT%H:%M:%SZ")
            require(record.get("validation", True))
            history.append(record)
        elif name.startswith("benchmark"):
            validate(wire.benchmark, record)
            require(record["passes"])
            benchmarks.append(record)
        else:
            validate(wire.research, record)
            require(research is None)
            research = record
    return dict(observations=sorted(points, key=lambda r: (r.get("time", r["date"]), r["commit"]), reverse=True),
                deployment=deployment, history=sorted(history, key=lambda r: r.get("time", r["date"]), reverse=True),
                benchmarks=sorted(benchmarks, key=lambda r: r["date"], reverse=True), research=research)


def suite(path):
    root = xml(read(path, 8 << 20))
    methods = root.findall(".//{*}TestMethod")
    names = {PurePosixPath(m.get("codeBase").replace("\\", "/")).stem for m in methods}
    require(len(names) == 1)
    summary = root.find("{*}ResultSummary")
    counters = summary.find("{*}Counters")
    total, passed, failed, skipped = (int(counters.attrib[k]) for k in ("total", "passed", "failed", "notExecuted"))
    results = root.findall("./{*}Results/{*}UnitTestResult")
    require(total == passed + failed + skipped == len(results) and total > 0)
    require([sum(r.get("outcome") == outcome for r in results) for outcome in ("Passed", "Failed", "NotExecuted")]
            == [passed, failed, skipped])
    require(summary.get("outcome") == ("Failed" if failed else "Completed"))
    mcp = {test.attrib["id"] for test in root.findall(".//{*}UnitTest")
           if test.find("{*}TestMethod").get("className", "").endswith(".McpProcessTests")}
    row = dict(name=names.pop(), passed=passed, failed=failed, skipped=skipped,
               mcp=sum(r.get("testId") in mcp and r.get("outcome") == "Passed" for r in results) if mcp else None)
    validate(wire.suite, row)
    return row


def successful(run):
    return run["build"] and run["tests"] and run["validation"] and bool(run["suites"]) and not run["errors"] and not any(s["failed"] for s in run["suites"])


def validate_run(run, files, source):
    validate(wire.run, run)
    dt.datetime.strptime(run["time"], "%Y-%m-%dT%H:%M:%SZ")
    if run.get("coverage") is not None:
        check_coverage(run["coverage"])
    names = [s["name"] for s in run["suites"]]
    require(names == sorted(set(names)))
    for row in run["suites"]:
        require((row["mcp"] or 0) <= row["passed"] and row["passed"] + row["failed"] + row["skipped"] > 0)
    if run["tests"]:
        require(run["build"] and names and not any(s["failed"] for s in run["suites"]))
        if run["source"] == source:
            require(names == sorted(p["name"] for p in projects(files) if p["test"]))
    require(not run["build"] or not run["errors"])


def build_runtime(log):
    matches = set(re.findall(r"^\s*EngineeringRuntime=([0-9.]+) Target=([\w.]+)\s*$", log, re.M))
    require(len(matches) <= 1)
    return next(iter(matches), (None, None))


def test_runtime(path):
    root = xml(read(path, 8 << 20))
    values = [node.text.split("=")[1] for node in root.findall("./{*}Results/{*}UnitTestResult/{*}Output/{*}StdOut")
              if re.fullmatch(r"EngineeringTestRuntime=[0-9.]+", (node.text or "").strip())]
    require(len(values) == 1)
    return values[0].strip()


def check_coverage(value):
    validate(wire.coverage, value)
    rows = value["projects"]
    require(rows and len({r["name"] for r in rows}) == len(rows))
    for row in rows:
        require(0 < row["lines"] and row["covered"] <= row["lines"] and row["taken"] <= row["branches"])
    for key in wire.counts:
        require(value[key] == sum(row[key] for row in rows))


def coverage(paths, allowed):
    # The two test hosts own disjoint assemblies. Cobertura does not identify
    # individual branch arms well enough to merge repeated assemblies safely.
    rows = []
    require(0 < len(paths) <= 8)
    for path in paths:
        root = xml(read(path, 32 << 20))
        require(root.tag == "coverage")
        for package in root.findall("./packages/package"):
            name = package.attrib["name"]
            require(name in allowed)
            lines = {}
            taken = branches = 0
            for cls in package.findall("./classes/class"):
                for line in cls.findall("./lines/line"):
                    key = (cls.attrib["filename"], int(line.attrib["number"]))
                    hits = int(line.attrib["hits"])
                    require(hits >= 0 and key[1] > 0)
                    lines[key] = hits > 0 or lines.get(key, False)
                    if line.get("branch", "").lower() == "true":
                        match = re.fullmatch(r"[0-9.]+% \(([0-9]+)/([0-9]+)\)", line.attrib["condition-coverage"])
                        require(match and int(match[1]) <= int(match[2]))
                        taken += int(match[1])
                        branches += int(match[2])
            if lines:
                rows.append(dict(name=name, lines=len(lines), covered=sum(lines.values()), taken=taken, branches=branches))
        del root
    result = {key: sum(row[key] for row in rows) for key in wire.counts}
    result["projects"] = sorted(rows, key=lambda row: row["name"])
    check_coverage(result)
    return result


def coverage_settings(ci, omit):
    require(not (ci and omit))
    return [] if omit else ["--settings", "scripts/engineering.runsettings"]


def verify(ci, omit_coverage=False):
    settings = coverage_settings(ci, omit_coverage)
    source, files = snapshot()
    require(not ci or (os.getenv("GITHUB_ACTIONS") == "true" and not source["dirty"] and source["commit"] == os.getenv("GITHUB_SHA")))
    plain(PRIVATE).mkdir(exist_ok=True, parents=True)
    env = dict(os.environ, DOTNET_CLI_UI_LANGUAGE="en-US")
    run = dict(format=1, source=source, channel="ci" if ci else "local", os=platform.system(),
               sdk=output("dotnet", "--version"), runtime=None, coverage=None,
               environment=dict(arch=platform.machine(), processors=os.cpu_count(), buildRuntime=None,
                                target=None, testRuntimes=[]),
               time=now(), build=None, warnings=None, errors=None, suites=[], tests=None, validation=None)
    validate(wire.run, run)
    # Mark the attempt as incomplete before starting the build.
    record_receipt("attempt.json", run)
    inventory(files, source)
    with tempfile.TemporaryDirectory(dir=PRIVATE) as directory:
        directory = Path(directory).absolute().relative_to(Path.cwd())
        try:
            build = subprocess.run(["dotnet", "build", "World.GOV.sln", "-c", "Release", "-m:1", "--no-restore",
                                    "-p:CustomAfterMicrosoftCommonTargets=" + str(Path("scripts/Engineering.targets").absolute())],
                                   env=env, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=900)
            log = build.stdout.decode(errors="replace")
            context = run["environment"]
            context["buildRuntime"], context["target"] = build_runtime(log)
            print(log, flush=True)
            run["build"] = build.returncode == 0
            for key, label in [("warnings", "Warning"), ("errors", "Error")]:
                matches = re.findall(r"^\s*(\d+) " + label + r"\(s\)\s*$", log, re.M)
                if matches:
                    run[key] = int(matches[-1])
            if run["build"]:
                result = subprocess.run(["dotnet", "test", "World.GOV.sln", "-c", "Release", "--no-build",
                                         "-m:1", "--logger", "trx;LogFilePrefix=engineering",
                                         *settings, "--results-directory", directory], env=env, timeout=2400)
                run["tests"] = False if result.returncode else None
                reports = sorted(directory.glob("*.trx"))
                require(0 < len(reports) <= 128)
                rows = sorted(map(suite, reports), key=lambda s: s["name"])
                require([s["name"] for s in rows] == sorted(p["name"] for p in projects(files) if p["test"]))
                run["suites"] = rows
                run["tests"] = result.returncode == 0 and not any(s["failed"] for s in rows)
                if run["tests"]:
                    context["testRuntimes"] = sorted(set(map(test_runtime, reports)))
                if run["tests"] and settings:
                    attachments = sorted(directory.glob("*/*.cobertura.xml"))
                    require(len(attachments) in (1, len(reports)))
                    run["coverage"] = coverage(attachments, {p["name"] for p in projects(files) if not p["test"]})
                    require({"World.GOV.Core", "World.GOV.Analyzers"} <= {r["name"] for r in run["coverage"]["projects"]})
                run["validation"] = subprocess.run(["dotnet", "run", "--project", "src/World.GOV.Cli", "-c",
                                                    "Release", "--no-build", "--", "validate"], timeout=600).returncode == 0
            require(snapshot()[0] == source)
        except Exception:
            run["validation"] = None
            raise
        finally:
            run["time"] = now()
            validate(wire.run, run)
            record_receipt("attempt.json", run)
    if not successful(run):
        raise SystemExit(1)
    record_receipt("verified.json", run)


def benchmark_candidate(profile, seed, report):
    """Explicit local operation. Emit only a review candidate, never admit it."""
    validate(wire.version, report)
    require(profile in ("minimal", "large") and 0 <= seed < 2**31)
    source, _ = snapshot()
    cli = ["dotnet", "src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll", "content"]
    fixture = plain(Path(".artifacts/content-lab") / f"{profile}-{seed}")
    require(not fixture.exists())
    subprocess.run(cli + ["generate", profile, "--seed", str(seed)], check=True, timeout=600, stdout=subprocess.DEVNULL)
    raw = subprocess.check_output(cli + ["benchmark", "--fixture", fixture], timeout=1200)
    require(len(raw) <= 1 << 20)
    data = json.loads(raw, object_pairs_hook=unique)
    require(data["profile"] == profile and data["seed"] == seed and
            [r["pass"] for r in data["passes"]] == ["first", "warm"])
    passes, counts = [], set()
    for row in data["passes"]:
        directory = plain(Path(row["output"]).absolute().relative_to(Path.cwd()))
        require(directory.parent == fixture)
        files = [plain(p) for p in directory.rglob("*") if p.is_file()]
        require(0 < len(files) <= 50000 and sum(p.stat().st_size for p in files) == row["artifactBytes"])
        counts.add((len(files), row["historicalGraph"]["edges"]))
        passes.append(dict(loadMs=round(row["loadMs"]), exportMs=round(row["exportMs"]),
                           bytes=row["artifactBytes"], peak=row["peakWorkingSetBytes"]))
    require(len(counts) == 1 and snapshot()[0] == source)
    files, relationships = counts.pop()
    result = dict(format=1, revision=source["revision"], commit=source["commit"], report=report,
                  profile=profile, date=now()[:10], seed=seed, countries=data["countries"], incidents=data["incidents"],
                  relationships=relationships, files=files, passes=passes, os=platform.system(), sdk=output("dotnet", "--version"),
                  runtime=data["runtime"].removeprefix(".NET "), arch=data["architecture"], processors=data["logicalProcessors"])
    if source["dirty"]:
        result["fingerprint"] = source["fingerprint"]
    validate(wire.benchmark, result)
    return result


def measure_site(site):
    # Exclude compression variants and the changing Engineering response.
    files = size = visited = 0
    for folder, dirs, names in os.walk(plain(site), onerror=lambda error: require(False)):
        visited += len(dirs) + len(names)
        require(visited <= 100000)
        for directory in dirs:
            plain(Path(folder) / directory)
        for name in names:
            path = plain(Path(folder) / name)
            if path.suffix in (".br", ".gz") or path == site / "data/engineering-v1.json":
                continue
            info = path.stat()
            require(stat.S_ISREG(info.st_mode))
            files += 1
            size += info.st_size
    require(files > 0)
    return dict(files=files, bytes=size)


def check_browser(executable, site=Path(".artifacts/engineering-site/wwwroot"), finalize=False):
    # The operator supplies a trusted local browser, never a path from evidence.
    plain(site)
    evidence = load(site / "data/engineering-v1.json")
    validate(wire.schema, evidence)
    require(evidence["source"] == snapshot()[0] and evidence["browser"] is None)
    if os.getenv("GITHUB_ACTIONS") == "true" and finalize:
        require_no_preview(site / "data", load(site / "data/manifest.json"))
        require(load(DATA / "engineering-v1.json") == evidence and successful(evidence["attempt"])
                and evidence["attempt"]["channel"] == "ci" and evidence["attempt"]["source"] == evidence["source"]
                and evidence["source"]["commit"] == os.environ["GITHUB_SHA"] and not evidence["source"]["dirty"])
    require(load(site / "data/manifest.json")["publicationId"] == evidence["content"]["publicationId"])
    require(executable.is_absolute() and executable.is_file())
    env = dict(os.environ, WORLDGOV_BROWSER_ENGINEERING="1", WORLDGOV_BROWSER_CANONICAL_PAGES="1")
    require(not env.get("WORLDGOV_BROWSER_SCALE_DATA"))
    digest = hashlib.sha256(encode(evidence)).hexdigest()
    def probe():
        result = subprocess.run(["node", "scripts/Test-InstitutionalPortal.mjs", site, executable],
                                env=env, timeout=300, stdout=subprocess.PIPE)
        if result.returncode:
            raise RuntimeError(f"Browser verification failed (Node exit {result.returncode})")
        print(result.stdout.decode(errors="replace"), flush=True)
        checks = json.loads(result.stdout.splitlines()[-1], object_pairs_hook=unique)
        validate(wire.browser_checks, checks)
        if expected := env.get("WORLDGOV_EXPECTED_CHROME"):
            require(checks["version"] == expected)
        require(checks["errors"] == 0 and checks["assets"] > 0 and checks["sizes"]
                and checks["locales"] == ["en-US", "da-DK"])
        return checks

    # Invalidate prior success even on timeout or a failed final rehearsal.
    record_receipt("browser.json", dict(digest=digest, time=now(), passed=False))
    checks = probe()
    if finalize:
        checks["artifact"] = measure_site(site)
    observation = dict(time=now(), passed=True, checks=checks)
    if finalize:
        evidence["browser"] = observation
        validate(wire.schema, evidence)
        target = site / "data/engineering-v1.json"
        save(target, evidence)
        for suffix in (".br", ".gz"):
            plain(target.with_name(target.name + suffix)).unlink(missing_ok=True)
        try:
            require(probe()["version"] == checks["version"] and measure_site(site) == checks["artifact"])
            require(load(target) == evidence and snapshot()[0] == evidence["source"])
        except Exception:
            evidence["browser"] = dict(time=now(), passed=False)
            save(target, evidence)
            raise
    record_receipt("browser.json", dict(digest=digest, **observation))
    return 0


def receipt(file):
    record = load(PRIVATE / file)
    require(set(record) == {"sha256", "observation"})
    value = record["observation"]
    require(record["sha256"] == hashlib.sha256(encode(value)).hexdigest())
    return value


def record_receipt(file, value):
    # Integrity within a private runner directory. The trusted job establishes origin.
    save(PRIVATE / file, dict(sha256=hashlib.sha256(encode(value)).hexdigest(), observation=value))


def require_no_preview(data, manifest):
    policy = load(Path("release/selection.json"))
    content = load(data / "engineering-content.json")
    require(content["publicationId"] == manifest["publicationId"])
    index = "research-index-v1.json"
    trusted = policy.get("trustedResearch")
    require((index in manifest["datasets"]) == (trusted is not None))
    for suffix in ((".br", ".gz") if trusted is not None else ("", ".br", ".gz")):
        require(not plain(data / (index + suffix)).exists())
    for slot, field in (("content", "editorial"), ("research", "research")):
        selected = policy[slot]
        if slot == "research" and trusted is not None:
            pack = manifest[field]
            pin = trusted["pin"]
            require(selected is None and trusted["branch"] == "main" and
                    trusted["repository"] == pack["repository"] == "Razorsixfive/World.GOV.Experiments" and
                    pack["discovery"] == ("main" if pin is None else "pinned") and
                    pack["revision"] == (pack["observed"] if pin is None else pin) and
                    all(re.fullmatch("[0-9a-f]{40}", pack[k]) for k in ("revision", "observed")) and
                    "decisionSha256" not in pack and pack["version"] == "research-index-v1")
            raw = read(data / index, 1600000)
            require(hashlib.sha256(raw).hexdigest() == pack["sha256"])
            bundle = json.loads(raw, object_pairs_hook=unique)
            source = base64.b64decode(bundle["manifest"], validate=True)
            require(hashlib.sha256(source).hexdigest() == pack["lockSha256"])
            inventory = json.loads(source, object_pairs_hook=unique)
            require(inventory["format"] == 1 and len(inventory["packs"]) == len(bundle["artifacts"]) <= 16)
            for entry, payload in zip(inventory["packs"], bundle["artifacts"]):
                artifact = base64.b64decode(payload, validate=True)
                require(len(artifact) == entry["bytes"] and hashlib.sha256(artifact).hexdigest() == entry["sha256"])
            continue
        if slot == "content" and policy.get("trustedEditorial") is not None:
            config = policy["trustedEditorial"]
            pack = manifest[field]
            pin = config["pin"]
            require(selected is None and config["branch"] == "main"
                    and config["repository"] == pack["repository"] == "Razorsixfive/World.GOV.Content"
                    and pack["discovery"] == ("main" if pin is None else "pinned")
                    and pack["revision"] == (pack["observed"] if pin is None else pin)
                    and "decisionSha256" not in pack and content["profile"] == "development"
                    and pack["lockSha256"] == content["selectionDigest"]
                    and pack["version"] == content["externalVersion"]
                    and re.fullmatch(r"2\.0\.(0|[1-9][0-9]*)", pack["version"]))
            for key, size in (("revision", 40), ("observed", 40), ("sha256", 64), ("lockSha256", 64)):
                require(re.fullmatch("[0-9a-f]{%d}" % size, pack[key]))
            continue
        if selected is None:
            require(field not in manifest)
            if slot == "content":
                require(content["profile"] == "reference" and content["selectionDigest"] is None
                        and content["externalVersion"] is None)
            continue
        path = Path("release") / (slot + ".json")
        require(hashlib.sha256(read(path)).hexdigest() == selected and selected not in policy["revoked"])
        decision = load(path)
        require(dt.datetime.fromisoformat(decision["expires"]) > dt.datetime.now(dt.timezone.utc))
        require(manifest[field] == dict(decisionSha256=selected, **{
            k: decision[k] for k in ("repository", "version", "revision", "sha256")}))
        if slot == "content":
            require(content["profile"] == "development" and content["selectionDigest"] == decision["lockSha256"]
                    and content["externalVersion"] == decision["version"])
    if policy["research"] is not None:
        require("research-v1.json" in manifest["datasets"])
        require(hashlib.sha256(read(data / "research-v1.json")).hexdigest() == manifest["research"]["sha256"])
        for suffix in (".br", ".gz"):
            require(not plain(data / ("research-v1.json" + suffix)).exists())
        return
    require("research-v1.json" not in manifest["datasets"])
    for suffix in ("", ".br", ".gz"):
        require(not plain(data / ("research-v1.json" + suffix)).exists())


def generate(data, receipts=False, ci=False, check_selection=False):
    source, files = snapshot()
    manifest = load(data / "manifest.json")
    if ci or check_selection:
        require_no_preview(data, manifest)
    content = load(data / "engineering-content.json")
    validate(wire.content, content)
    require(content["publicationId"] == manifest["publicationId"] and content["countries"] == len(manifest["countries"]))
    attempt = previous = None
    if receipts:
        attempt = receipt("attempt.json")
        validate_run(attempt, files, source)
        if not successful(attempt) and plain(PRIVATE / "verified.json").exists():
            previous = receipt("verified.json")
            validate_run(previous, files, source)
            require(successful(previous))
    mcp = None
    if not attempt or attempt["source"] != source or attempt["build"]:
        counts = output("dotnet", "run", "--project", "src/World.GOV.Mcp", "-c", "Release",
                        "--no-build", "--", "--engineering-counts").split()
        require(len(counts) == 2)
        mcp = list(map(int, counts))
    history = None
    if manifest.get("apiV1Sha256"):
        index = read(data / "api-v1/index.json", 1024 * 1024)
        require(hashlib.sha256(index).hexdigest() == manifest["apiV1Sha256"])
        history = json.loads(index, object_pairs_hook=unique)
        require(history["publicationId"] == manifest["publicationId"] and history["synthetic"] is False)
    implemented = verified_phase(files, source["revision"])
    result = dict(format=1, source=source, browser=None, implemented=implemented,
                  compatibilityReport=compatibility_report(files, implemented),
                  measured=manifest["generatedAt"][:19] + "Z",
                  mcp=mcp, manifestVersion=manifest["schemaVersion"], historyVersion=history and history["schemaVersion"],
                  content=content, attempt=attempt, previous=previous, **inventory(files), **reviewed())
    actions = [item for path, data in files.items() if path.startswith(".github/workflows/") and path.endswith(".yml")
               for item in re.findall(rb"(?m)^\s*(?:-\s*)?uses:\s+([^\s#]+)", data)]
    actions = [item for item in actions if not item.startswith(b"./")]
    result.update(actionReferences=len(actions), pinnedActions=sum(bool(re.search(rb"@[0-9a-f]{40}$", a)) for a in actions))
    if ci:
        require(os.getenv("GITHUB_ACTIONS") == "true" and receipts and attempt["channel"] == "ci"
                and successful(attempt) and attempt["source"] == source and not source["dirty"]
                and source["commit"] == os.getenv("GITHUB_SHA"))
        if os.getenv("GITHUB_REPOSITORY") == "Razorsixfive/World.GOV":
            result.update(ciRun=os.environ["GITHUB_RUN_ID"], ciAttempt=os.environ["GITHUB_RUN_ATTEMPT"])
        if os.getenv("ENGINEERING_PAGES") == "1":
            require("ciRun" in result)
            result.update(pagesRun=result["ciRun"], pagesAttempt=result["ciAttempt"])
    elif receipts and plain(PRIVATE / "browser.json").exists():
        browser = receipt("browser.json")
        if browser.pop("digest") == hashlib.sha256(encode(result)).hexdigest():
            result["browser"] = browser
    validate(wire.schema, result)
    save(data / "engineering-v1.json", result)
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--benchmark", choices=["minimal", "large"])
    parser.add_argument("--seed", type=int, default=682)
    parser.add_argument("--report")
    parser.add_argument("--audit", action="store_true")
    parser.add_argument("--inventory", help="print a review candidate for a trusted full commit SHA")
    parser.add_argument("--verify", action="store_true")
    parser.add_argument("--without-coverage", action="store_true", help="local verification only")
    parser.add_argument("--ci", action="store_true")
    parser.add_argument("--check-selection", action="store_true", help="verify the release selection without claiming a CI run")
    parser.add_argument("--receipts", action="store_true")
    parser.add_argument("--browser", type=Path)
    parser.add_argument("--finalize-site", type=Path)
    parser.add_argument("--data", type=Path, default=DATA)
    args = parser.parse_args()
    if args.without_coverage and (not args.verify or args.ci):
        parser.error("--without-coverage requires local --verify")
    if args.benchmark:
        print(json.dumps(benchmark_candidate(args.benchmark, args.seed, args.report), indent=2))
        raise SystemExit(0)
    if args.audit:
        source, files = snapshot()
        print(json.dumps(inventory(files, source)["languages"], indent=2))
        raise SystemExit(0)
    if args.inventory:
        print(json.dumps(reconstruct(args.inventory), indent=2))
        raise SystemExit(0)
    if args.browser:
        if args.finalize_site:
            require(args.finalize_site in [Path(".artifacts/web/wwwroot"), Path(".artifacts/engineering-site/wwwroot")])
            raise SystemExit(check_browser(args.browser, args.finalize_site, True))
        raise SystemExit(check_browser(args.browser))
    if args.verify:
        verify(args.ci, args.without_coverage)
    else:
        require(args.data == DATA or (args.data.parent == Path(".artifacts") and re.fullmatch("[A-Za-z0-9_-]+", args.data.name)))
        evidence = generate(args.data, args.receipts, args.ci, args.check_selection)
        print("Engineering evidence generated for", evidence["source"]["revision"])
