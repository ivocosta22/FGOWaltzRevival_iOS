// Test hook: WALL_CAPS=2,5,8 saves wall_<run>_<t>.png at those real-time seconds after each dance
// scene load (run counts scene loads, so a Retry gets its own set). Used for the start scene, which
// song-time captures can't reach.
using System;
using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace Rebuild.Dance
{
    public class WallCapture : MonoBehaviour
    {
        static int run;

        public static void AttachIfRequested(GameObject host)
        {
            var list = Environment.GetEnvironmentVariable("WALL_CAPS");
            if (string.IsNullOrEmpty(list)) return;
            run++;
            host.AddComponent<WallCapture>().StartCoroutine(Run(list, run));
        }

        static IEnumerator Run(string list, int r)
        {
            float t0 = Time.realtimeSinceStartup;
            foreach (var s in list.Split(','))
            {
                if (!float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var t)) continue;
                while (Time.realtimeSinceStartup - t0 < t) yield return null;
                yield return new WaitForEndOfFrame();
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                var path = Path.Combine(Application.persistentDataPath, $"wall_{r}_{s}.png");
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Destroy(tex);
                Debug.Log($"[WallCapture] {path}");
            }
        }
    }
}
