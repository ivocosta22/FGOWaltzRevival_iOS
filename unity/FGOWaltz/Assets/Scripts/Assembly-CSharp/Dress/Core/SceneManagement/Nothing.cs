using UniRx.Async;

namespace Dress.Core.SceneManagement
{
	public class Nothing : IBgmOperator
	{
		public UniTask Execute()
		{
			return default(UniTask);
		}
	}
}
