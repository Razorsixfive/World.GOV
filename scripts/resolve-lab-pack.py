"""Copy the fixed local research candidate from a selected repository revision."""

from __future__ import annotations

import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess
import urllib.request


RELATIVE_FILE = "research/council-1.0.0.json"
REMOTE_URL = (
    "https://raw.githubusercontent.com/Razorsixfive/World.GOV.Experiments/"
    f"main/{RELATIVE_FILE}"
)
MAX_BYTES = 65536


def git(root: Path, *args: str) -> bytes:
    return subprocess.check_output(["git", "-C", str(root), *args], stderr=subprocess.STDOUT)


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("source", choices=("TrustedRemote", "LocalCommit", "LocalWorkingTree"))
    parser.add_argument("repository", type=Path)
    parser.add_argument("destination", type=Path)
    args = parser.parse_args()

    repo = args.repository.resolve(strict=True)
    if not (repo / ".git").exists():
        raise ValueError(f"World.GOV.Experiments checkout not found: {repo}")
    destination = args.destination.absolute()
    if destination.parent.resolve() != Path(".artifacts").resolve() or destination.exists():
        raise ValueError("Lab staging must use a fresh direct child of .artifacts.")
    destination.mkdir()
    try:
        if args.source == "TrustedRemote":
            request = urllib.request.Request(REMOTE_URL, headers={"User-Agent": "World.GOV-local-preview"})
            with urllib.request.urlopen(request, timeout=30) as response:
                if response.status != 200:
                    raise ValueError("The trusted Experiments main file is unavailable.")
                data = response.read(MAX_BYTES + 1)
            revision = "remote main"
        elif args.source == "LocalCommit":
            branch = git(repo, "branch", "--show-current").decode("utf-8").strip()
            if branch != "main":
                raise ValueError("The committed Lab preview requires the World.GOV.Experiments main branch.")
            revision = git(repo, "rev-parse", "--verify", "HEAD").decode("ascii").strip()
            data = git(repo, "show", f"HEAD:{RELATIVE_FILE}")
        else:
            revision = git(repo, "rev-parse", "--verify", "HEAD").decode("ascii").strip()
            source_file = repo / RELATIVE_FILE
            if source_file.is_symlink() or not source_file.is_file():
                raise ValueError("The Lab working tree must contain a regular research candidate file.")
            data = source_file.read_bytes()

        if not data or len(data) > MAX_BYTES:
            raise ValueError("The selected Lab candidate exceeds the supported size limit.")
        output = destination / "council-1.0.0.json"
        with output.open("xb") as stream:
            stream.write(data)
            stream.flush()
            os.fsync(stream.fileno())
        digest = hashlib.sha256(data).hexdigest()
        print(json.dumps({
            "candidate": "council-1.0.0",
            "mode": args.source,
            "sha256": digest,
            "source": revision,
        }, separators=(",", ":")))
    except Exception:
        import shutil

        shutil.rmtree(destination, ignore_errors=True)
        raise
    return 0


if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except (OSError, ValueError, subprocess.CalledProcessError) as error:
        print(f"Lab source selection failed: {error}")
        raise SystemExit(1)
