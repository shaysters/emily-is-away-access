using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EmilyIsAwayAccess.Speech;
using UnityEngine;

namespace EmilyIsAwayAccess
{
    internal static class Nav
    {
        // A widget counts as visible when it and every NGUI parent are mostly opaque.
        public static bool Visible(Transform t)
        {
            if (t == null || !t.gameObject.activeInHierarchy) return false;
            for (Transform p = t; p != null; p = p.parent)
            {
                UIRect rect = p.GetComponent<UIRect>();
                if (rect != null && rect.alpha < 0.5f) return false;
            }
            return true;
        }

        public static string LabelsUnder(Transform t)
        {
            var sb = new StringBuilder();
            foreach (UILabel label in t.GetComponentsInChildren<UILabel>())
            {
                if (!Visible(label.transform)) continue;
                string text = Say.Clean(label.text);
                if (text.Length == 0) continue;
                if (sb.Length > 0) sb.Append(", ");
                sb.Append(text);
            }
            return sb.ToString();
        }

        // "RedHotChiliPeppers" -> "Red Hot Chili Peppers", "minimize_button" -> "minimize button"
        public static string Humanize(string name)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < name.Length; i++)
            {
                char c = name[i];
                if (c == '_' || c == '-') { sb.Append(' '); continue; }
                if (i > 0 && char.IsUpper(c) && !char.IsUpper(name[i - 1])) sb.Append(' ');
                sb.Append(c);
            }
            return Say.Clean(sb.ToString());
        }

        // Text of a window that is not on a button and not its title.
        public static string BodyText(Transform root, string title)
        {
            var sb = new StringBuilder();
            foreach (UILabel label in root.GetComponentsInChildren<UILabel>())
            {
                if (!Visible(label.transform)) continue;
                if (NGUITools.FindInParents<UIButton>(label.gameObject) != null) continue;
                string text = Say.Clean(label.text);
                if (text.Length == 0 || text == title) continue;
                if (sb.Length > 0) sb.Append(" ");
                sb.Append(text);
            }
            return sb.ToString();
        }

        public static bool IsUnder(Transform t, Component root)
        {
            return root != null && t.IsChildOf(root.transform);
        }
    }

    // Keyboard access to the game's windows. Up/Down move between the controls of
    // the open windows, Enter or Space activates. Text boxes are typed into directly
    // and echo each letter. The chat window itself is left to the game's own keys
    // (1-3 to choose, any key to type, Enter to send).
    internal class Navigator : MonoBehaviour
    {
        private class Item
        {
            public Component Comp;
            public UIPanel Panel;
            public string Label;
            public bool Enabled;
            public bool IsInput => Comp is UIInput;
        }

        private List<Item> _items = new List<Item>();
        private int _index = -1;
        private Component _focused;
        private Component _modal;
        private HashSet<int> _prevPanels = new HashSet<int>();
        private bool _scannedBefore;
        private Component _returnTo;
        private string _focusedLabel = "";
        private Dictionary<Component, string> _labelsBeforeClick;
        private string _signature = "";
        private float _nextScan;
        private UIInput _echoInput;
        private string _echoValue;

        public static bool ChatHasFocus { get; private set; }

        private void Update()
        {
            try
            {
                if (Time.unscaledTime >= _nextScan) { _nextScan = Time.unscaledTime + 0.2f; Scan(); }
                EchoInput();
                HandleKeys();
            }
            catch (Exception e) { Plugin.Log.LogError("Navigator: " + e); }
        }

        private Component Modal()
        {
            Component[] modals =
            {
                FindObjectOfType<AlertQuitGameBehavior>()?.windowPanel,
                FindObjectOfType<AlertReplayChapterBehavior>()?.windowPanel,
                FindObjectOfType<AlertResetGameBehavior>()?.windowPanel,
                FindObjectOfType<BuddyInfoBehavior>()?.infoPanel,
            };
            foreach (Component m in modals)
                if (m != null && Nav.Visible(m.transform)) return m;
            return null;
        }

        private void Scan()
        {
            Component modal = Modal();
            _modal = modal;
            DisplayManagerBehavior dmb = FindObjectOfType<DisplayManagerBehavior>();
            Component chat = dmb != null ? dmb.windowPanel : null;
            ChatHasFocus = modal == null && chat != null && Nav.Visible(chat.transform);

            var found = new List<Item>();
            var comps = new List<Component>();
            comps.AddRange(FindObjectsOfType<UIInput>().Cast<Component>());
            comps.AddRange(FindObjectsOfType<UIButton>().Cast<Component>());
            foreach (Component c in comps)
            {
                Transform t = c.transform;
                if (!Nav.Visible(t)) continue;
                if (modal != null && !Nav.IsUnder(t, modal)) continue;
                if (modal == null && Nav.IsUnder(t, chat)) continue;
                if (c is UIButton && c.GetComponent<UIInput>() != null) continue;
                Collider col = c.GetComponent<Collider>();
                found.Add(new Item { Comp = c, Panel = NGUITools.FindInParents<UIPanel>(c.gameObject), Label = Describe(c), Enabled = IsEnabled(c) });
            }

            // Highest window first, then top to bottom, left to right.
            _items = found
                .OrderByDescending(i => i.Panel != null ? i.Panel.depth : 0)
                .ThenBy(i => Labels.SortGroup(i.Comp.gameObject))
                .ThenByDescending(i => Mathf.Round(i.Comp.transform.position.y * 100f))
                .ThenBy(i => i.Comp.transform.position.x)
                .ToList();

            string sig = string.Join("|", _items.Select(i => i.Comp.GetInstanceID().ToString()).ToArray());
            if (sig == _signature)
            {
                // After a click in the same window, read whatever it changed
                // (a randomized name, the selected icon, a now-enabled button).
                if (_labelsBeforeClick != null)
                {
                    // Read what changed, unless a whole page of icons changed (the page
                    // number is announced instead).
                    var changed = new List<string>();
                    foreach (Item i in found)
                    {
                        string full = i.Label + (i.Enabled ? "" : ", unavailable");
                        if (_labelsBeforeClick.TryGetValue(i.Comp, out string before) && before != full) changed.Add(full);
                    }
                    if (changed.Count <= 3) foreach (string c in changed) Say.Queue(c);
                    _labelsBeforeClick = null;
                }
                return;
            }
            _labelsBeforeClick = null;
            _signature = sig;
            Dump();

            // Keep focus on the same control if it is still there; otherwise a new
            // window opened (or closed), so announce it and start at its first control.
            int kept = _focused == null ? -1 : _items.FindIndex(i => i.Comp == _focused);

            // A window that just appeared (not the taskbar) takes focus, e.g. the buddy
            // list opened from the taskbar.
            var panels = new HashSet<int>();
            foreach (Item i in _items)
                if (i.Panel != null && i.Comp.GetComponent<TaskBarTabBehavior>() == null) panels.Add(i.Panel.GetInstanceID());
            var opened = new HashSet<int>();
            foreach (int p in panels) if (!_prevPanels.Contains(p)) opened.Add(p);
            bool firstScan = !_scannedBefore;
            _scannedBefore = true;
            _prevPanels = panels;
            if (opened.Count > 0 && !firstScan && kept >= 0)
            {
                int inNew = _items.FindIndex(i => i.Panel != null && opened.Contains(i.Panel.GetInstanceID()) && Labels.IsPreferredStart(i.Comp.gameObject));
                if (inNew < 0) inNew = _items.FindIndex(i => i.Panel != null && opened.Contains(i.Panel.GetInstanceID()));
                if (inNew >= 0) { _returnTo = _focused; Focus(inNew, announceWindow: true); return; }
            }

            if (kept >= 0)
            {
                _index = kept;
                // Same control, new state (e.g. the tab you pressed is now selected).
                string now = _items[kept].Label + (_items[kept].Enabled ? "" : ", unavailable");
                if (now != _focusedLabel) { _focusedLabel = now; Say.Queue(now); }
                return;
            }
            _index = -1;
            // A pop-up closed: go back to where you were before it opened.
            int back = _returnTo == null ? -1 : _items.FindIndex(i => i.Comp == _returnTo);
            _returnTo = null;
            if (back >= 0) { Focus(back); return; }
            if (_items.Count > 0 && !ChatHasFocus)
            {
                int first = _items.FindIndex(i => i.Comp.GetComponent<SettingsBuddyIconBehavior>() != null && i.Label.Contains(", selected"));
                if (first < 0) first = _items.FindLastIndex(i => i.Comp.name.StartsWith("UserEntry"));  // newest chapter
                if (first < 0) first = _items.FindIndex(i => Labels.IsPreferredStart(i.Comp.gameObject));
                Focus(first < 0 ? 0 : first, announceWindow: true);
            }
        }

        private static bool IsEnabled(Component c)
        {
            if (c.GetComponent<TaskBarTabBehavior>() != null) return true;  // "disabled" = the open window
            if (c.GetComponent<SettingsBuddyIconBehavior>() != null) return true;  // locked icons say "Locked icon" instead
            if (c.transform.parent != null && c.transform.parent.name == "Tab Container") return true;  // "disabled" = selected tab
            if (c is UIButton b) return b.isEnabled;
            return true;
        }

        // Which secret icon belongs in this locked slot: the open secret page, same position.
        private static string LockedHint(SettingsBuddyIconBehavior icon)
        {
            SettingsBehavior settings = FindObjectOfType<SettingsBehavior>();
            if (settings == null) return "";
            var traverse = HarmonyLib.Traverse.Create(settings);
            var slots = traverse.Field("buddyIcons").GetValue<List<SettingsBuddyIconBehavior>>();
            int page = traverse.Field("currentSecretPage").GetValue<int>();
            BuddyIconType[] icons = ChatSecrets.GetSecretPageForIndex(page);
            int slot = slots != null ? slots.IndexOf(icon) : -1;
            return icons != null && slot >= 0 && slot < icons.Length ? Icons.Hint(icons[slot]) : "";
        }

        private static string Describe(Component c)
        {
            SettingsBuddyIconBehavior icon = c.GetComponent<SettingsBuddyIconBehavior>();
            if (icon != null && icon.IconType == BuddyIconType.None)
            {
                // A secret icon not unlocked yet: a blank square in the game.
                string hint = Settings.SecretHints.Value ? LockedHint(icon) : "";
                return "Locked icon" + (hint.Length > 0 ? ": " + hint : "");
            }
            if (icon != null)
            {
                // "Harry Potter, selected. yellow lightning-bolt HP letters ..."
                string full = Icons.Describe(icon.IconType);
                string name = Icons.Name(icon.IconType);
                string picture = full.Length > name.Length + 1 ? full.Substring(name.Length + 1).Trim() : "";
                bool selected = icon.selectedSprite != null && icon.selectedSprite.alpha > 0.5f;
                return name + (selected ? ", selected" : "") + (picture.Length > 0 ? ". " + picture : "");
            }

            if (c is UIInput input)
                return Labels.For(c.gameObject) + ", edit text, " + (string.IsNullOrEmpty(input.value) ? "blank" : input.value);

            TaskBarTabBehavior tab = c.GetComponent<TaskBarTabBehavior>();
            if (tab != null)
                return "Taskbar, " + Say.Clean(tab.barLabel.text) + (tab.barButton.enabled ? "" : ", open");

            // Icon settings tabs: one per year, plus "?" for secret icons. The open tab is disabled.
            if (c.transform.parent != null && c.transform.parent.name == "Tab Container" && c is UIButton tabButton)
            {
                string caption = c.name == "SecretTab" ? "Secret icons" : Nav.LabelsUnder(c.transform);
                return caption + " tab" + (tabButton.isEnabled ? "" : ", selected");
            }

            if (Labels.TryFixed(c.gameObject, out string fixedLabel)) return fixedLabel;
            string text = Nav.LabelsUnder(c.transform);
            // Picture buttons (desktop icons) keep their caption next to them.
            if (text.Length == 0 && c.transform.parent != null && c.transform.parent.GetComponentsInChildren<UIButton>().Length == 1)
                text = Nav.LabelsUnder(c.transform.parent);
            return text.Length > 0 ? text : Labels.For(c.gameObject);
        }

        private void Focus(int index, bool announceWindow = false)
        {
            if (_items.Count == 0) return;
            index = Mathf.Clamp(index, 0, _items.Count - 1);
            if (_index >= 0 && _index < _items.Count && _items[_index].Comp is UIInput old && old != _items[index].Comp)
                old.isSelected = false;
            _index = index;
            Item item = _items[index];
            item.Label = Describe(item.Comp);
            item.Enabled = IsEnabled(item.Comp);
            _focused = item.Comp;
            _focusedLabel = item.Label + (item.Enabled ? "" : ", unavailable");
            string text = item.Label + (item.Enabled ? "" : ", unavailable");
            if (announceWindow && item.Panel != null)
            {
                // Pop-up alerts: read their message too (buddy profiles are read by BuddyInfoPatch).
                string title = Labels.Window(item.Panel);
                string body = _modal != null && !(_modal.GetComponentInParent<BuddyInfoBehavior>() != null) ? Nav.BodyText(_modal.transform, title) : "";
                text = title + ". " + (body.Length > 0 ? Say.Sentence(body) + " " : "") + text;
            }
            // Don't cut off a profile that was just read out when it opened.
            bool profile = announceWindow && _modal != null && _modal.GetComponentInParent<BuddyInfoBehavior>() != null;
            Say.Speak(text, !profile);
            if (item.Comp is UIInput input)
            {
                input.isSelected = true;
                _echoInput = input;
                _echoValue = input.value;
            }
        }

        private void EchoInput()
        {
            if (_echoInput == null) return;
            if (!_echoInput.isSelected) { _echoInput = null; return; }
            string v = _echoInput.value ?? "";
            if (v == _echoValue) return;
            if (v.Length == _echoValue.Length + 1 && v.StartsWith(_echoValue))
                Say.Now(v[v.Length - 1] == ' ' ? "space" : v.Substring(v.Length - 1));
            else if (v.Length == _echoValue.Length - 1 && _echoValue.StartsWith(v))
                Say.Now(_echoValue.Substring(_echoValue.Length - 1));
            else
                Say.Now(v.Length == 0 ? "blank" : v);
            _echoValue = v;
        }

        private void HandleKeys()
        {
            if (_items.Count == 0 || SettingsMenu.BlocksKeys) return;
            if (Keys.TypingReply() && !Keys.Ctrl()) return;   // every key types the reply; Ctrl+arrows move
            bool inInput = _index >= 0 && _index < _items.Count && _items[_index].IsInput;
            int before = _index;

            if (Input.GetKeyDown(KeyCode.DownArrow) || (TabDown() && !Shift()))
                Next();
            else if (Input.GetKeyDown(KeyCode.UpArrow) || (TabDown() && Shift()))
                Prev();
            else if (Input.GetKeyDown(KeyCode.Home) && !inInput)
                Focus(0);
            else if (Input.GetKeyDown(KeyCode.End) && !inInput && !Keys.Ctrl())   // Ctrl+End reads the latest chat line
                Focus(_items.Count - 1);
            // In the chat window Enter is the game's Send key only while a reply is being typed
            // (then Ctrl+Enter presses the taskbar button); otherwise Enter presses it.
            else if (!inInput && (!ChatHasFocus || !Keys.TypingReply() || Keys.Ctrl())
                     && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space)))
            { Activate(); Keys.UseKey(); }
            if (_index != before) Keys.UseKey();   // a Ctrl+arrow while typing doesn't type a letter too
        }

        private static bool Shift() { return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift); }

        // Tab, but not Alt+Tab (switching windows also reaches the game as a Tab press).
        public static bool TabDown() { return Input.GetKeyDown(KeyCode.Tab) && !Input.GetKey(KeyCode.LeftAlt) && !Input.GetKey(KeyCode.RightAlt); }

        public static Navigator Instance { get; private set; }
        private void Awake() { Instance = this; }

        public void Next() { if (_items.Count > 0) Focus(_index + 1 >= _items.Count ? 0 : _index + 1); }
        public void Prev() { if (_items.Count > 0) Focus(_index <= 0 ? _items.Count - 1 : _index - 1); }
        public void Rescan() { _nextScan = 0f; Scan(); }
        public Component Focused => _index >= 0 && _index < _items.Count ? _items[_index].Comp : null;

        // Moves focus to the first control whose label contains the text (tests).
        public bool FocusLabel(string text)
        {
            int i = _items.FindIndex(x => string.Equals(x.Label, text, StringComparison.OrdinalIgnoreCase));
            if (i < 0) i = _items.FindIndex(x => x.Label.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
            if (i < 0) return false;
            Focus(i);
            return true;
        }

        public void Activate()
        {
            if (_index < 0 || _index >= _items.Count) return;
            Item item = _items[_index];
            if (!item.Enabled) { Say.Now(item.Label + ", unavailable"); return; }
            SettingsBuddyIconBehavior lockedIcon = item.Comp.GetComponent<SettingsBuddyIconBehavior>();
            if (lockedIcon != null && lockedIcon.IconType == BuddyIconType.None) { Say.Now(item.Label); return; }
            Plugin.Log.LogInfo("Activate: " + Path(item.Comp.transform));
            _labelsBeforeClick = new Dictionary<Component, string>();
            foreach (Item i in _items) _labelsBeforeClick[i.Comp] = Describe(i.Comp) + (IsEnabled(i.Comp) ? "" : ", unavailable");
            item.Comp.gameObject.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
            _nextScan = 0f;
        }

        // Dev aid: lists every control the navigator found, with its scene path.
        public void Dump()
        {
            Plugin.Log.LogInfo("Controls (" + _items.Count + "):");
            foreach (Item i in _items)
                Plugin.Log.LogInfo("  [" + (i.Panel != null ? i.Panel.name + ":" + i.Panel.depth : "-") + "] " + Path(i.Comp.transform) + " = " + i.Label + (i.Enabled ? "" : " (disabled)"));
        }

        public static string Path(Transform t)
        {
            string p = t.name;
            for (Transform x = t.parent; x != null; x = x.parent) p = x.name + "/" + p;
            return p;
        }
    }
}
