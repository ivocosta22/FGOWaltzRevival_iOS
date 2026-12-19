using System;
using UnityEngine;

namespace Dress.Core.Data
{
	[Serializable]
	public class AchievementData
	{
		public int Id;

		public int Goal;

		[TextArea]
		public string Description;

		public static readonly MasterDataCache<int, AchievementData> Cache;

		public static AchievementData GetNextGoal(int now)
		{
			return null;
		}
	}
}
