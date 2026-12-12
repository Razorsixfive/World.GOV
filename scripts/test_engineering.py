"""Run with python scripts/test_engineering.py from a checkout containing the pin."""
import json
import tempfile
import unittest
from pathlib import Path

import engineering


class EngineeringTests(unittest.TestCase):
    def test_inventory_matches_portal(self):
        output = engineering.generate()
        self.assertEqual(output, Path("src/World.GOV.Web/Services/EngineeringInventory.g.cs").read_text())
        page = Path("src/World.GOV.Web/Pages/Engineering.razor").read_text(encoding="utf-8")
        for project in engineering.PROJECTS:
            self.assertIn(f'["{project}"]', page)
        self.assertLess(len(output.encode()), 4096)

    def test_unreviewed_evidence_never_replaces_snapshot(self):
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory) / "record.json"
            with self.assertRaises(FileNotFoundError):
                engineering.measurements(path)
            record = json.loads(engineering.RECORD.read_bytes())
            for change in ({"commit": "f" * 40}, {"date": "2000-01-01"}, {"tests": []},
                           {"tests": [[317, 316, 1, 0]]}, {"label": "<script>bad()</script>"},
                           {"exports": []}, {"path": "x" * 4096}):
                with self.subTest(field=next(iter(change))):
                    path.write_text(json.dumps(record | change))
                    with self.assertRaises(ValueError):
                        engineering.measurements(path)


if __name__ == "__main__":
    unittest.main()
