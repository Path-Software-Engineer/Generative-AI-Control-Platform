[CmdletBinding()]
param(
    [string]$Region = "us-east-1",
    [string]$Profile = "paths",
    [string]$StackName = "sf-06-generative-ai-control",
    [string]$RepositoryName = "sf-06-generative-ai-control-platform",
    [switch]$DeleteImages,
    [string]$ConfirmProjectCode = ""
)

$ErrorActionPreference = "Stop"
$env:AWS_PAGER = ""

if ($ConfirmProjectCode -ne "sf-06") {
    throw "Destruction requires -ConfirmProjectCode 'sf-06'. Nothing was changed."
}

$webBucket = aws cloudformation describe-stacks `
    --stack-name $StackName `
    --region $Region `
    --profile $Profile `
    --query "Stacks[0].Outputs[?OutputKey=='WebBucketName'].OutputValue | [0]" `
    --output text `
    --no-cli-pager
if ($LASTEXITCODE -ne 0) { throw "The Project 06 stack could not be inspected." }

if ($webBucket -and $webBucket -ne "None") {
    aws s3 rm "s3://$webBucket" --recursive --region $Region --profile $Profile --no-cli-pager
    if ($LASTEXITCODE -ne 0) { throw "The Project 06 web bucket could not be emptied." }
}

aws cloudformation delete-stack `
    --stack-name $StackName `
    --region $Region `
    --profile $Profile `
    --no-cli-pager
if ($LASTEXITCODE -ne 0) { throw "CloudFormation stack deletion could not be requested." }

aws cloudformation wait stack-delete-complete `
    --stack-name $StackName `
    --region $Region `
    --profile $Profile `
    --no-cli-pager
if ($LASTEXITCODE -ne 0) { throw "CloudFormation stack deletion did not complete successfully." }

if ($DeleteImages) {
    aws ecr delete-repository `
        --repository-name $RepositoryName `
        --force `
        --region $Region `
        --profile $Profile `
        --no-cli-pager
    if ($LASTEXITCODE -ne 0) { throw "ECR repository deletion failed." }
}

Write-Host "Deleted stack $StackName."
if (-not $DeleteImages) { Write-Host "ECR images and the external Neon database were preserved." }
Write-Host "The SSM database parameter was preserved intentionally."
