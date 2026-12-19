// Setlist and quest unlocking, ported from the ISIL:
//  DanceProgramController.CheckSetList (run when Promenade opens), for setlists 1..6:
//    - every quest of the setlist Cleared -> the setlist becomes Cleared;
//      else any quest Marked while the setlist is NewOne -> the setlist becomes Marked;
//    - a Closed setlist opens (Status NowOpen) if it is setlist 1, or if the previous setlist is
//      Cleared; Exhibition (6) opens only while the Exhibition is active.
//  QuestSaveData.IsActiveExhibition has no ISIL; the game's own text ("Unlocked by clearing all of
//  Promenade", homeSceneStrings[0]) gives the rule: every quest of setlists 1..5 Cleared.
//  QuestSaveData.InitializeExhibitionQuest opens every Exhibition quest.
//  QuestBannerTable.Initialize (run when a setlist's quest list is shown):
//    - a Closed quest opens if its id is 0 or quest (id - 1) is Cleared;
//    - NEXT marks the last open, uncleared quest of the list;
//    - while building the banners NowOpen becomes NewOne (the NEW effect plays on both).
//  SetListData.Open / QuestData.Open set Status = NowOpen (1).
using Dress.Core.Data;
using UnityEngine;

namespace Rebuild.Data
{
    public static class Progress
    {
        public static SetListData SetList(SetListId id) => SaveStore.Quest.SetListDatas[(int)id];

        /// DanceProgramController.CheckSetList. Returns true if a setlist was opened.
        public static bool CheckSetLists()
        {
            bool opened = false;
            for (int id = 1; id <= 6; id++)
            {
                var s = SetList((SetListId)id);
                var quests = GameData.QuestsOf((SetListId)id);
                int cleared = 0, marked = 0;
                foreach (var q in quests)
                {
                    var st = SaveStore.QuestState(q).Status;
                    if (st == QuestStatus.Cleared) cleared++;
                    else if (st == QuestStatus.Marked) marked++;
                }
                if (quests.Length > 0 && cleared == quests.Length) { s.Status = QuestStatus.Cleared; continue; }
                if (marked >= 1 && s.Status == QuestStatus.NewOne) { s.Status = QuestStatus.Marked; continue; }
                if (s.Status != QuestStatus.Closed) continue;
                if (id == 1 || (id < 6 && SetList((SetListId)(id - 1)).Status == QuestStatus.Cleared) || (id == 6 && ExhibitionActive))
                {
                    s.Status = QuestStatus.NowOpen;
                    opened = true;
                }
            }
            return opened;
        }

        public static bool ExhibitionActive
        {
            get
            {
                for (int id = 1; id <= 5; id++)
                    foreach (var q in GameData.QuestsOf((SetListId)id))
                        if (SaveStore.QuestState(q).Status != QuestStatus.Cleared) return false;
                return true;
            }
        }

        /// QuestSaveData.InitializeExhibitionQuest: the setlist and its quests open, each with its four
        /// starting factors. The two special quests stay closed there; ExhibitionController lists
        /// SpecialEx1 (44) once its completion reward is earned and SpecialEx2 (45) once the Special
        /// quest (23) is cleared, so they open here under the same conditions.
        public static void InitializeExhibitionQuests()
        {
            var s = SetList(SetListId.Exhibition);
            if (s.Status == QuestStatus.Closed) s.Status = QuestStatus.NowOpen;
            foreach (var q in GameData.QuestsOf(SetListId.Exhibition))
            {
                var st = SaveStore.QuestState(q);
                if (st.Status == QuestStatus.Closed && ExhibitionListed(q)) st.Status = QuestStatus.NowOpen;
                Exhibition.Ensure(q);
            }
        }

        /// ExhibitionController.BuildQuestList's filter.
        public static bool ExhibitionListed(int questId)
        {
            if (questId == GameData.SpecialEx1QuestId) return Completion.Has(AchievementId.Exihibition_Special1);
            if (questId == GameData.SpecialEx2QuestId) return SaveStore.QuestState(GameData.SpecialQuestId).Status == QuestStatus.Cleared;
            return true;
        }

        /// The quest-opening half of QuestBannerTable.Initialize. Returns the index (in
        /// GameData.QuestsOf order) of the NEXT quest, or -1.
        public static int OpenQuests(SetListId setlist)
        {
            var quests = GameData.QuestsOf(setlist);
            int next = -1;
            for (int i = 0; i < quests.Length; i++)
            {
                var q = SaveStore.QuestState(quests[i]);
                if (q.Status == QuestStatus.Closed &&
                    (quests[i] == 0 || SaveStore.QuestState(quests[i] - 1).Status == QuestStatus.Cleared))
                    q.Status = QuestStatus.NowOpen;
                if (q.Status >= QuestStatus.NowOpen && q.Status <= QuestStatus.Marked) next = i;
            }
            return next;
        }
    }
}
