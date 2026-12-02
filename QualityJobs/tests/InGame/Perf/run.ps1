# Measures Quality Jobs with Dubs Performance Analyzer, one managed run per
# scenario, sequentially (timings need an otherwise idle machine).
# Build the mod (scripts\build.cmd) and Probe.csproj first.
param([string[]]$Scenario = @('idle','active','bill','options','plan'))
$ErrorActionPreference = 'Stop'
$tools = 'D:\Code\RimWorld\Shared\tools\automation'
$out = Join-Path 'D:/Code/RimWorld/QualityJobs/temp/perf' ('run-' + (Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Force -Path $out | Out-Null
foreach ($name in $Scenario) {
    $run = & "$tools\create-run.ps1" -Purpose "Quality Jobs performance analyzer measurement: $name" -ModSet qualityjobs-perf -GameVersion 1.7 -SavePattern 'Fisso-NAM-1.7.rws' -AdditionalModSource "$PSScriptRoot\Probe"
    $dir = Join-Path $out $name
    New-Item -ItemType Directory -Force -Path $dir | Out-Null
    Set-Content -LiteralPath (Join-Path $run.profile 'qj-perf-scenario.txt') -Value $name
    $stage = ''
    try {
        & "$tools\launch.ps1" -RunId $run.runId -TimeoutMinutes 5 -AllowRecoverableSaveErrors
        . "$tools\automation-common.ps1" -RunId $run.runId
        $deadline = [DateTime]::UtcNow.AddSeconds(58)
        $request = Join-Path $run.profile 'qj-perf-capture.txt'
        $done = 0
        do {
            Invoke-SharedGameCommand @{command='status'} | Out-Null
            if (Test-Path $request) {
                $parts = (Get-Content $request -Raw).Trim().Split(' ', 2)
                if ([int]$parts[0] -gt $done) {
                    Save-SharedGameCapture ($parts[1] + '.png') | Out-Null
                    $done = [int]$parts[0]
                }
            }
            $file = Join-Path $run.profile 'qj-perf-stage.txt'
            if (Test-Path $file) { $stage = (Get-Content $file -Raw).Trim(); break }
            if ([DateTime]::UtcNow -gt $deadline) { $stage = 'TIMEOUT'; break }
            Start-Sleep -Milliseconds 150
        } while ($true)
    } catch {
        $stage = "ERROR $_"
    } finally {
        try { & "$tools\stop.ps1" -RunId $run.runId } catch { Write-Warning $_ }
        foreach ($f in 'Player.log','Player.log.host-error.txt','run.json','launch.json','host.json','qj-perf-stage.txt','qj-perf.txt','stall.json','hard-cap.json') {
            $path = Join-Path $run.profile $f
            if (Test-Path $path) { Copy-Item -LiteralPath $path -Destination $dir -Force }
        }
        $captures = Join-Path $run.profile 'Captures'
        if (Test-Path $captures) { Copy-Item -Path (Join-Path $captures '*.png') -Destination $dir -Force }
        & "$tools\remove-run.ps1" -RunId $run.runId
    }
    Write-Output "$name : $stage"
}
Write-Output $out
