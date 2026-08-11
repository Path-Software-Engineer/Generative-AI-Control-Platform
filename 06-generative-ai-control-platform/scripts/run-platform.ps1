$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $PSScriptRoot
Push-Location $Root
try {
    docker compose up --build -d --wait --wait-timeout 240
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Docker Compose startup failed. Current service state:"
        docker compose ps -a
        Write-Host "Control API startup logs:"
        docker compose logs --tail 200 control-api
        throw "The generative AI control platform could not be started. Review the service state and API logs printed above."
    }
    docker compose ps
    if ($LASTEXITCODE -ne 0) { throw "Docker Compose could not report the platform state." }
    Write-Host "Portal: http://127.0.0.1:5174"
    Write-Host "API:    http://127.0.0.1:5080"
    Write-Host "OpenAPI http://127.0.0.1:5080/openapi/v1.json"
}
finally {
    Pop-Location
}
