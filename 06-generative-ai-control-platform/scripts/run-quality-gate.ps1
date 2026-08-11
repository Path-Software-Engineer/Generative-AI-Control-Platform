param(
    [switch]$Containerized
)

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
$UseContainers = $Containerized -or
    -not (Get-Command dotnet -ErrorAction SilentlyContinue) -or
    -not (Get-Command python -ErrorAction SilentlyContinue)

function Invoke-CheckedCommand {
    param(
        [Parameter(Mandatory = $true)][string]$Command,
        [Parameter(Mandatory = $true)][string[]]$Arguments,
        [Parameter(Mandatory = $true)][string]$FailureMessage
    )

    & $Command @Arguments
    if ($LASTEXITCODE -ne 0) { throw $FailureMessage }
}

Push-Location $Root
try {
    New-Item -ItemType Directory -Path database/migrations -Force | Out-Null

    if ($UseContainers) {
        Write-Host "[1/8] Using pinned SDK containers because native .NET/Python validation hosts are unavailable or containerized validation was requested"
        if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
            throw "Docker is required for the containerized quality gate."
        }
        Invoke-CheckedCommand -Command "docker" -Arguments @("version", "--format", "{{.Server.Version}}") -FailureMessage "Docker Desktop is not reachable."

        $Mount = "type=bind,source=$Root,target=/workspace"
        $DotNetSteps = @(
            "set -eu"
            "dotnet tool restore"
        )
        foreach ($Project in $Projects) {
            $DotNetSteps += "dotnet restore -m:1 '$Project' --ignore-failed-sources --disable-parallel --verbosity quiet"
        }
        foreach ($Project in $Projects[0..1]) {
            $DotNetSteps += "dotnet build -m:1 '$Project' --no-restore -c Release --verbosity quiet"
        }
        foreach ($Project in $TestProjects) {
            $DotNetSteps += "dotnet test -m:1 '$Project' --no-restore -c Release --verbosity quiet"
        }
        $DotNetSteps += "dotnet tool run dotnet-ef migrations script --idempotent --project services/control-api/src/GenerativeAI.Control.Infrastructure/GenerativeAI.Control.Infrastructure.csproj --startup-project services/control-api/src/GenerativeAI.Control.Api/GenerativeAI.Control.Api.csproj --configuration Release --no-build --output database/migrations/001_initial_catalog.sql"

        Write-Host "[2/8] Restoring, building, testing and generating migration evidence with .NET SDK 10.0.302"
        Invoke-CheckedCommand -Command "docker" -Arguments @(
            "run", "--rm", "--mount", $Mount, "--workdir", "/workspace",
            "mcr.microsoft.com/dotnet/sdk:10.0.302", "sh", "-lc", ($DotNetSteps -join "`n")
        ) -FailureMessage ".NET containerized validation failed."

        $PythonSteps = @(
            "set -eu"
            "python -m pip install --disable-pip-version-check --no-cache-dir -r workers/generative-worker/requirements-dev.lock"
            "cd workers/generative-worker"
            "python -m ruff check src tests"
            "python -m pytest -q"
            "cd /workspace"
            "python -m ruff check --config workers/generative-worker/pyproject.toml scripts/validate-contracts.py scripts/check-artifact-manifests.py"
            "python scripts/validate-contracts.py"
            "python scripts/check-artifact-manifests.py"
        ) -join "`n"

        Write-Host "[3/8] Running Ruff, pytest and formal contract validators with Python 3.12.11"
        Invoke-CheckedCommand -Command "docker" -Arguments @(
            "run", "--rm", "--mount", $Mount, "--workdir", "/workspace",
            "python:3.12.11-slim-bookworm", "sh", "-lc", $PythonSteps
        ) -FailureMessage "Python containerized validation failed."
    }
    else {
        Write-Host "[1/8] Restoring pinned dependencies and tools"
        dotnet tool restore
        if ($LASTEXITCODE -ne 0) { throw "Pinned .NET tool restore failed." }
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
        Push-Location workers/generative-worker
        try {
            python -m ruff check src tests
            if ($LASTEXITCODE -ne 0) { throw "Worker Ruff validation failed." }
            python -m pytest -q
            if ($LASTEXITCODE -ne 0) { throw "Python contract tests failed." }
        }
        finally {
            Pop-Location
        }
        python -m ruff check --config workers/generative-worker/pyproject.toml scripts/validate-contracts.py scripts/check-artifact-manifests.py
        if ($LASTEXITCODE -ne 0) { throw "Repository script Ruff validation failed." }

        Write-Host "[5/8] Validating OpenAPI, AsyncAPI and JSON Schema"
        python scripts/validate-contracts.py
        if ($LASTEXITCODE -ne 0) { throw "Contract validation failed." }
        python scripts/check-artifact-manifests.py
        if ($LASTEXITCODE -ne 0) { throw "Artifact manifest validation failed." }

        Write-Host "[6/8] Generating idempotent EF migration evidence"
        dotnet tool run dotnet-ef migrations script --idempotent --project services/control-api/src/GenerativeAI.Control.Infrastructure/GenerativeAI.Control.Infrastructure.csproj --startup-project services/control-api/src/GenerativeAI.Control.Api/GenerativeAI.Control.Api.csproj --configuration Release --no-build --output database/migrations/001_initial_catalog.sql
        if ($LASTEXITCODE -ne 0) { throw "Migration script generation failed." }
    }

    $MigrationPath = Join-Path $Root "database/migrations/001_initial_catalog.sql"
    $MigrationSql = [System.IO.File]::ReadAllText($MigrationPath).TrimEnd() + "`n"
    [System.IO.File]::WriteAllText(
        $MigrationPath,
        $MigrationSql,
        [System.Text.UTF8Encoding]::new($false)
    )

    Write-Host "[6/8] Verifying Docker Compose definition"
    docker compose config --quiet
    if ($LASTEXITCODE -ne 0) { throw "Docker Compose configuration is invalid." }

    Write-Host "[7/8] Checking scope and repository hygiene"
    $ForbiddenMatches = Get-ChildItem -Path apps, services -Recurse -File |
        Where-Object { $_.Extension -in ".razor", ".cs" } |
        Select-String -Pattern "MapPost|/generation-jobs|@onclick|Generate now|Start job"
    if ($ForbiddenMatches) {
        $ForbiddenMatches | ForEach-Object {
            Write-Host "$($_.Path):$($_.LineNumber):$($_.Line.Trim())"
        }
        throw "A forbidden future execution control or fake runtime claim was found."
    }
    git diff --check
    if ($LASTEXITCODE -ne 0) { throw "Git whitespace validation failed." }

    Write-Host "[8/8] Gate summary"
    Write-Host "OK - Sprint 2 repository gate passed. Live PostgreSQL/browser smoke remains a separate acceptance step."
}
finally {
    Pop-Location
}
