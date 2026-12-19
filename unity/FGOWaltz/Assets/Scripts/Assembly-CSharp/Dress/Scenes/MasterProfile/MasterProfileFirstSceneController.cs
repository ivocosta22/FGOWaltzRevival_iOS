using Dress.Core.SceneManagement;
using Dress.UI.Common;
using UniRx.Async;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.MasterProfile
{
	public class MasterProfileFirstSceneController : SceneController
	{
		[SerializeField]
		private GameObject graphicsSetting;

		[SerializeField]
		private Button graphicsSettingButton;

		[SerializeField]
		private OkNgDialog dialog;

		[SerializeField]
		private GameObject effect;

		private int gLv;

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

		internal override UniTask OnCreateScene()
		{
			return default(UniTask);
		}

		private void showSelectGender()
		{
		}

		private void showNameEntry()
		{
		}

		private void showBirthdayEntry()
		{
		}
	}
}
