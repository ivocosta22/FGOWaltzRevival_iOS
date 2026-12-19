// Exhibition quest settings (QuestData.Setting, QuestData.CustomizeFactorUnlock).
// Each Exhibition quest has 29 customize factors (UnlockDp, PlayReward), one per option, named by
// ReleaseMasterData.customizeFactorTitles:
//   0-3 play mode Default/Extra/Watch/AR       4-6 servant Mash/Altria/Random
//   7-15 stage Bnd01_1..Bnd90_1, 16 random      17-20 song Default/Instrumental/Vocal/Random
//   21+2s dress change of slot s, 22+2s random dress of slot s (s = main, 1st, 2nd, 3rd)
// QuestData.IsActiveDressChange(slot) reads CustomizeFactorUnlock[21 + slot * 2] (recovered).
// QuestSaveData.InitializeExhibitionQuest opens four factors per quest whatever their UnlockDp:
// mode Default, servant Mash (Altria for SpecialEx2, quest 45), the quest's own stage, song
// Default; and selects them. ExhibitionSetting.StageId follows the factor order (Bnd01_1 = 0 ..
// Bnd90_1 = 8, Random = 9).
// First-play rewards (DancePhasePlay.GetCustomizeFactorIds / GetCustomizeFactorRewardIds): the
// factors a play uses are the mode, the servant (only once servant select is active), the stage,
// the song, and for every filled slot whose dress change is open, its Random factor if on, else its
// Dress Change factor. Each pays its PlayReward once (QuestData.CustomizeFactorFirstPlayed); the
// DP list keeps these apart from the rank and mission DP, so Watch plays earn them too.
using System;
using System.Linq;
using Dress.Core.Data;
using UnityEngine;

namespace Rebuild.Data
{
    public static class Exhibition
    {
        public const int FactorCount = 29, Mode = 0, Servant = 4, Stage = 7, Music = 17, DressSlot = 21;
        public static readonly string[] StageMaps = { "Bnd01_1", "Bnd01_2", "Bnd01_3", "Bnd02_1", "Bnd02_2", "Bnd02_3", "Bnd03_1", "Bnd04_1", "Bnd90_1" };
        public static readonly string[] AltriaDefaults = { "Ch002_0001", "", "", "" };

        public static int DressChange(int slot) => DressSlot + slot * 2;
        public static int DressRandom(int slot) => DressSlot + slot * 2 + 1;

        static bool[] Sized(bool[] a, int n)
        {
            if (a != null && a.Length >= n) return a;
            var b = new bool[n];
            if (a != null) Array.Copy(a, b, a.Length);
            return b;
        }

        /// The per-quest half of QuestSaveData.InitializeExhibitionQuest: arrays sized, the four
        /// starting factors opened and selected.
        public static void Ensure(int questId)
        {
            var q = GameData.Quest(questId);
            var st = SaveStore.QuestState(questId);
            int n = q.customizeFactors?.Length ?? FactorCount;
            st.CustomizeFactorUnlock = Sized(st.CustomizeFactorUnlock, n);
            st.CustomizeFactorFirstPlayed = Sized(st.CustomizeFactorFirstPlayed, n);
            var u = st.CustomizeFactorUnlock;
            var s = st.Setting;
            if (s.randomDress == null || s.randomDress.Length < 4) s.randomDress = Sized(s.randomDress, 4);
            if (!u[Mode]) { u[Mode] = true; s.playMode = ExhibitionSetting.PlayMode.Default; }
            int servant = questId == GameData.SpecialEx2QuestId ? 1 : 0;
            if (!u[Servant + servant]) { u[Servant + servant] = true; s.servantId = servant; st.ActorSet = servant; }
            int stage = Array.IndexOf(StageMaps, q.mapId);
            if (stage >= 0 && !u[Stage + stage]) { u[Stage + stage] = true; s.stageId = (ExhibitionSetting.StageId)stage; }
            if (!u[Music]) { u[Music] = true; s.musicMode = ExhibitionSetting.MusicMode.Default; }
            st.Setting = s;
        }

        /// The factors this play uses (DancePhasePlay.GetCustomizeFactorIds).
        public static int[] UsedFactors(int questId)
        {
            var st = SaveStore.QuestState(questId);
            var s = st.Setting;
            var used = new System.Collections.Generic.List<int> { Mode + (int)s.playMode };
            if (Completion.ServantSelectActive) used.Add(Servant + s.servantId);
            used.Add(Stage + (int)s.stageId);
            used.Add(Music + (int)s.musicMode);
            var ids = ActorIds(questId);
            for (int slot = 0; slot < 4; slot++)
            {
                if (string.IsNullOrEmpty(ids[slot]) || !Unlocked(questId, DressChange(slot))) continue;
                bool random = s.randomDress != null && slot < s.randomDress.Length && s.randomDress[slot];
                used.Add(random ? DressRandom(slot) : DressChange(slot));
            }
            return used.ToArray();
        }

        /// Records the PlayReward of every used factor not played before; pays it if asked (else the
        /// caller adds the list to the play's DP).
        public static System.Collections.Generic.List<(string what, int dp)> FirstPlay(int questId, bool pay)
        {
            Ensure(questId);
            var q = GameData.Quest(questId);
            var played = SaveStore.QuestState(questId).CustomizeFactorFirstPlayed;
            var paid = new System.Collections.Generic.List<(string, int)>();
            foreach (int f in UsedFactors(questId))
            {
                if (f >= played.Length || played[f]) continue;
                played[f] = true;
                int dp = q.customizeFactors != null && f < q.customizeFactors.Length ? q.customizeFactors[f].PlayReward : 0;
                if (dp > 0) paid.Add(($"First play: {Title(f)}", dp));
            }
            if (pay) foreach (var (_, dp) in paid) SaveStore.User.DP += dp;
            SaveStore.SaveAll();
            return paid;
        }

        public static bool Unlocked(int questId, int factor)
        {
            var u = SaveStore.QuestState(questId).CustomizeFactorUnlock;
            return u != null && factor < u.Length && u[factor];
        }

        public static bool FirstPlayed(int questId, int factor)
        {
            var p = SaveStore.QuestState(questId).CustomizeFactorFirstPlayed;
            return p != null && factor < p.Length && p[factor];
        }

        public static int Cost(int questId, int factor)
        {
            var f = GameData.Quest(questId).customizeFactors;
            return f != null && factor < f.Length ? f[factor].UnlockDp : 0;
        }

        /// Spends the DP and opens the factor; false when the DP is short.
        public static bool Unlock(int questId, int factor)
        {
            int cost = Cost(questId, factor);
            var user = SaveStore.User;
            if (user.DP < cost) return false;
            user.DP -= cost;
            SaveStore.QuestState(questId).CustomizeFactorUnlock[factor] = true;
            SaveStore.SaveAll();
            Debug.Log($"[Exhibition] quest {questId}: unlocked {Title(factor)} for {cost} DP, {user.DP} left");
            return true;
        }

        public static string Title(int factor)
        {
            var t = GameData.CustomizeFactorTitles;
            return factor < t.Length ? t[factor] : $"#{factor}";
        }

        /// The selected option of a group, as a factor index.
        public static int Selected(int questId, int group)
        {
            var s = SaveStore.QuestState(questId).Setting;
            return group switch
            {
                Mode => Mode + (int)s.playMode,
                Servant => Servant + s.servantId,
                Stage => Stage + (int)s.stageId,
                Music => Music + (int)s.musicMode,
                _ => -1,
            };
        }

        public static void Select(int questId, int factor)
        {
            var st = SaveStore.QuestState(questId);
            var s = st.Setting;
            if (factor < Servant) s.playMode = (ExhibitionSetting.PlayMode)(factor - Mode);
            else if (factor < Stage)
            {
                if (s.servantId != factor - Servant) st.ActorIdsList = null; // the other servant's dresses
                s.servantId = factor - Servant;
            }
            else if (factor < Music) s.stageId = (ExhibitionSetting.StageId)(factor - Stage);
            else if (factor < DressSlot) s.musicMode = (ExhibitionSetting.MusicMode)(factor - Music);
            st.Setting = s;
            SaveStore.SaveAll();
        }

        public static int GroupOf(int factor) => factor < Servant ? Mode : factor < Stage ? Servant : factor < Music ? Stage : factor < DressSlot ? Music : DressSlot;

        /// The slots' dresses: the user's choice, else the servant's defaults.
        public static string[] ActorIds(int questId)
        {
            var q = GameData.Quest(questId);
            var st = SaveStore.QuestState(questId);
            var chosen = st.ActorIdsList;
            string[] src = chosen != null && chosen.Any(x => !string.IsNullOrEmpty(x)) ? chosen
                : st.Setting.servantId == 1 ? AltriaDefaults : q.actorIds;
            var ids = new string[4];
            for (int i = 0; i < 4; i++) ids[i] = src != null && i < src.Length ? src[i] ?? "" : "";
            return ids;
        }

        public static void SetActor(int questId, int slot, string id)
        {
            var ids = ActorIds(questId);
            int other = Array.IndexOf(ids, id);
            if (!string.IsNullOrEmpty(id) && other >= 0 && other != slot) ids[other] = ids[slot]; // swap
            ids[slot] = id ?? "";
            if (string.IsNullOrEmpty(ids[0])) return; // the main slot is never empty
            SaveStore.QuestState(questId).ActorIdsList = ids;
            SaveStore.SaveAll();
        }

        /// The dresses a servant can wear (CharacterSetting.GetAllDress(servantId)): those with a
        /// CharacterSetting and a prefab in the catalog. Fluffy-Comfyism (Ch001_0003) only joins
        /// once the AdditionalDress reward is earned (CostumeChangeScene.Initialize).
        public static string[] Dresses(int servant)
        {
            string prefix = servant == 1 ? "Ch002_" : "Ch001_";
            bool extra = Completion.Has(AchievementId.AdditionalDress);
            return ContentCatalog.I.dresses.Select(d => d.id)
                .Where(id => id.StartsWith(prefix) && GameData.Character(id) != null && (extra || id != Completion.AdditionalDressId))
                .OrderBy(id => id).ToArray();
        }

        /// What the dance plays for an Exhibition quest: random choices are made here.
        public struct Resolved { public string dressId, mapId; public string[] actorIds; public global::Dress.Scenes.Dance.Difficulty difficulty; public bool watch; public int musicVersion; }

        public static Resolved Resolve(int questId)
        {
            Ensure(questId);
            var q = GameData.Quest(questId);
            var st = SaveStore.QuestState(questId);
            var s = st.Setting;
            var rnd = new System.Random();
            int servant = s.servantId == 2 ? (Unlocked(questId, Servant + 1) ? rnd.Next(2) : 0) : s.servantId;
            string[] ids = servant == s.servantId ? ActorIds(questId) : (servant == 1 ? AltriaDefaults : q.actorIds);
            // per slot: the chosen dress, or a random one of the servant's when that slot's Random is on
            var slots = new string[4];
            for (int i = 0; i < 4; i++)
            {
                slots[i] = i < ids.Length ? ids[i] ?? "" : "";
                bool random = s.randomDress != null && i < s.randomDress.Length && s.randomDress[i];
                if (random && (i == 0 || !string.IsNullOrEmpty(slots[i])))
                {
                    var pool = Dresses(servant);
                    if (pool.Length > 0) slots[i] = pool[rnd.Next(pool.Length)];
                }
            }
            string dress = slots[0];
            int stage = (int)s.stageId;
            if (stage >= StageMaps.Length)
            {
                var open = Enumerable.Range(0, StageMaps.Length).Where(i => Unlocked(questId, Stage + i)).ToArray();
                stage = open.Length > 0 ? open[rnd.Next(open.Length)] : Math.Max(0, Array.IndexOf(StageMaps, q.mapId));
            }
            int music = (int)s.musicMode;
            if (music == 3)
            {
                var open = Enumerable.Range(0, 3).Where(i => Unlocked(questId, Music + i)).ToArray();
                music = open.Length > 0 ? open[rnd.Next(open.Length)] : 0;
            }
            return new Resolved
            {
                dressId = dress,
                actorIds = slots,
                mapId = StageMaps[stage],
                difficulty = s.playMode == ExhibitionSetting.PlayMode.Extra ? global::Dress.Scenes.Dance.Difficulty.HARD : q.difficulty,
                watch = s.playMode == ExhibitionSetting.PlayMode.Watch,
                musicVersion = music + 1, // Sg###_1 default, _2, _3 (assumed Instrumental, Vocal)
            };
        }
    }
}
