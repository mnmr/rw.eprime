$ErrorActionPreference = 'Stop'
$script:AutomationRepositoryRoot = 'D:\Code\RimWorld'
$script:AutomationSharedRoot = Join-Path $script:AutomationRepositoryRoot 'AutomationProfiles\Shared'
$script:AutomationRunsRoot = Join-Path $script:AutomationSharedRoot 'Runs'
$script:SteamGameRoot = 'C:\Program Files (x86)\Steam\steamapps\common\RimWorld'
$script:InstalledGameRoot = $script:SteamGameRoot
$script:InstalledWorkshopRoot = 'C:\Program Files (x86)\Steam\steamapps\workshop\content\294100'
# Persistent per-version game copies (create-run -GameVersion) and the reusable
# slots Windows runs execute from (stable executable paths, see Request-RunSlot).
$script:GameInstallsRoot = Join-Path $script:AutomationRepositoryRoot 'GameInstalls'
$script:AutomationSlotsRoot = Join-Path $script:AutomationSharedRoot 'Slots'
# The repository's own save copies: the only saves runs load. The player's folder
# is read solely by Copy-PlayerSave (create-run -RefreshFromPlayer), never written.
$script:LocalSavesRoot = Join-Path $script:AutomationRepositoryRoot 'Saves'
$script:PlayerSavesRoot = 'C:\Users\morte\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Saves'

function Enter-GamePreparation {
    $mutex = [Threading.Mutex]::new($false, 'Local\RimWorld-Automation-Prepare')
    try {
        try { $acquired = $mutex.WaitOne(60000) } catch [Threading.AbandonedMutexException] { $acquired = $true }
        if (-not $acquired) { throw 'Another game sync, build or run preparation did not release its lock.' }
        return $mutex
    } catch {
        $mutex.Dispose()
        throw
    }
}

function Copy-PlayerSave {
    param([Parameter(Mandatory)][string]$SavePattern, [string]$Destination = $script:LocalSavesRoot)
    $source = Get-ChildItem -LiteralPath $script:PlayerSavesRoot -File |
        Where-Object { $_.Name -like $SavePattern } |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1
    if ($null -eq $source) { throw "no player save matching '$SavePattern' in $script:PlayerSavesRoot" }
    New-Item -ItemType Directory -Path $Destination -Force | Out-Null
    Copy-Item -LiteralPath $source.FullName -Destination (Join-Path $Destination $source.Name) -Force
    Write-Host "local save copy refreshed from $($source.FullName)"
}

function Get-AutomationOwner {
    if ($env:RIMWORLD_AUTOMATION_OWNER) { return $env:RIMWORLD_AUTOMATION_OWNER }
    if ($env:CODEX_THREAD_ID) { return $env:CODEX_THREAD_ID }
    return "manual:$env:USERNAME"
}
function Assert-RunPath {
    param([Parameter(Mandatory)][string]$RunId)
    if ($RunId -cnotmatch '^[a-f0-9]{32}$') { throw 'RunId must be the 32-character ID returned by create-run.ps1.' }
    $path = Join-Path $script:AutomationRunsRoot $RunId
    # No run or ancestor may redirect writes/deletion outside the managed root.
    $parent = $path
    while ($parent) {
        if (Test-Path -LiteralPath $parent) {
            if ((Get-Item -LiteralPath $parent -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) {
                throw "Run path contains a link: $parent"
            }
        }
        $parent = Split-Path -Parent $parent
    }
    return $path
}
function Read-RunJson {
    param([Parameter(Mandatory)][string]$Path)
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) { return $null }
    $stream = [IO.File]::Open($Path, [IO.FileMode]::Open, [IO.FileAccess]::Read,
        [IO.FileShare]::ReadWrite -bor [IO.FileShare]::Delete)
    $reader = [IO.StreamReader]::new($stream)
    try { return $reader.ReadToEnd() | ConvertFrom-Json } finally { $reader.Dispose() }
}
function Write-RunJson {
    param([Parameter(Mandatory)][string]$Path, [Parameter(Mandatory)]$Value)
    $temporary = $Path + '.' + [Guid]::NewGuid().ToString('N') + '.tmp'
    try {
        $Value | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath $temporary -Encoding utf8
        [IO.File]::Move($temporary, $Path, $true)
    } finally { if (Test-Path -LiteralPath $temporary) { Remove-Item -LiteralPath $temporary -Force } }
}
function Get-RunRecord {
    param([Parameter(Mandatory)][string]$RunId, [switch]$RequireOwner, [switch]$AllowRemoving)
    $path = Assert-RunPath $RunId
    $record = Read-RunJson (Join-Path $path 'run.json')
    if ($null -eq $record -or $record.runId -cne $RunId -or $record.profile -ine $path) { throw "No valid prepared run: $RunId" }
    if ($RequireOwner -and $record.owner -cne (Get-AutomationOwner)) { throw "Run $RunId belongs to '$($record.owner)'; create your own run." }
    if (-not $AllowRemoving -and ((Test-Path -LiteralPath (Join-Path $path 'removing.json')) -or
        (Test-Path -LiteralPath (Join-Path $script:AutomationRunsRoot ('.removing-' + $RunId + '.json'))))) { throw "Run $RunId is being removed." }
    return $record
}
function Open-RunLock {
    param([Parameter(Mandatory)][string]$Path)
    $deadline = [DateTime]::UtcNow.AddSeconds(2)
    do {
        try { return [IO.File]::Open($Path, [IO.FileMode]::OpenOrCreate, [IO.FileAccess]::ReadWrite, [IO.FileShare]::None) }
        catch [IO.IOException] {
            if (($_.Exception.HResult -band 0xffff) -notin 32,33) { throw }
            if ([DateTime]::UtcNow -ge $deadline) { throw "Run is in use; could not acquire $Path" }
            Start-Sleep -Milliseconds 10
        }
    } while ($true)
}
function Test-RunLocked {
    param([Parameter(Mandatory)][string]$Path)
    try {
        $handle = [IO.File]::Open($Path, [IO.FileMode]::OpenOrCreate, [IO.FileAccess]::ReadWrite, [IO.FileShare]::None)
        $handle.Dispose(); return $false
    }
    catch { return $true }
}
function Test-RunCommandLine {
    param([string]$CommandLine, [string]$Profile, [string]$Token)
    $path = [regex]::Escape($Profile)
    $nonce = [regex]::Escape($Token)
    return $CommandLine -match ('(?i)(?:^|\s)-savedatafolder=(?:"' + $path + '"|' + $path + ')(?=\s|$)') -and
        $CommandLine -cmatch ('(?:^|\s)-automationtoken=' + $nonce + '(?=\s|$)')
}
function Test-RunStartupFailure {
    param([string]$Content, [string]$Token, [switch]$AllowRecoverableSaveErrors)
    if (-not $Content.Contains($Token)) { return $false }
    $caughtSaveNode = if ($AllowRecoverableSaveErrors) { '' } else { 'SaveableFromNode exception:|' }
    $Content -match ('(?m)^(?:\d{2}:\d{2}:\d{2}\s+\w+\s+)?(?:' + $caughtSaveNode + 'Exception while loading|Crash!!!|Could not find (?:game|world) XML node\.|Called InitSaving\(\) but current mode is|Mods config data is .*Resetting\.)|SharedAutomation.*Exception|Could not execute post-long-event action\. Exception:')
}
function Get-GameLayout {
    param([Parameter(Mandatory)][string]$Root)
    if (Test-Path -LiteralPath (Join-Path $Root 'RimWorldLinux')) {
        return [pscustomobject]@{executable='RimWorldLinux';gameVersion='1.6';assetFolders=@('Data','RimWorldLinux_Data')}
    }
    if ((Test-Path -LiteralPath (Join-Path $Root 'RimWorld.exe')) -and
        (Test-Path -LiteralPath (Join-Path $Root 'UnityStubs.dll'))) {
        # Rendering exists up to 1.7.5021; later builds ship those assets as a root file.
        $assets = @('Data', 'Rendering') | Where-Object { Test-Path -LiteralPath (Join-Path $Root $_) -PathType Container }
        return [pscustomobject]@{executable='RimWorld.exe';gameVersion='1.7';assetFolders=@($assets)}
    }
    if (Test-Path -LiteralPath (Join-Path $Root 'RimWorldWin64.exe')) {
        return [pscustomobject]@{executable='RimWorldWin64.exe';gameVersion='1.6';assetFolders=@('Data','RimWorldWin64_Data','MonoBleedingEdge')}
    }
    throw "No supported RimWorld executable in $Root"
}
function Get-RunExecutable {
    param([Parameter(Mandatory)]$Record)
    $name = $Record.snapshots.executable
    if (-not $name) { $name = 'RimWorldWin64.exe' } # Existing 1.6 manifests.
    if ($name -cnotin @('RimWorldWin64.exe','RimWorld.exe','RimWorldLinux')) { throw 'Invalid run executable.' }
    Join-Path (Get-RunGameFolder $Record) $name
}
# Windows runs execute from a persistent slot so the game executable keeps a
# stable path across runs (one firewall rule per slot). WSL runs and manifests
# from before slots use the run's own Game folder.
function Get-RunGameFolder {
    param([Parameter(Mandatory)]$Record)
    $slot = $Record.snapshots.slot
    if (-not $slot) { return Join-Path $Record.profile 'Game' }
    if ($slot -cnotmatch '^slot-[1-9][0-9]*$') { throw 'Invalid run slot.' }
    Join-Path (Join-Path $script:AutomationSlotsRoot $slot) 'Game'
}
# Claims the lowest slot without a live lease and empties its Game folder. A
# lease belongs to its run until remove-run releases it; a lease whose run no
# longer exists is reclaimed. Never by age. Callers hold the preparation mutex.
function Request-RunSlot {
    param([Parameter(Mandatory)][string]$RunId, [Parameter(Mandatory)][string]$Owner)
    for ($n = 1; ; $n++) {
        $name = "slot-$n"
        $slot = Join-Path $script:AutomationSlotsRoot $name
        $lease = Read-RunJson (Join-Path $slot 'lease.json')
        if ($lease -and $lease.runId -cmatch '^[a-f0-9]{32}$' -and
            (Test-Path -LiteralPath (Join-Path $script:AutomationRunsRoot $lease.runId))) { continue }
        New-Item -ItemType Directory -Path $slot -Force | Out-Null
        Clear-RunSlotGame (Join-Path $slot 'Game')
        Write-RunJson (Join-Path $slot 'lease.json') ([ordered]@{runId=$RunId; owner=$Owner; utc=[DateTime]::UtcNow.ToString('o')})
        return $name
    }
}
function Clear-RunSlotGame {
    param([Parameter(Mandatory)][string]$Game)
    if (-not (Test-Path -LiteralPath $Game)) { return }
    foreach ($item in Get-ChildItem -LiteralPath $Game -Force) {
        # Asset folders are junctions into the installation: remove the link only.
        if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) { [IO.Directory]::Delete($item.FullName, $false) }
        else { Remove-Item -LiteralPath $item.FullName -Recurse -Force }
    }
}
function Clear-RunSlotLease {
    param([Parameter(Mandatory)]$Record)
    if (-not $Record.snapshots.slot) { return }
    $path = Join-Path (Split-Path -Parent (Get-RunGameFolder $Record)) 'lease.json'
    $lease = Read-RunJson $path
    if ($lease -and $lease.runId -ceq $Record.runId) { Remove-Item -LiteralPath $path }
}
function Get-AllRimWorldProcessInfo { @(Get-CimInstance Win32_Process -Filter "name = 'RimWorldWin64.exe' OR name = 'RimWorld.exe'") }
function Get-RunProcesses {
    param([Parameter(Mandatory)]$Record)
    if ($Record.backend -ceq 'wsl') {
        $identity = Invoke-WslRunControl $Record 'inspect'
        if ($identity) {
            [pscustomobject]@{ProcessId=$identity.pid; ExecutablePath=$identity.executable; CommandLine=($identity.arguments -join ' '); CreationDate=$identity.start}
        }
        return
    }
    @(Get-AllRimWorldProcessInfo | Where-Object {
        (Test-RunCommandLine $_.CommandLine $Record.profile ('rimworld-shared-' + $Record.runId)) -and
        $_.ExecutablePath -ieq (Get-RunExecutable $Record)
    })
}
function Get-WslRunPath {
    param([Parameter(Mandatory)]$Record)
    '/mnt/d/Code/RimWorld/AutomationProfiles/Shared/Runs/' + $Record.runId
}
function Invoke-WslRunControl {
    param([Parameter(Mandatory)]$Record, [Parameter(Mandatory)][string]$Action, [string]$Payload = '')
    # Run selection and ownership are checked before every Linux process/pipe operation.
    $checked = Get-RunRecord $Record.runId -RequireOwner:($Action -cnotin @('inspect','idle')) -AllowRemoving:($Action -ceq 'remove')
    if ($checked.backend -cne 'wsl' -or $checked.wslDistribution -cnotmatch '^[A-Za-z0-9._-]+$') { throw 'Invalid WSL run backend.' }
    $profile = Get-WslRunPath $checked
    $start = [Diagnostics.ProcessStartInfo]::new('wsl.exe')
    $start.UseShellExecute = $false; $start.CreateNoWindow = $true
    $start.RedirectStandardOutput = $true; $start.RedirectStandardError = $true
    foreach ($argument in @('--distribution',$checked.wslDistribution,'--exec','python3',($profile + '/Host/linux-host.py'),$Action,$profile,('rimworld-shared-' + $checked.runId),$checked.owner,$Payload)) { $start.ArgumentList.Add($argument) }
    $process = [Diagnostics.Process]::Start($start)
    try {
        $output = $process.StandardOutput.ReadToEndAsync(); $errorText = $process.StandardError.ReadToEndAsync()
        if (-not $process.WaitForExit(45000)) { $process.Kill(); throw 'Linux control command timed out.' }
        $result = $output.GetAwaiter().GetResult(); $failure = $errorText.GetAwaiter().GetResult()
        if ($process.ExitCode -ne 0) { throw "Linux control failed: $failure" }
        if ($result.Trim()) { $result | ConvertFrom-Json }
    } finally { $process.Dispose() }
}
function Set-AutomationRun {
    param([Parameter(Mandatory)][string]$RunId)
    $record = Get-RunRecord $RunId -RequireOwner
    $script:AutomationRunId = $RunId
    $script:AutomationProfilePath = $record.profile
    $script:RimWorldExecutable = Get-RunExecutable $record
    $script:RimWorldPlayerLog = Join-Path $record.profile 'Player.log'
}
function Get-SelectedRun {
    if (-not $script:AutomationRunId) { throw 'Select your run with -RunId or RIMWORLD_AUTOMATION_RUN_ID; there is no implicit target.' }
    Get-RunRecord $script:AutomationRunId -RequireOwner
}
function Update-RunActivity {
    param([Parameter(Mandatory)][string]$Activity, [bool]$Ready = $false)
    $record = Get-SelectedRun
    Write-RunJson (Join-Path $record.profile 'activity.json') ([ordered]@{
        owner = $record.owner; utc = [DateTime]::UtcNow.ToString('o'); activity = $Activity; ready = $Ready
    })
}
function Remove-RunTree {
    param([Parameter(Mandatory)][string]$RunId)
    $root = Assert-RunPath $RunId
    # Enumerate one level at a time. Delete junctions themselves, never recurse
    # into their installed-game targets. Verify every resolved path before use.
    function Remove-Entry([string]$Path) {
        $absolute = [IO.Path]::GetFullPath($Path)
        if ($absolute -ine $root -and -not $absolute.StartsWith($root + '\', [StringComparison]::OrdinalIgnoreCase)) {
            throw "Deletion escaped run root: $absolute"
        }
        $item = Get-Item -LiteralPath $absolute -Force
        if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) {
            if ($item.PSIsContainer) { [IO.Directory]::Delete($absolute) } else { [IO.File]::Delete($absolute) }
        } elseif ($item.PSIsContainer) {
            foreach ($child in Get-ChildItem -LiteralPath $absolute -Force) { Remove-Entry $child.FullName }
            [IO.Directory]::Delete($absolute)
        } else { Remove-Item -LiteralPath $absolute -Force }
    }
    if (Test-Path -LiteralPath $root) { Remove-Entry $root }
}
