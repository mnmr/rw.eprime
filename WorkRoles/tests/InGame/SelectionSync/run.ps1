# -Numbers: local 1.6 copy with Numbers loaded (build v16\Probe16.csproj first).
param([string]$Label = 'sync', [switch]$Numbers)
$ErrorActionPreference = 'Stop'
$source = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..\..\..'))
$tools = Join-Path $source 'Shared\tools\automation'
$purpose = 'WorkRoles selection sync: game selection adopted on open, shared recommendation click, row clicks select in game'
$run = if ($Numbers) {
    & "$tools\create-run.ps1" -Purpose "$purpose (1.6, Numbers tab open)" -ModSet workroles-selection-sync-numbers -GameVersion 1.6 -SavePattern 'Fisso-NAM.rws' -BaselineConfigPath "$tools\profile-template\Config\ModsConfig-1.6.xml" -AdditionalModSource @("$PSScriptRoot\Probe")
} else {
    & "$tools\create-run.ps1" -Purpose $purpose -ModSet workroles-selection-sync -GameVersion 1.7 -SavePattern 'Fisso-NAM-1.7.rws' -AdditionalModSource @("$PSScriptRoot\Probe")
}
$out = Join-Path $source "WorkRoles\temp\selection-sync\$Label-$($run.runId)"
New-Item -ItemType Directory -Path $out -Force | Out-Null
try {
    & "$tools\launch.ps1" -RunId $run.runId -TimeoutMinutes 5 -AllowRecoverableSaveErrors
    . "$tools\automation-common.ps1" -RunId $run.runId
    $stageFile = Join-Path $run.profile 'sync-stage.txt'
    $deadline = [DateTime]::UtcNow.AddSeconds(58)
    function Wait-Stage([string]$Expected) {
        do {
            Invoke-SharedGameCommand @{command='status'} | Out-Null
            $stage = if (Test-Path $stageFile) { (Get-Content $stageFile -Raw).Trim() } else { '' }
            if ($stage.StartsWith('FAILED')) { throw $stage }
            if ($stage -eq $Expected) { return }
            if ([DateTime]::UtcNow -gt $deadline) { throw "Expected stage $Expected; got $stage" }
            Start-Sleep -Milliseconds 100
        } while ($true)
    }
    function Capture([string]$Name) {
        & "$tools\capture.ps1" -RunId $run.runId -OutName "$Name.png" -KeepCursor | Out-Null
    }
    function Point([string]$File, [int]$Index) {
        ((Get-Content (Join-Path $run.profile $File) -Raw).Trim().Split(';')[$Index]).Split(',')
    }
    Wait-Stage 'numbers-selected'; Capture 'numbers-selected'
    'go-open' | Set-Content $stageFile
    Wait-Stage 'adopted'; Capture 'adopted'
    $chip = Point 'sync-chip.txt' 0
    Invoke-SharedGameCommand @{command='click'; x=[int]$chip[0]; y=[int]$chip[1]} | Out-Null
    Wait-Stage 'assigned'; Capture 'assigned'
    $d = Point 'sync-rows.txt' 0
    Invoke-SharedGameCommand @{command='click'; x=[int]$d[0]; y=[int]$d[1]} | Out-Null
    Wait-Stage 'row-clicked'; Capture 'row-clicked'
    $e = Point 'sync-rows.txt' 1
    Invoke-SharedGameCommand @{command='click'; x=[int]$e[0]; y=[int]$e[1]; modifiers='ctrl'} | Out-Null
    Wait-Stage 'SUCCESS'; Capture 'row-ctrl-clicked'
} finally {
    try { & "$tools\stop.ps1" -RunId $run.runId } catch { Write-Warning $_ }
    foreach ($name in 'Player.log','Player.log.host-error.txt','run.json','launch.json','host.json','stall.json','hard-cap.json','Captures','sync-stage.txt','selection-sync.txt','sync-chip.txt','sync-rows.txt') {
        $path = Join-Path $run.profile $name
        if (Test-Path $path) { Copy-Item -LiteralPath $path -Destination $out -Recurse -Force }
    }
    & "$tools\remove-run.ps1" -RunId $run.runId
}
Write-Output $out
Get-Content (Join-Path $out 'selection-sync.txt')
if ((Get-Content (Join-Path $out 'sync-stage.txt') -Raw).Trim() -ne 'SUCCESS') { throw "Scenario did not pass: $out" }
