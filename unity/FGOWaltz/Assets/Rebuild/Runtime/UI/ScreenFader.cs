// A full-screen black fade that lives across scene loads: the dance fades to black, the menus load
// under it, and the next screen (the story text) fades in from it.
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public class ScreenFader : MonoBehaviour
    {
        static ScreenFader instance;
        CanvasGroup group;
        Image img;
        Coroutine running;

        static ScreenFader I
        {
            get
            {
                if (instance) return instance;
                var go = new GameObject("ScreenFader");
                DontDestroyOnLoad(go);
                var c = go.AddComponent<Canvas>();
                c.renderMode = RenderMode.ScreenSpaceOverlay;
                c.sortingOrder = 30000; // over the loading cover and every screen
                instance = go.AddComponent<ScreenFader>();
                instance.group = go.AddComponent<CanvasGroup>();
                instance.group.alpha = 0;
                instance.group.blocksRaycasts = false;
                var img = instance.img = new GameObject("Black").AddComponent<Image>();
                img.transform.SetParent(go.transform, false);
                img.color = Color.black;
                img.raycastTarget = false;
                var rt = img.rectTransform;
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
                go.SetActive(false);
                return instance;
            }
        }

        public static bool Black => instance && instance.gameObject.activeSelf && instance.group.alpha > 0.99f;

        /// Fades to black (or `color`) over `seconds` (wait on it).
        public static IEnumerator ToBlack(float seconds, Color? color = null)
        {
            var f = I;
            f.Stop();
            f.img.color = color ?? Color.black;
            f.gameObject.SetActive(true);
            for (float t = 0; t < seconds; t += Time.unscaledDeltaTime) { f.group.alpha = t / seconds; yield return null; }
            f.group.alpha = 1;
        }

        /// Fades back in from black over `seconds` (runs by itself); nothing if not black.
        public static void FromBlack(float seconds)
        {
            if (!instance || !instance.gameObject.activeSelf) return;
            instance.Stop();
            instance.running = instance.StartCoroutine(instance.Out(seconds));
        }

        /// A quick dip through black into a screen and back out of it (Master Profile, Game Options; the
        /// timing is assumed, under a second as on Android): black, `whileBlack` (hide what it
        /// replaces), the screen starts and lays out under the cover, the cover lifts. When the screen
        /// closes it calls CloseCover, black again before it goes, and the cover lifts on what was under
        /// it (`afterBlack`: show it again).
        /// The screen runs in the caller's coroutine: the fader switches itself off once clear, and that
        /// stops every coroutine on it (a screen run here died with it: Back and Home did nothing).
        public static IEnumerator Through(IEnumerator screen, Action whileBlack = null, Action afterBlack = null)
        {
            yield return ToBlack(0.15f);
            whileBlack?.Invoke();
            var f = I;
            f.Stop();
            f.running = f.StartCoroutine(f.LiftLater(0.25f));
            through++;
            try { yield return screen; }
            finally { through--; }
            afterBlack?.Invoke();
            FromBlack(0.25f);
        }

        static int through;

        // a caller stopped mid-screen (a scene change) never runs its finally: start each scene at 0,
        // so a screen opened without Through never closes into black
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void ResetOnLoad() => UnityEngine.SceneManagement.SceneManager.sceneLoaded += (_, __) => through = 0;

        /// A screen's last step before it removes itself: black first when it was opened Through.
        public static IEnumerator CloseCover()
        {
            if (through > 0) yield return ToBlack(0.15f);
        }

        IEnumerator LiftLater(float seconds)
        {
            yield return null; yield return null; // the screen built and laid out under the cover
            yield return Out(seconds);
        }

        /// Gone at once (a screen that has its own cover).
        public static void Clear()
        {
            if (!instance) return;
            instance.Stop();
            instance.gameObject.SetActive(false);
        }

        void Stop() { if (running != null) StopCoroutine(running); running = null; }

        IEnumerator Out(float seconds)
        {
            float a0 = group.alpha;
            for (float t = 0; t < seconds; t += Time.unscaledDeltaTime) { group.alpha = a0 * (1 - t / seconds); yield return null; }
            group.alpha = 0;
            gameObject.SetActive(false);
            running = null;
        }
    }
}
