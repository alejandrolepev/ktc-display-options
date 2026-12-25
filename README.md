# KTC Display Options

Adds VSync and an FPS limit to the options menu of Kingdom Two Crowns.

![Options menu](nexus/images/options-fps-limit.png)

## Features

- Two new rows in the game's own options menu, with the same look, sounds and navigation.
- No 60 FPS lock from the first start: VSync follows the real refresh rate of the monitor, and the limit starts at its maximum.
- FPS limit from 60 up to what the monitor allows. For example, 60, 75, 90 and 120 on a 120 Hz display.
- On a Mac, displays above 60 Hz are recognized even though the game only sees 60 Hz. The mod follows the monitor that shows the game window.
- Labels follow the language selected in the game.
- Settings are saved between sessions.

## How to use

Open the menu, choose Options and change:

| Option | Effect |
|---|---|
| VSync | On by default. Synchronizes the game with the refresh rate of the monitor. Turn it off to use the FPS limit |
| FPS Limit | Highest frame rate while VSync is off. Starts at the maximum of the monitor. It is grayed out while VSync is on |

The limit is a ceiling. It cannot make the game reach a frame rate the computer cannot handle. With VSync off, some displays may show tearing, and higher frame rates use more battery. On displays above 120 Hz, the game may settle at 120 FPS when the computer cannot reach the full rate.

## Compatibility

| System | Status |
|---|---|
| macOS (Apple Silicon, through Rosetta) | Tested on game version 2.5.4 |
| Windows | Not tested yet |
| Linux | Not tested yet |

Works alongside KTC Time Control. This build is for the Mono version of the game. If the game folder contains `GameAssembly.dll` or `GameAssembly.so`, that copy uses IL2CPP and this build will not work.

## Installation on macOS

1. Install Rosetta if needed: `softwareupdate --install-rosetta`.
2. Download [BepInEx 6 build 793, Unity Mono, macOS x64](https://builds.bepinex.dev/projects/bepinex_be) and extract it into the game folder, next to `KingdomTwoCrowns.app`.
3. In `run_bepinex.sh`, set `executable_name="KingdomTwoCrowns.app"` and `archpreference="x86_64"`, then run `chmod +x run_bepinex.sh`.
4. Copy `KtcDisplayOptions.dll` into `BepInEx/plugins`.
5. In Steam, open Properties > Launch Options and enter the full path to the script, in quotes, followed by `%command%`:

```text
"/full/path/to/Kingdom Two Crowns/run_bepinex.sh" %command%
```

To uninstall, delete `BepInEx/plugins/KtcDisplayOptions.dll`.

## Settings file

The menu saves to `BepInEx/config/alejandrolepev.ktcdisplayoptions.cfg`.

| Setting | Default | Meaning |
|---|---|---|
| VSync | true | Synchronize the game with the refresh rate of the monitor |
| FpsLimit | 0 | Highest frame rate while VSync is off. 0 follows the maximum of the monitor |

## Build

Requires the .NET SDK and a copy of the game with BepInEx 6 installed.

```sh
dotnet build src/KtcDisplayOptions.csproj -c Release -p:GameDir="/path/to/Kingdom Two Crowns"
```

On macOS, `GameDir` defaults to the standard Steam folder.

## Changelog

See [CHANGELOG.md](CHANGELOG.md).
