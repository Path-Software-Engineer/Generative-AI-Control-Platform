param(
    [string]$ApiBaseUrl = "http://127.0.0.1:5080",
    [string]$WebBaseUrl = "http://127.0.0.1:5174"
)

$ErrorActionPreference = "Stop"
$Summary = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/catalog-summary" -TimeoutSec 15
$Families = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/model-families" -TimeoutSec 15
$Notes = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/model-notes" -TimeoutSec 15
$Safety = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/safety-notes" -TimeoutSec 15
$Portal = Invoke-WebRequest -Uri $WebBaseUrl -TimeoutSec 15 -UseBasicParsing

if ($Summary.familyCount -ne 3 -or $Summary.publishedNoteCount -ne 3 -or $Summary.safetyNoteCount -ne 4) {
    throw "Catalog summary differs from the controlled Sprint 1 evidence."
}
if ($Families.Count -ne 3 -or $Notes.Count -ne 3 -or $Safety.Count -ne 4) {
    throw "The real PostgreSQL-backed catalog is incomplete: families=$($Families.Count), notes=$($Notes.Count), safety=$($Safety.Count)."
}
if (@($Notes | Where-Object { $_.artifacts.Count -ne 1 -or $_.artifacts[0].sha256.Length -ne 64 }).Count -ne 0) {
    throw "A published note lacks its provenance manifest."
}
if ($Portal.StatusCode -ne 200 -or
    $Portal.Content -notmatch "Understand the mechanism" -or
    $Portal.Content -notmatch "Three families\. Three different mechanisms\." -or
    $Portal.Content -match "temporarily unavailable") {
    throw "The Blazor portal did not render the API-backed overview."
}

Write-Host "OK - Blazor -> ASP.NET Core -> PostgreSQL Sprint 1 smoke passed"
Write-Host "Evidence: 3 families | 3 notes | 4 safety notes | 3 hashed manifests"
