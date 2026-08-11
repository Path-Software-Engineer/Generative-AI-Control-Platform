param(
    [string]$ApiBaseUrl = "http://127.0.0.1:5080",
    [string]$WebBaseUrl = "http://127.0.0.1:5174"
)

$ErrorActionPreference = "Stop"

function Wait-ForEndpoint {
    param(
        [Parameter(Mandatory = $true)]
        [string]$Uri,
        [Parameter(Mandatory = $true)]
        [string]$Label,
        [int]$Attempts = 6,
        [int]$DelaySeconds = 5
    )

    $lastError = $null
    for ($attempt = 1; $attempt -le $Attempts; $attempt++) {
        try {
            return Invoke-RestMethod -Uri $Uri -TimeoutSec 15
        }
        catch {
            $lastError = $_.Exception.Message
            if ($attempt -lt $Attempts) {
                Write-Host "$Label is not ready ($attempt/$Attempts); retrying in $DelaySeconds seconds."
                Start-Sleep -Seconds $DelaySeconds
            }
        }
    }

    throw "$Label did not become reachable at $Uri after $Attempts attempts. Last error: $lastError. Start the platform with .\scripts\run-platform.ps1 and inspect docker compose ps plus docker compose logs if startup fails."
}

$Summary = Wait-ForEndpoint -Uri "$ApiBaseUrl/api/v1/catalog-summary" -Label "Control API"
$Families = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/model-families" -TimeoutSec 15
$Notes = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/model-notes" -TimeoutSec 15
$Safety = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/safety-notes" -TimeoutSec 15
$GanSummary = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/gan-progress/summary" -TimeoutSec 15
$GanConcepts = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/gan-progress/concepts" -TimeoutSec 15
$GanRuns = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/gan-progress/runs" -TimeoutSec 15
$GanRun = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/gan-progress/runs/gan-geometric-reference-v1" -TimeoutSec 15
$BlazorRuntime = Invoke-WebRequest -Uri "$WebBaseUrl/_framework/blazor.web.js" -TimeoutSec 15 -UseBasicParsing
$Portal = Invoke-WebRequest -Uri $WebBaseUrl -TimeoutSec 15 -UseBasicParsing
$GanBoard = Invoke-WebRequest -Uri "$WebBaseUrl/gan-progress" -TimeoutSec 15 -UseBasicParsing

if ($Summary.familyCount -ne 3 -or $Summary.publishedNoteCount -ne 3 -or $Summary.safetyNoteCount -ne 4) {
    throw "Catalog summary differs from the controlled Sprint 1 evidence."
}
if ($Families.Count -ne 3 -or $Notes.Count -ne 3 -or $Safety.Count -ne 4) {
    throw "The real PostgreSQL-backed catalog is incomplete: families=$($Families.Count), notes=$($Notes.Count), safety=$($Safety.Count)."
}
if (@($Notes | Where-Object { $_.artifacts.Count -ne 1 -or $_.artifacts[0].sha256.Length -ne 64 }).Count -ne 0) {
    throw "A published note lacks its provenance manifest."
}
if ($GanSummary.registeredRunCount -ne 1 -or
    $GanSummary.conceptCardCount -ne 3 -or
    $GanSummary.lossObservationCount -ne 7 -or
    $GanSummary.snapshotCount -ne 4 -or
    $GanSummary.failureModeCount -ne 4) {
    throw "GAN progress summary differs from the controlled Sprint 2 evidence."
}
if ($GanConcepts.Count -ne 3 -or $GanRuns.Count -ne 1 -or
    $GanRun.lossObservations.Count -ne 7 -or $GanRun.snapshots.Count -ne 4 -or $GanRun.failureModes.Count -ne 4) {
    throw "The PostgreSQL-backed GAN progress record is incomplete."
}
if ($GanRun.evidenceKind -ne "ControlledReferenceFixture" -or @($GanRun.snapshots | Where-Object { -not $_.isReferenceOnly -or $_.sha256.Length -ne 64 }).Count -ne 0) {
    throw "The Sprint 2 evidence boundary or snapshot provenance is invalid."
}
if ($BlazorRuntime.StatusCode -ne 200 -or $BlazorRuntime.Content.Length -lt 1000) {
    throw "The Blazor streaming runtime is unavailable."
}
if ($Portal.StatusCode -ne 200 -or
    $Portal.Content -notmatch "Understand the mechanism" -or
    $Portal.Content -notmatch "Three families\. Three different mechanisms\." -or
    $Portal.Content -notmatch "_framework/blazor\.web\.js" -or
    $Portal.Content -match "temporarily unavailable") {
    throw "The Blazor portal did not render the API-backed overview."
}
if ($GanBoard.StatusCode -ne 200 -or
    $GanBoard.Content -notmatch "Read the trajectory" -or
    $GanBoard.Content -notmatch "Controlled reference fixture" -or
    $GanBoard.Content -notmatch "_framework/blazor\.web\.js" -or
    $GanBoard.Content -match "temporarily unavailable") {
    throw "The Blazor GAN progress board did not render the API-backed evidence."
}

Write-Host "OK - Blazor -> ASP.NET Core -> PostgreSQL Sprint 2 smoke passed"
Write-Host "Evidence: 3 families | 3 notes | 4 safety notes | 1 GAN run | 7 loss observations | 4 epoch plates | 4 failure modes | 4 hashed manifests"
