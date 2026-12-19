using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class DressSkillItemComponent : ItemComponentBase
	{
		private Text skillLevelText;

		private Text description;

		private Text skillNameText;

		private GameObject skillImage;

		private Text coTensionLevelText;

		private Text rechargeText;

		private void Initialize()
		{
		}

		public void Setup(int skillLevel, string desc, string skillName, bool skillIcon, int coTensionLevel, string recharge)
		{
		}
	}
}
