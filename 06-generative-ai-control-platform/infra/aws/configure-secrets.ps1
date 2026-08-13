[CmdletBinding()]
param(
    [string]$Region = "us-east-1",
    [string]$Profile = "paths",
    [string]$ParameterName = "/sf/06/generative-ai-control/database-connection"
)

$ErrorActionPreference = "Stop"
$env:AWS_PAGER = ""

function Invoke-Native {
    param(
        [Parameter(Mandatory)][string]$Command,
        [Parameter(Mandatory)][string[]]$Arguments,
        [AllowEmptyString()][string]$StandardInput
    )

    $previousPreference = $ErrorActionPreference
    $nativePreferenceExists = Test-Path Variable:\PSNativeCommandUseErrorActionPreference
    if ($nativePreferenceExists) { $previousNativePreference = $PSNativeCommandUseErrorActionPreference }
    try {
        $ErrorActionPreference = "Continue"
        if ($nativePreferenceExists) { $PSNativeCommandUseErrorActionPreference = $false }
        if ($PSBoundParameters.ContainsKey("StandardInput")) {
            $output = $StandardInput | & $Command @Arguments 2>&1
        }
        else {
            $output = & $Command @Arguments 2>&1
        }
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

function Protect-NpgsqlValue {
    param([Parameter(Mandatory)][string]$Value)
    return '"' + $Value.Replace('"', '""') + '"'
}

function Convert-NeonUriToNpgsqlConnection {
    param([Parameter(Mandatory)][string]$ConnectionUri)

    $uri = $null
    if (-not [Uri]::TryCreate($ConnectionUri, [UriKind]::Absolute, [ref]$uri)) {
        throw "The PostgreSQL URI is not valid. Copy it again from Neon's Connect dialog."
    }
    if ($uri.Scheme -notin @("postgres", "postgresql")) {
        throw "The connection URI must use the postgres:// or postgresql:// scheme."
    }

    $userInfo = $uri.UserInfo -split ":", 2
    if ($userInfo.Count -ne 2) {
        throw "The Neon URI must include both username and password."
    }
    $username = [Uri]::UnescapeDataString($userInfo[0])
    $password = [Uri]::UnescapeDataString($userInfo[1])
    $database = [Uri]::UnescapeDataString($uri.AbsolutePath.TrimStart("/"))
    $port = if ($uri.Port -gt 0) { $uri.Port } else { 5432 }
    if (-not $uri.Host -or -not $username -or -not $password -or -not $database) {
        throw "The Neon URI is missing its host, database, username or password."
    }

    $queryOptions = @{}
    foreach ($pair in ($uri.Query.TrimStart("?") -split "&")) {
        if (-not $pair) { continue }
        $parts = $pair -split "=", 2
        $key = [Uri]::UnescapeDataString($parts[0])
        $value = if ($parts.Count -eq 2) { [Uri]::UnescapeDataString($parts[1]) } else { "" }
        $queryOptions[$key] = $value
    }

    $sslMode = if ($queryOptions["sslmode"] -eq "verify-full") { "VerifyFull" } else { "Require" }
    $fields = @(
        "Host=$(Protect-NpgsqlValue -Value $uri.Host)"
        "Port=$port"
        "Database=$(Protect-NpgsqlValue -Value $database)"
        "Username=$(Protect-NpgsqlValue -Value $username)"
        "Password=$(Protect-NpgsqlValue -Value $password)"
        "SSL Mode=$sslMode"
        "Minimum Pool Size=0"
        "Maximum Pool Size=5"
        "Connection Idle Lifetime=60"
        "Connection Pruning Interval=10"
        "Timeout=15"
        "Command Timeout=30"
    )
    if ($queryOptions["channel_binding"] -eq "require") {
        $fields += "Channel Binding=Require"
    }
    return ($fields -join ";") + ";"
}

foreach ($command in @("aws")) {
    if (-not (Get-Command $command -ErrorAction SilentlyContinue)) {
        throw "$command is required to configure the AWS runtime secret."
    }
}

Invoke-Native -Command "aws" -Arguments @(
    "sts", "get-caller-identity",
    "--profile", $Profile,
    "--query", "Account",
    "--output", "text",
    "--no-cli-pager"
) | Out-Null

$secureConnection = Read-Host "Neon PostgreSQL connection (URI or Npgsql/.NET format)" -AsSecureString
$connection = [System.Net.NetworkCredential]::new("", $secureConnection).Password.Trim()
if (-not $connection) {
    throw "The database connection string cannot be empty."
}
if ($connection -match "^postgres(?:ql)?://") {
    $connection = Convert-NeonUriToNpgsqlConnection -ConnectionUri $connection
    Write-Host "Neon URI detected and converted securely to Npgsql format."
}
foreach ($requiredToken in @("Host=", "Database=", "Username=", "Password=")) {
    if ($connection.IndexOf($requiredToken, [System.StringComparison]::OrdinalIgnoreCase) -lt 0) {
        throw "The connection string is missing the required '$requiredToken' field."
    }
}
if ($connection.IndexOf("SSL Mode=", [System.StringComparison]::OrdinalIgnoreCase) -lt 0) {
    throw "The Neon connection must explicitly include SSL Mode=Require or a stricter verification mode."
}

try {
    Invoke-Native -Command "aws" -Arguments @(
        "ssm", "put-parameter",
        "--name", $ParameterName,
        "--description", "Software Engineer Project 06 Neon PostgreSQL connection",
        "--type", "SecureString",
        "--value", $connection,
        "--overwrite",
        "--region", $Region,
        "--profile", $Profile,
        "--no-cli-pager"
    ) | Out-Null
}
finally {
    $connection = $null
    $secureConnection.Dispose()
}

Write-Host "AWS SSM SecureString configured: $ParameterName"
Write-Host "The value was not written to the repository or printed to this terminal."
