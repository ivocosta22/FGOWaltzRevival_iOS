using System;
using Dress.Scenes.Dance;
using UnityEngine;

namespace Dress.DressSkill
{
	[Serializable]
	public class DressSkillOverrideSetting
	{
		[SerializeField]
		public SettingDifficulty difficulty;

		[SerializeField]
		public int level;

		[SerializeField]
		public int triggerPerfectCount;
	}
}
