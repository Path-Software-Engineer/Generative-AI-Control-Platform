# ADR-001 — Stack and runtime boundary

- Status: Accepted for Sprint 1
- Date: 2026-08-08

## Context

The product must explain and later control generative workflows without placing long-running ML work inside an HTTP request. Sprint 1 needs an integrated product but must not invent a worker execution path.

## Decision

- Use .NET 10 LTS with C# for the Blazor portal and ASP.NET Core API.
- Use EF Core 9 with Npgsql 9.0.4 and PostgreSQL 17 for durable catalog metadata.
- Use static server-rendered Blazor components in the current environment; HTTP GET forms preserve search and comparison deep links without non-functional interactive controls.
- Keep the Python 3.12 package as an inactive, standard-library message boundary.
- Version HTTP with OpenAPI 3.1 and future messages with AsyncAPI 3.0 plus JSON Schema 2020-12.
- Do not provision RabbitMQ or install PyTorch until Sprint 2 has a real lifecycle, resource policy and worker implementation.

## Consequences

The Sprint 1 portal is fully readable and accessible without WebAssembly or SignalR. Real-time progress remains intentionally absent. Framework and provider package versions are pinned centrally; containers pin SDK, runtime and PostgreSQL patch versions.

## Verification boundary

The installed environment confirmed .NET SDK 10.0.302/runtime 10.0.10 and Python 3.12.7. External package retrieval is restricted in the current shell, so bUnit cannot be restored and is not claimed as passed; official Blazor renderer tests provide partial component evidence until the formal dependency becomes available.
