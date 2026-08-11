# User Stories

## US-S1-001 — Explore generative model families

**Story:** As a learner, I want to see the supported generative model families so that I can choose a mechanism to study.

**Acceptance criteria:**

- Given the published catalog, when the overview loads, then VAE, GAN and diffusion appear in deterministic order.
- Each family shows its mechanism, version and number of published notes.
- Loading, empty and unavailable states remain distinguishable.

**Status:** Implemented.

**Evidence:** `GET /api/v1/model-families`, `Home.razor`, `FamilyCard.razor`.

## US-S1-002 — Read a visual mechanism note

**Story:** As a technical reviewer, I want to follow each model mechanism stage by stage so that I can explain what the diagram does and does not prove.

**Acceptance criteria:**

- Each published note has at least one ordered stage, a summary and an interpretation boundary.
- A deep link retrieves a note by stable slug.
- Unknown or unpublished slugs return stable Problem Details.

**Status:** Implemented.

**Evidence:** `GET /api/v1/model-notes/{slug}`, `NoteDetail.razor`, `FlowDiagram.razor`.

## US-S1-003 — Find relevant notes

**Story:** As a learner, I want to filter by family and search the published catalog so that I can reach relevant evidence without browsing source code.

**Acceptance criteria:**

- Family and text filters use shareable GET query parameters.
- Search is case-insensitive and escapes PostgreSQL wildcard input.
- The frontend contains no duplicate catalog fixtures.

**Status:** Implemented.

**Evidence:** `GET /api/v1/model-notes?family=&query=`, `Notes.razor`, `PostgresModelCatalogRepository.cs`.

## US-S1-004 — Compare model families responsibly

**Story:** As a reviewer, I want to compare VAE, GAN and diffusion mechanisms together so that I can discuss trade-offs without treating one metric as a universal ranking.

**Acceptance criteria:**

- Selected families are loaded from the API.
- The comparison shows mechanisms and explicit evidence boundaries.
- The view exposes no invented score, training status or winner.

**Status:** Implemented.

**Evidence:** `Compare.razor`, `ComparisonColumn.razor`, `GET /api/v1/model-families`.

## US-S1-005 — Inspect safety and provenance

**Story:** As a responsible AI reviewer, I want risks, controls, limitations and artifact provenance to remain visible so that I do not confuse an explanation with validated runtime evidence.

**Acceptance criteria:**

- Every safety note separates risk, control and remaining boundary.
- Every visual note exposes one URI, provenance statement and 64-character SHA-256 value.
- Conceptual evidence is labeled as non-runtime evidence.

**Status:** Implemented.

**Evidence:** `GET /api/v1/safety-notes`, `Safety.razor`, `ArtifactReference`, `artifacts/manifests/`.

## Sprint 2 — GAN Training Progress Board

## US-S2-001 — Understand the adversarial responsibilities

**Story:** As a learner, I want to distinguish the generator, discriminator and adversarial loop so that I can interpret the progress board correctly.

**Acceptance criteria:**

- Three ordered concept cards are loaded from the API.
- Each card separates responsibility from interpretation boundary.
- No card presents a loss as a universal quality score.

**Status:** Implemented.

**Evidence:** `GET /api/v1/gan-progress/concepts`, `GanConceptCard.razor`.

## US-S2-002 — Review losses and epoch samples together

**Story:** As a technical reviewer, I want one coherent run view so that numeric movement and qualitative evidence are not interpreted in isolation.

**Acceptance criteria:**

- The selected run exposes seven chronologically ordered loss observations.
- Four epoch plates expose stable repository paths and SHA-256 hashes.
- The chart, exact-value table and sample gallery use the same API resource.

**Status:** Implemented.

**Evidence:** `GET /api/v1/gan-progress/runs/{slug}`, `GanProgress.razor`, `GanLossChart.razor`, `GanSampleCard.razor`.

## US-S2-003 — Inspect GAN failure modes

**Story:** As a responsible AI reviewer, I want observable signals, available evidence and response guidance separated so that I can challenge an apparently healthy trajectory.

**Acceptance criteria:**

- Four failure modes are attached to the registered run.
- Every failure card separates signal, evidence and response.
- The board states whether a mode is illustrated by the fixture or only documented.

**Status:** Implemented.

**Evidence:** `GanFailureMode`, `GanFailureCard.razor`, `GanProgressSeeder.cs`.

## US-S2-004 — Verify the evidence boundary

**Story:** As a reviewer, I want the origin and limitations of the run to remain visible so that I do not confuse a reference fixture with measured training output.

**Acceptance criteria:**

- The run declares `ControlledReferenceFixture` or `ImportedExperiment` explicitly.
- The current run states that it is not PyTorch output and makes no convergence claim.
- Four plate hashes and the run manifest fail validation when repository evidence drifts.

**Status:** Implemented.

**Evidence:** `GanEvidenceKind`, `docs/evidence/gan-progress-reference-fixture.md`, `artifacts/manifests/gan-progress-reference-run-v1.json`.
