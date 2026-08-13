# Sprint 2 review

## Completed product flow

The Blazor route loads the GAN summary, concepts and run list from ASP.NET Core, resolves the latest registered run, and presents the complete PostgreSQL-backed evidence chain. No frontend fallback duplicates the record.

## Evidence

- Domain: 1 aggregate, 3 supporting entities and explicit evidence-kind semantics.
- Persistence: 5 GAN tables plus audit registration.
- Contract: 4 GET resources added to the allowlist.
- Presentation: concepts, losses, exact values, samples, failures and report.
- Integrity: 4 epoch-plate hashes plus 1 run-manifest hash.

## Validation record

Runtime results are recorded here only after execution:

- Static contract/integrity audit: passed with 9 GET paths, all JSON references, 4 manifests, 4 SVG hashes and 9 User Story IDs validated.
- XML project/solution parse: passed for 8 project files and the solution entrypoint.
- Git whitespace: passed; line-ending conversion notices are informational.
- Root quality gate: passed through the pinned containerized path. .NET SDK 10.0.302 restored the local EF tool manifest, built the production projects, passed all three .NET test projects and generated the idempotent migration. Python 3.12.11 passed Ruff, 3 pytest cases, OpenAPI 3.1, AsyncAPI 3.0, JSON Schema examples and artifact integrity. Docker Compose configuration and Git hygiene also passed.
- Docker Compose build and health: passed from the normal user PowerShell. The pinned PostgreSQL 17.10 service, ASP.NET Core API and Blazor web service all reported `healthy`; both application images completed their production publish stages.
- Live PostgreSQL smoke: passed. `Blazor -> ASP.NET Core -> PostgreSQL` returned 3 model families, 3 visual notes, 4 safety notes, 1 GAN run, 7 loss observations, 4 epoch plates, 4 failure modes and 4 hashed manifests.
- Runtime asset checks: passed. `/gan-progress`, `/_framework/blazor.web.js` and `/api/v1/gan-progress/summary` returned HTTP 200; the Blazor framework asset contained 200,645 bytes.
- WSL diagnostic: `WSLService` is running, but distro enumeration returns `E_ACCESSDENIED` inside the managed Codex session.
- Responsive browser review: passed at 1440 px, 768 px and 390 px. The page rendered the complete registered evidence without a residual loading state, page-level horizontal overflow or browser console warnings/errors. The loss table keeps its own horizontal scroll boundary at narrow widths, the skip link has a visible focus treatment and a valid `#main-content` target, and reduced-motion styling is present.

## Release decision

Sprint 2 is accepted for `v0.2.0-sprint-02-gan-training-progress-board`. The repository gate, Docker build/health, live PostgreSQL smoke and responsive browser review all passed as separate checks. The release remains explicitly read-only and does not activate the future worker or claim real GAN training.
