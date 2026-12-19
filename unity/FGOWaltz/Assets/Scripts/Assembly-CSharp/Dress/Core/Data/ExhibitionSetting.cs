using System;
using System.Runtime.InteropServices;

namespace Dress.Core.Data
{
	[Serializable]
	[StructLayout((LayoutKind)0, Size = 24)]
	public struct ExhibitionSetting
	{
		public enum PlayMode
		{
			Default = 0,
			Extra = 1,
			Watch = 2,
			AR = 3
		}

		public enum StageId
		{
			Bnd01_1 = 0,
			Bnd01_2 = 1,
			Bnd01_3 = 2,
			Bnd02_1 = 3,
			Bnd02_2 = 4,
			Bnd02_3 = 5,
			Bnd03_1 = 6,
			Bnd04_1 = 7,
			Bnd90_1 = 8,
			Random = 9
		}

		public enum MusicMode
		{
			Default = 0,
			InstVer = 1,
			VocalVer = 2,
			Random = 3
		}

		public PlayMode playMode;

		public int servantId;

		public bool[] randomDress;

		public StageId stageId;

		public MusicMode musicMode;

		public ExhibitionSetting(int n)
		{
			playMode = PlayMode.Default;
			servantId = 0;
			randomDress = null;
			stageId = StageId.Bnd01_1;
			musicMode = MusicMode.Default;
		}
	}
}
