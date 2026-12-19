using System;
using Dress.Core.SceneManagement;

namespace Dress.Scenes.Home
{
	[Serializable]
	public class HomeSceneParameter : ISceneParameter
	{
		public int backQuestId;

		public bool firstClear;

		public bool openSettingIndex;

		public int meetNo;

		public bool isArMode;
	}
}
