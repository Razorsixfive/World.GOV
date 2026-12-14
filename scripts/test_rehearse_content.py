"""Run from the engine with python -m unittest discover -s scripts."""
import contextlib
import io
import json
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

import rehearse_content as gate


class RehearsalTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        self.pins = json.loads((gate.POLICY / "proposal.json").read_bytes())

    def test_revision_and_revocation(self):
        args = [self.pins["engine"], self.pins["content"], False, gate.PROPOSAL]
        self.assertEqual(self.pins, gate.policy(*args))
        for index, value in [(0, ""), (0, "main"), (1, "0"*40), (2, True),
                             (3, "revoked"), (3, "0"*64)]:
            changed = args.copy()
            changed[index] = value
            with self.assertRaises(ValueError):
                gate.policy(*changed)

    def test_tampered_policy_and_lock(self):
        for file in gate.POLICY.iterdir():
            (self.root / file.name).write_bytes(file.read_bytes())
        with patch.object(gate, "POLICY", self.root):
            for file in ["final.lock", "proposal.json"]:
                (self.root / file).write_text('{"releaseAuthorized":true}')
                with self.assertRaises(ValueError):
                    gate.policy(self.pins["engine"], self.pins["content"], False, gate.PROPOSAL)

    def test_submitted_commands_never_run(self):
        args = ["--engine", self.pins["engine"], "--content", self.pins["content"],
                "--active", gate.PROPOSAL, "--work", str(self.root / "work"),
                "--source", ".", "--data", ".", "--feed", "."]
        for request in [["publish"], ["deploy"], ["government"], ["validate", "--write"],
                        ["train"], ["validate", "--profile", "production"]]:
            with patch("sys.argv", ["gate", *request, *args]), patch.object(gate, "rehearse") as run:
                with self.assertRaises(SystemExit), contextlib.redirect_stderr(io.StringIO()):
                    gate.main()
                run.assert_not_called()

    def test_pinned_disclosures(self):
        old, new, prod = [json.loads((gate.POLICY / (name + ".lock")).read_bytes())
                          for name in ("old", "final", "production")]
        self.assertEqual("engine", prod["selection"]["origin"])
        self.assertEqual("production", prod["selection"]["profile"])
        self.assertEqual("development", new["selection"]["profile"])
        self.assertEqual("override", new["selection"]["origin"])
        self.assertNotEqual(old["selection"].pop("descriptorSha256"),
                            new["selection"].pop("descriptorSha256"))
        self.assertEqual(old, new)

    def test_extra_code_and_changed_guidance_fail_before_build(self):
        source = self.root / "source"
        source.mkdir()
        (source / "LICENSE").write_bytes(b"old")
        pin = gate.digest({"LICENSE": b"old"})
        for name in ["Directory.Build.targets", "LICENSE"]:
            file = source / name
            file.write_bytes(b"new")
            with self.assertRaises(ValueError):
                gate.snapshot(source, self.root / "stage", pin)
            self.assertFalse((self.root / "stage").exists())
            file.unlink()

    def test_limits_and_links(self):
        path = self.root / "data"
        path.write_bytes(b"12")
        self.assertEqual({"data": b"12"}, gate.inventory(self.root, 1, 2))
        for count, size in [(0, 2), (1, 1)]:
            with self.assertRaises(ValueError):
                gate.inventory(self.root, count, size)
        (self.root / "link").hardlink_to(path)
        with self.assertRaises(ValueError):
            gate.inventory(self.root, 2, 4)

    def test_interrupted_missing_corrupt_and_mixed_stages(self):
        files = {"manifest.json": b'{"publicationId":"a"}', "page": b"original"}
        pin = gate.digest(files)
        for key, data in files.items():
            with self.assertRaises(ValueError):
                gate.verify_output(self.root, pin)
            (self.root / key).write_bytes(data)
        self.assertEqual("a", gate.verify_output(self.root, pin))
        for key, data in [("manifest.json", b'{"publicationId":"b"}'), ("page", b"broken")]:
            (self.root / key).write_bytes(data)
            with self.assertRaises(ValueError):
                gate.verify_output(self.root, pin)
            (self.root / key).write_bytes(files[key])


if __name__ == "__main__":
    unittest.main()
