using System.Text;
using Dress.Core.Data;
using Dress.Map;
using Dress.Scenes.Dance;

namespace Dress.Core.Network
{
	public class Analytics
	{
		private static readonly StringBuilder sb;

		private static readonly int[] dpTotalThreshold;

		private static readonly int[] dpConsumptionThreshold;

		public static void TrackDanceClear(DanceSceneParameter danceSceneParameter, MapSetting mapSetting, AssessmentId rank, bool firstClear, bool rankFirstClear, int dpTotal)
		{
		}

		public static void TrackAchievementRate(float rate, int dpConsumption)
		{
		}

		private static void TrackEvent(string category, string name, StringBuilder sb)
		{
		}
	}
}
