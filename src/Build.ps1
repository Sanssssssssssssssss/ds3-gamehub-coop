# Run from a Visual Studio x64 Developer PowerShell.
$ErrorActionPreference = 'Stop'
$out = Join-Path $PSScriptRoot 'build'
$oldTemp = $env:TEMP
$oldTmp = $env:TMP
New-Item -ItemType Directory -Path $out -Force | Out-Null
Push-Location -LiteralPath $out
try {
    $env:TMP = $env:TEMP = $out
    if ((Get-Command cl.exe).Source -notmatch '\\x64\\cl\.exe$') {throw 'Select an x64 target compiler.'}
    cl.exe /nologo /O2 /W4 /EHsc /utf-8 /MT /std:c++17 /LD ..\SeamlessInit.cpp /link /Brepro /OUT:SeamlessInit.asi
    if ($LASTEXITCODE) { throw 'ASI build failed' }
    cl.exe /nologo /O2 /W4 /EHsc /utf-8 /MT /std:c++17 /DTEST_DXVK_LOG ..\StartGame.cpp /link /Brepro /SUBSYSTEM:WINDOWS /OUT:ds3sc_launcher.exe
    if ($LASTEXITCODE) { throw 'Starter build failed' }
    Get-FileHash -LiteralPath 'SeamlessInit.asi','ds3sc_launcher.exe' -Algorithm SHA256 |
        ForEach-Object { '{0}  {1}' -f $_.Hash,(Split-Path -Leaf $_.Path) } |
        Set-Content -LiteralPath 'SHA256SUMS' -Encoding Ascii
    & (Join-Path $PSScriptRoot 'Desktop\Build.ps1')
} finally {
    $env:TEMP = $oldTemp
    $env:TMP = $oldTmp
    Pop-Location
}
