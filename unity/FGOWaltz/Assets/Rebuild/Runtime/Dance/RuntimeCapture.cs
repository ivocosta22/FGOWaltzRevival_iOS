// Player-build counterpart of DancePrototypeBuilder.Capture: launched with `-captureTimes 10,20,…`
// or the CAPTURE_TIMES environment variable (iOS doesn't pass launch arguments through), it saves capture_<t>s.png to Application.persistentDataPath at each
// song time ("end" = the RESULT dialog) (seeking to 1 s before each so cloth settles), then quits.
//   SIMCTL_CHILD_CAPTURE_TIMES=10,20 xcrun simctl launch <device> com.rebuild.fgowaltz
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Rebuild.Dance
{
    public class RuntimeCapture : MonoBehaviour
    {
        public static void AttachIfRequested(DancePrototype proto)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, "-captureTimes");
            string list = i >= 0 && i + 1 < a.Length ? a[i + 1] : Environment.GetEnvironmentVariable("CAPTURE_TIMES");
            if (string.IsNullOrEmpty(list)) return;
            var c = proto.gameObject.AddComponent<RuntimeCapture>();
            c.times = new Queue<float>(list.Split(',').Select(s => s == "end" ? float.PositiveInfinity : float.Parse(s, System.Globalization.CultureInfo.InvariantCulture)));
            c.proto = proto;
            Debug.Log($"[RuntimeCapture] {c.times.Count} times -> {Application.persistentDataPath}");
        }

        Queue<float> times;
        DancePrototype proto;
        bool busy;
        float resultAt = -1;
        Queue<float> resultShots;

        void Update()
        {
            if (busy) return;
            if (times.Count == 0) { busy = true; StartCoroutine(Finish()); return; }
            var src = proto.GetComponent<AudioSource>();
            float t = times.Peek();
            if (float.IsPositiveInfinity(t)) // "end": the RESULT dialog, shortly after it appears
            {
                if (!proto.IsFinished) return;
                if (resultAt < 0)
                {
                    resultAt = Time.time;
                    // RESULT_SHOTS=0.5,3,6: several shots of the result sequence, seconds after the song ends
                    var env = Environment.GetEnvironmentVariable("RESULT_SHOTS");
                    resultShots = new Queue<float>(string.IsNullOrEmpty(env) ? new[] { 2f }
                        : env.Split(',').Select(x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)));
                }
                if (Time.time - resultAt < resultShots.Peek()) return;
                float at = resultShots.Dequeue();
                if (resultShots.Count == 0) times.Dequeue();
                StartCoroutine(Shoot(Path.Combine(Application.persistentDataPath, resultShots.Count == 0 && at == 2f ? "capture_result.png" : $"capture_result_{at:00.0}.png"), proto.SongTime));
                return;
            }
            if (src == null || (!src.isPlaying && Environment.GetEnvironmentVariable("AUTOPAUSE") == null)) return;
            // CAPTURE_NOSEEK=1 plays through (keeps the score, tension and skills up to the shot)
            if (proto.SongTime < t - 1.5f)
            {
                if (Environment.GetEnvironmentVariable("CAPTURE_NOSEEK") != "1") src.time = t - 1f;
                return;
            }
            if (proto.SongTime < t) return;
            times.Dequeue();
            var path = Path.Combine(Application.persistentDataPath, $"capture_{t:000.0}s.png");
            StartCoroutine(Shoot(path, proto.SongTime));
        }

        IEnumerator Shoot(string path, float songTime)
        {
            busy = true;
            if (Environment.GetEnvironmentVariable("AUTOPAUSE") != null) yield return new WaitForSecondsRealtime(0.5f); // let the pause menu open
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Destroy(tex);
            Debug.Log($"[RuntimeCapture] {path} at song {songTime:F3}s");
            busy = false;
        }

        IEnumerator Finish()
        {
            yield return new WaitForSeconds(1f); // the last screenshot is written at end of frame
            Debug.Log("[RuntimeCapture] done");
            if (System.Environment.GetEnvironmentVariable("AUTO_NEXT") == "1" && DancePrototype.OnResultNext != null)
                DancePrototype.OnResultNext(); // RESULT -> Next, back to the menus
            else Application.Quit();
        }
    }
}
