using System;
using Dress.Scenes.Tutorial;

namespace Dress.Core.Data
{
	[Serializable]
	public class UserSaveData
	{
		public const int DP_MAX = 99999999;

		public int DP;

		public string FavoriteDress;

		public bool FavoriteDressRandom;

		public Achievement Achievement;

		public bool attentionExihibitonOpened;

		public bool attentionSpecialQuestOpened;

		public bool attentionBirthday;

		public bool attentionComplete;

		public bool newFavoriteDressSetting;

		public bool newExButton;

		public bool newAdditionalDressEx;

		public bool newAdditionalDressFav;

		public bool effExButton;

		public bool effCompIcon;

		public bool endroll;

		public bool terms_ar;

		public TutorialConstants tutorialStep;

		public bool showSplash;

		public int assetDownLoadCount;

		public int dpConsumption;

		public static UserSaveData CreateFromJSON(string json)
		{
			return null;
		}

		public string ToJSON()
		{
			return null;
		}
	}
}
