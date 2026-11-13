# Emily is Away Access

Emily is Away Access is a mod that makes Emily is Away, the instant-messenger story game by Kyle Seeley, playable with a screen reader from start to finish. It reads every chat message, the reply choices, what your character types (and erases), and the little captions like "emily will remember that". It makes the sign-in window, buddy icon settings, buddy list, profiles, taskbar and pop-ups work from the keyboard, and it describes all 126 buddy icons. If your screen reader has a braille display connected, everything the mod reads goes to braille too.

It works with NVDA, JAWS and other Windows screen readers, and falls back to Windows' built-in voices if no screen reader is running.

- Join the Discord to chat, get help or report problems: <https://discord.gg/KNDXhztGGK>
- Support shaysters on Ko-fi: <https://ko-fi.com/shaysters>

## Requirements

- Emily is Away for Windows, from Steam (<https://store.steampowered.com/app/417860/Emily_is_Away/>) or itch.io (<https://kyleseeley23.itch.io/emilyisaway>). Both are free.
- A screen reader such as NVDA or JAWS (optional; without one, the mod uses Windows' built-in speech).

## Installing

1. Close Emily is Away if it's running.
2. Download **EmilyIsAwayAccessInstaller.exe** from the [latest release](https://github.com/shaysters/emily-is-away-access/releases/latest).
3. Run it. It finds your Steam copy of Emily is Away by itself. If it can't, use the Browse button next to the game folder and choose the folder that contains `emily is away.exe`.
4. Choose **Install**. The installer also installs BepInEx, the mod loader the mod needs.
5. Start Emily is Away from Steam as usual.

When the game starts, a small window called **Emily Is Away Configuration** opens first, with the screen resolution, a Windowed checkbox, Play! and Quit. It's a normal Windows dialog, so your screen reader reads it. Press **Enter** to choose Play!. The mod says "Emily is Away Access" and its version, "loaded", and then reads the chapter menu.

If the installer won't start and mentions `VCRUNTIME140.dll`, install the [Microsoft Visual C++ Redistributable (x64)](https://aka.ms/vs/17/release/vc_redist.x64.exe) and try again.

### Copies from itch.io

The mod also supports the itch.io copy of Emily is Away. The installer finds Steam copies by itself; for the itch.io copy, use the Browse button and choose the folder you unzipped the game into (the one that contains `emily is away.exe`). If you use the itch app, the game is in a folder named after it inside `%APPDATA%\itch\apps` (typing `%APPDATA%` in File Explorer's address bar takes you to your AppData\Roaming folder).

The itch.io copy is version 1.1 of the game, from before the Steam version added the last twelve secret buddy icons (John Cena, Nyan Cat, Portal and the rest) and Steam achievements. Everything else, including the mod, works the same.

### Updating and uninstalling

Keep the installer. Run it again to update to the newest version, or to uninstall. Close the game first. The mod tells you on the chapter menu when an update is available.

### Installing by hand

If you'd rather not use the installer:

1. Install BepInEx 5.4.23.5 for **32-bit** Windows: download `BepInEx_win_x86_5.4.23.5.zip` from the [BepInEx releases](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.5) and extract it into the game folder.
2. Download **EmilyIsAwayAccess.zip** from the same release as the installer and extract it into the game folder too. Let it replace `BepInEx\config\BepInEx.cfg` if asked.

The game folder is the one that contains `emily is away.exe`. On a default Steam install that's:

```
C:\Program Files (x86)\Steam\steamapps\common\Emily is Away
```

The zip's `BepInEx.cfg` tells BepInEx to start from the game's loading screen. Without it BepInEx starts too late in this game and the mod never loads.

To uninstall a manual install, delete the `BepInEx\plugins\EmilyIsAwayAccess` folder and the files `EmilyIsAwayAccess-README.md` and `EmilyIsAwayAccess-CHANGELOG.md` from the game folder. To remove BepInEx as well, also delete the `BepInEx` folder, `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` and `changelog.txt`. The mod doesn't change any of the game's own files.

## Playing

The whole game is a chat with Emily on an old instant messenger, one chapter per year from 2002 to 2006.

- **Chat:** every message is read as it arrives ("emerly35: hi!"), along with sign-ons, away messages, "emerly35 is typing..." and the captions under the chat.
- **Replying:** you hear the three choices, for example "Reply with 1. hey. 2. hello. 3. howdy." Press 1, 2 or 3. Then press any keys to type the reply, one letter per key press, just like the game. Each word is read as it's typed. When your character erases something and writes something else, you hear "erased" and what was erased. When the message is finished you hear "Ready to send", then press **Enter**.
- **Sign-in (Chapter 1):** type your screen name and first name, or use the Random buttons. Each letter is read back as you type.
- **Buddy icons:** at the start of each chapter you pick a buddy icon. Each icon is read with its name and a short description of the picture. When the chat starts, you hear your icon and Emily's.
- **Secret icons:** Chapter 1's icon settings have a "?" tab of secret icons. You unlock them by signing in with special screen names, and many of them change parts of Chapter 1. The game gives no hints, but the mod can: turn on **Secret icon hints** in the settings.
- **Buddy list and profiles:** the buddy list and profiles are part of the story. Open the buddy list from the taskbar, and press Enter on a buddy to hear their profile and away message.

## Keys

| Key | Where | What it does |
|---|---|---|
| Up and Down, or Tab and Shift+Tab | Windows and menus | Move between the controls of the open window. |
| Home and End | Windows and menus | Jump to the first or last control. |
| Enter or Space | Windows and menus | Press the focused control. |
| 1, 2, 3 | Chat | Pick a reply (the game's own keys). |
| Any key | Chat | Type your reply, one letter per key press (the game's own keys). |
| Enter | Chat | Send your reply (the game's own key). |
| Page Up and Page Down | Everywhere | Read the previous or next chat line. |
| Ctrl+End | Everywhere | Read the latest chat line. |
| c | Chat | Repeat the reply choices. |
| r | Everywhere | Repeat the last thing the mod said. |
| i | Chat | Open your buddy's profile. |
| b | Chat | Describe your buddy icon and your buddy's icon. |
| m | Everywhere | Open or close the mod's settings. |
| Escape | Chat | The game's own prompt to log off and go back to the chapter menu. |

Notes:

- While a reply is being typed (from picking it until it's sent), every key types it and the mod's keys stay quiet. To use a mod key then, hold Ctrl: Ctrl+c, Ctrl+r, Ctrl+i, Ctrl+b and Ctrl+m work, and so do Ctrl with Up, Down and Home. The same goes while you're typing in a sign-in box. Page Up, Page Down and Ctrl+End always read back through the chat, and don't type a letter.
- In the chat window, when no reply is being typed, Up and Down move between the two taskbar buttons (buddy list and chat), and Enter presses one. Open the buddy list this way, then press Enter on a buddy to hear their profile. Only Emily can be chatted with; the other buddies have profiles and away messages but no chat, and offline buddies have nothing.
- Pop-up alerts read their message and start on Cancel, so pressing Enter by accident can't reset your progress.
- The chapter menu starts on your newest chapter. Choosing an older chapter asks first, because replaying it resets your progress to that chapter.

## Settings

Press **m** anywhere in the game, or **Ctrl+m** while you're typing (a reply or a sign-in box). Use Up and Down to move. Enter, Space, Left or Right turns a setting on or off. Escape or **m** closes the list. While the list is open the chat waits, so your keys don't type into your reply or pick a choice. Changes are saved immediately.

- **Read each word while typing** (on by default): read each word of your reply as it's typed.
- **Read the finished message before sending** (on by default): say "Ready to send" and the whole message. With this off, your message is read when it's sent instead.
- **Read erased text** (on by default): say what your character erases, including one-letter typo fixes.
- **Read when your buddy is typing** (on by default): read "emerly35 is typing..." and "is deleting...".
- **Put your Steam friends in the chapter 1 buddy list** (off by default): the game normally copies two of your real Steam friends into the 2002 buddy list with made-up profiles. The mod stops that unless you turn this on.
- **Secret icon hints, spoilers** (off by default): each locked secret icon says which icon it is, a word to put in your screen name to unlock it (spelled out), and whether it earns a Chapter 1 achievement. The screen name "password123" unlocks every icon at once.
- **Announce available updates** (on by default): when a newer version of the mod is out, say so on the chapter menu.

The game itself has no settings screen. Its only settings are in the configuration window before it starts.

## Troubleshooting

The mod's settings are in `BepInEx\config\EmilyIsAwayAccess-settings.txt` in the game folder, and its log is `BepInEx\LogOutput.log`. Everything the mod says is in the log on lines starting with `SAY`. If something goes wrong, include the log when you report it.

- **No speech at all:** make sure you pressed Play! in the configuration window, and that `BepInEx\config\BepInEx.cfg` is the one from the mod (reinstalling puts it back). If `BepInEx\LogOutput.log` doesn't exist, BepInEx didn't start: check that `winhttp.dll` is in the game folder.
- **Achievements:** new Steam achievements are announced, since Steam only shows them as a picture.

To report a problem or suggest something, open an issue on the [GitHub page](https://github.com/shaysters/emily-is-away-access/issues).

## Credits

This project was developed by [Shaysters](https://github.com/shaysters). A lot of the code, and the descriptions of the buddy icons, were written with Claude Code, Anthropic's AI coding assistant.

- Speech and braille through [Prism](https://github.com/ethindp/prism) by Ethin Probst, MPL-2.0.
- The installer is built with [Loadstone](https://github.com/bradjrenshaw/loadstone) by [Bradley Renshaw](https://github.com/bradjrenshaw).
- Mods are loaded by [BepInEx](https://github.com/BepInEx/BepInEx).

Emily is Away is made by Kyle Seeley. This mod isn't affiliated with or endorsed by Kyle Seeley.

## For developers

Build instructions and how the mod works are in [DEVELOPING.md](https://github.com/shaysters/emily-is-away-access/blob/main/DEVELOPING.md).
