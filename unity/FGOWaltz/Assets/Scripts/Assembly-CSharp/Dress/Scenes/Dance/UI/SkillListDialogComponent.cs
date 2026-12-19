using System;
using Dress.Scenes.MasterProfile;
using TMPro;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class SkillListDialogComponent : MonoBehaviour
	{
		[SerializeField]
		private GameObject missionListContent;

		[SerializeField]
		private UIInfoSkillItemComponent skillItem;

		[SerializeField]
		private SkillDialog dressSkillDialogItem;

		[SerializeField]
		private Button dialogButton;

		[SerializeField]
		private Button dialogOutside;

		[SerializeField]
		private TextMeshProUGUI windowTitleText;

		[SerializeField]
		private SpriteAtlas skillIcons;

		[SerializeField]
		private Image backImage;

		public Func<bool> OpenAction;

		public Action CloseAction;

		private void Awake()
		{
		}

		public void Setup(SkillListDialogType type, int[] param, string[] actorIds, int songId, Difficulty difficulty)
		{
		}

		public void Open(SkillListDialogType type, int[] param, string[] actorIds, int songId, float backAlpha, Difficulty difficulty)
		{
		}

		public void Close()
		{
		}

		private void DestroyListItem()
		{
		}
	}
}
