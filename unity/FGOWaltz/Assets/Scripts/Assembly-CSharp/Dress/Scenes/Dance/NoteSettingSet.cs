using System;
using OneLine;
using UnityEngine;

namespace Dress.Scenes.Dance
{
	[Serializable]
	public class NoteSettingSet
	{
		[SerializeField]
		public SettingDifficulty difficulty;

		[Separator]
		[SerializeField]
		public NoteSetting tapNote;

		[Separator]
		[SerializeField]
		public NoteSetting hightouchNote;
	}
}
