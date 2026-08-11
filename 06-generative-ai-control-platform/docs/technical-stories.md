# Sprint 1 Technical Stories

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

**Acceptance:** AsyncAPI 3.0 references JSON Schema 2020-12; valid/invalid examples are tested; Python accepts only two allowlisted message types and executes nothing.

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
