#!/usr/bin/env python3
"""Validate that every local HTML resource reference resolves inside a Pages artifact."""
from __future__ import annotations

import argparse
import json
import re
from html.parser import HTMLParser
from pathlib import Path
from urllib.parse import unquote, urlsplit


class ResourceParser(HTMLParser):
    def __init__(self) -> None:
        super().__init__(convert_charrefs=True)
        self.references: list[tuple[str, str]] = []

    def handle_starttag(self, tag: str, attrs: list[tuple[str, str | None]]) -> None:
        for name, value in attrs:
            if name.lower() in {"href", "src", "poster", "data"} and value:
                self.references.append((name.lower(), value.strip()))


def resolve_reference(root: Path, page: Path, attribute: str, value: str) -> Path | None:
    parsed = urlsplit(value)
    if parsed.scheme or parsed.netloc or not parsed.path:
        return None
    raw_path = unquote(parsed.path)
    target = (root / raw_path.lstrip("/")) if raw_path.startswith("/") else (page.parent / raw_path)
    target = target.resolve()
    root = root.resolve()
    if target != root and root not in target.parents:
        raise ValueError(f"resource escapes Pages root: {value}")
    if target.is_dir():
        target = target / "index.html"
    return target


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--root", type=Path, default=Path("_site"))
    args = parser.parse_args()
    root = args.root.resolve()
    if not root.is_dir():
        raise SystemExit(f"Pages root does not exist: {root}")

    failures: list[str] = []
    evidence_path = root / "build-evidence.json"
    if not evidence_path.is_file():
        failures.append("build-evidence.json is missing from the Pages artifact")
    else:
        try:
            evidence = json.loads(evidence_path.read_text(encoding="utf-8"))
            source = evidence["source"]
            workflow = evidence["workflow"]
            inputs = evidence["inputs"]
            run_id = workflow["runId"]
            if evidence.get("schema") != "singularity-workshop.pages-build-evidence.v1":
                raise ValueError("unexpected evidence schema")
            if evidence.get("repository") != "TrentBest/TheSingularityWorkshop.GUI":
                raise ValueError("unexpected evidence repository")
            if not re.fullmatch(r"[0-9a-f]{40}", source["sha"], re.IGNORECASE):
                raise ValueError("source SHA must be a full 40-character commit")
            if not source.get("ref") or not source.get("event"):
                raise ValueError("source ref and event are required")
            if not isinstance(run_id, int) or run_id <= 0:
                raise ValueError("workflow runId must be a positive integer")
            if not isinstance(workflow.get("runAttempt"), int) or workflow["runAttempt"] <= 0:
                raise ValueError("workflow runAttempt must be a positive integer")
            expected_run_url = (
                f"https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/{run_id}"
            )
            if workflow.get("runUrl") != expected_run_url:
                raise ValueError("workflow runUrl does not match repository and runId")
            if not re.fullmatch(r"[0-9a-f]{40}", inputs["visualizeSourceSha"], re.IGNORECASE):
                raise ValueError("Visualize source SHA must be a full 40-character commit")
            if not isinstance(evidence.get("evidenceScope"), list) or len(evidence["evidenceScope"]) < 2:
                raise ValueError("evidenceScope must explain validation and publication limits")
        except (KeyError, TypeError, ValueError, json.JSONDecodeError) as error:
            failures.append(f"build-evidence.json is invalid: {error}")
    pages = sorted(root.rglob("*.html"))
    if not pages:
        raise SystemExit(f"No HTML pages found under {root}")

    for page in pages:
        document = ResourceParser()
        document.feed(page.read_text(encoding="utf-8"))
        for attribute, value in document.references:
            try:
                target = resolve_reference(root, page, attribute, value)
            except ValueError as error:
                failures.append(f"{page.relative_to(root)}: {error}")
                continue
            if target is not None and not target.is_file():
                failures.append(
                    f"{page.relative_to(root)}: {attribute}={value!r} "
                    f"does not resolve to {target.relative_to(root) if target.is_relative_to(root) else target}"
                )

    if failures:
        print("Pages resource validation failed:")
        for failure in failures:
            print(f" - {failure}")
        return 1

    print(f"Pages resource validation passed: {len(pages)} HTML pages, all local resource references resolve.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
