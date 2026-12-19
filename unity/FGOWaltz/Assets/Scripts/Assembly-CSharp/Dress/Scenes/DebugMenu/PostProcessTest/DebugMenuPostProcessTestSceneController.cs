using Dress.Core.Graphics;
using Dress.Core.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.PostProcessTest
{
	public class DebugMenuPostProcessTestSceneController : SceneController
	{
		[SerializeField]
		private CustomPostProcess customPostProcess;

		[SerializeField]
		private CustomPostProcess customPostProcess2;

		[SerializeField]
		private Button backButton;

		[SerializeField]
		private Toggle defaultEnableToggle;

		[SerializeField]
		private Toggle defaultDofToggle;

		[SerializeField]
		private Toggle defaultBloomToggle;

		[SerializeField]
		private Toggle customEnableToggle;

		[SerializeField]
		private Toggle customDofToggle;

		[SerializeField]
		private Toggle customBloomToggle;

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

		private void SetDefault(bool enable, bool dof, bool bloom)
		{
		}

		private void SetCustom(bool enable, bool dof, bool bloom)
		{
		}
	}
}
