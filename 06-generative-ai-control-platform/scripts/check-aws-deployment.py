from __future__ import annotations

from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def read_required(relative_path: str) -> str:
    path = ROOT / relative_path
    if not path.is_file():
        raise SystemExit(f"Missing AWS deployment file: {relative_path}")
    content = path.read_text(encoding="utf-8")
    if not content.strip():
        raise SystemExit(f"AWS deployment file is empty: {relative_path}")
    return content


def require(content: str, fragment: str, label: str) -> None:
    if fragment not in content:
        raise SystemExit(f"AWS deployment validation failed: {label}")


def forbid(content: str, fragment: str, label: str) -> None:
    if fragment in content:
        raise SystemExit(f"AWS deployment validation failed: {label}")


def main() -> None:
    files = {
        "packages": read_required("Directory.Packages.props"),
        "template": read_required("infra/aws/template.yaml"),
        "dockerfile": read_required("infra/aws/api-lambda.Dockerfile"),
        "web_dockerfile": read_required("infra/aws/web-build.Dockerfile"),
        "deploy": read_required("infra/aws/deploy.ps1"),
        "secrets": read_required("infra/aws/configure-secrets.ps1"),
        "audit": read_required("infra/aws/audit-cloudfront.ps1"),
        "retire": read_required("infra/aws/retire-legacy-apprunner.ps1"),
        "destroy": read_required("infra/aws/destroy.ps1"),
        "readme": read_required("infra/aws/README.md"),
        "api_project": read_required(
            "services/control-api/src/GenerativeAI.Control.Api/GenerativeAI.Control.Api.csproj"
        ),
        "api_program": read_required(
            "services/control-api/src/GenerativeAI.Control.Api/Program.cs"
        ),
        "web_project": read_required(
            "apps/web/GenerativeAI.Control.Web/GenerativeAI.Control.Web.csproj"
        ),
        "payload_hash": read_required(
            "apps/web/GenerativeAI.Control.Web/Services/CloudFrontPayloadHashHandler.cs"
        ),
    }

    template = files["template"]
    for fragment, label in (
        ("Type: AWS::CloudFront::Distribution", "CloudFront distribution"),
        ("Type: AWS::S3::Bucket", "private static origin"),
        ("Type: AWS::Lambda::Function", "request-scoped API"),
        ("OriginAccessControlOriginType: s3", "private S3 OAC"),
        ("OriginAccessControlOriginType: lambda", "protected Lambda OAC"),
        ("AuthType: AWS_IAM", "protected Lambda Function URL"),
        ("PriceClass: PriceClass_100", "bounded CloudFront footprint"),
        ("RetentionInDays: 3", "bounded Lambda log retention"),
        ("DATABASE_CONNECTION_PARAMETER_NAME", "runtime SSM lookup"),
        ("ReservedConcurrentExecutions: !If", "quota-aware concurrency"),
        ("/api/*", "API routing"),
        ("/health/*", "health routing"),
        ("/openapi/*", "OpenAPI routing"),
        ("/swagger*", "Swagger UI routing"),
        ("QueryStringsConfig: {QueryStringBehavior: none}", "valid disabled-cache policy"),
        ("QueryStringsConfig: {QueryStringBehavior: all}", "origin query-string forwarding"),
    ):
        require(template, fragment, label)
    for fragment, label in (
        ("AWS::AppRunner::", "App Runner must be absent"),
        ("AWS::RDS::", "AWS database must be absent"),
        ("AWS::ElasticLoadBalancing", "load balancers must be absent"),
        ("AWS::EC2::NatGateway", "NAT Gateway must be absent"),
    ):
        forbid(template, fragment, label)

    dockerfile = files["dockerfile"]
    require(dockerfile, "aws-lambda-adapter", "Lambda Web Adapter")
    require(dockerfile, "mcr.microsoft.com/dotnet/aspnet:10.0.10", ".NET runtime")
    require(
        dockerfile,
        "migrations has-pending-model-changes",
        "EF migration/model consistency gate",
    )
    require(dockerfile, "USER $APP_UID", "non-root runtime")
    forbid(dockerfile, "nginx", "API image must not include a permanent web server tier")

    web_dockerfile = files["web_dockerfile"]
    require(web_dockerfile, "mcr.microsoft.com/dotnet/sdk:10.0.302", "pinned WebAssembly SDK")
    require(web_dockerfile, "FROM scratch AS export", "static-only WebAssembly export")
    require(web_dockerfile, "/app/publish/wwwroot/", "WebAssembly wwwroot export")

    web_project = files["web_project"]
    require(web_project, "Microsoft.NET.Sdk.BlazorWebAssembly", "static WebAssembly frontend")
    require(web_project, "Microsoft.Extensions.Http", "typed HttpClient registration package")
    forbid(web_project, "Microsoft.NET.Sdk.Web", "server-hosted Blazor frontend")
    require(files["payload_hash"], "x-amz-content-sha256", "signed POST payload hash")

    require(
        files["packages"],
        'Swashbuckle.AspNetCore.SwaggerUI" Version="10.2.3"',
        "pinned Swagger UI package version",
    )
    require(
        files["api_project"],
        "Swashbuckle.AspNetCore.SwaggerUI",
        "pinned interactive API documentation package",
    )
    require(files["api_program"], "UseSwaggerUI", "Swagger UI middleware")
    require(
        files["api_program"],
        'SwaggerEndpoint("/openapi/v1.json"',
        "ASP.NET Core OpenAPI document binding",
    )

    deploy = files["deploy"]
    for fragment, label in (
        ("[switch]$PreflightOnly", "preflight mode"),
        ("[switch]$SmokeOnly", "smoke-only mode"),
        ("[switch]$ReusePublishedImage", "image reuse mode"),
        ('foreach ($command in @("aws", "git"))', "host-independent preflight tools"),
        ("Serverless repository contract is missing", "PowerShell serverless contract gate"),
        ("web-build.Dockerfile", "containerized WebAssembly build"),
        ("type=local,dest=$WebBuild", "containerized static bundle export"),
        ("s3", "private static publishing"),
        ("create-invalidation", "CloudFront release invalidation"),
        ("Project 06 remote serverless smoke", "project-scoped deployment acceptance"),
        ("/swagger/index.html", "interactive API documentation smoke"),
        ("Swagger UI:", "interactive API documentation output"),
        ("filter-log-events", "automatic Lambda startup diagnostics"),
        ("audit-cloudfront.ps1", "live inventory audit"),
        ("if ($SmokeOnly)", "smoke-only inventory gate"),
        ("imageCountMoreThan", "ECR retention"),
    ):
        require(deploy, fragment, label)
    forbid(deploy, "apprunner", "deployment must not query or create App Runner")
    forbid(deploy, 'Invoke-Native -Command "python"', "deployment must not require host Python")

    require(files["secrets"], 'Read-Host "Neon PostgreSQL', "masked Neon input")
    require(files["secrets"], '"SecureString"', "SSM SecureString")
    require(files["audit"], "list-services", "App Runner absence audit")
    require(
        files["audit"],
        "Expected CloudFront portfolio stacks are absent",
        "complete stack audit",
    )
    require(files["retire"], "-not $Apply", "read-only legacy retirement preflight")
    require(files["retire"], "serverless", "replacement validation before retirement")
    require(files["destroy"], "-ConfirmProjectCode", "guarded destruction")

    print("OK - AWS Project 06 serverless deployment package check passed")
    print("Runtime: CloudFront | private S3 | Lambda on demand | Neon PostgreSQL")
    print("App Runner: forbidden by repository contract")


if __name__ == "__main__":
    main()
