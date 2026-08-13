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
$Solution = "GenerativeAIControlPlatform.slnx"
$NuGetCacheVolume = "generative-ai-control-nuget-cache"
$PipCacheVolume = "generative-ai-control-pip-cache"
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

function Normalize-MigrationSql {
    param([Parameter(Mandatory = $true)][string]$Path)

    $MigrationSql = [System.IO.File]::ReadAllText($Path).
        TrimStart([char]0xFEFF).
        TrimEnd() + "`n"
    [System.IO.File]::WriteAllText(
        $Path,
        $MigrationSql,
        [System.Text.UTF8Encoding]::new($false)
    )
}

Push-Location $Root
try {
    New-Item -ItemType Directory -Path database/migrations -Force | Out-Null
    $QualityGateLogDirectory = Join-Path $Root ".tmp/quality-gate"
    $PythonContainerLog = Join-Path $QualityGateLogDirectory "python-container.log"
    New-Item -ItemType Directory -Path $QualityGateLogDirectory -Force | Out-Null

    if ($UseContainers) {
        Write-Host "[1/8] Using pinned SDK containers because native .NET/Python validation hosts are unavailable or containerized validation was requested"
        if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
            throw "Docker is required for the containerized quality gate."
        }
        Invoke-CheckedCommand -Command "docker" -Arguments @("version", "--format", "{{.Server.Version}}") -FailureMessage "Docker Desktop is not reachable."

        $Mount = "type=bind,source=$Root,target=/workspace"
        $NuGetMount = "type=volume,source=$NuGetCacheVolume,target=/root/.nuget/packages"
        $PipMount = "type=volume,source=$PipCacheVolume,target=/root/.cache/pip"
        $DotNetSteps = @(
            "set -eu"
            "export DOTNET_CLI_TELEMETRY_OPTOUT=1"
            "export DOTNET_NOLOGO=1"
            "echo '[dotnet 1/7] Restoring the pinned EF CLI tool'"
            "dotnet tool restore"
            "echo '[dotnet 2/7] Restoring the complete solution'"
            "dotnet restore -m:1 '$Solution' --ignore-failed-sources --disable-parallel --verbosity minimal"
            "echo '[dotnet 3/7] Building the complete solution'"
            "dotnet build -m:1 '$Solution' --no-restore -c Release --verbosity minimal"
        )
        $TestStep = 4
        foreach ($Project in $TestProjects) {
            $DotNetSteps += "echo '[dotnet $TestStep/7] Testing $Project'"
            $DotNetSteps += "dotnet test -m:1 '$Project' --no-restore --no-build -c Release --verbosity minimal"
            $TestStep++
        }
        $DotNetSteps += "echo '[dotnet 7/7] Verifying the EF model and generating migration evidence'"
        $DotNetSteps += "dotnet tool run dotnet-ef migrations has-pending-model-changes --project services/control-api/src/GenerativeAI.Control.Infrastructure/GenerativeAI.Control.Infrastructure.csproj --startup-project services/control-api/src/GenerativeAI.Control.Api/GenerativeAI.Control.Api.csproj --configuration Release --no-build"
        $DotNetSteps += "dotnet tool run dotnet-ef migrations script --idempotent --project services/control-api/src/GenerativeAI.Control.Infrastructure/GenerativeAI.Control.Infrastructure.csproj --startup-project services/control-api/src/GenerativeAI.Control.Api/GenerativeAI.Control.Api.csproj --configuration Release --no-build --output database/migrations/001_initial_catalog.sql"

        Write-Host "[2/8] Restoring, building, testing and generating migration evidence with .NET SDK 10.0.302"
        Invoke-CheckedCommand -Command "docker" -Arguments @(
            "run", "--rm", "--init", "--mount", $Mount, "--mount", $NuGetMount, "--workdir", "/workspace",
            "mcr.microsoft.com/dotnet/sdk:10.0.302", "sh", "-lc", ($DotNetSteps -join "`n")
        ) -FailureMessage ".NET containerized validation failed."
        Normalize-MigrationSql -Path (Join-Path $Root "database/migrations/001_initial_catalog.sql")

        $PythonSteps = @(
            "set -euo pipefail"
            "mkdir -p /workspace/.tmp/quality-gate"
            "exec > >(tee /workspace/.tmp/quality-gate/python-container.log) 2>&1"
            "export PYTHONDONTWRITEBYTECODE=1"
            "echo '[python 1/7] Installing pinned worker validation dependencies'"
            "python -m pip install --disable-pip-version-check -r workers/generative-worker/requirements-dev.lock"
            "cd workers/generative-worker"
            "echo '[python 2/7] Running worker Ruff checks'"
            "python -m ruff check src tests"
            "echo '[python 3/7] Running worker pytest suite'"
            "python -m pytest -q"
            "cd /workspace"
            "echo '[python 4/7] Running repository Python Ruff checks'"
            "python -m ruff check --config workers/generative-worker/pyproject.toml scripts/validate-contracts.py scripts/check-artifact-manifests.py scripts/check-aws-deployment.py"
            "echo '[python 5/7] Validating OpenAPI, AsyncAPI and JSON Schema contracts'"
            "python scripts/validate-contracts.py"
            "echo '[python 6/7] Validating registered artifact manifests'"
            "python scripts/check-artifact-manifests.py"
            "echo '[python 7/7] Validating the AWS serverless deployment package'"
            "python scripts/check-aws-deployment.py"
        ) -join "`n"

        Write-Host "[3/8] Running Ruff, pytest and formal contract validators with Python 3.12.11"
        Invoke-CheckedCommand -Command "docker" -Arguments @(
            "run", "--rm", "--init", "--mount", $Mount, "--mount", $PipMount, "--workdir", "/workspace",
            "python:3.12.11-slim-bookworm", "bash", "-lc", $PythonSteps
        ) -FailureMessage "Python containerized validation failed. Full log: $PythonContainerLog"
    }
    else {
        Write-Host "[1/8] Restoring pinned dependencies and tools"
        dotnet tool restore
        if ($LASTEXITCODE -ne 0) { throw "Pinned .NET tool restore failed." }
        dotnet restore -m:1 $Solution --ignore-failed-sources --disable-parallel --verbosity minimal
        if ($LASTEXITCODE -ne 0) { throw "Solution restore failed." }

        Write-Host "[2/8] Building the complete .NET solution"
        dotnet build -m:1 $Solution --no-restore -c Release --verbosity minimal
        if ($LASTEXITCODE -ne 0) { throw "Solution build failed." }

        Write-Host "[3/8] Running xUnit and Blazor renderer component suites"
        foreach ($Project in $TestProjects) {
            dotnet test -m:1 $Project --no-restore --no-build -c Release --verbosity minimal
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
        python -m ruff check --config workers/generative-worker/pyproject.toml scripts/validate-contracts.py scripts/check-artifact-manifests.py scripts/check-aws-deployment.py
        if ($LASTEXITCODE -ne 0) { throw "Repository script Ruff validation failed." }

        Write-Host "[5/8] Validating OpenAPI, AsyncAPI and JSON Schema"
        python scripts/validate-contracts.py
        if ($LASTEXITCODE -ne 0) { throw "Contract validation failed." }
        python scripts/check-artifact-manifests.py
        if ($LASTEXITCODE -ne 0) { throw "Artifact manifest validation failed." }
        python scripts/check-aws-deployment.py
        if ($LASTEXITCODE -ne 0) { throw "AWS deployment package validation failed." }

        Write-Host "[6/8] Checking the EF model and generating idempotent migration evidence"
        dotnet tool run dotnet-ef migrations has-pending-model-changes --project services/control-api/src/GenerativeAI.Control.Infrastructure/GenerativeAI.Control.Infrastructure.csproj --startup-project services/control-api/src/GenerativeAI.Control.Api/GenerativeAI.Control.Api.csproj --configuration Release --no-build
        if ($LASTEXITCODE -ne 0) { throw "The EF Core model has pending changes." }
        dotnet tool run dotnet-ef migrations script --idempotent --project services/control-api/src/GenerativeAI.Control.Infrastructure/GenerativeAI.Control.Infrastructure.csproj --startup-project services/control-api/src/GenerativeAI.Control.Api/GenerativeAI.Control.Api.csproj --configuration Release --no-build --output database/migrations/001_initial_catalog.sql
        if ($LASTEXITCODE -ne 0) { throw "Migration script generation failed." }
        Normalize-MigrationSql -Path (Join-Path $Root "database/migrations/001_initial_catalog.sql")
    }

    Write-Host "[6/8] Verifying Docker Compose definition"
    docker compose config --quiet
    if ($LASTEXITCODE -ne 0) { throw "Docker Compose configuration is invalid." }

    Write-Host "[7/8] Checking scope and repository hygiene"
    $ForbiddenMatches = Get-ChildItem -Path apps, services, workers/generative-worker/src -Recurse -File |
        Where-Object { $_.Extension -in ".razor", ".cs" } |
        Select-String -Pattern "download-and-execute|Process\.Start|Invoke-Expression|model inference completed|generated by ControlNet"
    if ($ForbiddenMatches) {
        $ForbiddenMatches | ForEach-Object {
            Write-Host "$($_.Path):$($_.LineNumber):$($_.Line.Trim())"
        }
        throw "An arbitrary execution path or unsupported model-runtime claim was found."
    }
    git diff --check
    if ($LASTEXITCODE -ne 0) { throw "Git whitespace validation failed." }

    Write-Host "[8/8] Gate summary"
    Write-Host "OK - Sprint 3 repository gate passed. Live PostgreSQL/browser smoke remains a separate acceptance step."
}
finally {
    Pop-Location
}
