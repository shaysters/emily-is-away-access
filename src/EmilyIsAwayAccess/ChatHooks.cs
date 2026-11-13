using System;
using System.Collections.Generic;
using EmilyIsAwayAccess.Speech;
using HarmonyLib;

namespace EmilyIsAwayAccess
{
    // Speaks what appears in the chat window: messages, sign-ons, the three
    // reply choices, the little status captions, and buddy status changes.
    internal static class Chat
    {
        // Every chat line of the current chapter, for review with Page Up / Page Down.
        public static readonly List<string> Log = new List<string>();
        public static int ReviewIndex = -1;
        public static string Choices = "";

        public static void Reset()
        {
            Log.Clear();
            ReviewIndex = -1;
            Choices = "";
        }

        public static void Add(string line)
        {
            Log.Add(line);
            ReviewIndex = Log.Count;
        }
    }

    [HarmonyPatch(typeof(ChatMessageBehavior), nameof(ChatMessageBehavior.SetUp))]
    internal static class ChatMessagePatch
    {
        private static void Postfix(ChatMessageBehavior __instance, string messageText, ChatMessageType type)
        {
            try
            {
                string line = Say.Clean(__instance.messageLabel.text);
                Chat.Add(line);
                if (type == ChatMessageType.PlayerMessage && Say.Clean(messageText) == Typing.LastReady)
                    Say.Queue("Sent.");
                else
                    Say.Queue(line);
                Typing.LastReady = null;
            }
            catch (Exception e) { Plugin.Log.LogError("ChatMessagePatch: " + e); }
        }
    }

    [HarmonyPatch(typeof(DisplayManagerBehavior), nameof(DisplayManagerBehavior.DisplayButtons))]
    internal static class ChoicesPatch
    {
        private static void Postfix(string button1, string button2, string button3)
        {
            Chat.Choices = "Reply with " + Say.Sentence(Say.Clean(button1)) + " " + Say.Sentence(Say.Clean(button2)) + " " + Say.Sentence(Say.Clean(button3));
            Say.Queue(Chat.Choices);
        }
    }

    [HarmonyPatch(typeof(TextButtonsBehavior), nameof(TextButtonsBehavior.Hide))]
    internal static class ChoicesHiddenPatch
    {
        private static void Postfix() { Chat.Choices = ""; }
    }

    [HarmonyPatch(typeof(DisplayManagerBehavior), nameof(DisplayManagerBehavior.ShowStatusLabel))]
    internal static class StatusLabelPatch
    {
        private static void Prefix(string status)
        {
            string text = Say.Clean(status);
            Chat.Add(text);
            Say.Queue(text);
        }
    }

    [HarmonyPatch(typeof(DisplayManagerBehavior), nameof(DisplayManagerBehavior.ShowRememberLabel))]
    internal static class RememberLabelPatch
    {
        private static void Postfix(DisplayManagerBehavior __instance)
        {
            string text = Say.Clean(__instance.rememberLabel.text);
            if (text.Length == 0) text = "Emily will remember that.";
            Chat.Add(text);
            Say.Queue(text);
        }
    }

    [HarmonyPatch(typeof(BuddyListBehavior), nameof(BuddyListBehavior.ChangeBuddyStatus))]
    internal static class BuddyStatusPatch
    {
        private static void Postfix(string username, BuddyStatus status, string message, bool makeNoise)
        {
            // Silent changes go with a sign-on/away line already spoken in the chat.
            if (!makeNoise) return;
            string text = username + (status == BuddyStatus.Online ? " signed on." : status == BuddyStatus.Away ? " is away." : " signed off.");
            if (status == BuddyStatus.Away && !string.IsNullOrEmpty(message))
                text = username + " is away: " + Say.Clean(message);
            Chat.Add(text);
            Say.Queue(text);
        }
    }

    [HarmonyPatch(typeof(BuddyInfoBehavior), nameof(BuddyInfoBehavior.Show))]
    internal static class BuddyInfoPatch
    {
        private static void Postfix(BuddyInfoBehavior __instance)
        {
            Say.Now("Profile: " + Say.Clean(__instance.nameLabel.text) + ". " + Say.Clean(__instance.statusLabel.text) + ". "
                + Say.Clean(__instance.contentLabel.text));
        }
    }

    // At the start of each chat: what your icon and your buddy's icon look like.
    [HarmonyPatch(typeof(DisplayManagerBehavior), nameof(DisplayManagerBehavior.SetBuddyIcons))]
    internal static class BuddyIconsPatch
    {
        public static string Text = "";

        private static void Postfix(BuddyIconType playerIconType, BuddyIconType otherIconType)
        {
            Text = "Your buddy icon: " + Icons.Describe(playerIconType).Replace(": ", ", ") + ". "
                + ChatValues.OtherUsername + "'s buddy icon: " + Icons.Describe(otherIconType).Replace(": ", ", ") + ".";
            Say.Queue(Text);
        }
    }

    // Icon settings: the caption under the icons ("enter screennames to unlock icons",
    // or what a secret screen name just unlocked).
    [HarmonyPatch(typeof(SettingsBehavior), nameof(SettingsBehavior.SetUpSecretIcons))]
    internal static class SecretUnlockPatch
    {
        private static void Postfix(SettingsBehavior __instance, SecretIconInfo secretInfo)
        {
            string caption = Say.Clean(__instance.unlockLabel.text);
            Say.Queue("Secret icon: " + Icons.Name(secretInfo.SecretIcon) + ". " + caption);
        }
    }

    [HarmonyPatch(typeof(SettingsBehavior), "ShowSecretIconsForPage")]
    internal static class SecretPagePatch
    {
        private static void Postfix(SettingsBehavior __instance, int pageIndex)
        {
            if (__instance.windowPanel.alpha < 0.5f) return;  // set up behind the sign-in window
            Say.Queue("Secret icons, page " + (pageIndex + 1) + " of " + ChatSecrets.Pages + ". " + Say.Clean(__instance.unlockLabel.text));
        }
    }

    // Steam shows new achievements as a picture pop-up; say them instead.
    [HarmonyPatch(typeof(Steamworks.SteamUserStats), nameof(Steamworks.SteamUserStats.SetAchievement))]
    internal static class AchievementPatch
    {
        [HarmonyPriority(Priority.First)]
        private static void Prefix(string pchName)
        {
            try
            {
                if (Steamworks.SteamUserStats.GetAchievement(pchName, out bool already) && already) return;
                string name = Steamworks.SteamUserStats.GetAchievementDisplayAttribute(pchName, "name");
                string desc = Steamworks.SteamUserStats.GetAchievementDisplayAttribute(pchName, "desc");
                Say.Queue("Achievement unlocked: " + Say.Sentence(string.IsNullOrEmpty(name) ? Nav.Humanize(pchName.ToLower()) : name)
                    + (string.IsNullOrEmpty(desc) ? "" : " " + Say.Sentence(desc)));
            }
            catch (Exception e) { Plugin.Log.LogWarning("AchievementPatch: " + e.Message); }
        }
    }

    // The John Cena icon's scene fades the screen to black while his theme plays.
    // (EffectsBehavior is only in the Steam copy; on the itch.io copy these hooks are skipped.)
    [HarmonyPatch]
    internal static class DimmerFadePatch
    {
        private static bool Prepare() { return AccessTools.TypeByName("EffectsBehavior") != null; }
        private static System.Reflection.MethodBase TargetMethod() { return AccessTools.Method(AccessTools.TypeByName("EffectsBehavior"), "FadeDimmer"); }

        private static void Prefix(bool shouldShow)
        {
            Say.Queue(shouldShow ? "The screen fades to black." : "The screen fades back in.");
        }
    }

    [HarmonyPatch]
    internal static class DimmerSetPatch
    {
        private static bool Prepare() { return AccessTools.TypeByName("EffectsBehavior") != null; }
        private static System.Reflection.MethodBase TargetMethod() { return AccessTools.Method(AccessTools.TypeByName("EffectsBehavior"), "SetDimmer"); }

        private static void Prefix(object __instance, bool isDim)
        {
            UIWidget widget = Traverse.Create(__instance).Field("dimWidget").GetValue<UIWidget>();
            bool dark = widget != null && widget.alpha > 0.5f;
            if (dark != isDim) Say.Queue(isDim ? "The screen goes black." : "The screen comes back.");
        }
    }

    [HarmonyPatch(typeof(ScriptLoaderBehavior), nameof(ScriptLoaderBehavior.LoadChapter))]
    internal static class ChapterStartPatch
    {
        private static void Prefix() { Chat.Reset(); }
    }
}
