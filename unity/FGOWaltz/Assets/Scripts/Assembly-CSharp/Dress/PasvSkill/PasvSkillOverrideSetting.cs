using System;
using Dress.Scenes.Dance;
using Dress.Scenes.Dance.Model;
using UnityEngine;

namespace Dress.PasvSkill
{
	[Serializable]
	public class PasvSkillOverrideSetting
	{
		[SerializeField]
		public SettingDifficulty difficulty;

		[SerializeField]
		public int id;

		[SerializeField]
		public float value;

		[SerializeField]
		public Beat beat;

		[SerializeField]
		public int rechargeCombo;
	}
}
