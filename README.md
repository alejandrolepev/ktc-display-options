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
| Windows | Tested on game version 2.5.5 with keyboard, mouse and gamepad |
| Linux, native version | Tested on game version 2.5.5 with keyboard. Starting it through Steam is not tested yet |
| Linux, Proton | Tested with Proton 11 on game version 2.5.5 with keyboard, mouse and gamepad |

With Proton, VSync may run slightly above the refresh rate of the monitor. For an exact ceiling, use the FPS limit.

Works alongside KTC Time Control. There are two builds with the same options:

| Build | Use it on |
|---|---|
| `mono` | macOS and native Linux |
| `il2cpp` | Windows and Proton. The game folder contains `GameAssembly.dll` |

Each release package contains the right build for the system in its name. Extract it into the game folder instead of copying the DLL.

## Installation on macOS

1. Install Rosetta if needed: `softwareupdate --install-rosetta`.
2. Download [BepInEx 6 build 793, Unity Mono, macOS x64](https://builds.bepinex.dev/projects/bepinex_be) and extract it into the game folder, next to `KingdomTwoCrowns.app`.
3. In `run_bepinex.sh`, set `executable_name="KingdomTwoCrowns.app"` and `archpreference="x86_64"`, then run `chmod +x run_bepinex.sh`.
4. Copy the `mono` build of `KtcDisplayOptions.dll` into `BepInEx/plugins`.
5. In Steam, open Properties > Launch Options and enter the full path to the script, in quotes, followed by `%command%`:

```text
"/full/path/to/Kingdom Two Crowns/run_bepinex.sh" %command%
```

## Installation on native Linux

1. Download [BepInEx 6 build 793, Unity Mono, Linux x64](https://builds.bepinex.dev/projects/bepinex_be) and extract it into the game folder, next to `KingdomTwoCrowns.x86`.
2. In `run_bepinex.sh`, which comes with BepInEx, set `executable_name="KingdomTwoCrowns.x86"`, then run `chmod +x run_bepinex.sh`.
3. Copy the `mono` build of `KtcDisplayOptions.dll` into `BepInEx/plugins`.
4. In Steam, open Properties > Launch Options and enter `./run_bepinex.sh %command%`. Steam then runs the script every time the game starts, which loads BepInEx and the mods.

On laptops with two graphics cards, the native version may use the integrated one. To use an NVIDIA card, enter this instead:

```text
__NV_PRIME_RENDER_OFFLOAD=1 __GLX_VENDOR_LIBRARY_NAME=nvidia ./run_bepinex.sh %command%
```

## Installation on Linux with Proton

1. In Steam, open Properties > Compatibility and choose a Proton version. Steam downloads the Windows version of the game.
2. Follow the Windows steps below to install BepInEx and the `il2cpp` build of `KtcDisplayOptions.dll`.
3. In Steam, open Properties > Launch Options and enter the line below. Without it, no mod loads.

```text
WINEDLLOVERRIDES="winhttp=n,b" %command%
```

## Installation on Windows

The official BepInEx builds 793 and 794 cannot read the current game version, so no mod loads with them. Until a newer official build works, use the unofficial version patched for this game by abevol. If that version is already installed, skip steps 1 and 2.

1. Download [BepInEx 6 build 793 KTC Fix, Windows x64](https://github.com/abevol/KTC-ModDevLibs/releases/tag/bepinex-be.793-ktc.1).
2. If another BepInEx is installed, delete `BepInEx/core` and `BepInEx/interop`. Then extract the file into the game folder, next to `KingdomTwoCrowns.exe`.
3. Copy the `il2cpp` build of `KtcDisplayOptions.dll` into `BepInEx/plugins`.
4. Start the game from Steam. The first start takes longer while BepInEx prepares its files.

## Uninstall

Delete `BepInEx/plugins/KtcDisplayOptions.dll`.

## Settings file

The menu saves to `BepInEx/config/onaaj.ktcdisplayoptions.cfg`.

| Setting | Default | Meaning |
|---|---|---|
| VSync | true | Synchronize the game with the refresh rate of the monitor |
| FpsLimit | 0 | Highest frame rate while VSync is off. 0 follows the maximum of the monitor |

## Build

Requires the .NET SDK and a copy of the game with BepInEx 6 installed.

```sh
dotnet build src/KtcDisplayOptions.csproj -c Release -p:GameDir="/path/to/Kingdom Two Crowns"
dotnet build src/KtcDisplayOptions.csproj -c Release -p:Backend=IL2CPP -p:GameDir="/path/to/Kingdom Two Crowns"
```

The IL2CPP build needs the `BepInEx/interop` folder, which BepInEx creates the first time the game starts.

On macOS, `GameDir` defaults to the standard Steam folder.

## Changelog

See [CHANGELOG.md](CHANGELOG.md).

## License

[MIT](LICENSE)
