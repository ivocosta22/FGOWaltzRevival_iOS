// The master's birthday (MasterProfileData.IsBirthday / IsFirstBirthday, as recovered):
//   IsBirthday: month and day match BirthMonth/BirthDay; a 29 February birthday falls on
//   28 February outside leap years.
//   IsFirstBirthday: IsBirthday and the profile was entered before today (not on registration day).
// SetListTable shows the birthday quest only after the Prologue quest is cleared.
// The original also stamps the year and resets UserSaveData.attentionBirthday once a year, for the
// Home greeting (MeetConditionSetting, not rebuilt). Env BIRTHDAY=1 pretends today is the birthday.
using System;
using Dress.Core.Data;

namespace Rebuild.Data
{
    public static class Birthday
    {
        public static bool IsBirthday(MasterProfileData p, DateTime now)
        {
            if (p == null || p.BirthMonth <= 0 || p.BirthDay <= 0) return false;
            int m = p.BirthMonth, d = p.BirthDay;
            if (m == 2 && d == 29 && !DateTime.IsLeapYear(now.Year)) d = 28;
            return now.Month == m && now.Day == d;
        }

        public static bool IsFirstBirthday(MasterProfileData p, DateTime now)
        {
            if (!IsBirthday(p, now)) return false;
            try { return now.Date > new DateTime(p.EntryYear, p.EntryMonth, p.EntryDay); }
            catch (ArgumentException) { return true; }
        }

        /// The birthday quest's banner shows today.
        public static bool Today
        {
            get
            {
                if (GameData.BirthdayQuestId <= 0) return false;
                if (SaveStore.QuestState(GameData.PrologueQuestId).Status != QuestStatus.Cleared) return false;
                return Environment.GetEnvironmentVariable("BIRTHDAY") == "1" || IsFirstBirthday(SaveStore.Profile, DateTime.Now);
            }
        }
    }
}
