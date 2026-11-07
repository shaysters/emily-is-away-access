using System;
using EmilyIsAwayAccess.Speech;
using UnityEngine;

namespace EmilyIsAwayAccess
{
    // When keys belong to typing, and which keys the mod used this frame.
    internal static class Keys
    {
        private static int _usedFrame = -1;

        // The mod acted on a key this frame, so the game shouldn't also type a letter with it.
        public static void UseKey() { _usedFrame = Time.frameCount; }
        public static bool ModUsedKeyThisFrame => _usedFrame == Time.frameCount;

        public static bool Ctrl() { return Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl); }

        // A Ctrl key pressed on its own: the game would count it as a typing key press.
        public static bool CtrlDownAlone()
        {
            return Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl);
        }

        // Typing in a sign-in box.
        public static bool TypingIntoBox() { return UIInput.selection != null; }

        // A chosen reply is being typed out, or is ready and waiting for Enter.
        public static bool TypingReply()
        {
            DisplayManagerBehavior dmb = Watcher.Dmb;
            if (dmb == null || !dmb.IsShowing) return false;
            ChatButtonsBehavior buttons = Watcher.Buttons;
            return dmb.textWriter.CanTapToType || (buttons != null && buttons.sendButton != null && buttons.sendButton.isEnabled);
        }

        // Anything being typed: every key belongs to the typing then.
        public static bool Typing() { return TypingIntoBox() || TypingReply(); }
    }

    // Mod keys. While something is being typed (a reply, from picking it until it's sent,
    // or a sign-in box), every key types and the mod's letter keys stay quiet; hold Ctrl
    // to use them then. A key the mod uses doesn't also type a letter of the reply.
    //   Page Up / Page Down   read the previous / next chat line (always)
    //   Ctrl+End              jump to the latest chat line (always)
    //   C                     repeat the three reply choices
    //   R                     repeat the last thing said
    //   I                     open your buddy's profile (in the chat window)
    //   B                     describe your buddy icon and your buddy's icon
    internal class Hotkeys : MonoBehaviour
    {
        private void Update()
        {
            try
            {
                if (SettingsMenu.BlocksKeys) return;
                bool used = true;
                if (Input.GetKeyDown(KeyCode.PageUp)) Review(-1);
                else if (Input.GetKeyDown(KeyCode.PageDown)) Review(1);
                else if (Input.GetKeyDown(KeyCode.End) && Keys.Ctrl()) Review(int.MaxValue);
                else used = false;
                if (used) { Keys.UseKey(); return; }

                // Letter keys: on their own only when nothing is being typed; with Ctrl always.
                if (Keys.Typing() && !Keys.Ctrl()) return;
                used = true;
                if (Input.GetKeyDown(KeyCode.C))
                    Say.Now(Chat.Choices.Length > 0 ? Chat.Choices : "No choices right now.");
                else if (Input.GetKeyDown(KeyCode.R))
                    Say.Now(Say.Last);
                else if (Input.GetKeyDown(KeyCode.I) && Navigator.ChatHasFocus)
                    FindObjectOfType<ChatButtonsBehavior>()?.DidPressInfoBButton();
                else if (Input.GetKeyDown(KeyCode.B))
                    Say.Now(BuddyIconsPatch.Text.Length > 0 ? BuddyIconsPatch.Text : "No chat open yet.");
                else used = false;
                if (used) Keys.UseKey();
            }
            catch (Exception e) { Plugin.Log.LogError("Hotkeys: " + e); }
        }

        private static void Review(int step)
        {
            if (Chat.Log.Count == 0) { Say.Now("No chat yet."); return; }
            int i = step == int.MaxValue ? Chat.Log.Count - 1 : Chat.ReviewIndex + step;
            if (i < 0) { i = 0; Say.Now("Top. " + Chat.Log[i]); Chat.ReviewIndex = i; return; }
            if (i >= Chat.Log.Count) { i = Chat.Log.Count - 1; Say.Now("Bottom. " + Chat.Log[i]); Chat.ReviewIndex = i; return; }
            Chat.ReviewIndex = i;
            Say.Now(Chat.Log[i]);
        }
    }
}
