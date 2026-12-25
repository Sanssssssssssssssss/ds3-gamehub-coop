[CmdletBinding()]
param(
    [string]$PCAddress,
    [string]$PhoneAddress,
    [string]$Parts = (Join-Path $PSScriptRoot 'parts'),
    [string]$OutputDirectory,
    [string]$ExistingPC,
    [switch]$BothDlc,
    [switch]$CheckOnly
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'tools/Kit.ps1')

function Write-Setting([string]$File,[string]$Value) {
    $null = [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($File))
    [IO.File]::WriteAllText($File,$Value,[Text.UTF8Encoding]::new($false))
}
function New-ProfileId {
    # Individual local profile, independent of the Steam account.
    $base = (1L -shl 56) + (1L -shl 52) + (1L -shl 32)
    return ($base + (Get-Random -Minimum 1 -Maximum 2147483647)).ToString()
}

$partsRoot = Get-KitPath $Parts
if (!(Test-Path -LiteralPath $partsRoot -PathType Container)) {throw 'Extract the dependencies into parts first. See docs/SETUP.md.'}
$records = @(Get-KitManifest $PSScriptRoot)
$inputs = @{}
$missing = @()
# Only read matching component names. Never run or copy a supplied installer.
$candidates = @(Get-ChildItem -LiteralPath $partsRoot -Recurse -File | Where-Object {
    $_.Extension -in '.dll','.exe','.json' -and !($_.Attributes -band [IO.FileAttributes]::ReparsePoint)
})
foreach ($r in $records) {
    $name = Split-Path $r.target -Leaf
    $key = $r.role+'/'+$r.target
    if ($r.source -eq 'Local') {
        $paths = @(Join-Path $PSScriptRoot ('src/build/'+$name))
    } else {
        $paths = @($candidates | Where-Object {
            $_.Name -eq $name -or ($name -eq 'gbe_steam_api64.dll' -and $_.Name -eq 'steam_api64.dll')
        } | Select-Object -ExpandProperty FullName)
    }
    foreach ($file in $paths) {
        if ((Test-Path -LiteralPath $file -PathType Leaf) -and (Get-KitHash $file) -eq $r.sha256) {
            $inputs[$key] = $file
            break
        }
    }
    if (!$inputs.ContainsKey($key)) {
        if ($r.target -eq 'SeamlessCoop/locale/schinese.json' -and !$paths.Count) {continue}
        $missing += "$($r.source) / $name"
    }
}
if ($missing.Count) {throw ('Missing or mismatched files. Check parts.csv for SHA-256 values. '+($missing -join ', '))}
$language = if ($inputs.ContainsKey('Both/SeamlessCoop/locale/schinese.json')) {'schinese'} else {'english'}
$cfg = [IO.File]::ReadAllText((Join-Path $PSScriptRoot 'templates/settings.ini'))
$peers = @()
$roles = @('PC','Phone')
if ($ExistingPC) {
    $ExistingPC = Get-KitPath $ExistingPC
    $room = Get-Room $ExistingPC
    $desktopId = Get-Player $ExistingPC
    $previousDlc = Get-KitExpansions $ExistingPC
    if ($previousDlc -ne $BothDlc.IsPresent) {
        if ($previousDlc) {throw 'Existing PC uses both expansions. Confirm ownership on both devices and include -BothDlc.'}
        throw 'Existing PC uses the base game. Omit -BothDlc.'
    }
    foreach ($r in $records | Where-Object { $_.role -ne 'Phone' -and $_.target -match '\.(dll|exe)$' }) {
        if ((Get-KitHash (Join-Path $ExistingPC $r.target)) -ne $r.sha256) {throw "Existing PC component mismatch: $($r.target)"}
    }
    $prev = Read-KitText $ExistingPC 'steam_settings/custom_broadcasts.txt'
    foreach ($a in ($prev -split '\r?\n')) {
        if ($a.Trim()) {
            $addr = Read-NodeAddress $a 'Existing peer'
            if ($addr -notin $peers) { $peers += $addr }
        }
    }
    $roles = @('Phone')
}
Write-Host "Components verified. Language: $language"
if ($CheckOnly) {return}
if (!$PCAddress) { $PCAddress = Read-Host 'PC Tailscale IPv4' }
if (!$PhoneAddress) { $PhoneAddress = Read-Host 'Phone Tailscale IPv4' }
$desktop = Read-NodeAddress $PCAddress 'PC'
$android = Read-NodeAddress $PhoneAddress 'Phone'
if ($desktop -eq $android -or $desktop -in $peers) {throw 'The PC and phone addresses must be different'}
if ($android -in $peers) {throw 'This phone is already listed. Reuse its existing profile to keep its saves.'}
if ($desktop.StartsWith('100.') -ne $android.StartsWith('100.')) {Write-Warning 'Mixed LAN and Tailscale ranges. Verify routing between the two addresses.'}
$peers += $android
if (!$OutputDirectory) { $OutputDirectory = Join-Path $PSScriptRoot ('Pair-' + (Get-Date -Format 'yyyyMMdd-HHmmss')) }
$dest = (Get-KitPath $OutputDirectory).TrimEnd('\','/')
if (!$dest -or (Test-Path -LiteralPath $dest)) {throw 'Choose a new output directory. Existing folders are never replaced.'}
if (!$ExistingPC) {
    $room = [Guid]::NewGuid().ToString('N').Substring(0,16)
    $desktopId = New-ProfileId
}
do { $mobileId = New-ProfileId } while ($desktopId -eq $mobileId)
$stage = $dest + '.partial-' + [Guid]::NewGuid().ToString('N')
$null = [IO.Directory]::CreateDirectory($stage)
$lf = [char]10
foreach ($role in $roles) {
    $game = Join-Path $stage ($role+'/Game')
    foreach ($r in $records | Where-Object {$_.role -in @($role,'Both')}) {
        $key = $r.role+'/'+$r.target
        if (!$inputs.ContainsKey($key)) {continue}
        $target = Join-Path $game $r.target
        $null = [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($target))
        [IO.File]::Copy($inputs[$key],$target,$false)
    }
    if ($role -eq 'Phone') {
        $peer=$desktop; $profileId=$mobileId; $ext='m58'
        Write-Setting "$game/SeamlessCoop/load_order.txt" ("ds3sc.dll`r`n")
    } else { $peer=$android; $profileId=$desktopId; $ext='u25' }
    $ini = $cfg.Replace('@ROOM@',$room).Replace('@EXT@',$ext).Replace('@LOCALE@',$language)
    Write-Setting "$game/SeamlessCoop/ds3sc_settings.ini" $ini
    Write-Setting "$game/LANProfile/settings/user_steam_id.txt" $profileId
    Write-Setting "$game/LANProfile/settings/account_name.txt" ("DS3-"+$role)
    Write-Setting "$game/LANProfile/settings/language.txt" $language
    Write-Setting "$game/LANProfile/settings/listen_port.txt" '47584'
    Write-Setting "$game/local_save.txt" 'LANProfile'
    Write-Setting "$game/steam_appid.txt" '374320'
    Write-Setting "$game/steam_settings/steam_appid.txt" '374320'
    Write-Setting "$game/steam_settings/custom_broadcasts.txt" $peer
    Write-Setting "$game/steam_settings/disable_overlay.txt" ''
    Write-Setting "$game/steam_settings/build_id.txt" '10167187'
    Write-Setting "$game/steam_settings/steam_interfaces.txt" (Read-KitText $PSScriptRoot 'templates/steam_interfaces.txt')
    $dlc = ''; $depots = '374321'+$lf
    if ($BothDlc) {
        $dlc = '506970=Ashes of Ariandel'+$lf+'506971=The Ringed City'+$lf
        $depots += '506970'+$lf+'506971'+$lf
    }
    Write-Setting "$game/steam_settings/DLC.txt" $dlc
    Write-Setting "$game/steam_settings/depots.txt" $depots
    if ((Get-Room $game) -cne $room -or (Get-Player $game) -ne $profileId -or
       (Read-KitText $game 'steam_settings/custom_broadcasts.txt') -ne $peer) {throw "Write verification failed on $role"}
}
if ($ExistingPC) {
    Write-Setting "$stage/PC-network-only/Game/steam_settings/custom_broadcasts.txt" ($peers -join $lf)
}
& (Join-Path $PSScriptRoot 'Test-Pair.ps1') -Pair $stage -ExistingPC $ExistingPC
[IO.Directory]::Move($stage,$dest)
Write-Host "Ready: $dest"
Write-Host 'Keep these profiles private. Reuse them for your next session.'
