# Product charter through Sprint 3

## Problem

Generative AI demos often collapse conceptual explanation, runtime output and scientific validation into one screen. A learner or reviewer needs a product that makes those evidence levels distinguishable.

## Users

- Learners studying generative mechanisms.
- Technical reviewers evaluating product and architecture decisions.
- Responsible AI reviewers checking provenance and interpretation boundaries.

## Outcomes

- Sprint 1: the user can explain how VAE, GAN and diffusion flows differ, find the supporting visual note and identify what the note does not prove.
- Sprint 2: the user can review one GAN progression across concepts, losses, sample plates and failure modes while seeing that the record is a controlled fixture rather than model output.
- Sprint 3: the user can persist and compare a governed control manifest, registered condition, reference output and explicit safety limitation without mistaking the replay for model inference.

## Non-goals

- Training or inference.
- Arbitrary Python execution.
- Asynchronous job progress, cancellation or retry; Sprint 3 jobs complete synchronously as controlled evidence replays.
- Live training progress, scientific ranking or production-readiness claims.
- RabbitMQ, PyTorch, SignalR or large artifact storage.

## Acceptance signal

The same PostgreSQL-backed evidence is available through API and portal, every artifact is traceable, reference fixtures are explicit, errors are visible, and the conditioned control explicitly states that no model inference occurred.
