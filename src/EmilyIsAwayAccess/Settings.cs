using System;
using System.Collections.Generic;
using System.IO;
using EmilyIsAwayAccess.Speech;
using HarmonyLib;
using UnityEngine;

namespace EmilyIsAwayAccess
{
    // Mod settings, changed in the in-game list (M) and saved quietly to a small file
    // next to the mod, so the game's own Reset (which wipes its saves) keeps them.
    internal static class Settings
    {
        public class Option
        {
            public string Key;
            public string Name;
            public bool Value;
        }

        public static readonly Option ReadWords = new Option { Key = "ReadWords", Name = "Read each word while typing", Value = true };
        public static readonly Option ReadReady = new Option { Key = "ReadReady", Name = "Read the finished message before sending", Value = true };
        public static readonly Option ReadErased = new Option { Key = "ReadErased", Name = "Read erased text", Value = true };
        public static readonly Option ReadBuddyTyping = new Option { Key = "ReadBuddyTyping", Name = "Read when your buddy is typing", Value = true };
        public static readonly Option SteamFriends = new Option { Key = "SteamFriends", Name = "Put your Steam friends in the chapter 1 buddy list", Value = false };
        public static readonly Option UpdateCheck = new Option { Key = "UpdateCheck", Name = "Announce available updates", Value = true };
        public static readonly Option SecretHints = new Option { Key = "SecretHints", Name = "Secret icon hints, spoilers", Value = false };

        public static readonly List<Option> All = new List<Option> { ReadWords, ReadReady, ReadErased, ReadBuddyTyping, SteamFriends, SecretHints, UpdateCheck };

        // BepInEx/config/EmilyIsAwayAccess-settings.txt: outside the mod's own folder, so
        // updating or reinstalling the mod keeps it.
        private static string FilePath => Path.Combine(BepInEx.Paths.ConfigPath, "EmilyIsAwayAccess-settings.txt");
        private static string OldFilePath => Path.Combine(Path.GetDirectoryName(typeof(Settings).Assembly.Location), "settings.txt");

        public static void Load()
        {
            try
            {
                if (!File.Exists(FilePath) && File.Exists(OldFilePath)) File.Copy(OldFilePath, FilePath);  // pre-1.0 location
                if (!File.Exists(FilePath)) return;
                foreach (string line in File.ReadAllLines(FilePath))
                {
                    string[] kv = line.Split('=');
                    if (kv.Length != 2) continue;
                    Option o = All.Find(x => x.Key == kv[0].Trim());
                    if (o != null) o.Value = kv[1].Trim() == "1";
                }
            }
            catch (Exception e) { Plugin.Log.LogWarning("Settings load: " + e.Message); }
        }

        public static void Save()
        {
            try
            {
                var lines = new List<string>();
                foreach (Option o in All) lines.Add(o.Key + "=" + (o.Value ? "1" : "0"));
                File.WriteAllLines(FilePath, lines.ToArray());
            }
            catch (Exception e) { Plugin.Log.LogWarning("Settings save: " + e.Message); }
        }
    }

    // The settings list. M opens it (Ctrl+M while typing); Up/Down move, Enter/Space/Left/Right switch an
    // option on or off, Escape or M closes. While it is open the game's own keys
    // (typing, 1-3, Enter, Escape) are paused so nothing happens in the chat.
    internal class SettingsMenu : MonoBehaviour
    {
        public static bool Open { get; private set; }
        private static int _closedFrame = -1;
        private int _index;
        private UIInput _savedInput;

        // True while open and on the frame it closed, so the closing key does nothing else.
        public static bool BlocksKeys => Open || _closedFrame == Time.frameCount;

        private void Update()
        {
            try
            {
                if (!Open)
                {
                    // m, or Ctrl+M while something is being typed (then m is a letter).
                    if (Input.GetKeyDown(KeyCode.M) && (Keys.Ctrl() || !Keys.Typing()) && !BlocksKeys) { Keys.UseKey(); Show(); }
                    return;
                }
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.M)) { Close(); return; }
                if (Input.GetKeyDown(KeyCode.DownArrow) || Navigator.TabDown()) Move(1);
                else if (Input.GetKeyDown(KeyCode.UpArrow)) Move(-1);
                else if (Input.GetKeyDown(KeyCode.Home)) { _index = 0; Read(); }
                else if (Input.GetKeyDown(KeyCode.End)) { _index = Settings.All.Count; Read(); }
                else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space)
                         || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow))
                    Toggle();
            }
            catch (Exception e) { Plugin.Log.LogError("SettingsMenu: " + e); }
        }

        public void Show()
        {
            Open = true;
            _index = 0;
            _savedInput = UIInput.selection;
            if (_savedInput != null) _savedInput.isSelected = false;
            Say.Now("Mod settings. " + Item(0));
        }

        public void Close()
        {
            Open = false;
            _closedFrame = Time.frameCount;
            Settings.Save();
            if (_savedInput != null) { _savedInput.isSelected = true; _savedInput = null; }
            Say.Now("Settings closed.");
        }

        private void Move(int step)
        {
            int count = Settings.All.Count + 1;  // + Close
            _index = (_index + step + count) % count;
            Read();
        }

        public void Toggle()
        {
            if (_index >= Settings.All.Count) { Close(); return; }
            Settings.Option o = Settings.All[_index];
            o.Value = !o.Value;
            Settings.Save();
            Say.Now(o.Value ? "On" : "Off");
        }

        private void Read() { Say.Now(Item(_index)); }

        private static string Item(int i)
        {
            if (i >= Settings.All.Count) return "Close";
            Settings.Option o = Settings.All[i];
            return o.Name + ", " + (o.Value ? "on" : "off");
        }

        // Test driver access.
        public void Select(int i) { _index = Mathf.Clamp(i, 0, Settings.All.Count); Read(); }
    }

    // Pause the game's key-driven coroutines (typing a reply, the 1-3 choice keys)
    // while the settings list is open, by not stepping them that frame.
    [HarmonyPatch]
    internal static class PauseGameKeysPatch
    {
        private static IEnumerable<System.Reflection.MethodBase> TargetMethods()
        {
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(DisplayManagerBehavior), nameof(DisplayManagerBehavior.WriteText)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(TextButtonsBehavior), nameof(TextButtonsBehavior.KeyboardListener)));
        }

        private static bool Prefix(ref bool __result)
        {
            // Also skip the frame when the mod used the key (or Ctrl was pressed on its own),
            // so a mod key doesn't type a letter of the reply too.
            if (!SettingsMenu.BlocksKeys && !Keys.ModUsedKeyThisFrame && !Keys.CtrlDownAlone()) return true;
            __result = true;  // still running; try again next frame
            return false;
        }
    }

    // Escape opens the game's quit prompt; not while settings are open.
    [HarmonyPatch(typeof(AlertQuitGameBehavior), nameof(AlertQuitGameBehavior.Update))]
    internal static class QuitKeyPatch
    {
        private static bool Prefix() { return !SettingsMenu.BlocksKeys; }
    }
}

namespace EmilyIsAwayAccess
{
    // Chapter 1 copies up to two of your real Steam friends into the 2002 buddy list
    // with made-up profiles. Off unless the setting is on.
    [HarmonyPatch(typeof(Chapter1ScriptBehavior), "AddSteamFriendsIfAvailable")]
    internal static class NoSteamFriendsPatch
    {
        private static bool Prefix() { return Settings.SteamFriends.Value; }
    }
}
