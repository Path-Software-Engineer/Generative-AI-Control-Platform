from __future__ import annotations

import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
EXPECTED = {
    "vae-visual-note-v1.json": "731ac71de7cd89d5fff8dc71e3ed8c74b3a9421a8cbc8c2fbde387da0d1cf022",
    "gan-visual-note-v1.json": "d305922e1d660808ef91272259c3be71dc4e8fc8e5835258cfb6a8ffa666355e",
    "diffusion-visual-note-v1.json": (
        "4b488fb278dcee37d9f97bcdabeccfbe6f52de4611eeef017d0ac547a78ffaa2"
    ),
    "gan-progress-reference-run-v1.json": (
        "c161b82018095c27d23b9e5a1bee5d9736988e798907a62e8fbcf3865c568323"
    ),
    "conditioned-generation-reference-v1.json": (
        "14e915b80f5bddcc07b192d88a3da7a23c55494a37ae8e778f98c035da08b6bc"
    ),
}

for name, expected_hash in EXPECTED.items():
    path = ROOT / "artifacts" / "manifests" / name
    data = path.read_bytes()
    json.loads(data.decode("utf-8"))
    actual_hash = hashlib.sha256(data).hexdigest()
    if actual_hash != expected_hash:
        raise SystemExit(f"Artifact hash mismatch for {name}: {actual_hash}")

run_manifest_path = ROOT / "artifacts" / "manifests" / "gan-progress-reference-run-v1.json"
run_manifest = json.loads(run_manifest_path.read_text(encoding="utf-8"))
for snapshot in run_manifest["snapshots"]:
    sample_path = (
        ROOT
        / "apps"
        / "web"
        / "GenerativeAI.Control.Web"
        / "wwwroot"
        / snapshot["uri"].removeprefix("/")
    )
    actual_hash = hashlib.sha256(sample_path.read_bytes()).hexdigest()
    if actual_hash != snapshot["sha256"]:
        raise SystemExit(f"GAN snapshot hash mismatch for {sample_path.name}: {actual_hash}")

conditioned_path = ROOT / "artifacts" / "manifests" / "conditioned-generation-reference-v1.json"
conditioned_manifest = json.loads(conditioned_path.read_text(encoding="utf-8"))
for pair in conditioned_manifest["pairs"]:
    for uri_key, hash_key in (
        ("conditionUri", "conditionSha256"),
        ("outputUri", "outputSha256"),
    ):
        evidence_path = (
            ROOT
            / "apps"
            / "web"
            / "GenerativeAI.Control.Web"
            / "wwwroot"
            / pair[uri_key].removeprefix("/")
        )
        actual_hash = hashlib.sha256(evidence_path.read_bytes()).hexdigest()
        if actual_hash != pair[hash_key]:
            raise SystemExit(
                f"Conditioned evidence hash mismatch for {evidence_path.name}: {actual_hash}"
            )

print("OK - 5 manifests, 4 GAN snapshots and 6 conditioned plates match registered hashes")
