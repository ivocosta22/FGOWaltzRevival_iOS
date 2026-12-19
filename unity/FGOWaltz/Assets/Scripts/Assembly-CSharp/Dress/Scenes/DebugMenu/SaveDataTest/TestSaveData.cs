using System;

namespace Dress.Scenes.DebugMenu.SaveDataTest
{
	[Serializable]
	public class TestSaveData
	{
		[Serializable]
		public class SubData
		{
			public int subParam1;

			public string subParam2;
		}

		public int param1;

		public float param2;

		public bool param3;

		public string param4;

		public SubData param5;

		public SubData[] param6;

		public bool Compare(TestSaveData dest)
		{
			return false;
		}

		private static bool CompareParam<T>(string name, T param1, T param2) where T : IComparable
		{
			return false;
		}
	}
}
