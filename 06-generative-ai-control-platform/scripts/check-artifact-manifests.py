from __future__ import annotations

import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
EXPECTED = {
    "vae-visual-note-v1.json": "994aaef22dddd48fd39215dec63ce04ec3fc52dcbb3e124e33407c088983f9eb",
    "gan-visual-note-v1.json": "d5149ce8609adc81f66d7ce248dac236116a92c523098fdaeec72ad6a3ac3034",
    "diffusion-visual-note-v1.json": "4b488fb278dcee37d9f97bcdabeccfbe6f52de4611eeef017d0ac547a78ffaa2",
}

for name, expected_hash in EXPECTED.items():
    path = ROOT / "artifacts" / "manifests" / name
    data = path.read_bytes()
    json.loads(data.decode("utf-8"))
    actual_hash = hashlib.sha256(data).hexdigest()
    if actual_hash != expected_hash:
        raise SystemExit(f"Artifact hash mismatch for {name}: {actual_hash}")

print("OK - 3 controlled visual-note manifests match their registered SHA-256 hashes")
