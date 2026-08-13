$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $PSScriptRoot
$Projects = @(
    "services/control-api/src/GenerativeAI.Control.Api/GenerativeAI.Control.Api.csproj",
    "apps/web/GenerativeAI.Control.Web/GenerativeAI.Control.Web.csproj",
    "tests/dotnet/GenerativeAI.Control.Domain.Tests/GenerativeAI.Control.Domain.Tests.csproj",
    "tests/dotnet/GenerativeAI.Control.Api.Tests/GenerativeAI.Control.Api.Tests.csproj",
    "tests/dotnet/GenerativeAI.Control.Web.Tests/GenerativeAI.Control.Web.Tests.csproj"
)

Push-Location $Root
try {
    python -m pip install --disable-pip-version-check -r workers/generative-worker/requirements-dev.lock
    if ($LASTEXITCODE -ne 0) { throw "Pinned Python validation dependencies could not be installed." }
    foreach ($Project in $Projects) {
        dotnet restore -m:1 $Project --ignore-failed-sources --disable-parallel
        if ($LASTEXITCODE -ne 0) { throw "Dependency restore failed: $Project" }
    }
    dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw "Pinned .NET tools could not be restored." }
    Write-Host "OK - reproducible .NET dependencies and pinned Python validation tools are ready. The inactive worker has no third-party runtime dependencies."
}
finally {
    Pop-Location
}
