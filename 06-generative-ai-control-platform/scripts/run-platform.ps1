$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $PSScriptRoot
Push-Location $Root
try {
    docker compose up --build -d
    if ($LASTEXITCODE -ne 0) { throw "The Sprint 1 platform could not be started." }
    docker compose ps
    Write-Host "Portal: http://127.0.0.1:5174"
    Write-Host "API:    http://127.0.0.1:5080"
    Write-Host "OpenAPI http://127.0.0.1:5080/openapi/v1.json"
}
finally {
    Pop-Location
}
