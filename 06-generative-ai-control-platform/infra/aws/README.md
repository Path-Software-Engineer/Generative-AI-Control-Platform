# AWS serverless deployment

Project 06 uses a request-driven AWS boundary:

```text
Browser
  -> CloudFront (one public HTTPS URL)
       -> private S3 origin: Blazor WebAssembly
       -> protected Lambda Function URL: ASP.NET Core API
            -> Neon PostgreSQL (TLS)
```

There is no App Runner service, EC2 instance, load balancer, NAT Gateway or provisioned database.
CloudFront signs both private origins with Origin Access Control. The Lambda API is invoked only by
CloudFront and scales to zero between requests. Neon remains the persistent source of truth.

This architecture minimizes idle compute but cannot promise a zero invoice. CloudFront requests,
Lambda invocations and duration, S3, ECR, CloudWatch logs, transfer and Neon remain metered surfaces.
The repository enforces a two-image ECR policy, three-day Lambda log retention, `PriceClass_100`, one
bounded Lambda function and the existing AWS budget guardrail.

AWS requires `x-amz-content-sha256` for request bodies forwarded through a Lambda Function URL OAC.
The WebAssembly client computes that SHA-256 header before POST requests.

## Prerequisites

- AWS CLI v2 authenticated as profile `paths`.
- Docker Desktop with the Linux engine running.
- Docker builds both the pinned .NET Lambda image and the Blazor WebAssembly bundle; no host .NET SDK is required.
- Existing budget `Software Engineer AWS Portfolio Guardrail`.
- Neon database `sf_p06_generative_ai_control`.
- SSM SecureString `/sf/06/generative-ai-control/database-connection`.

Configure or replace the Neon connection without writing it to the repository:

```powershell
.\infra\aws\configure-secrets.ps1 -Profile "paths" -Region "us-east-1"
```

## Preflight

```powershell
.\infra\aws\deploy.ps1 `
  -Profile "paths" `
  -Region "us-east-1" `
  -PreflightOnly
```

Preflight checks identity, budget, SSM, CloudFormation syntax, Docker and the repository serverless
contract. It creates no resource.

Python and the .NET SDK are not host prerequisites for deployment. The repository contract is checked
directly by PowerShell, while Docker performs the pinned .NET builds.

## Deploy

```powershell
$ImageTag = "p6-s3-$(Get-Date -Format 'yyyyMMdd-HHmmss')"

.\infra\aws\deploy.ps1 `
  -Profile "paths" `
  -Region "us-east-1" `
  -ImageTag $ImageTag `
  -RecoverFailedStack
```

The script builds and pushes the ASP.NET Core Lambda image, deploys CloudFormation, publishes the
Blazor WebAssembly bundle to the private S3 origin, invalidates CloudFront and runs semantic smoke
tests against the SPA, API, Swagger UI and OpenAPI document.

After deployment, the single CloudFront URL exposes:

- Application: `/`
- Swagger UI: `/swagger/index.html`
- OpenAPI document: `/openapi/v1.json`

Reuse an image after an interrupted deployment:

```powershell
.\infra\aws\deploy.ps1 `
  -Profile "paths" `
  -Region "us-east-1" `
  -ImageTag $ImageTag `
  -ReusePublishedImage `
  -RecoverFailedStack
```

## Verify the real AWS inventory

```powershell
.\infra\aws\audit-cloudfront.ps1 -Profile "paths" -Region "us-east-1"
```

The audit lists the expected Software and AI portfolio stacks. It fails when any expected stack is
absent, lacks a CloudFront `ApplicationUrl`, or when any legacy App Runner service remains.

Retire only the two legacy App Runner stacks after revalidating their three CloudFront replacements:

```powershell
.\infra\aws\retire-legacy-apprunner.ps1 -Profile "paths" -Region "us-east-1"
.\infra\aws\retire-legacy-apprunner.ps1 -Profile "paths" -Region "us-east-1" -Apply
```

The first invocation is read-only. The second deletes the legacy Project 20 and Project 23
CloudFormation stacks only after all three replacement stacks are complete, expose CloudFront and
pass their readiness endpoints.

## Smoke only

```powershell
.\infra\aws\deploy.ps1 -Profile "paths" -Region "us-east-1" -SmokeOnly
```

If the Lambda readiness check fails, the deployment script prints the latest 20 minutes of startup
events from the Project 06 CloudWatch log group before returning the original failure.

## Destruction

```powershell
.\infra\aws\destroy.ps1 `
  -Profile "paths" `
  -Region "us-east-1" `
  -ConfirmProjectCode "sf-06"
```

Destruction remains separate from deployment. The external Neon database and its SSM parameter are
preserved; ECR is deleted only with `-DeleteImages`.
