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
$ConditionedSummary = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/conditioned-generation/summary" -TimeoutSec 15
$ConditionedCatalog = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/conditioned-generation/catalog" -TimeoutSec 15
$ConditionedJobs = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/conditioned-generation/jobs" -TimeoutSec 15
$ReplayBody = @{
    adapterSlug = "controlled-evidence-replay-v1"
    conditionAssetSlug = "edge-arch"
    prompt = "A controlled architectural reference used by the live Sprint 3 smoke"
    negativePrompt = "unsupported detail"
    seed = 2407
    steps = 28
    guidanceScale = 6.5
} | ConvertTo-Json
$ReplayHeaders = @{
    "Idempotency-Key" = "sprint-03-live-smoke-v1"
    "X-Correlation-ID" = "sprint-03-smoke"
}
$Replay = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/conditioned-generation/jobs" -Method Post -Headers $ReplayHeaders -ContentType "application/json" -Body $ReplayBody -TimeoutSec 15
$ComparisonBody = @{
    leftJobId = $ConditionedJobs[0].id
    rightJobId = $ConditionedJobs[1].id
} | ConvertTo-Json
$Comparison = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/conditioned-generation/comparisons" -Method Post -ContentType "application/json" -Body $ComparisonBody -TimeoutSec 15
$BlazorRuntime = Invoke-WebRequest -Uri "$WebBaseUrl/_framework/blazor.web.js" -TimeoutSec 15 -UseBasicParsing
$Portal = Invoke-WebRequest -Uri $WebBaseUrl -TimeoutSec 15 -UseBasicParsing
$GanBoard = Invoke-WebRequest -Uri "$WebBaseUrl/gan-progress" -TimeoutSec 15 -UseBasicParsing
$ConditionedPanel = Invoke-WebRequest -Uri "$WebBaseUrl/conditioned-generation" -TimeoutSec 15 -UseBasicParsing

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
if ($ConditionedSummary.enabledAdapterCount -ne 1 -or
    $ConditionedSummary.conditionAssetCount -ne 3 -or
    $ConditionedSummary.registeredJobCount -lt 3 -or
    $ConditionedSummary.executionMode -ne "ControlledEvidenceReplay") {
    throw "Conditioned generation summary differs from the controlled Sprint 3 registry."
}
if ($ConditionedCatalog.adapters.Count -ne 1 -or $ConditionedCatalog.conditionAssets.Count -ne 3 -or
    $ConditionedCatalog.evidenceBoundary -notmatch "does not execute a diffusion model") {
    throw "The conditioned generation catalog or evidence boundary is incomplete."
}
if ($Replay.status -ne "Succeeded" -or $Replay.outputs.Count -ne 1 -or
    -not $Replay.outputs[0].isReferenceOnly -or $Replay.outputs[0].sha256.Length -ne 64 -or
    $Replay.safetyEvaluations[0].outcome -ne "ReviewRequired") {
    throw "The governed replay did not preserve its output provenance and safety limitation."
}
if (-not $Comparison.comparable -or $Comparison.leftJobId -eq $Comparison.rightJobId -or
    $Comparison.interpretationBoundary -notmatch "do not establish causality") {
    throw "The controlled comparison contract is incomplete."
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
if ($ConditionedPanel.StatusCode -ne 200 -or
    $ConditionedPanel.Content -notmatch "Direct the controls" -or
    $ConditionedPanel.Content -notmatch "No inference" -or
    $ConditionedPanel.Content -notmatch "controlled-evidence-replay-v1" -or
    $ConditionedPanel.Content -notmatch "_framework/blazor\.web\.js" -or
    $ConditionedPanel.Content -match "temporarily unavailable") {
    throw "The Blazor conditioned-generation panel did not render the API-backed registry."
}

Write-Host "OK - Blazor -> ASP.NET Core -> PostgreSQL Sprint 3 smoke passed"
Write-Host "Evidence: 3 families | 1 GAN run | 1 adapter | 3 condition assets | $($ConditionedSummary.registeredJobCount) persisted replay jobs | 5 hashed manifests"
