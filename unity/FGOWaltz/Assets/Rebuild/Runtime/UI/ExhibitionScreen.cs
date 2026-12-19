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
            var top = (RectTransform)UIUtil.Find(s.root, "SafeArea/MenuTop");
            top.anchoredPosition = new Vector2(-1080f, top.anchoredPosition.y);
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
            Build();
            SaveStore.SaveAll();
            var user = SaveStore.User;
            if (direct && user.tutorialStep < Dress.Scenes.Tutorial.TutorialConstants.Step9_1)
            {
                bool seen = user.tutorialStep >= Dress.Scenes.Tutorial.TutorialConstants.Step7_1_6;
                if (!seen) { user.tutorialStep = Dress.Scenes.Tutorial.TutorialConstants.Step7_1_6; SaveStore.SaveAll(); }
                StartCoroutine(TutorialPages.Show("Step7_1", root, seen));
            }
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
