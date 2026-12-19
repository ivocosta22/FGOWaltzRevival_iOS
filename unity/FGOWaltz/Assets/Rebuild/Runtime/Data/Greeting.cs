// Which greeting Home plays (HomeSceneController.getSetting over Dress/Meet/MeetConditionSetting,
// recovered from its disassembly):
//   - tutorial step <= 24: only conditions flagged tutorial;
//   - a birthday condition needs IsFirstBirthday; the first time this session it wins outright
//     (UserDataManager.BirthdayDoneFlag), later it competes like the others;
//   - a dress condition needs the current dress; right after a favourite-dress change
//     (UserDataManager.ChangeDressFlag) it wins outright;
//   - otherwise: the time slot (timezone2: 4–12, 12–15, 15–18, 18–21, else night) is set in the
//     condition's zone[], the weekday matches (7 = any), an exhibition condition needs the
//     Exhibition active, Sitting needs CharacterSetting.canSit and Chair canChair;
//   - none left: index 4 (greeting 5). Then one at random.
// The Handrail style also compares the dress with a string that isn't resolved; not checked here.
using System;
using System.Collections.Generic;
using Dress.Scenes.Home;
using UnityEngine;

namespace Rebuild.Data
{
    public static class Greeting
    {
        public static bool BirthdayDone, ChangeDress;

        public static int TimeZone(DateTime t)
        {
            int h = t.Hour;
            return h < 4 ? 4 : h < 12 ? 0 : h < 15 ? 1 : h < 18 ? 2 : h <= 20 ? 3 : 4;
        }

        public static MeetCondition Pick(DateTime now, string dressId)
        {
            var conds = ContentCatalog.I.meetConditions ? ContentCatalog.I.meetConditions.conditions : null;
            if (conds == null || conds.Length == 0) return null;
            if (int.TryParse(Environment.GetEnvironmentVariable("HOME_MEET"), out var forced))
            {
                var f = Array.Find(conds, c => c.no == forced);
                if (f != null) return f;
            }
            var chara = GameData.Character(dressId);
            bool canSit = chara && chara.canSit, canChair = chara && chara.canChair;
            int tz = TimeZone(now);
            bool bd = Environment.GetEnvironmentVariable("BIRTHDAY") == "1" || Birthday.IsFirstBirthday(SaveStore.Profile, now);
            bool ex = Progress.ExhibitionActive;
            int step = (int)SaveStore.User.tutorialStep;
            var list = new List<int>();
            for (int i = 0; i < conds.Length; i++)
            {
                var c = conds[i];
                if (step <= 24) { if (c.tutorial) list.Add(i); continue; }
                if (c.birthday)
                {
                    if (!bd) continue;
                    if (!BirthdayDone) { BirthdayDone = true; ChangeDress = false; return c; }
                }
                if (!string.IsNullOrEmpty(c.dress))
                {
                    if (c.dress != dressId) continue;
                    if (ChangeDress) { ChangeDress = false; return c; }
                }
                var zone = c.timezone.zone;
                if (zone == null || tz >= zone.Length || !zone[tz]) continue;
                if (c.dayofweek != MeetConditionDayOfWeek.None && (int)c.dayofweek != (int)now.DayOfWeek) continue;
                if (c.exhibition && !ex) continue;
                if (c.style == MeetConditionStyle.Sitting && !canSit) continue;
                if (c.style == MeetConditionStyle.Chair && !canChair) continue;
                list.Add(i);
            }
            if (list.Count == 0) { Debug.LogWarning("[Greeting] no condition matched"); list.Add(4); }
            ChangeDress = false;
            return conds[list[UnityEngine.Random.Range(0, list.Count)]];
        }
    }
}
