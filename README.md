# DayLengthMod

A [MelonLoader](https://melonwiki.xyz/) mod for **The Long Dark** that extends the day length multiplier beyond the vanilla Custom mode cap of 4×.

## Features

- Adds a settings slider (via [ModSettings](https://github.com/STBlade/ModSettings)) to set the day length multiplier from **4× up to 10×** in 0.5× increments
- Fully localized in **15 languages**: English, Russian, French, German, Spanish, Portuguese (BR), Polish, Czech, Turkish, Italian, Dutch, Japanese, Korean, Chinese Simplified, Chinese Traditional
- Uses [Harmony](https://github.com/pardeike/Harmony) to patch `TimeOfDay.GetDayLengthScale()` at runtime — no game files modified

## Requirements

| Dependency | Version |
|---|---|
| The Long Dark | latest (Il2Cpp build) |
| MelonLoader | ≥ 0.6.x |
| [ModSettings](https://www.nexusmods.com/thelongdark/mods/111) | ≥ 1.9 |

## Installation

1. Install **MelonLoader** and **ModSettings** if you haven't already.
2. Download `DayLengthMod.dll` from the [latest release](../../releases/latest).
3. Drop it into `<TLD game folder>/Mods/`.
4. Launch the game — the setting appears under **Mods → Day Length**.

## Configuration

Open **Options → Mods → Day Length** in-game.

| Setting | Range | Default |
|---|---|---|
| Day Length Multiplier | 4.0× – 10.0× | 4.0× |

The multiplier is applied via `TimeOfDay.GetDayLengthScale()` and only takes effect in **Custom** experience mode.

## Building from source

```
dotnet build DayLengthMod.csproj --configuration Release
```

Or use the included `build.ps1` to build **and** copy the DLL directly into your game's `Mods/` folder.

> **Note:** `DayLengthMod.csproj` references assemblies from a local TLD installation at `E:\games\TheLongDark`. Adjust `<GameDir>` in the `.csproj` to match your own install path before building.

## License

MIT
