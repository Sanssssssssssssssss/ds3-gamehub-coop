[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$Pair, [string]$ExistingPC)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'tools/Kit.ps1')
$Pair = Get-KitPath $Pair
$pc = if ($ExistingPC) { Get-KitPath $ExistingPC } else { Join-Path $Pair 'PC/Game' }
$phone = Join-Path $Pair 'Phone/Game'
$manifest = @(Get-KitManifest $PSScriptRoot)
foreach ($role in 'PC','Phone') {
    $folder = if ($role -eq 'PC') { $pc } else { $phone }
    $cfg = Read-KitText $folder 'SeamlessCoop/ds3sc_settings.ini'
    if ($cfg -notmatch '(?m)^save_file_extension\s*=\s*([a-zA-Z0-9]+)\s*$') {throw "$role save extension missing"}
    $ext = $Matches[1]
    if (($role -eq 'Phone' -and $ext -cne 'm58') -or ($role -eq 'PC' -and $ext -cne 'u25')) {throw "$role save extension mismatch"}
    foreach ($r in $manifest | Where-Object { $_.role -in @($role,'Both') }) {
        $path = Join-Path $folder $r.target
        if ($r.target -eq 'SeamlessCoop/locale/schinese.json' -and !(Test-Path -LiteralPath $path) -and
            $cfg -notmatch '(?m)^mod_language_override\s*=\s*schinese\s*$') {continue}
        if (!(Test-Path -LiteralPath $path -PathType Leaf) -or (Get-KitHash $path) -ne $r.sha256) {
            throw "Bad or missing $role component: $($r.target)"
        }
    }
    if ((Read-KitText $folder 'local_save.txt') -cne 'LANProfile') {throw "$role profile directory mismatch"}
    if ((Read-KitText $folder 'steam_settings/steam_appid.txt') -ne '374320') {throw "$role app ID mismatch"}
}
if ((Get-Player $pc) -eq (Get-Player $phone)) {throw 'Local player IDs must differ'}
if ((Get-Room $pc) -cne (Get-Room $phone)) {throw 'Room passwords do not match'}
if ((Read-KitText $phone 'SeamlessCoop/load_order.txt') -cne 'ds3sc.dll') {throw 'Phone plugin order mismatch'}
$peers = 'steam_settings/custom_broadcasts.txt'
$desktop = Read-NodeAddress (Read-KitText $phone $peers) 'PC'
$net = if ($ExistingPC) { Join-Path $Pair 'PC-network-only/Game' } else { $pc }
$addresses = @((Read-KitText $net $peers) -split '\r?\n' | ForEach-Object { Read-NodeAddress $_ 'Phone' })
if (!$addresses.Count -or $desktop -in $addresses -or @($addresses | Sort-Object -Unique).Count -ne $addresses.Count) {
    throw 'Invalid peer list'
}
if ($ExistingPC) {
    $old = @((Read-KitText $pc $peers) -split '\r?\n' | Where-Object { $_.Trim() } | ForEach-Object { $_.Trim() } | Sort-Object -Unique)
    foreach ($address in $old) {if ($address -notin $addresses) {throw 'Previous peer missing'}}
    if ($addresses.Count -ne ($old.Count+1)) {throw 'Expected one new peer'}
} elseif ($addresses.Count -ne 1) {throw 'Expected one phone'}
Write-Host 'Offline checks passed: components, profiles, port, room, save extensions and peer lists.'
