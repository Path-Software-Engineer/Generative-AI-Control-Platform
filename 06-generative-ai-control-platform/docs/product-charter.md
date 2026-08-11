# Sprint 1 product charter

## Problem

Generative AI demos often collapse conceptual explanation, runtime output and scientific validation into one screen. A learner or reviewer needs a product that makes those evidence levels distinguishable.

## Users

- Learners studying generative mechanisms.
- Technical reviewers evaluating product and architecture decisions.
- Responsible AI reviewers checking provenance and interpretation boundaries.

## Outcome

The user can explain how VAE, GAN and diffusion flows differ, find the supporting visual note and identify what the note does not prove.

## Non-goals

- Training or inference.
- Arbitrary Python execution.
- Job state, progress, cancellation or retry.
- Scientific ranking or production-readiness claims.
- RabbitMQ, PyTorch, SignalR or large artifact storage.

## Acceptance signal

The same PostgreSQL-backed evidence is available through API and portal, every artifact is traceable, errors are explicit, and no control suggests a runtime capability that does not exist.
