param([ValidateSet('1.7','1.6')][string]$GameVersion='1.7', [string]$Label='verification')
# Real pointer input against the live panel: a click on UI drawn over the
# panel (the inspect pane's tab strip) must reach that UI, while clicks and the
# wheel on the panel itself keep working. The probe measures every point and
# writes one request at a time; this script performs it through the run's pipe.
$ErrorActionPreference='Stop'
$root=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../../..'))
$tools=Join-Path $root 'Shared/tools/automation'
$arguments=@{Purpose="Readouts input order ($GameVersion, $Label): clicks on UI drawn over the panel reach that UI"; ModSet='readouts-input-order'; GameVersion=$GameVersion; AdditionalModSource=@("$PSScriptRoot/mod")}
if($GameVersion -eq '1.6') { $arguments.SavePattern='Fisso-NAM.rws'; $arguments.BaselineConfigPath="$tools/profile-template/Config/ModsConfig-1.6.xml" }
else { $arguments.SavePattern='Fisso-NAM-1.7.rws' }
$run=& "$tools/create-run.ps1" @arguments
$out=Join-Path $root "Readouts/temp/input-order/$Label-$GameVersion-$($run.runId)"
New-Item -ItemType Directory -Path $out -Force | Out-Null
try {
    & "$tools/launch.ps1" -RunId $run.runId -TimeoutMinutes 5 -AllowRecoverableSaveErrors
    . "$tools/automation-common.ps1" -RunId $run.runId
    $deadline=[DateTime]::UtcNow.AddSeconds(70)
    $last=0
    do {
        Invoke-SharedGameCommand @{command='status'} | Out-Null
        $request=Join-Path $run.profile 'io-request.txt'
        if(Test-Path $request) {
            $parts=([IO.File]::ReadAllText($request)).Trim().Split('|')
            if([int]$parts[0] -gt $last) {
                $last=[int]$parts[0]
                $reply='ok'
                try {
                    switch($parts[1]) {
                        'click' { Invoke-SharedGameCommand @{command='click'; x=[int]$parts[2]; y=[int]$parts[3]; button=0} | Out-Null }
                        'scroll' { Invoke-SharedGameCommand @{command='scroll'; x=[int]$parts[2]; y=[int]$parts[3]; notches=[int]$parts[4]} | Out-Null }
                        'hover' { Invoke-SharedGameCommand @{command='hover'; x=[int]$parts[2]; y=[int]$parts[3]} | Out-Null }
                        'capture' { & "$tools/capture.ps1" -RunId $run.runId -OutName "$($parts[2]).png" -KeepCursor }
                    }
                } catch { $reply="error: $($_.Exception.Message)" }
                [IO.File]::WriteAllText((Join-Path $run.profile "io-ack-$last.txt"), $reply)
            }
        }
        if(Test-Path (Join-Path $run.profile 'io-done.txt')) { break }
        if([DateTime]::UtcNow -gt $deadline) { throw 'Input-order probe timed out.' }
        Start-Sleep -Milliseconds 100
    } while($true)
} finally {
    & "$tools/stop.ps1" -RunId $run.runId
    foreach($name in 'Player.log','run.json','launch.json','Captures','io-results.txt','io-done.txt','stall.json','game-state.json') {
        $path=Join-Path $run.profile $name
        if(Test-Path $path) { Copy-Item -LiteralPath $path -Destination $out -Recurse -Force }
    }
    & "$tools/remove-run.ps1" -RunId $run.runId
}
Write-Output $out
Get-Content (Join-Path $out 'io-results.txt')
if((Get-Content (Join-Path $out 'io-done.txt') -Raw).Trim() -ne 'PASS') { throw 'Readouts input-order verification failed.' }
