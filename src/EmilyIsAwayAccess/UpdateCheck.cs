using System;
using System.Text.RegularExpressions;
using EmilyIsAwayAccess.Speech;
using UnityEngine;
using UnityEngine.Networking;

namespace EmilyIsAwayAccess
{
    // Once per game start, asks GitHub for the newest release and says so on the chapter
    // menu if it is newer than the installed mod. It reads the release manifest the
    // installer itself uses (releases/latest/download/loadstone-release.json: a plain
    // download, no account or token). Nothing is sent except the request itself, and a
    // failed check is only logged. Turned off with the "Announce available updates" setting.
    //
    // Polled from Update() rather than run as a coroutine, which keeps it simple on the
    // game's old .NET 2.0 runtime.
    internal class UpdateCheck : MonoBehaviour
    {
        private const string ManifestUrl = "https://github.com/shaysters/emily-is-away-access/releases/latest/download/loadstone-release.json";
        private static readonly Regex VersionField = new Regex("\"version\"\\s*:\\s*\"v?([0-9.]+)\"");

        private UnityWebRequest _request;
        private string _newer;
        private bool _done;

        private void Start()
        {
            if (!Settings.UpdateCheck.Value) { _done = true; return; }
            _request = UnityWebRequest.Get(ManifestUrl);
            _request.timeout = 15;
            _request.SendWebRequest();
        }

        private void Update()
        {
            if (_done) return;
            try
            {
                if (_newer != null)
                {
                    // Say it on the chapter menu once the menu has been read and things are quiet.
                    if (FindObjectOfType<MenuPanelBehavior>() == null || Time.realtimeSinceStartup - Say.LastTime < 2f) return;
                    _done = true;
                    Say.Queue(Plugin.Name + " " + Plugin.DisplayVersion(_newer) + " is available. Run the installer again to update.");
                    return;
                }

                if (_request == null || !_request.isDone) return;
                if (_request.isNetworkError || _request.isHttpError)
                {
                    Plugin.Log.LogInfo("Update check skipped: " + _request.error);
                    _done = true;
                    return;
                }
                Match m = VersionField.Match(_request.downloadHandler.text);
                Version latest = m.Success ? Parse(m.Groups[1].Value) : null;
                Version installed = Parse(Plugin.Version);
                Plugin.Log.LogInfo("Update check: installed " + installed + ", latest " + latest);
                if (latest != null && installed != null && latest > installed) _newer = m.Groups[1].Value;
                else _done = true;
            }
            catch (Exception e)
            {
                Plugin.Log.LogInfo("Update check failed: " + e.Message);
                _done = true;
            }
            finally
            {
                if (_request != null && (_done || _newer != null)) { _request.Dispose(); _request = null; }
            }
        }

        private static Version Parse(string s)
        {
            try { return new Version(s); }
            catch { return null; }
        }
    }
}
