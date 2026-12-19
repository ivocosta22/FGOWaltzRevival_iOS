using Dress.Core.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.PostProcessTest2
{
	public class DebugMenuPostProcessTest2SceneController : SceneController
	{
		[SerializeField]
		private Button backButton;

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

		private void Awake()
		{
		}
	}
}
