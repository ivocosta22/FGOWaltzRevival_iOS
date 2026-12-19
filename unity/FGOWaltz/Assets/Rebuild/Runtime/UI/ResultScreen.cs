// The original RESULT dialog (Scenes/Dance/Result.prefab) filled with a quest outcome.
// Its own scripts (DancePhaseResultComponent / DancePhaseResultReward) are stubs; the layout,
// rank images, mission panels and DP fields are driven here by object path.
using System;
using System.Collections;
using Dress.Core.Data;
using Rebuild.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public class ResultScreen : MonoBehaviour
    {
        static readonly string[] RankNames = { "", "C", "B", "A", "S", "SS", "SSS", "SSSS" };

        // QuestMasterData.missionString, reassembled from the metadata fragments
        public static string MissionSentence(MissionType type, int border) => type switch
        {
            MissionType.Tension => $"Raise Unison Lv. to「Lv.{border}」or higher.",
            MissionType.Perfect => $"Get a total of「{border}」or more Perfects.",
            MissionType.Combo => $"Achieve a combo of「{border}」or higher.",
            _ => "",
        };

        // The dialog has its own camera (layer 30), so the prefab's particle effects (FINISH, the rank
        // stamp, the GET bursts, the DP cards) draw over its UI as in the original's camera canvas.
        const int ResultLayer = 30;
        Camera resultCam;
        RenderTexture blurRt;
        bool skip, buttonShown;

        public static ResultScreen Show(GameObject prefab, QuestMasterData quest, PlayStats stats, QuestOutcome outcome, int[] previousBest, int totalDP, Action onNext)
        {
            var canvas = UIUtil.MakeCanvas("ResultCanvas", 0);
            var camGo = new GameObject("ResultCamera");
            camGo.transform.position = new Vector3(0, -20000, 0);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = 5;
            cam.nearClipPlane = 0.3f; cam.farClipPlane = 1000;
            cam.clearFlags = CameraClearFlags.Depth;
            cam.cullingMask = 1 << ResultLayer;
            cam.depth = 90;
            foreach (var c in Camera.allCameras) if (c != cam) c.cullingMask &= ~(1 << ResultLayer);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 100;
            var go = Instantiate(prefab, canvas.transform, false);
            foreach (var t in canvas.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = ResultLayer;
            var rs = canvas.gameObject.AddComponent<ResultScreen>();
            rs.resultCam = cam;
            rs.StartCoroutine(rs.Run(go.transform, quest, stats, outcome, previousBest, totalDP, onNext));
            return rs;
        }

        void OnDestroy()
        {
            if (resultCam) Destroy(resultCam.gameObject);
            ScreenBlur.Release(blurRt);
        }

        // a tap before Next fast-forwards the sequence (DancePhaseResult.RegisterCancel)
        void Update()
        {
            if (!buttonShown && (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))) skip = true;
        }

        IEnumerator Wait(float seconds)
        {
            for (float t = 0; t < seconds && !skip; t += Time.deltaTime) yield return null;
        }

        /// A sprite the export trimmed to its visible pixels (Img_Rank_*, the NEW RECORD label): the
        /// original kept its padding, so it drew at its own size inside the rect; stretched over the
        /// whole rect it came out wide. Drawn at its size, centred where the untrimmed sprite's centre
        /// (its pivot) was.
        public static void FitTrimmed(Image img)
        {
            if (!img || !img.sprite || img.type != Image.Type.Simple) return;
            var rt = img.rectTransform;
            if (rt.anchorMin != rt.anchorMax) return;
            // the authored rect, kept so a later sprite (a banner's new rank) fits from it again
            var o = img.GetComponent<TrimmedRect>();
            if (!o) { o = img.gameObject.AddComponent<TrimmedRect>(); o.size = rt.sizeDelta; o.pos = rt.anchoredPosition; o.pivot = rt.pivot; }
            var sp = img.sprite;
            Vector2 size = sp.rect.size, full = o.size;
            Vector2 centre = o.pos + Vector2.Scale(new Vector2(0.5f, 0.5f) - o.pivot, full);
            rt.pivot = new Vector2(0.5f, 0.5f);
            if (size.x >= full.x - 1 && size.y >= full.y - 1) { rt.sizeDelta = full; rt.anchoredPosition = centre; return; }
            rt.sizeDelta = size;
            rt.anchoredPosition = centre + (size * 0.5f - sp.pivot);
        }

        static string CardTitle(string what) =>
            what == "Clear" ? "Rank" : what.StartsWith("Mission") ? "Mission" : what.StartsWith("First play: ") ? what.Substring(12) : what;

        /// DancePhaseResult.PlayResultNomal + DancePhaseResultReward.Play, from the ISIL: the BGM and the
        /// FINISH particles, the world paused under ScreenEffectBlur, the Dark fade (Dark.anim, 50% black
        /// over 0.67 s), then the window (ResultWindowOpen: scale 0 to 1 in 0.33 s), the rank (Rank{X}:
        /// its image on at 0.083 s, its Animator and particles; when the clip ends SE 130/131/132 and the
        /// dancer's rank line 1021 + rank), the missions one by one (MissionPanel.Initialize, SE 133 on a
        /// new best, 18 frames apart: nextMissionWaitFrame), the DP cards one by one (MissionPoint.GetDPList:
        /// the rank's DP, then each mission's; SE 135 each, 2 frames apart), then Next.
        IEnumerator Run(Transform root, QuestMasterData quest, PlayStats stats, QuestOutcome o, int[] before, int totalDP, Action onNext)
        {
            var rt = (RectTransform)root;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            foreach (var a in root.GetComponentsInChildren<Animation>(true)) a.enabled = false; // legacy clips: timed here
            UIUtil.SetActive(root, "SafeArea/BattleFinish", false);
            Transform dark = null;
            foreach (Transform c in root)
                if (c.name == "OutofArea")
                {
                    var w = c.Find("WipeOut"); if (w) w.gameObject.SetActive(false);
                    var d = c.Find("Dark"); if (d) dark = d;
                }
            if (dark) dark.gameObject.SetActive(false);

            const string dlg = "SafeArea/ResultDialog/WindowBase";
            var window = UIUtil.Find(root, dlg);
            window.gameObject.SetActive(false);
            foreach (var cg in root.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            for (int r = 1; r < RankNames.Length; r++) UIUtil.SetActive(root, $"{dlg}/Rank/Image{RankNames[r]}", false);
            var list = UIUtil.Find(root, $"{dlg}/Mission/MissionList");
            string[] panels = { "MissionPanel", "MissionPanel (1)", "MissionPanel (2)" };
            foreach (var p in panels) UIUtil.SetActive(root, $"{dlg}/Mission/MissionList/{p}", false);
            if (list) list.gameObject.SetActive(true);
            var template = UIUtil.Find(root, $"{dlg}/RewardDP/DP Icon");
            var contents = UIUtil.Find(root, $"{dlg}/RewardDP/Contents");
            if (template) template.gameObject.SetActive(false);
            var button = UIUtil.Find(root, $"{dlg}/Button");
            if (button) button.gameObject.SetActive(false);
            UIUtil.SetText(root, $"{dlg}/Button/Text", "Next");
            int priorDP = totalDP - o.TotalDP;
            UIUtil.SetText(root, $"{dlg}/DP/GetDPTotalNum", "0");               // DisplayDPNum(0)
            UIUtil.SetText(root, $"{dlg}/DP/DPNum", priorDP.ToString());
            var finish = UIUtil.Find(root, "SafeArea/Finish");
            if (finish) finish.gameObject.SetActive(false);
            Debug.Log($"[Result] quest {quest.id}: rank {RankNames[o.rank]} (cleared {o.Cleared}), Lv {stats.UnisonLevel} perfects {stats.perfects} combo {stats.maxCombo}, DP +{o.TotalDP} = {totalDP}");

            Rebuild.Audio.Sound.Bgm(o.Cleared ? Dress.Core.Sound.BgmConstants.BGM_RESULT_SUCCESS : Dress.Core.Sound.BgmConstants.BGM_RESULT_FAIL, 0f);
            // FINISH (DancePhaseResult.PlayParticle + WaitEndParticle)
            if (finish)
            {
                finish.gameObject.SetActive(true);
                var ps = finish.GetComponent<ParticleSystem>();
                if (ps) ps.Play(true);
                for (float t = 0; t < 5.5f && ps && ps.IsAlive(true) && !skip; t += Time.deltaTime) yield return null;
                finish.gameObject.SetActive(false);
            }
            // the world paused and blurred (ScreenEffectBlur.StartBlur)
            yield return ScreenBlur.Capture(shot => blurRt = shot, resultCam);
            var blur = new GameObject("Blur", typeof(RectTransform), typeof(RawImage));
            blur.layer = ResultLayer;
            blur.transform.SetParent(root, false);
            blur.transform.SetAsFirstSibling();
            var brt = (RectTransform)blur.transform;
            brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one; brt.offsetMin = brt.offsetMax = Vector2.zero;
            var braw = blur.GetComponent<RawImage>(); braw.texture = blurRt; braw.raycastTarget = false;

            // Dark.anim: black, alpha 0 to 0.5 over 0.67 s
            Image darkImg = dark ? dark.GetComponentInChildren<Image>(true) : null;
            if (dark)
            {
                dark.gameObject.SetActive(true);
                if (darkImg) darkImg.gameObject.SetActive(true);
            }
            StartCoroutine(Fade(darkImg, 0.5f, 0.667f));

            // ResultWindowOpen: WindowBase scale 0 to 1 over 0.33 s
            window.gameObject.SetActive(true);
            for (float t = 0; t < 0.333f && !skip; t += Time.deltaTime)
            {
                float k = Mathf.Clamp01(t / 0.333f);
                window.localScale = Vector3.one * (1 - (1 - k) * (1 - k));
                yield return null;
            }
            window.localScale = Vector3.one;

            // Rank{X}: the image on at 0.083 s; the clip ends at 0.667 s
            yield return Wait(0.083f);
            var rankImage = UIUtil.Find(root, $"{dlg}/Rank/Image{RankNames[o.rank]}");
            if (rankImage)
            {
                foreach (var img in rankImage.GetComponentsInChildren<Image>(true)) FitTrimmed(img);
                rankImage.gameObject.SetActive(true);
            }
            yield return Wait(0.584f);
            Rebuild.Audio.Sound.Se(o.rank >= 5 ? Dress.Core.Sound.SeConstants.INGAME_RESULT_3
                : o.rank >= 2 ? Dress.Core.Sound.SeConstants.INGAME_RESULT_2 : Dress.Core.Sound.SeConstants.INGAME_RESULT_1);
            if (o.rank > 0) Rebuild.Audio.Sound.Voice(VoiceDress, 1021 + o.rank); // resultVoice: 1022 (C) .. 1028 (SSSS)

            // missions, one by one
            var missions = GameData.Missions(quest);
            var values = QuestRules.Parameters(stats);
            for (int i = 0; i < 3; i++)
            {
                var pt = UIUtil.Find(root, $"{dlg}/Mission/MissionList/{panels[i]}");
                if (!pt || i >= missions.Length) continue;
                yield return Wait(18 / 60f);
                var mp = pt.GetComponent<Dress.Scenes.DanceProgram.MissionPanel>();
                pt.gameObject.SetActive(true);
                if (mp) QuestInfoWindow.Fill(mp, missions[i], values[i], i, i == 0 ? stats.tension : -1, updateProc: true);
                if (!pt.gameObject.activeSelf) continue;
                // DisplayMissionGauge: Initialize(newRecord: the best before < this play), SE 133 once
                bool newRecord = values[i] > QuestRules.StoredValue(before, i);
                var nr = pt.Find("NewRecordEffect");
                if (nr)
                {
                    FitTrimmed(nr.GetComponent<Image>());
                    nr.gameObject.SetActive(newRecord);
                }
                if (newRecord) Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.INGAME_RESULT_NEW_RECORD);
            }

            // DP, one card per reward
            int got = 0;
            if (template && contents)
                foreach (var (what, dp) in o.dp)
                {
                    yield return Wait(2 / 60f);
                    got += dp;
                    var card = Instantiate(template.gameObject, contents, false);
                    card.SetActive(true);
                    UIUtil.SetText(card.transform, "RewardText", dp.ToString("N0"));
                    UIUtil.SetText(card.transform, "IconTittle/IconTittleText", CardTitle(what));
                    UIUtil.SetText(root, $"{dlg}/DP/GetDPTotalNum", got.ToString());
                    UIUtil.SetText(root, $"{dlg}/DP/DPNum", (priorDP + got).ToString());
                    Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.INGAME_RESULT_GET_REWARD);
                }
            UIUtil.SetText(root, $"{dlg}/DP/GetDPTotalNum", o.TotalDP.ToString());
            UIUtil.SetText(root, $"{dlg}/DP/DPNum", totalDP.ToString());

            yield return Wait(0.2f);
            buttonShown = true;
            if (button) button.gameObject.SetActive(true);
            UIUtil.OnClick(root, $"{dlg}/Button", () => Next(root, onNext));
        }

        bool leaving;

        /// Next: SE 134, then the black wipe (the prefab's OutofArea/WipeOut, WipeOut_01: 0.6 s; played by
        /// DancePhaseResultReward's Next handler and waited out), then the scene change under black.
        void Next(Transform root, Action onNext)
        {
            if (leaving) return;
            leaving = true;
            Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.INGAME_RESULT_NEXT);
            StartCoroutine(ExitWipe(root, onNext));
        }

        /// A black cover sweeping right to left (Android; WipeOut_01 moves x 1024 → −1024), led by the
        /// wipe sprite's soft edge (baran: clear on its left, black on its right).
        IEnumerator ExitWipe(Transform root, Action onNext)
        {
            var area = (RectTransform)root;
            float w = area.rect.width, h = area.rect.height;
            var edgeSrc = root.Find("OutofArea/WipeOut/wipe/baran_01");
            var edgeSprite = edgeSrc ? edgeSrc.GetComponent<Image>()?.sprite : null;
            float edgeW = edgeSprite ? 400 : 0;

            var slider = new GameObject("ExitWipe", typeof(RectTransform)).GetComponent<RectTransform>();
            slider.SetParent(root, false);
            slider.gameObject.layer = root.gameObject.layer;
            slider.anchorMin = slider.anchorMax = slider.pivot = new Vector2(0, 0.5f);
            slider.sizeDelta = new Vector2(w + edgeW, h);
            Image Part(string name, float x, float width, Sprite sp, bool flip)
            {
                var r = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
                r.SetParent(slider, false);
                r.gameObject.layer = slider.gameObject.layer;
                r.anchorMin = new Vector2(0, 0); r.anchorMax = new Vector2(0, 1); r.pivot = new Vector2(0, 0.5f);
                r.sizeDelta = new Vector2(width, 0); r.anchoredPosition = new Vector2(x, 0);
                if (flip) r.localScale = new Vector3(-1, 1, 1);
                var img = r.GetComponent<Image>();
                img.sprite = sp; img.color = Color.black; img.raycastTarget = true;
                return img;
            }
            // the soft edge first, then the black behind it
            if (edgeSprite) { var e = Part("Edge", 0, edgeW, edgeSprite, false); e.color = Color.white; }
            Part("Black", edgeW - 1, w + 2, null, false);
            float from = w, to = -edgeW, dur = 0.6f;
            for (float t = 0; t < dur; t += Time.unscaledDeltaTime)
            {
                slider.anchoredPosition = new Vector2(Mathf.Lerp(from, to, t / dur), 0);
                yield return null;
            }
            slider.anchoredPosition = new Vector2(to, 0);
            onNext?.Invoke();
        }

        static IEnumerator Fade(Image img, float to, float seconds)
        {
            if (!img) yield break;
            var c = Color.black;
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                c.a = Mathf.Lerp(0, to, t / seconds);
                if (img) img.color = c;
                yield return null;
            }
            c.a = to;
            if (img) img.color = c;
        }

        /// Watch mode's result (Scenes/Dance/ResultWatch.prefab): no rank or missions, a DP card per
        /// first-play reward of the options used (the hidden "DP Icon" is the card template, laid
        /// out by RewardDP/Contents), the DP gained and the new total, and Next.
        public static ResultScreen ShowWatch(GameObject prefab, System.Collections.Generic.List<(string what, int dp)> rewards, int totalDP, Action onNext)
        {
            var canvas = UIUtil.MakeCanvas("ResultCanvas", 100);
            var go = Instantiate(prefab, canvas.transform, false);
            var rs = canvas.gameObject.AddComponent<ResultScreen>();
            var root = go.transform;
            var rt = (RectTransform)root;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            foreach (var a in go.GetComponentsInChildren<Animation>(true)) a.enabled = false;
            UIUtil.SetActive(root, "SafeArea/Finish", false);
            UIUtil.SetActive(root, "OutofArea/WipeOut", false);
            const string dlg = "SafeArea/ResultDialog/WindowBase";
            UIUtil.SetActive(root, dlg, true);
            UIUtil.SetActive(root, $"{dlg}/Button", true);
            UIUtil.SetText(root, $"{dlg}/Button/Text", "Next");
            FontFallback.Use(UIUtil.Find(root, $"{dlg}/Button/Text")?.GetComponent<TMPro.TMP_Text>());
            foreach (var cg in root.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            var template = UIUtil.Find(root, $"{dlg}/RewardDP/DP Icon");
            var contents = UIUtil.Find(root, $"{dlg}/RewardDP/Contents");
            int gained = 0;
            if (template && contents)
            {
                template.gameObject.SetActive(false);
                foreach (var (what, dp) in rewards)
                {
                    gained += dp;
                    var card = Instantiate(template.gameObject, contents, false);
                    card.SetActive(true);
                    UIUtil.SetActive(card.transform, "DP_Effect", false); // particles: squares without their materials' sorting
                    UIUtil.SetText(card.transform, "RewardText", dp.ToString("N0"));
                    UIUtil.SetText(card.transform, "IconTittle/IconTittleText", what.StartsWith("First play: ") ? what.Substring(12) : what);
                }
            }
            UIUtil.SetText(root, $"{dlg}/DP/GetDPTotalNum", gained.ToString());
            UIUtil.SetText(root, $"{dlg}/DP/DPNum", totalDP.ToString());
            UIUtil.OnClick(root, $"{dlg}/Button", () => rs.Next(root, onNext));
            Rebuild.Audio.Sound.Bgm(Dress.Core.Sound.BgmConstants.BGM_RESULT_SUCCESS, 0f);
            Debug.Log($"[Result] Watch: {rewards.Count} first-play rewards, DP +{gained} = {totalDP}");
            return rs;
        }

        /// The dress whose voice speaks the result line (set by the dance before Show).
        public static string VoiceDress;
    }
}
