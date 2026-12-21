// The player log on the device: session.log in the app's Documents (the previous launch's is kept as
// session_prev.log), so a problem met while playing can be read afterwards with
// `xcrun devicectl device copy from --domain-type appDataContainer`. Messages only; warnings, errors and
// exceptions with their stack trace.
using System;
using System.IO;
using UnityEngine;

namespace Rebuild
{
    public static class SessionLog
    {
        static StreamWriter writer;
        static readonly object gate = new object();
        static float lastFlush;
        static readonly DateTime start = DateTime.UtcNow;
        static float Now => (float)(DateTime.UtcNow - start).TotalSeconds; // any thread (Time is main-thread only)

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Init()
        {
            if (Application.isEditor || writer != null) return;
            try
            {
                string dir = Application.persistentDataPath;
                string path = Path.Combine(dir, "session.log"), prev = Path.Combine(dir, "session_prev.log");
                if (File.Exists(path)) File.Copy(path, prev, true);
                writer = new StreamWriter(path, false) { AutoFlush = false };
                writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {Application.version}");
                Application.logMessageReceivedThreaded += OnLog;
                Application.quitting += Flush;
                Application.focusChanged += focused => { lock (gate) writer?.WriteLine($"{Now,8:F1} (focus {focused})"); Flush(); };
            }
            catch (Exception e) { Debug.LogWarning($"[SessionLog] {e.Message}"); writer = null; }
        }

        static void OnLog(string message, string stack, LogType type)
        {
            lock (gate)
            {
                if (writer == null) return;
                bool bad = type != LogType.Log;
                writer.WriteLine($"{Now,8:F1} {(bad ? type.ToString().ToUpperInvariant() + " " : "")}{message}");
                if (bad && !string.IsNullOrEmpty(stack)) writer.WriteLine(stack.TrimEnd());
                float now = Now;
                if (bad || now - lastFlush > 2f) { writer.Flush(); lastFlush = now; }
            }
        }

        static void Flush() { lock (gate) writer?.Flush(); }
    }
}
