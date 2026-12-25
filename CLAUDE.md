# KTC Display Options: shared working notes

Rules, context and current status for working on this mod from any machine. This file is the shared memory: keep it accurate and short. Never add personal data, credentials, local paths or save files.

## Workflow

1. **Start:** run `git status`, then `git pull` on `develop`. Read "Status" and "Next steps". If there are uncommitted changes, ask before touching them.
2. **Work on one machine at a time.** Before switching, push everything from the current one.
3. **Finish:** update "Status", "Next steps" and "Findings" below, then ask for approval to commit and push.

Record only what was checked. Name the system, game version and mod version, and keep "compiled" apart from "tested in the game".

## Rules

### Communication
- Reply in neutral Spanish, never voseo. Keep it short and start with the result.
- A message that starts with "duda" is only a question. Answer it without changing anything until the user says "continuemos".

### Git and versions
- `main` is production. Do not touch it until the first pull request, which will be 1.0.0.
- Work on `develop` with 0.x.y versions. Keep the version equal in `src/KtcDisplayOptions.csproj` and `src/Plugin.cs`, and update `CHANGELOG.md`.
- Commit and push only with the user's approval.
- Commit messages: one or two lines on what changed and at most one line on why. No Claude signature or session link.
- Use the user's personal GitHub account, not the work one. Do not run `git config`; ask the user to set the identity if it is missing.
- `dist/` is not versioned. `test-builds` is a temporary branch that only holds packages for testing. Never merge it.

### Code and files
- Code, file names and documentation in English.
- No comments that explain decisions or history, and no local paths in the code.
- Keep `README.md` and `nexus/` up to date with every visible change. The mod will be published on Nexus Mods.

### Safety
- Back up the save files before testing.
- Close the game before replacing the DLL.
- Ask before downloading or installing third-party builds, including modified BepInEx versions.
- Stop only processes you started, unless the user asks otherwise.

## Expected behavior

- VSync is on by default and follows the refresh rate of the monitor that shows the game.
- The FPS limit works only with VSync off. It goes from 60 to the maximum of the monitor and starts at that maximum.
- Both rows sit below Full Screen in the game's options menu, work with keyboard, mouse and gamepad, follow the game language and are saved.
- This mod stays separate from KTC Time Control and must work with or without it.

## Code map

| File | Purpose |
|---|---|
| `src/Plugin.cs` | Entry point for each backend |
| `src/DisplayController.cs` | Settings, and applying VSync and the limit |
| `src/OptionsRows.cs` | The two menu rows, cloned from Full Screen and Zoom |
| `src/FrameRate.cs` | Available limits and monitor maximum |
| `src/MacDisplay.cs` | Refresh rate and sync through the macOS API |
| `src/Labels.cs` | Translations |

Build commands are in `README.md`. `Backend=Mono` is the default and `Backend=IL2CPP` defines the `IL2CPP` symbol. Copy each DLL to `dist/mono` or `dist/il2cpp`.

## Findings

- Checked with game version 2.5.4, Steam build 27502081, Unity 6000.3.8f1. On Windows, the menu of that same build shows 2.5.5 (R26039).
- macOS and native Linux use Mono. Windows uses IL2CPP, and so does Proton because it runs the Windows version.
- On macOS, Unity reports 60 Hz and its VSync stays at 60 FPS on faster displays. The mod sets `displaySyncEnabled` on the Metal layer and uses the refresh rate as the target. Other systems use Unity's VSync.
- In windowed mode on a 240 Hz display, the Mac settled near 120 FPS. In full screen it reached 239.
- The assembly generators in the official BepInEx builds 793 and 794 failed to read the Windows version of the game. This was first seen by running them on a Mac. On 2026-12-25, both also failed when starting separate copies of the game on Windows: Cpp2IL stops at a property without a type, no `interop` is created and no plugin loads. Build 794 was the newest one that day. Cpp2IL fixed this in commit 6a34c3c (2026-12-20), after build 794, so a later official build may work.
- The 0.2.0 Windows DLL in `test-builds` was compiled against references made with build 793 after skipping the properties it could not read. On 2026-12-25 it was rebuilt on Windows with .NET SDK 10.0.405 against the real `BepInEx/interop` folder, without warnings. The rebuilt DLL loads next to Royal Regalia 3.18.0, and both rows work with the mouse.
- Windows 11, 2026-12-25: BepInEx be.793 is installed with `interop` generated and Royal Regalia loading. It is not the official package: 17 libraries in `core` differ and one is added, among them Cpp2IL, AsmResolver and Il2CppInterop (1.6.0 instead of 1.5.3). The BepInEx libraries themselves are identical. It is the build that Royal Regalia installs, `bepinex-be.793-ktc.1` from the public repository `abevol/KTC-ModDevLibs` (MIT): its manifest points there and the Cpp2IL and Il2CppInterop commits are by that author. The published ZIP matches the installed `core` file by file. In a clean copy of the game without Royal Regalia, the first start took about two minutes, the mod loaded without errors and both rows worked with the mouse. Its code has not been reviewed here, and its 794 version has not been tested. The public instructions link to it; do not include it in our package.
- On that system, all 211 type and member references of the 0.2.0 Windows test package resolve against the real `interop`. That DLL loads next to Royal Regalia 3.17.0, detects 240 FPS and logs no errors.
- Windows checks used simulated keyboard and mouse input and the FPS counter on screen, on the 2560x1600 240 Hz laptop display. In the paused menu, VSync held 240 and every limit (60, 75, 90, 120, 144, 165, 240) was met within 1 FPS, in a window and in full screen. Values survived a restart. Labels were correct in English, French, German, Italian and Japanese. Right after bringing the window to the front, VSync showed about 200 FPS; later menu samples held 240.
- The rebuilt DLL was also checked on an external 1920x1080 240 Hz display with a different Windows scale. The maximum stayed at 240, and every limit and VSync held in a window and in full screen. After a change, the FPS counter needs about 3 seconds to settle. With VSync during play, samples stayed between 235 and 240 for about 45 seconds on the external display in full screen and about 15 seconds on the laptop display in a window. Labels are correct in all 11 game languages.
- In IL2CPP code, use `GetComponent<RectTransform>()` instead of casting a `Transform`, and convert lambdas to Unity delegates with `ToUnity`.

## Status

Last update: 2026-12-25. Version 0.2.1, which only changes the plugin identifier to `onaaj.ktcdisplayoptions` and adds the MIT license. The Windows DLL was compiled, loads without errors, and kept the renamed settings file and its 165 FPS limit. The Mono DLL was compiled and passed the automated menu check on macOS in a separate copy of the game.

| System | Compiled | Tested in the game |
|---|---|---|
| macOS | Yes | Menu, all languages, limits, VSync at 120 Hz and the new settings file in 0.2.1, with simulated input. The user tested 0.1.0 in the real game |
| Windows | Yes | Menu, keyboard, mouse, gamepad (by the user), all languages, limits, VSync and saved settings in 0.2.0, on two 240 Hz displays |
| Linux, native | Yes | No |
| Linux, Proton | Same DLL as Windows | No |

Gamepad navigation is confirmed only on Windows. Version 0.2.1 is installed in the real game on macOS; the user has not confirmed it there yet.

## Next steps

**Order set by the user on 2026-12-25:** KTC Time Control on Windows goes first, in the `ktc-time-control` repository (see its `CLAUDE.md`). Linux checks for this mod come after that.

1. **Windows:** when an official BepInEx build newer than 794 appears, test it in a separate copy of the game. If it works, replace the link in `README.md` and `nexus/`.
   Also replace the package in `test-builds` with the rebuilt DLL if more testing needs it.
2. **Windows:** no checks pending for 0.2.0.
3. **Linux:** repeat the checks with the native version, then with Proton.
4. **macOS:** the user confirms 0.2.1 in the real game. Repeat the checks if shared code changed.
5. Delete `test-builds`, and prepare 1.0.0 and the Nexus page.
