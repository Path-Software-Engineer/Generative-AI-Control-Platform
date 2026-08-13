$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $PSScriptRoot
Push-Location $Root
try {
    docker compose up -d postgres
    if ($LASTEXITCODE -ne 0) { throw "PostgreSQL could not be started." }
    docker compose ps postgres
}
finally {
    Pop-Location
}
