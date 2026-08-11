$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $PSScriptRoot
$Projects = @(
    "services/control-api/src/GenerativeAI.Control.Api/GenerativeAI.Control.Api.csproj",
    "apps/web/GenerativeAI.Control.Web/GenerativeAI.Control.Web.csproj",
    "tests/dotnet/GenerativeAI.Control.Domain.Tests/GenerativeAI.Control.Domain.Tests.csproj",
    "tests/dotnet/GenerativeAI.Control.Api.Tests/GenerativeAI.Control.Api.Tests.csproj",
    "tests/dotnet/GenerativeAI.Control.Web.Tests/GenerativeAI.Control.Web.Tests.csproj"
)
$TestProjects = $Projects[2..4]

Push-Location $Root
try {
    Write-Host "[1/8] Restoring pinned dependencies"
    foreach ($Project in $Projects) {
        dotnet restore -m:1 $Project --ignore-failed-sources --disable-parallel --verbosity quiet
        if ($LASTEXITCODE -ne 0) { throw "Restore failed: $Project" }
    }

    Write-Host "[2/8] Building .NET production projects"
    foreach ($Project in $Projects[0..1]) {
        dotnet build -m:1 $Project --no-restore -c Release --verbosity quiet
        if ($LASTEXITCODE -ne 0) { throw "Build failed: $Project" }
    }

    Write-Host "[3/8] Running xUnit and Blazor renderer component suites"
    foreach ($Project in $TestProjects) {
        dotnet test -m:1 $Project --no-restore -c Release --verbosity quiet
        if ($LASTEXITCODE -ne 0) { throw "Test suite failed: $Project" }
    }

    Write-Host "[4/8] Validating Python boundary"
    python -m ruff check workers/generative-worker scripts/validate-contracts.py scripts/check-artifact-manifests.py
    if ($LASTEXITCODE -ne 0) { throw "Ruff validation failed." }
    python -m pytest workers/generative-worker/tests -q
    if ($LASTEXITCODE -ne 0) { throw "Python contract tests failed." }

    Write-Host "[5/8] Validating OpenAPI, AsyncAPI and JSON Schema"
    python scripts/validate-contracts.py
    if ($LASTEXITCODE -ne 0) { throw "Contract validation failed." }
    python scripts/check-artifact-manifests.py
    if ($LASTEXITCODE -ne 0) { throw "Artifact manifest validation failed." }

    Write-Host "[6/8] Verifying migration and Compose definitions"
    New-Item -ItemType Directory -Path database/migrations -Force | Out-Null
    dotnet ef migrations script --idempotent --project services/control-api/src/GenerativeAI.Control.Infrastructure/GenerativeAI.Control.Infrastructure.csproj --startup-project services/control-api/src/GenerativeAI.Control.Api/GenerativeAI.Control.Api.csproj --configuration Release --no-build --output database/migrations/001_initial_catalog.sql
    if ($LASTEXITCODE -ne 0) { throw "Migration script generation failed." }
    docker compose config --quiet
    if ($LASTEXITCODE -ne 0) { throw "Docker Compose configuration is invalid." }

    Write-Host "[7/8] Checking scope and repository hygiene"
    if (rg -n "MapPost|/generation-jobs|@onclick|Generate now|Start job" apps services --glob "*.razor" --glob "*.cs") {
        throw "A forbidden Sprint 2/3 execution control or fake runtime claim was found."
    }
    git diff --check
    if ($LASTEXITCODE -ne 0) { throw "Git whitespace validation failed." }

    Write-Host "[8/8] Gate summary"
    Write-Host "OK - Sprint 1 repository gate passed. Live PostgreSQL/browser smoke remains a separate acceptance step."
}
finally {
    Pop-Location
}
