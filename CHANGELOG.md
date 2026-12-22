# Changelog

## Moved to Emily is Away Hub

Emily is Away Access is now part of [Emily is Away Hub](https://github.com/shaysters/emily-is-away-hub), one mod for all three Emily is Away games. This mod's installer now installs Emily is Away Hub. This repository won't get any more updates.

## 1.0.2 (2026-11-12)

### Added

- The itch.io copy of Emily is Away (version 1.1, on an older Unity) is supported. The installer accepts it when you choose its folder with Browse.

### Changed

- The mod now applies its game hooks one group at a time, so a hook that can't apply on some copy of the game is skipped and the rest of the mod still works.
- The update check works on both copies: if the game can't reach GitHub itself, it asks Windows to.

## 1.0.1 (2026-11-07)

### Fixed

- From the chat window, pressing Enter on the taskbar's buddy list button did nothing, so you couldn't get to the buddy list to hear people's profiles and away messages. Enter now presses taskbar buttons whenever no reply is being typed; while one is, Enter still sends it and Ctrl+Enter presses the button.
- While a reply was being typed, the mod's letter keys (c, r, i, b, m) still did mod things and the arrow keys moved around the taskbar. Now every key just types the reply then, from picking it until it's sent, and the same in the sign-in boxes. Hold Ctrl to use a mod key while typing: Ctrl+c, Ctrl+r, Ctrl+i, Ctrl+b, Ctrl+m, and Ctrl with Up, Down and Home. A key the mod uses no longer also types a letter. Page Up, Page Down and Ctrl+End still read the chat at any time.

## 1.0 (2026-11-06)

The first release. Emily is Away can be played from start to finish with a screen reader: all five chapters, the ending, the secret icons and their achievements.

### Added

- Speech and braille through Prism: NVDA, JAWS and other screen readers, or Windows' own voices.
- Chat: every message, sign-on, away message, "is typing..." and caption is read as it appears. Page Up, Page Down and Ctrl+End read back through the chat.
- Replies: the three choices are read ("Reply with 1. ... 2. ... 3. ..."), and c repeats them. While you type, each word is read, anything your character erases is read as "erased ...", and the finished message is read before you press Enter.
- Keyboard use of every window: the chapter menu, sign-in, buddy icon settings, buddy list, profiles, taskbar and pop-up alerts. The sign-in boxes read back each letter.
- Pop-up alerts read their message and start on Cancel. The chapter menu starts on your newest chapter.
- Buddy icons: a name and a short picture description for all 126 icons, in the icon settings and when each chat starts. b repeats them.
- Secret icons: locked icons are listed, secret pages announce their page number, and unlocks are announced. An optional spoiler setting gives each locked icon a screen-name hint and says whether it earns an achievement.
- Profiles and away messages are read; i opens your buddy's profile in the chat.
- New Steam achievements are announced with their description. The John Cena scene's screen fade is described.
- Mod settings on m: read each word, read the finished message, read erased text, read "is typing", Steam friends in the buddy list, secret icon hints, and update announcements. The chat waits while the list is open.
- Update check: the chapter menu says when a newer version is out.
- An installer (Loadstone) that also installs BepInEx and the BepInEx settings this game needs.

### Changed

- The game's habit of copying two of your real Steam friends into the Chapter 1 buddy list is off unless you turn it on in the settings.
