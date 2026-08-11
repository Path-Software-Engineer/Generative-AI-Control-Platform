# Sprint 2 retrospective

## What worked

- Treating losses, samples and failure modes as one aggregate prevented disconnected evidence cards.
- The evidence-kind distinction kept the product useful without inventing an ML run.
- Small SVG fixtures made visual provenance reviewable and hashable in Git.

## What changed

- Sprint 2 stayed read-only instead of prematurely activating the asynchronous worker seam.
- The live smoke now protects both the original catalog and the new GAN module.

## Next boundary

Sprint 3 must not reuse this fixture as conditioned-generation output. Any executable control requires real commands, durable job state, allowlisted adapters, provenance and observable failure handling.
