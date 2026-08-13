# Technical Stories

## TS-S1-001 — Layered .NET catalog

**Need:** Keep catalog rules, use cases, PostgreSQL and HTTP presentation independently testable.

**Acceptance:** Domain has no framework packages; application depends on domain; infrastructure implements repository contracts; API delegates to query services.

**Status:** Implemented.

**Evidence:** `services/control-api/src/GenerativeAI.Control.*`.

**User Stories:** US-S1-001, US-S1-002, US-S1-003.

## TS-S1-002 — Versioned PostgreSQL persistence

**Need:** Store published notes, stages, artifacts, safety notes and audit entries durably.

**Acceptance:** EF mappings enforce unique slugs and ordered stages; a versioned migration is reproducible; deterministic seed counts are 3/3/12/3/4.

**Status:** Implemented.

**Evidence:** `ControlDbContext.cs`, `CatalogConfigurations.cs`, `Persistence/Migrations/`.

**User Stories:** US-S1-001, US-S1-002, US-S1-005.

## TS-S1-003 — Read-only HTTP contract

**Need:** Expose catalog evidence without runtime command endpoints.

**Acceptance:** Five allowlisted GET resources use schema 1.0 resources and stable Problem Details; no POST execution endpoint exists.

**Status:** Implemented.

**Evidence:** `Program.cs`, `contracts/http/openapi.json`.

**User Stories:** US-S1-001, US-S1-002, US-S1-003, US-S1-005.

## TS-S1-004 — API-driven Blazor portal

**Need:** Present model knowledge without hard-coded production fixtures.

**Acceptance:** Pages consume `IControlApiClient`, preserve deep links and expose loading, error and empty states.

**Status:** Implemented.

**Evidence:** `apps/web/GenerativeAI.Control.Web/`.

**User Stories:** US-S1-001, US-S1-002, US-S1-003, US-S1-004, US-S1-005.

## TS-S1-005 — Evidence integrity

**Need:** Detect changes between registered catalog provenance and repository artifacts.

**Acceptance:** Three valid JSON manifests match hard-registered SHA-256 values and fail closed on drift.

**Status:** Implemented.

**Evidence:** `artifacts/manifests/`, `scripts/check-artifact-manifests.py`.

**User Stories:** US-S1-002, US-S1-005.

## TS-S1-006 — Future asynchronous boundary

**Need:** Reserve a compatible message language without claiming an operational worker.

**Acceptance:** AsyncAPI 3.0 references JSON Schema 2020-12; valid/invalid examples are tested; Python accepts only the versioned message types allowlisted by the worker contract and executes nothing.

**Status:** Implemented as an inactive boundary.

**Evidence:** `contracts/messages/`, `workers/generative-worker/`.

**User Stories:** US-S1-005.

## TS-S1-007 — Reproducible local integration

**Need:** Run Blazor, API and PostgreSQL together with pinned containers.

**Acceptance:** Compose defines health checks and dependency order; scripts start, stop and smoke the platform; no RabbitMQ is started early.

**Status:** Implemented. Live integration passed with a local PostgreSQL instance; the pinned container topology still depends on Docker engine access.

**Evidence:** `compose.yaml`, `infra/docker/`, `scripts/run-platform.ps1`, `scripts/smoke-test.ps1`.

**User Stories:** US-S1-001, US-S1-002, US-S1-005.

## TS-S1-008 — Cross-language quality gate

**Need:** Make release evidence repeatable across .NET, Python, contracts, migrations and Git.

**Acceptance:** The root gate restores, builds, tests, validates schemas/manifests, produces SQL, validates Compose and checks whitespace.

**Status:** Implemented and root gate passed. Formal bUnit and browser acceptance remain separate blocking checks because their runtimes are unavailable.

**Evidence:** `scripts/run-quality-gate.ps1`, `tests/dotnet/`, `workers/generative-worker/tests/`.

**User Stories:** US-S1-001 through US-S1-005.

## Traceability

| Technical Story | User Stories | Primary evidence |
|---|---|---|
| TS-S1-001 | US-S1-001, US-S1-002, US-S1-003 | Layered .NET projects |
| TS-S1-002 | US-S1-001, US-S1-002, US-S1-005 | EF migration and PostgreSQL mappings |
| TS-S1-003 | US-S1-001, US-S1-002, US-S1-003, US-S1-005 | OpenAPI and ASP.NET Core endpoints |
| TS-S1-004 | US-S1-001–US-S1-005 | Blazor portal |
| TS-S1-005 | US-S1-002, US-S1-005 | Hashed manifests |
| TS-S1-006 | US-S1-005 | AsyncAPI, schemas and Python boundary |
| TS-S1-007 | US-S1-001, US-S1-002, US-S1-005 | Docker Compose and smoke scripts |
| TS-S1-008 | US-S1-001–US-S1-005 | Root quality gate |

## Sprint 2

## TS-S2-001 — GAN progress bounded context

**Need:** Preserve GAN concepts, run metadata, losses, snapshots and failure modes as one aggregate with explicit invariants.

**Acceptance:** Domain entities reject invalid epochs, losses, hashes and unsupported evidence kinds; no framework package is required by the domain.

**Status:** Implemented.

**Evidence:** `GenerativeAI.Control.Domain/GanProgress/`, `GanTrainingRunTests.cs`.

**User Stories:** US-S2-001, US-S2-002, US-S2-003, US-S2-004.

## TS-S2-002 — Durable GAN evidence registration

**Need:** Make the progress record reproducible across restarts without storing arbitrary model binaries in PostgreSQL.

**Acceptance:** A versioned EF migration creates five GAN tables with unique slugs and run-scoped epoch constraints; the deterministic seed registers 3 concepts, 1 run, 7 losses, 4 snapshots and 4 failure modes.

**Status:** Implemented.

**Evidence:** `GanProgressConfigurations.cs`, `20260811130000_AddGanProgressBoard.cs`, `GanProgressSeeder.cs`.

**User Stories:** US-S2-001, US-S2-002, US-S2-003.

## TS-S2-003 — Versioned read contract

**Need:** Expose GAN evidence without introducing a fake execution lifecycle.

**Acceptance:** Four GET resources are added to the OpenAPI 3.1 allowlist; unknown run slugs return Problem Details; no POST command is exposed.

**Status:** Implemented.

**Evidence:** `Program.cs`, `contracts/http/openapi.json`, `GanProgressQueryServiceTests.cs`.

**User Stories:** US-S2-001, US-S2-002, US-S2-003, US-S2-004.

## TS-S2-004 — API-driven progress board

**Need:** Present the full evidence chain without recomputing or duplicating the registered values in the UI.

**Acceptance:** The Blazor page consumes only `IControlApiClient`; it provides loading and unavailable states, an accessible chart, exact-value table, sample gallery and failure review.

**Status:** Implemented.

**Evidence:** `Pages/GanProgress.razor`, `Components/Gan*.razor`, `GanProgressComponentTests.cs`.

**User Stories:** US-S2-001, US-S2-002, US-S2-003, US-S2-004.

## TS-S2-005 — Fixture provenance and drift detection

**Need:** Keep pedagogical reference evidence visibly distinct from imported experiment evidence.

**Acceptance:** Four 16:9 SVG plates identify themselves as reference fixtures; their hashes and the versioned run manifest are validated; remote or traversing artifact paths are rejected by domain rules.

**Status:** Implemented.

**Evidence:** `wwwroot/evidence/gan/`, `gan-progress-reference-run-v1.json`, `check-artifact-manifests.py`, `ADR-002-controlled-gan-evidence-boundary.md`.

**User Stories:** US-S2-002, US-S2-004.

## TS-S2-006 — Cross-layer Sprint 2 acceptance

**Need:** Detect drift between domain, PostgreSQL, HTTP, Blazor and repository evidence.

**Acceptance:** The root gate covers .NET/Python tests, contracts, manifests, migrations, Compose and Git; the live smoke checks all Sprint 1 resources plus the GAN board and exact Sprint 2 counts.

**Status:** Implemented; execution evidence is recorded in the Sprint 2 review.

**Evidence:** `scripts/run-quality-gate.ps1`, `scripts/smoke-test.ps1`, `docs/sprints/sprint-02-gan-training-progress-board/review.md`.

**User Stories:** US-S2-001, US-S2-002, US-S2-003, US-S2-004.

## Sprint 2 traceability

| Technical Story | User Stories | Primary evidence |
|---|---|---|
| TS-S2-001 | US-S2-001–US-S2-004 | GAN progress domain and tests |
| TS-S2-002 | US-S2-001, US-S2-002, US-S2-003 | EF mappings, migration and seed |
| TS-S2-003 | US-S2-001–US-S2-004 | OpenAPI and GET endpoints |
| TS-S2-004 | US-S2-001–US-S2-004 | Blazor board and component tests |
| TS-S2-005 | US-S2-002, US-S2-004 | SVG plates and hash validation |
| TS-S2-006 | US-S2-001–US-S2-004 | Root gate and live smoke |

## Sprint 3

## TS-S3-001 — Conditioned-generation bounded context

**Need:** Keep adapters, condition assets, controls, jobs, outputs and safety evaluations under explicit invariants.

**Acceptance:** Domain code rejects invalid IDs, local paths, hashes, control ranges and cross-job evidence without framework dependencies.

**Status:** Implemented.

**Evidence:** `GenerativeAI.Control.Domain/Conditioning/`, `ConditionedGenerationTests.cs`.

**User Stories:** US-S3-001, US-S3-002, US-S3-004.

## TS-S3-002 — Durable idempotent replay workflow

**Need:** Persist each governed request once and preserve audit, provenance and safety evidence across restarts.

**Acceptance:** EF mappings and a versioned migration create six Sprint 3 tables; `Idempotency-Key` is unique; command, output, evaluation and audit save atomically.

**Status:** Implemented.

**Evidence:** `ConditionedGenerationConfigurations.cs`, `20260811190000_AddConditionedGenerationControlPanel.cs`, `PostgresConditionedGenerationRepository.cs`.

**User Stories:** US-S3-001, US-S3-002, US-S3-004.

## TS-S3-003 — Versioned control and comparison contracts

**Need:** Expose a stable product API without broadening execution authority.

**Acceptance:** Five conditioned-generation paths are in OpenAPI 3.1; POST requires idempotency; validation uses Problem Details; comparison accepts only persisted job IDs.

**Status:** Implemented.

**Evidence:** `Program.cs`, `contracts/http/openapi.json`, `ConditionedGenerationServicesTests.cs`.

**User Stories:** US-S3-001, US-S3-003.

## TS-S3-004 — Governed Blazor control panel

**Need:** Make controls, registry, result, comparison and safety boundary usable without duplicating backend decisions.

**Acceptance:** The interactive route uses `IControlApiClient`, semantic labels, keyboard-focus states, responsive layouts and explicit loading/error/submission states.

**Status:** Implemented.

**Evidence:** `Pages/ConditionedGeneration.razor`, conditioned components, `ConditionedGenerationComponentTests.cs`.

**User Stories:** US-S3-001–US-S3-004.

## TS-S3-005 — Allowlisted worker and message seam

**Need:** Preserve a future worker contract while rejecting arbitrary adapters today.

**Acceptance:** AsyncAPI references a v2 JSON Schema with full controls; valid/invalid examples are checked; Python resolves exactly one adapter and starts no broker or worker loop.

**Status:** Implemented as an inactive execution seam.

**Evidence:** `contracts/messages/`, `adapter_registry.py`, `test_adapter_registry.py`.

**User Stories:** US-S3-001, US-S3-004.

## TS-S3-006 — Reproducible conditioned evidence

**Need:** Detect drift across registered condition/output pairs and prevent unsupported provenance claims.

**Acceptance:** One manifest registers three condition/output pairs; all six local SVG hashes are verified by the root gate.

**Status:** Implemented.

**Evidence:** `conditioned-generation-reference-v1.json`, `wwwroot/evidence/conditioned/`, `check-artifact-manifests.py`.

**User Stories:** US-S3-002, US-S3-004.

## TS-S3-007 — Cross-layer final acceptance

**Need:** Verify the complete platform from contracts and domain rules through PostgreSQL and rendered Blazor.

**Acceptance:** Repository gate covers .NET/Python/tests/contracts/manifests/migrations/Compose/Git; live smoke creates an idempotent replay, compares jobs and renders the conditioned panel.

**Status:** Implemented; final repository and live execution results remain pending in the Sprint 3 review.

**Evidence:** `run-quality-gate.ps1`, `smoke-test.ps1`, Sprint 3 review.

**User Stories:** US-S3-001–US-S3-004.

## Sprint 3 traceability

| Technical Story | User Stories | Primary evidence |
|---|---|---|
| TS-S3-001 | US-S3-001, US-S3-002, US-S3-004 | Domain and tests |
| TS-S3-002 | US-S3-001, US-S3-002, US-S3-004 | EF mappings, migration and repository |
| TS-S3-003 | US-S3-001, US-S3-003 | OpenAPI, endpoints and service tests |
| TS-S3-004 | US-S3-001–US-S3-004 | Blazor panel and component tests |
| TS-S3-005 | US-S3-001, US-S3-004 | AsyncAPI, JSON Schema and adapter registry |
| TS-S3-006 | US-S3-002, US-S3-004 | Manifest, SVG plates and hash validator |
| TS-S3-007 | US-S3-001–US-S3-004 | Root gate and live smoke |
