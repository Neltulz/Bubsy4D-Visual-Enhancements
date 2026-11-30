$ErrorActionPreference = 'Stop'
$sevenZip = Join-Path $env:ProgramFiles '7-Zip/7z.exe'
if (!(Test-Path -LiteralPath $sevenZip)) { throw 'Install 7-Zip to build the release ZIP.' }
$package = Join-Path $PSScriptRoot 'package'
foreach ($relative in @('winhttp.dll', 'BepInEx/core/BepInEx.Unity.IL2CPP.dll',
    'dotnet/coreclr.dll', 'dxgi.dll', 'ReShade64.dll', 'renodx-unityengine.addon64',
    'BepInEx/plugins/BubsyAF16x/BubsyAF16x.dll',
    'BepInEx/plugins/BubsyPausePortraitAA/BubsyPausePortraitAA.dll')) {
    if (!(Test-Path -LiteralPath (Join-Path $package $relative))) {
        throw "Missing package/$relative. Extract the existing release ZIP into package/ first; third-party DLLs are not stored loose in Git."
    }
}
$destination = Join-Path $PSScriptRoot 'downloads'
New-Item -ItemType Directory -Path $destination -Force | Out-Null
$archive = Join-Path $destination 'Bubsy4D-Visual-Enhancements-DX11-HDR.zip'
if (Test-Path -LiteralPath $archive) { throw 'Move the old release ZIP elsewhere before rebuilding; refusing to append stale files.' }
$manifest = Get-ChildItem -LiteralPath $package -File -Recurse | Where-Object Name -ne 'FILES-SHA256.txt' | Sort-Object FullName | ForEach-Object {
    '{0}  {1}' -f (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash, $_.FullName.Substring($package.Length + 1).Replace('\', '/')
}
[IO.File]::WriteAllText((Join-Path $package 'FILES-SHA256.txt'), ($manifest -join "`r`n") + "`r`n", [Text.UTF8Encoding]::new($false))
Push-Location $package
try {
    & $sevenZip a -tzip -mx=9 -bso0 -bsp0 $archive '.\*'
    if ($LASTEXITCODE -ne 0) { throw 'ZIP creation failed.' }
} finally { Pop-Location }
& $sevenZip t -bso0 -bsp0 $archive
if ($LASTEXITCODE -ne 0) { throw 'ZIP integrity test failed.' }
if ((Get-Item -LiteralPath $archive).Length -ge 100MB) { throw 'ZIP exceeds the intended repository file size limit.' }
$hash = (Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash
[IO.File]::WriteAllText((Join-Path $destination 'SHA256SUMS.txt'), "$hash  $([IO.Path]::GetFileName($archive))`r`n", [Text.UTF8Encoding]::new($false))
Write-Host "Created and tested $archive"
