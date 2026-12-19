using Dress.Core.SceneManagement;

namespace Dress.Scenes.Splash
{
	public class SplashSceneController : SceneController
	{
		private bool sceneChanged;

		private bool sceneChangeEnabled;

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

		public override IBgmOperator BgmOperator
		{
			get
			{
				return null;
			}
		}

		internal override void OnEnterScene()
		{
		}

		private void Update()
		{
		}
	}
}
