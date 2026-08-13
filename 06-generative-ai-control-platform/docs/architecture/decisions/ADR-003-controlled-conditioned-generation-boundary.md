# ADR-003 — Controlled conditioned-generation boundary

## Status

Accepted for Sprint 3.

## Context

The product map asks for generation controls, adapters, outputs, comparisons and safety evaluation. The paired AI-project folders do not contain executable diffusion, ControlNet or LoRA artifacts, and the platform has no broker or isolated model worker. Presenting local images as prompt-generated output would therefore be false evidence.

## Decision

Sprint 3 implements a `ControlledEvidenceReplay`:

- one versioned, allowlisted adapter;
- three local condition assets and three paired output plates;
- SHA-256 and provenance registered in a manifest;
- bounded prompt, negative prompt, seed, steps and guidance controls;
- idempotent PostgreSQL job persistence and audit evidence;
- output comparison that reports changed controls only;
- a `ReviewRequired` safety result stating that no semantic evaluator ran.

The UI action is named **Create governed replay**. The API never claims model inference, alignment, image quality or prompt causality.

## Consequences

The product demonstrates the full software control plane and its contracts without fabricating an AI runtime. Real conditioned generation remains a future capability requiring reviewed model artifacts, broker topology, isolated workers, artifact storage, evaluation and operational controls.
