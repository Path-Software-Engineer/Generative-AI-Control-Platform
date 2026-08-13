# Platform architecture through Sprint 3

## Product boundary

The platform combines read-only evidence with one governed Sprint 3 write workflow. Sprint 1 publishes model-family notes; Sprint 2 registers one GAN progress record; Sprint 3 persists bounded controls, an allowlisted condition, one immutable reference output and its safety limitation. The platform still does not execute training or inference.

## Containers

| Container | Responsibility | Explicit exclusions |
|---|---|---|
| Blazor WebAssembly | Static evidence portal plus an interactive, validated conditioned-control form | No SQL, model execution or client-side evidence synthesis |
| ASP.NET Core API | Versioned reads, idempotent governed replay command, comparison, stable errors and orchestration | No heavy compute, arbitrary adapter loading or generated-media claim |
| PostgreSQL | Catalog, GAN evidence, conditioned jobs, controls, outputs, safety evaluations and audits | No checkpoints or arbitrary binary artifacts |
| Repository evidence | Small SVG plates and JSON manifests with SHA-256 integrity | No claim that reference fixtures are model output |
| Python boundary | Validate message envelopes and resolve one allowlisted adapter | No broker connection, PyTorch or worker loop through Sprint 3 |

## Layering

```text
Domain <- Application <- Infrastructure <- API
                                  ^
Blazor Web App -> versioned HTTP --+
```

- Domain contains catalog, GAN-progress and conditioned-generation invariants and has no framework dependencies.
- Application maps entities to resources and coordinates the governed replay and comparison use cases.
- Infrastructure implements PostgreSQL persistence and controlled seeding.
- API exposes thin GET/POST endpoints, idempotency and Problem Details.
- Blazor owns presentation state and an HTTP client, never persistence or adapter-selection logic.

## Durable evidence

The first EF migration creates the catalog and audit tables. Sprint 2 adds GAN evidence. Sprint 3 adds adapters, condition assets, generation jobs with owned controls, outputs and safety evaluations. Deterministic seeds publish three visual notes, one controlled GAN run and three governed reference replays. `scripts/check-artifact-manifests.py` validates five manifests, four GAN plates and six conditioned plates.

## Future seams

AsyncAPI and JSON Schema define a compatible execution seam, including the full Sprint 3 control payload. The Python registry rejects unregistered adapters, but it is not evidence that RabbitMQ or a worker loop is operational. Future real execution requires outbox/inbox persistence, broker topology, model-runtime isolation, artifact ingestion and telemetry as separately reviewed capabilities.

## AWS production topology

The deployable topology separates static presentation from request-scoped API execution while preserving one public origin:

```text
CloudFront
  |-- private S3 origin -> Blazor WebAssembly
  `-- signed Lambda Function URL -> ASP.NET Core API
                                      `-- Neon PostgreSQL over TLS
```

CloudFront Origin Access Control is the only public path to both origins. API cache behavior is disabled, write requests carry an explicit SHA-256 payload header and the Lambda URL uses `AWS_IAM`. The API retrieves its PostgreSQL connection from AWS Systems Manager Parameter Store at runtime; no secret is compiled into the static client or image.

The Lambda function has no provisioned concurrency and therefore has no always-on application instance. Cold starts are an accepted portfolio-demo tradeoff. S3, CloudFront, ECR, Lambda requests, logs and network transfer remain metered resources, so the topology minimizes idle exposure without claiming an absolute zero invoice.
