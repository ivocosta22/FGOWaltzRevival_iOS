using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class UIInfoSkillItemComponent : ItemComponentBase
	{
		[SerializeField]
		private Image skillIcon;

		[SerializeField]
		private Image costumeIcon;

		[SerializeField]
		private TextMeshProUGUI skillName;

		[SerializeField]
		private GameObject frame;

		[SerializeField]
		private GameObject tensionUpGroup;

		[SerializeField]
		private GameObject danceTrickGroup;

		[SerializeField]
		private TextMeshProUGUI tensionUpSkillEffect;

		[SerializeField]
		private TextMeshProUGUI danceTrickSkillEffect;

		[SerializeField]
		private TextMeshProUGUI danceTrickRecharge;

		[SerializeField]
		private Transform danceTrickCommandList;

		[SerializeField]
		private GameObject danceTrickCommandIcon;

		[SerializeField]
		private SpriteAtlas skillIcons;

		private List<GameObject> danceTrickCommands;

		public void Setup(int dressNo, int skillId, string actorId, int songId, Difficulty difficulty)
		{
		}

		public void UIVisible(bool visible)
		{
		}

		private void ClearCommands()
		{
		}
	}
}
