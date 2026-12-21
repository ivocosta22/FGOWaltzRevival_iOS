// A full-screen black fade that lives across scene loads: the dance fades to black, the menus load
// under it, and the next screen (the story text) fades in from it.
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
