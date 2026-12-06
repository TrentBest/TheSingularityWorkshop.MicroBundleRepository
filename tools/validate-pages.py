#!/usr/bin/env python3
"""Validate the repository-owned static Pages artifact without network access."""
import json
import sys
from pathlib import Path

if len(sys.argv) != 3:
    raise SystemExit("usage: validate-pages.py <site-source> <output-directory>")

source = Path(sys.argv[1])
output = Path(sys.argv[2])
required = ("index.html", "destination.json")
for name in required:
    candidate = source / name
    if not candidate.is_file() or candidate.stat().st_size == 0:
        raise SystemExit(f"required Pages input is missing or empty: {candidate}")

destination = json.loads((source / "destination.json").read_text(encoding="utf-8"))
expected = {
    "schema": "workshop.pages-destination.v1",
    "destinationId": "microbundle-repository",
    "repository": "TrentBest/TheSingularityWorkshop.MicroBundleRepository",
}
for key, value in expected.items():
    if destination.get(key) != value:
        raise SystemExit(f"destination declaration has invalid {key!r}")

for key in ("purpose", "ownership", "beats", "proof", "interactionMode", "controls", "accessibility", "handoffs"):
    if key not in destination:
        raise SystemExit(f"destination declaration is missing {key!r}")

html = (source / "index.html").read_text(encoding="utf-8")
for marker in (
    "MicroBundleRepository",
    "Identity is the",
    "Development signal board",
    "build-provenance",
    "Skip / Explore now",
    "Replay",
    "JAZZ HANDS",
    "👐",
    "https://trentbest.github.io/StoryBuilder/",
    "RestExperiencePublisher",
    "RestExperienceClient",
    "Upload → publish → retrieve → unpublish → retain bytes",
    "https://github.com/TrentBest/ConstructorBots",
):
    if marker not in html:
        raise SystemExit(f"Pages entry point is missing expected experience marker: {marker}")

if "Repository:WorkshopPublisherKey" in html or "X-Workshop-Publisher-Key" in html:
    raise SystemExit("Pages entry point must not contain publisher credential names or write credentials.")

output.mkdir(parents=True, exist_ok=True)
rendered_html = output / "index.html"
if not rendered_html.is_file() or rendered_html.stat().st_size == 0:
    raise SystemExit("assembled Pages artifact is missing index.html")
rendered = rendered_html.read_text(encoding="utf-8")
for marker in ("JAZZ HANDS", "👐", "https://trentbest.github.io/StoryBuilder/", "RestExperiencePublisher", "RestExperienceClient"):
    if marker not in rendered:
        raise SystemExit(f"assembled Pages artifact is missing shared StoryBuilder handshake marker: {marker}")
print("MicroBundleRepository Pages source and shared Jazz Hands artifact validation passed.")
