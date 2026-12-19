using System;
using Dress.Core.Data;
using Dress.Core.SceneManagement;
using Dress.Core.Sound;

namespace Dress.Scenes.Dance
{
	[Serializable]
	public class DanceSceneParameter : ISceneParameter
	{
		public enum PlayMode
		{
			NORMAL = 0,
			Appreciation = 1,
			AR = 2
		}

		public int songId;

		public SongType songType;

		public Difficulty difficulty;

		public string[] actorIds;

		public string mapId;

		public QuestMissionData[] missions;

		public QuestData playData;

		public int questId;

		public int[] assessmentReward;

		public int firstClearReward;

		public SceneHandle backSceneHandle;

		public SceneHandle forwardSceneHandle;

		public int clearScenarioId;

		public bool skipAdmission;

		public PlayMode playMode;

		public Action OnCloseLoadingLayer;

		public bool IsPlayModeNormal()
		{
			return false;
		}

		public bool IsPlayModeAR()
		{
			return false;
		}
	}
}
