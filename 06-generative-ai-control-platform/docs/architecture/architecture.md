# Platform architecture through Sprint 2

## Product boundary

The platform is a read-only evidence product. Sprint 1 publishes model-family notes; Sprint 2 registers one GAN progress record and lets a reviewer read concepts, losses, epoch plates and failure modes together. The platform does not execute training or inference.

## Containers

| Container | Responsibility | Explicit exclusions |
|---|---|---|
| Blazor Web App | Server-rendered catalog and GAN progress presentation | No SQL, model execution or recomputation of evidence |
| ASP.NET Core API | Versioned read resources, stable errors, health and query orchestration | No heavy compute and no fake job lifecycle |
| PostgreSQL | Catalog, GAN progress metadata, loss observations, snapshot registrations, failure modes and audit entries | No checkpoints or arbitrary binary artifacts |
| Repository evidence | Small SVG plates and JSON manifests with SHA-256 integrity | No claim that reference fixtures are model output |
| Python boundary | Validate future message envelopes against allowlisted types | No broker connection, PyTorch or worker loop through Sprint 2 |

## Layering

```text
Domain <- Application <- Infrastructure <- API
                                  ^
Blazor Web App -> versioned HTTP --+
```

- Domain contains catalog and GAN-progress invariants and has no framework dependencies.
- Application maps domain entities to immutable read resources.
- Infrastructure implements PostgreSQL persistence and controlled seeding.
- API exposes thin GET endpoints and Problem Details.
- Blazor owns presentation state and an HTTP client, never persistence logic.

## Durable evidence

The first EF migration creates the catalog and audit tables. The Sprint 2 migration adds GAN concepts, runs, losses, epoch snapshots and failure modes. Deterministic seeds publish three visual notes, four safety notes and one controlled GAN reference run. `scripts/check-artifact-manifests.py` validates three catalog manifests plus the GAN run manifest and all four epoch-plate hashes.

## Future seams

AsyncAPI and JSON Schema define a compatible future job envelope. They are a design seam, not evidence that RabbitMQ or a worker is operational. Any future execution sprint must introduce outbox/inbox persistence, broker topology, an allowlisted adapter and real worker telemetry as separately reviewed capabilities.
