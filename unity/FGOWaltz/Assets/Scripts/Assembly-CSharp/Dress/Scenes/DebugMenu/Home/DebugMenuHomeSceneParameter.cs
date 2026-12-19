using System;
using Dress.Core.SceneManagement;

namespace Dress.Scenes.DebugMenu.Home
{
	[Serializable]
	public class DebugMenuHomeSceneParameter : ISceneParameter
	{
		public bool birthday;

		public bool KeepLoadingLayer
		{
			get
			{
				return false;
			}
		}
	}
}
