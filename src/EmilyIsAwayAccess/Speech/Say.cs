using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace EmilyIsAwayAccess.Speech
{
    // Everything the mod says goes through here, so it is logged ("SAY:" lines in
    // BepInEx/LogOutput.log, used by tests) and kept in a short history.
    internal static class Say
    {
        public static readonly List<string> History = new List<string>();
        public static string Last = "";
        public static float LastTime;
        public static int Count;

        // interrupt = true cuts off whatever is being read (use for focus moves);
        // false queues behind it (chat lines, announcements).
        public static void Now(string text) { Speak(text, true); }
        public static void Queue(string text) { Speak(text, false); }

        public static void Speak(string text, bool interrupt)
        {
            text = Clean(text);
            if (string.IsNullOrEmpty(text)) return;
            Last = text;
            LastTime = UnityEngine.Time.realtimeSinceStartup;
            History.Add(text);
            if (History.Count > 500) History.RemoveAt(0);
            Count++;
            Plugin.Log.LogInfo("SAY" + (interrupt ? "!" : "") + ": " + text);
            Prism.Speak(text, interrupt);
        }

        // Ends text with a full stop unless it already ends in . ! ? or similar.
        public static string Sentence(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            char last = text[text.Length - 1];
            return ".!?:;)".IndexOf(last) >= 0 ? text : text + ".";
        }

        private static readonly Regex Spaces = new Regex(@"\s+");

        // Strips NGUI colour/format codes ([F20000] ... [-]) and squashes whitespace.
        public static string Clean(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            text = NGUIText.StripSymbols(text);
            return Spaces.Replace(text, " ").Trim();
        }
    }
}
