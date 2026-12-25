[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$Pair, [string]$ExistingPC, [switch]$RequireArchive)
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
    $extRows = [regex]::Matches($cfg,'(?m)^[ \t]*save_file_extension[ \t]*=([^\r\n]*)')
    if ($extRows.Count -ne 1) { throw "$role needs one save extension" }
    $ext = $extRows[0].Groups[1].Value.Trim()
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
    foreach ($f in 'steam_appid.txt','steam_settings/steam_appid.txt') {
        if ((Read-KitText $folder $f) -ne '374320') {throw "$role app ID mismatch"}
    }
    if ((Read-KitText $folder 'steam_settings/build_id.txt') -ne '10167187') {throw "$role build mismatch"}
}
if ((Get-KitExpansions $pc) -ne (Get-KitExpansions $phone)) {throw 'PC and phone DLC profiles differ'}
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
if ($addresses | Where-Object {$_.StartsWith('100.') -ne $desktop.StartsWith('100.')}) {
    Write-Warning 'Mixed LAN and Tailscale ranges. Check the route to the peer.'
}

# Only compare known relative paths. Never extract files or join an archive name to disk.
$archivePath = Join-Path $Pair 'Phone.zip'
if (Test-Path -LiteralPath $archivePath -PathType Leaf) {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $expected = @{}
    foreach ($item in Get-ChildItem -LiteralPath $phone -Recurse -Force -File) {
        $relative = $item.FullName.Substring($phone.Length+1).Replace('\','/')
        if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) {throw 'Link in phone output'}
        $expected[$relative] = $item
    }
    try {
        $archive = [IO.Compression.ZipFile]::OpenRead($archivePath)
        try {
            foreach ($entry in $archive.Entries) {
                $item = $expected[$entry.FullName]
                if (!$item -or $entry.Length -ne $item.Length -or
                    $entry.FullName -cne $item.FullName.Substring($phone.Length+1).Replace('\','/')) {
                    throw 'Unexpected path, duplicate or length mismatch'
                }
                $stream = $entry.Open()
                try {
                    # Windows PowerShell does not always return a hash for an empty stream.
                    if ($entry.Length -gt 0 -and (Get-FileHash -InputStream $stream -Algorithm SHA256).Hash -ne (Get-KitHash $item.FullName)) {
                        throw 'File content differs'
                    }
                } finally { $stream.Dispose() }
                $expected.Remove($entry.FullName)
            }
            if ($expected.Count) {throw 'Missing phone files'}
        } finally { $archive.Dispose() }
    } catch {throw 'Phone.zip cannot be read or differs from Phone/Game. Do not send this archive.'}
    Write-Host 'Phone.zip matches Phone/Game.'
} elseif ($RequireArchive) {throw 'Phone.zip is missing.'}
else {Write-Host 'Folder check only. No Phone.zip present.'}
Write-Host 'Offline folder checks passed. Network connectivity and game launch were not tested.'
