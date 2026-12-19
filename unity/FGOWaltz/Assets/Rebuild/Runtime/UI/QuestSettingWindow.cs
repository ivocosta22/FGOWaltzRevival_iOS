// The pre-quest dress select ("Confirm Quest Settings": Scenes/DanceProgram/QuestSettingWindow.prefab,
// QuestSettingScene). One CostumeBanner (GameObject/CostumeBanner.prefab) per slot of the quest:
// the main dress with its Unison skill, three sub dresses with their Trick skills.
// CostumeBanner.Initialize, as recovered: the skill is PasvSkillSetting(CharacterSetting.tensionUpSkillId
// + slot no); the main slot shows the TensionUp group, a sub slot the DanceTrick group with its
// flick command (a fixed int[3] per slot: 1st RIGHT, 2nd UP, 3rd LEFT); an empty sub slot shows
// SkillMask. The difficulty override (DanceSetting.GetPasvSkillOverrideSetting) changes values only,
// not the text, so it is not needed here.
// The Epilogue quest (21) lets the three sub dresses be chosen: its sub banners get Change
// (CostumeChangeWindow, stored in QuestData.ActorIdsList), and while tutorialStep < Step8_2 (40)
// the Step8_1 "Changing Dresses" pages show first (closeFirst once Step8_1_2 (39) is recorded);
// starting records Step8_2 (QuestSettingScene.<>c__DisplayClass18_2's Epilogue-gated block).
// Not rebuilt yet: Random, slot locks.
// The original shows it once tutorialStep reaches Step5_2 (before that the plain start dialog).
// On the first open it shows the Step6_1 "Dresses" pages and records Step6_1_5 (36), as
// QuestSettingScene.Initialize does, once only (Android shows them on the first open alone);
// starting the Prologue quest (Bright Voyager) from it shows those pages again (closable at once)
// and records Step6_2 (37), which ends the pre-dance tutorial pages; other quests leave the step.
// The slot labels: SlotNumber.numbers = "Main", "Sub 1", "Sub 2", "Sub 3" (its .cctor's literals).
using System;
using System.Collections;
using Dress.Scenes.Dance.Model;
using Dress.Scenes.DanceProgram;
using Dress.Scenes.Tutorial;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public static class QuestSettingWindow
    {
        static readonly string[] SlotLabels = { "Main", "Sub 1", "Sub 2", "Sub 3" }; // SlotNumber.numbers
        static readonly Note.Recommend[] SlotCommand = { Note.Recommend.NONE, Note.Recommend.RIGHT, Note.Recommend.UP, Note.Recommend.LEFT };

        /// Presses Start on the open window (MENU_SCRIPT "start"); null when none is open.
        public static Action PressStart;
        /// Presses a sub slot's Change (MENU_SCRIPT "change:<slot>" on the Epilogue quest).
        public static Action<int> ChangeSlot;

        public static bool ShouldShow => SaveStore.User.tutorialStep >= TutorialConstants.Step5_2;

        public static IEnumerator Show(Transform parent, int questId, Action<bool> done)
        {
            var cat = ContentCatalog.I;
            var q = GameData.Quest(questId);
            if (cat.questSettingPrefab == null || q == null) { Debug.LogWarning("[QuestSetting] prefab or quest missing"); done(true); yield break; }
            var canvas = UIUtil.MakeCanvas("QuestSetting", 65);
            var go = UnityEngine.Object.Instantiate(cat.questSettingPrefab, canvas.transform, false);
            foreach (var gr in go.GetComponentsInChildren<GraphicRaycaster>(true)) UnityEngine.Object.Destroy(gr);
            foreach (var cs in go.GetComponentsInChildren<CanvasScaler>(true)) UnityEngine.Object.Destroy(cs);
            foreach (var nc in go.GetComponentsInChildren<Canvas>(true)) UnityEngine.Object.Destroy(nc);
            var rt = (RectTransform)go.transform;
            rt.localScale = Vector3.one;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            UIUtil.EnsureEventSystem();

            var scene = go.GetComponent<QuestSettingScene>();
            var slots = GameData.Field<Transform[]>(scene, "costumeSlot");
            bool epilogue = questId == GameData.EpilogueQuestId;
            string[] ids = null;
            int changeSlot = -1;
            void Build()
            {
                ids = ActorIds(questId, q);
                for (int i = 0; i < slots.Length && i < 4; i++)
                {
                    for (int c = slots[i].childCount - 1; c >= 0; c--) UnityEngine.Object.DestroyImmediate(slots[i].GetChild(c).gameObject);
                    var b = UnityEngine.Object.Instantiate(cat.costumeBannerPrefab, slots[i], false);
                    Fill(b, i, ids[i], epilogue);
                    if (epilogue && i > 0)
                    {
                        var change = GameData.Field<Button>(b.GetComponent<CostumeBanner>(), "changeButton");
                        if (change)
                        {
                            change.gameObject.SetActive(true);
                            int slot = i;
                            change.onClick.AddListener(() => changeSlot = slot);
                            foreach (var tmp in change.GetComponentsInChildren<TMP_Text>(true)) FontFallback.Use(tmp);
                        }
                    }
                    foreach (var a in b.GetComponentsInChildren<Animator>(true)) a.enabled = false;
                    foreach (var cg in b.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
                }
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)go.transform);
            }
            Build();
            ChangeSlot = slot => changeSlot = slot;
            foreach (var a in go.GetComponentsInChildren<Animator>(true)) a.enabled = false;
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            // only the button labels' font asset is mismatched (Close/Start render garbled); other
            // texts keep their font, missing glyphs come from the global fallback
            foreach (var tmp in go.GetComponentsInChildren<TMP_Text>(true))
                if (tmp.GetComponentInParent<Button>(true) && !tmp.GetComponentInParent<CostumeBanner>(true)) FontFallback.Use(tmp);
            // the window fades in (1/6 s) and out (0.25 s), backdrop included, as on Android (no
            // zoom); hidden while the layout settles
            var winGroup = go.GetComponent<CanvasGroup>();
            if (!winGroup) winGroup = go.AddComponent<CanvasGroup>();
            winGroup.alpha = 0;
            // the slots size to their banners
            LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
            // the list opens at the top (Main Dress Settings), as on Android; the layout settles a
            // frame later, so again then
            var scroll = go.GetComponentInChildren<ScrollRect>(true);
            if (scroll)
            {
                scroll.verticalNormalizedPosition = 1;
                for (int f = 0; f < 6; f++)   // the banners' layout keeps settling for a few frames
                {
                    yield return null;
                    Canvas.ForceUpdateCanvases();
                    scroll.StopMovement();
                    scroll.verticalNormalizedPosition = 1;
                }
            }

            int result = -1; // 0 back, 1 start
            bool busy = false;
            GameData.Field<Button>(scene, "backButton")?.onClick.AddListener(() => { if (!busy) result = 0; });
            GameData.Field<Button>(scene, "backdropButton")?.onClick.AddListener(() => { if (!busy) result = 0; });
            GameData.Field<Button>(scene, "startButton")?.onClick.AddListener(() => { if (!busy) result = 1; });
            var host = canvas.gameObject.AddComponent<MonoBehaviourHost>();
            host.StartCoroutine(WindowFade(winGroup, true));
            // the window's "i" opens the quest's missions ("Confirm Mission"), as on Android
            System.Collections.IEnumerator Missions()
            {
                yield return QuestInfoWindow.Show(questId);
                busy = false;
            }
            GameData.Field<Button>(scene, "infoButton")?.onClick.AddListener(() =>
            {
                if (busy) return;
                busy = true;
                host.StartCoroutine(Missions());
            });
            Debug.Log($"[QuestSetting] quest {questId}: {string.Join(", ", ids)}");

            var user = SaveStore.User;
            if (user.tutorialStep < TutorialConstants.Step6_1_5)
            {
                // once, as on Android: later opens (before the first Start) show no pages
                user.tutorialStep = TutorialConstants.Step6_1_5; SaveStore.SaveAll();
                busy = true;
                yield return Pages(canvas.transform, false, () => busy = false);
            }
            else if (epilogue && user.tutorialStep >= TutorialConstants.Step6_2 && user.tutorialStep < TutorialConstants.Step8_2)
            {
                bool seen = user.tutorialStep >= TutorialConstants.Step8_1_2;
                if (!seen) { user.tutorialStep = TutorialConstants.Step8_1_2; SaveStore.SaveAll(); }
                busy = true;
                yield return TutorialPages.Show("Step8_1", canvas.transform, seen);
                busy = false;
            }
            PressStart = () => result = 1;
            CaptureIfRequested("menu_questsetting");

            while (result < 0)
            {
                if (changeSlot > 0 && !busy)
                {
                    int slot = changeSlot; changeSlot = -1;
                    busy = true;
                    canvas.gameObject.SetActive(false);
                    bool closed = false;
                    yield return CostumeChangeWindow.Show(parent, questId, slot, () => closed = true);
                    while (!closed) yield return null;
                    canvas.gameObject.SetActive(true);
                    Build();
                    Debug.Log($"[QuestSetting] quest {questId}: {string.Join(", ", ids)}");
                    busy = false;
                }
                changeSlot = -1;
                yield return null;
            }
            PressStart = null; ChangeSlot = null;
            // QuestSettingScene's Start (<Initialize>b__2): only for QuestMasterData.PrologueQuestId (5,
            // Bright Voyager) and while !IsFinishStep(Step6_2): records Step6_1_5 if not yet, then
            // TutorialManager.DisplayPageView(Step6_1_1, Step6_2, isCloseFirst: IsFinishStep(Step6_1_5)).
            // Any other quest leaves the step alone, so the earlier songs keep their pre-dance pages.
            if (result == 1 && questId == GameData.PrologueQuestId && user.tutorialStep < TutorialConstants.Step6_2)
            {
                bool closeFirst = user.tutorialStep >= TutorialConstants.Step6_1_5;
                if (!closeFirst) { user.tutorialStep = TutorialConstants.Step6_1_5; SaveStore.SaveAll(); }
                busy = true;
                yield return TutorialPages.Show("Step6_1", canvas.transform, closeFirst);
                user.tutorialStep = TutorialConstants.Step6_2;
                SaveStore.SaveAll();
            }
            else if (result == 1 && epilogue && user.tutorialStep < TutorialConstants.Step8_2)
            {
                user.tutorialStep = TutorialConstants.Step8_2;
                SaveStore.SaveAll();
            }
            yield return WindowFade(winGroup, false);
            UnityEngine.Object.Destroy(canvas.gameObject);
            done(result == 1);
        }

        static IEnumerator WindowFade(CanvasGroup g, bool open)
        {
            float len = open ? 1f / 6f : 0.25f;
            g.blocksRaycasts = open;
            for (float t = 0; t < len; t += Time.unscaledDeltaTime)
            {
                if (!g) yield break;
                g.alpha = open ? t / len : 1 - t / len;
                yield return null;
            }
            if (g) g.alpha = open ? 1 : 0;
        }

        static IEnumerator Pages(Transform parent, bool closeFirst, Action after)
        {
            yield return TutorialPages.Show("Step6_1", parent, closeFirst);
            after();
        }

        /// The user's choice (QuestData.ActorIdsList) or the quest's defaults; "" is an empty slot.
        public static string[] ActorIds(int questId, Dress.Core.Data.QuestMasterData q)
        {
            var chosen = SaveStore.QuestState(questId).ActorIdsList;
            var src = chosen != null && Array.Exists(chosen, s => !string.IsNullOrEmpty(s)) ? chosen : q.actorIds;
            var ids = new string[4];
            for (int i = 0; i < 4; i++) ids[i] = src != null && i < src.Length ? src[i] ?? "" : "";
            return ids;
        }

        public static void Fill(GameObject go, int no, string actorId, bool changeable = true)
        {
            var cat = ContentCatalog.I;
            var b = go.GetComponent<CostumeBanner>();
            T F<T>(string name) => GameData.Field<T>(b, name);
            F<UnlockButton>("lockMask")?.gameObject.SetActive(false);
            F<QuestToggleButton>("randomButton")?.gameObject.SetActive(false);
            F<GameObject>("randomMask")?.SetActive(false);
            F<Button>("changeButton")?.gameObject.SetActive(false);

            var slot = F<SlotNumber>("slotNumber");
            if (slot)
            {
                var bg = slot.GetComponent<Image>();
                var sprite = GameData.Field<Sprite>(slot, no == 0 ? "background_1st" : "background_others");
                if (bg && sprite) bg.sprite = sprite;
                var label = slot.GetComponentInChildren<TMP_Text>(true);
                if (label) label.text = SlotLabels[no];
            }

            var character = GameData.Character(actorId);
            var skill = character ? GameData.PasvSkill(GameData.Field<int>(character, "tensionUpSkillId") + no) : null;
            bool empty = character == null;
            // CostumeBanner2 (the costume-change preview) shows the name and flavour text instead
            var nameText = F<TextMeshProUGUI>("costumeName");
            if (nameText) nameText.text = character ? GameData.Field<string>(character, "costumeName") : "";
            var flavor = F<TextMeshProUGUI>("flavorText");
            if (flavor) flavor.text = character ? GameData.Field<string>(character, "flavorText") : "";
            var icon = F<Image>("costumeIcon");
            if (!empty && icon)
            {
                // Android: the DressIcons portrait (cut corners, its own background) at its own size
                // (about 172x188) inside the 200x200 frame, not the transparent one stretched square
                var banner = cat.GetBannerDressIcon(actorId);
                var s = banner ? banner : cat.GetDressIcon(actorId);
                if (s) icon.sprite = s;
                if (banner) icon.rectTransform.sizeDelta = banner.rect.size;
            }
            var mask = F<GameObject>("skillMask");
            if (mask)
            {
                mask.SetActive(empty);
                // Android leaves an empty slot's "To enable Tricks ... with the Change button" text blank
                // where there is no Change button (assumed: shown only where slots can be changed)
                foreach (var t in mask.GetComponentsInChildren<TMP_Text>(true)) t.gameObject.SetActive(changeable);
            }
            F<GameObject>("tensionUpGroup")?.SetActive(!empty && no == 0);
            F<GameObject>("danceTrickGroup")?.SetActive(!empty && no > 0);
            var skillName = F<TextMeshProUGUI>("skillName");
            var skillIcon = F<Image>("skillIcon");
            if (empty || skill == null)
            {
                if (skillName) skillName.text = "";
                // CostumeBanner.Clear shows the placeholders nullIcon / nullSkillIcon, which its Awake
                // takes from the two Images' prefab sprites: a fresh banner already shows them
                if (skillIcon) skillIcon.enabled = true;
                return;
            }
            string desc = GameData.Field<string>(skill, "description");
            if (skillName) skillName.text = GameData.Field<string>(skill, "pasvName");
            var si = cat.GetSkillIcon(GameData.Field<string>(skill, "iconName"));
            if (skillIcon && si) skillIcon.sprite = si;
            if (no == 0)
            {
                var e = F<TextMeshProUGUI>("tensionUpSkillEffect");
                if (e) e.text = desc;
                return;
            }
            var effect = F<TextMeshProUGUI>("danceTrickSkillEffect");
            if (effect) effect.text = desc;
            var list = F<Transform>("danceTrickCommandList");
            var iconPrefab = F<GameObject>("danceTrickCommandIcon");
            if (list == null || iconPrefab == null) return;
            foreach (Transform c in list) UnityEngine.Object.Destroy(c.gameObject);
            for (int k = 0; k < 3; k++)
            {
                var ci = UnityEngine.Object.Instantiate(iconPrefab, list, false);
                var cmd = ci.GetComponent<DanceTrickCommandIcon>();
                var img = GameData.Field<Image>(cmd, "image");
                var arrows = GameData.Field<Sprite[]>(cmd, "arrows");
                int a = (int)SlotCommand[no];
                if (img && arrows != null && a < arrows.Length && arrows[a]) img.sprite = arrows[a];
            }
        }

        static void CaptureIfRequested(string name)
        {
            if (Environment.GetEnvironmentVariable("MENU_RETURN_CAP") != "1") return;
            var host = UnityEngine.Object.FindAnyObjectByType<MonoBehaviourHost>();
            if (host) host.StartCoroutine(Capture(name));
        }

        static IEnumerator Capture(string name)
        {
            yield return new WaitForSeconds(0.5f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.persistentDataPath, name + ".png"), tex.EncodeToPNG());
            UnityEngine.Object.Destroy(tex);
        }
    }
}
