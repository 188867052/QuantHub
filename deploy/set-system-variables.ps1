<#
.SYNOPSIS
    Configure system variables (SystemVariables table) used by external APIs such as Tushare.

.DESCRIPTION
    Writes rows into the SystemVariables table of the target server's SQL Server database over SSH.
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

.PARAMETER ConnectionString
    Optional ODBC connection string. When omitted, the remote helper reads
    ConnectionStrings__Default from /etc/qdcdata/qdcdata.env.

.EXAMPLE
    .\set-system-variables.ps1 -BaseUrl http://165.99.43.204:24629

.EXAMPLE
    .\set-system-variables.ps1 -Token 'your-token'

.EXAMPLE
    .\set-system-variables.ps1 -ShowOnly
#>
param(
    [string]$Server = "117.62.207.234",
    [string]$User = "root",
    [int]$SshPort = 22,
    [string]$ConnectionString = "",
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
import json, os, sys
from datetime import datetime, timezone

try:
    import pyodbc
except ImportError:
    print("ERROR: pyodbc is required on the remote server (pip install pyodbc + Microsoft ODBC Driver 18).")
    sys.exit(3)

cfg = json.loads(sys.stdin.read())
conn_str = cfg.get("conn") or ""
if not conn_str:
    with open("/etc/qdcdata/qdcdata.env", encoding="utf-8") as f:
        for line in f:
            if line.startswith("ConnectionStrings__Default="):
                conn_str = line.split("=", 1)[1].strip()
if not conn_str:
    print("ERROR: ConnectionStrings__Default not found. Pass -ConnectionString or configure /etc/qdcdata/qdcdata.env.")
    sys.exit(2)
if "DRIVER=" not in conn_str.upper():
    conn_str = "DRIVER={ODBC Driver 18 for SQL Server};" + conn_str

con = pyodbc.connect(conn_str, timeout=20, autocommit=True)
cur = con.cursor()
cur.execute("SELECT CASE WHEN OBJECT_ID(N'[dbo].[SystemVariables]', N'U') IS NULL THEN 0 ELSE 1 END")
if cur.fetchone()[0] == 0:
    print("ERROR: SystemVariables table not found. Start the application once so migrations create it.")
    sys.exit(2)

now = datetime.now(timezone.utc).strftime("%Y-%m-%d %H:%M:%S")
written = []
for item in (cfg.get("entries") or []):
    name = item["name"]
    secret = 1 if item.get("secret") else 0
    cur.execute("SELECT VariableValue FROM [dbo].[SystemVariables] WHERE [VariableName]=?", (name,))
    if cur.fetchone() is None:
        cur.execute(
            "INSERT INTO [dbo].[SystemVariables] ([VariableName], [VariableValue], [ValueType], [Description], [IsSecret], [UpdatedAtUtc]) VALUES (?,?,?,?,?,?)",
            (name, item["value"], item["type"], item["desc"], secret, now))
    else:
        cur.execute(
            "UPDATE [dbo].[SystemVariables] SET [VariableValue]=?, [ValueType]=?, [Description]=?, [IsSecret]=?, [UpdatedAtUtc]=? WHERE [VariableName]=?",
            (item["value"], item["type"], item["desc"], secret, now, name))
    written.append(name)

def mask(v):
    if not v:
        return ""
    if len(v) <= 8:
        return "*" * len(v)
    return v[:4] + "*" * min(16, len(v) - 8) + v[-4:]

cur.execute("SELECT VariableName, VariableValue, IsSecret, UpdatedAtUtc FROM [dbo].[SystemVariables] ORDER BY VariableName")
print("Current system variables:")
for name, value, secret, updated in cur.fetchall():
    shown = mask(value) if secret else value
    print("  {0:<28} = {1}  (updated {2})".format(name, shown, updated))
con.close()
if written:
    print("Written: " + ", ".join(written))
'@

$payload = @{ conn = $ConnectionString; entries = $entries } | ConvertTo-Json -Depth 6 -Compress

# Ship the helper program as a file (it contains no secrets); credentials travel via stdin only.
$suffix = [Guid]::NewGuid().ToString("N")
$localScript = Join-Path $env:TEMP "qdsysvar-$suffix.py"
$remoteScript = "/tmp/qdsysvar-$suffix.py"
$remoteTarget = "$User@$Server"

Write-Host "Target: ${User}@${Server}"

[System.IO.File]::WriteAllText($localScript, $pythonTemplate, (New-Object System.Text.UTF8Encoding($false)))
try {
    & scp -P $SshPort -o StrictHostKeyChecking=accept-new $localScript "${remoteTarget}:$remoteScript"
    if ($LASTEXITCODE -ne 0) { throw "Uploading the helper script failed (exit $LASTEXITCODE)." }

    $payload | & ssh -p $SshPort $remoteTarget "python3 $remoteScript"
    $exitCode = $LASTEXITCODE

    & ssh -p $SshPort $remoteTarget "rm -f $remoteScript" | Out-Null

    if ($exitCode -ne 0) {
        throw "Remote write failed (exit $exitCode). Check server reachability, pyodbc/ODBC driver and connection string."
    }
}
finally {
    Remove-Item $localScript -Force -ErrorAction SilentlyContinue
}

Write-Host "Done. System variables take effect immediately; no restart needed."
