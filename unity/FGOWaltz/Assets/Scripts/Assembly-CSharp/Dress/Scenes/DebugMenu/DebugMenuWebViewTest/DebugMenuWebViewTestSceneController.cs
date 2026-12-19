using Dress.Core.SceneManagement;
using UniRx.Async;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.DebugMenuWebViewTest
{
	public class DebugMenuWebViewTestSceneController : SceneController
	{
		[SerializeField]
		private Button startButton;

		[SerializeField]
		private Button backButton;

		[SerializeField]
		private Text log;

		private WebViewObject webView;

		private const string url = "https://www.google.com";

		public override SceneHandle SceneHandle
		{
			get
			{
				return SceneHandle.DebugMenuTop;
			}
		}

		public override HeaderKind HeaderKind
		{
			get
			{
				return HeaderKind.None;
			}
		}

		public override FooterKind FooterKind
		{
			get
			{
				return FooterKind.None;
			}
		}

		public override int ScreenNameId
		{
			get
			{
				return 0;
			}
		}

		private void Start()
		{
		}

		internal override UniTask OnDestroyScene()
		{
			return default(UniTask);
		}
	}
}
