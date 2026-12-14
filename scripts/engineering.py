"""Offline, opt-in engineering projection. Run from a trusted engine checkout."""
import argparse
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
LANGUAGES = {".cs": "CSharp", ".razor": "Razor", ".css": "CSS", ".js": "JavaScript",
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


def save(path, value):
    data = encode(value)
    require(len(data) <= 65536)
    plain(path).parent.mkdir(parents=True, exist_ok=True)
    with tempfile.NamedTemporaryFile(dir=path.parent, delete=False) as out:
        out.write(data)
    os.replace(out.name, path)


def output(*args):
    return subprocess.check_output(args, timeout=60, encoding="utf8", env=dict(os.environ, DOTNET_CLI_UI_LANGUAGE="en-US")).strip()


def git(*args):
    return output("git", "--no-replace-objects", "-c", "core.safecrlf=false", *args)


def revision(text):
    match = re.search(r"^\*\*Revision ([0-9]+(?:\.[0-9]+)+)\b", text, re.M)
    require(match)
    return match[1]


def snapshot():
    paths = git("ls-files", "-z", "--cached", "--others", "--exclude-standard", "--",
                "src", "tests", "scripts", "docs", "schemas", ".github", "*.sln", "*.props",
                "*.targets", "global.json", "NuGet.config").split("\0")
    require(len(paths) <= 12000)
    files, total = {}, 0
    fingerprint = hashlib.sha256()
    for name in sorted(set(filter(None, paths))):
        path = PurePosixPath(name)
        if any(part.lower() in EXCLUDED for part in path.parts) or name.endswith((".g.cs", ".generated.cs", ".min.js", ".min.css")):
            continue
        if path.suffix not in (*LANGUAGES, ".csproj", ".md", ".sln", ".json", ".props", ".targets", ".yml", ".config", ".lock"):
            continue
        if not plain(Path(name)).exists():
            continue
        data = read(Path(name), 4 << 20)
        total += len(data)
        require(total <= 64 << 20)
        files[name] = data
        fingerprint.update(name.encode() + b"\0" + hashlib.sha256(data).digest())
    status = git("status", "--porcelain", "--untracked-files=all")
    fingerprint.update(status.encode())
    # Include edited tracked inputs outside the inventory (e.g. authored records).
    changed = git("diff", "--no-ext-diff", "HEAD", "--name-only", "-z", "--diff-filter=AMR").split("\0")
    changed += git("ls-files", "-z", "--others", "--exclude-standard", "--", "countries", "locales", "government").split("\0")
    for name in sorted(set(changed)):
        if name and name not in files:
            data = read(Path(name), 8 << 20)
            total += len(data)
            require(total <= 96 << 20)
            fingerprint.update(name.encode() + b"\0" + hashlib.sha256(data).digest())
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


def inventory(files):
    rows = projects(files)
    counts = {}
    docs = [p for p in files if p.startswith("docs/") and p.endswith(".md")]
    for path, data in files.items():
        language = LANGUAGES.get(PurePosixPath(path).suffix)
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
    reports = [m[1] for p in docs if (m := re.fullmatch(r"docs/specifications/revision-([0-9.]+)-implementation.md", p))]
    return dict(projects=rows, languages=[counts[k] for k in sorted(counts)],
                documentation=sum(len(files[p]) for p in docs),
                decisions=sum(p.startswith("docs/architecture/ADR-") for p in docs),
                schemas=sum(p.startswith("schemas/") and p.endswith(".schema.json") for p in files),
                reports=sorted(reports, key=lambda v: tuple(map(int, v.split("."))), reverse=True)[:24])


def reviewed(folder=REVIEW):
    index = load(folder / "admission.json")
    require(set(index) == {"format", "records"} and index["format"] == 1 and len(index["records"]) <= 49)
    history, benchmarks, research = [], [], None
    for name, digest in sorted(index["records"].items()):
        require(re.fullmatch(r"(verification|benchmark|research)-[0-9]+(?:\.[0-9]+)+\.json", name))
        record = load(folder / name)
        require(hashlib.sha256((json.dumps(record, indent=2) + "\n").encode()).hexdigest() == digest)
        dt.date.fromisoformat(record["date"])
        if name.startswith("verification"):
            validate(wire.verification, record)
            require(len({s["name"] for s in record["suites"]}) == len(record["suites"]))
            require(record["suites"] and not record["errors"] and not any(s["failed"] for s in record["suites"]))
            history.append(record)
        elif name.startswith("benchmark"):
            validate(wire.benchmark, record)
            require(record["passes"])
            benchmarks.append(record)
        else:
            validate(wire.research, record)
            require(research is None)
            research = record
    return dict(history=sorted(history, key=lambda r: r["date"], reverse=True),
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
    names = [s["name"] for s in run["suites"]]
    require(names == sorted(set(names)))
    for row in run["suites"]:
        require((row["mcp"] or 0) <= row["passed"] and row["passed"] + row["failed"] + row["skipped"] > 0)
    if run["tests"]:
        require(run["build"] and names and not any(s["failed"] for s in run["suites"]))
        if run["source"] == source:
            require(names == sorted(p["name"] for p in projects(files) if p["test"]))
    require(not run["build"] or not run["errors"])


def verify(ci):
    source, files = snapshot()
    require(not ci or (os.getenv("GITHUB_ACTIONS") == "true" and not source["dirty"] and source["commit"] == os.getenv("GITHUB_SHA")))
    plain(PRIVATE).mkdir(exist_ok=True, parents=True)
    env = dict(os.environ, DOTNET_CLI_UI_LANGUAGE="en-US")
    run = dict(format=1, source=source, channel="ci" if ci else "local", os=platform.system(),
               sdk=output("dotnet", "--version"), runtime=output("dotnet", "--info").split("Host:")[-1].split()[1],
               time=now(), build=None, warnings=None, errors=None, suites=[], tests=None, validation=None)
    validate(wire.run, run)
    # Mark the attempt as incomplete before starting the build.
    record_receipt("attempt.json", run)
    with tempfile.TemporaryDirectory(dir=PRIVATE) as directory:
        directory = Path(directory).absolute().relative_to(Path.cwd())
        try:
            build = subprocess.run(["dotnet", "build", "World.GOV.sln", "-c", "Release", "-m:1", "--no-restore"],
                                   env=env, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=900)
            log = build.stdout.decode(errors="replace")
            print(log, flush=True)
            run["build"] = build.returncode == 0
            for key, label in [("warnings", "Warning"), ("errors", "Error")]:
                matches = re.findall(r"^\s*(\d+) " + label + r"\(s\)\s*$", log, re.M)
                if matches:
                    run[key] = int(matches[-1])
            if run["build"]:
                result = subprocess.run(["dotnet", "test", "World.GOV.sln", "-c", "Release", "--no-build",
                                         "-m:1", "--logger", "trx;LogFilePrefix=engineering",
                                         "--results-directory", directory], env=env, timeout=2400)
                run["tests"] = False if result.returncode else None
                reports = sorted(directory.glob("*.trx"))
                require(0 < len(reports) <= 128)
                rows = sorted(map(suite, reports), key=lambda s: s["name"])
                require([s["name"] for s in rows] == sorted(p["name"] for p in projects(files) if p["test"]))
                run["suites"] = rows
                run["tests"] = result.returncode == 0 and not any(s["failed"] for s in rows)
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


def check_browser(executable):
    # The operator supplies a trusted local browser, never a path from evidence.
    site = Path(".artifacts/engineering-site/wwwroot")
    evidence = load(site / "data/engineering-v1.json")
    validate(wire.schema, evidence)
    require(evidence["source"] == snapshot()[0] and evidence["browser"] is None)
    require(load(site / "data/manifest.json")["publicationId"] == evidence["content"]["publicationId"])
    require(executable.is_absolute() and executable.is_file())
    env = dict(os.environ, WORLDGOV_BROWSER_ENGINEERING="1", WORLDGOV_BROWSER_CANONICAL_PAGES="1")
    require(not env.get("WORLDGOV_BROWSER_SCALE_DATA"))
    digest = hashlib.sha256(encode(evidence)).hexdigest()
    result = subprocess.run(["node", "scripts/Test-InstitutionalPortal.mjs", site, executable],
                            env=env, timeout=600)
    record_receipt("browser.json", dict(digest=digest, time=now(), passed=result.returncode == 0))
    return result.returncode


def receipt(file):
    record = load(PRIVATE / file)
    require(set(record) == {"sha256", "observation"})
    value = record["observation"]
    require(record["sha256"] == hashlib.sha256(encode(value)).hexdigest())
    return value


def record_receipt(file, value):
    # Integrity within a private runner directory. The trusted job establishes origin.
    save(PRIVATE / file, dict(sha256=hashlib.sha256(encode(value)).hexdigest(), observation=value))


def generate(data, receipts=False, ci=False):
    source, files = snapshot()
    manifest = load(data / "manifest.json")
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
    result = dict(format=1, source=source, browser=None, measured=manifest["generatedAt"][:19] + "Z",
                  mcp=mcp, manifestVersion=manifest["schemaVersion"], historyVersion=history and history["schemaVersion"],
                  content=content, attempt=attempt, previous=previous, **inventory(files), **reviewed())
    if ci:
        require(receipts and attempt["channel"] == "ci" and successful(attempt) and attempt["source"] == source
                and not source["dirty"] and source["commit"] == os.getenv("GITHUB_SHA")
                and content["profile"] == "reference" and content["selectionDigest"] is None)
    elif receipts and plain(PRIVATE / "browser.json").exists():
        browser = receipt("browser.json")
        if browser.pop("digest") == hashlib.sha256(encode(result)).hexdigest():
            result["browser"] = browser
    validate(wire.schema, result)
    save(data / "engineering-v1.json", result)
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--verify", action="store_true")
    parser.add_argument("--ci", action="store_true")
    parser.add_argument("--receipts", action="store_true")
    parser.add_argument("--browser", type=Path)
    parser.add_argument("--data", type=Path, default=DATA)
    args = parser.parse_args()
    if args.browser:
        raise SystemExit(check_browser(args.browser))
    if args.verify:
        verify(args.ci)
    else:
        require(args.data == DATA or (args.data.parent == Path(".artifacts") and re.fullmatch("[A-Za-z0-9_-]+", args.data.name)))
        evidence = generate(args.data, args.receipts, args.ci)
        print("Engineering evidence generated for", evidence["source"]["revision"])
