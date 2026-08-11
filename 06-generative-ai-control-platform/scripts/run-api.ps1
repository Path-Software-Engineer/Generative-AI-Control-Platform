$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $PSScriptRoot
$Project = Join-Path $Root "services/control-api/src/GenerativeAI.Control.Api/GenerativeAI.Control.Api.csproj"
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:ASPNETCORE_URLS = "http://127.0.0.1:5080"
dotnet run --project $Project --no-launch-profile
if ($LASTEXITCODE -ne 0) { throw "Generative Control API stopped with an error." }
