# Sprint 1 — Generative Models Visual Notes

## Goal

Deliver an integrated Blazor, ASP.NET Core and PostgreSQL product that explains VAE, GAN and diffusion mechanisms with safety and provenance, without pretending model runs exist.

## Scope and evidence

- Three published model families and three visual notes.
- Twelve ordered mechanism stages.
- Three SHA-256-registered artifact manifests.
- Four safety notes with risk, control and remaining limitation.
- Five versioned read endpoints.
- OpenAPI 3.1, AsyncAPI 3.0 and JSON Schema 2020-12.
- Initial EF Core migration and deterministic PostgreSQL seed.
- Responsive, keyboard-readable Blazor portal with deep links.

## Day traceability

| Global day | Local day | Output | Evidence |
|---:|---:|---|---|
| 855 | 1 | Product exploration | charter, stories, risk model |
| 856 | 2 | Generative taxonomy | glossary and domain model |
| 857 | 3 | Monorepo bootstrap | solution, worker boundary, contracts, infra |
| 858 | 4 | HTTP contracts | OpenAPI and stable errors |
| 859 | 5 | PostgreSQL model | EF mappings and migration |
| 860 | 6 | API vertical slice | repository to `/api/v1/model-families` |
| 861 | 7 | Blazor shell | layout, API client, loading/error states |
| 862 | 8 | Visual exploration | hierarchy and accessibility criteria |
| 863 | 9 | Editorial pipeline | published-only queries, versioned seed |
| 864 | 10 | VAE note | four-stage visual note and manifest |
| 865 | 11 | GAN note | adversarial loop and interpretation warning |
| 866 | 12 | Diffusion note | denoising path and Project 32 boundary |
| 867 | 13 | Search and navigation | GET filters, deep links, keyboard semantics |
| 868 | 14 | Safety and comparison | safety cards and non-ranked comparison |
| 869 | 15 | Integration review | traceability and stabilization plan |
| 870 | 16 | Async contracts | inactive AsyncAPI/JSON Schema boundary |
| 871 | 17 | Responsive accessibility | focus, contrast, semantics, reduced motion |
| 872 | 18 | Full notes integration | Compose and live smoke script |
| 873 | 19 | Security and quality | threat model, validators and gate |
| 874 | 20 | Release candidate | changelog, demo and evidence manifest |
| 875 | 21 | Release decision | blocked unless every release check passes |

## Definition of Done status

| Criterion | Status |
|---|---|
| VAE, GAN and diffusion from real PostgreSQL data | Verified against a clean local PostgreSQL 18.4 instance |
| Safety notes and base comparison | Implemented |
| Versioned HTTP and async contracts | Validated |
| Blazor, API and PostgreSQL integrated | Live HTTP smoke passed with 3 families, 3 notes, 4 safety notes and 3 manifests |
| Accessibility, loading and errors | Implemented; viewport, console, keyboard and reduced-motion browser review blocked by the Codex browser runtime |
| Suites and gates green | Root repository gate passed; formal bUnit package remains unavailable |
| Documentation and demo | Implemented |
| No fake jobs, controls or metrics | Verified by scope check |

The pinned PostgreSQL 17.10 Compose topology still requires Docker-engine acceptance. The Sprint 1 baseline may be tagged to preserve the implemented and reproducibly validated scope, while browser, Docker-engine and formal bUnit acceptance remain explicitly open. This is deliberate evidence governance, not a reduced Definition of Done.
