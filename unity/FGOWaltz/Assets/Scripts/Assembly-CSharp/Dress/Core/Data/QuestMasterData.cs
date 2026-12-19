using System;
using Dress.Core.Sound;
using Dress.Scenes.Dance;
using UnityEngine;

namespace Dress.Core.Data
{
	[Serializable]
	public class QuestMasterData
	{
		public static readonly string[] missionString;

		public int id;

		public SetListId setlist;

		public SongConstants songId;

		public Difficulty difficulty;

		public BannerType bannerType;

		public string songTitle;

		public int sortOrder;

		public string[] actorIds;

		public string mapId;

		[SerializeField]
		private QuestMissionData[] missions;

		public CustomizeFactorData[] customizeFactors;

		public int[] assessmentReward;

		public int firstClearReward;

		public int scenarioId;

		public int clearScenarioId;

		public static readonly MasterDataCache<int, QuestMasterData> Cache;

		public static int TutorialQuestId;

		public static int PrologueQuestId;

		public static int EpilogueQuestId;

		public static int BirthdayQuestId;

		public static int SpecialQuestId;

		public static int SpecialEx1QuestId;

		public static int SpecialEx2QuestId;

		public bool IsExhibition
		{
			get
			{
				return false;
			}
		}

		public bool IsDanceProgram
		{
			get
			{
				return false;
			}
		}

		public QuestMissionData[] Missions
		{
			get
			{
				return null;
			}
		}

		public static int[] GetQuests(SetListId setlist)
		{
			return null;
		}
	}
}
