"""Check the distributable, not just the build output."""

import json
import os
from zipfile import ZipFile
from pathlib import Path

name = "VakuusAgenticAuditor"
with ZipFile(f"dist/{name}.zip") as release:
    expected = {
        f"{name}/{name}.dll",
        f"{name}/{name}.json",
        "Install.command",
        "Install.ps1",
    }
    if set(release.namelist()) != expected or release.testzip():
        raise SystemExit("Unexpected or corrupt release payload")
    manifest = json.loads(release.read(f"{name}/{name}.json"))
    if manifest["id"] != name or manifest["affects_gameplay"] or manifest["has_pck"]:
        raise SystemExit("Unexpected manifest")
    if os.getenv("GITHUB_REF_TYPE") == "tag" and manifest["version"] != os.getenv(
        "GITHUB_REF_NAME"
    ):
        raise SystemExit("Tag must equal manifest version")
    for suffix in ("dll", "json"):
        path = f"{name}/{name}.{suffix}"
        if release.read(path) != (Path("dist") / path).read_bytes():
            raise SystemExit("Staged Workshop payload differs from release")
with ZipFile("dist/WorkshopWorkspace.zip") as workspace:
    config = json.loads(workspace.read("workshop.json"))
    if "visibility" in config:
        raise SystemExit(
            "Workspace template must omit visibility because ModUploader applies it to the live listing"
        )
    if not config["changeNote"].startswith(manifest["version"] + "\n- "):
        raise SystemExit(
            "Workshop change note must start with the manifest version and a bullet"
        )
    assets = Path("workshop")
    media = {
        "image.png",
        *(f"previews/{path.name}" for path in assets.glob("previews/*.jpg")),
    }
    expected = media | {
        "workshop.json",
        f"content/{name}/{name}.dll",
        f"content/{name}/{name}.json",
    }
    if set(workspace.namelist()) != expected:
        raise SystemExit(
            "Workshop ZIP must contain the full listing media and only the release files"
        )
    for img in media:
        packaged = workspace.read(img)
        if not 0 < len(packaged) < 1_000_000:
            raise SystemExit(f"Workshop preview exceeds uploader limits: {img}")
        if packaged != (assets / img).read_bytes():
            raise SystemExit(f"Workshop preview differs from the listing asset: {img}")
    for ext in ("dll", "json"):
        path = f"{name}/{name}.{ext}"
        if workspace.read(f"content/{path}") != (Path("dist") / path).read_bytes():
            raise SystemExit("Workshop build differs from player download")
