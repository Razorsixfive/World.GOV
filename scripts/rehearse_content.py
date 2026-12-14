"""Offline release rehearsal. Run only from a separately trusted engine checkout."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import stat
import subprocess
import sys
import time
import tempfile
import uuid

POLICY = Path(__file__).resolve().with_name("rehearsal")
PROPOSAL = "0e29806eff6ca9c4a9bcbf490c8d3aec7fd674fef13546d9f54f40f6981039a1"
MIB = 1024 * 1024


def require(condition, message):
    if not condition:
        raise ValueError(message)


def sha(data):
    return hashlib.sha256(data).hexdigest()


def inspect(path):
    info = path.lstat()
    require(not getattr(info, "st_file_attributes", 0) & stat.FILE_ATTRIBUTE_REPARSE_POINT
            and not stat.S_ISLNK(info.st_mode), "Linked input")
    return info


def read(path, limit):
    info = inspect(path)
    require(stat.S_ISREG(info.st_mode) and info.st_nlink == 1 and info.st_size <= limit,
            "Expected bounded private file")
    with path.open("rb") as stream:
        data = stream.read(limit + 1)
    require(len(data) == info.st_size, "Input changed")
    return data


def inventory(root, entries, limit):
    """Read once, never copy or execute anything before the whole digest agrees."""
    files = {}
    pending = [root]
    while pending:
        directory = pending.pop()
        require(stat.S_ISDIR(inspect(directory).st_mode), "Expected directory")
        with os.scandir(directory) as children:
            for child in children:
                entries -= 1
                path = Path(child.path)
                name = path.relative_to(root)
                require(name.as_posix().isprintable(), "Invalid inventory path")
                require(entries >= 0 and len(name.parts) <= 16, "Inventory limit")
                if stat.S_ISDIR(inspect(path).st_mode):
                    pending.append(path)
                else:
                    data = read(path, limit)
                    limit -= len(data)
                    files[name.as_posix()] = data
    return files


def digest(files):
    return sha("".join(f"{sha(data)}  {name}\n" for name, data in sorted(files.items())).encode())


def snapshot(source, target, expected, entries=1024, limit=32*MIB):
    files = inventory(source, entries, limit)
    require(digest(files) == expected, "Snapshot drift")
    target.mkdir()
    for name, data in files.items():
        path = target / name
        path.parent.mkdir(parents=True, exist_ok=True)
        with path.open("xb") as stream:
            stream.write(data)


def policy(engine, content, previous, active):
    data = read(POLICY / "proposal.json", 16384)
    require(sha(data) == PROPOSAL == active, "Stale or revoked proposal")
    pins = json.loads(data)
    require(pins["engine" if not previous else "previous"] == engine and pins["content"] == content,
            "Revision mismatch")
    require(pins["rights"] == "withheld" and pins["releaseAuthorized"] is False, "Preview only")
    for name, expected in pins["locks"].items():
        lock = read(POLICY / (name + ".lock"), 65536)
        require(sha(lock) == expected and json.loads(lock)["releaseAuthorized"] is False,
                "Invalid preview lock")
    return pins


def verify_output(directory, expected):
    files = inventory(directory, 1024, 8*MIB)
    require(digest(files) == expected, "Missing, mixed or changed publication")
    return json.loads(files["manifest.json"])["publicationId"]


def private_store():
    path = Path(tempfile.gettempdir()) / ("worldgov-packs-" + uuid.uuid4().hex)
    path.mkdir(mode=0o700)
    return path


def rehearse(args):
    previous = args.mode == "rollback"
    pins = policy(args.engine, args.content, previous, args.active)
    work = args.work.absolute()
    work.mkdir(mode=0o700)
    engine, content = work / "engine", work / "content"
    snapshot(args.source, engine, pins["previousTree" if previous else "engineTree"])
    snapshot(args.data, content, pins["contentTree"], 32, 2*MIB)
    require((content / "VERSION").read_text().strip() == pins["version"], "Wrong version")
    env = {k: v for k, v in os.environ.items() if not k.startswith(("GITHUB_", "ACTIONS_"))}
    env.update(SOURCE_DATE_EPOCH="1796299200", GITHUB_REPOSITORY="Razorsixfive/World.GOV",
               GITHUB_REF_NAME="main", DOTNET_CLI_TELEMETRY_OPTOUT="1")

    def run(*command):
        start = time.monotonic()
        for attempt in range(3):
            result = subprocess.run(["dotnet", *command], cwd=engine, env=env, timeout=180,
                                    stderr=subprocess.PIPE)
            sys.stderr.buffer.write(result.stderr)
            if not result.returncode:
                break
            if (sys.platform != "win32" or command[1:4] != ("content", "profiles", "export")
                    or b"\\.artifacts\\profile-" not in result.stderr
                    or b"is denied" not in result.stderr or attempt == 2
                    or command[command.index("--output") + 1].exists()):
                result.check_returncode()
            print("Transient stage access denied. Retrying with a fresh stage.", flush=True)
            time.sleep(2)
        print(command[0:3], round(time.monotonic()-start, 3), flush=True)

    run("build", "src/World.GOV.Cli", "-c", "Release", "--source", args.feed.absolute(),
        "-p:NuGetAudit=false", "--disable-build-servers")
    cli = "src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll"
    profiles = [cli, "content", "profiles"]
    docs = engine / "docs/specifications"
    old = ["--source", content, "--descriptor", docs / "revision-6.3-pack.json",
           "--plan", docs / "revision-6.4-profile.json", "--lock", POLICY / "old.lock"]
    dev = ["--profile", "development"]
    prod = ["--profile", "production", "--plan", docs / "revision-6.4-production.json",
            "--lock", POLICY / "production.lock"]
    run(*profiles, "validate", *dev, *old)
    if args.mode == "validate":
        return {"content": pins["content"], "releaseAuthorized": False}

    run(*profiles, "validate", *prod)
    modes = {"production": prod, "original": dev + old}
    if not previous:
        migration = [cli, "content", "migrations"]
        backup = ["--backup-sha256", pins["backup"]]
        store, recovery = private_store(), private_store()
        print("Private migration stores", store, recovery, flush=True)
        run(*migration, "apply", *old, "--pack-store", store, *backup)

        def selection(path, lock):
            return ["--source", path / "data", "--descriptor", path / "pack.json",
                    "--plan", path / "plan.json", "--lock", lock]

        saved = store / "backup"
        run(*migration, "restore", *selection(saved, saved / "content.lock.json"),
            "--pack-store", recovery, *backup)
        restored = recovery / "restored"
        require(inventory(saved, 40, 3*MIB) == inventory(restored, 40, 3*MIB), "Restore drift")
        modes["restored"] = dev + selection(restored, restored / "content.lock.json")
        modes["candidate"] = dev + selection(store / "view", POLICY / "final.lock")

    results = {}
    for number, pin in pins["states"].items():
        archive, state = work / ("archive" + number), work / (number + ".json")
        snapshot(args.archives / number / "archive", archive, pin["archive"], 512, 8*MIB)
        run(cli, "government", "state", "restore", "--archive", archive, "--state", state)
        for mode, options in modes.items():
            output = engine / ".artifacts" / (mode + number)
            run(*profiles, "export", *options, "--government-state", state,
                "--output", output, "--build-status", "succeeded")
            run(cli, "government", "verify-publication", "--state", state, "--data", output)
            require(sha(read(state, 4*MIB)) == pin["state"][sys.platform], "State drift")
            results[mode + number] = verify_output(output, pin[sys.platform])
    return {"publications": results, "releaseAuthorized": False}


def main():
    parser = argparse.ArgumentParser(description=__doc__, allow_abbrev=False)
    parser.add_argument("mode", choices=["validate", "candidate", "rollback"])
    for key in ["engine", "content", "active"]:
        parser.add_argument("--" + key, required=True)
    for key in ["source", "data", "work", "feed", "archives"]:
        parser.add_argument("--" + key, type=Path, required=key != "archives")
    args = parser.parse_args()
    if args.mode != "validate" and not args.archives:
        parser.error("Provide isolated archive fixtures")
    result = rehearse(args)
    with (args.work / "preview.json").open("x", encoding="utf-8") as report:
        json.dump(result, report, sort_keys=True, indent=2)


if __name__ == "__main__":
    main()
