// The dance "Info Panel" (Dance.unity SafeArea/Info Panel, InfoPanelComponent), shown with the pause menu
// (DancePhasePlayPause.infoPanel). Rebuilt from the stubs' serialized fields, the ISIL call lists of
// InfoPanelComponent / SkillListDialogComponent.Setup / UIInfoSkillItemComponent.Setup /
// MissionListWindowComponent.Setup, and the string literals (metadata 4156-4159, 5401-5404, 6216-6218):
//   - QuestInfoDanceWindow: the three MissionPanels of the menu's "Confirm Mission" window, filled with this
//     dance's live values (Unison Lv, Perfects, max combo). Live rather than the stored best (assumed).
//   - Three "i" buttons by the HUD parts open SkillListDialog:
//       Unison Skill: the main dress's tension-up skill (UIInfoSkillItem, TensionUp group: description).
//       Trick Skill: one item per Trick slot (DanceTrick group: description, the slot's flick arrow).
//       Master Skill: one DressSkillItem per level: icon, "Lv.n", "【Available at Unison Lv.a～b】",
//         "name <size=30>(N or more Perfects Req.)</size>", description.
//     The Trick button hides when there are no Trick dancers (SetUIType isTrickHide).
//   - Assumed: one dialog item per Master Skill level (the original shows one SkillDialog), the arrow angles
//     of DanceTrickCommandIcon (angleZ wasn't read), and that the Unison list holds only the main dress.
using System;
using System.Collections.Generic;
using Dress.Core.Data;
using Dress.DressSkill;
using Dress.PasvSkill;
using Dress.Scenes.Dance.Model;
using Dress.Scenes.Dance.UI;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.Dance
{
    public class InfoPanelView
    {
        public class Context
        {
            public string mainDressId;
            public PasvSkillSetting mainSkill;
            public Func<int, (string id, PasvSkillSetting skill)> trickSlot;   // slot 1..3
            public DressSkillSetting[] masterLevels;
            public int masterTrigger;
            public QuestMissionData[] missions;
            public Func<MissionType, int> liveValue;
            public int tutorialClass = 4;   // MenuFlow.TutorialDanceClass
            public Func<int> liveTension;   // the raw tension, for the Unison gauge
        }

        readonly GameObject root, dialog, skillTpl, dressTpl;
        readonly Transform content;
        readonly TMP_Text title;
        readonly Context ctx;
        readonly Dress.Scenes.DanceProgram.MissionPanel[] panels;
        readonly List<GameObject> items = new List<GameObject>();
        Button trickBtn, tensionBtn, dressBtn;

        public bool DialogOpen => dialog && dialog.activeSelf;

        public InfoPanelView(GameObject prefab, Transform parent, Context c)
        {
            ctx = c;
            root = UnityEngine.Object.Instantiate(prefab, parent, false);
            root.name = "Info Panel";
            var info = root.GetComponent<InfoPanelComponent>();
            var list = info ? GameData.Field<SkillListDialogComponent>(info, "skillListDialog") : null;
            dialog = list ? list.gameObject : null;
            if (list)
            {
                content = GameData.Field<GameObject>(list, "missionListContent")?.transform;
                skillTpl = GameData.Field<UIInfoSkillItemComponent>(list, "skillItem")?.gameObject;
                dressTpl = GameData.Field<Dress.Scenes.MasterProfile.SkillDialog>(list, "dressSkillDialogItem")?.gameObject;
                title = GameData.Field<TextMeshProUGUI>(list, "windowTitleText");
                GameData.Field<Button>(list, "dialogButton")?.onClick.AddListener(CloseDialog);
                GameData.Field<Button>(list, "dialogOutside")?.onClick.AddListener(CloseDialog);
                var cv = dialog.GetComponent<Canvas>();
                if (cv) { cv.overrideSorting = true; cv.sortingOrder = 105; }
                if (!dialog.GetComponent<GraphicRaycaster>()) dialog.AddComponent<GraphicRaycaster>();
                dialog.SetActive(false);
            }
            if (info)
            {
                tensionBtn = GameData.Field<Button>(info, "tensionUpSkillButton");
                tensionBtn?.onClick.AddListener(() => Open(0));
                trickBtn = GameData.Field<Button>(info, "danceTrickSkillButton");
                trickBtn?.onClick.AddListener(() => Open(1));
                dressBtn = GameData.Field<Button>(info, "dressSkillButton");
                dressBtn?.onClick.AddListener(() => Open(2));
                GameData.Field<MissionListWindowComponent>(info, "missionList")?.gameObject.SetActive(false); // unused in play
            }
            var qiw = root.GetComponentInChildren<Dress.Scenes.DanceProgram.QuestInfoWindow>(true);
            panels = qiw ? GameData.Field<Dress.Scenes.DanceProgram.MissionPanel[]>(qiw, "missionTable") : null;
            if (qiw)
            {
                foreach (var cv in qiw.GetComponentsInChildren<Canvas>(true)) { cv.overrideSorting = true; cv.sortingOrder = 101; }
                foreach (var a in qiw.GetComponentsInChildren<Animator>(true)) a.enabled = false;
                foreach (var cg in qiw.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
                // its close button isn't part of the dance panel
                GameData.Field<Button>(qiw, "button")?.gameObject.SetActive(false);
            }
            var rootCanvas = root.GetComponent<Canvas>() ?? root.AddComponent<Canvas>();
            rootCanvas.overrideSorting = true; rootCanvas.sortingOrder = 101;
            if (!root.GetComponent<GraphicRaycaster>()) root.AddComponent<GraphicRaycaster>();
            // the skill dialog's texts need Skip's face (outlined as the original's), but for its title,
            // whose serif font is intact; the mission panels keep their original
            // fonts and materials (dark text, the outlined "No.", "Best" and numbers), as the menu's
            // Confirm Mission window does
            var missionsRoot = qiw ? qiw.transform : null;
            foreach (var t in root.GetComponentsInChildren<TMP_Text>(true))
                if (t != title && (!missionsRoot || !t.transform.IsChildOf(missionsRoot))) UseFont(t);
            root.SetActive(false);
            Debug.Log($"[InfoPanel] dialog {(dialog ? "ok" : "missing")}, mission panels {panels?.Length ?? 0}, templates {(skillTpl ? 1 : 0)}+{(dressTpl ? 1 : 0)}");
        }

        static void UseFont(TMP_Text t)
        {
            // the Close button's is plain black on the button (TextFont-B-Fallback)
            if (t.font && t.font.name.Contains("Fallback")) UI.FontFallback.Use(t);
            else UI.FontFallback.UseOutlined(t);
        }

        public void Show(bool on)
        {
            if (!root) return;
            if (!on) CloseDialog();
            root.SetActive(on);
            if (!on) return;
            bool anyTrick = false;
            for (int s = 1; s <= 3; s++) anyTrick |= ctx.trickSlot?.Invoke(s).skill != null;
            // InfoPanelComponent.SetUIType (ISIL + the binary's jump table): while the dance tutorials
            // run (tutorialStep <= 36), class 0-1 (How to Play, Clear conditions) hides all three "i"
            // buttons, class 2 (Master Skill) all but Trick; otherwise Trick only with Trick dancers
            int tc = ctx.tutorialClass;
            if (tensionBtn) tensionBtn.gameObject.SetActive(tc >= 2);
            if (dressBtn) dressBtn.gameObject.SetActive(tc >= 2);
            if (trickBtn) trickBtn.gameObject.SetActive(tc >= 3 && anyTrick);
            for (int i = 0; panels != null && i < panels.Length; i++)
            {
                bool has = ctx.missions != null && i < ctx.missions.Length;
                panels[i].gameObject.SetActive(has);
                if (has) UI.QuestInfoWindow.Fill(panels[i], ctx.missions[i], ctx.liveValue(ctx.missions[i].Type), i,
                    ctx.liveTension != null ? ctx.liveTension() : -1);
            }
        }

        static readonly string[] Titles = { "Unison Skill", "Trick Skill", "Master Skill" };
        static readonly Note.Recommend[] SlotCommand = { Note.Recommend.NONE, Note.Recommend.RIGHT, Note.Recommend.UP, Note.Recommend.LEFT };

        /// SkillListDialogComponent.Open: 0 Unison, 1 Trick, 2 Master.
        public void Open(int type)
        {
            if (!dialog || !content || DialogOpen) return;
            Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.INGAME_PAUSE_OPEN); // SE 125 (SkillListDialogComponent.Open)
            Clear();
            if (title) title.text = Titles[type];
            if (type == 0 && ctx.mainSkill) AddSkill(ctx.mainDressId, ctx.mainSkill, false, Note.Recommend.NONE);
            if (type == 1)
                for (int s = 1; s <= 3; s++)
                {
                    var (id, skill) = ctx.trickSlot(s);
                    if (skill) AddSkill(id, skill, true, SlotCommand[s]);
                }
            if (type == 2 && ctx.masterLevels != null)
                foreach (var lv in ctx.masterLevels) if (lv) AddDressSkill(lv);
            dialog.SetActive(true);
            DialogChanged?.Invoke(true);
            Canvas.ForceUpdateCanvases();
            foreach (var f in dialog.GetComponentsInChildren<ContentSizeFitter>(true)) LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)f.transform);
            FitScroll();
            Debug.Log($"[InfoPanel] {Titles[type]}: {items.Count} items");
        }

        public void CloseDialog()
        {
            if (!DialogOpen) return;
            Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.INGAME_PAUSE_CANCEL);
            dialog.SetActive(false);
            Clear();
            DialogChanged?.Invoke(false);
        }

        /// Raised when a dialog opens (true) or closes (false): the HUD hides the pause menu behind it.
        public event System.Action<bool> DialogChanged;

        void Clear() { foreach (var g in items) if (g) UnityEngine.Object.Destroy(g); items.Clear(); }

        // the scroll view is authored 10 high; let it grow with the items up to a screenful
        void FitScroll()
        {
            var view = content.GetComponentInParent<ScrollRect>(true);
            if (!view) return;
            float h = 0;
            foreach (var g in items) h += ((RectTransform)g.transform).rect.height;
            h = Mathf.Min(h, 1500);
            var vr = (RectTransform)view.transform;
            vr.sizeDelta = new Vector2(vr.sizeDelta.x, h);
            if (view.viewport) view.viewport.sizeDelta = new Vector2(view.viewport.sizeDelta.x, h);
            var le = view.GetComponent<LayoutElement>() ?? view.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = h; le.minHeight = h;
            var win = dialog.transform.Find("Window") as RectTransform;
            if (win) LayoutRebuilder.ForceRebuildLayoutImmediate(win);
        }

        GameObject Clone(GameObject tpl)
        {
            var g = UnityEngine.Object.Instantiate(tpl, content, false);
            g.SetActive(true);
            items.Add(g);
            var le = g.GetComponent<LayoutElement>() ?? g.AddComponent<LayoutElement>();
            le.preferredHeight = ((RectTransform)tpl.transform).sizeDelta.y;
            return g;
        }

        void AddSkill(string dressId, PasvSkillSetting s, bool trick, Note.Recommend cmd)
        {
            if (!skillTpl) return;
            var g = Clone(skillTpl);
            var c = g.GetComponent<UIInfoSkillItemComponent>();
            T F<T>(string n) where T : class => GameData.Field<T>(c, n);
            var cat = ContentCatalog.I;
            var icon = F<Image>("skillIcon"); var sp = cat ? cat.GetSkillIcon(GameData.Field<string>(s, "iconName")) : null;
            if (icon && sp) icon.sprite = sp;
            var cos = F<Image>("costumeIcon"); var dsp = cat ? cat.GetDressIcon(dressId) : null;
            if (cos && dsp) cos.sprite = dsp;
            var name = F<TextMeshProUGUI>("skillName"); if (name) name.text = GameData.Field<string>(s, "pasvName");
            F<GameObject>("tensionUpGroup")?.SetActive(!trick);
            F<GameObject>("danceTrickGroup")?.SetActive(trick);
            string desc = GameData.Field<string>(s, "description");
            var te = F<TextMeshProUGUI>(trick ? "danceTrickSkillEffect" : "tensionUpSkillEffect"); if (te) te.text = desc;
            if (trick)
            {
                var rc = F<TextMeshProUGUI>("danceTrickRecharge");
                if (rc) rc.text = string.Format("{0} Combo", GameData.Field<int>(s, "rechargeCombo"));
                var list = F<Transform>("danceTrickCommandList");
                var tpl = F<GameObject>("danceTrickCommandIcon");
                if (list && tpl && cmd != Note.Recommend.NONE)
                {
                    foreach (Transform k in list) if (k.gameObject != tpl) UnityEngine.Object.Destroy(k.gameObject);
                    var ic = UnityEngine.Object.Instantiate(tpl, list, false);
                    ic.SetActive(true);
                    var cmdIcon = ic.GetComponent<Dress.Scenes.DanceProgram.DanceTrickCommandIcon>();
                    var img = cmdIcon ? GameData.Field<Image>(cmdIcon, "image") : ic.GetComponent<Image>();
                    var arrows = cmdIcon ? GameData.Field<Sprite[]>(cmdIcon, "arrows") : null;
                    // DanceTrickCommandIcon.set_Command (ISIL): image.sprite = arrows[(int)command]
                    // (UP 1 trickarrow_U, RIGHT 3 trickarrow_R, LEFT 4; no rotation)
                    if (img && arrows != null && (int)cmd < arrows.Length && arrows[(int)cmd]) img.sprite = arrows[(int)cmd];
                    if (tpl.transform.parent == list) tpl.SetActive(false);
                }
            }
        }

        public static string AvailableAt(int min, int max) => max <= 0 || max >= 99 ? $"【Available at Unison Lv.{min} or higher】"
                : min == max ? $"【Available at Unison Lv.{min}】" : $"【Available at Unison Lv.{min}～{max}】";

        void AddDressSkill(DressSkillSetting s)
        {
            if (!dressTpl) return;
            var g = Clone(dressTpl);
            foreach (var cg in g.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            foreach (var a in g.GetComponentsInChildren<Animator>(true)) a.enabled = false;
            foreach (var cv in g.GetComponentsInChildren<Canvas>(true)) { cv.overrideSorting = true; cv.sortingOrder = 106; }
            var d = g.GetComponent<Dress.Scenes.MasterProfile.SkillDialog>();
            T F<T>(string n) where T : class => GameData.Field<T>(d, n);
            int lv = GameData.Field<int>(s, "level"), min = GameData.Field<int>(s, "minTensionLevel"), max = GameData.Field<int>(s, "maxTensionLevel");
            int req = GameData.Field<int>(s, "triggerPerfectCount");
            if (lv == 1 && ctx.masterTrigger > 0) req = ctx.masterTrigger; // the per-character override
            var icon = F<Image>("icon"); var sp = ContentCatalog.I ? ContentCatalog.I.GetSkillIcon(GameData.Field<string>(s, "iconName")) : null;
            if (icon && sp) icon.sprite = sp;
            var lt = F<TextMeshProUGUI>("lvText"); if (lt) lt.text = $"<color=#FFFF00>Lv.</color>{lv}"; // literal 6215
            var tl = F<TextMeshProUGUI>("tensionLvText");
            if (tl) tl.text = AvailableAt(min, max);
            var nm = F<TextMeshProUGUI>("nameText");
            // literal 5404
            if (nm) nm.text = string.Format("{0} <size=30>({1} or more Perfects Req.)</size>", GameData.Field<string>(s, "dressSkillName"), req);
            var de = F<TextMeshProUGUI>("descriptionText"); if (de) de.text = GameData.Field<string>(s, "description");
            // the dialog's own close/backdrop buttons belong to the standalone SkillDialog
            F<Button>("closeButton")?.gameObject.SetActive(false);
            F<Button>("bgButton")?.gameObject.SetActive(false);
        }
    }
}
