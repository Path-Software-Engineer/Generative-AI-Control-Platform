# Sprint 1 threat model

| Threat | Sprint 1 control | Remaining boundary |
|---|---|---|
| Draft or unsupported content appears as evidence | Repository queries return only `Published` notes | Editorial approval is seeded, not yet a privileged command workflow |
| Artifact path traversal or executable input | Artifact URIs are controlled seed data; no upload or file endpoint exists | Future uploads require type, size, hash and storage allowlists |
| Scientific claim is inferred from a diagram | Every note exposes an interpretation boundary and provenance | External scientific validation remains owned by AI Engineer labs |
| Search produces SQL injection | EF Core expressions are parameterized; wildcard characters are escaped | Rate limiting is deferred until a public deployment exists |
| Secrets leak to Git or logs | Only local Compose credentials are committed; structured logs omit payloads and connection strings | Production secret management is a deployment decision |
| Arbitrary Python is executed | No execution endpoint, adapter registry, broker or worker loop exists | Sprint 2 must preserve an explicit adapter allowlist |
| Message contract drift | Versioned schemas, examples and reference validation run in the gate | Runtime producer-consumer compatibility starts with the broker implementation |

Safety notes are product guidance, not a guarantee that a model or future output is safe.
