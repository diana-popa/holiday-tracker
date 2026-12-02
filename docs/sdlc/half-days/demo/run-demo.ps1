# Launches a SCRATCH copy of Team Holiday Tracker with a throwaway, seeded DB.
# The real holidays.db is never touched and Slack is disabled.
# Usage:  powershell -File docs\sdlc\half-days\demo\run-demo.ps1 [-Port 5099]
# Stop with Ctrl+C. Re-running resets the demo data.
param([int]$Port = 5099)

$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..\..\..')).Path
$root = Join-Path ([System.IO.Path]::GetTempPath()) 'holidaytracker-demo'
$src  = Join-Path $root 'src'
$out  = Join-Path $root 'app'

if (Test-Path $root) { Remove-Item $root -Recurse -Force }
# Build from a clean copy: the app csproj globs every .cs under the repo (including the tests folder and obj), which breaks a plain publish
robocopy $repo $src /E /XD bin obj .git .vs HolidayTracker.Tests TestResults docs backup-* /XF holidays.db* appsettings.Development.json /NFL /NDL /NJH /NJS | Out-Null
dotnet publish "$src\HolidayTracker.csproj" -c Release -o $out --nologo -v q | Out-Null
if ($LASTEXITCODE -ne 0) { throw 'publish failed' }

# Make sure no real data or secrets travel with the copy
Remove-Item "$out\holidays.db*", "$out\appsettings.Development.json" -Force -ErrorAction SilentlyContinue

$env:Slack__WebhookUrl = ''
$env:ASPNETCORE_ENVIRONMENT = 'Production'
$env:PORT = "$Port"

$proc = Start-Process -FilePath dotnet -ArgumentList 'HolidayTracker.dll' -WorkingDirectory $out -PassThru -WindowStyle Hidden
try {
    $base = "http://localhost:$Port/api/holiday"
    for ($i = 0; $i -lt 40; $i++) {
        try { Invoke-RestMethod $base | Out-Null; break } catch { Start-Sleep -Milliseconds 500 }
    }

    $rows = @(
        @('Alice','2026-12-08','AM'),   @('Bob','2026-12-08','PM'),     # same day, different halves: no overlap
        @('Alice','2026-12-09','AM'),   @('Carlos','2026-12-09','AM'),  # AM + AM: overlap
        @('Dana','2026-12-10','Full'),  @('Eli','2026-12-10','PM'),     # Full + PM: overlap
        @('Fiona','2026-12-14','Full'), @('Bob','2026-12-15','AM')
    )
    foreach ($r in $rows) {
        $body = @{ person = $r[0]; date = $r[1]; period = $r[2] } | ConvertTo-Json
        Invoke-RestMethod $base -Method Post -ContentType 'application/json' -Body $body | Out-Null
    }

    Write-Host "Demo running: http://localhost:$Port  (scratch DB in $out; Ctrl+C to stop)"
    $proc.WaitForExit()
}
finally {
    if (-not $proc.HasExited) { Stop-Process -Id $proc.Id }
}
