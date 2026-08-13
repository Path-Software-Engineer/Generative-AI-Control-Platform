[CmdletBinding()]
param(
    [string]$Region = "us-east-1",
    [string]$Profile = "paths",
    [string]$StackName = "sf-06-generative-ai-control",
    [string]$RepositoryName = "sf-06-generative-ai-control-platform",
    [string]$DatabaseConnectionParameterName = "/sf/06/generative-ai-control/database-connection",
    [string]$BudgetName = "Software Engineer AWS Portfolio Guardrail",
    [string]$ImageTag = "",
    [switch]$PreflightOnly,
    [switch]$SmokeOnly,
    [switch]$ReusePublishedImage,
    [switch]$RecoverFailedStack,
    [ValidateRange(1, 60)][int]$HealthAttempts = 30
)

$ErrorActionPreference = "Stop"
$env:AWS_PAGER = ""
$pathSources = @(
    (Join-Path $env:SystemRoot "System32"), $env:SystemRoot,
    (Join-Path $env:SystemRoot "System32\Wbem"), "C:\Program Files\Git\cmd",
    $env:Path, [Environment]::GetEnvironmentVariable("Path", "User"),
    [Environment]::GetEnvironmentVariable("Path", "Machine")
)
$seen = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
$entries = [System.Collections.Generic.List[string]]::new()
foreach ($source in $pathSources) {
    foreach ($entry in ([string]$source -split ";")) {
        $normalized = $entry.Trim()
        if ($normalized -and $seen.Add($normalized)) { $entries.Add($normalized) }
    }
}
$env:Path = $entries -join ";"
if ($env:Path.Length -gt 30000) { throw "The normalized PATH exceeds the safe Windows process limit." }

$ProjectRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
$Template = Join-Path $PSScriptRoot "template.yaml"
$Dockerfile = Join-Path $PSScriptRoot "api-lambda.Dockerfile"
$WebDockerfile = Join-Path $PSScriptRoot "web-build.Dockerfile"
$WebProject = Join-Path $ProjectRoot "apps\web\GenerativeAI.Control.Web\GenerativeAI.Control.Web.csproj"
$PayloadHashHandler = Join-Path $ProjectRoot "apps\web\GenerativeAI.Control.Web\Services\CloudFrontPayloadHashHandler.cs"
$WebPublish = Join-Path $ProjectRoot ".tmp\aws-web-publish"
$WebBuild = Join-Path $WebPublish "wwwroot"
$AuditScript = Join-Path $PSScriptRoot "audit-cloudfront.ps1"
$env:BUILDX_CONFIG = Join-Path $ProjectRoot ".tmp\docker-buildx"
New-Item -ItemType Directory -Force -Path $env:BUILDX_CONFIG | Out-Null

function Invoke-Native {
    param(
        [Parameter(Mandatory)][string]$Command,
        [Parameter(Mandatory)][string[]]$Arguments,
        [AllowEmptyString()][string]$StandardInput,
        [switch]$StreamOutput
    )
    $previousPreference = $ErrorActionPreference
    $nativePreferenceExists = Test-Path Variable:\PSNativeCommandUseErrorActionPreference
    if ($nativePreferenceExists) { $previousNativePreference = $PSNativeCommandUseErrorActionPreference }
    try {
        $ErrorActionPreference = "Continue"
        if ($nativePreferenceExists) { $PSNativeCommandUseErrorActionPreference = $false }
        $hasInput = $PSBoundParameters.ContainsKey("StandardInput")
        if ($StreamOutput) {
            $lines = [System.Collections.Generic.List[string]]::new()
            if ($hasInput) {
                $StandardInput | & $Command @Arguments 2>&1 | ForEach-Object {
                    $line = $_.ToString(); $lines.Add($line); Write-Host $line
                }
            }
            else {
                & $Command @Arguments 2>&1 | ForEach-Object {
                    $line = $_.ToString(); $lines.Add($line); Write-Host $line
                }
            }
            $output = $lines
        }
        elseif ($hasInput) { $output = $StandardInput | & $Command @Arguments 2>&1 }
        else { $output = & $Command @Arguments 2>&1 }
        $exitCode = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $previousPreference
        if ($nativePreferenceExists) { $PSNativeCommandUseErrorActionPreference = $previousNativePreference }
    }
    if ($exitCode -ne 0) {
        throw "$Command failed: $Command $($Arguments -join ' ')`n$($output -join [Environment]::NewLine)"
    }
    return ($output -join [Environment]::NewLine).Trim()
}

function Test-AwsCall {
    param([Parameter(Mandatory)][string[]]$Arguments)
    try { Invoke-Native -Command "aws" -Arguments $Arguments | Out-Null; return $true }
    catch { return $false }
}

function Get-StackOutput {
    param([Parameter(Mandatory)][string]$Key)
    Invoke-Native -Command "aws" -Arguments @(
        "cloudformation", "describe-stacks", "--stack-name", $StackName,
        "--region", $Region, "--profile", $Profile,
        "--query", "Stacks[0].Outputs[?OutputKey=='$Key'].OutputValue | [0]",
        "--output", "text", "--no-cli-pager"
    )
}

function Write-FailedStackEvents {
    try {
        $eventsJson = Invoke-Native -Command "aws" -Arguments @(
            "cloudformation", "describe-stack-events", "--stack-name", $StackName,
            "--region", $Region, "--profile", $Profile,
            "--query", "StackEvents[?contains(ResourceStatus, 'FAILED')].{Timestamp:Timestamp,LogicalResourceId:LogicalResourceId,ResourceType:ResourceType,ResourceStatus:ResourceStatus,Reason:ResourceStatusReason}",
            "--output", "json", "--no-cli-pager"
        )
        $events = @($eventsJson | ConvertFrom-Json)
        if ($events.Count -eq 0) {
            Write-Host "CloudFormation reported no failed resource event. Inspect the latest failed change set."
            return
        }
        Write-Host "CloudFormation failed resources:"
        foreach ($event in $events) {
            Write-Host ("FAILED RESOURCE={0} TYPE={1} STATUS={2}" -f `
                $event.LogicalResourceId, $event.ResourceType, $event.ResourceStatus)
            Write-Host ("REASON={0}" -f $event.Reason)
        }
    }
    catch { Write-Host "Failed stack events could not be retrieved: $($_.Exception.Message)" }
}

function Write-RecentLambdaLogs {
    $logGroup = "/aws/lambda/sf-06-generative-ai-control-api"
    try {
        $startTime = [DateTimeOffset]::UtcNow.AddMinutes(-20).ToUnixTimeMilliseconds()
        $logsJson = Invoke-Native -Command "aws" -Arguments @(
            "logs", "filter-log-events", "--log-group-name", $logGroup,
            "--start-time", $startTime.ToString(), "--limit", "100",
            "--region", $Region, "--profile", $Profile,
            "--query", "events[].message", "--output", "json", "--no-cli-pager"
        )
        $messages = @($logsJson | ConvertFrom-Json)
        if ($messages.Count -eq 0) {
            Write-Host "No Lambda log events were found in the last 20 minutes."
            return
        }
        Write-Host "Recent Lambda startup logs:"
        foreach ($message in $messages) { Write-Host $message }
    }
    catch { Write-Host "Lambda logs could not be retrieved: $($_.Exception.Message)" }
}

function Wait-JsonHealth {
    param([Parameter(Mandatory)][string]$Uri, [Parameter(Mandatory)][string]$Label)
    $lastError = ""
    for ($attempt = 1; $attempt -le $HealthAttempts; $attempt++) {
        try {
            $response = Invoke-RestMethod -Uri $Uri -Method Get -TimeoutSec 30
            if ($response.status -in @("live", "ready", "ok")) { return }
            $lastError = "unexpected status '$($response.status)'"
        }
        catch { $lastError = $_.Exception.Message }
        if ($attempt -lt $HealthAttempts) {
            Write-Host "$Label is not ready ($attempt/$HealthAttempts); retrying in 10 seconds."
            Start-Sleep -Seconds 10
        }
    }
    throw "$Label did not become ready. Last error: $lastError"
}

function Invoke-RemoteSmoke {
    $oldSecurityProtocol = [Net.ServicePointManager]::SecurityProtocol
    [Net.ServicePointManager]::SecurityProtocol = $oldSecurityProtocol -bor [Net.SecurityProtocolType]::Tls12
    try {
    $applicationUrl = (Get-StackOutput -Key "ApplicationUrl").TrimEnd("/")
    Wait-JsonHealth -Uri "$applicationUrl/health.json" -Label "CloudFront web bundle"
    Wait-JsonHealth -Uri "$applicationUrl/health/ready" -Label "Lambda API with Neon"
    $catalog = Invoke-RestMethod -Uri "$applicationUrl/api/v1/catalog-summary" -TimeoutSec 30
    if ($null -eq $catalog) { throw "The catalog summary returned no data." }
    $conditioned = Invoke-RestMethod -Uri "$applicationUrl/api/v1/conditioned-generation/summary" -TimeoutSec 30
    if ($null -eq $conditioned) { throw "The conditioned-generation summary returned no data." }
    $catalogResource = Invoke-RestMethod -Uri "$applicationUrl/api/v1/conditioned-generation/catalog" -TimeoutSec 30
    $requestBody = @{
        adapterSlug = $catalogResource.adapters[0].slug
        conditionAssetSlug = $catalogResource.conditionAssets[0].slug
        prompt = "Remote serverless contract verification"
        negativePrompt = "unsupported inference claim"
        seed = $catalogResource.defaults.seed
        steps = $catalogResource.defaults.steps
        guidanceScale = $catalogResource.defaults.guidanceScale
    } | ConvertTo-Json -Compress
    $payloadBytes = [Text.Encoding]::UTF8.GetBytes($requestBody)
    $sha256 = [Security.Cryptography.SHA256]::Create()
    try { $payloadHash = ([BitConverter]::ToString($sha256.ComputeHash($payloadBytes)) -replace "-", "").ToLowerInvariant() }
    finally { $sha256.Dispose() }
    $headers = @{
        "Idempotency-Key" = "cloudfront-smoke-$([DateTimeOffset]::UtcNow.ToUnixTimeMilliseconds())"
        "X-Correlation-ID" = "cloudfront-smoke"
        "x-amz-content-sha256" = $payloadHash
    }
    $created = Invoke-RestMethod `
        -Uri "$applicationUrl/api/v1/conditioned-generation/jobs" `
        -Method Post `
        -Headers $headers `
        -ContentType "application/json" `
        -Body $requestBody `
        -TimeoutSec 60
    if (-not $created.id) { throw "The signed CloudFront POST did not return a generation job." }
    $page = Invoke-WebRequest -Uri "$applicationUrl/conditioned-generation" -UseBasicParsing -TimeoutSec 30
    if ($page.StatusCode -ne 200 -or $page.Content -notlike "*blazor.webassembly.js*") {
        throw "The CloudFront SPA route did not return the Blazor WebAssembly shell."
    }
    Invoke-WebRequest -Uri "$applicationUrl/openapi/v1.json" -UseBasicParsing -TimeoutSec 30 | Out-Null
    $swagger = Invoke-WebRequest `
        -Uri "$applicationUrl/swagger/index.html" `
        -UseBasicParsing `
        -TimeoutSec 30
    if ($swagger.StatusCode -ne 200 -or $swagger.Content -notlike "*swagger-ui*") {
        throw "The CloudFront Swagger route did not return the interactive API explorer."
    }
    $functionUrl = (Get-StackOutput -Key "ApiFunctionUrl").TrimEnd("/")
    $bypassStatus = $null
    try {
        Invoke-WebRequest -Uri "$functionUrl/health/live" -UseBasicParsing -TimeoutSec 30 | Out-Null
        $bypassStatus = 200
    }
    catch {
        if ($_.Exception.Response) { $bypassStatus = [int]$_.Exception.Response.StatusCode }
        else { throw "The protected Lambda URL could not be verified: $($_.Exception.Message)" }
    }
    if ($bypassStatus -notin @(401, 403)) {
        throw "The direct Lambda Function URL did not reject unsigned access. Status: $bypassStatus"
    }
    Write-Host "OK - scale-to-zero CloudFront and Lambda smoke checks passed: $applicationUrl"
    Write-Host "Swagger UI: $applicationUrl/swagger/index.html"
    Write-Host "OpenAPI: $applicationUrl/openapi/v1.json"
    }
    finally { [Net.ServicePointManager]::SecurityProtocol = $oldSecurityProtocol }
}

function Assert-Preflight {
    foreach ($command in @("aws", "git")) {
        if (-not (Get-Command $command -ErrorAction SilentlyContinue)) {
            throw "$command is required for deployment."
        }
    }
    foreach ($path in @($Template, $Dockerfile, $WebDockerfile, $WebProject, $PayloadHashHandler, $AuditScript)) {
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Missing deployment file: $path" }
    }
    if (-not $SmokeOnly) {
        if (-not (Get-Command docker -ErrorAction SilentlyContinue)) { throw "Docker is required for deployment." }
        Invoke-Native -Command "docker" -Arguments @("version", "--format", "{{.Server.Version}}") | Out-Null
    }
    $accountId = Invoke-Native -Command "aws" -Arguments @(
        "sts", "get-caller-identity", "--profile", $Profile,
        "--query", "Account", "--output", "text", "--no-cli-pager"
    )
    Invoke-Native -Command "aws" -Arguments @(
        "cloudformation", "validate-template", "--template-body", "file://$Template",
        "--region", $Region, "--profile", $Profile, "--no-cli-pager"
    ) | Out-Null
    Invoke-Native -Command "aws" -Arguments @(
        "ssm", "get-parameter", "--name", $DatabaseConnectionParameterName,
        "--region", $Region, "--profile", $Profile,
        "--query", "Parameter.Name", "--output", "text", "--no-cli-pager"
    ) | Out-Null
    if (-not (Test-AwsCall -Arguments @(
        "budgets", "describe-budget", "--account-id", $accountId,
        "--budget-name", $BudgetName, "--profile", $Profile, "--no-cli-pager"
    ))) { throw "Required AWS budget '$BudgetName' was not found." }

    $templateText = Get-Content -LiteralPath $Template -Raw
    foreach ($required in @(
        "Type: AWS::CloudFront::Distribution",
        "Type: AWS::S3::Bucket",
        "Type: AWS::Lambda::Function",
        "OriginAccessControlOriginType: lambda",
        "AuthType: AWS_IAM"
    )) {
        if (-not $templateText.Contains($required)) {
            throw "Serverless repository contract is missing: $required"
        }
    }
    foreach ($forbidden in @("AWS::AppRunner::", "AWS::RDS::", "AWS::EC2::NatGateway")) {
        if ($templateText.Contains($forbidden)) {
            throw "Forbidden always-on or managed-cost resource found in the template: $forbidden"
        }
    }
    $webProjectText = Get-Content -LiteralPath $WebProject -Raw
    if (-not $webProjectText.Contains("Microsoft.NET.Sdk.BlazorWebAssembly")) {
        throw "The frontend must remain a static Blazor WebAssembly application."
    }
    $payloadHashText = Get-Content -LiteralPath $PayloadHashHandler -Raw
    if (-not $payloadHashText.Contains("x-amz-content-sha256")) {
        throw "The CloudFront Lambda request payload hash handler is missing."
    }
    Write-Host "OK - AWS serverless preflight passed for account $accountId."
    Write-Host "Topology: CloudFront | private S3 | Lambda on demand | external Neon PostgreSQL"
    return $accountId
}

Push-Location $ProjectRoot
try {
    Write-Host "[1/8] Verifying identity, budget, secret, template and local tools"
    $accountId = Assert-Preflight
    if ($PreflightOnly) { return }
    if ($SmokeOnly) {
        try { Invoke-RemoteSmoke }
        catch { $failure = $_; Write-RecentLambdaLogs; throw $failure }
        & $AuditScript -Profile $Profile -Region $Region
        return
    }

    if (-not $ImageTag) {
        $shortSha = (Invoke-Native -Command "git" -Arguments @("rev-parse", "--short=12", "HEAD")).Trim()
        $ImageTag = "p6-$shortSha-$(Get-Date -Format 'yyyyMMddHHmmss')"
    }
    if ($ImageTag -notmatch "^[A-Za-z0-9_][A-Za-z0-9_.-]{0,127}$") { throw "Invalid Docker tag." }

    $stackStatus = Invoke-Native -Command "aws" -Arguments @(
        "cloudformation", "list-stacks", "--stack-status-filter", "CREATE_COMPLETE", "UPDATE_COMPLETE", "ROLLBACK_COMPLETE", "UPDATE_ROLLBACK_COMPLETE",
        "--region", $Region, "--profile", $Profile,
        "--query", "StackSummaries[?StackName=='$StackName'].StackStatus | [0]",
        "--output", "text", "--no-cli-pager"
    )
    if ($stackStatus -eq "ROLLBACK_COMPLETE") {
        if (-not $RecoverFailedStack) { throw "Stack $StackName is ROLLBACK_COMPLETE. Rerun with -RecoverFailedStack." }
        Invoke-Native -Command "aws" -Arguments @(
            "cloudformation", "delete-stack", "--stack-name", $StackName,
            "--region", $Region, "--profile", $Profile, "--no-cli-pager"
        ) | Out-Null
        Invoke-Native -Command "aws" -Arguments @(
            "cloudformation", "wait", "stack-delete-complete", "--stack-name", $StackName,
            "--region", $Region, "--profile", $Profile, "--no-cli-pager"
        ) | Out-Null
    }

    Write-Host "[2/8] Ensuring the private ECR repository and two-image retention"
    $repositoryUri = ""
    if (Test-AwsCall -Arguments @(
        "ecr", "describe-repositories", "--repository-names", $RepositoryName,
        "--region", $Region, "--profile", $Profile, "--no-cli-pager"
    )) {
        $repositoryUri = Invoke-Native -Command "aws" -Arguments @(
            "ecr", "describe-repositories", "--repository-names", $RepositoryName,
            "--region", $Region, "--profile", $Profile,
            "--query", "repositories[0].repositoryUri", "--output", "text", "--no-cli-pager"
        )
    }
    if (-not $repositoryUri -or $repositoryUri -eq "None") {
        $repositoryUri = Invoke-Native -Command "aws" -Arguments @(
            "ecr", "create-repository", "--repository-name", $RepositoryName,
            "--image-tag-mutability", "IMMUTABLE", "--image-scanning-configuration", "scanOnPush=true",
            "--region", $Region, "--profile", $Profile,
            "--query", "repository.repositoryUri", "--output", "text", "--no-cli-pager"
        )
    }
    $policyPath = Join-Path $ProjectRoot ".tmp\aws-ecr-lifecycle.json"
    New-Item -ItemType Directory -Force -Path (Split-Path -Parent $policyPath) | Out-Null
    [IO.File]::WriteAllText($policyPath, '{"rules":[{"rulePriority":1,"description":"Keep two release images","selection":{"tagStatus":"any","countType":"imageCountMoreThan","countNumber":2},"action":{"type":"expire"}}]}', [Text.UTF8Encoding]::new($false))
    Invoke-Native -Command "aws" -Arguments @(
        "ecr", "put-lifecycle-policy", "--repository-name", $RepositoryName,
        "--lifecycle-policy-text", "file://$policyPath", "--region", $Region,
        "--profile", $Profile, "--no-cli-pager"
    ) | Out-Null

    $imageUri = "$repositoryUri`:$ImageTag"
    if ($ReusePublishedImage) {
        Write-Host "[3/8] Verifying the existing immutable Lambda image"
        Invoke-Native -Command "aws" -Arguments @(
            "ecr", "describe-images", "--repository-name", $RepositoryName,
            "--image-ids", "imageTag=$ImageTag", "--region", $Region,
            "--profile", $Profile, "--no-cli-pager"
        ) | Out-Null
    }
    else {
        Write-Host "[3/8] Building and publishing the immutable Lambda API image"
        $registry = $repositoryUri.Split('/')[0]
        $password = Invoke-Native -Command "aws" -Arguments @(
            "ecr", "get-login-password", "--region", $Region, "--profile", $Profile
        )
        Invoke-Native -Command "docker" -Arguments @(
            "login", "--username", "AWS", "--password-stdin", $registry
        ) -StandardInput $password | Out-Null
        Invoke-Native -Command "docker" -Arguments @(
            "buildx", "build", "--platform", "linux/amd64", "--provenance=false",
            "--progress", "plain", "--file", $Dockerfile, "--tag", $imageUri,
            "--load", $ProjectRoot
        ) -StreamOutput | Out-Null
        Invoke-Native -Command "docker" -Arguments @("push", $imageUri) -StreamOutput | Out-Null
    }

    $unreserved = [int](Invoke-Native -Command "aws" -Arguments @(
        "lambda", "get-account-settings", "--region", $Region, "--profile", $Profile,
        "--query", "AccountLimit.UnreservedConcurrentExecutions", "--output", "text", "--no-cli-pager"
    ))
    $useReserved = if ($unreserved -gt 100) { "true" } else { "false" }

    Write-Host "[4/8] Deploying CloudFront, private S3 and Lambda"
    try {
        Invoke-Native -Command "aws" -Arguments @(
            "cloudformation", "deploy", "--template-file", $Template,
            "--stack-name", $StackName, "--region", $Region, "--profile", $Profile,
            "--capabilities", "CAPABILITY_NAMED_IAM", "--no-fail-on-empty-changeset",
            "--parameter-overrides", "ApiImageUri=$imageUri", "DatabaseConnectionParameterName=$DatabaseConnectionParameterName", "UseReservedConcurrency=$useReserved",
            "--no-cli-pager"
        ) -StreamOutput | Out-Null
    }
    catch { $failure = $_; Write-FailedStackEvents; throw $failure }

    Write-Host "[5/8] Building the Blazor WebAssembly release inside Docker"
    Remove-Item -LiteralPath $WebPublish -Recurse -Force -ErrorAction SilentlyContinue
    New-Item -ItemType Directory -Force -Path $WebBuild | Out-Null
    Invoke-Native -Command "docker" -Arguments @(
        "buildx", "build", "--platform", "linux/amd64", "--provenance=false",
        "--progress", "plain", "--file", $WebDockerfile, "--target", "export",
        "--output", "type=local,dest=$WebBuild", $ProjectRoot
    ) -StreamOutput | Out-Null
    if (-not (Test-Path (Join-Path $WebBuild "index.html"))) { throw "Blazor WebAssembly build is missing index.html." }

    Write-Host "[6/8] Publishing the private web origin"
    $bucket = Get-StackOutput -Key "WebBucketName"
    Invoke-Native -Command "aws" -Arguments @(
        "s3", "sync", $WebBuild, "s3://$bucket", "--delete",
        "--region", $Region, "--profile", $Profile, "--no-cli-pager"
    ) -StreamOutput | Out-Null

    Write-Host "[7/8] Invalidating CloudFront"
    $distributionId = Get-StackOutput -Key "DistributionId"
    Invoke-Native -Command "aws" -Arguments @(
        "cloudfront", "create-invalidation", "--distribution-id", $distributionId,
        "--paths", "/*", "--profile", $Profile, "--no-cli-pager"
    ) | Out-Null

    Write-Host "[8/8] Running the Project 06 remote serverless smoke checks"
    try { Invoke-RemoteSmoke }
    catch { $failure = $_; Write-RecentLambdaLogs; throw $failure }
    Write-Host "Image: $imageUri"
    Write-Host "Next: retire legacy App Runner and then run audit-cloudfront.ps1 for the complete portfolio inventory."
}
finally { Pop-Location }
