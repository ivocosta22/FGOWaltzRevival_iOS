// Helpers for driving the original UI prefabs by object path.
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public static class UIUtil
    {
        /// The original canvases' CanvasScaler: 1080 x 1920, scale with screen size, match width.
        public static readonly Vector2 Reference = new Vector2(1080, 1920);

        /// SafeAreaContentFitter.ApplySafeArea: anchors a stretched rect to Screen.safeArea.
        public static void FitSafeArea(RectTransform rt)
        {
            if (!rt || Screen.width <= 0 || Screen.height <= 0) return;
            var a = Screen.safeArea;
            rt.anchorMin = new Vector2(a.xMin / Screen.width, a.yMin / Screen.height);
            rt.anchorMax = new Vector2(a.xMax / Screen.width, a.yMax / Screen.height);
        }

        /// The same for a screen the menu bar stays over: its bottom rises as much as the bar does
        /// (HomeScreen.FitBottomButtons), so the lists keep their distance to the opened menu.
        public static void FitMenuArea(RectTransform rt)
        {
            if (!rt) return;
            FitSafeArea(rt);
            if (Screen.safeArea.yMin > 0.5f) rt.offsetMin = new Vector2(rt.offsetMin.x, HomeScreen.LiftMargin);
        }

        public static Canvas MakeCanvas(string name, int order)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var c = go.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = order;
            var s = go.GetComponent<CanvasScaler>();
            s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            s.referenceResolution = Reference;
            s.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            s.matchWidthOrHeight = 0; // match width: the original layouts are portrait and width-bound
            EnsureEventSystem();
            return c;
        }

        /// An original modal prefab on its own canvas: its nested canvases and scalers removed,
        /// stretched to the screen, Animators off and CanvasGroups opaque (the opening animations
        /// would start hidden). Destroy the returned canvas to close it.
        public static Canvas Mount(GameObject prefab, string name, int order, out GameObject go)
        {
            var canvas = MakeCanvas(name, order);
            go = Object.Instantiate(prefab, canvas.transform, false);
            foreach (var gr in go.GetComponentsInChildren<GraphicRaycaster>(true)) Object.Destroy(gr);
            foreach (var cs in go.GetComponentsInChildren<CanvasScaler>(true)) Object.Destroy(cs);
            foreach (var nc in go.GetComponentsInChildren<Canvas>(true)) Object.Destroy(nc);
            var rt = (RectTransform)go.transform;
            rt.localScale = Vector3.one;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            foreach (var a in go.GetComponentsInChildren<Animator>(true)) a.enabled = UIUtil.KeepsPlaying(a);
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            return canvas;
        }

        /// MENU_RETURN_CAP=1: writes menu_{name}.png to Documents (call from a coroutine).
        public static System.Collections.IEnumerator Capture(string name)
        {
            if (System.Environment.GetEnvironmentVariable("MENU_RETURN_CAP") != "1") yield break;
            yield return new WaitForSecondsRealtime(0.4f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.persistentDataPath, $"menu_{name}.png"), tex.EncodeToPNG());
            Object.Destroy(tex);
        }

        /// Animators left running when a prefab's opening animations are switched off: the page and
        /// gender arrows' left-right bob (FlickArrow_Anim, anchored x only).
        public static bool KeepsPlaying(Animator a) => a && a.runtimeAnimatorController && a.runtimeAnimatorController.name == "FlickArrow_Anim";

        /// The loading Fou (LoadingBlack / LoadingWithScenario "Image", 220x200 at (-119, 9)): on
        /// Android it is drawn ~150x135 with its feet on the bottom line (y ~32).
        public static void FitLoadingFou(Transform image)
        {
            var rt = image as RectTransform;
            if (!rt) return;
            rt.sizeDelta = new Vector2(150, 136);
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, 32);
        }

        public static void EnsureEventSystem()
        {
            // an EventSystem from an original prefab or scene can come without an input module (seen
            // after the tutorial dance and on relaunch: "SafeArea/Menu", module none), and then no
            // button gets a click: give every live one a module
            var all = Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsSortMode.None);
            foreach (var es in all)
                if (!es.GetComponent<UnityEngine.EventSystems.BaseInputModule>())
                {
                    es.gameObject.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
                    Debug.Log($"[UI] input module added to the EventSystem on {es.name}");
                }
            if (all.Length > 0) return;
            new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
        }

        public static Transform Find(Transform root, string path)
        {
            var t = root.Find(path);
            if (t == null) Debug.LogWarning($"[UI] {root.name}: '{path}' not found");
            return t;
        }

        public static void SetText(Transform root, string path, string text)
        {
            var t = Find(root, path);
            if (t == null) return;
            var tmp = t.GetComponent<TMP_Text>();
            if (tmp != null) { tmp.text = text; return; }
            var ui = t.GetComponent<Text>();
            if (ui != null) { ui.text = text; return; }
            Debug.LogWarning($"[UI] {root.name}: '{path}' has no text component");
        }

        public static void SetActive(Transform root, string path, bool on)
        {
            var t = Find(root, path);
            if (t != null) t.gameObject.SetActive(on);
        }

        public static void SetFill(Transform root, string path, float amount)
        {
            var t = Find(root, path);
            var img = t ? t.GetComponent<Image>() : null;
            if (img == null) return;
            if (img.type == Image.Type.Filled) img.fillAmount = amount;
            else { var rt = (RectTransform)t; rt.localScale = new Vector3(Mathf.Clamp01(amount), 1, 1); rt.pivot = new Vector2(0, rt.pivot.y); }
        }

        public static void OnClick(Transform root, string path, System.Action action)
        {
            var t = Find(root, path);
            var b = t ? t.GetComponent<Button>() : null;
            if (b == null) { Debug.LogWarning($"[UI] {root.name}: '{path}' is not a button"); return; }
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(() => action());
        }
    }
}
