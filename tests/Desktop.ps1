# Windows PowerShell 5.1. Build a disposable copy pinned to inert fixtures.
[CmdletBinding()]
param([string]$Scratch = [IO.Path]::GetTempPath())
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$work = Join-Path $Scratch ('desktop test ' + [guid]::NewGuid().ToString('N').Substring(0,10))
$bin = "$work\src\build"
$parts = "$bin\parts"
$game = "$work\original"
Add-Type -AssemblyName PresentationFramework,PresentationCore,WindowsBase,System.Xaml,System.IO.Compression.FileSystem
function Assert-Desktop($pass, $note) { if (!$pass) { throw $note } }
function New-FixtureFile($path, $content) {
    $null = [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($path))
    [IO.File]::WriteAllText($path,$content)
}
$null = [IO.Directory]::CreateDirectory($parts)
foreach ($f in 'templates','tools','Test-Pair.ps1') {
    Copy-Item -LiteralPath "$repo\$f" -Destination $work -Recurse
}
Copy-Item -LiteralPath "$repo\src\Desktop" -Destination "$work\src" -Recurse
foreach ($f in 'ds3sc_launcher.exe','SeamlessInit.asi','SHA256SUMS') {
    Copy-Item -LiteralPath "$repo\src\build\$f" -Destination $bin
}
$rows = Import-Csv -LiteralPath "$repo\parts.csv"
foreach ($r in $rows) {
    $name = Split-Path $r.target -Leaf
    if ($r.source -eq 'Goldberg') { $name='steam_api64.dll' }
    $dest = "$work\fixtures\$($r.source)\$name"
    New-FixtureFile $dest ('fixture '+$r.target)
    $r.sha256 = (Get-FileHash -LiteralPath $dest).Hash
}
$rows | Export-Csv "$work\parts.csv" -Encoding ascii -NoTypeInformation
foreach ($g in 'Goldberg','Loader','Seamless','Bridge') {
    [IO.Compression.ZipFile]::CreateFromDirectory("$work\fixtures\$g","$parts\$g.zip")
}
$zip = [IO.Compression.ZipFile]::Open("$parts\Seamless.zip",'Update')
try {
    $null = $zip.CreateEntry('../escape.txt')
    $null = $zip.CreateEntry('dummy/extra.dll')
} finally { $zip.Dispose() }
$manifest=foreach ($line in Get-Content "$repo\templates\game-1.15.2.csv"){
    $name=($line -split ',')[0]
    New-FixtureFile "$game\$name" ("game "+$name)
    "$name,$((Get-Item -LiteralPath "$game\$name").Length),$((Get-FileHash -LiteralPath "$game\$name").Hash)"
}
$manifest | Set-Content "$work\templates\game-1.15.2.csv" -Encoding ascii
foreach ($f in 'old.asi','private.sl2','save\user.u25','sound\unrelated.fsb'){New-FixtureFile "$game\$f" 'private'}
& "$work\src\Desktop\Build.ps1"
$null = [Reflection.Assembly]::LoadFrom("$bin\DS3Coop.exe")
$type=[GameHubCoop.App].Assembly.GetType("GameHubCoop.GameCopy")
$flags=[Reflection.BindingFlags]'NonPublic,Static'
$lookup=$type.GetMethod('FindIn',$flags)
$vdf=Join-Path $work 'Steam\steamapps\libraryfolders.vdf'
New-FixtureFile $vdf ('"path" "'+$work.Replace('\','\\')+'"')
$found="$work\steamapps\common\DARK SOULS III\Game\DarkSoulsIII.exe"
New-FixtureFile $found 'fixture'
Assert-Desktop ($lookup.Invoke($null,[object[]]@("$work\Steam","$bin")) -eq $found) 'Second Steam library was missed'
$scan=$type.GetMethod('FindArchive',$flags)
Assert-Desktop ($scan.Invoke($null,[object[]]@("$parts")) -eq "$parts\Seamless.zip") 'Unique mod ZIP was missed'
Copy-Item "$parts\Seamless.zip" "$parts\Seamless-extra.zip"
Assert-Desktop ($scan.Invoke($null,[object[]]@("$parts")) -eq '') 'Ambiguous mod input must require a choice'
$app = [GameHubCoop.App]::new($true,$false)
$app.View.FindName('PC').Text = '10.0.0.10'
$app.View.FindName('Phone').Text = '10.0.0.11'
$app.View.FindName('Online').IsChecked = $false
$click = [Windows.RoutedEventArgs]::new([Windows.Controls.Button]::ClickEvent)
$context = [Threading.SynchronizationContext]::Current
# A headless PowerShell host does not install WPF's UI context as Application.Run does.
[Threading.SynchronizationContext]::SetSynchronizationContext([Windows.Threading.DispatcherSynchronizationContext]::new($app.View.Dispatcher))
try { $app.View.FindName('Make').RaiseEvent($click) }
finally { [Threading.SynchronizationContext]::SetSynchronizationContext($context) }
$deadline = [DateTime]::UtcNow.AddSeconds(20)
while ($app.View.FindName('Make').Content -eq 'Cancel' -and [DateTime]::UtcNow -lt $deadline) {
    $app.View.Dispatcher.Invoke([Windows.Threading.DispatcherPriority]::Background, [Action]{})
    Start-Sleep -Milliseconds 30
}
Assert-Desktop ($app.View.FindName('Make').Content -eq 'Done') ("UI: "+$app.View.FindName('Status').Text)
$first = $app.View.FindName('Folder').Text
$app.View.Close()
& "$work\Test-Pair.ps1" -Pair $first -RequireArchive
$again = [GameHubCoop.App]::new($true,$true)
try {
    Assert-Desktop ($again.View.FindName('Setup').Visibility -eq 'Collapsed' -and $again.View.FindName('Folder').Text -eq $first) 'Reopening should show the same pair'
    Assert-Desktop $again.View.FindName('ShowZip').IsEnabled 'Valid archive blocked'
    $backup = [IO.File]::ReadAllBytes("$first\Phone.zip")
    [IO.File]::WriteAllBytes("$first\Phone.zip",[IO.File]::ReadAllBytes("$parts\Loader.zip"))
    $again.View.FindName('Verify').RaiseEvent([Windows.RoutedEventArgs]::new([Windows.Controls.Button]::ClickEvent))
    Assert-Desktop (!$again.View.FindName('ShowZip').IsEnabled) 'Wrong transfer archive accepted'
    try {& "$work\Test-Pair.ps1" -Pair $first; throw 'Damaged archive passed'} catch {
        if ($_.Exception.Message -notmatch 'Phone\.zip') { throw }
    }
    [IO.File]::WriteAllBytes("$first\Phone.zip",$backup)
    $again.View.FindName('Verify').RaiseEvent([Windows.RoutedEventArgs]::new([Windows.Controls.Button]::ClickEvent))
    Assert-Desktop $again.View.FindName('ShowZip').IsEnabled 'Restored archive blocked'
    $pcDll = "$first\PC\Game\SeamlessCoop\ds3sc.dll"
    $dllBackup = [IO.File]::ReadAllBytes($pcDll)
    New-FixtureFile $pcDll 'wrong component'
    $again.View.FindName('Verify').RaiseEvent([Windows.RoutedEventArgs]::new([Windows.Controls.Button]::ClickEvent))
    Assert-Desktop ($again.View.FindName('Status').Text -match 'ds3sc.dll') 'Missing diagnostic for changed PC mod'
    [IO.File]::WriteAllBytes($pcDll,$dllBackup)
} finally { $again.View.Close() }
Assert-Desktop (!(Test-Path "$first\PC\Game\DarkSoulsIII.exe")) 'Unexpected game copy'
$base = @(Get-ChildItem $first -Recurse -File | Get-FileHash | Select-Object -ExpandProperty Hash)
$original = @(Get-ChildItem $game -Recurse -File | Get-FileHash | Select-Object -ExpandProperty Hash)
$job = [GameHubCoop.Pair]::new()
$job.Root=$bin; $job.Output="$bin\Pair-copy"
$job.Pc='10.0.0.10'; $job.Phone='10.0.0.11'
$job.GameExe="$game\DarkSoulsIII.exe"; $job.Mod="$parts\Seamless.zip"
$job.Expansions=$true
$null = $job.Create().GetAwaiter().GetResult()
& "$work\Test-Pair.ps1" -Pair $job.Output
$desktop = "$bin\Pair-copy\PC\Game"
$audio=($manifest | Where-Object {$_ -like 'sound/*.fsb,*'} | Select-Object -First 1) -split ','
Assert-Desktop ($audio[0] -and (Get-FileHash -LiteralPath "$desktop\$($audio[0])").Hash -eq $audio[2]) 'Missing audio'
Assert-Desktop (!(Test-Path "$desktop\sound\unrelated.fsb")) 'Unlisted media was copied'
Assert-Desktop ((Get-Content "$desktop\DLC2.bdt") -eq 'game DLC2.bdt') 'Missing expansion'
Assert-Desktop (!(Test-Path "$desktop\private.sl2") -and !(Test-Path "$desktop\old.asi")) 'Unrelated source file copied'
Assert-Desktop ((Get-Content "$desktop\SeamlessCoop\ds3sc_settings.ini" -Raw) -match 'mod_language_override = schinese') 'Chinese locale'
$phone = [IO.Compression.ZipFile]::OpenRead("$bin\Pair-copy\Phone.zip")
try {
    $names = $phone.Entries.FullName
    Assert-Desktop ($names -ccontains 'SeamlessInit.asi' -and $names -ccontains 'SeamlessCoop/ds3sc.dll') 'Android layout'
    Assert-Desktop (!($names -match '\\|(^Game/)|(^Phone/)|\.bdt$|DarkSoulsIII\.exe|extra|escape|\.sl2')) 'Unexpected archive content'
} finally { $phone.Dispose() }
function Assert-Refused($pattern) {
    try { $null = $job.Create().GetAwaiter().GetResult() } catch {
        if ($_.Exception.GetBaseException().Message -match $pattern) {return}
        throw
    }
    throw "Expected rejection: $pattern"
}
$job.English=$true
Assert-Refused 'new pair folder'
$job.Output="$bin\Pair-failure"
$job.Phone=$job.Pc
Assert-Refused 'two different'
$job.Phone='100.'+'64.0.1'
Assert-Refused 'mixed'
$job.Phone='10.0.0.11'
$job.Mod="$parts\Loader.zip"
Assert-Refused 'Seamless'
$job.Mod="$parts\Seamless.zip"
$bytes=[IO.File]::ReadAllBytes("$game\Data5.bdt")
$bytes[0]=$bytes[0] -bxor 1
[IO.File]::WriteAllBytes("$game\Data5.bdt",$bytes)
Assert-Refused 'Data5.bdt'
$bytes[0]=$bytes[0] -bxor 1
[IO.File]::WriteAllBytes("$game\Data5.bdt",$bytes)
$cancel=[Threading.CancellationTokenSource]::new()
$job.Cancel=$cancel.Token
$job.Progress=[Action[string]]{param($message) if ($message -like 'Copying PC*') { $cancel.Cancel() }}
try { $null = $job.Create().GetAwaiter().GetResult(); throw 'Cancelled job wrote output' } catch {
    if ($_.Exception.GetBaseException() -isnot [OperationCanceledException]) { throw }
}
$job.Cancel=[Threading.CancellationToken]::None
$job.Progress=[Action[string]]{param($message)}
$cancel.Dispose()
New-FixtureFile "$parts\Bridge.zip" 'invalid'
try { $null=$job.Create().GetAwaiter().GetResult();throw 'Invalid ZIP passed' } catch {
    if ($_.Exception.GetBaseException() -isnot [IO.InvalidDataException]) { throw }
}
Assert-Desktop (!(Test-Path "$bin\Pair-failure") -and !(Get-ChildItem -Path "$bin\Pair.partial-*")) 'Partial output'
Assert-Desktop (!(Compare-Object $original @(Get-ChildItem $game -Recurse -File | Get-FileHash | Select-Object -ExpandProperty Hash))) 'Original modified'
Assert-Desktop (!(Compare-Object $base @(Get-ChildItem $first -Recurse -File | Get-FileHash | Select-Object -ExpandProperty Hash))) 'Existing pair modified'
Write-Host 'Desktop UI, offline ZIP import, PC isolation and transfer layout passed.'
