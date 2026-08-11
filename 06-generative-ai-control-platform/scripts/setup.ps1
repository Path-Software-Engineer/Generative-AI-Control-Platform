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
    foreach ($Project in $Projects) {
        dotnet restore -m:1 $Project --ignore-failed-sources --disable-parallel
        if ($LASTEXITCODE -ne 0) { throw "Dependency restore failed: $Project" }
    }
    Write-Host "OK - reproducible .NET dependencies restored. Python Sprint 1 runtime has no third-party dependencies."
}
finally {
    Pop-Location
}
