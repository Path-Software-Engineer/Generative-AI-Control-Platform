# ADR-002 — Controlled GAN evidence boundary

- Status: Accepted for Sprint 2
- Date: 2026-08-11

## Context

The Sprint 2 product needs a coherent GAN progress board, while the source AI lab contains no registered training artifacts that can support a truthful runtime claim. Inventing epochs, live job state or generated samples would make the interface visually complete but technically misleading.

## Decision

Register one deterministic `ControlledReferenceFixture` in PostgreSQL. Store its concepts, losses, sample registrations and failure modes as a versioned aggregate. Keep the four small SVG plates in the web evidence directory and validate their SHA-256 values through a repository manifest.

The domain also defines `ImportedExperiment`, but Sprint 2 provides no write endpoint or ingestion workflow for it. Every layer exposes the evidence kind and interpretation boundary. The UI labels each plate as reference-only and states that no PyTorch execution or convergence evidence exists.

## Consequences

- Reviewers can exercise the complete software path without a false ML claim.
- The platform can later add imported experiment evidence without changing the meaning of existing records.
- The current loss series and plates cannot be used to compare models or claim scientific validity.
- A future ingestion capability must validate origin, schema, hashes, content types and authorization before `ImportedExperiment` becomes active.
