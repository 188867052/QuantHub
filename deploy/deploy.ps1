param(
    [string]$Server = "117.62.207.234",
    [string]$User = "root",
    [int]$SshPort = 22,
    [int]$HttpPort = 8080
)

$ErrorActionPreference = "Stop"

$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$frontendDir = Join-Path $repoRoot "frontend"
$apiProject = Join-Path $repoRoot "backend\api\api.csproj"
$publishDir = Join-Path $repoRoot "artifacts\linux-x64"
$releaseId = [DateTime]::UtcNow.ToString("yyyyMMdd'T'HHmmss'Z'")
# 发布页的批次号：真实 git commit，后台可据此跳转 GitHub 查看本次代码变更。
$releaseRef = ""
if (Get-Command git -ErrorAction SilentlyContinue) {
    $releaseRef = (& git -C $repoRoot rev-parse HEAD 2>$null)
    if ($LASTEXITCODE -ne 0) { $releaseRef = "" }
}
if (-not $releaseRef) {
    Write-Warning "Cannot read git HEAD; the release page will fall back to a random batch id."
}
elseif (-not (& git -C $repoRoot branch -r --contains $releaseRef 2>$null)) {
    Write-Warning "HEAD $releaseRef is not pushed to any remote branch; its GitHub link will 404."
}

$archive = Join-Path $env:TEMP "qdcdata-$releaseId.tar.gz"
$remoteTarget = "${User}@${Server}"
$remoteArchive = "/tmp/qdcdata-$releaseId.tar.gz"
$sshScript = Join-Path $PSScriptRoot "install-server.sh"
$serviceFile = Join-Path $PSScriptRoot "qdcdata.service"

function Invoke-CheckedCommand {
    param([string]$Name, [string[]]$Arguments)

    & $Name @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "$Name failed with exit code $LASTEXITCODE"
    }
}

foreach ($required in @("npm", "dotnet", "ssh", "scp", "tar")) {
    if (-not (Get-Command $required -ErrorAction SilentlyContinue)) {
        throw "Required command not found: $required"
    }
}

if (-not (Test-Path $sshScript) -or -not (Test-Path $serviceFile)) {
    throw "Deployment files are missing from $PSScriptRoot"
}

try {
    Write-Host "Building React frontend..."
    Push-Location $frontendDir
    try {
        Invoke-CheckedCommand "npm" @("ci", "--no-audit", "--no-fund")
        Invoke-CheckedCommand "npm" @("run", "build")
    }
    finally {
        Pop-Location
    }

    Write-Host "Publishing self-contained Linux x64 API..."
    Invoke-CheckedCommand "dotnet" @(
        "publish", $apiProject, "-c", "Release", "-r", "linux-x64",
        "--self-contained", "true", "-o", $publishDir,
        "-p:CompressionEnabled=false"
    )

    if (-not (Test-Path (Join-Path $publishDir "quant-hub")) -or
        -not (Test-Path (Join-Path $publishDir "wwwroot\index.html"))) {
        throw "Publish output does not contain the Linux executable and frontend."
    }

    Write-Host "Creating deployment archive..."
    if (Test-Path $archive) {
        Remove-Item -LiteralPath $archive -Force
    }
    Invoke-CheckedCommand "tar" @("-czf", $archive, "-C", $publishDir, ".")

    Write-Host "Uploading release to $remoteTarget..."
    Invoke-CheckedCommand "scp" @(
        "-P", "$SshPort", "-o", "StrictHostKeyChecking=yes",
        $archive, $sshScript, $serviceFile,
        "${remoteTarget}:/tmp/"
    )

    Write-Host "Installing systemd service..."
    $remoteCommand = "bash /tmp/install-server.sh $remoteArchive $releaseId $HttpPort $releaseRef"
    Invoke-CheckedCommand "ssh" @(
        "-p", "$SshPort", "-o", "StrictHostKeyChecking=yes",
        $remoteTarget, $remoteCommand
    )

    Write-Host ""
    Write-Host "Deployment complete: http://${Server}:$HttpPort"
    Write-Host "Tencent Cloud security group must allow inbound TCP $HttpPort."
    Write-Host "SSH password, if requested, is entered interactively and is not saved by this script."
}
finally {
    if (Test-Path $archive) {
        Remove-Item -LiteralPath $archive -Force
    }
}
