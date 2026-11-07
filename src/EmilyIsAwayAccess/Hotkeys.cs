using System;
using EmilyIsAwayAccess.Speech;
using UnityEngine;

namespace EmilyIsAwayAccess
{
    // Mod keys. While typing a reply, every key types a letter in the game, which
    // is harmless: the reply is already decided and it never sends without Enter.
    //   Page Up / Page Down   read the previous / next chat line
    //   Ctrl+End              jump to the latest chat line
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
                if (Input.GetKeyDown(KeyCode.PageUp)) Review(-1);
                else if (Input.GetKeyDown(KeyCode.PageDown)) Review(1);
                else if (Input.GetKeyDown(KeyCode.End) && Ctrl()) Review(int.MaxValue);
                else if (Input.GetKeyDown(KeyCode.C) && !TypingIntoBox())
                    Say.Now(Chat.Choices.Length > 0 ? Chat.Choices : "No choices right now.");
                else if (Input.GetKeyDown(KeyCode.R) && !TypingIntoBox())
                    Say.Now(Say.Last);
                else if (Input.GetKeyDown(KeyCode.I) && Navigator.ChatHasFocus)
                    FindObjectOfType<ChatButtonsBehavior>()?.DidPressInfoBButton();
                else if (Input.GetKeyDown(KeyCode.B) && !TypingIntoBox())
                    Say.Now(BuddyIconsPatch.Text.Length > 0 ? BuddyIconsPatch.Text : "No chat open yet.");
            }
            catch (Exception e) { Plugin.Log.LogError("Hotkeys: " + e); }
        }

        private static bool Ctrl() { return Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl); }

        private static bool TypingIntoBox() { return UIInput.selection != null; }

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
