using UniRx.Async;

namespace Dress.Core.SceneManagement
{
	public abstract class SceneLoader
	{
		public readonly SceneHandle SceneHandle;

		protected SceneLoader(SceneHandle sceneHandle)
		{
		}

		public abstract UniTask<SceneController> Load();

		public abstract UniTask Unload(SceneController controller);

		public abstract string GetPath();
	}
}
