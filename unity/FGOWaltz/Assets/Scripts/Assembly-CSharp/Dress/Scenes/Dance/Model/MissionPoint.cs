using System.Collections.Generic;
using Dress.Core.Data;
using UnityEngine;

namespace Dress.Scenes.Dance.Model
{
	public class MissionPoint : MonoBehaviour
	{
		public enum RatingType
		{
			NONE = 0,
			CLEAR_DP = 1,
			FIRST_CLEAR = 2,
			EX_FIRST_CLEAR = 3,
			MISSION = 4
		}

		public class PointData
		{
			public RatingType Rating;

			public int DP;

			public PointData(RatingType rating, int dp)
			{
			}
		}

		public QuestMissionData[] missions;

		public int[] startParameter;

		public int startDPNum;

		public int[] newParameter;

		public int rankCount;

		public int[] startAchievement;

		public int[] assessmentReward { private get; set; }

		public int firstClearReward { private get; set; }

		public int[] firstPlayReward { private get; set; }

		public bool clearedFirest { get; set; }

		public void Initialize(QuestMissionData[] missions, int[] startParameter, int startDPNum, int[] assessmentReward, int firstClearReward, int[] firstPlayReward, int[] achievement)
		{
		}

		public void SetPatameter(PointModel point)
		{
		}

		public bool IsCleared()
		{
			return false;
		}

		public List<PointData> GetDPList(bool isPlayModeNormal, bool isPlayModeAR)
		{
			return null;
		}
	}
}
