"""Reproduce the reviewed engineering snapshot. Run from the repository root."""
import hashlib
import json
import re
import subprocess
import sys
import xml.etree.ElementTree as ET
from pathlib import Path, PurePosixPath

PIN = "81905037cb6b36b11a0b02d68c544bfe40bdd531"
RECORD = Path("docs/specifications/revision-5.17-baseline.json")
PROJECTS = ("Denmark.NET", "World.GOV.Analyzers", "World.GOV.Cli", "World.GOV.Core",
            "World.GOV.Mcp", "World.GOV.Tooling", "World.GOV.Web",
            "World.GOV.Analyzers.Tests", "World.GOV.Tests")


def require(ok):
    if not ok:
        raise ValueError("Unexpected engineering evidence. Review the input and measurement scope.")


def inventory():
    tree = subprocess.check_output(["git", "--no-replace-objects", "ls-tree", "-rl", PIN,
                                    "src", "tests", "docs", "countries"], timeout=30)
    require(len(tree) <= 2_000_000)
    sizes, blobs = {}, {}
    for entry in tree.decode().splitlines():
        meta, name = entry.split("\t", 1)
        mode, kind, oid, size = meta.split()
        require(kind == "blob" and mode in ("100644", "100755"))
        sizes[name] = int(size)
        if name.startswith(("src/", "tests/")) and name.endswith((".csproj", ".cs", ".razor")):
            blobs[name] = oid
    require(sum(sizes[p] for p in blobs) <= 32 * 1024**2)
    raw = subprocess.check_output(["git", "--no-replace-objects", "cat-file", "--batch"], timeout=30,
                                  input="".join(oid + "\n" for oid in blobs.values()).encode())
    files, offset = {}, 0
    for name in blobs:
        start = raw.index(b"\n", offset) + 1
        files[name] = raw[start:start + sizes[name]].decode("utf-8-sig")
        offset = start + sizes[name] + 1
    return sizes, files


def extract(directory):
    """Reduce trusted local VSTest and benchmark results to the reviewed fields."""
    reports = list((directory / "trx").glob("*.trx"))
    require(len(reports) == 2)
    runs = []
    for path in reports:
        require(path.stat().st_size <= 2 * 1024**2)
        tree = ET.parse(path)
        require(tree.find("{*}Times").get("start").startswith("2026-12-12T"))
        summary = tree.find("{*}ResultSummary")
        require(summary.get("outcome") == "Completed")
        counters = summary.find("{*}Counters")
        runs.append([int(counters.get(k)) for k in ("total", "passed", "failed", "notExecuted")])
    path = directory / "benchmark.json"
    require(path.stat().st_size <= 65536)
    bench = json.loads(path.read_bytes())
    require(bench["profile"] == "large" and bench["runtime"] == ".NET 10.0.15"
            and bench["architecture"] == "X64" and bench["logicalProcessors"] == 12)
    return dict(commit=PIN, date="2026-12-12", tests=sorted(runs), seed=bench["seed"],
                countries=bench["countries"], incidents=bench["incidents"],
                exports=[{k: row[k] for k in ("exportMs", "artifactBytes", "peakWorkingSetBytes")}
                         for row in bench["passes"]])


def measurements(path):
    # Bind local observations to the reviewed record, independent of JSON formatting.
    require(path.stat().st_size <= 4096)
    data = json.loads(path.read_text(encoding="utf-8"))
    digest = hashlib.sha256(json.dumps(data, sort_keys=True).encode()).hexdigest()
    require(data["commit"] == PIN and digest == "8c5e1015141d3649d3980d81fc8018f066d622b5b590e7b6083d549abeb0c6ab")
    total, passed, failed, skipped = map(sum, zip(*data["tests"], strict=True))
    require(total == passed + failed + skipped)
    first, second = data["exports"]
    require(first["artifactBytes"] == second["artifactBytes"])
    return dict(Passed=passed, Failed=failed, Skipped=skipped, FirstMs=round(first["exportMs"]),
                SecondMs=round(second["exportMs"]), PublicationBytes=first["artifactBytes"])


def generate():
    sizes, files = inventory()
    docs = [p for p in sizes if p.startswith("docs/") and p.endswith(".md")]
    incidents = [p for p in sizes if re.fullmatch(r"countries/[^/]+/incidents/[^/]+\.json", p)]
    tools = [len(re.findall(r"^ +yield return (?:Define|Stage)\(", files[f"src/World.GOV.Mcp/{name}.cs"], re.M))
             for name in ("Discovery", "DraftTools")]
    metrics = dict(DocumentationBytes=sum(sizes[p] for p in docs),
                   Decisions=sum(p.startswith("docs/architecture/ADR-") for p in docs),
                   IncidentBytes=sum(sizes[p] for p in incidents), Incidents=len(incidents),
                   ReadTools=tools[0], DraftTools=tools[1])
    metrics.update(measurements(RECORD))
    paths = {PurePosixPath(p).stem: p for p in files if p.endswith(".csproj")}
    require(set(paths) == set(PROJECTS))
    rows = []
    for project in PROJECTS:
        path = paths[project]
        folder = str(PurePosixPath(path).parent) + "/"
        lines = sum(len(text.splitlines()) for p, text in files.items()
                    if p.startswith(folder) and p.endswith((".cs", ".razor")))
        refs = sorted(PurePosixPath(node.attrib["Include"].replace("\\", "/")).stem
                      for node in ET.fromstring(files[path]).iter("ProjectReference"))
        require(set(refs) <= set(PROJECTS))
        rows.append(f'        ("{project}", {lines}, "{", ".join(refs)}"),')
    return "\n".join([
        "// Generated by scripts/engineering.py from committed Git blobs.",
        "namespace World.GOV.Web.Services;", "", "internal static class EngineeringInventory", "{",
        f'    internal const string Commit = "{PIN}";',
        *(f"    internal const int {key} = {value};" for key, value in metrics.items()),
        "    internal static readonly (string Name, int Lines, string References)[] Projects =",
        "    [", *rows, "    ];", "}", ""])


if __name__ == "__main__":
    path = Path("src/World.GOV.Web/Services/EngineeringInventory.g.cs")
    output = generate()
    if sys.argv[1:] == ["--write"]:
        path.write_text(output, encoding="utf-8", newline="\n")
    else:
        require(path.read_text(encoding="utf-8") == output)
        if sys.argv[1:]:
            require(len(sys.argv) == 3 and sys.argv[1] == "--verify-run")
            require(extract(Path(sys.argv[2])) == json.loads(RECORD.read_bytes()))
