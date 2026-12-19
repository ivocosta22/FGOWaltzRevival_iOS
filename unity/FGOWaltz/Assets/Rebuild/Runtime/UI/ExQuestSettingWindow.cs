// "Change Quest Settings" for an Exhibition quest (Scenes/DanceProgram/ExQuestSettingWindow.prefab,
// ExQuestSettingScene). ExQuestSettingScene.customSettings holds one object per customize factor
// (see Rebuild.Data.Exhibition): the toggle buttons of the mode, servant, stage and song groups, and
// the dress slots. A locked option shows its DP price and unlocks after a confirmation; an open one
// is selected with a tap. playModeDescription gives the text under the mode buttons.
// Dress slots: CostumeBanner with Change (open once factor 21+2s is unlocked) and Random (22+2s).
// AR mode can't run here: it keeps the prefab's "Cannot Select" mask.
// Until servant select is active (the Special quest cleared), ExQuestSettingScene.Initialize hides
// every servantSettings object and mapSettings[4] (recovered).
// Unlocking (ExQuestSettingScene.DisplayUnlockWindow): UnlockConfirmWindow asks (or reports too
// little DP); after the unlock it shows the new completion rate and the next reward goal, updates
// the menu bar, then shows an AchievementRewardWindow for every reward goal reached.
// At 100% a dialog congratulates once (UserSaveData.attentionComplete); the end roll that follows
// in the original (UserSaveData.endroll, EndRollLayer) isn't rebuilt.
// Not rebuilt: the NEW effects on freshly affordable options.
using System;
using System.Collections;
using System.Collections.Generic;
using Dress.Scenes.DanceProgram;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public static class ExQuestSettingWindow
    {
        /// Presses Start on the open window (MENU_SCRIPT "start"); null when none is open.
        public static Action PressStart;
        /// MENU_SCRIPT "exsel:<factor>": taps an option of the open window.
        public static Action<int> Tap;

        public static IEnumerator Show(Transform parent, int questId, Action<bool> done)
        {
            var cat = ContentCatalog.I;
            var q = GameData.Quest(questId);
            if (cat.exQuestSettingPrefab == null || q == null) { Debug.LogWarning("[ExQuestSetting] prefab or quest missing"); done(false); yield break; }
            Exhibition.Ensure(questId);
            SaveStore.SaveAll();
            var canvas = UIUtil.MakeCanvas("ExQuestSetting", 65);
            var go = UnityEngine.Object.Instantiate(cat.exQuestSettingPrefab, canvas.transform, false);
            foreach (var gr in go.GetComponentsInChildren<GraphicRaycaster>(true)) UnityEngine.Object.Destroy(gr);
            foreach (var cs in go.GetComponentsInChildren<CanvasScaler>(true)) UnityEngine.Object.Destroy(cs);
            foreach (var nc in go.GetComponentsInChildren<Canvas>(true)) UnityEngine.Object.Destroy(nc);
            var rt = (RectTransform)go.transform;
            rt.localScale = Vector3.one;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            foreach (var a in go.GetComponentsInChildren<Animator>(true)) a.enabled = false;
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            UIUtil.EnsureEventSystem();

            var scene = go.GetComponent<ExQuestSettingScene>();
            var custom = GameData.Field<GameObject[]>(scene, "customSettings");
            var modeText = GameData.Field<string[]>(scene, "playModeDescription");
            var modeDesc = FindDeep(go.transform, "ModeDesc")?.GetComponent<TMP_Text>();
            var slots = GameData.Field<Transform[]>(scene, "costumeSlot");
            var host = canvas.gameObject.AddComponent<MonoBehaviourHost>();
            bool busy = false;
            int result = -1;
            Action refresh = null;

            void OnOption(int f)
            {
                if (f <= -100) // MENU_SCRIPT change:<slot>
                {
                    int s0 = -100 - f;
                    var b0 = slots[s0].GetComponentInChildren<CostumeBanner>();
                    GameData.Field<Button>(b0, "changeButton")?.onClick.Invoke();
                    return;
                }
                if (busy || f == Exhibition.Mode + 3) return; // AR
                if (!Exhibition.Unlocked(questId, f))
                {
                    busy = true;
                    int cost = Exhibition.Cost(questId, f), dp = SaveStore.User.DP;
                    string title = Exhibition.Title(f);
                    if (dp < cost) UnlockWindow.LackDP(dp, cost, () => busy = false);
                    else
                        UnlockWindow.Confirm(q.songTitle, title, dp, cost, ok =>
                        {
                            if (!ok || !Exhibition.Unlock(questId, f)) { busy = false; return; }
                            if (Exhibition.GroupOf(f) != Exhibition.DressSlot) Exhibition.Select(questId, f);
                            refresh();
                            host.StartCoroutine(AfterUnlock(q.songTitle, title, () => busy = false));
                        });
                    return;
                }
                if (Exhibition.GroupOf(f) == Exhibition.DressSlot) return;
                Exhibition.Select(questId, f);
                refresh();
            }

            // the toggle groups
            for (int f = 0; f < Exhibition.DressSlot && f < custom.Length; f++)
            {
                if (!custom[f]) continue;
                var tb = custom[f].GetComponent<QuestToggleButton>();
                if (!tb) continue;
                int id = f;
                if (!custom[f].GetComponent<Graphic>()) { var img = custom[f].AddComponent<Image>(); img.color = new Color(0, 0, 0, 0); }
                var hit = custom[f].GetComponent<Button>();
                if (!hit) { hit = custom[f].AddComponent<Button>(); hit.transition = Selectable.Transition.None; }
                hit.onClick.AddListener(() => OnOption(id));
                var lockBtn = GameData.Field<Button>(GameData.Field<UnlockButton>(tb, "locked"), "button");
                lockBtn?.onClick.AddListener(() => OnOption(id));
            }

            if (!Completion.ServantSelectActive)
            {
                var servants = GameData.Field<GameObject[]>(scene, "servantSettings");
                var maps = GameData.Field<GameObject[]>(scene, "mapSettings");
                if (servants != null) foreach (var s in servants) if (s) s.SetActive(false);
                if (maps != null && maps.Length > 4 && maps[4]) maps[4].SetActive(false);
                Debug.Log($"[ExQuestSetting] servant select not active: hid {string.Join(", ", Array.ConvertAll(servants ?? new GameObject[0], s => s ? s.name : "-"))}" +
                          $" and {(maps != null && maps.Length > 4 && maps[4] ? maps[4].name : "-")}");
            }

            // ExQuestSettingScene.Initialize: an opened option not played yet carries the NEW effect
            // (DisplayNewEffect, DanceProgramSetting.newEffect at its NewEffectPosition); an unlock
            // adds it to the option just bought the same way.
            var newMarks = new Dictionary<int, GameObject>();
            void SetNew(int f, QuestToggleButton tb, bool on)
            {
                newMarks.TryGetValue(f, out var fx);
                if (on && !fx && cat.newEffect)
                {
                    var anchor = FindDeep(tb.transform, "NewEffectPosition") ?? tb.transform;
                    newMarks[f] = UnityEngine.Object.Instantiate(cat.newEffect, anchor, false);
                }
                else if (!on && fx) { UnityEngine.Object.Destroy(fx); newMarks.Remove(f); }
            }

            refresh = () =>
            {
                for (int f = 0; f < Exhibition.DressSlot && f < custom.Length; f++)
                {
                    var tb = custom[f] ? custom[f].GetComponent<QuestToggleButton>() : null;
                    if (!tb) continue;
                    bool ar = f == Exhibition.Mode + 3;
                    bool unlocked = Exhibition.Unlocked(questId, f);
                    bool selected = Exhibition.Selected(questId, Exhibition.GroupOf(f)) == f;
                    var ub = GameData.Field<UnlockButton>(tb, "locked");
                    if (ub)
                    {
                        ub.gameObject.SetActive(!unlocked && !ar);
                        var t = GameData.Field<TextMeshProUGUI>(ub, "unlockDP");
                        if (t) t.text = Exhibition.Cost(questId, f).ToString("N0");
                    }
                    GameData.Field<GameObject>(tb, "normal")?.SetActive(unlocked && !selected && !ar);
                    GameData.Field<GameObject>(tb, "active")?.SetActive(unlocked && selected && !ar);
                    GameData.Field<GameObject>(tb, "disable")?.SetActive(true);
                    var mask = tb.transform.Find("UnuseMask");
                    if (mask) mask.gameObject.SetActive(ar);
                    SetNew(f, tb, unlocked && !ar && !Exhibition.FirstPlayed(questId, f));
                }
                var s = SaveStore.QuestState(questId).Setting;
                if (modeDesc && modeText != null && (int)s.playMode < modeText.Length) modeDesc.text = modeText[(int)s.playMode];

                var ids = Exhibition.ActorIds(questId);
                for (int i = 0; i < slots.Length && i < 4; i++)
                {
                    for (int c = slots[i].childCount - 1; c >= 0; c--) UnityEngine.Object.Destroy(slots[i].GetChild(c).gameObject);
                    var b = UnityEngine.Object.Instantiate(cat.costumeBannerPrefab, slots[i], false);
                    QuestSettingWindow.Fill(b, i, ids[i]);
                    foreach (var a in b.GetComponentsInChildren<Animator>(true)) a.enabled = false;
                    SetupSlot(b.GetComponent<CostumeBanner>(), i);
                }
                foreach (var tmp in go.GetComponentsInChildren<TMP_Text>(true))
                    if (tmp.GetComponentInParent<Button>(true) && !tmp.GetComponentInParent<CostumeBanner>(true) && !tmp.GetComponentInParent<QuestToggleButton>(true)) FontFallback.Use(tmp);
                LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
            };

            void SetupSlot(CostumeBanner b, int slot)
            {
                int change = Exhibition.DressChange(slot), random = Exhibition.DressRandom(slot);
                var changeBtn = GameData.Field<Button>(b, "changeButton");
                var lockMask = GameData.Field<UnlockButton>(b, "lockMask");
                bool open = Exhibition.Unlocked(questId, change);
                if (changeBtn)
                {
                    changeBtn.gameObject.SetActive(open);
                    changeBtn.onClick.RemoveAllListeners();
                    changeBtn.onClick.AddListener(() =>
                    {
                        if (busy) return;
                        busy = true;
                        host.StartCoroutine(CostumeChangeWindow.Show(canvas.transform, questId, slot, () => { busy = false; refresh(); }));
                    });
                }
                if (lockMask)
                {
                    lockMask.gameObject.SetActive(!open);
                    var t = GameData.Field<TextMeshProUGUI>(lockMask, "unlockDP");
                    if (t) t.text = Exhibition.Cost(questId, change).ToString("N0");
                    var lb = GameData.Field<Button>(lockMask, "button");
                    if (lb) { lb.onClick.RemoveAllListeners(); lb.onClick.AddListener(() => OnOption(change)); }
                }
                // Random: shown once the dress change is open; on/off, or locked with its price
                var rb = GameData.Field<QuestToggleButton>(b, "randomButton");
                if (rb)
                {
                    rb.gameObject.SetActive(open);
                    bool rOpen = Exhibition.Unlocked(questId, random);
                    var s = SaveStore.QuestState(questId).Setting;
                    bool on = s.randomDress != null && slot < s.randomDress.Length && s.randomDress[slot];
                    var rub = GameData.Field<UnlockButton>(rb, "locked");
                    if (rub)
                    {
                        rub.gameObject.SetActive(!rOpen);
                        var t = GameData.Field<TextMeshProUGUI>(rub, "unlockDP");
                        if (t) t.text = Exhibition.Cost(questId, random).ToString("N0");
                    }
                    GameData.Field<GameObject>(rb, "normal")?.SetActive(rOpen && !on);
                    GameData.Field<GameObject>(rb, "active")?.SetActive(rOpen && on);
                    GameData.Field<GameObject>(b, "randomMask")?.SetActive(rOpen && on);
                    if (!rb.GetComponent<Graphic>()) { var img = rb.gameObject.AddComponent<Image>(); img.color = new Color(0, 0, 0, 0); }
                    var hit = rb.GetComponent<Button>();
                    if (!hit) { hit = rb.gameObject.AddComponent<Button>(); hit.transition = Selectable.Transition.None; }
                    hit.onClick.RemoveAllListeners();
                    hit.onClick.AddListener(() =>
                    {
                        if (busy) return;
                        if (!Exhibition.Unlocked(questId, random)) { OnOption(random); return; }
                        var st = SaveStore.QuestState(questId);
                        var set = st.Setting;
                        set.randomDress[slot] = !set.randomDress[slot];
                        st.Setting = set;
                        SaveStore.SaveAll();
                        refresh();
                    });
                }
            }

            refresh();
            GameData.Field<Button>(scene, "backButton")?.onClick.AddListener(() => { if (!busy) result = 0; });
            GameData.Field<Button>(scene, "backdropButton")?.onClick.AddListener(() => { if (!busy) result = 0; });
            GameData.Field<Button>(scene, "startButton")?.onClick.AddListener(() => { if (!busy) result = 1; });
            GameData.Field<Button>(scene, "infoButton")?.gameObject.SetActive(false); // its pages (Step7) aren't mapped yet
            PressStart = () => result = 1;
            Tap = OnOption;
            Debug.Log($"[ExQuestSetting] quest {questId} '{q.songTitle}': {string.Join(", ", Exhibition.ActorIds(questId))}");
            if (Environment.GetEnvironmentVariable("MENU_RETURN_CAP") == "1")
            {
                yield return new WaitForSeconds(0.5f);
                yield return new WaitForEndOfFrame();
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.persistentDataPath, "menu_exquestsetting.png"), tex.EncodeToPNG());
                UnityEngine.Object.Destroy(tex);
            }
            while (result < 0) yield return null;
            PressStart = null; Tap = null;
            UnityEngine.Object.Destroy(canvas.gameObject);
            done(result == 1);
        }

        static readonly string CompleteText = "Congratulations!\n\nThe Exhibition's Completion Rate\nhas reached 100%,\nand all goals have been cleared.";

        /// After an unlock: the new completion rate and next goal, the menu bar, then the rewards.
        static IEnumerator AfterUnlock(string song, string title, Action done)
        {
            float ratio = Completion.Ratio;
            int next = Completion.NextUnearnedGoal(ratio);
            bool closed = false;
            UnlockWindow.Unlocked(song, title, ratio, next, () => closed = true);
            HomeScreen.MenuBarChanged?.Invoke();
            while (!closed) yield return null;
            foreach (var a in Completion.Earn(ratio))
                yield return AchievementRewardView.Show(a);
            var user = SaveStore.User;
            if (ratio >= 100f && !user.attentionComplete)
            {
                user.attentionComplete = true;
                SaveStore.SaveAll();
                bool shown = false;
                ConfirmWindow.Show(null, CompleteText, "Close", null, _ => shown = true);
                while (!shown) yield return null;
            }
            HomeScreen.MenuBarChanged?.Invoke();
            done();
        }

        static Transform FindDeep(Transform t, string name)
        {
            if (t.name == name) return t;
            foreach (Transform c in t) { var r = FindDeep(c, name); if (r) return r; }
            return null;
        }
    }
}
