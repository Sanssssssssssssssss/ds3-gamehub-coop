# Only ship explicitly named files. Never package a user's parts or generated profiles.
[CmdletBinding()]
param([string]$OutputDirectory = (Join-Path (Split-Path -Parent $PSScriptRoot) 'dist'))
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root=Split-Path -Parent $PSScriptRoot
$dist=$ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDirectory)
$null=[IO.Directory]::CreateDirectory($dist)
$name='DS3-GameHub-Coop-win-x64.zip'
$file=Join-Path $dist $name
if ((Test-Path -LiteralPath $file) -or (Test-Path -LiteralPath (Join-Path $dist 'SHA256SUMS'))) {throw 'Choose an empty output directory for this build.'}
$items=@(
    'LICENSE','THIRD_PARTY.md','README.md','README.en.md','CHANGELOG.md','CONTRIBUTING.md',
    'Prepare.ps1','Test-Pair.ps1','parts.csv','tools/Kit.ps1','tools/Package.ps1','tests/Offline.ps1',
    'templates/settings.ini','templates/steam_interfaces.txt','src/Build.ps1','src/StartGame.cpp',
    'src/SeamlessInit.cpp','src/build/ds3sc_launcher.exe','src/build/SeamlessInit.asi','src/build/SHA256SUMS',
    'docs/SETUP.md','docs/SETUP.en.md','docs/TROUBLESHOOTING.md','docs/VERIFICATION.md',
    'docs/assets/bridge.webp','docs/index.html','docs/site.css','docs/site.js'
)
. (Join-Path $root 'tools/Kit.ps1')
foreach ($r in (Get-KitManifest $root | Where-Object source -eq 'Local')) {
    if ((Get-KitHash (Join-Path "$root/src/build" $r.target)) -ne $r.sha256) {throw 'Run src/Build.ps1 before packaging.'}
}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$tmp = $file+'.partial-'+[guid]::NewGuid().ToString('N')
$zip = [IO.Compression.ZipFile]::Open($tmp,[IO.Compression.ZipArchiveMode]::Create)
try {
    foreach($item in $items) {
        $src=Get-Item -LiteralPath (Join-Path $root $item)
        if ($src.Attributes -band [IO.FileAttributes]::ReparsePoint) {throw "Link in package: $item"}
        $null=[IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$src.FullName,$item)
    }
} finally {$zip.Dispose()}
$test=[IO.Compression.ZipFile]::OpenRead($tmp)
try {
    if ($test.Entries.Count -ne $items.Count -or (Compare-Object $items $test.Entries.FullName)) {throw 'Package entry mismatch'}
} finally {$test.Dispose()}
[IO.File]::Move($tmp,$file)
$hash=Get-KitHash $file
"$hash  $name" | Out-File -LiteralPath (Join-Path $dist 'SHA256SUMS') -Encoding ascii -NoClobber
Write-Host "$name  SHA256 $hash"
