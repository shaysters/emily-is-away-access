using BepInEx;
using BepInEx.Logging;
using EmilyIsAwayAccess.Speech;
using HarmonyLib;

namespace EmilyIsAwayAccess
{
    [BepInPlugin(Guid, Name, Version)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "shaysters.emilyisaway.access";
        public const string Name = "Emily is Away Access";
        public const string Version = "1.0.2";

        internal static ManualLogSource Log;

        // "1.0.0" -> "1.0", "1.2.0" -> "1.2", "1.2.3" stays: how versions are spoken.
        public static string DisplayVersion(string v)
        {
            return v.EndsWith(".0") && v.Split('.').Length == 3 ? v.Substring(0, v.Length - 2) : v;
        }

        private void Awake()
        {
            Log = Logger;
            try { StartUp(); }
            catch (System.Exception e) { Log.LogError("Start-up failed: " + e); }
        }

        private void StartUp()
        {
            Prism.Init(Log);
            Settings.Load();
            SafePatch.All(new Harmony(Guid), typeof(Plugin).Assembly, Log);
            gameObject.AddComponent<Watcher>();
            gameObject.AddComponent<Navigator>();
            gameObject.AddComponent<Hotkeys>();
            gameObject.AddComponent<SettingsMenu>();
            gameObject.AddComponent<UpdateCheck>();
#if DEV_TOOLS
            gameObject.AddComponent<DevTools>();
#endif
            Log.LogInfo(Name + " " + Version + " loaded.");
            Say.Queue(Name + " " + DisplayVersion(Version) + " loaded.");
        }
    }
}
