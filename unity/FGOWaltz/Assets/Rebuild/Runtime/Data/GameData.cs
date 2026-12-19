// Master data access for the rebuild. The original merges the ReleaseMasterData assets of every
// release up to the current one (ReleaseMasterData.LoadAll); the rebuild ships the final release,
// so all of them are merged here. The assets are referenced by a MasterDataSet in Resources.
using System.Collections.Generic;
using System.Linq;
using Dress.Core.Data;
using UnityEngine;

namespace Rebuild.Data
{
    public static class GameData
    {
        static MasterDataSet set;
        static Dictionary<int, QuestMasterData> quests;

        public static MasterDataSet Set => set ? set : (set = Resources.Load<MasterDataSet>("MasterDataSet"));

        /// The newest release's asset: the scalar fields (tutorial quest id, rewards, strings) come from it.
        public static ReleaseMasterData Latest => Set.releases[Set.releases.Length - 1];

        public static IReadOnlyDictionary<int, QuestMasterData> Quests
        {
            get
            {
                if (quests == null)
                {
                    quests = new Dictionary<int, QuestMasterData>();
                    foreach (var r in Set.releases)
                        foreach (var q in r.questMasterData)
                            quests[q.id] = q;
                }
                return quests;
            }
        }

        public static QuestMasterData Quest(int id) => Quests.TryGetValue(id, out var q) ? q : null;

        /// Quests of a setlist in display order (QuestMasterData.GetQuests: ordered by sortOrder).
        public static int[] QuestsOf(SetListId setlist) =>
            Quests.Values.Where(q => q.setlist == setlist).OrderBy(q => q.sortOrder).ThenBy(q => q.id).Select(q => q.id).ToArray();

        // The scalar ids are 0 in the later releases; the first non-zero value wins.
        static int FirstNonZero(System.Func<ReleaseMasterData, int> f) => Set.releases.Select(f).FirstOrDefault(v => v != 0);
        public static int TutorialQuestId => FirstNonZero(r => r.tutorialQuestId);
        public static int PrologueQuestId => FirstNonZero(r => r.prologueQuestId);
        public static int EpilogueQuestId => FirstNonZero(r => r.epilogueQuestId);
        public static int BirthdayQuestId => FirstNonZero(r => r.birthdayQuestId);
        public static int SpecialQuestId => FirstNonZero(r => r.specialQuestId);
        public static int SpecialEx1QuestId => FirstNonZero(r => r.specialEx1QuestId);
        public static int SpecialEx2QuestId => FirstNonZero(r => r.specialEx2QuestId);

        public static int DanceProgramAllClearReward => FirstNonZero(r => r.danceProgramAllClearReward);

        /// The newest non-empty string list (later releases extend the earlier ones).
        static string[] LastNonEmpty(System.Func<ReleaseMasterData, string[]> f) =>
            Set.releases.Select(f).LastOrDefault(a => a != null && a.Length > 0) ?? new string[0];
        /// Exhibition option names, by customize-factor index (29: modes, servants, stages, songs, dress slots).
        public static string[] CustomizeFactorTitles => LastNonEmpty(r => r.customizeFactorTitles);
        /// 0 "Unlocked by clearing all of Promenade", 1 birthday, 2 Promenade all clear, 3 Exhibition additions.
        public static string[] HomeSceneStrings => LastNonEmpty(r => r.homeSceneStrings);

        static AchievementData[] achievements;
        /// Completion-rate rewards (AchievementData by AchievementId); later releases override earlier ones.
        public static AchievementData[] Achievements
        {
            get
            {
                if (achievements == null)
                {
                    var d = new Dictionary<int, AchievementData>();
                    foreach (var r in Set.releases)
                        if (r.achievementData != null)
                            foreach (var a in r.achievementData) d[a.Id] = a;
                    achievements = d.Values.OrderBy(a => a.Id).ToArray();
                }
                return achievements;
            }
        }

        /// The DanceSetting of a song; later releases override earlier ones (ReleaseMasterData.LoadAll).
        public static Dress.Scenes.Dance.DanceSetting DanceSettingFor(int songId)
        {
            Dress.Scenes.Dance.DanceSetting found = null;
            foreach (var r in Set.releases)
                if (r.danceSettings != null)
                    foreach (var d in r.danceSettings)
                        if (d != null && (int)d.songId == songId) found = d;
            return found;
        }

        /// "Bnd01_1" -> "Bnd011" (scene names drop the underscore).
        public static string MapScene(string mapId) => mapId.Replace("_", "");

        /// The mission list of a quest (the field is private in the original data class).
        public static QuestMissionData[] Missions(QuestMasterData q)
        {
            var f = typeof(QuestMasterData).GetField("missions", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return (QuestMissionData[])f.GetValue(q);
        }

        static Dictionary<string, Dress.Character.CharacterSetting> characters;
        static Dictionary<int, Dress.PasvSkill.PasvSkillSetting> pasvSkills;

        /// Private serialized field of an original data class (their getters are stubs here).
        public static T Field<T>(object o, string name)
        {
            for (var t = o.GetType(); t != null; t = t.BaseType)
            {
                var f = t.GetField(name, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (f != null) return (T)f.GetValue(o);
            }
            return default;
        }

        /// CharacterSetting by actor id "Ch{charaNo}_{clothNo}"; later releases override earlier ones.
        public static Dress.Character.CharacterSetting Character(string actorId)
        {
            if (characters == null)
            {
                characters = new Dictionary<string, Dress.Character.CharacterSetting>();
                foreach (var r in Set.releases)
                    if (r.characters != null)
                        foreach (var c in r.characters)
                            if (c) characters[$"Ch{Field<string>(c, "charaNo")}_{Field<string>(c, "clothNo")}"] = c;
            }
            return !string.IsNullOrEmpty(actorId) && characters.TryGetValue(actorId, out var cs) ? cs : null;
        }

        /// PasvSkillSetting by id (the base release holds them all).
        public static Dress.PasvSkill.PasvSkillSetting PasvSkill(int id)
        {
            if (pasvSkills == null)
            {
                pasvSkills = new Dictionary<int, Dress.PasvSkill.PasvSkillSetting>();
                foreach (var r in Set.releases)
                    if (r.pasvSkills != null)
                        foreach (var s in r.pasvSkills)
                            if (s) pasvSkills[Field<int>(s, "id")] = s;
            }
            return pasvSkills.TryGetValue(id, out var ps) ? ps : null;
        }
    }
}
