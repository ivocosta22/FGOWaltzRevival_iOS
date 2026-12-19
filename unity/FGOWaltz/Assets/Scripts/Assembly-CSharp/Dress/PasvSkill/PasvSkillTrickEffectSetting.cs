using System;
using UnityEngine;

namespace Dress.PasvSkill
{
	[CreateAssetMenu]
	public class PasvSkillTrickEffectSetting : ScriptableObject
	{
		[Serializable]
		public class PasvEffectLevelSet
		{
			public int Level;

			public PasvSkillSetting.PasvEffectSetting[] EffectSettings;
		}

		[Serializable]
		public class PasvEffectLevelCharaSet
		{
			public string CharaNo;

			public PasvEffectLevelSet[] levelSet;
		}

		[SerializeField]
		private PasvEffectLevelCharaSet[] levelEffectSettings;

		public PasvEffectLevelSet[] GetLevelEffectSettings(string charaNo)
		{
			return null;
		}
	}
}
