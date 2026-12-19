using UniRx.Async;

namespace Dress.Core.SceneManagement
{
	public class InvalidSceneLoader : SceneLoader
	{
		public InvalidSceneLoader()
			: base(SceneHandle.DebugMenuTop)
		{
		}

		public override UniTask<SceneController> Load()
		{
			return default(UniTask<SceneController>);
		}

		public override UniTask Unload(SceneController controller)
		{
			return default(UniTask);
		}

		public override string GetPath()
		{
			return null;
		}
	}
}
