# Sprint 3 review

## Product evidence

- One enabled controlled-replay adapter.
- Three registered 16:9 condition assets: edge, depth and pose.
- Three paired 16:9 reference outputs.
- Complete control manifest: prompt, negative prompt, seed, steps and guidance.
- Idempotent job creation, persisted safety evaluation and two-job comparison.

## Validation record

Final acceptance evidence recorded on 2026-08-13:

| Check | Result |
|---|---|
| Python import/compile and direct allowlist check | Passed in the complete repository gate |
| Python Ruff and pytest | Passed in the pinned Python 3.12 container |
| OpenAPI, AsyncAPI and JSON Schema | Passed with `scripts/validate-contracts.py` |
| Five manifests and ten hashed evidence files | Passed with `scripts/check-artifact-manifests.py` |
| .NET build and xUnit/component suites | Passed in the pinned .NET container gate |
| EF idempotent migration generation | Passed with no model drift |
| Docker Compose configuration | Passed in the repository gate |
| Live Blazor -> API -> PostgreSQL smoke | Passed through CloudFront, Lambda and Neon |
| Responsive browser review | Passed at 1440 px, 768 px and 390 px without overflow or console errors |
| Interactive API documentation | Swagger UI loaded 15 operations from OpenAPI 3.1 |

## Deployment evidence

- Application: `https://d4nv0cxcyxmp4.cloudfront.net`
- Swagger UI: `https://d4nv0cxcyxmp4.cloudfront.net/swagger/index.html`
- OpenAPI: `https://d4nv0cxcyxmp4.cloudfront.net/openapi/v1.json`
- Immutable image tag: `p6-swagger-20260813-023440`
- Runtime: private S3 + CloudFront + request-scoped Lambda + Neon PostgreSQL.
- Portfolio audit: six expected CloudFront stacks present and zero App Runner services.

## Release decision

`v1.0.0-generative-ai-control-platform` is approved. The release records the complete controlled
evidence platform and its verified serverless delivery boundary; it does not claim model inference,
prompt alignment, semantic safety evaluation or production readiness.
