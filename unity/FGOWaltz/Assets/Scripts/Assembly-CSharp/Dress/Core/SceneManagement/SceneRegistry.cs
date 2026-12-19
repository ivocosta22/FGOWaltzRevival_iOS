using System.Collections.Generic;

namespace Dress.Core.SceneManagement
{
	public class SceneRegistry
	{
		private Dictionary<SceneHandle, SceneLoader> sceneLoaders;

		private static SceneRegistry instance;

		public static SceneRegistry Instance
		{
			get
			{
				return null;
			}
		}

		private SceneRegistry()
		{
		}

		private void AddUnityScene(SceneHandle sceneHandle, string scenePath)
		{
		}

		private void AddPrefabScene(SceneHandle sceneHandle, string prefabPathWithExtension)
		{
		}

		public bool TryGetValue(SceneHandle sceneHandle, out SceneLoader sceneLoader)
		{
			sceneLoader = null;
			return false;
		}

		private void RegisterScenes()
		{
		}
	}
}
