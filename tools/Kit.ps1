# Shared by Prepare.ps1 and Test-Pair.ps1. All paths in the external manifest are relative.
function Read-NodeAddress([string]$Value, [string]$Label) {
    if (!$Value) { throw "$Label needs a private IPv4 address" }
    $ip = [Net.IPAddress]::None
    $Value = $Value.Trim()
    if (![Net.IPAddress]::TryParse($Value,[ref]$ip) -or $ip.AddressFamily -ne 'InterNetwork' -or
        $ip.ToString() -cne $Value) { throw "$Label needs a dotted IPv4 address" }
    $b = $ip.GetAddressBytes()
    if (!(($b[0] -eq 100 -and $b[1] -ge 64 -and $b[1] -le 127) -or
        $b[0] -eq 10 -or ($b[0] -eq 192 -and $b[1] -eq 168) -or
        ($b[0] -eq 172 -and $b[1] -ge 16 -and $b[1] -le 31))) {
        throw 'Use the peer address on Tailscale or your private LAN'
    }
    return $ip.ToString()
}
function Get-KitPath([string]$Name) {
    return $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Name)
}
function Read-KitText([string]$Dir,[string]$Rel) {
    $file = Join-Path $Dir $Rel
    if (!(Test-Path -LiteralPath $file -PathType Leaf)) { throw "Missing $Rel" }
    return [IO.File]::ReadAllText($file).Trim()
}
function Get-KitHash([string]$File) {
    return (Get-FileHash -LiteralPath $File -Algorithm SHA256).Hash
}
function Get-KitExpansions([string]$Directory) {
    $depots = (Read-KitText $Directory 'steam_settings/depots.txt').Replace("`r`n","`n")
    $dlc = (Read-KitText $Directory 'steam_settings/DLC.txt').Replace("`r`n","`n")
    if ($depots -ceq '374321' -and !$dlc) { return $false }
    if ($depots -ceq "374321`n506970`n506971" -and $dlc -ceq "506970=Ashes of Ariandel`n506971=The Ringed City") { return $true }
    throw 'DLC.txt or depots.txt does not match a supported profile.'
}
function Get-Room([string]$Dir) {
    $cfg = Read-KitText $Dir 'SeamlessCoop/ds3sc_settings.ini'
    $match = [regex]::Matches($cfg,'(?m)^cooppassword[ \t]*=[ \t]*([A-Za-z0-9_-]+)[ \t]*\r?$')
    if ($match.Count -ne 1) { throw 'Expected one room password using letters, digits, _ or -' }
    return $match[0].Groups[1].Value
}
function Get-Player([string]$Dir) {
    $id = Read-KitText $Dir 'LANProfile/settings/user_steam_id.txt'
    if ($id -notmatch '^\d{17}$') {throw 'Missing or invalid local profile ID'}
    if ((Read-KitText $Dir 'LANProfile/settings/listen_port.txt') -ne '47584') {throw 'Expected LAN port 47584'}
    return $id
}
function Get-KitManifest([string]$Root) {
    $used = @{}
    $external = Import-Csv -LiteralPath (Join-Path $Root 'parts.csv')
    foreach ($r in $external) {
        if ($r.role -notin @('PC','Phone','Both') -or $r.target -notmatch '^[a-zA-Z0-9_-]+(/[a-zA-Z0-9_-]+)*\.(dll|json|exe)$' -or
            $r.sha256 -notmatch '^[A-Fa-f0-9]{64}$' -or $used.ContainsKey($r.target)) {throw 'Bad file inventory'}
        $used[$r.target] = $true
        $r
    }
    $build = Join-Path $Root 'src/build/SHA256SUMS'
    if (!(Test-Path -LiteralPath $build)) {throw 'Build the x64 components first with src/Build.ps1 or use the release ZIP'}
    $rows = @(Get-Content -LiteralPath $build)
    foreach ($name in 'SeamlessInit.asi','ds3sc_launcher.exe') {
        $found = @($rows | Where-Object {$_ -match ('^[0-9a-f]{64}  '+[regex]::Escape($name)+'$')})
        if ($found.Count -ne 1) {throw "Missing build checksum for $name"}
        [pscustomobject]@{role='Phone';target=$name;source='Local';sha256=$found[0].Substring(0,64)}
    }
}
