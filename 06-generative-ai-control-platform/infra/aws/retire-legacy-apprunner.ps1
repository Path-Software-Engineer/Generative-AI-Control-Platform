[CmdletBinding()]
param(
    [string]$Region = "us-east-1",
    [string]$Profile = "paths",
    [switch]$Apply
)

$ErrorActionPreference = "Stop"
$env:AWS_PAGER = ""

$legacyStackNames = @(
    "ai-04-p20-shelf-detection-console",
    "ai-04-p23-vision-language-search"
)

function Invoke-Aws {
    param([Parameter(Mandatory)][string[]]$Arguments, [switch]$AllowFailure)
    $previousPreference = $ErrorActionPreference
    $nativePreferenceExists = Test-Path Variable:\PSNativeCommandUseErrorActionPreference
    if ($nativePreferenceExists) { $previousNativePreference = $PSNativeCommandUseErrorActionPreference }
    try {
        $ErrorActionPreference = "Continue"
        if ($nativePreferenceExists) { $PSNativeCommandUseErrorActionPreference = $false }
        $output = & aws @Arguments 2>&1
        $exitCode = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $previousPreference
        if ($nativePreferenceExists) { $PSNativeCommandUseErrorActionPreference = $previousNativePreference }
    }
    if ($exitCode -ne 0) {
        if ($AllowFailure) { return $null }
        throw "aws failed: aws $($Arguments -join ' ')`n$($output -join [Environment]::NewLine)"
    }
    return ($output -join [Environment]::NewLine).Trim()
}

$auditScript = Join-Path $PSScriptRoot "audit-cloudfront.ps1"
$expectedReplacements = @(
    "ai-04-p20-shelf-detection-serverless",
    "ai-04-p23-vision-language-search-serverless",
    "ai-04-p24-edge-vision-serverless"
)

$previousSecurityProtocol = [Net.ServicePointManager]::SecurityProtocol
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
try {
foreach ($stackName in $expectedReplacements) {
    $document = Invoke-Aws -Arguments @(
        "cloudformation", "describe-stacks", "--stack-name", $stackName,
        "--region", $Region, "--profile", $Profile, "--output", "json", "--no-cli-pager"
    ) | ConvertFrom-Json
    $stack = $document.Stacks[0]
    if ($stack.StackStatus -notmatch "^(CREATE|UPDATE)_COMPLETE$") {
        throw "Serverless replacement $stackName is not complete: $($stack.StackStatus)"
    }
    $url = ($stack.Outputs | Where-Object OutputKey -eq "ApplicationUrl").OutputValue
    if ($url -notlike "https://*.cloudfront.net*") {
        throw "Serverless replacement $stackName has no CloudFront ApplicationUrl."
    }
    $ready = Invoke-RestMethod -Uri "$($url.TrimEnd('/'))/ready" -TimeoutSec 30
    if ($ready.status -notin @("ready", "ok", "healthy")) {
        throw "Serverless replacement $stackName did not pass readiness."
    }
}

if (-not $Apply) {
    Write-Host "OK - all three AI replacements are healthy CloudFront stacks."
    Write-Host "Add -Apply to delete only the two legacy App Runner CloudFormation stacks."
    return
}

foreach ($stackName in $legacyStackNames) {
    $status = Invoke-Aws -AllowFailure -Arguments @(
        "cloudformation", "describe-stacks", "--stack-name", $stackName,
        "--region", $Region, "--profile", $Profile,
        "--query", "Stacks[0].StackStatus", "--output", "text", "--no-cli-pager"
    )
    if (-not $status) {
        Write-Host "Legacy stack already absent: $stackName"
        continue
    }
    Invoke-Aws -Arguments @(
        "cloudformation", "delete-stack", "--stack-name", $stackName,
        "--region", $Region, "--profile", $Profile, "--no-cli-pager"
    ) | Out-Null
    Invoke-Aws -Arguments @(
        "cloudformation", "wait", "stack-delete-complete", "--stack-name", $stackName,
        "--region", $Region, "--profile", $Profile, "--no-cli-pager"
    ) | Out-Null
    Write-Host "Deleted legacy stack: $stackName"
}

& $auditScript -Region $Region -Profile $Profile
}
finally {
    [Net.ServicePointManager]::SecurityProtocol = $previousSecurityProtocol
}
