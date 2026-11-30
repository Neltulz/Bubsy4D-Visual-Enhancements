param([Parameter(Mandatory = $true)][string]$GameDir)
$ErrorActionPreference = 'Stop'
$GameDir = (Resolve-Path -LiteralPath $GameDir).Path.TrimEnd('\', '/') + '/'
if (!(Test-Path -LiteralPath (Join-Path $GameDir 'BepInEx/interop/UnityEngine.CoreModule.dll'))) {
    throw 'Launch the installed game once with BepInEx to generate interop assemblies first.'
}
foreach ($mod in @('AF16xMod', 'PausePortraitAAMod')) {
    $project = Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot "$mod/src") -Filter '*.csproj' | Select-Object -First 1
    dotnet build $project.FullName -c Release --nologo "-p:GameDir=$GameDir"
    if ($LASTEXITCODE -ne 0) { throw "Build failed: $mod" }
}
Write-Host 'Both plugins built. See docs/DETAILS.md for output paths.'
