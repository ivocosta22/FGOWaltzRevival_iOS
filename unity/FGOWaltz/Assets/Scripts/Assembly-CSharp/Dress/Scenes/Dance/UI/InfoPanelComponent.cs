using System;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class InfoPanelComponent : MonoBehaviour
	{
		[SerializeField]
		private MissionListWindowComponent missionList;

		public int[] tensionUpSkillIDs;

		public string[] tensionUpActorID;

		public int[] danceTrickSkillIDs;

		public string[] danceTrickSkillActorIDs;

		public int[] dressSkillIDs;

		public int songId;

		public bool BackImageClear;

		public Action OpenAction;

		public Action CloseAction;

		public Difficulty difficulty;

		[SerializeField]
		private Button tensionUpSkillButton;

		[SerializeField]
		private Button danceTrickSkillButton;

		[SerializeField]
		private Button dressSkillButton;

		[SerializeField]
		private SkillListDialogComponent skillListDialog;

		public MissionListWindowComponent GetMissionList()
		{
			return null;
		}

		private void Awake()
		{
		}

		public void SetUIType(bool isTrickHide, bool isCleared)
		{
		}

		public void SetOpenAction(Func<bool> openAction)
		{
		}

		public void SetCloseAction(Action closeAction)
		{
		}
	}
}
