// The Exhibition (Scenes/DanceProgram/Exhibition.prefab, ExhibitionController), opened from the menu
// bar's Ex button once every Promenade quest is cleared (Progress.ExhibitionActive).
// ExhibitionController.BuildQuestList, as recovered: QuestSaveData.InitializeExhibitionQuest opens
// every Exhibition quest; one QuestBanner per quest (the same banner as Promenade), with the NEW,
// CLEAR and PREV effects; a tap opens the quest's settings (ExQuestSettingScene).
using System;
using System.Collections;
using Dress.Core.Data;
using Rebuild.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public class ExhibitionScreen : MonoBehaviour
    {
        public Action onClose;
        public Action<int> onStart;
        Transform root, contents;
        RectTransform top;
        const float MenuWidth = 1080f, MenuAnimationTime = 0.15f; // as the Promenade's

        public bool IsOpen => root && root.gameObject.activeSelf;

        public static ExhibitionScreen Create(Transform parent)
        {
            var go = Instantiate(ContentCatalog.I.exhibitionPrefab, parent);
            var s = go.AddComponent<ExhibitionScreen>();
            s.root = go.transform;
            foreach (var a in go.GetComponentsInChildren<Animator>(true)) a.enabled = false;
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            s.contents = UIUtil.Find(s.root, "SafeArea/MenuTop/QuestBannerTable/ScrollArea/ScrollView/Contents");
            UIUtil.OnClick(s.root, "SafeArea/BackButton", s.Close);
            UIUtil.FitMenuArea(UIUtil.Find(s.root, "SafeArea") as RectTransform);
            // ExhibitionController is a DanceProgramController: its table sits one menu width (1080)
            // right of MenuTop's origin, shown by sliding MenuTop to x = -1080
            s.top = (RectTransform)UIUtil.Find(s.root, "SafeArea/MenuTop");
            go.SetActive(false);
            return s;
        }

        /// direct: opened from the menu bar (DanceProgramController.isDirectOpen), not on the way back
        /// from a dance. BuildQuestList then shows the Step7_1 "Exhibition" pages while tutorialStep is
        /// below Step9_1 (47): the first time it records Step7_1_6 (46), after that they open with
        /// Close available at once.
        public void Open(bool direct = true)
        {
            root.gameObject.SetActive(true);
            Progress.InitializeExhibitionQuests();
            FitTable();
            Build();
            SaveStore.SaveAll();
            StartCoroutine(Appear(direct));
        }

        // the list slides in from the right; the How to Play pages come up once it is there (Android)
        IEnumerator Appear(bool direct)
        {
            void Place(float x) => top.anchoredPosition = new Vector2(x, top.anchoredPosition.y);
            if (direct)
            {
                Place(0);
                yield return null; // the frame that built the list is a long one
                for (float t = 0; t < MenuAnimationTime; t += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f))
                {
                    Place(-MenuWidth * Mathf.SmoothStep(0, 1, t / MenuAnimationTime));
                    yield return null;
                }
            }
            Place(-MenuWidth);
            var user = SaveStore.User;
            if (direct && user.tutorialStep < Dress.Scenes.Tutorial.TutorialConstants.Step9_1)
            {
                bool seen = user.tutorialStep >= Dress.Scenes.Tutorial.TutorialConstants.Step7_1_6;
                if (!seen) { user.tutorialStep = Dress.Scenes.Tutorial.TutorialConstants.Step7_1_6; SaveStore.SaveAll(); }
                yield return new WaitForSecondsRealtime(0.1f);
                yield return TutorialPages.Show("Step7_1", root, seen);
            }
        }

        // ExhibitionController: the table is as tall as the prefab's MaxArea (the safe area less 500), so
        // on a tall screen the list reaches up to Back
        void FitTable()
        {
            var max = UIUtil.Find(root, "SafeArea/MaxArea") as RectTransform;
            var table = UIUtil.Find(root, "SafeArea/MenuTop/QuestBannerTable") as RectTransform;
            if (!max || !table) return;
            Canvas.ForceUpdateCanvases();
            if (max.rect.height > 0) table.sizeDelta = new Vector2(table.sizeDelta.x, max.rect.height);
        }

        public void Close()
        {
            root.gameObject.SetActive(false);
            onClose?.Invoke();
        }

        void Build()
        {
            var cat = ContentCatalog.I;
            for (int i = contents.childCount - 1; i >= 0; i--) Destroy(contents.GetChild(i).gameObject);
            foreach (int id in GameData.QuestsOf(SetListId.Exhibition))
            {
                if (!Progress.ExhibitionListed(id)) continue;
                var q = GameData.Quest(id);
                var state = SaveStore.QuestState(id);
                var go = Instantiate(cat.questBannerPrefab, contents, false);
                PromenadeScreen.FillQuestBanner(go.transform, q, state);
                // QuestBanner.SetBadge: how many options are still locked, or the all-unlocked mark
                Completion.CountQuest(id, out int unlocked, out int total);
                UIUtil.SetActive(go.transform, "LockBadge", total > unlocked);
                UIUtil.SetActive(go.transform, "AllUnlock", total <= unlocked);
                if (total > unlocked) UIUtil.SetText(go.transform, "LockBadge/LockNumber", (total - unlocked).ToString());
                if (state.Status == QuestStatus.NowOpen || state.Status == QuestStatus.NewOne)
                {
                    PromenadeScreen.SpawnEffect(cat.newEffect, go.transform, "NewEffectPosition");
                    state.Status = QuestStatus.NewOne;
                }
                if (state.Status == QuestStatus.Cleared) PromenadeScreen.SpawnEffect(cat.clearEffect, go.transform, "ClearEffectPosition");
                go.GetComponent<Button>().onClick.AddListener(() => OnQuest(id));
                UIUtil.OnClick(go.transform, "Info", () => StartCoroutine(QuestInfoWindow.Show(id)));
            }
            Debug.Log($"[Exhibition] {contents.childCount} quests");
        }

        public void OnQuest(int id)
        {
            if (ExQuestSettingWindow.PressStart != null) return;
            StartCoroutine(ExQuestSettingWindow.Show(root.parent, id, ok => { if (ok) onStart?.Invoke(id); }));
        }
    }
}
