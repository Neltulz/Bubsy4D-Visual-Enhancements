# Third-party components

AF16x, portrait supersampling and the launcher are this project's code. The HDR implementation is RenoDX, loaded through ReShade. Credit for those components belongs to their authors. The existing repository GPL-3.0 license is preserved; third-party components retain their own licenses.

| Component | Included version | Upstream / source | License text |
|---|---|---|---|
| BepInEx Unity IL2CPP x64 | 6.0.0-be.793 + dbc82f0 | [Project](https://github.com/BepInEx/BepInEx), [source revision](https://github.com/BepInEx/BepInEx/tree/dbc82f0) | [LGPL-2.1](licenses/BepInEx-LICENSE.txt) |
| OptiScaler (ReShade loader only) | 0.9.5 | [Release and source](https://github.com/optiscaler/OptiScaler/tree/v0.9.5) | [GPL-3.0](licenses/OptiScaler-LICENSE.txt) |
| ReShade with full add-on support | 6.8.0 | [Source](https://github.com/crosire/reshade/tree/v6.8.0), [download](https://reshade.me/) | [BSD license](licenses/ReShade-LICENSE.txt) |
| RenoDX Unity Engine add-on | 0.2026.1127.1703 | [Unity add-on source](https://github.com/notvoosh/renodx/tree/main/src/games/unityengine), [download](https://notvoosh.github.io/renodx/renodx-unityengine.addon64) | [MIT](licenses/RenoDX-LICENSE.txt) |

The BepInEx download includes its .NET runtime, Doorstop and other dependencies. OptiScaler's bundled `fakenvapi.dll` and config are retained for consistency with the tested loader setup. Original license notices supplied with OptiScaler are also preserved in [licenses/OptiScaler](licenses/OptiScaler). Unused upscaling and frame-generation DLLs are not included.

Original download hashes (SHA256):

```text
BepInEx ZIP: 5B63D7D0E92A2448CCD13B738FF95FF1CC1026C6D718555D4DF8E6C824953AC4
OptiScaler 7z: 77E3ED76BED04E1FB32BACB5A72799FF172F3DA22ED5231C0CF3E84FE6761662
ReShade64.dll: 0CEE63F9C9F13F3AC909C5B4903F4DBB4B719A7AB3B4F13B0DEAF83C814B94F7
RenoDX add-on: 983BDAB3C536A14C5DFA6EABBA6EF46D7B88F2FED569C8A254CA5E4F20FF14A3
```

The release's `FILES-SHA256.txt` records the included files. The ZIP's checksum is in `downloads/SHA256SUMS.txt`. No game binaries or generated game assemblies are redistributed.
