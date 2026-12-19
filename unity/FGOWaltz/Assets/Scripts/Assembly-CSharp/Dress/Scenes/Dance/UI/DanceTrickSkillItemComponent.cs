using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class DanceTrickSkillItemComponent : ItemComponentBase
	{
		private GameObject skillImage;

		private Text skillNameText;

		private Text description;

		private Text rechargeText;

		private GameObject dressImage;

		private Text commandText;

		private Text dressNameText;

		private void Initialize()
		{
		}

		public void Setup(bool skillIcon, string skillName, string desc, string recharge, string command, bool dressIcon, string dressName)
		{
		}

		public void UIVisible(bool visible)
		{
		}
	}
}
