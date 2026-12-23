"""Exercise pinned editorial and council candidates in private, fresh local outputs."""
import argparse
import json
import os
from pathlib import Path
import subprocess
import uuid

import engineering
from rehearse_content import digest, inventory, read, require, sha, MIB


def main(content, pack, lf, expanded=False):
    cli = Path("src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll")
    docs = Path("docs/specifications")
    plan = docs / "revision-6.4-profile.json"
    lock = Path("scripts/rehearsal/lf-candidate.lock" if lf else "scripts/rehearsal/old.lock")
    descriptor = docs / "revision-6.3-pack.json"
    if expanded:
        inputs = Path("scripts/candidate624")
        plan, descriptor = inputs / "plan.json", inputs / "pack.json"
        lock = inputs / ("lf.lock" if lf else "windows.lock")
    token = uuid.uuid4().hex
    source, _ = engineering.snapshot()
    cli_digest = sha(read(cli, 8*MIB))
    lock_digest = sha(read(lock, MIB))
    env = dict(os.environ, SOURCE_DATE_EPOCH="1796299200")
    results = {}
    baseline = {}
    legacy_publications = {}

    def run(*args, reject=False):
        result = subprocess.run(["dotnet", cli, *args], env=env, timeout=120, capture_output=True)
        if not reject:
            if result.returncode:
                raise RuntimeError(f"{args[:2]} failed: {result.stderr[:512]!r}")
        else:
            require(result.returncode == 1, "Expected CLI rejection for " + str(args[:2]))

    def record(label, path, selected, research):
        files = inventory(path, 1024, 32*MIB)
        manifest = json.loads(files["manifest.json"])
        summary = json.loads(files["engineering-content.json"])
        publication = manifest["publicationId"]
        require(summary["publicationId"] == publication == json.loads(files["studio-v1.json"])["publicationId"],
                "Unmatched Studio or Engineering output")
        require(summary["profile"] == ("development" if selected else "reference"), "Wrong profile")
        require(summary["selectionDigest"] == (lock_digest if selected else None), "Unexpected selection")
        require(("research-v1.json" in manifest["datasets"]) == research and
                files.get("research-v1.json") == (candidate if research else None), "Unexpected research")
        if expanded:
            def rows(path):
                return json.loads(files[path])
            def unique(records, total):
                ids = {x["id"] for x in records}
                require(len(ids) == len(records) == total, "Duplicate or missing records")
                return ids
            expected = 42 if selected else 22
            studio = rows("studio-v1.json")
            ids = unique(studio["incidents"], expected)
            require(ids == unique(rows("catalog/incidents.json"), expected), "Search index mismatch")
            require(ids == unique(rows("api-v1/incidents-0000.json"), expected), "History API mismatch")
            require(ids == unique(rows("incidents/DK.json") + rows("incidents/DE.json"), expected), "Incident mismatch")
            require(ids == {i["incidentId"] for i in rows("catalog/timeline.json")}, "History timeline mismatch")
            # Legacy virtual commits exist only for the original v1 satire records.
            legacy = {i["id"] for i in studio["incidents"] if i["schemaVersion"] == 1}
            require(legacy == {i["incidentId"] for cc in ("DK", "DE") for i in rows(f"timelines/{cc}.json")}, "Legacy drift")
            unique(rows("sources/index.json"), 51 if selected else 48)
            unique(rows("standards/index.json"), 25 if selected else 15)
            if selected:
                require(summary["externalIncidents"] == 25 and summary["externalSources"] == 13, "Incorrect ownership")
                for node in json.loads(plan.read_bytes())["packs"]:
                    require(set(node["incidents"]) <= ids, "Missing planned incident")
            for path in ["incidents/DK.json", "incidents/DE.json", "api-v1/incidents-0000.json",
                         "standards/index.json", "sources/index.json", "catalog/incidents.json", "catalog/timeline.json"]:
                records = {r.get("id", r.get("incidentId")): r for r in rows(path)}
                original = baseline.setdefault(path, records)
                require(all(records.get(k) == v for k, v in original.items()), "Reference drift in " + path)
                for key in records.keys() - original.keys():
                    item = records[key]
                    if path == "sources/index.json":
                        require(sum(s["url"] == item["url"] for s in records.values()) == 1, "Duplicate new source")
                    if path.startswith("incidents/"):
                        da = item["translations"]["da-DK"]
                        require(da["title"] and da["historicalSummary"] and item["interpretations"] and
                                all(x["translations"]["da-DK"] for x in item["interpretations"] if x["kind"] == "satire"),
                                "Incomplete incident translation")
                        for relation in item["relations"]:
                            target = records[relation["incidentId"]]
                            require(relation["label"] == target["title"] and
                                    da["relationLabels"][target["id"]] == target["translations"]["da-DK"]["title"],
                                    "Unmatched relationship title")
        elif not lf:
            # On Windows the v1 overlay reproduces the reference publication. Only the
            # selector evidence in Studio and Engineering may differ (6.21).
            public = {k: v for k, v in files.items() if k not in ("studio-v1.json", "engineering-content.json")}
            require(legacy_publications.setdefault(research, public) == public, "Legacy publication drift")
        results[label] = dict(publication=publication, selection=summary["selectionDigest"],
                              files=len(files), bytes=sum(map(len, files.values())), digest=digest(files))
        return files

    run("research", "validate", pack)
    candidate = read(pack, 65536)
    study = json.loads(candidate)
    run("validate", "--content-root", content, "--content-sha256",
        json.loads(lock.read_bytes())["inventorySha256"] if expanded else "f19b46497ef6797d231ebc701946ad8cabba1bd410a70987a848d87666e384e4")
    selection = ["development", plan, lock, content, descriptor]
    options = ["--profile", "development", "--plan", plan, "--lock", lock,
               "--source", content, "--descriptor", descriptor]
    run("content", "profiles", "validate", *options)
    for partial in (selection[:2], selection[:4], ["development", plan, "scripts/rehearsal/production.lock", content, descriptor]):
        run("research", "preview", pack, token, *partial, reject=True)
        require(not Path(".artifacts", "research-" + token).exists(), "Partial publication")

    for selected in (False, True):
        group = "locked" if selected else "reference"
        previous = {}
        for label, research in [("before", False), ("preview", True), ("repeat", True), ("rollback", False)]:
            name = uuid.uuid4().hex
            path = Path(".artifacts", ("research-" if research else "") + name)
            if research:
                args = ["research", "preview", pack, name, *(selection if selected else [])]
                run(*args)
                run(*args, reject=True)
            else:
                command = ["content", "profiles", "export", *options] if selected else ["export"]
                run(*command, "--output", path, "--engineering", "v1")
            key = group + "-" + label
            files = record(key, path, selected, research)
            results[key]["directory"] = path.name
            require(previous.setdefault(research, files) == files, "Non-reproducible output")
        before, after = previous[False], previous[True]
        changed = {k for k in before.keys() | after.keys() if before.get(k) != after.get(k)}
        require(changed == {"manifest.json", "api-v1/index.json", "research-v1.json",
                            "studio-v1.json", "engineering-content.json"}, "Unexpected historical drift")
    # Git LF differs from the v1 overlay in the two German standards' line endings.
    require(len({entry["publication"] for entry in results.values()}) == (4 if expanded or lf else 2),
            "Unexpected publication identities")
    require(source == engineering.snapshot()[0], "Engine changed during rehearsal")
    require(sha(read(cli, 8*MIB)) == cli_digest, "CLI changed during rehearsal")
    print(json.dumps(dict(measured=engineering.now(), engine=source, cli=cli_digest, lock=lock_digest,
                          editorialDescriptor=sha(read(descriptor, MIB)),
                          study={key: study[key] for key in ("revision", "source", "engine", "build", "content", "profile", "lock")},
                          selector=sha(read(plan, MIB)), research=sha(candidate),
                          outputs=results, releaseAuthorized=False), indent=2))


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("content", type=Path)
    parser.add_argument("pack", type=Path)
    parser.add_argument("--lf", action="store_true", help="Use the separately recorded Git LF candidate")
    parser.add_argument("--expanded", action="store_true", help="Use the 2.0.0 combined editorial candidate")
    args = parser.parse_args()
    main(args.content.absolute(), args.pack.absolute(), args.lf, args.expanded)
