# Threat model through Sprint 3

| Threat | Current control | Remaining boundary |
|---|---|---|
| Draft or unsupported content appears as evidence | Repository queries return only `Published` notes | Editorial approval is seeded, not yet a privileged command workflow |
| Artifact path traversal or executable input | Artifact URIs are controlled seed data; no upload or file endpoint exists | Future uploads require type, size, hash and storage allowlists |
| Scientific claim is inferred from a diagram | Every note exposes an interpretation boundary and provenance | External scientific validation remains owned by AI Engineer labs |
| Search produces SQL injection | EF Core expressions are parameterized; wildcard characters are escaped | Rate limiting is deferred until a public deployment exists |
| Secrets leak to Git or logs | Local Compose uses isolated credentials; AWS reads the Neon connection from one SSM `SecureString`; structured logs omit payloads and connection strings | Secret rotation and database-role lifecycle remain operator responsibilities |
| Reference fixture is presented as model output | Evidence kind, visible fixture labels, source reference and boundary travel together from domain to UI | Imported experiments need a separately reviewed ingestion command and provenance policy |
| Snapshot reference escapes the application boundary | Domain permits only rooted local evidence URIs and validates 64-character SHA-256 values | Future object-storage URLs require an explicit host and content-type allowlist |
| Loss curve is treated as a quality certificate | Exact values are paired with sample notes, failure modes and a visible interpretation warning | External quality metrics and scientific validation remain outside this software record |
| Arbitrary Python or model code is executed | API accepts only a registered adapter slug; the Python seam has a fixed registry and no worker loop | Real execution needs isolated workers, signed model artifacts and resource quotas |
| Prompt text becomes an unsupported generated-media claim | Prompt and negative prompt are stored only as controls; output provenance says the plate is repository-authored | Semantic alignment is not evaluated and every replay remains `ReviewRequired` |
| Untrusted media path or content enters the UI | Condition and output URIs use local SVG regex allowlists and registered SHA-256 digests | User uploads require storage, decoding, size, MIME and malware controls |
| Duplicate commands create duplicate evidence | `Idempotency-Key` is required and uniquely persisted; repeat requests return the original job | Distributed outbox/inbox deduplication remains necessary with a broker |
| Comparison implies causality or model quality | API compares only controls and registered artifacts and returns an interpretation boundary | Scientific evaluation requires real experiments and reviewed metrics |
| Message contract drift | Versioned schemas, positive/negative examples and reference validation run in the gate | Runtime producer-consumer compatibility starts with a broker implementation |
| Public portfolio traffic exhausts compute | Lambda is request-scoped, has no provisioned concurrency, CloudFront caches only static files and the function retains bounded memory and timeout settings | Authentication, API throttling and account-level concurrency governance remain required before broader exposure |
| A client bypasses the public edge | Both the private S3 origin and `AWS_IAM` Lambda Function URL accept only signed CloudFront origin access | Distribution-policy changes require security review and repeatable remote smoke evidence |
| A write request reaches the signed Lambda origin with an ambiguous body | The WebAssembly client sends `x-amz-content-sha256`; CloudFront signs the protected origin request and API schemas validate the payload | Non-browser API clients must implement the same payload-hash contract |
| Container state is mistaken for persistence | PostgreSQL state remains in Neon and the container filesystem is treated as disposable | Database backup and retention remain governed by the external Neon plan |

Safety and failure notes are product guidance, not a guarantee that a model or future output is safe.
