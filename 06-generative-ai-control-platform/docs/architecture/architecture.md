# Sprint 1 architecture

## Product boundary

Sprint 1 is a read-only editorial catalog. A learner or reviewer can inspect how VAE, GAN and diffusion mechanisms are structured, compare their purposes and read safety boundaries. The platform does not execute training or inference.

## Containers

| Container | Responsibility | Explicit exclusions |
|---|---|---|
| Blazor Web App | Server-rendered navigation, filters, diagrams, comparison and safety cards | No SQL, model execution or scientific metrics |
| ASP.NET Core API | Versioned read resources, stable errors, health and orchestration of query services | No heavy compute and no fake job lifecycle |
| PostgreSQL | Families, notes, stages, artifact references, safety notes and audit entries | No checkpoints or arbitrary binary artifacts |
| Python boundary | Validate future message envelopes against allowlisted types | No broker connection, PyTorch or worker loop in Sprint 1 |

## Layering

```text
Domain <- Application <- Infrastructure <- API
                                  ^
Blazor Web App -> versioned HTTP --+
```

- Domain contains catalog invariants and has no framework dependencies.
- Application maps domain entities to immutable read resources.
- Infrastructure implements PostgreSQL persistence and controlled seeding.
- API exposes thin GET endpoints and Problem Details.
- Blazor owns presentation state and an HTTP client, never persistence logic.

## Durable evidence

The initial EF migration creates five catalog tables and one audit table. A deterministic seed publishes three notes and four safety notes. Each note points to one repository manifest with a registered SHA-256 value. `scripts/check-artifact-manifests.py` detects content drift.

## Future seams

AsyncAPI and JSON Schema define a compatible future job envelope. They are a design seam, not evidence that RabbitMQ or a worker is operational. Sprint 2 must introduce an outbox, inbox, broker topology and real controlled worker as new reviewed capabilities.
