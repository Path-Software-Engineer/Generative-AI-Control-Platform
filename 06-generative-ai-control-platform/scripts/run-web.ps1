$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $PSScriptRoot
$Project = Join-Path $Root "apps/web/GenerativeAI.Control.Web/GenerativeAI.Control.Web.csproj"
$env:ASPNETCORE_URLS = "http://127.0.0.1:5174"
$env:ApiBaseUrl = "http://127.0.0.1:5080"
dotnet run --project $Project --no-launch-profile
if ($LASTEXITCODE -ne 0) { throw "Generative Control portal stopped with an error." }
