# Developing Emily is Away Access

## Building

```bash
dotnet build src/EmilyIsAwayAccess -c Release
```

This builds against the game's own DLLs (set `-p:GameDir=...` if the game is elsewhere) and
copies the result into `BepInEx\plugins\EmilyIsAwayAccess` in the game folder. Skip the copy
with `-p:SkipDeploy=true`. The game and BepInEx 5 x86 must be installed for the references.

## Releasing

1. Set the version in `src/EmilyIsAwayAccess/Plugin.cs` and the `.csproj` (three parts, e.g.
   `1.0.0`; the mod says it without a trailing `.0`, "1.0"). Update `CHANGELOG.md` and write
   the release notes in `changes-latest.md`.
2. `powershell -ExecutionPolicy Bypass -File scripts\package-release.ps1` builds
   `dist\EmilyIsAwayAccess.zip`.
3. `gh release create v1.0.0 --draft --title "Emily is Away Access 1.0" --notes-file changes-latest.md dist/EmilyIsAwayAccess.zip`
4. `gh workflow run release.yml -f version=v1.0.0`. Loadstone's workflow builds
   `EmilyIsAwayAccessInstaller.exe`, writes `loadstone-release.json` and publishes the release.

The installer is [Loadstone](https://github.com/bradjrenshaw/loadstone). Its package files are
in `loadstone-packages/`: the game, BepInEx 5 (32-bit), and the mod, which installs the plugin
folder and `BepInEx/config/BepInEx.cfg`.

## Why the mod ships a BepInEx.cfg

Unity shows its "Emily Is Away Configuration" window before the game starts, and by the time
Play! is pressed `UnityEngine.CoreModule` is already loaded, so BepInEx's default entry point
(`Application`'s static constructor in CoreModule) is never patched ("loaded too early") and
the mod never starts. `game/BepInEx.cfg` sets the entry point to the game's own
`LoadingScreenBehavior` static constructor in `Assembly-CSharp.dll` instead.

## Engine facts

- Unity 2017.4.40, 32-bit, old Mono (.NET 2.0 Subset), NGUI interface. The mod targets net35.
- `prism.dll` is the 32-bit build. Old Mono can't `[DllImport]` it from the plugin folder, so
  `Speech/Prism.cs` loads it with `LoadLibraryW` and binds exports with `GetProcAddress`.
- All story text is in the five `ChapterNScriptBehavior` classes. Replies are strings where
  `<` is a backspace and `~` is where Enter sends.
- Saves are PlayerPrefs in the registry (`HKCU\Software\Kyle Seeley\Emily Is Away`).
- Steam achievements are only set when Steamworks is initialized, i.e. when started from Steam.

## How it works

- `ChatHooks.cs` — Harmony patches: chat lines, choices, captions, buddy status and away
  messages, profiles, buddy icons at chat start, secret icon unlocks and pages, Steam
  achievements, the John Cena screen fade.
- `Watcher.cs` — polls the reply being typed (words, erased text, "Ready to send"), "is
  typing...", instruction hints and the chapter title card.
- `Navigator.cs`, `Labels.cs` — keyboard access to the game's NGUI windows: finds visible
  `UIButton`/`UIInput` controls, orders them by window, reads labels, and clicks with
  `SendMessage("OnClick")`. Pop-ups take focus and return it when closed.
- `Icons.cs` — names and picture descriptions for every `BuddyIconType`, and the secret icon
  hint words (each one checked against the game's unlock rules).
- `Settings.cs` — the settings list on `m`, saved to `BepInEx/config/EmilyIsAwayAccess-settings.txt`;
  pauses the game's key-driven coroutines while open; blocks the Steam-friends buddy rows.
- `UpdateCheck.cs` — reads `loadstone-release.json` from the latest GitHub release.
- `Hotkeys.cs` — review and repeat keys.
- `Speech/` — the Prism wrapper and `Say`, which logs every line as `SAY:` in `BepInEx\LogOutput.log`.

## Building for both copies of the game

The Steam copy is Unity 2017.4; the itch.io copy is version 1.1 on Unity 4.6. One DLL serves both: it's
built against the itch.io copy's `UnityEngine.dll`, `UnityEngine.UI.dll` and `Assembly-CSharp.dll`
(Unity 2017 still answers for the old single `UnityEngine.dll`). Put those three files in `lib/unity-4.6`
(they're the game's and Unity's files, so they aren't in the repository), or pass `-p:EngineDir=<folder>`.
Things only the Steam version has (Steamworks, `EffectsBehavior`, the last twelve secret icons) are reached
by name or number, and `SafePatch` skips hooks whose target isn't there.
