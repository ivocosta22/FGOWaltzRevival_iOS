using System;
using OneLine;
using UnityEngine;

namespace Dress.Scenes.Dance
{
	[Serializable]
	public class NoteOverrrideSettingSet
	{
		[SerializeField]
		public SettingDifficulty difficulty;

		[Separator]
		[SerializeField]
		public bool isOverrideNoteSetting;

		[SerializeField]
		public NoteSetting tapNote;

		[Separator]
		[SerializeField]
		public bool isOverrideHighttouchNoteSetting;

		[SerializeField]
		public NoteSetting hightouchNote;
	}
}
