# Changelog

## [v1.0.0-generative-ai-control-platform] - 2026-08-13

### Added

- Conditioned-generation bounded context for adapters, assets, controls, jobs, outputs and safety evaluations.
- Idempotent PostgreSQL workflow with auditable `ControlledEvidenceReplay` semantics.
- Five versioned `/api/v1/conditioned-generation` API resources, including governed creation and comparison.
- Interactive Blazor control panel for prompt, negative prompt, seed, steps, guidance and registered conditions.
- Three condition plates, three paired output plates and a manifest with SHA-256 drift checks.
- Version 2 conditioned-request schema and a Python allowlisted adapter registry.
- Domain, application, component, worker, contract and live smoke coverage for Sprint 3.
- Scale-to-zero AWS package with CloudFront, private S3, Lambda, Neon PostgreSQL, SSM secrets, ECR retention and remote inventory/smoke checks.
- Interactive Swagger UI backed by the ASP.NET Core OpenAPI 3.1 document through the same CloudFront boundary.

### Evidence boundary

- The current adapter selects an immutable repository-authored reference plate; no model inference occurs.
- Prompt alignment, visual quality and semantic safety are not evaluated.
- Every replay remains `ReviewRequired` and no arbitrary model, adapter or upload can enter the workflow.
- RabbitMQ, GPU workers, real diffusion/ControlNet/LoRA execution and production readiness are not claimed.

## [v0.2.0-sprint-02-gan-training-progress-board] - 2026-08-11

### Added

- GAN progress bounded context with explicit `ControlledReferenceFixture` and future `ImportedExperiment` evidence kinds.
- PostgreSQL persistence for concepts, runs, loss observations, epoch snapshots and failure modes.
- Four read-only `/api/v1/gan-progress` resources and matching OpenAPI 3.1 schemas.
- API-driven Blazor progress board with concept cards, accessible loss chart, exact-value table, epoch comparison and failure review.
- Four 16:9 reference plates plus a versioned run manifest and SHA-256 drift validation.
- Domain, application and Blazor renderer tests for the Sprint 2 behavior.
- Cross-layer smoke assertions covering exact catalog and GAN evidence counts.

### Evidence boundary

- The registered trajectory is deterministic pedagogical evidence, not PyTorch output.
- No training job, inference endpoint, broker, GPU, live progress or convergence claim is included.
- Sprint 3 conditioned-generation controls remain deferred.

## [v0.1.0-sprint-01-generative-models-visual-notes] - Sprint 1 baseline

### Added

- Layered ASP.NET Core catalog with PostgreSQL persistence and initial EF migration.
- API-driven Blazor portal for VAE, GAN and diffusion visual notes.
- Search, deep links, model comparison and safety boundaries.
- Three controlled artifact manifests with SHA-256 integrity checks.
- OpenAPI 3.1 and inactive AsyncAPI 3.0/JSON Schema contracts.
- xUnit, Blazor renderer, pytest, Ruff, schema, migration and repository gates.
- Docker Compose integration and repeatable PowerShell run/smoke scripts.
- Container-safe JSON console logging and a writable ephemeral data-protection key boundary for the read-only portal.
- Windows PowerShell 5.1-compatible live smoke assertions for real API arrays and rendered catalog evidence.

### Explicitly deferred

- RabbitMQ, job commands, worker execution, PyTorch and SignalR progress.
- GAN training board and conditioned generation controls.

This baseline tag records the implemented Sprint 1 scope. Docker-engine acceptance, responsive browser review and the formal bUnit gate remain open and are not claimed by this tag.
