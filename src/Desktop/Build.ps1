# Use the .NET Framework compiler and WPF that ship with 64-bit Windows.
$ErrorActionPreference = 'Stop'
$src = Split-Path $PSScriptRoot -Parent
$root = Split-Path $src -Parent
$out = Join-Path $src 'build'
$fw = Join-Path $env:SystemRoot 'Microsoft.NET\Framework64\v4.0.30319'
$refs = @('WPF\WindowsBase.dll','WPF\PresentationCore.dll','WPF\PresentationFramework.dll',
          'System.Xaml.dll','System.IO.Compression.dll','System.IO.Compression.FileSystem.dll','System.Net.Http.dll')
$opt = @('/nologo','/target:winexe','/platform:x64','/optimize+','/warnaserror+','/utf8output','/codepage:65001',"/out:$out\DS3Coop.exe")
$opt += $refs | ForEach-Object {"/reference:$fw\$_"}
$opt += @("$root\parts.csv","$root\templates\settings.ini","$root\templates\game-1.15.2.csv","$root\templates\steam_interfaces.txt",
          "$out\ds3sc_launcher.exe","$out\SeamlessInit.asi","$PSScriptRoot\Main.xaml") |
    ForEach-Object {"/resource:$_,$([IO.Path]::GetFileName($_))"}
$opt += @('App.cs','Pair.cs','Components.cs','GameCopy.cs') | ForEach-Object {Join-Path $PSScriptRoot $_}
& "$fw\csc.exe" @opt
if ($LASTEXITCODE) {throw 'Desktop build failed'}
