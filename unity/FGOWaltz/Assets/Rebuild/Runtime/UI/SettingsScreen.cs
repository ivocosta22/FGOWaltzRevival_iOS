// The original GameOption screen (Scenes/GameOption/GameOption.prefab):
//   Volume: BGM / SE / Voice sliders (0–10, int), a reset button.
//   Graphics: a slider (0 Low, 1 Standard, 2 High), description text, a reset button.
//   Back button closes the screen.
// UserSettingData stores the values; SaveStore persists them.
using System;
using System.Collections;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public static class SettingsScreen
    {
        static readonly string[] GraphicsDesc = { "Set Graphics Quality to Low", "Set Graphics Quality to Standard", "Set Graphics Quality to High" };

        /// The character whose line previews the VOICE volume: the Home dress or the dance's lead
        /// (set by HomeScreen / DancePrototype); Mash when neither has run.
        public static string VoiceDress;

        public static IEnumerator Show(Transform parent = null, int sortingOrder = 70)
        {
            var prefab = ContentCatalog.I.gameOptionPrefab;
            if (prefab == null) { Debug.LogWarning("[Settings] prefab missing"); yield break; }
            var canvas = UIUtil.MakeCanvas("Settings", sortingOrder);
            var go = UnityEngine.Object.Instantiate(prefab, canvas.transform, false);
            var t = go.transform;
            foreach (var gr in go.GetComponentsInChildren<GraphicRaycaster>(true)) UnityEngine.Object.Destroy(gr);
            foreach (var cs in go.GetComponentsInChildren<CanvasScaler>(true)) UnityEngine.Object.Destroy(cs);
            foreach (var nc in go.GetComponentsInChildren<Canvas>(true)) UnityEngine.Object.Destroy(nc);
            var rt = (RectTransform)t;
            rt.localScale = Vector3.one;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            foreach (var a in go.GetComponentsInChildren<Animator>(true)) a.enabled = false;
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            UIUtil.EnsureEventSystem();

            var setting = SaveStore.Setting;
            const string vol = "Container/SafeArea/Layout/VolumePanel/Layout";
            const string gfx = "Container/SafeArea/Layout/GraphicsPanel";

            var bgmSlider = UIUtil.Find(t, $"{vol}/BGM/BgmSlider")?.GetComponent<Slider>();
            var seSlider = UIUtil.Find(t, $"{vol}/SE/SeSlider")?.GetComponent<Slider>();
            var voiceSlider = UIUtil.Find(t, $"{vol}/Voice/VoiceSlider")?.GetComponent<Slider>();
            var bgmText = UIUtil.Find(t, $"{vol}/BGM/BgmValueText (TMP)")?.GetComponent<TMP_Text>();
            var seText = UIUtil.Find(t, $"{vol}/SE/SeValueText (TMP)")?.GetComponent<TMP_Text>();
            var voiceText = UIUtil.Find(t, $"{vol}/Voice/VoiceValueText (TMP)")?.GetComponent<TMP_Text>();
            var gfxSlider = UIUtil.Find(t, $"{gfx}/GraphicsSlider")?.GetComponent<Slider>();
            var descText = UIUtil.Find(t, $"{gfx}/DescriptionText")?.GetComponent<TMP_Text>();

            bool quiet = true;   // no previews while the sliders are set up or reset
            void SetupSlider(Slider s, TMP_Text vt, int value, int max, Action<int> onChange)
            {
                if (s == null) return;
                s.wholeNumbers = true; s.minValue = 0; s.maxValue = max;
                s.value = value;
                if (vt) vt.text = value.ToString();
                s.onValueChanged.AddListener(v =>
                {
                    int iv = Mathf.RoundToInt(v);
                    if (vt) vt.text = iv.ToString();
                    onChange(iv);
                });
            }

            SetupSlider(bgmSlider, bgmText, setting.BgmVolume, 10, v => setting.BgmVolume = v);
            // GameOptionLayerController.Awake: SE plays SE 301 (SYSTEM_OK) at the new volume; VOICE stops
            // the line and plays voice 1032 ("Let's dance, Master!")
            SetupSlider(seSlider, seText, setting.SeVolume, 10, v =>
            {
                setting.SeVolume = v;
                if (!quiet) Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.SYSTEM_OK);
            });
            SetupSlider(voiceSlider, voiceText, setting.VoiceVolume, 10, v =>
            {
                setting.VoiceVolume = v;
                if (!quiet) Rebuild.Audio.Sound.Voice(string.IsNullOrEmpty(VoiceDress) ? "Ch001_0001" : VoiceDress, 1032);
            });
            quiet = false;

            if (gfxSlider)
            {
                gfxSlider.wholeNumbers = true; gfxSlider.minValue = 0; gfxSlider.maxValue = 2;
                gfxSlider.value = setting.Graphics;
                if (descText) descText.text = GraphicsDesc[Mathf.Clamp(setting.Graphics, 0, 2)];
                gfxSlider.onValueChanged.AddListener(v =>
                {
                    int iv = Mathf.RoundToInt(v);
                    setting.Graphics = iv;
                    if (descText) descText.text = GraphicsDesc[Mathf.Clamp(iv, 0, 2)];
                });
            }

            // reset buttons
            UIUtil.OnClick(t, $"{vol}/VolumeInitButtonS", () =>
            {
                setting.BgmVolume = 7; setting.SeVolume = 7; setting.VoiceVolume = 7;
                quiet = true;
                if (bgmSlider) bgmSlider.value = 7;
                if (seSlider) seSlider.value = 7;
                if (voiceSlider) voiceSlider.value = 7;
                quiet = false;
            });
            UIUtil.OnClick(t, $"{gfx}/GraphicsInitButtonS", () =>
            {
                setting.Graphics = 0; // UserSettingData.GraphicsInit: Low
                if (gfxSlider) gfxSlider.value = 0;
            });

            // the texts whose font asset's atlas is broken (TextFont-B) take the Skip face; the others keep
            // their own font and material, as on Android
            foreach (var tmp in go.GetComponentsInChildren<TMP_Text>(true))
            {
                string fn = tmp.font ? tmp.font.name : "";
                // TextFont-D and ButtonFont (FOT-NewRodin DB: Back, Return to Default) are intact and keep
                // their materials (ButtonFont's face texture: the dark blue Android shows)
                if (fn.StartsWith("TextFont-D") || fn.StartsWith("ButtonFont")) FontFallback.FixShader(tmp);
                else FontFallback.Use(tmp);
            }
            // SafeAreaContentFitter (a stub here): the content inside the screen's safe area, so Back
            // sits below the Dynamic Island instead of under it
            UIUtil.FitSafeArea(UIUtil.Find(t, "Container/SafeArea") as RectTransform);

            Rebuild.Extensions.AddSettingsRows(t);
            ScrollIfTall(t);

            bool closed = false;
            // BackButton sits under SafeArea (beside Layout) in the prefab; either place is accepted
            var back = t.Find("Container/SafeArea/BackButton") ?? t.Find("Container/SafeArea/Layout/BackButton");
            var backBtn = back ? back.GetComponent<Button>() : null;
            if (backBtn) backBtn.onClick.AddListener(() => closed = true);
            else Debug.LogWarning("[Settings] BackButton not found");
            Debug.Log($"[Settings] opened: BGM={setting.BgmVolume} SE={setting.SeVolume} Voice={setting.VoiceVolume} Graphics={setting.Graphics}");
            while (!closed && !HomeScreen.ClosingAll) yield return null;
            yield return ScreenFader.CloseCover(); // opened through black: it leaves through black too
            SaveStore.SaveAll();
            GraphicsQuality.Apply();
            Debug.Log($"[Settings] saved: BGM={setting.BgmVolume} SE={setting.SeVolume} Voice={setting.VoiceVolume} Graphics={setting.Graphics}");
            UnityEngine.Object.Destroy(canvas.gameObject);
        }

        /// Rows added through Extensions.SettingsRows can make the panel column taller than its 1920
        /// slot (it stacks from the top: UpperCenter, spacing 100). Then the column scrolls, in a
        /// viewport that starts where the slot starts and reaches the bottom of the safe area. When it
        /// fits, nothing changes.
        static void ScrollIfTall(Transform t)
        {
            var safe = UIUtil.Find(t, "Container/SafeArea") as RectTransform;
            var layout = UIUtil.Find(t, "Container/SafeArea/Layout") as RectTransform;
            if (!safe || !layout) return;
            LayoutRebuilder.ForceRebuildLayoutImmediate(layout);
            float slot = layout.rect.height, need = LayoutUtility.GetPreferredHeight(layout);
            if (need <= slot + 0.5f) return;
            float top = layout.anchoredPosition.y + slot * (1 - layout.pivot.y); // from the safe area's centre
            float width = layout.rect.width;

            var vp = new GameObject("ScrollViewport", typeof(RectTransform), typeof(RectMask2D), typeof(Image), typeof(ScrollRect));
            var vrt = (RectTransform)vp.transform;
            vrt.SetParent(safe, false);
            vrt.SetSiblingIndex(layout.GetSiblingIndex());
            vrt.anchorMin = new Vector2(0.5f, 0); vrt.anchorMax = new Vector2(0.5f, 0.5f); vrt.pivot = new Vector2(0.5f, 1);
            vrt.offsetMin = new Vector2(-width / 2, 40); vrt.offsetMax = new Vector2(width / 2, top);
            var hit = vp.GetComponent<Image>(); hit.color = Color.clear; // drags between the panels scroll too

            layout.SetParent(vrt, false);
            layout.anchorMin = layout.anchorMax = layout.pivot = new Vector2(0.5f, 1);
            layout.anchoredPosition = Vector2.zero;
            layout.sizeDelta = new Vector2(width, need);

            var sr = vp.GetComponent<ScrollRect>();
            sr.content = layout; sr.viewport = vrt;
            sr.horizontal = false; sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Elastic;
            sr.scrollSensitivity = 40;
        }
    }
}
