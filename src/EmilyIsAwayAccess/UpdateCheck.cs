using System;
using System.Text.RegularExpressions;
using EmilyIsAwayAccess.Speech;
using UnityEngine;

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

        // WWW rather than UnityWebRequest: the itch.io copy of the game is Unity 4.6, which only has WWW.
        private WWW _request;
        private float _giveUpAt;
        private string _newer;
        private bool _done;

        private void Start()
        {
            if (!Settings.UpdateCheck.Value) { _done = true; return; }
            _request = new WWW(ManifestUrl);
            _giveUpAt = Time.realtimeSinceStartup + 15f;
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

                string text;
                if (_viaWindows)
                {
                    // Windows' own downloader, on a background thread (see below).
                    if (_windowsText == null && !_windowsFailed)
                    {
                        if (Time.realtimeSinceStartup > _giveUpAt) { Plugin.Log.LogInfo("Update check skipped: no answer"); _done = true; }
                        return;
                    }
                    if (_windowsFailed) { Plugin.Log.LogInfo("Update check skipped: Windows couldn't download it either (" + _windowsError + ")"); _done = true; return; }
                    text = _windowsText;
                }
                else
                {
                    if (_request == null) return;
                    if (!_request.isDone)
                    {
                        if (Time.realtimeSinceStartup > _giveUpAt) { Plugin.Log.LogInfo("Update check skipped: no answer"); _done = true; }
                        return;
                    }
                    if (!string.IsNullOrEmpty(_request.error))
                    {
                        // Unity 4.6 (the itch.io copy) only speaks old TLS, which GitHub refuses:
                        // ask Windows to download the file instead.
                        Plugin.Log.LogInfo("Update check: Unity couldn't download it (" + _request.error + "), asking Windows");
                        _viaWindows = true;
                        _giveUpAt = Time.realtimeSinceStartup + 20f;
                        new System.Threading.Thread(DownloadWithWindows) { IsBackground = true }.Start();
                        return;
                    }
                    text = _request.text;
                }
                Match m = VersionField.Match(text);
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

        private bool _viaWindows, _windowsFailed;
        private string _windowsError;
        private volatile string _windowsText;

        // WinHTTP, Windows' own web client (WinINet isn't available inside the game).
        private const string Dll = "winhttp.dll";
        [System.Runtime.InteropServices.DllImport(Dll, CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr WinHttpOpen(string agent, int accessType, string proxy, string bypass, int flags);
        [System.Runtime.InteropServices.DllImport(Dll, CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr WinHttpConnect(IntPtr session, string server, ushort port, int reserved);
        [System.Runtime.InteropServices.DllImport(Dll, CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr WinHttpOpenRequest(IntPtr connect, string verb, string path, string version, string referrer, IntPtr acceptTypes, int flags);
        [System.Runtime.InteropServices.DllImport(Dll, SetLastError = true)]
        private static extern bool WinHttpSendRequest(IntPtr request, IntPtr headers, int headersLength, IntPtr optional, int optionalLength, int totalLength, IntPtr context);
        [System.Runtime.InteropServices.DllImport(Dll, SetLastError = true)]
        private static extern bool WinHttpReceiveResponse(IntPtr request, IntPtr reserved);
        [System.Runtime.InteropServices.DllImport(Dll, SetLastError = true)]
        private static extern bool WinHttpReadData(IntPtr request, byte[] buffer, int toRead, out int read);
        [System.Runtime.InteropServices.DllImport(Dll)]
        private static extern bool WinHttpCloseHandle(IntPtr handle);

        private void DownloadWithWindows()
        {
            IntPtr session = IntPtr.Zero, connect = IntPtr.Zero, request = IntPtr.Zero;
            try
            {
                var uri = new Uri(ManifestUrl);
                session = WinHttpOpen("EmilyIsAwayAccess", 0, null, null, 0);
                if (session != IntPtr.Zero) connect = WinHttpConnect(session, uri.Host, 443, 0);
                if (connect != IntPtr.Zero) request = WinHttpOpenRequest(connect, "GET", uri.PathAndQuery, null, null, IntPtr.Zero, 0x00800000 /* secure */);
                if (request == IntPtr.Zero || !WinHttpSendRequest(request, IntPtr.Zero, 0, IntPtr.Zero, 0, 0, IntPtr.Zero) || !WinHttpReceiveResponse(request, IntPtr.Zero))
                {
                    _windowsError = "WinHTTP error " + System.Runtime.InteropServices.Marshal.GetLastWin32Error();
                    _windowsFailed = true;
                    return;
                }
                var body = new System.IO.MemoryStream();
                var buffer = new byte[8192];
                int read;
                while (WinHttpReadData(request, buffer, buffer.Length, out read) && read > 0 && body.Length < 1000000) body.Write(buffer, 0, read);
                _windowsText = System.Text.Encoding.UTF8.GetString(body.ToArray());
            }
            catch (Exception e) { _windowsError = e.Message; _windowsFailed = true; }
            finally
            {
                if (request != IntPtr.Zero) WinHttpCloseHandle(request);
                if (connect != IntPtr.Zero) WinHttpCloseHandle(connect);
                if (session != IntPtr.Zero) WinHttpCloseHandle(session);
            }
        }

        private static Version Parse(string s)
        {
            try { return new Version(s); }
            catch { return null; }
        }
    }
}
