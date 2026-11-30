# Details

The release ZIP contains only AF16x, portrait supersampling, the DX11 HDR configuration, and their runtime dependencies. It does not include an FSR plugin, frame generation, game binaries, saves, or the failed SMAA builds.

## What each part does

- **AF16x 1.0.0:** keeps Unity's anisotropic filtering at 16x for sharper textures viewed at an angle.
- **Portrait supersampling 1.0.0:** raises the separate pause-menu character texture from 1920×1080 to 5760×3240. It preserves the original texture format and yellow background. It uses no camera post-processing or SMAA overrides. Higher GPU/memory use; some animation aliasing may remain.
- **RenoDX + ReShade:** adds HDR output through the tested DX11 path. OptiScaler is retained only as the native loader for ReShade, matching the working installation. Its upscaling backends and the custom FSR bridges are not included. The loader may still report a spoofed NVIDIA GPU name; the physical GPU is unchanged.
- **BepInEx 6 BE 793:** loads the two custom Unity plugins. The console is disabled. The first launch can take longer while reference files are downloaded and generated.

## Brightness

The launcher selects **550-nit peak, 250-nit game white, and 180-nit UI white** every time. Peak controls highlights; game white controls ordinary scene brightness; UI white controls menus. These are the requested settings for a roughly 600-nit display, not a universal monitor calibration. To keep different values, change both `Launch-Bubsy-HDR.ps1` and `ReShade.ini` while the game is closed.

## Tested hardware

Windows 11; Radeon RX 9070 XT; Ryzen 7800X3D; 64 GB RAM; 850 W PSU; MSI motherboard. Specific PSU and motherboard models were not supplied. Game engine: Unity 6000.2.1f1, Windows x64 IL2CPP.

AF16x, the supersampled portrait with its normal background, and DX11 HDR were tested in-game. The reduction from 600 to 550 nits has not yet had an in-game check. Other systems and future game updates are unverified. HDR plus FSR and DX12 HDR are outside this package's supported setup.

## If something goes wrong

- Make sure the files are beside `Bubsy 4D.exe`, not inside another folder.
- Use `Launch-Bubsy-HDR.bat` with the game closed and Windows HDR enabled. Remove conflicting renderer options from Steam if you added them before. Native Unity HDR and other automatic HDR conversion layers should stay disabled for this profile.
- If other mods already use `winhttp.dll` or `dxgi.dll`, restore your backup before attempting a manual integration. Do not overwrite an unrelated proxy DLL blindly.
- The launcher turns off old FSR test configs when present. It does not remove other installed plugins. This package does not repair changes made by unrelated mods.
- Logs: `BepInEx/LogOutput.log`, `OptiScaler.log`, and `ReShade.log`.

## Remove

Close the game. Restore the files you backed up before installation. For a clean installation with no other mods, moving the supplied root `winhttp.dll` and `dxgi.dll` outside the game folder disables this package's loaders. Launch normally through Steam afterward. Do not remove shared loader files if you rely on them for other mods. The game files and saves are not patched by this package.

## Build the custom plugins

Install a .NET SDK that can build net6.0. Run the game once with BepInEx so it generates its local interop assemblies, then close it. From this repository:

```powershell
./Build.ps1 -GameDir 'D:/SteamLibrary/steamapps/common/Bubsy 4D'
```

Outputs: `AF16xMod/src/bin/Release/net6.0/BubsyAF16x.dll` and `PausePortraitAAMod/src/bin/Release/net6.0/BubsyPausePortraitAA.dll`. Copy them into the matching `package/BepInEx/plugins/` folders to update the release contents.

`package/` holds the ready-to-install layout. Large third-party DLLs are kept in the installation ZIP and ignored as loose Git files. To recreate that layout from a clone, extract the release ZIP into `package/`. Move the old ZIP outside `downloads/`, then run `./Build-Package.ps1` (requires 7-Zip). It generates a Windows-compatible ZIP and checksum manifest. No game launch or screen capture is used for package verification.

See [third-party credits](../THIRD_PARTY.md) for component origins and licenses. The root GPL-3.0 license covers this project's own code; third-party components retain their original licenses.
