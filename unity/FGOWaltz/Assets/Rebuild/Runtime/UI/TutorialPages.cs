// The original "How to Play" page view (Scenes/Tutorial/TutorialPageView.prefab) as
// TutorialPageView runs it: a group of TutorialConstants steps sharing a name prefix
// (Step1_2 -> Step1_2_1..Step1_2_5), each with its TutorialSetting text and its
// Scenes/Tutorial/Texture/<step> image. Arrows or a swipe turn pages; Close appears once
// every page was seen, or at once when closeFirst (TutorialManager.DisplayPageView's
// isCloseFirst: the pages were seen before).
// Testing: env TUTORIAL_AUTO=1 turns a page a second and closes at the end.
using System;
using System.Collections;
using System.Collections.Generic;
using Dress.Scenes.Tutorial;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public static class TutorialPages
    {
        static readonly bool Auto = Environment.GetEnvironmentVariable("TUTORIAL_AUTO") == "1";

        /// Pages of a group, e.g. "Step1_2" (How to Play) or "Step3_1" (clear conditions).
        public static List<TutorialConstants> Group(string prefix)
        {
            var list = new List<TutorialConstants>();
            foreach (TutorialConstants s in Enum.GetValues(typeof(TutorialConstants)))
                if (s.ToString().StartsWith(prefix + "_")) list.Add(s);
            return list;
        }

        public static IEnumerator Show(string prefix, Transform parent = null, bool closeFirst = false, TutorialConstants? extra = null)
        {
            var steps = Group(prefix);
            if (extra.HasValue && !steps.Contains(extra.Value)) steps.Add(extra.Value);
            var prefab = StoryCatalog.TutorialPagePrefab;
            if (steps.Count == 0 || prefab == null) { Debug.LogWarning($"[Tutorial] {prefix}: no pages"); yield break; }
            // the page view is a screen-space canvas of its own: inside another canvas it would keep
            // its world scale and vanish, so it then stays a root object
            if (parent && parent.GetComponentInParent<Canvas>(true)) parent = null;
            var go = UnityEngine.Object.Instantiate(prefab, parent);
            var t = go.transform;
            var canvas = go.GetComponent<Canvas>();
            if (canvas) { canvas.overrideSorting = true; canvas.sortingOrder = 80; }
            foreach (var a in go.GetComponentsInChildren<Animator>(true)) a.enabled = UIUtil.KeepsPlaying(a);
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            const string c = "SafeArea/Layout/Contents";
            var image = UIUtil.Find(t, $"{c}/Image").GetComponent<Image>();
            var desc = UIUtil.Find(t, "SafeArea/Layout/Window/TextArea").GetComponent<TMP_Text>();
            var pageText = UIUtil.Find(t, $"{c}/PageArea").GetComponent<TMP_Text>();
            var close = UIUtil.Find(t, $"{c}/Image/BackButton").gameObject;
            var closeText = close.GetComponentInChildren<TMP_Text>(true);
            FontFallback.Use(closeText);
            if (closeText) closeText.color = Color.black;   // black on the white button, as on Android
            int current = 0;
            var seen = new bool[steps.Count];
            bool closed = false;
            void ShowPage(int i)
            {
                int next = Mathf.Clamp(i, 0, steps.Count - 1);
                // TutorialPageView: SE 305 (SYSTEM_FLICK) on each page turn
                if (seen[0] && next != current) Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.SYSTEM_FLICK);
                current = next;
                seen[current] = true;
                var s = steps[current];
                var sprite = StoryCatalog.GetTutorialImage(s.ToString());
                image.sprite = sprite;
                image.enabled = sprite != null;
                desc.text = StoryCatalog.GetTutorialText((int)s, out var align);
                desc.alignment = (TextAlignmentOptions)align;
                pageText.text = $"{current + 1}/{steps.Count}";
                UIUtil.SetActive(t, "SafeArea/Arrows/LeftArrow", current > 0);
                UIUtil.SetActive(t, "SafeArea/Arrows/RightArrow", current < steps.Count - 1);
                close.SetActive(closeFirst || Array.TrueForAll(seen, x => x));
            }
            UIUtil.OnClick(t, "SafeArea/Arrows/LeftArrow", () => ShowPage(current - 1));
            UIUtil.OnClick(t, "SafeArea/Arrows/RightArrow", () => ShowPage(current + 1));
            UIUtil.OnClick(t, $"{c}/Image/BackButton", () => closed = true);
            UIUtil.EnsureEventSystem();
            ShowPage(0);
            // as ModalManager opens it (timed on Android over the Exhibition): the dark layer, the view's
            // own background 8 frames later, then the card
            var motion = WindowMotion.Add(go);
            motion.Hide();
            WindowMotion.AddBackdrop(t);
            var own = UIUtil.Find(t, "Background").gameObject;
            own.SetActive(false);
            yield return new WaitForSecondsRealtime(8 / 60f);
            own.SetActive(true);
            yield return new WaitForSecondsRealtime(6 / 60f);
            motion.Open();
            Debug.Log($"[Tutorial] {prefix}: {steps.Count} pages");

            // swipe: the original turns a page past swipeThreshold (0.1 of the screen width)
            float downX = 0; bool down = false;
            float timer = 0;
            while (!closed)
            {
                if (Input.GetMouseButtonDown(0)) { down = true; downX = Input.mousePosition.x; }
                if (down && Input.GetMouseButtonUp(0))
                {
                    down = false;
                    float dx = (Input.mousePosition.x - downX) / Screen.width;
                    if (dx < -0.1f) ShowPage(current + 1);
                    else if (dx > 0.1f) ShowPage(current - 1);
                }
                if (Auto && current == 0 && timer < 0.5f && timer + Time.deltaTime >= 0.5f)
                {
                    yield return new WaitForEndOfFrame();
                    var tex = ScreenCapture.CaptureScreenshotAsTexture();
                    System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.persistentDataPath, $"menu_tut_{prefix}.png"), tex.EncodeToPNG());
                    UnityEngine.Object.Destroy(tex);
                }
                if (Auto && (timer += Time.deltaTime) > 1f)
                {
                    timer = 0;
                    if (current < steps.Count - 1) ShowPage(current + 1); else closed = true;
                }
                yield return null;
            }
            bool gone = false;
            motion.Close(() => gone = true);
            while (!gone) yield return null;
            UnityEngine.Object.Destroy(go);
        }
    }
}
