using System;
using Dress.Core.SceneManagement;

namespace Dress.Scenes.MasterProfile
{
	[Serializable]
	public class MasterProfileSceneParameter : ISceneParameter
	{
		public bool returnSettingIndex;

		public bool KeepLoadingLayer
		{
			get
			{
				return false;
			}
		}
	}
}
