using System;
using Dress.Scenes.Dance;

namespace Dress.Scenes.DebugMenu.DanceViewer
{
	[Serializable]
	public class DebugMenuDanceViewerSceneParameter : DanceSceneParameter
	{
		public enum CameraType
		{
			TENSION_000 = 0,
			TENSION_020 = 1,
			TENSION_040 = 2,
			TENSION_060 = 3,
			TENSION_080 = 4,
			TENSION_100 = 5,
			NORMAL = 6,
			CHAIN = 7,
			CHAIN_LV1 = 8,
			CHAIN_LV2 = 9,
			CHAIN_LV3 = 10,
			CHAIN_LV4 = 11,
			APPRECIATION = 12
		}

		public CameraType cameraType;

		public bool loopEnabled;

		public bool showGrid;

		public bool showHeadAdjustPos;
	}
}
