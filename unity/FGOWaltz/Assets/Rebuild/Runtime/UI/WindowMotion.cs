// A modal window's opening and closing (Common_Dialog_Anim: Common_Dialog_open / _close, 7 frames at
// 60 fps): the SafeArea's alpha, and Layout/Window from 0.75 up past 1 and back. Played here rather than
// by the prefab's Animator, which starts hidden and waits for triggers. Also the dark layer that
// ModalManager puts under every window (ModalBackdropKind.Dark: half black, measured on Android).
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public class WindowMotion : MonoBehaviour
    {
        const float Length = 7f / 60f, Peak = 0.05f, Settle = 0.1f, Small = 0.75f, Over = 1.0163f;

        CanvasGroup group;
        Transform window;
        float t = -1;
        bool closing;
        Action closed;

        public bool Closing => closing;

        public static WindowMotion Add(GameObject root)
        {
            var m = root.AddComponent<WindowMotion>();
            var area = root.transform.Find("SafeArea");
            if (area) { m.group = area.GetComponent<CanvasGroup>(); if (!m.group) m.group = area.gameObject.AddComponent<CanvasGroup>(); }
            m.window = root.transform.Find("SafeArea/Layout/Window");
            return m;
        }

        /// Hidden until Open.
        public void Hide() { t = -1; Apply(0, Small); }

        public void Open() { closing = false; t = 0; Apply(0, Small); }

        /// Plays the closing, then calls `done` (which destroys the window). Once only.
        public void Close(Action done)
        {
            if (closing) return;
            closing = true; closed = done; t = 0;
            if (!isActiveAndEnabled) Finish();
        }

        void Update()
        {
            if (t < 0) return;
            t += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f); // the frame that built the window is a long one
            float k = Mathf.Clamp01(t / Length);
            if (closing) Apply(1 - k, t < Peak ? Mathf.Lerp(1, Over, t / Peak) : Mathf.Lerp(Over, Small, (t - Peak) / (Length - Peak)));
            else Apply(k, t < Peak ? Mathf.Lerp(Small, Over, t / Peak) : Mathf.Lerp(Over, 1, (t - Peak) / (Settle - Peak)));
            if (k < 1) return;
            t = -1;
            if (closing) Finish();
        }

        void Apply(float alpha, float scale)
        {
            if (group) group.alpha = alpha;
            if (window) window.localScale = new Vector3(scale, scale, 1);
        }

        void Finish() { var c = closed; closed = null; c?.Invoke(); }

        // hidden with its parent while closing: the answer still arrives
        void OnDisable() { if (closing && gameObject.scene.isLoaded) Finish(); }

        /// The dark layer, first under the window's canvas; it also takes the taps meant for what is behind.
        public static void AddBackdrop(Transform canvas)
        {
            var go = new GameObject("Backdrop", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(canvas, false);
            go.transform.SetAsFirstSibling();
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(-100, -100); rt.offsetMax = new Vector2(100, 100);
            go.GetComponent<Image>().color = new Color(0, 0, 0, 0.5f);
        }
    }
}
