using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using BepInEx.Logging;

namespace EmilyIsAwayAccess.Speech
{
    // Minimal wrapper over Prism's C API (https://github.com/ethindp/prism).
    // Prism picks the best output: a running screen reader (NVDA, JAWS, ...) first,
    // otherwise Windows TTS. Output goes to speech and braille where supported.
    //
    // The game runs Unity 2017's old Mono (.NET 2.0 runtime), where
    // [DllImport("prism.dll")] can't find a DLL in the plugin folder. So prism.dll
    // (32-bit, the game is 32-bit) is loaded by full path and every export is bound
    // through GetProcAddress.
    internal static class Prism
    {
        private const int PRISM_OK = 0;
        private const ulong SUPPORTS_OUTPUT = 1UL << 5;
        private const ulong SUPPORTS_STOP = 1UL << 7;

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr LoadLibraryW(string path);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern IntPtr GetProcAddress(IntPtr module, string name);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate IntPtr PtrFromPtr(IntPtr p);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate ulong UlongFromPtr(IntPtr p);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int IntFromPtr(IntPtr p);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int SpeakFn(IntPtr backend, byte[] text, [MarshalAs(UnmanagedType.I1)] bool interrupt);

        private static PtrFromPtr _init, _acquireBest, _backendName;
        private static UlongFromPtr _features;
        private static SpeakFn _speak, _output;
        private static IntFromPtr _stop;

        private static IntPtr _ctx, _backend;
        private static ulong _caps;
        private static ManualLogSource _log;

        public static bool Ready { get; private set; }
        public static string BackendName { get; private set; } = "none";

        private static T Bind<T>(IntPtr module, string name) where T : class
        {
            IntPtr proc = GetProcAddress(module, name);
            if (proc == IntPtr.Zero) throw new EntryPointNotFoundException(name);
            return Marshal.GetDelegateForFunctionPointer(proc, typeof(T)) as T;
        }

        public static void Init(ManualLogSource log)
        {
            _log = log;
            try
            {
                string dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                string path = Path.Combine(dir, "prism.dll");
                IntPtr module = LoadLibraryW(path);
                if (module == IntPtr.Zero)
                {
                    log.LogError("Prism: could not load " + path + " (error " + Marshal.GetLastWin32Error() + ")");
                    return;
                }
                _init = Bind<PtrFromPtr>(module, "prism_init");
                _acquireBest = Bind<PtrFromPtr>(module, "prism_registry_acquire_best");
                _backendName = Bind<PtrFromPtr>(module, "prism_backend_name");
                _features = Bind<UlongFromPtr>(module, "prism_backend_get_features");
                _speak = Bind<SpeakFn>(module, "prism_backend_speak");
                _output = Bind<SpeakFn>(module, "prism_backend_output");
                _stop = Bind<IntFromPtr>(module, "prism_backend_stop");

                _ctx = _init(IntPtr.Zero);
                if (_ctx == IntPtr.Zero) { log.LogError("Prism: prism_init failed."); return; }
                _backend = _acquireBest(_ctx);
                if (_backend == IntPtr.Zero) { log.LogError("Prism: no speech backend available."); return; }
                _caps = _features(_backend);
                BackendName = FromUtf8(_backendName(_backend)) ?? "unknown";
                Ready = true;
                log.LogInfo("Prism: using " + BackendName);
            }
            catch (Exception e)
            {
                log.LogError("Prism: " + e.GetType().Name + ": " + e.Message);
            }
        }

        public static void Speak(string text, bool interrupt)
        {
            if (!Ready || string.IsNullOrEmpty(text)) return;
            try
            {
                byte[] utf8 = ToUtf8(text);
                int result = (_caps & SUPPORTS_OUTPUT) != 0 ? _output(_backend, utf8, interrupt) : _speak(_backend, utf8, interrupt);
                if (result != PRISM_OK) _log.LogWarning("Prism: speak failed (" + result + ")");
            }
            catch (Exception e)
            {
                _log.LogWarning("Prism: speak failed: " + e.Message);
            }
        }

        public static void Stop()
        {
            if (!Ready || (_caps & SUPPORTS_STOP) == 0) return;
            try { _stop(_backend); } catch { }
        }

        private static byte[] ToUtf8(string text)
        {
            byte[] bytes = new byte[Encoding.UTF8.GetByteCount(text) + 1];
            Encoding.UTF8.GetBytes(text, 0, text.Length, bytes, 0);
            return bytes;
        }

        private static string FromUtf8(IntPtr p)
        {
            if (p == IntPtr.Zero) return null;
            int n = 0;
            while (Marshal.ReadByte(p, n) != 0) n++;
            byte[] bytes = new byte[n];
            Marshal.Copy(p, bytes, 0, n);
            return Encoding.UTF8.GetString(bytes);
        }
    }
}
