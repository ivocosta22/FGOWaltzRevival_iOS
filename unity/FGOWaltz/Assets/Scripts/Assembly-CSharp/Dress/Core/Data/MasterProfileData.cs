using System;

namespace Dress.Core.Data
{
	[Serializable]
	public class MasterProfileData
	{
		public int Gender;

		public string Name;

		public int BirthMonth;

		public int BirthDay;

		public int EntryYear;

		public int EntryMonth;

		public int EntryDay;

		public static string GetDisplayString(string str)
		{
			return null;
		}

		public string GetDisplayName()
		{
			return null;
		}

		public bool IsBirthday(DateTime datetime)
		{
			return false;
		}

		public bool IsFirstBirthday(DateTime datetime)
		{
			return false;
		}

		public static MasterProfileData CreateFromJSON(string json)
		{
			return null;
		}

		public string ToJSON()
		{
			return null;
		}
	}
}
