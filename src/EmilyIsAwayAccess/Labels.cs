using System.Collections.Generic;
using UnityEngine;

namespace EmilyIsAwayAccess
{
    // Names for controls that are only a picture (minimize, close, arrows ...) and
    // for the game's windows. Filled in from the scene dumps in the BepInEx log.
    // Keys are "Parent/Name" or just "Name".
    internal static class Labels
    {
        // Used instead of any text found on the control.
        private static readonly Dictionary<string, string> Fixed = new Dictionary<string, string>
        {
            { "Minimize Button", "Minimize" },
            { "Close Button", "Close" },
            { "ScreenNameContainer/RandomizeLabel", "Random screen name" },
            { "NameContainer/RandomizeLabel", "Random first name" },
            { "Sign In Button", "Sign in" },
            { "Arrow Container/LeftButton", "Previous page" },
            { "Arrow Container/RightButton", "Next page" },
        };

        // Controls in these containers are read after the rest of their window,
        // so e.g. the page arrows come after all the icons, then Back and OK.
        private static readonly Dictionary<string, int> Groups = new Dictionary<string, int>
        {
            { "Arrow Container", 1 },
            { "Button Container", 2 },
        };

        public static int SortGroup(GameObject go)
        {
            Transform p = go.transform.parent;
            return p != null && Groups.TryGetValue(p.name, out int g) ? g : 0;
        }

        // Used only when the control has no text of its own (also text boxes).
        private static readonly Dictionary<string, string> Fallback = new Dictionary<string, string>
        {
            { "ScreenNameContainer/InputLabel", "Screen name" },
            { "NameContainer/InputLabel", "First name" },
        };

        private static readonly Dictionary<string, string> Windows = new Dictionary<string, string>
        {
            { "MenuPanel", "Emily is Away. Choose a chapter" },
            { "SignInWindow", "Sign in" },
            { "TaskBar", "Taskbar" },
            { "BuddyInfo", "Profile" },
        };

        // Where focus lands when a window opens.
        private static readonly string[] PreferredStart = { "CancelButton", "UserEntry", "InputLabel", "IconButton", "Row" };

        private static bool Lookup(Dictionary<string, string> map, GameObject go, out string label)
        {
            Transform p = go.transform.parent;
            if (p != null && map.TryGetValue(p.name + "/" + go.name, out label)) return true;
            return map.TryGetValue(go.name, out label);
        }

        public static bool TryFixed(GameObject go, out string label) { return Lookup(Fixed, go, out label); }

        public static string For(GameObject go)
        {
            if (Lookup(Fallback, go, out string label)) return label;
            return Nav.Humanize(go.name);
        }

        public static bool IsPreferredStart(GameObject go)
        {
            foreach (string s in PreferredStart)
                if (go.name.StartsWith(s)) return true;
            return false;
        }

        public static string Window(UIPanel panel)
        {
            for (Transform t = panel.transform; t != null; t = t.parent)
                if (Windows.TryGetValue(t.name, out string name)) return name;
            // Most windows have a title bar label.
            for (Transform t = panel.transform; t != null; t = t.parent)
            {
                Transform header = t.Find("HeaderLabel");
                UILabel label = header != null ? header.GetComponent<UILabel>() : null;
                if (label != null && Speech.Say.Clean(label.text).Length > 0) return Speech.Say.Clean(label.text);
            }
            return Nav.Humanize(panel.name);
        }
    }
}
