using Dress.Core.SceneManagement;
using UniRx.Async;

namespace Dress.UI.Modal
{
	public class HomeModalLayerController<T> : ModalLayerController<T>
	{
		internal virtual void RequestCloseOne(T result)
		{
		}

		internal new virtual UniTask RequestClose(T result)
		{
			return default(UniTask);
		}

		protected void changeScene(SceneHandle handle)
		{
		}

		protected void changeScene<TT>(SceneHandle handle, TT sceneParameter) where TT : ISceneParameter
		{
		}

		protected void changeScene(SceneHandle handle, LoadingTransition transition, string text)
		{
		}
	}
}
