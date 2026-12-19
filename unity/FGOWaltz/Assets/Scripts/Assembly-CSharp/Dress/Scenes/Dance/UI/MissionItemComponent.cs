using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class MissionItemComponent : ItemComponentBase
	{
		private Text missionNoText;

		private Text description;

		private Text progressFrac;

		private GameObject missionCleared;

		private Text rewardDP;

		private void Initialize()
		{
		}

		public void Setup(int missionNo, string desc, string progress, bool cleared, int dpNumber)
		{
		}
	}
}
