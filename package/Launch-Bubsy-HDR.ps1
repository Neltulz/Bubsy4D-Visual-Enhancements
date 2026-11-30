$ErrorActionPreference = 'Stop'
$gameRoot = $PSScriptRoot
if (Get-Process -Name 'Bubsy 4D' -ErrorAction SilentlyContinue) {
    throw 'Close Bubsy 4D before using this launcher.'
}
foreach ($relative in @('Bubsy 4D.exe', 'winhttp.dll', 'doorstop_config.ini',
    'BepInEx/core/BepInEx.Unity.IL2CPP.dll', 'dotnet/coreclr.dll',
    'BepInEx/plugins/BubsyAF16x/BubsyAF16x.dll',
    'BepInEx/plugins/BubsyPausePortraitAA/BubsyPausePortraitAA.dll',
    'BepInEx/config/local.bubsy4d.af16x.cfg',
    'BepInEx/config/local.bubsy4d.pauseportraitaa.cfg',
    'dxgi.dll', 'OptiScaler.ini', 'ReShade64.dll', 'ReShade.ini',
    'renodx-unityengine.addon64')) {
    if (!(Test-Path -LiteralPath (Join-Path $gameRoot $relative))) {
        throw "Missing $relative. Extract the complete mod ZIP beside Bubsy 4D.exe first."
    }
}
$steamExe = (Get-ItemProperty 'HKCU:/Software/Valve/Steam').SteamExe
if (!$steamExe -or !(Test-Path -LiteralPath $steamExe)) {
    throw 'Steam was not found. Install Steam and run the game normally once first.'
}

function Set-ExistingValue([string]$Text, [string]$Key, [string]$Value) {
    $pattern = '(?m)^' + [regex]::Escape($Key) + '\s*=.*$'
    if ([regex]::Matches($Text, $pattern).Count -ne 1) {
        throw "Unexpected configuration for $Key. Restore the config from the mod ZIP."
    }
    return [regex]::Replace($Text, $pattern, ($Key + '=' + $Value))
}
function Save-Config([string]$Path, [string]$Text) {
    [IO.File]::WriteAllText($Path, $Text, [Text.UTF8Encoding]::new($false))
}

# One profile: DX11 HDR + AF16x + portrait supersampling.
$hdrPath = Join-Path $gameRoot 'ReShade.ini'
$hdr = [IO.File]::ReadAllText($hdrPath)
$hdr = Set-ExistingValue $hdr 'toneMapPeakNits' '550'
$hdr = Set-ExistingValue $hdr 'toneMapGameNits' '250'
$hdr = Set-ExistingValue $hdr 'toneMapUINits' '180'
$optiPath = Join-Path $gameRoot 'OptiScaler.ini'
$opti = Set-ExistingValue ([IO.File]::ReadAllText($optiPath)) 'LoadReshade' 'true'

$afPath = Join-Path $gameRoot 'BepInEx/config/local.bubsy4d.af16x.cfg'
$af = Set-ExistingValue ([IO.File]::ReadAllText($afPath)) 'Enabled' 'true'
$af = Set-ExistingValue $af 'Anisotropy' '16'
$portraitPath = Join-Path $gameRoot 'BepInEx/config/local.bubsy4d.pauseportraitaa.cfg'
$portrait = Set-ExistingValue ([IO.File]::ReadAllText($portraitPath)) 'Enabled' 'true'
$portrait = Set-ExistingValue $portrait 'ResolutionMultiplier' '3'

# Disable old test plugins only when updating an earlier experimental installation.
foreach ($name in @('local.bubsy4d.fsr4bridge.cfg', 'local.bubsy4d.fsrnativeaa.cfg')) {
    $path = Join-Path $gameRoot "BepInEx/config/$name"
    if (Test-Path -LiteralPath $path) {
        $text = Set-ExistingValue ([IO.File]::ReadAllText($path)) 'Enabled' 'false'
        Save-Config $path $text
    }
}
Save-Config $hdrPath $hdr
Save-Config $optiPath $opti
Save-Config $afPath $af
Save-Config $portraitPath $portrait
Write-Host 'Launching DX11 HDR: peak 550 / game white 250 / UI white 180 nits.'
Write-Host 'AF16x and portrait supersampling enabled. Windows HDR must be on.'
Start-Process -FilePath $steamExe -ArgumentList '-applaunch', '3237970', '-force-d3d11'
