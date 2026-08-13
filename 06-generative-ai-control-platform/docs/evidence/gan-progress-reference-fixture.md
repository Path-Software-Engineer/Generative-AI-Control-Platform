# GAN progress reference fixture

## Purpose

Sprint 2 needs a stable record through which the software can demonstrate concepts, loss-series rendering, epoch comparison, sample provenance and failure-mode review before an AI Engineer experiment is available for import.

The registered run `gan-geometric-reference-v1` is therefore a deterministic pedagogical fixture. Its values and SVG plates were authored for the product workflow. They were not emitted by PyTorch, a GPU job or a trained image generator.

## Registered evidence

- 1 reviewed reference run.
- 3 concept cards: generator, discriminator and adversarial loop.
- 7 loss observations across epochs 1 to 30.
- 4 versioned SVG reference plates with SHA-256 hashes.
- 4 failure-mode cards.
- 1 manifest at `artifacts/manifests/gan-progress-reference-run-v1.json`.

## Interpretation boundary

The fixture verifies that the platform can persist, expose and render a coherent GAN progress record. It does not verify model convergence, image quality, diversity, stability, reproducibility of training or readiness for production.

When Path AI Engineer Project 33 supplies a real experiment, it must be imported as `ImportedExperiment` with its own dataset provenance, training configuration, measured losses, immutable sample artifacts and validation notes. The fixture must remain visibly distinguishable from that evidence.
