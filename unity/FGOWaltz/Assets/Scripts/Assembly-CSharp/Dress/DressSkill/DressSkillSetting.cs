using System;
using System.Collections.Generic;
using Dress.Core.Data;
using Dress.Core.Graphics;
using Dress.PasvSkill;
using Dress.Scenes.Dance;
using OneLine;
using UnityEngine;
using UnityEngine.Timeline;

namespace Dress.DressSkill
{
	[CreateAssetMenu]
	public class DressSkillSetting : ScriptableObject
	{
		[Serializable]
		public class AnimeFrame
		{
			public int StartFrame;

			public int EndFrame;
		}

		[Serializable]
		public class NoteData
		{
			[SerializeField]
			private string charaNo;

			[SerializeField]
			private TextAsset targetNote;

			public string CharaNo
			{
				get
				{
					return null;
				}
			}

			public TextAsset TargetNote
			{
				get
				{
					return null;
				}
			}
		}

		[Serializable]
		public class AnimationSetting
		{
			public string charaNo;

			public TimelineAsset timeline;

			public DanceHeadPositionList headPositionList;

			[SerializeField]
			private int dressSkillInCrossFadeFrame;

			[SerializeField]
			private int dressSkillOutCrossFadeFrame;

			[Separator]
			[SerializeField]
			private PasvSkillSetting.PasvEffectSetting[] effectSettings;

			[SerializeField]
			private int effectDelayFrame;

			[SerializeField]
			private int effectPlayFrame;

			[Separator]
			[SerializeField]
			private float endVoicePreTime;

			public int DressSkillInCrossFadeFrame
			{
				get
				{
					return 0;
				}
			}

			public int DressSkillOutCrossFadeFrame
			{
				get
				{
					return 0;
				}
			}

			public PasvSkillSetting.PasvEffectSetting[] EffectSettings
			{
				get
				{
					return null;
				}
			}

			public int EffectDelayFrame
			{
				get
				{
					return 0;
				}
			}

			public int EffectPlayFrame
			{
				get
				{
					return 0;
				}
			}

			public float EndVoicePreTime
			{
				get
				{
					return 0f;
				}
			}
		}

		[Separator]
		[SerializeField]
		private int level;

		[SerializeField]
		private string dressSkillName;

		[SerializeField]
		private string iconName;

		[SerializeField]
		[Multiline]
		private string description;

		[Separator]
		[SerializeField]
		private int minTensionLevel;

		[SerializeField]
		private int maxTensionLevel;

		[SerializeField]
		private int triggerPerfectCount;

		[SerializeField]
		private NoteData[] noteList;

		[SerializeField]
		private NoteData[] hardNoteList;

		[Separator]
		[SerializeField]
		private AnimationSetting[] animationSettings;

		[Separator]
		public CustomPostProcessSetting mainPPSetting;

		public CustomPostProcessSetting mapPPSetting;

		public static readonly MasterDataCache<int, DressSkillSetting> Cache;

		public int Level
		{
			get
			{
				return 0;
			}
		}

		public string DressSkillName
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

		public int MinTensionLevel
		{
			get
			{
				return 0;
			}
		}

		public int MaxTensionLevel
		{
			get
			{
				return 0;
			}
		}

		public int TriggerPerfectCount
		{
			get
			{
				return 0;
			}
		}

		public NoteData[] NoteList
		{
			get
			{
				return null;
			}
		}

		public NoteData[] HardNoteList
		{
			get
			{
				return null;
			}
		}

		public TimelineAsset GeTimeline(string charaNo)
		{
			return null;
		}

		public DanceHeadPositionList GetHeadPositionList(string charaNo)
		{
			return null;
		}

		public int GetInCrossFadeFrame(string charaNo)
		{
			return 0;
		}

		public int GetOutCrossFadeFrame(string charaNo)
		{
			return 0;
		}

		public PasvSkillSetting.PasvEffectSetting[] GetEffectSetting(string charaNo)
		{
			return null;
		}

		public int GetEffectDelayFrame(string charaNo)
		{
			return 0;
		}

		public int GetEffectPlayFrame(string charaNo)
		{
			return 0;
		}

		public float GetEndVoicePreFrame(string charaNo)
		{
			return 0f;
		}

		public NoteData GetNote(string charaNo, Difficulty difficult)
		{
			return null;
		}

		public static Dictionary<int, DressSkillSetting> SkillMasterLoad()
		{
			return null;
		}

		public static Dictionary<int, DressSkillSetting> SkillMasterLoad(int[] ids)
		{
			return null;
		}
	}
}
