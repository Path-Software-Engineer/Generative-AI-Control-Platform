# Sprint 3 — Conditioned Generation Control Panel

## Goal

Deliver the final product module for constructing, persisting and comparing governed conditioned-generation controls while preserving an honest evidence boundary.

## User flow

```text
registered adapter + condition asset
-> bounded prompt / negative prompt / seed / steps / guidance
-> idempotent governed replay
-> persisted manifest + registered output + safety limitation
-> field-level comparison
```

## Implemented scope

- `Conditioning` domain aggregate and invariants.
- PostgreSQL tables, migration, deterministic seed and audit entry.
- Summary, catalog, jobs, job detail and comparison HTTP resources.
- Interactive Blazor route at `/conditioned-generation`.
- One allowlisted adapter and three immutable condition/output pairs.
- Versioned OpenAPI, AsyncAPI and JSON Schema contracts.
- Domain, application, component and Python registry tests.
- Repository manifest validation and cross-layer live smoke.

## Evidence boundary

The enabled adapter performs a `ControlledEvidenceReplay`. It selects a registered output from the condition asset and persists the requested controls. It does not execute diffusion, ControlNet or LoRA, interpret the prompt, measure alignment or establish causality. Every result is marked `ReviewRequired`.

## Closure criteria

- Repository gate passes without warnings or contract drift.
- PostgreSQL, API and web containers are healthy.
- Live smoke creates/replays an idempotent job, compares two records and verifies the rendered route.
- Responsive browser review covers desktop, tablet and mobile without console/runtime errors.
- The final tag is created only after these checks pass.
