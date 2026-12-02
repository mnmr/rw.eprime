param([string]$Label='verification', [ValidateSet('plain','strata')][string]$Mode='plain')
$ErrorActionPreference='Stop'
$root=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../../..'))
$tools=Join-Path $root 'Shared/tools/automation'
$modSet=if($Mode -eq 'strata'){'readouts-storage-network-strata'}else{'readouts-storage-network'}
$run=& "$tools/create-run.ps1" -GameVersion 1.7 -SavePattern 'Fisso-NAM-1.7.rws' -Purpose "Readouts: Storage Network contents versus published counts ($Mode, $Label)" -ModSet $modSet -AdditionalModSource @("$PSScriptRoot/mod")
$out=Join-Path $root "Readouts/temp/storage-network/$Label-$Mode-$($run.runId)"
New-Item -ItemType Directory -Path $out -Force | Out-Null
try {
    [IO.File]::WriteAllText((Join-Path $run.profile 'sn-mode.txt'), $Mode)
    & "$tools/launch.ps1" -RunId $run.runId -TimeoutMinutes 5 -HardCapSeconds 60
    . "$tools/automation-common.ps1" -RunId $run.runId
    $deadline=[DateTime]::UtcNow.AddSeconds(55)
    while(-not (Test-Path (Join-Path $run.profile 'sn-done.txt'))) {
        if([DateTime]::UtcNow -gt $deadline) { throw 'Storage Network probe timed out.' }
        Invoke-SharedGameCommand @{command='status'} | Out-Null
        Start-Sleep -Milliseconds 250
    }
} finally {
    & "$tools/stop.ps1" -RunId $run.runId
    foreach($name in 'Player.log','run.json','launch.json','host.json','sn-results.txt','sn-done.txt','stall.json') {
        $path=Join-Path $run.profile $name
        if(Test-Path $path) { Copy-Item -LiteralPath $path -Destination $out -Recurse -Force }
    }
    & "$tools/remove-run.ps1" -RunId $run.runId
}
Write-Output $out
Get-Content (Join-Path $out 'sn-results.txt')
if((Get-Content (Join-Path $out 'sn-done.txt') -Raw).Trim() -ne 'PASS') { throw 'Readouts Storage Network verification failed.' }
