#!/usr/bin/env python3
"""Focused regression tests for the GUI Pages artifact validator."""
from __future__ import annotations

import json
import importlib.util
import tempfile
import unittest
from pathlib import Path

validator_path = Path(__file__).with_name("validate-pages.py")
spec = importlib.util.spec_from_file_location("gui_pages_validator", validator_path)
if spec is None or spec.loader is None:
    raise RuntimeError(f"Could not load Pages validator from {validator_path}")
validator = importlib.util.module_from_spec(spec)
spec.loader.exec_module(validator)
validate = validator.validate


class PagesValidatorTests(unittest.TestCase):
    def setUp(self) -> None:
        self.temp = tempfile.TemporaryDirectory()
        self.root = Path(self.temp.name)
        evidence = {
            "schema": "singularity-workshop.pages-build-evidence.v1",
            "repository": "TrentBest/TheSingularityWorkshop.GUI",
            "source": {"sha": "a" * 40, "ref": "refs/heads/development", "event": "push"},
            "workflow": {
                "runId": 123,
                "runAttempt": 1,
                "runUrl": "https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/123",
            },
            "inputs": {"visualizeSourceSha": "b" * 40},
            "evidenceScope": ["built", "not a deployment receipt"],
        }
        (self.root / "build-evidence.json").write_text(json.dumps(evidence), encoding="utf-8")

    def tearDown(self) -> None:
        self.temp.cleanup()

    def test_valid_same_page_and_cross_page_fragments_pass(self) -> None:
        (self.root / "index.html").write_text(
            '<a href="#welcome">same page</a><a href="guide.html#details">guide</a>'
            '<h1 id="welcome">Welcome</h1>',
            encoding="utf-8",
        )
        (self.root / "guide.html").write_text('<section id="details">Details</section>', encoding="utf-8")
        failures, count = validate(self.root)
        self.assertEqual(2, count)
        self.assertEqual([], failures)

    def test_missing_local_fragment_fails(self) -> None:
        (self.root / "index.html").write_text('<a href="#not-here">broken</a>', encoding="utf-8")
        failures, _ = validate(self.root)
        self.assertTrue(any("missing HTML fragment" in item for item in failures))

    def test_duplicate_ids_fail(self) -> None:
        (self.root / "index.html").write_text(
            '<div id="repeat"></div><span id="repeat"></span>', encoding="utf-8"
        )
        failures, _ = validate(self.root)
        self.assertTrue(any("duplicate id='repeat'" in item for item in failures))


if __name__ == "__main__":
    unittest.main()
