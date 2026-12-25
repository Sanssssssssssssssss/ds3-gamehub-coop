# Exercise the actual tools in a disposable project with synthetic dependencies.
param([string]$Scratch = [IO.Path]::GetTempPath())
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = Split-Path $PSScriptRoot -Parent
$work = Join-Path $Scratch ('kit-test-'+[guid]::NewGuid().ToString('N'))
function Assert-Result($pass,[string]$message) {if (!$pass) {throw $message}}
function Expect-Failure([scriptblock]$Run,[string]$pattern) {
    try {& $Run} catch {if ($_.Exception.Message -match $pattern) {return};throw}
    throw "Expected failure matching $pattern"
}
function Check-Launcher([string]$folder,[int]$code) {
    $p = Start-Process -WindowStyle Hidden -FilePath "$folder/ds3sc_launcher.exe" -WorkingDirectory $folder -ArgumentList '--check' -Wait -PassThru
    Assert-Result ($p.ExitCode -eq $code) 'Unexpected --check result'
}
$null = New-Item -ItemType Directory -Path $work,"$work/src/build","$work/input"
foreach ($item in 'Prepare.ps1','Test-Pair.ps1','templates','tools') {
    Copy-Item -LiteralPath (Join-Path $root $item) -Destination $work -Recurse
}
foreach ($item in 'ds3sc_launcher.exe','SeamlessInit.asi','SHA256SUMS') {
    Copy-Item -LiteralPath "$root/src/build/$item" -Destination "$work/src/build"
}
$inventory = Import-Csv -LiteralPath "$root/parts.csv"
foreach ($row in $inventory) {
    $name=Split-Path $row.target -Leaf
    if ($row.source -eq 'Goldberg') {$name='steam_api64.dll'}
    $inputFile=Join-Path "$work/input/$($row.source)" $name
    $null=[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($inputFile))
    [IO.File]::WriteAllText($inputFile,('INERT '+$row.target))
    $row.sha256 = (Get-FileHash -LiteralPath $inputFile).Hash
}
$inventory | Export-Csv -LiteralPath "$work/parts.csv" -NoTypeInformation -Encoding ascii
$prepare="$work/Prepare.ps1"
$opts=@{Parts="$work/input";PCAddress='10.0.0.10';PhoneAddress='10.0.0.11'}
& $prepare -Parts "$work/input" -CheckOnly
& $prepare @opts -OutputDirectory "$work/demo pair" -BothDlc
$pc="$work/demo pair/PC/Game"
$phone="$work/demo pair/Phone/Game"
$cfg="$phone/SeamlessCoop/ds3sc_settings.ini"
Assert-Result ((Get-Content -LiteralPath $cfg -Raw) -match 'mod_language_override = schinese') 'Chinese locale missing'
Assert-Result (([IO.File]::ReadAllText("$pc/steam_settings/custom_broadcasts.txt")) -eq $opts.PhoneAddress) 'Peer direction'
Assert-Result (([IO.File]::ReadAllText("$phone/steam_settings/custom_broadcasts.txt")) -eq $opts.PCAddress) 'Peer direction'
Assert-Result ((Get-Content "$phone/steam_settings/DLC.txt").Count -eq 2) 'Expansion profile'
$depots = "$phone/steam_settings/depots.txt"
$originalDepots = [IO.File]::ReadAllBytes($depots)
[IO.File]::WriteAllText($depots, "374321")
Expect-Failure {& "$work/Test-Pair.ps1" -Pair "$work/demo pair"} 'depots.txt|DLC profiles'
[IO.File]::WriteAllBytes($depots, $originalDepots)
Check-Launcher $phone 20
Assert-Result ((Get-Content "$phone/GameHub-check.txt" -Raw) -match 'Missing: DarkSoulsIII.exe') 'Missing game not reported'
[IO.File]::WriteAllText("$phone/DarkSoulsIII.exe",'INERT')
Check-Launcher $phone 0
Expect-Failure {& $prepare @opts -OutputDirectory "$work/demo pair"} 'new output directory'
Expect-Failure {& $prepare @opts -ExistingPC $pc -OutputDirectory "$work/bad" -BothDlc} 'already listed'
$opts.PhoneAddress='10.0.0.12'
Expect-Failure {& $prepare @opts -ExistingPC $pc -OutputDirectory "$work/bad"} 'Existing PC uses both expansions'
$pcFiles = @(Get-ChildItem $pc -File -Recurse | Get-FileHash | Select-Object -ExpandProperty Hash)
& $prepare @opts -ExistingPC $pc -OutputDirectory "$work/second" -BothDlc
Assert-Result (!(Test-Path "$work/second/PC")) 'Existing PC replaced'
Assert-Result (!(Compare-Object $pcFiles @(Get-ChildItem $pc -File -Recurse | Get-FileHash | Select-Object -ExpandProperty Hash))) 'Existing profile was changed'
$merged=Get-Content "$work/second/PC-network-only/Game/steam_settings/custom_broadcasts.txt"
Assert-Result (($merged -join ',') -eq '10.0.0.11,10.0.0.12') 'Missing or reordered peers'
$txt=[IO.File]::ReadAllText($cfg)
[IO.File]::WriteAllText($cfg,($txt -replace 'cooppassword = [a-z0-9]+','cooppassword = altered'))
Expect-Failure {& "$work/Test-Pair.ps1" -Pair "$work/demo pair"} 'passwords do not match'
[IO.File]::WriteAllText($cfg,$txt)
Copy-Item "$pc/LANProfile/settings/user_steam_id.txt" "$phone/LANProfile/settings/user_steam_id.txt" -Force
Expect-Failure {& "$work/Test-Pair.ps1" -Pair "$work/demo pair"} 'IDs must differ'
$opts.PhoneAddress='8.8.8.8'
Expect-Failure {& $prepare @opts -OutputDirectory "$work/bad"} 'private LAN'
$opts.PhoneAddress=$opts.PCAddress
Expect-Failure {& $prepare @opts -OutputDirectory "$work/bad"} 'different'
$opts.PhoneAddress='10.0.0.11'
Remove-Item -LiteralPath "$work/input/Seamless/schinese.json"
& $prepare @opts -OutputDirectory "$work/base"
Assert-Result ((Get-Content "$work/base/Phone/Game/SeamlessCoop/ds3sc_settings.ini" -Raw) -match 'mod_language_override = english') 'English fallback'
Assert-Result ((Get-Item "$work/base/PC/Game/steam_settings/DLC.txt").Length -eq 0) 'Base setup must have an empty DLC list'
[IO.File]::AppendAllText("$work/input/Seamless/ds3sc.dll",'modified')
Expect-Failure {& $prepare @opts -OutputDirectory "$work/bad"} 'Missing or mismatched'
Assert-Result (!(Test-Path "$work/bad")) 'An invalid setup created output'
Write-Host 'Offline integration tests passed.'
