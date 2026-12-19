using System;
using System.Collections.Generic;
using Dress.Core.Data;
using Dress.Scenes.Dance.Model;
using UnityEngine;

namespace Dress.PasvSkill
{
	[CreateAssetMenu]
	public class PasvSkillSetting : ScriptableObject
	{
		public enum PasvSkillType
		{
			NONE = 0,
			TENSION = 1,
			PERFECT = 2,
			MAX = 3
		}

		[Serializable]
		public class PasvEffectSetting
		{
			public string AddressableName;

			public string AttachTargetName;
		}

		[SerializeField]
		private int id;

		[SerializeField]
		private string pasvName;

		[SerializeField]
		private string iconName;

		[SerializeField]
		private string description;

		[SerializeField]
		private PasvSkillType skillType;

		[SerializeField]
		private float value;

		[SerializeField]
		private Beat beat;

		[SerializeField]
		private int rechargeCombo;

		[SerializeField]
		private PasvEffectSetting[] effectSettings;

		public static readonly MasterDataCache<int, PasvSkillSetting> Cache;

		public int ID
		{
			get
			{
				return 0;
			}
		}

		public string PasvName
		{
			get
			{
				return null;
			}
		}

		public string IconName
		{
			get
			{
				return null;
			}
		}

		public string Description
		{
			get
			{
				return null;
			}
		}

		public PasvSkillType SkillType
		{
			get
			{
				return PasvSkillType.NONE;
			}
		}

		public float Value
		{
			get
			{
				return 0f;
			}
		}

		public Beat Beat
		{
			get
			{
				return null;
			}
		}

		public int RechargeCombo
		{
			get
			{
				return 0;
			}
		}

		public PasvEffectSetting[] EffectSettings
		{
			get
			{
				return null;
			}
		}

		public static Dictionary<int, PasvSkillSetting> SkillMasterLoad(int[] ids)
		{
			return null;
		}
	}
}
