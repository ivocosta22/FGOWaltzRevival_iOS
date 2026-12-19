// The original guidance mask (Scenes/Tutorial/TutorialScreenMask.prefab, TutorialScreenMaskController):
// the screen dims (black, alpha 0.94) except a hole over the target, which stays tappable; the
// step's TutorialSetting text and, when displayTouchIcon is set, the touch arrow point at it.
// The prefab cuts the hole with Coffee.UnmaskForUGUI, which is a stub here, so the dim layer is
// rebuilt as four panels around the target. The caller closes or retargets it when the target's
// action happens.
// Testing: env TUTORIAL_AUTO=1 captures menu_ovl_<step>.png and presses the target after 1.5 s.
using System;
using System.Collections;
using Dress.Scenes.Tutorial;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public class TutorialOverlay : MonoBehaviour
    {
        static readonly bool Auto = Environment.GetEnvironmentVariable("TUTORIAL_AUTO") == "1";
        static readonly Color Dim = new Color(0, 0, 0, 0.9411765f);
        const float HolePadding = 0f, TextHeight = 200f, TextGap = 120f;

        TutorialConstants step;
        RectTransform contents, target, description, touchEffect;
        TMP_Text descText;
        readonly RectTransform[] panels = new RectTransform[4];
        float autoTimer;
        bool captured;

        public bool Closed { get; private set; }

        static readonly System.Collections.Generic.List<TutorialOverlay> open = new();

        /// Every mask down (a quest starts from the guided dialog, the scene moves on).
        public static void CloseAll()
        {
            foreach (var o in open.ToArray()) if (o) o.Close();
            open.Clear();
        }

        public static TutorialOverlay Open(TutorialConstants step, RectTransform target = null, bool noText = false)
        {
            var prefab = StoryCatalog.TutorialMaskPrefab;
            var canvas = UIUtil.MakeCanvas($"TutorialOverlay {step}", 90);
            var o = canvas.gameObject.AddComponent<TutorialOverlay>();
            o.step = step;
            open.Add(o);
            WorldBlur.Set(o, true); // the world behind, the hole included
            var go = Instantiate(prefab, canvas.transform, false);
            // the prefab is a nested canvas here; stretch it over ours
            Destroy(go.GetComponent<GraphicRaycaster>());
            Destroy(go.GetComponent<CanvasScaler>());
            var nested = go.GetComponent<Canvas>(); if (nested) Destroy(nested);
            var rt = (RectTransform)go.transform;
            rt.localScale = Vector3.one;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            foreach (var a in go.GetComponentsInChildren<Animator>(true)) a.enabled = false;
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            var touchAnim = UIUtil.Find(go.transform, "Contents/TouchEffect")?.GetComponent<Animator>();
            if (touchAnim) touchAnim.enabled = true;

            o.contents = (RectTransform)UIUtil.Find(go.transform, "Contents");
            UIUtil.SetActive(go.transform, "Contents/Mask", false); // stencil mask + Unmask stub
            for (int i = 0; i < 4; i++)
            {
                var p = new GameObject($"Dim{i}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                p.transform.SetParent(o.contents, false);
                p.transform.SetSiblingIndex(i);
                p.GetComponent<Image>().color = Dim;
                var prt = (RectTransform)p.transform;
                prt.anchorMin = prt.anchorMax = new Vector2(0.5f, 0.5f);
                prt.pivot = Vector2.zero;
                o.panels[i] = prt;
            }

            // noText: a screen mask whose step's text belongs to a page (SetScreenMask(Step3_2) over the
            // quest list: Android shows no text there; Step3_2's text is the "Game Options" page)
            string text = StoryCatalog.GetTutorialText((int)step, out var align);
            if (noText) text = "";
            var desc = UIUtil.Find(go.transform, "Contents/Description").GetComponent<TMP_Text>();
            desc.text = text;
            desc.alignment = (TextAlignmentOptions)align;
            desc.raycastTarget = false;
            FontFallback.Use(desc);
            o.description = desc.rectTransform;
            // the prefab's 920 box wraps the longer hints (Step3_2) mid-line; their own line breaks suffice
            o.description.sizeDelta = new Vector2(1040, o.description.sizeDelta.y);
            o.descText = desc;
            o.touchEffect = (RectTransform)UIUtil.Find(go.transform, "Contents/TouchEffect");
            foreach (var g in o.touchEffect.GetComponentsInChildren<Graphic>(true)) g.raycastTarget = false;
            o.Retarget(target);
            Debug.Log($"[Tutorial] overlay {step}{(target ? $" on {target.name}" : "")}: \"{text.Replace("\n", " ")}\"");
            return o;
        }

        public void Retarget(RectTransform t)
        {
            target = t;
            autoTimer = 0;
            captured = false;
            touchEffect.gameObject.SetActive(t != null && StoryCatalog.GetTutorialTouchIcon((int)step));
            Layout();
        }

        public void Close()
        {
            if (Closed) return;
            Closed = true;
            open.Remove(this);
            WorldBlur.Set(this, false);
            Destroy(gameObject);
        }

        void OnDestroy() { if (!Closed) { Closed = true; open.Remove(this); WorldBlur.Set(this, false); } }

        void LateUpdate()
        {
            if (Closed) return;
            Layout(); // the target may slide or scroll
            if (!Auto) return;
            autoTimer += Time.unscaledDeltaTime;
            if (!captured && autoTimer > 1f) { captured = true; StartCoroutine(Capture()); }
            if (autoTimer > 1.5f)
            {
                autoTimer = float.MinValue;
                var b = target ? AutoButton() : null;
                if (b) b.onClick.Invoke();
            }
        }

        // what a player would press in a panel target: the topmost button in the middle of the
        // hole (the scrollbar's arrow buttons sit at its edge)
        Button AutoButton()
        {
            var own = target.GetComponent<Button>();
            if (own) return own;
            var hole = HoleRect(target);
            Button best = null; float bestY = float.MinValue;
            foreach (var b in target.GetComponentsInChildren<Button>())
            {
                var r = HoleRect((RectTransform)b.transform);
                if (Mathf.Abs(r.center.x - hole.center.x) > hole.width / 4 || r.center.y <= bestY) continue;
                best = b; bestY = r.center.y;
            }
            return best;
        }

        IEnumerator Capture()
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.persistentDataPath, $"menu_ovl_{step}.png"), tex.EncodeToPNG());
            Destroy(tex);
        }

        void Layout()
        {
            var r = contents.rect;
            Rect hole;
            if (target == null || !target.gameObject.activeInHierarchy) hole = new Rect(r.center, Vector2.zero);
            else hole = HoleRect(target);
            hole.xMin = Mathf.Max(r.xMin, hole.xMin); hole.xMax = Mathf.Min(r.xMax, hole.xMax);
            hole.yMin = Mathf.Max(r.yMin, hole.yMin); hole.yMax = Mathf.Min(r.yMax, hole.yMax);
            Place(panels[0], r.xMin, r.yMin, r.xMax, hole.yMin);       // below
            Place(panels[1], r.xMin, hole.yMax, r.xMax, r.yMax);       // above
            Place(panels[2], r.xMin, hole.yMin, hole.xMin, hole.yMax); // left
            Place(panels[3], hole.xMax, hole.yMin, r.xMax, hole.yMax); // right

            // the text sits at a fixed height (measured on Android: 200 above the centre)
            // and moves above the hole when it would cover it (Step2_4 on the quest list)
            float textH = descText.preferredHeight;
            float y = r.center.y + TextHeight;
            if (target != null && y - textH / 2 < hole.yMax && y + textH / 2 > hole.yMin)
                y = hole.yMax + TextGap + textH / 2;
            description.anchoredPosition = new Vector2(0, y - r.center.y);
            // the touch arrow points down onto the top edge of the hole
            if (target != null) touchEffect.anchoredPosition = new Vector2(hole.center.x, hole.yMax + 20) - r.center;
        }

        Rect HoleRect(RectTransform t)
        {
            var corners = new Vector3[4];
            t.GetWorldCorners(corners);
            var c = t.GetComponentInParent<Canvas>()?.rootCanvas;
            Camera cam = c != null && c.renderMode != RenderMode.ScreenSpaceOverlay ? c.worldCamera : null;
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
            foreach (var w in corners)
            {
                var sp = RectTransformUtility.WorldToScreenPoint(cam, w);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(contents, sp, null, out var lp);
                min = Vector2.Min(min, lp); max = Vector2.Max(max, lp);
            }
            return Rect.MinMaxRect(min.x - HolePadding, min.y - HolePadding, max.x + HolePadding, max.y + HolePadding);
        }

        void Place(RectTransform p, float x0, float y0, float x1, float y1)
        {
            var c = contents.rect.center;
            p.anchoredPosition = new Vector2(x0, y0) - c;
            p.sizeDelta = new Vector2(Mathf.Max(0, x1 - x0), Mathf.Max(0, y1 - y0));
        }
    }
}
