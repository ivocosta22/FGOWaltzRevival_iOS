// Quest result rules, ported from Dress.Scenes.Dance.Model.MissionPoint (ISIL):
//  SetPatameter: newParameter = [tension, perfects, maxCombo]; the tension becomes a Unison level
//    as tension / 10000 + 1. rankCount starts at 1 and gains one for every mission tier whose
//    Border >= 1 is met. IsCleared() is rankCount > 1. The rank is the AssessmentId (C = 1 ... ).
//  GetDPList: a CLEAR_DP entry from assessmentReward, then MISSION entries (the tier's Reward)
//    only for tiers newly met compared with the previous best, then first-clear rewards.
//    Approximation: the assessmentReward index is taken to be the rank (the ISIL there is not
//    fully decoded).
using System.Collections.Generic;
using Dress.Core.Data;
using UnityEngine;

namespace Rebuild.Data
{
    public struct PlayStats
    {
        public int tension;   // PointModel tension (Unison level = tension / 10000 + 1)
        public int perfects;
        public int maxCombo;
        public int UnisonLevel => tension / 10000 + 1;
    }

    public class QuestOutcome
    {
        public int rank;                 // AssessmentId value
        public bool[,] missionMet;       // [type, tier]
        public bool[,] missionNew;       // met now, not before
        public List<(string what, int dp)> dp = new List<(string, int)>();
        public int TotalDP { get { int t = 0; foreach (var d in dp) t += d.dp; return t; } }
        public bool Cleared => rank > 1;
    }

    public static class QuestRules
    {
        public static int[] Parameters(PlayStats s) => new[] { s.UnisonLevel, s.perfects, s.maxCombo };

        /// QuestData.MissionAchievement holds the raw values: [tension, perfects, maxCombo]
        /// (QuestBanner runs PointModel.GetLevelByTension on the first one).
        public static int[] Stored(PlayStats s) => new[] { s.tension, s.perfects, s.maxCombo };

        /// A stored value in mission units (the tension as a Unison level).
        public static int StoredValue(int[] stored, int i) =>
            stored == null || i >= stored.Length ? 0 : i == 0 ? (stored[0] > 0 ? stored[0] / 10000 + 1 : 0) : stored[i];

        public static QuestOutcome Evaluate(QuestMasterData quest, PlayStats now, int[] previousBest)
        {
            var missions = GameData.Missions(quest);
            var p = Parameters(now);
            var o = new QuestOutcome { rank = 1, missionMet = new bool[3, 2], missionNew = new bool[3, 2] };
            for (int i = 0; i < 3 && i < missions.Length; i++)
                for (int j = 0; j < missions[i].Missions.Length && j < 2; j++)
                {
                    int border = missions[i].Missions[j].Border;
                    if (border < 1) continue;
                    bool met = p[i] >= border;
                    bool before = previousBest != null && i < previousBest.Length && StoredValue(previousBest, i) >= border;
                    o.missionMet[i, j] = met;
                    o.missionNew[i, j] = met && !before;
                    if (met) o.rank++;
                }
            var ar = quest.assessmentReward;
            if (ar != null && o.rank < ar.Length && ar[o.rank] > 0) o.dp.Add(("Clear", ar[o.rank]));
            for (int i = 0; i < 3 && i < missions.Length; i++)
                for (int j = 0; j < missions[i].Missions.Length && j < 2; j++)
                    if (o.missionNew[i, j] && missions[i].Missions[j].Reward > 0)
                        o.dp.Add(($"Mission {i + 1}", missions[i].Missions[j].Reward));
            return o;
        }

        /// Store a play in the save: best rank and parameters, status, DP.
        /// The best parameters are only kept on a clear: after a C play the original's save still
        /// has MissionAchievement [0,0,0] and the quest list shows "-" for all three.
        public static void Record(int questId, QuestOutcome o, PlayStats now)
        {
            var q = SaveStore.QuestState(questId);
            var p = Stored(now);
            // a save can hold a shorter array (an empty one comes back from null): keep what's there
            if (q.MissionAchievement == null || q.MissionAchievement.Length < 3)
            {
                var full = new int[3];
                q.MissionAchievement?.CopyTo(full, 0);
                q.MissionAchievement = full;
            }
            if (o.Cleared)
                for (int i = 0; i < 3; i++) q.MissionAchievement[i] = Mathf.Max(q.MissionAchievement[i], p[i]);
            if ((int)q.Assessment < o.rank) q.Assessment = (AssessmentId)o.rank;
            if (o.Cleared) q.Status = QuestStatus.Cleared;
            else if (q.Status != QuestStatus.Cleared) q.Status = QuestStatus.Marked;
            SaveStore.User.DP += o.TotalDP;
            SaveStore.SaveAll();
        }
    }
}
