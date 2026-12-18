# MinimalQoL

A small quality of life mod for Hollow Knight: Silksong, built with BepInEx 5 and HarmonyX.

## Additions

- **Always-on Compass**: shows your position on the map without equipping it, once unlocked.
- **Always-on Magnetite Brooch**: attracts rosaries without equipping it, once unlocked.
- **Free sprint**: Silkspeed Anklets do not consume silk.
- **Free Needolin**: playing the Needolin does not consume silk.
- **Free Clawline**: Clawline does not consume silk.
- **Extra save slots**: slots 5 to 8, in the same save selection screen. Move right from slot 4, and left from slot 5 to go back.
- **Kept version backups**: the game no longer deletes the per-version save backups (`userN_<version>.dat`).

## Options

Change them in game through [ModMenu](https://thunderstore.io/c/hollow-knight-silksong/p/silksong_modding/ModMenu/), or in `BepInEx/config/io.github.aderfi.minimalqol.cfg`.

| Option | Default |
| --- | --- |
| `AlwaysCompass` | on |
| `AlwaysMagnet` | on |
| `FreeSprint` | on |
| `FreeNeedolin` | on |
| `FreeClawline` | on |
| `DebugSilk` (logs every silk consumption) | off |

The extra save slots and the kept version backups are always active.

## Building

Run `dotnet build`. To also copy the mod to your game, create `SilksongPath.props` with `dotnet new silksongpath` and set your game folder in it.
