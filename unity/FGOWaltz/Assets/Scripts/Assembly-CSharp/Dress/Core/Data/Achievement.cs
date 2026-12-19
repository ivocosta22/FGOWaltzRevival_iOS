using System;

namespace Dress.Core.Data
{
	[Serializable]
	public class Achievement
	{
		public bool[] Unlocked;

		public bool AdditionalDress
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool SpecialEx1QuestOpened
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool SpecialEx2QuestOpened
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool FavoriteDressSettingOpened
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}
}
