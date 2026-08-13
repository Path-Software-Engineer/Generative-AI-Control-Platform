[CmdletBinding()]
param(
    [string]$Region = "us-east-1",
    [string]$Profile = "paths"
)

$ErrorActionPreference = "Stop"
$env:AWS_PAGER = ""

function Invoke-AwsJson {
    param([Parameter(Mandatory)][string[]]$Arguments, [switch]$AllowMissingStack)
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
        $errorText = $output -join [Environment]::NewLine
        if ($AllowMissingStack -and $errorText -match "(?i)stack.*does not exist") {
            return $null
        }
        throw "aws failed: aws $($Arguments -join ' ')`n$errorText"
    }
    return (($output -join [Environment]::NewLine) | ConvertFrom-Json)
}

$expectedStacks = @(
    "sf-04-vision-multimodal",
    "sf-05-rag-agent-workflow",
    "sf-06-generative-ai-control",
    "ai-04-p20-shelf-detection-serverless",
    "ai-04-p23-vision-language-search-serverless",
    "ai-04-p24-edge-vision-serverless"
)

$rows = foreach ($stackName in $expectedStacks) {
    $stackDocument = Invoke-AwsJson -AllowMissingStack -Arguments @(
        "cloudformation", "describe-stacks", "--stack-name", $stackName,
        "--region", $Region, "--profile", $Profile, "--output", "json", "--no-cli-pager"
    )
    if ($null -eq $stackDocument) {
        [pscustomobject]@{ Stack = $stackName; Status = "ABSENT"; Url = "-" }
        continue
    }
    $stack = $stackDocument.Stacks[0]
    $url = ($stack.Outputs | Where-Object OutputKey -eq "ApplicationUrl").OutputValue
    $status = if ($url -like "https://*.cloudfront.net*") { "CLOUDFRONT" } else { "NON_CLOUDFRONT" }
    [pscustomobject]@{ Stack = $stackName; Status = $status; Url = $url }
}

$rows | Format-Table -AutoSize
$activeAppRunner = @((Invoke-AwsJson -Arguments @(
    "apprunner", "list-services", "--region", $Region, "--profile", $Profile,
    "--query", "ServiceSummaryList", "--output", "json", "--no-cli-pager"
)))

if ($rows | Where-Object Status -eq "NON_CLOUDFRONT") {
    throw "At least one expected portfolio stack does not expose a CloudFront ApplicationUrl."
}
$missingStacks = @($rows | Where-Object Status -eq "ABSENT")
if ($missingStacks.Count -gt 0) {
    $names = ($missingStacks | ForEach-Object Stack) -join ", "
    throw "Expected CloudFront portfolio stacks are absent: $names"
}
if ($activeAppRunner.Count -gt 0) {
    $names = ($activeAppRunner | ForEach-Object { "$($_.ServiceName) [$($_.Status)]" }) -join ", "
    throw "Legacy App Runner resources still exist: $names"
}

Write-Host "OK - every present audited portfolio stack uses CloudFront and no App Runner service remains."
