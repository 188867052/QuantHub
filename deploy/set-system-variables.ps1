<#
.SYNOPSIS
    Configure system variables (SystemVariables table) used by external APIs such as Tushare.

.DESCRIPTION
    Writes rows into the SystemVariables table of the target server's SQLite database over SSH.
    Changes take effect immediately because every sync run re-reads the configuration;
    no service restart is required.
    Sensitive values (Token) are passed to the remote Python helper through standard input,
    so they never appear in command-line arguments or shell history.

.PARAMETER BaseUrl
    Tushare endpoint, e.g. http://165.99.43.204:24629

.PARAMETER Token
    Tushare access token (stored as a secret and masked in the admin UI)

.PARAMETER ShowOnly
    List current variables without changing anything

.EXAMPLE
    .\set-system-variables.ps1 -BaseUrl http://165.99.43.204:24629

.EXAMPLE
    .\set-system-variables.ps1 -Token 'your-token'

.EXAMPLE
    .\set-system-variables.ps1 -BaseUrl http://165.99.43.204:24629 -Token 'your-token' -TimeoutSeconds 90

.EXAMPLE
    .\set-system-variables.ps1 -ShowOnly
#>
param(
    [string]$Server = "122.51.32.81",
    [string]$User = "root",
    [int]$SshPort = 22,
    [string]$Database = "/var/lib/qdcdata/qdcdata.db",
    [string]$BaseUrl,
    [string]$Token,
    [int]$TimeoutSeconds = 0,
    [int]$PageLimit = 0,
    [switch]$ShowOnly
)

$ErrorActionPreference = "Stop"

$entries = @()
if (-not [string]::IsNullOrWhiteSpace($BaseUrl)) {
    $entries += @{
        name   = "Tushare.BaseUrl"
        value  = $BaseUrl.Trim()
        type   = "string"
        desc   = "Tushare endpoint"
        secret = $false
    }
}
if (-not [string]::IsNullOrWhiteSpace($Token)) {
    if ($Token.Trim().Length -lt 8) { throw "Token looks too short, please check it." }
    $entries += @{
        name   = "Tushare.Token"
        value  = $Token.Trim()
        type   = "string"
        desc   = "Tushare access token"
        secret = $true
    }
}
if ($TimeoutSeconds -gt 0) {
    $entries += @{
        name   = "Tushare.TimeoutSeconds"
        value  = "$TimeoutSeconds"
        type   = "int"
        desc   = "Tushare request timeout in seconds"
        secret = $false
    }
}
if ($PageLimit -gt 0) {
    $entries += @{
        name   = "Tushare.PageLimit"
        value  = "$PageLimit"
        type   = "int"
        desc   = "Tushare page size"
        secret = $false
    }
}

if (-not $ShowOnly -and $entries.Count -eq 0) {
    throw "Nothing to write. Provide -BaseUrl and/or -Token, or use -ShowOnly to inspect current values."
}

$pythonTemplate = @'
import json, sqlite3, sys
from datetime import datetime, timezone

cfg = json.loads(sys.stdin.read())
con = sqlite3.connect(cfg["db"], timeout=20)
cur = con.cursor()
cur.execute("SELECT name FROM sqlite_master WHERE type='table' AND name='SystemVariables'")
if cur.fetchone() is None:
    print("ERROR: SystemVariables table not found. Start the application once so migrations create it.")
    sys.exit(2)

now = datetime.now(timezone.utc).strftime("%Y-%m-%d %H:%M:%S")
written = []
for item in (cfg.get("entries") or []):
    name = item["name"]
    secret = 1 if item.get("secret") else 0
    cur.execute("SELECT VariableValue FROM SystemVariables WHERE VariableName=?", (name,))
    if cur.fetchone() is None:
        cur.execute(
            "INSERT INTO SystemVariables (VariableName, VariableValue, ValueType, Description, IsSecret, UpdatedAtUtc) VALUES (?,?,?,?,?,?)",
            (name, item["value"], item["type"], item["desc"], secret, now))
    else:
        cur.execute(
            "UPDATE SystemVariables SET VariableValue=?, ValueType=?, Description=?, IsSecret=?, UpdatedAtUtc=? WHERE VariableName=?",
            (item["value"], item["type"], item["desc"], secret, now, name))
    written.append(name)
con.commit()

def mask(v):
    if not v:
        return ""
    if len(v) <= 8:
        return "*" * len(v)
    return v[:4] + "*" * min(16, len(v) - 8) + v[-4:]

cur.execute("SELECT VariableName, VariableValue, IsSecret, UpdatedAtUtc FROM SystemVariables ORDER BY VariableName")
print("Current system variables:")
for name, value, secret, updated in cur.fetchall():
    shown = mask(value) if secret else value
    print("  {0:<28} = {1}  (updated {2})".format(name, shown, updated))
con.close()
if written:
    print("Written: " + ", ".join(written))
'@

$payload = @{ db = $Database; entries = $entries } | ConvertTo-Json -Depth 6 -Compress

# Ship the helper program as a file (it contains no secrets); credentials travel via stdin only.
$suffix = [Guid]::NewGuid().ToString("N")
$localScript = Join-Path $env:TEMP "qdsysvar-$suffix.py"
$remoteScript = "/tmp/qdsysvar-$suffix.py"
$remoteTarget = "$User@$Server"

Write-Host "Target: ${User}@${Server}:${Database}"

[System.IO.File]::WriteAllText($localScript, $pythonTemplate, (New-Object System.Text.UTF8Encoding($false)))
try {
    & scp -P $SshPort -o StrictHostKeyChecking=accept-new $localScript "${remoteTarget}:$remoteScript"
    if ($LASTEXITCODE -ne 0) { throw "Uploading the helper script failed (exit $LASTEXITCODE)." }

    $payload | & ssh -p $SshPort $remoteTarget "python3 $remoteScript"
    $exitCode = $LASTEXITCODE

    & ssh -p $SshPort $remoteTarget "rm -f $remoteScript" | Out-Null

    if ($exitCode -ne 0) {
        throw "Remote write failed (exit $exitCode). Check server reachability, python3 availability and database path."
    }
}
finally {
    Remove-Item $localScript -Force -ErrorAction SilentlyContinue
}

Write-Host "Done. System variables take effect immediately; no restart needed."
