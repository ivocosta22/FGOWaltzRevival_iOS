// First-run Master profile, as MasterProfileFirstSceneController runs it: on the original
// MasterProfileFirst scene (background, terminal effect, graphics panel), the SelectGender,
// NameEntry and BirthdayEntry prefabs, each confirmed in its own OkNgDialog, then the
// graphics quality. Saved to SaveStore.Profile with today's date as the entry date.
// Testing: env PROFILE_AUTO=1 fills in Female / "Master" / 12/22 / Standard by itself.
using System;
using System.Collections;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public static class ProfileSetup
    {
        public const string SceneName = "MasterProfileFirst";
        static readonly bool Auto = Environment.GetEnvironmentVariable("PROFILE_AUTO") == "1";
        // testing: PROFILE_DELAY=seconds keeps each screen up longer before the auto answer
        static readonly float AutoDelay = float.TryParse(Environment.GetEnvironmentVariable("PROFILE_DELAY"), out var d) ? d : 0f;

        // Strings from the original metadata.
        const string GenderAsk = "Your Gender has been set to\n「{0}」\nIs this okay?", GenderNote = "\n\n※ Your Gender can be changed later.";
        const string NameAsk = "Your Master Name has been set to\n「{0}」\nIs this okay?", NameNote = "\n\n※ Your Master Name can be\nchanged later.";
        const string BirthdayAsk = "Your Birthday was set to\n「{0}/{1}」\nIs this okay?\n\n<color={2}>*Once set, your Birthday cannot be changed.";
        const string GraphicsAsk = "Your Graphics Quality has been set to\n「{0}」\nIs this okay?\n\n※ Settings can be changed later.";
        const string InvalidDate = "Please enter a valid date.";
        static readonly string[] GraphicsNames = { "Low", "Standard", "High" };
        static readonly string[] GraphicsDescriptions = { "Set Graphics Quality to Low.", "Set Graphics Quality to Standard.", "Set Graphics Quality to High" };

        public static IEnumerator Run()
        {
            var load = SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Additive);
            yield return load;
            var scene = SceneManager.GetSceneByName(SceneName);
            Transform container = null;
            foreach (var r in scene.GetRootGameObjects())
            {
                if (r.name == "Container") container = r.transform;
                if (r.name == "GlobalController") r.SetActive(false); // its EventSystem would double ours
            }
            UIUtil.EnsureEventSystem();
            var canvas = container.Find("Canvas");
            var sceneCanvas = canvas.GetComponent<Canvas>();
            if (sceneCanvas.renderMode != RenderMode.ScreenSpaceOverlay) sceneCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            sceneCanvas.sortingOrder = 10;

            var p = SaveStore.Profile;
            int gender = 1;
            yield return Gender(g => gender = g);
            string name = null;
            yield return Name(n => name = n);
            int month = 0, day = 0;
            yield return Birthday((m, d) => { month = m; day = d; });
            int graphics = 0;
            yield return Graphics(canvas.Find("upperLayer"), g => graphics = g);

            var now = DateTime.Now;
            p.Gender = gender; p.Name = name; p.BirthMonth = month; p.BirthDay = day;
            p.EntryYear = now.Year; p.EntryMonth = now.Month; p.EntryDay = now.Day;
            SaveStore.Setting.Graphics = graphics;
            SaveStore.SaveAll();
            GraphicsQuality.Apply();
            Debug.Log($"[Profile] saved gender={gender} name={name} birthday={month}/{day} graphics={graphics}");
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        // ------------------------------------------------------------------ pieces

        static GameObject Open(GameObject prefab)
        {
            var go = UnityEngine.Object.Instantiate(prefab); // root-canvas prefabs: at the top level
            var c = go.GetComponent<Canvas>();
            if (c) c.sortingOrder = 20;
            foreach (var a in go.GetComponentsInChildren<Animator>(true)) a.enabled = UIUtil.KeepsPlaying(a);
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            FontFallback.UseSkip(go.transform, all: true);   // TextFont-B texts in their real face (FOT-Skip Std B)
            foreach (var t in go.GetComponentsInChildren<TMP_Text>(true))
                if (t.transform.parent && t.transform.parent.GetComponent<Button>()) FontFallback.Use(t);
            UIUtil.SetActive(go.transform, "OkNgDialog", false);
            return go;
        }

        /// The prefab's own OkNgDialog: answer with ok = true / false. yes-only when no == null.
        static IEnumerator Ask(Transform dialogRoot, string text, Action<bool> answer, bool okOnly = false, bool first = true)
        {
            dialogRoot.gameObject.SetActive(true);
            foreach (var a in dialogRoot.GetComponentsInChildren<Animator>(true)) a.enabled = UIUtil.KeepsPlaying(a);
            foreach (var cg in dialogRoot.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            const string c = "Layout/Window/Contents";
            var desc = UIUtil.Find(dialogRoot, $"{c}/Description").GetComponent<TMP_Text>();
            FontFallback.UseSkip(desc.transform);
            desc.text = text;
            UIUtil.SetActive(dialogRoot, $"{c}/ButtonArea/NgButtonM", !okOnly);
            foreach (var b in new[] { "NgButtonM", "OkButtonM" })
                FontFallback.Use(UIUtil.Find(dialogRoot, $"{c}/ButtonArea/{b}/Text (TMP)")?.GetComponent<TMP_Text>());
            UIUtil.SetText(dialogRoot, $"{c}/ButtonArea/OkButtonM/Text (TMP)", okOnly ? "OK" : "Yes");
            bool? result = null;
            UIUtil.OnClick(dialogRoot, $"{c}/ButtonArea/NgButtonM", () => result = false);
            UIUtil.OnClick(dialogRoot, $"{c}/ButtonArea/OkButtonM", () => result = true);
            // Android: Yes on these confirmations is the big decide sound (SYSTEM_OK2), not the tap
            var okSe = UIUtil.Find(dialogRoot, $"{c}/ButtonArea/OkButtonM")?.GetComponent<Dress.UI.Common.ButtonSePlayer>();
            if (okSe && !okOnly && first) okSe.clickSe = Dress.Core.Sound.SeConstants.SYSTEM_OK2;
            float t = 0;
            while (result == null && !(Auto && (t += Time.deltaTime) > 1f)) yield return null;
            dialogRoot.gameObject.SetActive(false);
            answer(result ?? true);
        }

        /// SelectGender. From the Master Profile (first = false) it opens on the present choice, can be
        /// cancelled (done isn't called) and leaves out the notes about changing it later.
        public static IEnumerator Gender(Action<int> done, bool first = true, int current = 1)
        {
            var go = Open(StoryCatalog.SelectGenderPrefab);
            var t = go.transform;
            FontFallback.Use(UIUtil.Find(t, "SafeArea/Information/Text (TMP)")?.GetComponent<TMP_Text>());
            UIUtil.SetText(t, "SafeArea/Information/Text (TMP)", "Swipe to select your Gender." + (first ? "\n※ Your Gender can be changed later." : ""));
            UIUtil.SetActive(t, "SafeArea/Information/ButtonArea /CancelButton", !first); // first run: nothing to cancel back to
            bool cancelled = false;
            UIUtil.OnClick(t, "SafeArea/Information/ButtonArea /CancelButton", () => cancelled = true);
            var content = (RectTransform)UIUtil.Find(t, "SafeArea/Scroll View/Viewport/Content");
            var scroll = UIUtil.Find(t, "SafeArea/Scroll View").GetComponent<ScrollRect>();
            var pages = new[] { (RectTransform)content.Find("MasterM"), (RectTransform)content.Find("MasterF") };
            // the portraits keep their own proportions (the male one looked stretched in the 527x1500 box)
            foreach (var pg in pages) { var im = pg.Find("Image")?.GetComponent<Image>(); if (im) im.preserveAspect = true; }
            int index = current == 1 ? 1 : 0; // first run: Female, as the reference save's Gender 1
            bool decided = false;
            float Target(int i) => -pages[i].anchoredPosition.x + ((RectTransform)content.parent).rect.width * 0.5f - pages[i].rect.width * (0.5f - pages[i].pivot.x);
            // as the original: an endless carousel, each arrow always moves its own way (the other page is
            // put on the side being moved to), so Left from Male slides left to Female, and so on
            // the prefab's layout places the pages first (disabling it right away left them at the
            // prefab's raw positions, higher up); then the carousel moves them itself
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            var lg = content.GetComponent<LayoutGroup>(); if (lg) lg.enabled = false;
            var fitter = content.GetComponent<ContentSizeFitter>(); if (fitter) fitter.enabled = false;
            if (scroll) scroll.movementType = ScrollRect.MovementType.Unrestricted;
            float spacing = Mathf.Abs(pages[1].anchoredPosition.x - pages[0].anchoredPosition.x);
            if (spacing < 1f) spacing = pages[0].rect.width;
            content.anchoredPosition = new Vector2(Target(index), content.anchoredPosition.y);
            void Place(int dir)   // the other page beside the current one, dir -1 left / +1 right
            {
                var o = pages[1 - index]; var p0 = o.anchoredPosition;
                p0.x = pages[index].anchoredPosition.x + dir * spacing; o.anchoredPosition = p0;
            }
            // SelectGender: each page change plays SE 305 (SYSTEM_FLICK), as the tutorial pages
            void Flick() => Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.SYSTEM_FLICK);
            void Go(int dir) { Place(dir); index = 1 - index; Flick(); }
            UIUtil.OnClick(t, "SafeArea/Arrows/RightArrow", () => Go(+1));
            UIUtil.OnClick(t, "SafeArea/Arrows/LeftArrow", () => Go(-1));
            UIUtil.OnClick(t, "SafeArea/Information/ButtonArea /DecideButton", () => decided = true);
            // the drag: our own (the ScrollRect never got it on device); the content follows the finger,
            // a release past 15% of a page turns to the other one, otherwise it springs back
            if (scroll) scroll.enabled = false;
            var rootCanvas = content.GetComponentInParent<Canvas>().rootCanvas;
            bool pressed = false, dragging = false;
            float pressX = 0, startX = 0, dx = 0;
            bool OverButton(Vector2 p)
            {
                var es = UnityEngine.EventSystems.EventSystem.current;
                if (!es) return false;
                var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
                es.RaycastAll(new UnityEngine.EventSystems.PointerEventData(es) { position = p }, hits);
                foreach (var h in hits) if (h.gameObject.GetComponentInParent<Selectable>()) return true;
                return false;
            }
            float auto = 0;
            while (!cancelled)
            {
                float scale = rootCanvas ? rootCanvas.scaleFactor : 1f;
                if (Input.GetMouseButtonDown(0) && !OverButton(Input.mousePosition) && !t.Find("OkNgDialog").gameObject.activeInHierarchy)
                {
                    pressed = true; dragging = false; pressX = Input.mousePosition.x; startX = content.anchoredPosition.x; dx = 0;
                }
                if (pressed && Input.GetMouseButton(0))
                {
                    dx = (Input.mousePosition.x - pressX) / scale;
                    if (!dragging && Mathf.Abs(dx) > 12f) dragging = true;
                    if (dragging)
                    {
                        Place(dx > 0 ? -1 : +1);   // the other page on the side being revealed
                        var p = content.anchoredPosition; p.x = startX + dx; content.anchoredPosition = p;
                    }
                }
                else if (pressed)
                {
                    pressed = false;
                    if (dragging && Mathf.Abs(dx) > spacing * 0.15f) { index = 1 - index; Flick(); }
                    dragging = false;
                }
                if (!dragging)
                {
                    var pos = content.anchoredPosition;
                    pos.x = Mathf.Lerp(pos.x, Target(index), 1 - Mathf.Exp(-14f * Time.deltaTime));
                    content.anchoredPosition = pos;
                }
                if (Auto && (auto += Time.deltaTime) > 1.5f + AutoDelay) decided = true;
                if (decided)
                {
                    decided = false;
                    bool ok = false;
                    yield return Ask(t.Find("OkNgDialog"), string.Format(GenderAsk, index == 1 ? "Female" : "Male") + (first ? GenderNote : ""), r => ok = r, first: first);
                    if (ok) break;
                }
                yield return null;
            }
            UnityEngine.Object.Destroy(go);
            if (!cancelled) done(index == 1 ? 1 : 0);
        }

        /// NameEntry; first = false as in Gender.
        public static IEnumerator Name(Action<string> done, bool first = true, string current = "")
        {
            var go = Open(StoryCatalog.NameEntryPrefab);
            var t = go.transform;
            const string c = "SafeArea/Window/Contents";
            UIUtil.SetActive(t, $"{c}/ButtonLayout/CancelButtonM", !first);
            UIUtil.SetActive(t, $"{c}/Title/NameEntryTitle", first);
            UIUtil.SetActive(t, $"{c}/Title/NamaeHenkouTitle", !first);
            if (!first) UIUtil.SetText(t, $"{c}/InformationText", "※ Up to 12 characters can be entered.\n※ Emojis and device-specific characters cannot be used.");
            bool cancelled = false;
            UIUtil.OnClick(t, $"{c}/ButtonLayout/CancelButtonM", () => cancelled = true);
            var input = UIUtil.Find(t, $"{c}/InputField (TMP)").GetComponent<TMP_InputField>();
            input.characterLimit = 12;
            if (!first) input.text = current ?? "";
            FontFallback.Use(input.textComponent);
            bool decided = false;
            UIUtil.OnClick(t, $"{c}/ButtonLayout/DecideButtonM", () => decided = true);
            float auto = 0;
            string result = null;
            while (result == null && !cancelled)
            {
                if (Auto && (auto += Time.deltaTime) > 1f + AutoDelay) { input.text = "Master"; decided = true; }
                var name = input.text.Replace("​", "").Trim();
                if (decided)
                {
                    decided = false;
                    if (name.Length > 0)
                    {
                        bool ok = false;
                        yield return Ask(t.Find("OkNgDialog"), string.Format(NameAsk, name) + (first ? NameNote : ""), r => ok = r, first: first);
                        if (ok) result = name;
                    }
                }
                yield return null;
            }
            UnityEngine.Object.Destroy(go);
            if (result != null) done(result);
        }

        static IEnumerator Birthday(Action<int, int> done)
        {
            var go = Open(StoryCatalog.BirthdayEntryPrefab);
            var t = go.transform;
            // the title: one line in Name Entry's glowing title style, as on Android (the prefab's
            // 600-wide plain TitleText wraps "Set your Birthday")
            var title = UIUtil.Find(t, "SafeArea/InputArea/TitleText")?.GetComponent<TMP_Text>();
            if (title)
            {
                title.textWrappingMode = TextWrappingModes.NoWrap;
                ((RectTransform)title.transform).sizeDelta = new Vector2(1000, ((RectTransform)title.transform).sizeDelta.y);
                // the blue glowing title of the graphics panel (MasterProfileFirst, GraphicsPanel/Title/TitleText)
                TMP_Text src = null;
                foreach (var k in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                    if (k.name == "TitleText" && k.transform.parent && k.transform.parent.name == "Title"
                        && k.transform.parent.parent && k.transform.parent.parent.name == "GraphicsPanel") { src = k; break; }
                if (src)
                {
                    title.font = src.font;
                    title.fontSharedMaterial = src.fontSharedMaterial;
                    title.color = src.color;
                    title.enableVertexGradient = src.enableVertexGradient;
                    title.colorGradient = src.colorGradient;
                    title.fontStyle = src.fontStyle;
                    title.characterSpacing = src.characterSpacing;
                    Debug.Log($"[Profile] birthday title styled from the graphics title ({src.fontSharedMaterial?.name})");
                }
                else Debug.LogWarning("[Profile] graphics title not found for the birthday title");
            }
            var line = UIUtil.Find(t, "SafeArea/InputArea/InputLine");
            TMP_InputField month = null, day = null;
            foreach (Transform ch in line)
            {
                var f = ch.GetComponent<TMP_InputField>();
                if (!f) continue;
                if (month == null) month = f; else day = f;
            }
            foreach (var f in new[] { month, day }) { f.characterLimit = 2; f.contentType = TMP_InputField.ContentType.IntegerNumber; FontFallback.Use(f.textComponent); }
            bool decided = false;
            UIUtil.OnClick(t, "SafeArea/InputArea/DecideButtonM", () => decided = true);
            float auto = 0;
            int m = 0, d = 0;
            bool finished = false;
            while (!finished)
            {
                if (Auto && (auto += Time.deltaTime) > 1f + AutoDelay) { month.text = "12"; day.text = "22"; decided = true; }
                if (decided)
                {
                    decided = false;
                    int.TryParse(month.text.Replace("​", ""), out m);
                    int.TryParse(day.text.Replace("​", ""), out d);
                    if (m < 1 || m > 12 || d < 1 || d > DateTime.DaysInMonth(2000, m)) // 2000: Feb 29 allowed
                        yield return Ask(t.Find("OkNgDialog"), InvalidDate, _ => { }, okOnly: true);
                    else
                    {
                        bool ok = false;
                        yield return Ask(t.Find("OkNgDialog"), string.Format(BirthdayAsk, m, d, "#FF3C3C"), r => ok = r);
                        finished = ok;
                    }
                }
                yield return null;
            }
            UnityEngine.Object.Destroy(go);
            done(m, d);
        }

        static IEnumerator Graphics(Transform upper, Action<int> done)
        {
            var panel = upper.Find("GraphicsPanel");
            FontFallback.UseSkip(upper, all: true);
            panel.gameObject.SetActive(true);
            foreach (var a in panel.GetComponentsInChildren<Animator>(true)) a.enabled = UIUtil.KeepsPlaying(a);
            foreach (var cg in panel.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            foreach (var tx in panel.GetComponentsInChildren<TMP_Text>(true))
                if (tx.transform.parent && tx.transform.parent.GetComponent<Button>()) FontFallback.Use(tx);
            var slider = panel.Find("GraphicsSlider").GetComponent<Slider>();
            var desc = panel.Find("DescriptionText").GetComponent<TMP_Text>();
            slider.onValueChanged.RemoveAllListeners();
            slider.onValueChanged.AddListener(v => desc.text = GraphicsDescriptions[(int)v]);
            // UserSettingData.GraphicsInit: Low (Android's first run shows Low too)
            slider.SetValueWithoutNotify(0);
            desc.text = GraphicsDescriptions[0];
            UIUtil.OnClick(panel, "GraphicsInitButtonS", () => slider.value = 0);
            bool decided = false;
            UIUtil.OnClick(panel, "DesideButtonS", () => decided = true);
            float auto = 0;
            while (true)
            {
                if (Auto && (auto += Time.deltaTime) > 1f + AutoDelay) decided = true;
                if (decided)
                {
                    decided = false;
                    bool ok = false;
                    yield return Ask(upper.Find("OkNgDialog"), string.Format(GraphicsAsk, GraphicsNames[(int)slider.value]), r => ok = r);
                    if (ok) break;
                }
                yield return null;
            }
            panel.gameObject.SetActive(false);
            done((int)slider.value);
        }
    }
}
