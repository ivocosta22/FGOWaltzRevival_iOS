// ScreenEffectBlur.StartBlur: the world under a menu, blurred. The world is paused (or about to be),
// so one frame stands for it: every canvas and the given cameras are hidden for that frame, the screen
// is grabbed as it was drawn (re-rendering the dancer's cameras off-screen breaks the hair), then
// downsampled and scaled back up. Used by the pause menu and the RESULT dialog.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Rebuild.UI
{
    public static class ScreenBlur
    {
        /// Grabs the frame without UI and hands back a blurred texture (the caller releases it).
        public static IEnumerator Capture(Action<RenderTexture> done, params Camera[] hideCameras)
        {
            var hidden = new List<Canvas>();
            foreach (var c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                if (c && c.isRootCanvas && c.enabled) { c.enabled = false; hidden.Add(c); }
            var cams = new List<Camera>();
            foreach (var cam in hideCameras) if (cam && cam.enabled) { cam.enabled = false; cams.Add(cam); }
            yield return new WaitForEndOfFrame();
            var full = RenderTexture.GetTemporary(Screen.width, Screen.height, 0);
            ScreenCapture.CaptureScreenshotIntoRenderTexture(full);
            foreach (var c in hidden) if (c) c.enabled = true;
            foreach (var cam in cams) if (cam) cam.enabled = true;
            // down to 1/8 and back up to 1/2: bilinear steps make a soft blur (the original stays recognisable)
            var temps = new List<RenderTexture> { full };
            var half = RenderTexture.GetTemporary(Mathf.Max(2, full.width / 2), Mathf.Max(2, full.height / 2), 0);
            temps.Add(half);
            // the grabbed back buffer is upside down where UVs start at the top (Metal)
            if (SystemInfo.graphicsUVStartsAtTop) Graphics.Blit(full, half, new Vector2(1, -1), new Vector2(0, 1));
            else Graphics.Blit(full, half);
            var src = half;
            for (int i = 0; i < 2; i++)
            {
                var d = RenderTexture.GetTemporary(Mathf.Max(2, src.width / 2), Mathf.Max(2, src.height / 2), 0);
                Graphics.Blit(src, d); temps.Add(d); src = d;
            }
            var up = RenderTexture.GetTemporary(src.width * 2, src.height * 2, 0); Graphics.Blit(src, up); temps.Add(up);
            var result = new RenderTexture(up.width * 2, up.height * 2, 0);
            Graphics.Blit(up, result);
            foreach (var t in temps) RenderTexture.ReleaseTemporary(t);
            done(result);
        }

        public static void Release(RenderTexture rt)
        {
            if (!rt) return;
            rt.Release();
            UnityEngine.Object.Destroy(rt);
        }
    }
}
