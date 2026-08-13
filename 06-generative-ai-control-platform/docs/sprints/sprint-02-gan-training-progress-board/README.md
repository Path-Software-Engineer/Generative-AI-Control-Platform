# Sprint 2 — GAN Training Progress Board

## Goal

Turn a GAN progression into a traceable software evidence chain that connects concepts, loss observations, epoch plates and failure modes without implying that the platform trained a model.

## Delivered scope

- GAN progress domain aggregate and invariants.
- PostgreSQL tables, migration and deterministic seed.
- Three concept cards.
- One registered controlled reference run.
- Seven chronological generator/discriminator loss observations.
- Four hashed 16:9 epoch plates.
- Four failure-mode reviews.
- Four versioned read-only API resources.
- API-driven Blazor progress board.
- Domain, application, component, contract, manifest and live-smoke validation paths.

## Official evidence

| Item | Value |
|---|---:|
| Registered runs | 1 |
| Concept cards | 3 |
| Loss observations | 7 |
| Epoch plates | 4 |
| Failure modes | 4 |
| Live training jobs | 0 |

## Evidence boundary

The current run is a `ControlledReferenceFixture`. Its values and plates are authored teaching evidence, not measurements from PyTorch. No worker, GPU, job lifecycle, generated image or convergence result is claimed.

## Routes

- Portal: `/gan-progress`
- Summary: `GET /api/v1/gan-progress/summary`
- Concepts: `GET /api/v1/gan-progress/concepts`
- Runs: `GET /api/v1/gan-progress/runs`
- Run detail: `GET /api/v1/gan-progress/runs/{slug}`

## Closure criteria

- Root quality gate passes.
- PostgreSQL-backed live smoke passes for Sprints 1 and 2.
- Docker Compose services are healthy.
- Browser review records desktop, tablet and mobile behavior without console or overflow defects.
- Any unavailable check remains explicit in `review.md`; a build alone does not replace it.
