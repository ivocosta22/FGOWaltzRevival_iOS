using System;
using UnityEngine;

namespace Dress.DressSkill
{
	[Serializable]
	public class DressSkillOverrideSet
	{
		[SerializeField]
		public string charaNo;

		[SerializeField]
		public DressSkillOverrideSetting[] dressSkillOverrideParam;
	}
}
