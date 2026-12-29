// Dance HUD: tension level bar, mission gauges (unison/perfects/combo), pause button,
// judgment text. Tracks the PointModel tension/level system from the original.
using Dress.Core.Data;
using Dress.Scenes.Dance;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.Dance
{
    public class DanceHud : MonoBehaviour
    {
        NotePlayer notePlayer;
        QuestMasterData quest;
        QuestMissionData[] missions;

        int tension => notePlayer.tension;
        int level => notePlayer.level;
        // PointModel.GetTensionRatio, as 0..1
        float LevelRatio => Mathf.Clamp01((tension - (level - 1) * 10000) / 10000f);
        Text skillText;

        // HUD elements
        RectTransform canvasRect;
        Text lvText, scoreText, judgeText;
        Image lvBar, unisonBar, perfectBar, comboBar;
        Text unisonLabel, perfectLabel, comboLabel;
        GameObject pausePanel;
        Button pauseBtn, resumeBtn;
        float judgeTextUntil;

        // Mission borders (first tier only, like the original's simplified HUD)
        int unisonBorder, perfectBorder, comboBorder;

        PointUiView pointUi;

        // Telops (Dance.unity PasvSkillTelop / DressSkillTelop / TensionLevelUpTelop, extracted; their
        // DOTweenAnimations replayed by TweenSpec). StartAnimation: show, play the particle and the tweens
        // (staggered fade-ins, fade-out at 1.5 s), hide when they end.
        //   PasvSkillTelop: TentionUpSkillActive → PERFECT image, CheckTrickSkill → TENTION image (ISIL).
        //   DressSkillTelop (assumed): when the Master Skill becomes usable.
        //   TensionLevelUpTelop (assumed): at the TensionUp cut-in's PLAY phase.
        readonly System.Collections.Generic.Dictionary<string, GameObject> telops = new System.Collections.Generic.Dictionary<string, GameObject>();
        readonly System.Collections.Generic.Dictionary<Graphic, Color> telopColors = new System.Collections.Generic.Dictionary<Graphic, Color>();
        readonly System.Collections.Generic.Dictionary<CanvasGroup, float> telopAlphas = new System.Collections.Generic.Dictionary<CanvasGroup, float>();
        readonly System.Collections.Generic.Dictionary<string, Coroutine> telopRuns = new System.Collections.Generic.Dictionary<string, Coroutine>();

        void BuildTelops()
        {
            var cat = Rebuild.Data.ContentCatalog.I;
            if (!cat) return;
            foreach (var n in new[] { "PasvSkillTelop", "DressSkillTelop", "TensionLevelUpTelop" })
            {
                var prefab = cat.DanceUi(n);
                if (!prefab) continue;
                var go = Instantiate(prefab, canvasRect, false);
                go.name = n;
                foreach (var ps in go.GetComponentsInChildren<ParticleSystem>(true)) { ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); var m = ps.main; m.playOnAwake = false; }
                foreach (var g in go.GetComponentsInChildren<Graphic>(true)) telopColors[g] = g.color;
                foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) telopAlphas[cg] = cg.alpha;
                go.SetActive(false);
                telops[n] = go;
            }
        }

        public bool HasTelop(string name) => telops.ContainsKey(name);

        /// type for PasvSkillTelop: 0 TENTION, 1 PERFECT.
        public void ShowTelop(string name, int type = 0)
        {
            if (!telops.TryGetValue(name, out var go) || Hidden) return;
            if (name == "PasvSkillTelop")
            {
                var t = go.transform.Find("TentionImage"); if (t) t.gameObject.SetActive(type == 0);
                var p = go.transform.Find("PerfectImage"); if (p) p.gameObject.SetActive(type == 1);
                // StartAnimation: particle.main.startColor = tantionColor / perfectColor (blue / orange-red
                // feather dust around the telop), then particle.Play
                var telop = go.GetComponent<Dress.Scenes.Dance.UI.PasvSkillTelop>();
                var dust = telop ? Rebuild.Data.GameData.Field<ParticleSystem>(telop, "particle") : null;
                if (dust)
                {
                    var m = dust.main;
                    m.startColor = Rebuild.Data.GameData.Field<ParticleSystem.MinMaxGradient>(telop, type == 1 ? "perfectColor" : "tantionColor");
                }
            }
            if (telopRuns.TryGetValue(name, out var c) && c != null) StopCoroutine(c);
            telopRuns[name] = StartCoroutine(RunTelop(go));
        }

        System.Collections.IEnumerator RunTelop(GameObject go)
        {
            Rebuild.UI.TweenSpec.KillAll(go);
            go.SetActive(true);
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) if (telopAlphas.TryGetValue(cg, out var a)) cg.alpha = a;
            foreach (var g in go.GetComponentsInChildren<Graphic>(true)) if (telopColors.TryGetValue(g, out var col)) g.color = col;
            float len = Rebuild.UI.TweenSpec.PlayAll(go);
            // the particle object can be inactive in the scene (PasvSkillTelop's ET_FeatherDust): Play alone
            // would not emit
            var ps = go.GetComponentInChildren<ParticleSystem>(true);
            if (ps) { ps.gameObject.SetActive(true); ps.Clear(true); ps.Play(true); }
            yield return new WaitForSeconds(Mathf.Max(len, 0.5f));
            // ParticleSystem.Stop: emission ends, what is out floats on until it dies
            if (ps)
            {
                ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                float until = Time.time + 2f;
                while (ps.IsAlive(true) && Time.time < until) yield return null;
            }
            go.SetActive(false);
        }
        /// The Master Skill's charge for PointUI's Perfect counter (null: no skill, e.g. Watch mode).
        public System.Func<(int charge, int trigger)> skillCharge;

        public Camera uiCamera { get; private set; }
        /// The safe-area root that HUD parts are laid out in.
        public RectTransform Root => canvasRect;
        public bool Hidden { get; private set; }

        public void Setup(NotePlayer np, QuestMasterData quest, Camera existingUiCam)
        {
            notePlayer = np;
            this.quest = quest;
            uiCamera = existingUiCam;
            missions = quest != null ? Rebuild.Data.GameData.Missions(quest) : null;
            if (missions != null && missions.Length >= 3)
            {
                unisonBorder = missions[0].Missions.Length > 0 ? missions[0].Missions[0].Border : 0;
                perfectBorder = missions[1].Missions.Length > 0 ? missions[1].Missions[0].Border : 0;
                comboBorder = missions[2].Missions.Length > 0 ? missions[2].Missions[0].Border : 0;
            }
            BuildUI();
        }

        public void Hide()
        {
            Hidden = true;
            if (canvasRect) canvasRect.gameObject.SetActive(false);
        }

        void BuildUI()
        {
            var canvasGo = new GameObject("DanceHudCanvas");
            canvasGo.transform.SetParent(transform, false);
            canvasGo.layer = 5;
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = uiCamera;
            canvas.planeDistance = 0.5f;
            canvas.sortingOrder = 10;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = Screen.width > Screen.height ? 1f : 0f;
            canvasGo.AddComponent<GraphicRaycaster>();
            // everything sits inside the device safe area (notch, home indicator)
            var safe = new GameObject("SafeArea", typeof(RectTransform)).GetComponent<RectTransform>();
            safe.gameObject.layer = 5;
            safe.SetParent(canvasGo.transform, false);
            var sa = Screen.safeArea;
            safe.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height);
            safe.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);
            safe.offsetMin = safe.offsetMax = Vector2.zero;
            canvasRect = safe;

            var pointPrefab = Rebuild.Data.ContentCatalog.I ? Rebuild.Data.ContentCatalog.I.DanceUi("PointUI") : null;
            if (pointPrefab) pointUi = new PointUiView(pointPrefab, canvasRect, missions);
            else { BuildLevelDisplay(); BuildMissionBars(); }
            BuildJudgeText();
            BuildTelops();
            BuildPauseButton();
            skillText = MakeLabel(canvasRect, "SkillText", "", 40, TextAnchor.MiddleLeft,
                new Vector2(0, 1), new Vector2(0, 1), new Vector2(40, -330), new Vector2(600, 60));
            skillText.rectTransform.pivot = new Vector2(0, 0.5f);
            skillText.color = new Color(1f, 0.6f, 0.9f);
            skillText.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.6f);
        }

        void BuildLevelDisplay()
        {
            // Level text "Lv N" at top-left
            var group = MakePanel("LevelGroup", new Vector2(0, 1), new Vector2(0, 1),
                new Vector2(30, -30), new Vector2(300, 100));

            lvText = MakeLabel(group, "LvText", "Lv 1", 60, TextAnchor.MiddleLeft,
                new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(10, 0), new Vector2(200, 70));
            lvText.color = new Color(1f, 0.85f, 0.3f);
            lvText.rectTransform.pivot = new Vector2(0, 0.5f);
            lvText.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.6f);

            // Level bar beneath it
            var barBg = MakeImage(group, "LvBarBg", new Vector2(0, 0), new Vector2(0, 0),
                new Vector2(10, 5), new Vector2(260, 16), new Color(0.15f, 0.15f, 0.2f, 0.7f));
            lvBar = MakeImage(barBg.rectTransform, "LvBarFill", new Vector2(0, 0), new Vector2(0, 0),
                Vector2.zero, new Vector2(260, 16), new Color(1f, 0.85f, 0.3f, 0.9f));
            lvBar.type = Image.Type.Filled;
            lvBar.fillMethod = Image.FillMethod.Horizontal;
            lvBar.fillAmount = 0;
        }

        void BuildMissionBars()
        {
            // Three vertical mission bars on the right side: Unison, Perfect, Combo
            float rightX = -40;
            float topY = -300;
            float barH = 320;
            float spacing = 85;

            (unisonBar, unisonLabel) = MakeMissionBar("Unison", rightX, topY,
                barH, new Color(0.3f, 0.7f, 1f, 0.9f), unisonBorder > 0 ? $"Lv{unisonBorder}" : "Lv");
            (perfectBar, perfectLabel) = MakeMissionBar("Perfect", rightX - spacing, topY,
                barH, new Color(1f, 0.5f, 0.7f, 0.9f), perfectBorder > 0 ? $"{perfectBorder}" : "P");
            (comboBar, comboLabel) = MakeMissionBar("Combo", rightX - spacing * 2, topY,
                barH, new Color(0.5f, 1f, 0.5f, 0.9f), comboBorder > 0 ? $"{comboBorder}" : "C");
        }

        (Image bar, Text label) MakeMissionBar(string name, float x, float y, float h, Color col, string labelText)
        {
            var anchor = new Vector2(1, 1);
            var group = MakePanel(name + "Group", anchor, anchor, new Vector2(x, y), new Vector2(60, h + 50));

            // Background
            MakeImage(group, "Bg", new Vector2(0.5f, 0), new Vector2(0.5f, 0),
                new Vector2(0, 30), new Vector2(24, h), new Color(0.1f, 0.1f, 0.15f, 0.6f));

            // Fill bar
            var fill = MakeImage(group, "Fill", new Vector2(0.5f, 0), new Vector2(0.5f, 0),
                new Vector2(0, 30), new Vector2(24, h), col);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Vertical;
            fill.fillAmount = 0;

            // Label below
            var lbl = MakeLabel(group, "Label", labelText, 26, TextAnchor.UpperCenter,
                new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 0), new Vector2(70, 30));
            lbl.color = col;

            // Value text above
            var val = MakeLabel(group, "Val", "", 26, TextAnchor.LowerCenter,
                new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, 0), new Vector2(70, 30));
            val.color = Color.white;

            return (fill, val);
        }

        void BuildJudgeText()
        {
            judgeText = MakeLabel(canvasRect, "JudgeText", "", 90, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -350), new Vector2(1000, 150));
            judgeText.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.6f);

            scoreText = MakeLabel(canvasRect, "ScoreText", "", 50, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -100), new Vector2(600, 70));
            scoreText.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.5f);
        }

        /// The tutorial dance's HUD, as on Android: the Unison level alone (no mission gauges, no pause).
        bool tutorial;

        CanvasGroup hudGroup;

        /// The whole dance UI (meter, Master Skill and Trick buttons, info): hidden through the entrance and
        /// the How to Play pages (DancePhaseStart.Initialize sets its canvas alpha to 0).
        public void SetHudVisible(bool on)
        {
            if (!canvasRect) return;
            if (!hudGroup) hudGroup = canvasRect.gameObject.AddComponent<CanvasGroup>();
            hudGroup.alpha = on ? 1 : 0;
            hudGroup.blocksRaycasts = on;
        }

        /// ... and faded in for Tap to Start (DancePhaseStart.uiFadeinSpeed: 0.2 per 60 fps frame).
        public System.Collections.IEnumerator FadeInHud()
        {
            SetHudVisible(true);
            for (float a = 0; a < 1; a += Time.deltaTime * 60f * 0.2f) { hudGroup.alpha = a; yield return null; }
            hudGroup.alpha = 1;
        }

        /// From the entrance until the song starts: no pausing yet.
        public bool BeforeSong;

        /// The Unison cut-in (DanceUICanvasController.AlphaChange, UITensionup): of the top-left meter only
        /// the Perfect row stays; the Lv./Unison and Combo rows, the Master Skill button and the Trick UI
        /// fade with the notes.
        public void SetCutInMeterAlpha(float a) { cutInAlpha = a; ApplyAlpha(); }

        // the cut-in's fade back can still run when the Master Skill starts: each keeps its own alpha
        float cutInAlpha = 1, skillAlpha = 1;

        void ApplyAlpha()
        {
            if (canvasRect)
                foreach (Transform c in canvasRect)
                {
                    bool buttons = c.name.StartsWith("DressSkillButton") || c.name.StartsWith("MasterSkill") ||
                        c.name.StartsWith("DanceTrickSkill") || c.name == "TrickArrows" || c.name == "FlickCount";
                    if (!buttons && c.name != "PasvSkillTelop" && c.name != "DressSkillTelop") continue;
                    float a = skillAlpha * (buttons ? cutInAlpha : 1);
                    var g = Group(c);
                    g.alpha = a;
                    if (buttons) g.blocksRaycasts = a > 0;
                }
            if (pointUi == null || tutorial) return;
            foreach (Transform c in pointUi.root.transform)
            {
                if (!c.gameObject.activeSelf) continue;
                float a = 1;
                if (!c.name.StartsWith("Perfect")) a *= cutInAlpha;
                if (!c.name.StartsWith("Combo")) a *= skillAlpha;
                Group(c).alpha = a;
            }
        }

        static CanvasGroup Group(Transform t)
        {
            var g = t.GetComponent<CanvasGroup>();
            return g ? g : t.gameObject.AddComponent<CanvasGroup>();
        }

        /// The Master Skill (DanceUICanvasController.AlphaChange, UIDressSkill): its button, the Trick UI,
        /// the skill telops and the meter's Unison and Perfect rows go; the Combo row and the pause
        /// button stay, as do the notes.
        public void SetSkillHudAlpha(float a)
        {
            skillAlpha = a;
            ApplyAlpha();
        }

        public void SetPauseButtonVisible(bool on)
        {
            on &= !tutorial;
            var t = canvasRect ? canvasRect.Find("Pause Button") : null;
            if (t) t.gameObject.SetActive(on);
            if (pauseBtn) pauseBtn.gameObject.SetActive(on);
        }

        public void TutorialMode()
        {
            tutorial = true;
            if (pointUi != null)
                foreach (Transform c in pointUi.root.transform) c.gameObject.SetActive(c.name == "Tension");
            foreach (var n in new[] { "PauseBg", "Pause Button" })
            {
                var t = canvasRect ? canvasRect.Find(n) : null;
                if (t) t.gameObject.SetActive(false);
            }
            if (pauseBtn) pauseBtn.gameObject.SetActive(false);
        }

        void BuildPauseButton()
        {
            // the original's PauseBg + Pause Button (Dance.unity) when extracted; the overlay below stays the stand-in
            var cat = Rebuild.Data.ContentCatalog.I;
            var bgPrefab = cat ? cat.DanceUi("PauseBg") : null;
            var btnPrefab = cat ? cat.DanceUi("Pause Button") : null;
            GameObject origBtn = null;
            if (btnPrefab)
            {
                // DancePhasePlayPause.pauseBackImg: its alpha is 0 until the pause (it was left on: every
                // song after the tutorial played under its 50% black)
                if (bgPrefab) { pauseBg = Instantiate(bgPrefab, canvasRect, false); pauseBg.name = "PauseBg"; pauseBg.SetActive(false); }
                origBtn = Instantiate(btnPrefab, canvasRect, false);
                origBtn.name = "Pause Button";
                pauseBtn = origBtn.GetComponent<Button>();
                // the pause button stays usable while paused and resumes, as on Android
                if (pauseBtn) { pauseBtn.onClick.RemoveAllListeners(); pauseBtn.onClick.AddListener(TogglePause); }
                // the extracted pouse_01 sprite is its trimmed 112x96 atlas region, so the 133x133
                // rect stretched it into an upright oval. Android draws the round button at about the
                // sprite's own size, centred where the square's centre is: do that.
                var img = origBtn.GetComponent<Image>();
                if (img && img.sprite && origBtn.transform is RectTransform prt)
                {
                    var center = prt.anchoredPosition + Vector2.Scale(new Vector2(0.5f, 0.5f) - prt.pivot, prt.sizeDelta);
                    var size = img.sprite.rect.size;
                    prt.pivot = new Vector2(img.sprite.pivot.x / size.x, img.sprite.pivot.y / size.y); // the circle's centre
                    prt.sizeDelta = size;
                    prt.anchoredPosition = center;
                }
                else { Destroy(origBtn); origBtn = null; }
            }
            if (origBtn == null)
            {
            // Pause button top-right
            var btnGo = new GameObject("PauseBtn", typeof(RectTransform));
            btnGo.layer = 5;
            btnGo.transform.SetParent(canvasRect, false);
            var btnRect = btnGo.GetComponent<RectTransform>();
            btnRect.anchorMin = btnRect.anchorMax = new Vector2(1, 1);
            btnRect.anchoredPosition = new Vector2(-50, -50);
            btnRect.sizeDelta = new Vector2(80, 80);
            var btnImg = btnGo.AddComponent<Image>();
            btnImg.color = new Color(0.2f, 0.2f, 0.3f, 0.6f);
            pauseBtn = btnGo.AddComponent<Button>();
            pauseBtn.targetGraphic = btnImg;
            pauseBtn.onClick.AddListener(Pause);
            var pText = MakeLabel(btnRect, "PText", "||", 40, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(80, 80));
            pText.color = Color.white;
            }

            if (BuildOriginalPausePanel()) return;

            // Pause overlay panel
            pausePanel = new GameObject("PausePanel", typeof(RectTransform));
            pausePanel.layer = 5;
            pausePanel.transform.SetParent(canvasRect.parent, false);
            var ppRect = pausePanel.GetComponent<RectTransform>();
            ppRect.anchorMin = Vector2.zero; ppRect.anchorMax = Vector2.one;
            ppRect.sizeDelta = Vector2.zero; ppRect.anchoredPosition = Vector2.zero;
            var ppImg = pausePanel.AddComponent<Image>();
            ppImg.color = new Color(0, 0, 0, 0.6f);

            // Resume button centred in the overlay
            var rGo = new GameObject("ResumeBtn", typeof(RectTransform));
            rGo.layer = 5;
            rGo.transform.SetParent(ppRect, false);
            var rRect = rGo.GetComponent<RectTransform>();
            rRect.anchorMin = rRect.anchorMax = new Vector2(0.5f, 0.5f);
            rRect.anchoredPosition = Vector2.zero;
            rRect.sizeDelta = new Vector2(400, 120);
            var rImg = rGo.AddComponent<Image>();
            rImg.color = new Color(0.25f, 0.25f, 0.4f, 0.9f);
            resumeBtn = rGo.AddComponent<Button>();
            resumeBtn.targetGraphic = rImg;
            resumeBtn.onClick.AddListener(Resume);
            var rText = MakeLabel(rRect, "RText", "Resume", 50, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(400, 120));
            rText.color = Color.white;

            // "PAUSED" label
            MakeLabel(ppRect, "PausedLabel", "PAUSED", 80, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 200), new Vector2(600, 120));

            pausePanel.SetActive(false);
        }

        /// The original "Pause Panel" (Dance.unity SafeArea: Content/ResumeButton, ResetButton, QuitButton, own
        /// Canvas). Resume continues, Reset restarts the quest (the dance scene reloads with the same
        /// DanceRequest), Quit leaves without a result. The original blurs the frozen frame behind it
        /// (ScreenEffectBlur); here a dark backdrop stands in (assumed). Keys: P/Esc resume, R retry, Q withdraw (each asks first).
        bool BuildOriginalPausePanel()
        {
            var cat = Rebuild.Data.ContentCatalog.I;
            var prefab = cat ? cat.DanceUi("Pause Panel") : null;
            if (!prefab) return false;
            pausePanel = Instantiate(prefab, canvasRect, false);
            pausePanel.name = "Pause Panel";
            var rt = pausePanel.GetComponent<RectTransform>();
            if (rt) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero; rt.anchoredPosition = Vector2.zero; }
            var pc = pausePanel.GetComponent<Canvas>();
            if (pc) { pc.overrideSorting = true; pc.sortingOrder = 100; }
            if (!pausePanel.GetComponent<GraphicRaycaster>()) pausePanel.AddComponent<GraphicRaycaster>();
            // no backdrop of its own: PauseBg dims and ScreenEffectBlur blurs (PauseWorld), and the
            // pause button outside the panel stays reachable
            int wired = 0;
            foreach (var b in pausePanel.GetComponentsInChildren<Button>(true))
            {
                UnityEngine.Events.UnityAction a = b.name switch
                {
                    "ResumeButton" => Resume,
                    "ResetButton" => AskRetry,
                    "QuitButton" => AskWithdraw,
                    _ => null
                };
                if (a == null) continue;
                b.onClick.RemoveAllListeners();
                b.onClick.AddListener(a);
                if (b.name == "ResumeButton") resumeBtn = b;
                wired++;
            }
            foreach (var t in pausePanel.GetComponentsInChildren<TMPro.TMP_Text>(true)) Rebuild.UI.FontFallback.Use(t);
            pausePanel.SetActive(false);
            Debug.Log($"[Pause] original panel, {wired} buttons");
            return wired > 0;
        }

        // DancePhasePlayPause's confirmations (literals 6252-6256): "Do you want to retry/withdraw from the
        // quest?" + "<color=…>※ Mission progress and other quest data will be discarded." The colour and the
        // button labels aren't recovered: #FF3C3C as in the birthday prompt, Cancel / Retry|Withdraw (assumed).
        const string RetryAsk = "Do you want to retry the quest?\n\n<color=#FF3C3C>※ Mission progress and other\nquest data will be discarded.";
        const string WithdrawAsk = "Do you want to withdraw from the quest?\n\n<color=#FF3C3C>※ Mission progress and other\nquest data will be discarded.";
        GameObject confirm;
        bool Confirming => confirm;

        void AskRetry() => Ask(RetryAsk, "Retry", ResetQuest);
        void AskWithdraw() => Ask(WithdrawAsk, "Withdraw", QuitQuest);

        void Ask(string text, string yes, System.Action onYes)
        {
            if (Confirming || !IsPaused) return;
            Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.INGAME_PAUSE_SELECT);
            // CommonWindowController.DisplayDouble: title, text, Cancel / Confirm. The window is a screen of
            // its own (inside the HUD's camera canvas its zero-size root put it off screen)
            confirm = Rebuild.UI.ConfirmWindow.Show(null, text, "Cancel", "Confirm", ok =>
            {
                confirm = null;
                if (ok) onYes();
            }, title: yes, backdrop: false);
            var c = confirm ? confirm.GetComponent<Canvas>() : null;
            if (c) c.sortingOrder = 110;
        }

        // Confirm: the window's selection sound, the loading screen, and the quest again from the top
        // with its tutorial pages (Android shows them again)
        void ResetQuest()
        {
            DG.Tweening.DOTween.KillAll();
            ReleasePauseBlur();
            DanceRequest.TutorialPages = true;
            Rebuild.UI.LoadingScreen.Show(0);
            UnityEngine.SceneManagement.SceneManager.LoadScene(gameObject.scene.buildIndex >= 0 ? gameObject.scene.buildIndex : 0);
        }

        void QuitQuest()
        {
            DG.Tweening.DOTween.KillAll();
            ReleasePauseBlur();
            if (DancePrototype.OnResultNext != null) DancePrototype.OnResultNext();
            else UnityEngine.SceneManagement.SceneManager.LoadScene(0);
        }

        float autoPauseAt = -1;
        static bool autoRetried;
        System.Collections.IEnumerator AutoRetry() { yield return new WaitForSecondsRealtime(1.5f); ResetQuest(); }
        public bool IsPaused { get; private set; }
        AudioSource songAudio;

        public void SetAudio(AudioSource audio) { songAudio = audio; }

        void TogglePause() { if (Confirming) return; if (IsPaused) Resume(); else Pause(); }

        GameObject pauseBg;
        RawImage pauseBlur;
        RenderTexture pauseBlurRt;

        /// ScreenEffectBlur.StartBlur: the stage under the pause, blurred (UI.ScreenBlur). Below the whole
        /// UI: the meter, the Master Skill button and the Trick buttons are canvases of their own at order 0,
        /// under the HUD canvas, and stay on screen (dimmed by PauseBg).
        System.Collections.IEnumerator ShowPauseBlur()
        {
            if (!canvasRect) yield break;
            ReleasePauseBlur();
            RenderTexture shot = null;
            yield return Rebuild.UI.ScreenBlur.Capture(rt => shot = rt, uiCamera);
            if (!IsPaused || !canvasRect) { Rebuild.UI.ScreenBlur.Release(shot); yield break; }
            pauseBlurRt = shot;
            Debug.Log("[Pause] blur from the screen");
            var go = new GameObject("PauseBlur", typeof(RectTransform), typeof(RawImage));
            go.layer = 5;
            go.transform.SetParent(canvasRect.parent, false);
            go.transform.SetAsFirstSibling();
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            var bc = go.AddComponent<Canvas>();
            bc.overrideSorting = true;
            bc.sortingOrder = -10;
            pauseBlur = go.GetComponent<RawImage>();
            pauseBlur.texture = pauseBlurRt;
            pauseBlur.raycastTarget = false;
        }

        void ReleasePauseBlur()
        {
            if (pauseBlur) Destroy(pauseBlur.gameObject);
            pauseBlur = null;
            if (pauseBlurRt) { pauseBlurRt.Release(); Destroy(pauseBlurRt); pauseBlurRt = null; }
        }

        void Pause()
        {
            if (IsPaused) return;
            IsPaused = true;
            Debug.Log("[Pause] open");
            Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.INGAME_PAUSE_OPEN);
            StartCoroutine(ShowPauseBlur());
            if (pauseBg) pauseBg.SetActive(true);
            pausePanel.SetActive(true);
            infoPanel?.Show(true);
            if (songAudio && songAudio.isPlaying) songAudio.Pause();
        }

        void Resume()
        {
            if (!IsPaused) return;
            IsPaused = false;
            Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.INGAME_PAUSE_CLOSE);
            ReleasePauseBlur();
            if (pauseBg) pauseBg.SetActive(false);
            pausePanel.SetActive(false);
            infoPanel?.Show(false);
            if (songAudio) songAudio.UnPause();
        }

        InfoPanelView infoPanel;

        /// DancePhaseStart (PlayStartEnter/PlayStartWait): the dancer holds its first pose under the original
        /// "Start Button" (SafeArea/Start Button, its legacy Animation) and the Info Panel, until a tap or click
        /// outside the UI (Full Screen Tap Button), Space or Enter; the tap itself is silent.
        /// Not rebuilt: the master's hand (CreateMasterHand) and the start camera move (PlayBridge).
        public System.Collections.IEnumerator WaitForStart(float autoTapAfter = -1f)
        {
            var cat = Rebuild.Data.ContentCatalog.I;
            var prefab = cat ? cat.DanceUi("Start Button") : null;
            GameObject btn = null;
            bool go = false;
            if (prefab)
            {
                btn = Instantiate(prefab, canvasRect, false);
                btn.name = "Start Button";
                var b = btn.GetComponent<Button>();
                if (b) { b.onClick.RemoveAllListeners(); b.onClick.AddListener(() => go = true); }
                var anim = btn.GetComponent<Animation>();
                if (anim && anim.clip) anim.Play();
            }
            else
            {
                var t = MakeLabel(canvasRect, "TapToStart", "Tap to Start", 70, TextAnchor.MiddleCenter,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -400), new Vector2(800, 120));
                btn = t.gameObject;
            }
            if (!tutorial) infoPanel?.Show(true);   // no missions or info in the tutorial dance
            // the original's GameOption Button (Dance.unity, beside the Pause Button): the Settings
            // screen from the start screen, as on Android
            var optPrefab = cat ? cat.DanceUi("GameOption Button") : null;
            GameObject opt = null;
            bool inSettings = false;
            System.Collections.IEnumerator OpenOptions()
            {
                inSettings = true;
                infoPanel?.Show(false);
                if (btn) btn.SetActive(false);
                if (opt) opt.SetActive(false);
                yield return Rebuild.UI.SettingsScreen.Show(null, 130);
                if (songAudio) songAudio.volume = Rebuild.Data.SaveStore.BgmVolume;
                if (btn) btn.SetActive(true);
                if (opt) opt.SetActive(true);
                if (!tutorial) infoPanel?.Show(true);
                inSettings = false;
            }
            if (optPrefab && !tutorial)
            {
                opt = Instantiate(optPrefab, canvasRect, false);
                opt.name = "GameOption Button";
                var ob = opt.GetComponent<Button>();
                if (ob) { ob.onClick.RemoveAllListeners(); ob.onClick.AddListener(() => { if (!inSettings) StartCoroutine(OpenOptions()); }); }
            }
            Debug.Log($"[Start] waiting for a tap ({(prefab ? "original button" : "stand-in")})");
            yield return null;
            LogInputState("start");
            float waitFrom = Time.time;
            while (!go)
            {
                if (inSettings) { yield return null; continue; }
                if (autoTapAfter >= 0 && Time.time - waitFrom >= autoTapAfter) { go = true; break; }
                var ip = infoPanel;
                if (ip != null && ip.DialogOpen)
                {
                    if (Input.GetKeyDown(KeyCode.Escape)) ip.CloseDialog();
                }
                else
                {
                    if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) go = true;
                    if (ip != null && Input.GetKeyDown(KeyCode.Alpha1)) ip.Open(0);
                    if (ip != null && Input.GetKeyDown(KeyCode.Alpha2)) ip.Open(1);
                    if (ip != null && Input.GetKeyDown(KeyCode.Alpha3)) ip.Open(2);
                    // a touch also raises the simulated mouse click, whose UI check fails for touches
                    // (pointer id -1): on a touch screen only the touch path decides (Settings, "i")
                    if (Input.touchCount == 0 && Input.GetMouseButtonDown(0) && !(UnityEngine.EventSystems.EventSystem.current && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())) go = true;
                    if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began) LogInputState("tap", Input.GetTouch(0).position);
                    if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began &&
                        !(UnityEngine.EventSystems.EventSystem.current && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))) go = true;
                }
                yield return null;
            }
            // silent, as on Android: SE 114 (INGAME_TAP_TO_START) exists but the original never plays it
            infoPanel?.Show(false);
            if (btn)
            {
                // the button plays its own way out and goes after 30 frames
                var b = btn.GetComponent<Button>();
                if (b) b.interactable = false;
                var an = btn.GetComponent<Animation>();
                if (an && an.GetClip("StartButton_out_0")) { an.Play("StartButton_out_0"); Destroy(btn, 0.5f); }
                else Destroy(btn);
            }
            if (opt) Destroy(opt);
            Debug.Log("[Start] go");
        }

        /// Diagnostics (buttons getting no clicks): the EventSystems, their modules, and the HUD
        /// canvas's raycaster and camera; with a screen position, what a UI raycast hits there.
        public void LogInputState(string where, Vector2? at = null)
        {
            var cur = UnityEngine.EventSystems.EventSystem.current;
            var all = FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var sb = new System.Text.StringBuilder($"[Input] {where}: current={(cur ? cur.name : "none")}");
            foreach (var es in all)
            {
                var m = es.GetComponent<UnityEngine.EventSystems.BaseInputModule>();
                sb.Append($" | ES {es.name} active={es.isActiveAndEnabled} module={(m ? m.GetType().Name + (m.isActiveAndEnabled ? "" : "(off)") : "none")} scene={es.gameObject.scene.name}");
            }
            var c = canvasRect ? canvasRect.GetComponentInParent<Canvas>() : null;
            if (c)
            {
                var gr = c.GetComponent<UnityEngine.UI.GraphicRaycaster>();
                sb.Append($" | HUD canvas {c.name} mode={c.renderMode} cam={(c.worldCamera ? c.worldCamera.name + (c.worldCamera.isActiveAndEnabled ? "" : "(off)") : "none")} raycaster={(gr ? (gr.isActiveAndEnabled ? "on" : "off") : "none")}");
            }
            if (at.HasValue && cur)
            {
                var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
                cur.RaycastAll(new UnityEngine.EventSystems.PointerEventData(cur) { position = at.Value }, hits);
                sb.Append($" | hits at {at.Value}: {string.Join(", ", hits.ConvertAll(h => h.gameObject.name))}");
            }
            Debug.Log(sb.ToString());
        }

        /// The Info Panel (skills and missions) shown with the pause menu; needs the dance's skills.
        public void SetInfoContext(InfoPanelView.Context c)
        {
            var prefab = Rebuild.Data.ContentCatalog.I ? Rebuild.Data.ContentCatalog.I.DanceUi("Info Panel") : null;
            if (!prefab || !canvasRect) return;
            if (c.missions == null) c.missions = missions;
            infoPanel = new InfoPanelView(prefab, canvasRect, c);
            // the dialog window is translucent: hide the pause menu (Retry/Resume/Withdraw) while it is open
            infoPanel.DialogChanged += open => { if (pausePanel && IsPaused) pausePanel.SetActive(!open); };
        }

        public int Tension => tension;
        public int Level => level;

        public void ShowJudge(NoteJudge j, int combo)
        {
            if (Hidden || !judgeText) return;
            // with the note art (NoteEffects) the judgement word shows at the note; keep the combo and MISS
            bool art = notePlayer && notePlayer.effects;
            judgeText.text = art ? (j == NoteJudge.MISS ? "" : combo > 1 && pointUi == null ? $"{combo} COMBO" : "")
                : j.ToString() + (combo > 1 ? $"\n{combo}" : "");
            judgeText.color = j == NoteJudge.PERFECT ? new Color(1f, 0.85f, 0.3f)
                : j == NoteJudge.MISS ? new Color(0.6f, 0.6f, 0.7f) : Color.white;
            judgeTextUntil = Time.time + 0.6f;
        }

        void Update()
        {
            if (Hidden || notePlayer == null) return;

            // Lv display
            if (lvText) lvText.text = $"Lv {level}";
            if (lvBar) lvBar.fillAmount = LevelRatio;

            // Active passive skill (PasvSkillTelop stand-in)
            if (skillText)
            {
                var active = notePlayer.skills?.Active(notePlayer.CurrentFrame);
                skillText.text = active && !HasTelop("PasvSkillTelop") ? StripTags(Rebuild.Data.GameData.Field<string>(active, "pasvName")) : "";
            }

            // Score
            if (scoreText) scoreText.text = pointUi == null ? $"{notePlayer.score:N0}" : ""; // the original shows no score while dancing

            // Judge fade
            if (judgeText && Time.time > judgeTextUntil) judgeText.text = "";

            // Mission bars
            int unisonLv = tension / 10000 + 1;
            if (pointUi != null)
            {
                var sc = skillCharge?.Invoke() ?? (0, 0);
                pointUi.Update(level, notePlayer.perfects, notePlayer.combo, notePlayer.maxCombo, sc.charge, sc.trigger);
            }
            CheckMissionSe(0, unisonLv); CheckMissionSe(1, notePlayer.perfects); CheckMissionSe(2, notePlayer.maxCombo);
            if (unisonBar) unisonBar.fillAmount = unisonBorder > 0 ? Mathf.Clamp01((float)unisonLv / unisonBorder) : 0;
            if (unisonLabel) unisonLabel.text = $"{unisonLv}";
            if (perfectBar) perfectBar.fillAmount = perfectBorder > 0 ? Mathf.Clamp01((float)notePlayer.perfects / perfectBorder) : 0;
            if (perfectLabel) perfectLabel.text = $"{notePlayer.perfects}";
            if (comboBar) comboBar.fillAmount = comboBorder > 0 ? Mathf.Clamp01((float)notePlayer.maxCombo / comboBorder) : 0;
            if (comboLabel) comboLabel.text = $"{notePlayer.maxCombo}";

            // keyboard: P / Esc toggle pause; while paused R resets, Q quits
            // test hook: AUTOPAUSE=<song seconds> opens the pause menu once
            if (autoPauseAt < 0 && !autoRetried && float.TryParse(System.Environment.GetEnvironmentVariable("AUTOPAUSE"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var ap)) autoPauseAt = ap;
            if (autoPauseAt > 0 && !BeforeSong && songAudio && songAudio.time >= autoPauseAt)
            {
                autoPauseAt = 0; Pause();
                // AUTORETRY=1: then Retry, once per launch (the reloaded dance doesn't pause again)
                if (System.Environment.GetEnvironmentVariable("AUTORETRY") == "1" && !autoRetried) { autoRetried = true; StartCoroutine(AutoRetry()); }
                // AUTOINFO=0|1|2 opens the Unison / Trick / Master Skill dialog too
                if (int.TryParse(System.Environment.GetEnvironmentVariable("AUTOINFO"), out var ai)) infoPanel?.Open(ai);
            }
            if (Confirming || BeforeSong) return; // the dialog / the start wait takes the input
            if (IsPaused && infoPanel != null)
            {
                if (infoPanel.DialogOpen) { if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)) infoPanel.CloseDialog(); return; }
                if (Input.GetKeyDown(KeyCode.Alpha1)) infoPanel.Open(0);
                if (Input.GetKeyDown(KeyCode.Alpha2)) infoPanel.Open(1);
                if (Input.GetKeyDown(KeyCode.Alpha3)) infoPanel.Open(2);
                if (infoPanel.DialogOpen) return;
            }
            if (IsPaused && Input.GetKeyDown(KeyCode.R)) { AskRetry(); return; }
            if (IsPaused && Input.GetKeyDown(KeyCode.Q)) { AskWithdraw(); return; }
            if (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape))
            {
                if (IsPaused) Resume(); else Pause();
            }
        }

        // the name only: pasvName carries "<size=22>(Charge: N Combo)" for the dress-select banner
        // CheckMissionClearPlaySe stand-in: SE 123 when a mission's first tier is met, 124 for the second (assumed)
        readonly int[] missionSeTier = new int[3];
        void CheckMissionSe(int type, int value)
        {
            if (missions == null || type >= missions.Length) return;
            var tiers = missions[type].Missions;
            int t = missionSeTier[type];
            if (t >= tiers.Length || t >= 2 || tiers[t].Border < 1 || value < tiers[t].Border) return;
            missionSeTier[type] = t + 1;
            Rebuild.Audio.Sound.Se(t == 0 ? Dress.Core.Sound.SeConstants.INGAME_MISSION_CLEAR_1 : Dress.Core.Sound.SeConstants.INGAME_MISSION_CLEAR_2);
        }

        static string StripTags(string s) { s ??= ""; int i = s.IndexOf('<'); return (i >= 0 ? s.Substring(0, i) : s).Trim(); }

        public RectTransform MakePanel(string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5;
            go.transform.SetParent(canvasRect, false);
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = anchorMin; r.anchorMax = anchorMax; r.pivot = anchorMin;
            r.anchoredPosition = pos; r.sizeDelta = size;
            return r;
        }

        static Sprite white;
        // Filled images need a sprite; without one they draw as a plain full rectangle.
        static Sprite White => white ? white : (white = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f)));

        public Image MakeImage(RectTransform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5;
            go.transform.SetParent(parent, false);
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = anchorMin; r.anchorMax = anchorMax; r.pivot = anchorMin;
            r.anchoredPosition = pos; r.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = White;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        public Text MakeLabel(RectTransform parent, string name, string text, int fontSize,
            TextAnchor align, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5;
            go.transform.SetParent(parent, false);
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = anchorMin; r.anchorMax = anchorMax;
            r.anchoredPosition = pos; r.sizeDelta = size;
            var t = go.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.text = text;
            t.fontSize = fontSize;
            t.alignment = align;
            t.color = Color.white;
            t.raycastTarget = false;
            return t;
        }
    }
}
