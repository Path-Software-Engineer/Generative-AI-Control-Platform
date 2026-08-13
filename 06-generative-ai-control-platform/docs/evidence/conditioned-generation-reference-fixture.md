# Conditioned generation reference fixture

The Sprint 3 gallery contains repository-authored SVG plates used to validate a software control workflow. The manifest at `artifacts/manifests/conditioned-generation-reference-v1.json` binds three condition assets to three output plates with SHA-256 digests.

The pairing is deterministic and allowlisted, but it is not evidence that the recorded prompt, seed, steps or guidance produced the output. No diffusion, ControlNet or LoRA model ran. No alignment or semantic safety score was computed. The only completed safety check concerns registered URI, media shape, adapter and hash provenance; human review remains required.
