# Threat model through Sprint 2

| Threat | Current control | Remaining boundary |
|---|---|---|
| Draft or unsupported content appears as evidence | Repository queries return only `Published` notes | Editorial approval is seeded, not yet a privileged command workflow |
| Artifact path traversal or executable input | Artifact URIs are controlled seed data; no upload or file endpoint exists | Future uploads require type, size, hash and storage allowlists |
| Scientific claim is inferred from a diagram | Every note exposes an interpretation boundary and provenance | External scientific validation remains owned by AI Engineer labs |
| Search produces SQL injection | EF Core expressions are parameterized; wildcard characters are escaped | Rate limiting is deferred until a public deployment exists |
| Secrets leak to Git or logs | Only local Compose credentials are committed; structured logs omit payloads and connection strings | Production secret management is a deployment decision |
| Reference fixture is presented as model output | Evidence kind, visible fixture labels, source reference and boundary travel together from domain to UI | Imported experiments need a separately reviewed ingestion command and provenance policy |
| Snapshot reference escapes the application boundary | Domain permits only rooted local evidence URIs and validates 64-character SHA-256 values | Future object-storage URLs require an explicit host and content-type allowlist |
| Loss curve is treated as a quality certificate | Exact values are paired with sample notes, failure modes and a visible interpretation warning | External quality metrics and scientific validation remain outside this software record |
| Arbitrary Python is executed | No execution endpoint, adapter registry, broker or worker loop exists | A future execution sprint must preserve an explicit adapter allowlist |
| Message contract drift | Versioned schemas, examples and reference validation run in the gate | Runtime producer-consumer compatibility starts with the broker implementation |

Safety and failure notes are product guidance, not a guarantee that a model or future output is safe.
