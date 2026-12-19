// The Exhibition completion rate ("C.R.") and its rewards, ported from the ISIL:
//  QuestSaveData.CountExhibitionUnlock(quest, excludeServantSelect = true): total = factor count - 4,
//    unlocked = unlocked factors - 4 (the four InitializeExhibitionQuest opens for free); with
//    excludeServantSelect and servant select not active, total -= 3.
//  CountTotalExhibitionUnlock: the sum over Exhibition quests that are not Closed (exclude = true);
//    the menu bar's Ex badge shows total - unlocked.
//  ExhibitionUnlockRatio: 100 * sum(unlocked) / sum(total) over every Exhibition quest (exclude = false).
//  IsActiveServantSelect: QuestMasterData.SpecialQuestId (23, THIS ILLUSION) cleared.
//  AchievementData.GetNextGoal(now): the smallest Goal above now and below 100 (null if none).
//  Rewards (AchievementId): 0 AdditionalDress (dress Ch001_0003 joins CostumeChange), 1 Exhibition
//    quest SpecialEx1 (44), 2 SpecialEx2 (quest 23 shown on the Promenade setlist table), 3 the
//    Favorite Dress setting. ExQuestSettingScene.DisplayUnlockWindow grants them after an unlock.
using System.Collections.Generic;
using System.Linq;
using Dress.Core.Data;

namespace Rebuild.Data
{
    public static class Completion
    {
        public const string AdditionalDressId = "Ch001_0003"; // CostumeChangeScene's literal

        public static bool ServantSelectActive => SaveStore.QuestState(GameData.SpecialQuestId).Status == QuestStatus.Cleared;

        public static void CountQuest(int questId, out int unlocked, out int total, bool excludeServantSelect = true)
        {
            var u = SaveStore.QuestState(questId).CustomizeFactorUnlock;
            bool fresh = u == null || u.Length == 0; // JsonUtility reads a never-set array as empty
            total = (fresh ? Exhibition.FactorCount : u.Length) - 4;
            unlocked = fresh ? 0 : u.Count(x => x) - 4;
            if (excludeServantSelect && !ServantSelectActive) total -= 3;
        }

        public static void CountTotal(out int unlocked, out int total)
        {
            unlocked = total = 0;
            foreach (int id in GameData.QuestsOf(SetListId.Exhibition))
            {
                if (SaveStore.QuestState(id).Status == QuestStatus.Closed) continue;
                CountQuest(id, out int u, out int t);
                unlocked += u; total += t;
            }
        }

        public static float Ratio
        {
            get
            {
                int unlocked = 0, total = 0;
                foreach (int id in GameData.QuestsOf(SetListId.Exhibition))
                {
                    CountQuest(id, out int u, out int t, false);
                    unlocked += u; total += t;
                }
                return total > 0 ? 100f * unlocked / total : 0f;
            }
        }

        /// The Ex badge number: options still to unlock in the open Exhibition quests.
        public static int BadgeCount { get { CountTotal(out int u, out int t); return t - u; } }

        public static AchievementData NextGoal(int now)
        {
            AchievementData best = null;
            int goal = 100;
            foreach (var a in GameData.Achievements)
                if (a.Goal > now && a.Goal < goal) { best = a; goal = a.Goal; }
            return best;
        }

        static bool[] Unlocked
        {
            get
            {
                var user = SaveStore.User;
                user.Achievement ??= new Achievement();
                int n = GameData.Achievements.Max(a => a.Id) + 1;
                if (user.Achievement.Unlocked == null || user.Achievement.Unlocked.Length < n)
                {
                    var a = new bool[n];
                    if (user.Achievement.Unlocked != null) System.Array.Copy(user.Achievement.Unlocked, a, user.Achievement.Unlocked.Length);
                    user.Achievement.Unlocked = a;
                }
                return user.Achievement.Unlocked;
            }
        }

        public static bool Has(AchievementId id) => Unlocked[(int)id];

        /// The smallest Goal not yet earned ("Next C.R. Reward"); 100 once all are earned.
        public static int NextUnearnedGoal(float ratio)
        {
            var u = Unlocked;
            var next = GameData.Achievements.Where(a => !u[a.Id] && a.Goal > ratio).OrderBy(a => a.Goal).FirstOrDefault();
            return next?.Goal ?? 100;
        }

        /// Marks every achievement the ratio has reached; returns those newly earned, lowest goal first.
        public static List<AchievementData> Earn(float ratio)
        {
            var u = Unlocked;
            var earned = GameData.Achievements.Where(a => !u[a.Id] && ratio >= a.Goal).OrderBy(a => a.Goal).ToList();
            foreach (var a in earned)
            {
                u[a.Id] = true;
                var user = SaveStore.User;
                switch ((AchievementId)a.Id)
                {
                    case AchievementId.AdditionalDress: user.newAdditionalDressEx = user.newAdditionalDressFav = true; break;
                    case AchievementId.Setting_Favorite: user.newFavoriteDressSetting = true; break;
                    case AchievementId.Exihibition_Special2: user.attentionSpecialQuestOpened = true; break;
                }
            }
            if (earned.Count > 0)
            {
                Progress.InitializeExhibitionQuests();
                SaveStore.SaveAll();
            }
            return earned;
        }
    }
}
