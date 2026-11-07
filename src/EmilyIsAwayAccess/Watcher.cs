using System;
using EmilyIsAwayAccess.Speech;
using UnityEngine;

namespace EmilyIsAwayAccess
{
    // State for the "type your reply" mechanic. You pick a reply with 1, 2 or 3,
    // then every key press types one more letter of it; the game sometimes types
    // something, erases it and writes something else instead.
    internal static class Typing
    {
        // The message announced as ready to send, so the sent line can just say "Sent."
        public static string LastReady;
    }

    // Polls on-screen text that the game changes without a single method we can hook:
    // the reply being typed, "emily is typing...", instruction hints and the
    // chapter title card.
    internal class Watcher : MonoBehaviour
    {
        // Shared with Keys (is a reply being typed?). Found again after each scene load.
        private static DisplayManagerBehavior _dmb;
        private static ChatButtonsBehavior _buttons;
        public static DisplayManagerBehavior Dmb => _dmb;
        public static ChatButtonsBehavior Buttons => _buttons;
        private LoadingScreenBehavior _loading;

        private string _prevText = "";
        private string _erased = "";
        private bool _sendWasEnabled;
        private string _prevTypingLabel = "";
        private bool _instructionsShown;
        private bool _levelShown;
        private bool _messageShown;
        private float _nextFind;

        private void Update()
        {
            try
            {
                Find();
                WatchLoading();
                if (_dmb != null) WatchChat();
            }
            catch (Exception e)
            {
                Plugin.Log.LogError("Watcher: " + e);
                _dmb = null;
            }
        }

        private void Find()
        {
            if (Time.unscaledTime < _nextFind) return;
            _nextFind = Time.unscaledTime + 0.5f;
            if (_dmb == null) { _dmb = FindObjectOfType<DisplayManagerBehavior>(); _prevText = ""; _erased = ""; }
            if (_buttons == null) _buttons = FindObjectOfType<ChatButtonsBehavior>();
            if (_loading == null) _loading = FindObjectOfType<LoadingScreenBehavior>();
        }

        private void WatchLoading()
        {
            if (_loading == null) return;
            bool level = _loading.levelWidget != null && _loading.levelWidget.alpha > 0.5f;
            if (level && !_levelShown)
                Say.Now(Say.Clean(_loading.yearLabel.text) + ". " + Say.Clean(_loading.infoLabel.text));
            _levelShown = level;

            bool message = _loading.messageWidget != null && _loading.messageWidget.alpha > 0.5f;
            if (message && !_messageShown)
                Say.Queue(Nav.LabelsUnder(_loading.messageWidget.transform));
            _messageShown = message;
        }

        private void WatchChat()
        {
            // "emily is typing..." / "emily is deleting..."
            string typingLabel = Say.Clean(_dmb.typingLabel.text);
            if (typingLabel != _prevTypingLabel && typingLabel.Length > 0)
                { if (Settings.ReadBuddyTyping.Value) Say.Queue(typingLabel); }
            _prevTypingLabel = typingLabel;

            // "press keys to type the message" / "press enter to send the message"
            bool instructions = _dmb.instructionsLabel.alpha > 0.05f;
            if (instructions && !_instructionsShown)
                Say.Queue(Say.Clean(_dmb.instructionsLabel.text));
            _instructionsShown = instructions;

            WatchReply();
        }

        private void WatchReply()
        {
            string cur = _dmb.textWriter.ContentText ?? "";
            if (cur.EndsWith("|")) cur = cur.Substring(0, cur.Length - 1);

            if (cur != _prevText)
            {
                if (cur.Length > _prevText.Length && cur.StartsWith(_prevText))
                {
                    if (_erased.Length > 0) { if (Settings.ReadErased.Value) Say.Queue("erased " + _erased); _erased = ""; }
                    // Read each word as its space is typed.
                    for (int i = _prevText.Length; i < cur.Length; i++)
                        if (cur[i] == ' ' && Settings.ReadWords.Value) SpeakWordBefore(cur, i);
                }
                else if (cur.Length == _prevText.Length - 1 && _prevText.StartsWith(cur))
                {
                    _erased = _prevText[_prevText.Length - 1] + _erased;
                }
                else
                {
                    _erased = "";  // sent or cleared
                }
                _prevText = cur;
            }

            bool sendEnabled = _buttons != null && _buttons.sendButton != null && _buttons.sendButton.isEnabled;
            if (sendEnabled && !_sendWasEnabled && cur.Length > 0)
            {
                if (_erased.Length > 0) { if (Settings.ReadErased.Value) Say.Queue("erased " + _erased); _erased = ""; }
                if (Settings.ReadReady.Value)
                {
                    Typing.LastReady = Say.Clean(cur);
                    Say.Queue("Ready to send: " + Say.Sentence(Typing.LastReady) + " Press Enter.");
                }
            }
            _sendWasEnabled = sendEnabled;
        }

        private static void SpeakWordBefore(string text, int spaceIndex)
        {
            int start = text.LastIndexOf(' ', Math.Max(0, spaceIndex - 1));
            start = (start < 0 || start >= spaceIndex) ? 0 : start + 1;
            if (spaceIndex > start) Say.Queue(text.Substring(start, spaceIndex - start));
        }
    }
}
