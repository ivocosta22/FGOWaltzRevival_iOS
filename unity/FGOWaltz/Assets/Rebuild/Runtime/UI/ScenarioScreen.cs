// Story text (Dress/Drama/NNN_scenario.txt) on the original LoadingWithScenario.prefab, as
// LoadingWithScenarioLayerController shows it before and after quests. Script format:
//   ##title                      scene name (not shown)
//   #bg Drama/BG/<sprite>        background image
//   #voice_play <id> [seconds]   voice Vo101_<id/1000>_<id%1000> (Resources/Voice); the seconds
//                                set how long the next text takes to appear
//   #chapter Drama/Chapter/<p>   chapter title card prefab, shown before the text goes on
//   #fade_color #rrggbb          colour of the fade-in
//   #animator / #button_disable  the ending's closing animation (not rebuilt; the text just ends)
//   text lines; a trailing '\' waits for a tap; a blank line starts a new paragraph.
// The page is cleared when the next paragraph would overflow the text box.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public class ScenarioScreen : MonoBehaviour
    {
        const float CharsPerSecond = 30f;
        /// Testing: env SCENARIO_AUTO=1 advances by itself (1 s per wait).
        static readonly bool Auto = Environment.GetEnvironmentVariable("SCENARIO_AUTO") == "1";

        Transform root;
        Image background;
        TextMeshProUGUI text;
        RectTransform marker;
        GameObject markerEnd, markerContinue, nextButton, loading, textArea;
        AudioSource voice;
        bool tapped, next, skippable = true;
        int scenarioId;

        const string ReadKey = "rb_readScenarios";
        static bool HasRead(int id) => Array.IndexOf(PlayerPrefs.GetString(ReadKey, "").Split(','), id.ToString()) >= 0;
        static void MarkRead(int id)
        {
            if (HasRead(id)) return;
            var s = PlayerPrefs.GetString(ReadKey, "");
            PlayerPrefs.SetString(ReadKey, s.Length == 0 ? id.ToString() : s + "," + id);
            PlayerPrefs.Save();
        }

        /// Next (which closes the story) is up from the first line only for a story read to its end
        /// before (LoadingWithScenarioLayerController's newOne / canSkip); a new one shows it once all
        /// the text is out (Android). Read stories are kept in PlayerPrefs.
        public static IEnumerator Play(int scenarioId, Transform parent)
        {
            var asset = StoryCatalog.GetScenario(scenarioId);
            if (asset == null) { Debug.LogWarning($"[Scenario] {scenarioId:000} not found"); yield break; }
            var go = Instantiate(StoryCatalog.ScenarioPrefab, parent);
            var s = go.AddComponent<ScenarioScreen>();
            s.scenarioId = scenarioId;
            s.skippable = HasRead(scenarioId);
            s.Setup(go.transform);
            ScreenFader.FromBlack(0.5f); // after the dance's fade to black
            Debug.Log($"[Scenario] {scenarioId:000}");
            // a story that opens on a chapter card (the Prologue) hears the card's own SE over silence
            // and the drama music only once the text comes up, as on Android
            s.musicAfterCard = OpensWithChapter(asset.text);
            if (s.musicAfterCard) Rebuild.Audio.Sound.StopBgm();
            else Rebuild.Audio.Sound.Bgm(Dress.Core.Sound.BgmConstants.BGM_DRAMA);
            yield return s.Run(asset.text);
            yield return ScreenFader.ToBlack(0.4f);
            Destroy(go);
        }

        bool musicAfterCard;

        static bool OpensWithChapter(string script)
        {
            foreach (var raw in script.Split('\n'))
            {
                var l = raw.Trim();
                if (l.Length == 0 || l.StartsWith("##")) continue;
                if (l.StartsWith("#chapter")) return true;
                if (!l.StartsWith("#") || l.StartsWith("#voice_play")) return false;   // text before any card
            }
            return false;
        }

        void Setup(Transform t)
        {
            root = t;
            GetComponent<Canvas>().sortingOrder = 50;
            foreach (var a in GetComponentsInChildren<Animator>(true)) a.enabled = false;
            foreach (var cg in GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            // "LOADING." with Fou over the background first, then the text panel (as on Android)
            loading = UIUtil.Find(t, "group/SafeArea/Loading").gameObject;
            UIUtil.FitLoadingFou(loading.transform.Find("Image"));
            foreach (var a in loading.GetComponentsInChildren<Animator>(true)) a.enabled = true;
            textArea = UIUtil.Find(t, "group/SafeArea/TextArea").gameObject;
            UIUtil.SetActive(t, "group/BgTransition", false);
            UIUtil.SetActive(t, "ScreenTransition", false);
            background = UIUtil.Find(t, "group/BackGround").GetComponent<Image>();
            text = UIUtil.Find(t, "group/SafeArea/TextArea/BgGray/Text (TMP)").GetComponent<TextMeshProUGUI>();
            // the prefab leaves the text 100 px wide (the original controller sizes it); fill the
            // grey panel (920 x 1690) with margins, from the top
            var trt = text.rectTransform;
            trt.anchorMin = new Vector2(0, 0); trt.anchorMax = new Vector2(1, 1); trt.pivot = new Vector2(0.5f, 1);
            // Android capture: text starts ~94 px in and ~230 px below the panel top, large and
            // widely spaced, ~60 px line pitch
            trt.offsetMin = new Vector2(94, 170); trt.offsetMax = new Vector2(-40, -259);
            text.textWrappingMode = TextWrappingModes.NoWrap;   // the script's own line breaks, as on Android
            text.alignment = TextAlignmentOptions.TopLeft;
            // measured on Android (1080-wide units): line 1 is 637 wide, lines 60.2 apart, the first
            // cap top 260 below the panel top, 95 in from its left
            text.fontSize = 35; text.characterSpacing = 19; text.lineSpacing = 52;
            // Android's story text has a soft dark shadow under the white letters
            var m = text.fontMaterial;
            if (m.HasProperty(ShaderUtilities.ID_UnderlayColor))
            {
                m.EnableKeyword(ShaderUtilities.Keyword_Underlay);
                m.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0, 0, 0, 0.75f));
                m.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0.4f);
                m.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.4f);
                m.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.6f);
                text.fontMaterial = m;
            }
            marker = (RectTransform)UIUtil.Find(t, "group/SafeArea/TextArea/BgGray/Text (TMP)/Maker");
            markerEnd = marker.Find("EndImage").gameObject;
            markerContinue = marker.Find("ContinueImage").gameObject;
            // the marker sprites are narrow diamonds in wider boxes (80x52, 70x62): keep their shape
            foreach (var mi in marker.GetComponentsInChildren<Image>(true)) mi.preserveAspect = true;
            // the markers bob up and down (EndImage controller), as in the original
            foreach (var a in marker.GetComponentsInChildren<Animator>(true)) a.enabled = true;
            nextButton = UIUtil.Find(t, "group/SafeArea/TextArea/BgGray/NextButtonS").gameObject;
            UIUtil.OnClick(t, "group/SafeArea/TextArea/BgGray/NextButtonS", () => { next = true; Debug.Log("[Scenario] Next"); });
            nextButton.SetActive(false);
            marker.gameObject.SetActive(false);
            text.text = "";
            voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.volume = SaveStore.VoiceVolume;
            UIUtil.EnsureEventSystem();
        }

        float esCheck;

        void Update()
        {
            if (Input.GetMouseButtonDown(0)) tapped = true;
            // Home loads under the story and can bring an EventSystem without an input module
            if ((esCheck -= Time.unscaledDeltaTime) <= 0) { esCheck = 1f; UIUtil.EnsureEventSystem(); }
        }

        IEnumerator Run(string script)
        {
            // the story font (TextFont-B) has no em dash (U+2014), so it drew as a gap; it has the
            // horizontal bar (U+2015), the same long line
            script = script.Replace("\u2014", "\u2015");
            loading.SetActive(false);
            textArea.SetActive(false);
            bool opened = false;

            string page = "";
            float pendingVoiceTime = 0;
            var segment = new System.Text.StringBuilder();
            bool paragraphBreak = false;
            foreach (var rawLine in script.Replace("\r", "").Split('\n'))
            {
                var line = rawLine;
                if (line.StartsWith("##")) continue;
                if (!opened && (line.StartsWith("#voice_play") || (!line.StartsWith("#") && line.Trim().Length > 0)))
                {
                    // after the chapter card and background: "LOADING." with Fou, then the text panel
                    opened = true;
                    if (musicAfterCard) { musicAfterCard = false; Rebuild.Audio.Sound.Bgm(Dress.Core.Sound.BgmConstants.BGM_DRAMA); }
                    loading.SetActive(true);
                    yield return new WaitForSeconds(Auto ? 0.2f : 1.2f);
                    loading.SetActive(false);
                    textArea.SetActive(true);
                    // LoadingWithScenarioLayerController: the text feeds by itself and Next (close) is
                    // up from the start, as on Android
                    nextButton.SetActive(skippable);
                    next = false;
                    // the scene-change cover must be gone once the text is up (seen stuck over the
                    // story after the tutorial dance on device)
                    if (LoadingScreen.Visible) { Debug.Log("[Scenario] loading cover still up: hiding it"); LoadingScreen.Hide(0.2f, 0f); }
                }
                if (line.StartsWith("#"))
                {
                    var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    switch (parts[0])
                    {
                        case "#bg":
                            var bg = StoryCatalog.GetBackground(System.IO.Path.GetFileName(parts[1]));
                            if (bg) background.sprite = bg;
                            break;
                        case "#voice_play":
                            // the previous line is heard out before the next one starts
                            while (voice.isPlaying && !next && !tapped) yield return null;
                            tapped = false;
                            PlayVoice(parts[1]);
                            pendingVoiceTime = parts.Length > 2 ? float.Parse(parts[2], CultureInfo.InvariantCulture) : 0;
                            break;
                        case "#chapter":
                            yield return Chapter(System.IO.Path.GetFileName(parts[1]));
                            break;
                        case "#fade_color":
                            break; // the fade-in itself is not rebuilt
                    }
                    continue;
                }
                if (line.Trim().Length == 0) { if (segment.Length == 0) paragraphBreak = page.Length > 0; else segment.Append('\n'); continue; }
                bool wait = line.EndsWith("\\");
                segment.Append(wait ? line.Substring(0, line.Length - 1) : line);
                if (!wait) { segment.Append('\n'); continue; }

                // one segment: type it in, then wait for a tap
                string add = (paragraphBreak ? "\n\n" : "") + segment.ToString();
                segment.Clear(); paragraphBreak = false;
                if (page.Length > 0 && Overflows(page + add)) { page = ""; add = add.TrimStart('\n'); }
                else if (page.Length > 0 && !add.StartsWith("\n")) add = "\n" + add;
                yield return Type(page, add, pendingVoiceTime);
                page += add;
                pendingVoiceTime = 0;
                yield return WaitTap(end: false);
                if (next) break;
            }
            // the end: marker and Next
            loading.SetActive(false);
            textArea.SetActive(true);
            ShowMarker(end: true); // the end marker (EndImage) once everything is shown, tapped through or not
            nextButton.SetActive(true);
            MarkRead(scenarioId);
            float waited = 0;
            while (!next && !(Auto && (waited += Time.deltaTime) > 1.5f)) yield return null;
            voice.Stop();
        }

        bool Overflows(string candidate)
        {
            var size = text.GetPreferredValues(candidate, text.rectTransform.rect.width, 0);
            var box = text.rectTransform.rect.height; // the bottom margin leaves room for the Next button
            return size.y > box;
        }

        IEnumerator Type(string before, string add, float seconds)
        {
            text.text = before;
            text.ForceMeshUpdate();
            int start = before.Length == 0 ? 0 : text.textInfo.characterCount;
            text.text = before + add;
            text.ForceMeshUpdate();
            int total = text.textInfo.characterCount;
            float duration = seconds > 0 ? Mathf.Min(seconds, (total - start) / 12f) : (total - start) / CharsPerSecond;
            marker.gameObject.SetActive(false);
            tapped = false;
            for (float t = 0; t < duration && !tapped && !next; t += Time.deltaTime)
            {
                text.maxVisibleCharacters = start + Mathf.CeilToInt((total - start) * t / duration);
                yield return null;
            }
            feedSkipped = tapped;   // feedSkiped: the player tapped through the typing
            tapped = false;
            text.maxVisibleCharacters = total;
        }

        bool feedSkipped;

        IEnumerator WaitTap(bool end)
        {
            // Android feeds on by itself (markerWaitTimeDefalut 0.2 s) and shows no marker; only
            // after a tap through the typing does the marker come up, until the line is heard out or
            // the next tap
            tapped = false;
            if (feedSkipped)
            {
                ShowMarker(end);
                for (float t = 0; !next && !tapped && (t < 0.2f || voice.isPlaying); t += Time.deltaTime) yield return null;
                marker.gameObject.SetActive(false);
            }
            else for (float t = 0; t < 0.2f && !next; t += Time.deltaTime) yield return null;
            tapped = false;
        }

        void ShowMarker(bool end)
        {
            text.ForceMeshUpdate();
            var info = text.textInfo;
            marker.gameObject.SetActive(true);
            markerEnd.SetActive(end);
            markerContinue.SetActive(!end);
            if (info.characterCount == 0) return;
            var last = info.characterInfo[info.characterCount - 1];
            // Maker is anchored to the text's top-left; put it after the last character's baseline
            var local = new Vector3(last.topRight.x, last.baseLine, 0);
            var rt = text.rectTransform;
            marker.anchoredPosition = new Vector2(local.x - rt.rect.xMin + 10f, local.y - rt.rect.yMax);
        }

        void PlayVoice(string idText)
        {
            if (!int.TryParse(idText, out var id)) return;
            var clip = Resources.Load<AudioClip>($"Voice/Vo101_{id / 1000:0000}_{id % 1000:000}");
            if (clip == null) { Debug.LogWarning($"[Scenario] voice {id} not found"); return; }
            voice.Stop();
            voice.clip = clip;
            voice.Play();
        }

        IEnumerator Chapter(string prefabName)
        {
            var prefab = StoryCatalog.GetChapter(prefabName);
            if (prefab == null) { Debug.LogWarning($"[Scenario] chapter {prefabName} not found"); yield break; }
            // The card's canvas is Screen Space - Camera: its ring (EF_Chapter_start_ring, a mesh whose
            // texture scroll fills the circle, SortingGroup 51) and glow particles (49/50) draw over the
            // canvas (order 9) only through a camera. Without one it fell back to an overlay that hid
            // them. Its own orthographic camera renders it into a texture shown where the card was.
            const int CardLayer = 31;
            var go = Instantiate(prefab);
            foreach (var tr in go.GetComponentsInChildren<Transform>(true)) tr.gameObject.layer = CardLayer;
            // the setlist emblems (icon_setlist_*_01/_02) were trimmed in the export and came out
            // stretched over their 490x490 slots (Act II's ~10% too tall); the card animations only
            // touch their colour
            foreach (var mark in new[] { "SetList_Mark/StartMark", "SetList_Mark/CrearMark" })
                ResultScreen.FitTrimmed(go.transform.Find(mark)?.GetComponent<Image>());
            var rt = new RenderTexture(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32);
            var camGo = new GameObject("ChapterCamera");
            camGo.transform.position = new Vector3(0, 20000, 0);
            var cardCam = camGo.AddComponent<Camera>();
            cardCam.orthographic = true; cardCam.orthographicSize = 5;
            cardCam.nearClipPlane = 0.3f; cardCam.farClipPlane = 1000;
            cardCam.clearFlags = CameraClearFlags.SolidColor; cardCam.backgroundColor = Color.black;
            cardCam.cullingMask = 1 << CardLayer;
            cardCam.targetTexture = rt;
            foreach (var cam in Camera.allCameras) if (cam != cardCam) cam.cullingMask &= ~(1 << CardLayer);
            var view = UIUtil.MakeCanvas("ChapterView", 60);
            var raw = new GameObject("Card", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            raw.transform.SetParent(view.transform, false);
            var rrt = raw.rectTransform; rrt.anchorMin = Vector2.zero; rrt.anchorMax = Vector2.one; rrt.offsetMin = rrt.offsetMax = Vector2.zero;
            raw.texture = rt; raw.raycastTarget = false;
            // ChapterLayerController.seId: 701 (DRAMA_SETLIST_1) on Start cards, 702 on End cards
            var ctl = go.GetComponentInChildren<Dress.Drama.ChapterLayerController>(true);
            int se = ctl ? (int)GameData.Field<Dress.Core.Sound.SeConstants>(ctl, "seId") : 0;
            if (se == 0) se = prefabName.StartsWith("End") ? (int)Dress.Core.Sound.SeConstants.DRAMA_SETLIST_2 : (int)Dress.Core.Sound.SeConstants.DRAMA_SETLIST_1;
            Rebuild.Audio.Sound.Se(se);
            var canvas = go.GetComponentInChildren<Canvas>();
            if (canvas) { canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = cardCam; }
            var anim = go.GetComponentInChildren<Animator>();
            // End cards (End_Chapter_*, 7 s) fade their own "white" layer in from 5 s to 6.5 s and hand
            // over to the story through white; Start cards fade out to dark
            bool endCard = prefabName.StartsWith("End");
            float limit = endCard ? 8f : 6f, t = 0;
            tapped = false;
            yield return null;
            while (t < limit && !tapped)
            {
                t += Time.deltaTime;
                if (anim != null && anim.runtimeAnimatorController != null && t > 0.5f)
                {
                    var st = anim.GetCurrentAnimatorStateInfo(0);
                    if (!st.loop && st.normalizedTime >= 1f) break;
                }
                yield return null;
            }
            tapped = false;
            // the card fades out to dark; Android holds that dark a moment before the story comes up
            var hold = ScreenFader.ToBlack(0f, endCard ? Color.white : Color.black);
            while (hold.MoveNext()) yield return hold.Current;
            Destroy(go);
            Destroy(view.gameObject);
            Destroy(camGo);
            rt.Release(); Destroy(rt);
            yield return new WaitForSeconds(Auto ? 0.1f : endCard ? CardWhiteHold : CardDarkHold);
            ScreenFader.FromBlack(0.4f);
        }

        const float CardDarkHold = 1.0f, CardWhiteHold = 0.3f;
    }
}
