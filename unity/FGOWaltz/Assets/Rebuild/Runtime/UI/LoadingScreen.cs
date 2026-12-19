// The loading screen between scenes (GameObject/LoadingBlack.prefab): the black cover, the bottom
// band, Fou jumping in the corner (its own Animator), "Loading" and the animated dots. It lives
// across scene loads, so a load started from one scene is covered until the next is ready.
// The prefab's root Animator (its fade in/out) is replaced by a CanvasGroup fade here.
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public class LoadingScreen : MonoBehaviour
    {
        static LoadingScreen instance;
        CanvasGroup group;
        Coroutine fading;
        float shownAt;

        public static bool Visible => instance && instance.group.alpha > 0.001f && instance.gameObject.activeSelf;

        /// Covers the screen at once (fade 0) or over <paramref name="fade"/> seconds.
        public static void Show(float fade = 0.2f, string status = "LOADING")
        {
            var s = I;
            if (!s) return;
            var st = s.transform.Find("SafeArea/StatusText");
            var tmp = st ? st.GetComponent<TMPro.TMP_Text>() : null;
            if (tmp) tmp.text = status;
            s.gameObject.SetActive(true);
            s.shownAt = Time.realtimeSinceStartup;
            s.FadeTo(1f, fade);
        }

        /// Fades out; the cover stays at least <paramref name="minShown"/> seconds so Fou's jump reads.
        public static void Hide(float fade = 0.3f, float minShown = 0.6f)
        {
            if (!instance || !instance.gameObject.activeSelf) return;
            float wait = Mathf.Max(0, minShown - (Time.realtimeSinceStartup - instance.shownAt));
            instance.FadeTo(0f, fade, wait);
        }

        public static IEnumerator WaitHidden()
        {
            while (Visible) yield return null;
        }

        static LoadingScreen I
        {
            get
            {
                if (instance) return instance;
                var cat = Data.ContentCatalog.I;
                var prefab = cat ? cat.loadingBlack : null;
                if (!prefab) { Debug.LogWarning("[Loading] no LoadingBlack prefab"); return null; }
                var go = Instantiate(prefab);
                go.name = "LoadingScreen";
                DontDestroyOnLoad(go);
                var canvas = go.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.overrideSorting = true;
                canvas.sortingOrder = 800;
                var root = go.GetComponent<Animator>();
                if (root) root.enabled = false;
                // the dots and Fou keep their own Animators
                UIUtil.FitLoadingFou(go.transform.Find("SafeArea/Image"));
                var blackout = go.transform.Find("Blackout");
                if (blackout) blackout.gameObject.SetActive(true);
                foreach (var g in go.GetComponentsInChildren<Graphic>(true)) g.raycastTarget = g.transform == blackout;
                instance = go.AddComponent<LoadingScreen>();
                instance.group = go.GetComponent<CanvasGroup>();
                if (!instance.group) instance.group = go.AddComponent<CanvasGroup>();
                instance.group.alpha = 0;
                instance.group.blocksRaycasts = true;
                instance.group.interactable = false;
                go.SetActive(false);
                return instance;
            }
        }

        void FadeTo(float target, float seconds, float delay = 0)
        {
            if (fading != null) StopCoroutine(fading);
            if (!isActiveAndEnabled) { group.alpha = target; return; }
            fading = StartCoroutine(Fade(target, seconds, delay));
        }

        IEnumerator Fade(float target, float seconds, float delay)
        {
            if (delay > 0) yield return new WaitForSecondsRealtime(delay);
            float from = group.alpha;
            for (float t = 0; t < seconds; t += Time.unscaledDeltaTime)
            {
                group.alpha = Mathf.Lerp(from, target, t / seconds);
                yield return null;
            }
            group.alpha = target;
            fading = null;
            if (target <= 0) gameObject.SetActive(false);
        }
    }
}
